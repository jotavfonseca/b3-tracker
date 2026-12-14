# Tasks: foundation — V1

Plano: [plan.md](plan.md) · Spec: [spec.md](spec.md)

- [x] **T1: ADRs 0002 e 0003** (aguardando revisão do usuário)
  - Aceite: `0002-frontend-nextjs.md` registra Next.js + TypeScript consumindo só a API .NET, com alternativas e consequências. `0003-clean-architecture-ddd.md` registra as camadas, a direção das dependências, o DDD tático e o que fica de fora (MediatR, CQRS, AutoMapper, repositório genérico). O status do ADR 0001 aponta que a parte de frontend foi substituída pelo 0002.
  - Verificar: leitura; os três ADRs se referenciam corretamente.
  - Arquivos: `docs/adr/0001-stack-tecnologica.md`, `docs/adr/0002-frontend-nextjs.md`, `docs/adr/0003-clean-architecture-ddd.md`
  - Critério da spec: 9

- [x] **T2: Configuração compartilhada da solução**
  - Aceite: `Directory.Build.props` define `net11.0`, `Nullable`, `ImplicitUsings` e `TreatWarningsAsErrors`. `Directory.Packages.props` centraliza as versões, e o csproj da Api fica sem versões. `.editorconfig` define o estilo verificado por `dotnet format`. O `.gitignore` passa a ignorar `.claude/settings.local.json`.
  - Verificar: `dotnet build backend/B3Tracker.slnx` com 0 warnings; `dotnet format backend/B3Tracker.slnx --verify-no-changes`.
  - Arquivos: `backend/Directory.Build.props`, `backend/Directory.Packages.props`, `.editorconfig`, `backend/src/B3Tracker.Api/B3Tracker.Api.csproj`, `.gitignore`
  - Critério da spec: 1

- [x] **T3: Projeto Domain**
  - Aceite: `B3Tracker.Domain` existe na solução, sem nenhuma referência de projeto ou pacote. `Asset`, `AssetType`, `Trade` e `TradeType` foram movidos para ele em pastas por feature (`Assets/` com `Asset` e `AssetType`; `Trades/` com `Trade` e `TradeType`; namespaces `B3Tracker.Domain.Assets` e `B3Tracker.Domain.Trades`), sem mudança de comportamento. A Api compila referenciando o novo projeto.
  - Verificar: `dotnet build` com 0 warnings; o csproj do Domain não tem `ProjectReference` nem `PackageReference`.
  - Arquivos: `backend/src/B3Tracker.Domain/*` (csproj + 4 entidades movidas), `backend/B3Tracker.slnx`, csproj e `AppDbContext` da Api (só os `using`)
  - Critério da spec: 2, 10

- [x] **T4: Projetos Application e Infrastructure**
  - Aceite: `B3Tracker.Application` referencia só `Domain`. `B3Tracker.Infrastructure` referencia `Application` e contém o `AppDbContext` e a migration `InitialCreate` (com o snapshot), além de `AddInfrastructure(IServiceCollection, IConfiguration)`. A Api referencia `Application` e `Infrastructure`, e o `Program.cs` usa `AddInfrastructure`. A connection string continua vindo de user-secrets.
  - Verificar: build com 0 warnings; com `docker compose up -d`, `dotnet ef database update` num banco vazio aplica `InitialCreate`; `dotnet ef migrations has-pending-model-changes` não acusa diferença.
  - Arquivos: `backend/src/B3Tracker.Application/*.csproj`, `backend/src/B3Tracker.Infrastructure/*` (csproj, `AppDbContext`, 3 arquivos de migration, `DependencyInjection.cs`), `backend/B3Tracker.slnx`, csproj e `Program.cs` da Api
  - Critério da spec: 2, 4, 10
  - Obs.: passa de 5 arquivos, mas são movimentações mecânicas. Separar a migration do `DbContext` deixaria o build quebrado no meio.

- [x] **T5: Api: Problem Details, health check e Scalar**
  - Aceite: as exceções não tratadas viram `application/problem+json` (500, sem detalhes fora de Development). `GET /health` checa o banco via `AddDbContextCheck<AppDbContext>` e retorna 200 ou 503. Em Development, `/openapi/v1.json` e `/scalar` respondem. O `AssetsEndpoints.cs` vazio e os comentários de template do `Program.cs` foram removidos.
  - Verificar: `dotnet run --project backend/src/B3Tracker.Api`; `/health` com o banco no ar (200) e com `docker compose stop` (503); abrir `/scalar`.
  - Arquivos: `backend/src/B3Tracker.Api/Program.cs`, `backend/src/B3Tracker.Api/Endpoints/AssetsEndpoints.cs` (apagado), `backend/Directory.Packages.props`, csproj da Api
  - Critério da spec: 5, 6, 7

- [x] **T6: Testes de integração**
  - Aceite: o projeto `B3Tracker.Api.IntegrationTests` (xUnit v3) tem uma factory baseada em `WebApplicationFactory<Program>` com Postgres do Testcontainers e migrations aplicadas no início. Os testes, com `[Trait("Category","Integration")]`, cobrem: `/health` retorna 200; `/health` retorna 503 com connection string inválida; uma exceção num caminho de teste (via `IStartupFilter`) retorna 500 em `application/problem+json`.
  - Verificar: `dotnet test B3Tracker.slnx` em `backend/`, com Docker rodando, pelo `executor-testes`.
  - Desvio do plano: o SDK do .NET 10+ não roda xUnit v3 pelo VSTest. O `global.json` passou a ativar o Microsoft Testing Platform, e `Microsoft.NET.Test.Sdk` e `xunit.runner.visualstudio` saíram. Os comandos .NET agora rodam de dentro de `backend/`.
  - Arquivos: `backend/tests/B3Tracker.Api.IntegrationTests/*` (csproj, factory, testes), `backend/B3Tracker.slnx`, `backend/Directory.Packages.props`
  - Critério da spec: 3, 5, 6

- [ ] **T7: CI e repositório público** (workflow escrito; falta criar o repositório e fazer o primeiro push)
  - Aceite: `.github/workflows/ci.yml` roda em push e PR, em `ubuntu-latest`, com: `setup-dotnet` pelo `global.json`, `dotnet tool restore`, `dotnet format --verify-no-changes`, build e todos os testes. O repositório público foi criado e o primeiro push deixou o CI verde.
  - Verificar: aba Actions do GitHub com a execução verde.
  - Arquivos: `.github/workflows/ci.yml`
  - Quem faz: o Claude escreve o workflow. **Você** cria o repositório, autoriza os commits e faz o push.
  - Critério da spec: 8
