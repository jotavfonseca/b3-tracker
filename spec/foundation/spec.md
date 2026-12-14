# Spec: foundation — V1

Status: aprovada em 2026-12-14
Módulo do [mapa de capacidades](../capability-map.md): `foundation`
Herda as [convenções do projeto](../conventions.md). Este módulo cria a estrutura e as ferramentas que elas descrevem.

## Objetivo

Preparar a base para os módulos seguintes: reorganizar o backend em camadas (Clean Architecture), criar os projetos de teste, a pipeline de CI e registrar as decisões de arquitetura. **Nenhum comportamento de negócio muda neste módulo**: as entidades atuais só mudam de projeto; o domínio rico vem na spec de `assets`.

Quem se beneficia: quem desenvolve (próximos módulos encaixam numa estrutura pronta) e quem avalia o repositório (arquitetura, testes e CI visíveis desde o primeiro PR).

## Suposições

1. Os dados do Postgres local são descartáveis; a migration `InitialCreate` é mantida e só muda de projeto.
2. Erros de domínio viram exceções de domínio, convertidas em Problem Details (RFC 9457) por um único handler na Api. Sem biblioteca de Result no V1.
3. Casos de uso são classes simples injetadas por DI, uma por caso de uso. Sem MediatR.
4. O repositório vai ser público no GitHub (ainda não existe), onde roda o CI (GitHub Actions).
5. Testes de integração usam Testcontainers e exigem Docker rodando; testes unitários rodam sem Docker.

## Tech stack

Pacotes introduzidos por este módulo (todos fazem parte da [tech stack aprovada](../conventions.md#tech-stack-aprovada)):


- .NET SDK 11.0.100 (`backend/global.json`), ASP.NET Core Minimal APIs
- EF Core 11 + `Npgsql.EntityFrameworkCore.PostgreSQL` 11, PostgreSQL 17 (Docker Compose)
- OpenAPI nativo (`Microsoft.AspNetCore.OpenApi`) + `Scalar.AspNetCore` para a UI da documentação
- Health checks com `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore`
- Testes: xUnit v3 no Microsoft Testing Platform (ativado no `global.json`), `Microsoft.AspNetCore.Mvc.Testing` (`WebApplicationFactory`), `Testcontainers.PostgreSql`
- CI: GitHub Actions

## Comandos

Os comandos de banco, build, testes, formatação, API e migrations estão em [conventions.md › Comandos](../conventions.md#comandos). Este módulo é o que faz todos eles funcionarem na estrutura nova.

## Estrutura criada por este módulo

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
    B3Tracker.Api.IntegrationTests/ → WebApplicationFactory + Postgres via Testcontainers
    (Domain.Tests e Application.Tests nascem no módulo assets, junto com a primeira regra de negócio)
.editorconfig                    → estilo verificado por dotnet format
.github/workflows/ci.yml         → format, build e testes a cada push e PR
docs/adr/                        → 0002 (Next.js) e 0003 (arquitetura)
spec/foundation/                 → esta spec, o plano e as tasks
```

A direção das dependências é garantida pelas referências entre projetos: o compilador recusa `Domain` usando EF ou `Application` usando ASP.NET.

## Estilo de código

Segue [conventions.md › Estilo de código](../conventions.md#estilo-de-código).

## Estratégia de testes

Os níveis de teste estão em [conventions.md › Estratégia de testes](../conventions.md#estratégia-de-testes).

Neste módulo só existe o projeto de integração, cobrindo migrations, `/health` e o formato de erro. Os projetos unitários não são criados agora porque ainda não há regra de negócio para testar, e teste de mentira não entra. Meta de cobertura do domínio vem nas specs de `trades` e `position`, onde está a regra de negócio.

## Limites

Segue [conventions.md › Limites](../conventions.md#limites), sem exceções neste módulo.

## Critérios de sucesso

1. Em `backend/`, `dotnet build B3Tracker.slnx` termina com 0 erros e 0 warnings, com `TreatWarningsAsErrors` ativo.
2. Referências entre projetos: `Domain` → nenhuma; `Application` → `Domain`; `Infrastructure` → `Application`; `Api` → `Application` e `Infrastructure`.
3. Em `backend/`, `dotnet test B3Tracker.slnx` passa, com testes reais de integração para `/health` e Problem Details.
4. `dotnet ef database update` aplica a `InitialCreate` (agora em `Infrastructure`) num banco vazio, e `dotnet ef migrations has-pending-model-changes` não acusa diferença.
5. `GET /health` retorna 200 com o banco no ar e 503 com o banco fora (testado na integração).
6. Uma exceção não tratada retorna `application/problem+json` com status 500, sem stack trace fora de Development.
7. Em Development, `/openapi/v1.json` e a UI do Scalar em `/scalar` respondem.
8. O workflow `ci.yml` roda `dotnet format --verify-no-changes`, build e todos os testes em push e PR, e passa no primeiro push para o repositório público.
9. `docs/adr/0002-frontend-nextjs.md` e `docs/adr/0003-clean-architecture-ddd.md` existem; o ADR 0001 aponta que a parte de frontend foi substituída pelo 0002.
10. Nenhum comportamento de negócio novo ou alterado.

## Fora do escopo (adiado)

| Ideia | Por quê |
|---|---|
| Testes de arquitetura (NetArchTest) | As referências entre projetos já impedem a dependência errada em tempo de compilação |
| MediatR, CQRS, AutoMapper, repositório genérico | Cerimônia sem ganho no tamanho do V1 (registrado no ADR 0003) |
| CORS e configuração para o Next.js | Entra no módulo `web-ui` |
| OpenTelemetry e logs estruturados | Sem produção no V1 |
| Domínio rico de `Asset`/`Trade` | Módulo `assets` e `trades` |
| Projetos `Domain.Tests` e `Application.Tests` | Nascem em `assets`, com a primeira regra a testar |
| README com diagrama e prints | Escrito ao fim do V1, quando houver telas |

## Perguntas resolvidas

1. Repositório: será público no GitHub e ainda não existe. Criar e dar push fica com o usuário (task T7).
2. `dotnet test` completo pode exigir Docker rodando.
