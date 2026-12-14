# Capability Map: b3-tracker — V1

Status: aprovado em 2026-12-14

App para acompanhar investimentos na B3: registrar compras e vendas e ver posição e preço médio por ativo. Sem login no V1.

Todas as specs de módulo herdam as [convenções do projeto](conventions.md): stack, comandos, camadas, estilo, testes, fluxo e limites.

| Módulo | Responsabilidade | Depende de | Spec |
|---|---|---|---|
| `foundation` | Solução .NET em camadas (Clean Architecture), projetos de teste, CI, ADRs 0002/0003, convenções | — | [foundation/](foundation/spec.md) |
| `assets` | Cadastrar e listar ativos (ticker e tipo) com domínio rico | `foundation` | a escrever (retroativa) |
| `trades` | Registrar, listar e excluir compras e vendas; o agregado rejeita venda acima da quantidade em carteira | `assets` | a escrever |
| `position` | Posição e preço médio ponderado por ativo | `trades` | a escrever |
| `web-ui` | Frontend Next.js + TypeScript: ativos, operações e posição, consumindo só a API .NET | `assets`, `trades`, `position` | a escrever |

Ordem de construção: `foundation` → `assets` → `trades` → `position` → `web-ui`

## Estado de partida (antes das specs)

Já existe código escrito antes do processo de specs: entidades `Asset` e `Trade` (anêmicas), contratos `CreateAssetRequest`/`AssetResponse`, `AppDbContext` e a migration `InitialCreate`. `AssetsEndpoints.cs` está vazio e não há testes. A spec de `assets` é marcada como **retroativa**: descreve o que existe e a refatoração para domínio rico.

## Fora do V1

| Ideia | Por que fica para depois |
|---|---|
| Login e configurações do usuário | V1 é de uso pessoal, um usuário |
| Cotações (`quotes`) | Depende de fonte externa de dados |
| Proventos (`dividends`) | Novo agregado; V1 foca em operações |
| Imposto de renda (`tax`) | Depende de `position` e `dividends` estáveis |
| Importar nota de corretagem (`import`) | Parsing de PDF; lançamento manual basta no V1 |
| Observabilidade com OpenTelemetry | Sem ambiente de produção no V1 |
