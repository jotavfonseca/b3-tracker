# Convenções do projeto — V1

Status: aprovada em 2026-12-14 (extraída da [spec do foundation](01-foundation/spec.md))

Regras que valem para todos os módulos do [mapa de capacidades](capability-map.md). Cada spec de módulo herda este documento e só registra aqui o que muda para todos. Decisões de arquitetura ficam nos ADRs em `docs/adr/`.

## Tech stack aprovada

Adicionar um pacote fora desta lista exige perguntar antes (ver Limites).

- .NET SDK 11.0.100 (`backend/global.json`), ASP.NET Core Minimal APIs
- EF Core 11 + `Npgsql.EntityFrameworkCore.PostgreSQL` 11, PostgreSQL 17 (Docker Compose)
- OpenAPI nativo (`Microsoft.AspNetCore.OpenApi`) + `Scalar.AspNetCore` para a UI da documentação
- Health checks com `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore`
- Testes: xUnit v3 no Microsoft Testing Platform, `Microsoft.AspNetCore.Mvc.Testing` (`WebApplicationFactory`), `Testcontainers.PostgreSql`
- CI: GitHub Actions
- Frontend: Next.js + TypeScript (ADR 0002). As bibliotecas do frontend são definidas na spec de `web-ui`.

## Comandos

O banco sobe a partir da raiz do repositório. Os comandos .NET rodam **de dentro de `backend/`**, porque é lá que está o `global.json`: ele fixa o SDK e ativa o Microsoft Testing Platform no `dotnet test`. Fora dessa pasta, o `dotnet test` falha.

```
Banco (raiz): docker compose up -d

cd backend
Build:        dotnet build B3Tracker.slnx
Testes:       dotnet test B3Tracker.slnx
Só unitários: dotnet test B3Tracker.slnx --filter-not-trait "Category=Integration"
Formatação:   dotnet format B3Tracker.slnx --verify-no-changes
Rodar API:    dotnet run --project src/B3Tracker.Api
Migration:    dotnet ef migrations add <Nome> --project src/B3Tracker.Infrastructure --startup-project src/B3Tracker.Api
Aplicar:      dotnet ef database update --project src/B3Tracker.Infrastructure --startup-project src/B3Tracker.Api
```

## Camadas e estrutura

```
backend/
  Directory.Build.props          → net11.0, Nullable, TreatWarningsAsErrors para todos os projetos
  Directory.Packages.props       → versões de todos os pacotes num só lugar (Central Package Management)
  src/
    B3Tracker.Domain/            → entidades, value objects, exceções de domínio. Sem dependências.
    B3Tracker.Application/       → casos de uso e portas (ex.: IAssetRepository, IUnitOfWork). Depende só de Domain.
    B3Tracker.Infrastructure/    → AppDbContext, configurações EF, migrations, repositórios. Depende de Application.
    B3Tracker.Api/               → endpoints, contratos HTTP, Problem Details, composition root. Depende de Application e Infrastructure.
  tests/
    B3Tracker.Domain.Tests/      → unitários do domínio (a partir do módulo assets)
    B3Tracker.Application.Tests/ → unitários dos casos de uso (a partir do módulo assets)
    B3Tracker.Api.IntegrationTests/ → WebApplicationFactory + Postgres via Testcontainers
frontend/                        → Next.js; consome só a API .NET, nunca o banco
.editorconfig                    → estilo verificado por dotnet format
.github/workflows/ci.yml         → format, build e testes a cada push e PR
docs/adr/                        → decisões de arquitetura
spec/
  capability-map.md              → índice dos módulos
  conventions.md                 → este documento
  <NN>-<módulo>/                 → uma pasta por feature, numerada pela ordem de construção (01-foundation, 02-assets…): spec.md, plan.md, tasks.md
```

A direção das dependências é garantida pelas referências entre projetos: o compilador recusa `Domain` usando EF ou `Application` usando ASP.NET.

Padrões transversais:

