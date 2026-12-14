# Tasks: trades — V1

Plano: [plan.md](plan.md) · Spec: [spec.md](spec.md)

- [x] **T1: Domínio das operações**
  - Aceite: `Quantity` e `Money` validam a suposição 4. `Trade` é `sealed`, sem setters públicos e com construtor `internal`. `TradeTimeline.Order` define a ordem cronológica. `Asset.RegisterTrade(..., today)` e `Asset.RemoveTrade(tradeId)` reprocessam a linha do tempo e lançam `BusinessRuleException` com a mensagem da spec.
  - Verificar: testes de domínio da tabela "Testes obrigatórios".
  - Arquivos: `Domain/Trades/*`, `Domain/Assets/Asset.cs`, `tests/B3Tracker.Domain.Tests/Trades/*`
  - Critérios da spec: 3, 5 (parte de domínio), 7

- [x] **T2: Casos de uso**
  - Aceite: `RegisterTradeHandler`, `ListTradesHandler` e `RemoveTradeHandler` com `TradeDto`; data de hoje em São Paulo via `TimeProvider`; `GetByIdAsync` traz as operações.
  - Verificar: build.
  - Arquivos: `Application/Trades/*`, `Application/Common/Clock.cs`, `Application/DependencyInjection.cs`, `Infrastructure/Persistence/AssetRepository.cs`
  - Critérios da spec: 6

- [x] **T3: Mapeamento EF**
  - Aceite: `Trade` mapeado com conversões e chave estrangeira sombra; relação configurada a partir do `Asset`.
  - Verificar: build; `has-pending-model-changes` sem diferença.
  - Arquivos: `Infrastructure/Persistence/Configurations/*`

- [x] **T4: Endpoints**
  - Aceite: `POST`, `GET` e `DELETE` em `/assets/{assetId}/trades` como na tabela da spec.
  - Verificar: build.
  - Arquivos: `Api/Trades/*`, `Api/Program.cs`
  - Critérios da spec: 1, 2, 4, 5, 6

- [x] **T5: Testes de integração**
  - Aceite: critérios 1, 2, 4, 5 e 6 de ponta a ponta.
  - Verificar: `dotnet test B3Tracker.slnx` pelo `executor-testes`; diff pelo `revisor`.
  - Arquivos: `tests/B3Tracker.Api.IntegrationTests/Trades/*`
