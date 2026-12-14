# Tasks: assets — V1

Plano: [plan.md](plan.md) · Spec: [spec.md](spec.md)

- [ ] **T1: Domínio rico e mapeamento EF**
  - Aceite: `DomainValidationException` (com o nome do campo) e `BusinessRuleException` existem em `Domain`. `Ticker` é um value object imutável que normaliza e valida (suposições 1 e 2 da spec). `Asset` é `sealed`, sem setters públicos, com `Asset.Create(Ticker, AssetType)` e operações em campo privado. O mapeamento EF foi para `Persistence/Configurations/` e converte o `Ticker`. Nasce o projeto `B3Tracker.Domain.Tests`.
  - Verificar: build com 0 warnings; testes do `Ticker` (formatos válidos, cada inválido do critério 2, igualdade por valor); `dotnet ef migrations has-pending-model-changes` sem diferença.
  - Arquivos: `Domain/Common/*Exception.cs`, `Domain/Assets/Ticker.cs`, `Domain/Assets/Asset.cs`, `Infrastructure/Persistence/AppDbContext.cs`, `Infrastructure/Persistence/Configurations/*`, `tests/B3Tracker.Domain.Tests/*`, `B3Tracker.slnx`
  - Critérios da spec: 2 (parte de domínio), 5, 7, 8

- [ ] **T2: Casos de uso**
  - Aceite: `Application` tem as portas `IAssetRepository` e `IUnitOfWork`, as exceções `ConflictException` e `NotFoundException`, os casos de uso `CreateAsset`, `ListAssets` e `GetAsset` (um por classe, com `AssetDto`) e a extensão `AddApplication`. Nasce o projeto `B3Tracker.Application.Tests`.
  - Verificar: build; teste de `CreateAsset` lançando `ConflictException` com repositório falso escrito à mão.
  - Arquivos: `Application/Abstractions/*`, `Application/Common/*Exception.cs`, `Application/Assets/*`, `Application/DependencyInjection.cs`, `tests/B3Tracker.Application.Tests/*`, `B3Tracker.slnx`
  - Critérios da spec: 3 (regra), 8

- [ ] **T3: Persistência**
  - Aceite: `AssetRepository` e `UnitOfWork` implementam as portas, registrados em `AddInfrastructure`. A listagem sai ordenada por ticker.
  - Verificar: build e todos os testes existentes.
  - Arquivos: `Infrastructure/Persistence/AssetRepository.cs`, `Infrastructure/Persistence/UnitOfWork.cs`, `Infrastructure/DependencyInjection.cs`

- [ ] **T4: Endpoints e contrato de erros**
  - Aceite: `POST /assets`, `GET /assets` e `GET /assets/{id}` respondem como na tabela da spec, usando os contratos existentes em `Api/Assets/`. Um `IExceptionHandler` mapeia as quatro exceções (400 com `errors`, 422, 409, 404). Enums trafegam como texto. `Program.cs` chama `AddApplication` e registra os endpoints.
  - Verificar: build; chamada manual dos três endpoints com o banco do compose.
  - Arquivos: `Api/Assets/AssetsEndpoints.cs`, `Api/Assets/*` (contratos), `Api/ErrorHandling/DomainExceptionHandler.cs`, `Api/Program.cs`
  - Critérios da spec: 1, 2, 3, 4, 6

- [ ] **T5: Testes de integração**
  - Aceite: testes de ponta a ponta para os critérios 1 a 4, tipo de ativo desconhecido (400) e o mapeamento das quatro exceções (o 422 via `IStartupFilter`).
  - Verificar: `dotnet test B3Tracker.slnx` em `backend/` pelo `executor-testes`; revisão do diff pelo `revisor`.
  - Arquivos: `tests/B3Tracker.Api.IntegrationTests/Assets/*`, `tests/B3Tracker.Api.IntegrationTests/ErrorHandling/*`
  - Critérios da spec: 1, 2, 3, 4, 6

- [ ] **T6: Contrato de erros nas convenções**
  - Aceite: a tabela de erros da spec está no `conventions.md`, e as specs de `trades` e `position` apontam para ela lá.
  - Verificar: leitura; links válidos.
  - Arquivos: `spec/conventions.md`, `spec/03-trades/spec.md`, `spec/04-position/spec.md`