- Erros de domínio viram exceções de domínio, convertidas em Problem Details (RFC 9457) por um único handler na Api (`Api/ErrorHandling/DomainExceptionHandler.cs`), seguindo o [contrato de erros](#contrato-de-erros). Sem biblioteca de Result no V1.
- Casos de uso são classes simples injetadas por DI, uma por caso de uso. Sem MediatR.
- Dentro de cada camada, o código é organizado por feature, com o mesmo nome do módulo do mapa: `Domain/Assets/`, `Application/Assets/`, `Api/Assets/`. Nada de pastas por tipo técnico (`Services/`, `DTOs/`) no V1. A exceção é o que vários módulos compartilham: `Common/` (exceções do contrato de erros) e `Application/Abstractions/` (portas como `IUnitOfWork` e os repositórios).
- Cada camada registra as próprias dependências numa extensão (`AddInfrastructure`, `AddApplication`) chamada pelo `Program.cs`. A extensão só é criada quando a camada tiver algo a registrar: `AddApplication` nasce com o primeiro caso de uso.

## Contrato de erros

Definido pelo módulo [`assets`](02-assets/spec.md) e válido para todos os módulos. Todo erro sai como Problem Details (`application/problem+json`).

| Exceção | Camada | HTTP |
|---|---|---|
| `DomainValidationException` (valor inválido: ticker mal formado, quantidade ≤ 0). Carrega o nome do campo, que vai para `errors` | Domain | 400 |
| `BusinessRuleException` (regra de negócio violada: vender acima da posição) | Domain | 422 |
| `ConflictException` (já existe: ticker duplicado, inclusive por violação do índice único no banco) | Application | 409 |
| `NotFoundException` | Application | 404 |
| Corpo da requisição malformado (JSON inválido, enum desconhecido ou enviado como número, campo obrigatório ausente) | Api | 400 |
| qualquer outra | — | 500, sem detalhes internos |

## Estilo de código

```csharp
namespace B3Tracker.Application.Assets;

public sealed class CreateAssetHandler(IAssetRepository assets, IUnitOfWork unitOfWork)
{
    public async Task<AssetDto> HandleAsync(CreateAssetCommand command, CancellationToken ct)
    {
        var asset = Asset.Create(Ticker.Create(command.Ticker), command.Type);
        if (await assets.ExistsAsync(asset.Ticker, ct))
        {
            throw new ConflictException($"O ativo {asset.Ticker} já está cadastrado.");
        }

        await assets.AddAsync(asset, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return AssetDto.From(asset);
    }
}
```

- Namespaces por arquivo, primary constructors, `sealed` por padrão, `record` para DTOs e comandos.
- Nomes de código em inglês (linguagem do domínio: `Asset`, `Trade`, `Position`); documentação em português.
- Entidades sem setters públicos; criação por métodos de fábrica que validam invariantes.
- `decimal` para dinheiro e quantidade; nunca `float`/`double` (ADR 0001).
- Comentários só para explicar o porquê.

## Estratégia de testes

| Nível | Projeto | O que cobre | Docker? |
|---|---|---|---|
| Unitário | `Domain.Tests` | invariantes e cálculos do domínio | não |
| Unitário | `Application.Tests` | orquestração dos casos de uso, com fakes das portas escritos à mão | não |
| Integração | `Api.IntegrationTests` (`[Trait("Category","Integration")]`) | HTTP → EF → Postgres real, migrations, Problem Details | sim |

- Nomes de teste descrevem o comportamento em snake_case: `Health_returns_503_when_database_is_unreachable`.
- Toda regra de negócio nova chega com teste. Teste de mentira (placeholder) não entra.
- Um projeto de teste só é criado quando há algo real para testar nele.
- `dotnet test` completo exige Docker rodando; os unitários rodam sem Docker com `--filter-not-trait "Category=Integration"`.
- Cada spec de módulo define a meta de cobertura da sua regra de negócio.

## Fluxo de trabalho

- Nada é implementado sem spec aprovada. Fluxo: spec → plano → tasks → implementação, com aprovação do usuário entre cada fase.
- Mudança em módulo já entregue ganha uma delta spec (`spec/<NN>-<módulo>/delta-<mudança>.md`, com plano e tasks próprios na mesma pasta).
- Uma task por vez: implementar, validar com `executor-testes`, revisar o diff com `revisor`, e então o usuário revisa.
- Commits em Conventional Commits, um por task, só quando o usuário pedir.

## Limites

- **Sempre:** rodar build e testes antes de dar uma task por concluída; seguir as specs aprovadas; atualizar a spec antes de mudar uma decisão.
- **Perguntar antes:** adicionar pacote fora da tech stack aprovada; mudar schema do banco; commits e push; mudar a pipeline de CI depois de aprovada.
- **Nunca:** commitar segredos ou `.env`; connection string em `appsettings.json` versionado; desativar ou apagar teste que falha para passar o CI.
