# Plano: trades — V1

Spec: [spec.md](spec.md) (aprovada em 2026-12-14)
Tasks: [tasks.md](tasks.md)

## Abordagem

Mesmo caminho do `assets`, de dentro para fora: domínio com a regra da linha do tempo e seus testes, casos de uso, persistência e Api, e por fim os testes de ponta a ponta.

## Ordem e dependências

```
T1 Domain: Quantity, Money, Trade rico, linha do tempo, RegisterTrade/RemoveTrade + testes
 └─ T2 Application: casos de uso, relógio de São Paulo, repositório carregando operações
     └─ T3 Infrastructure: mapeamento EF do Trade (sem schema novo)
         └─ T4 Api: endpoints aninhados em /assets/{assetId}/trades
             └─ T5 Testes de integração
```

## Checkpoints

| Depois de | Verificação |
|---|---|
| T1 | `Domain.Tests` verdes |
| T3 | Build e `dotnet ef migrations has-pending-model-changes` sem diferença |
| T5 | `dotnet test` completo pelo `executor-testes`, depois o `revisor` |

## Decisões tomadas no plano

- `Quantity` (> 0) e `Money` (≥ 0) são value objects com o nome do campo na validação. O preço unitário zero é rejeitado pelo `Asset` com o campo `unitPrice`, porque `Money` também representa taxa zero.
- `Trade` tem construtor `internal`: só o assembly `Domain` (o `Asset`) cria operações. Perde a navegação para `Asset`; a chave estrangeira `AssetId` vira propriedade sombra do EF.
- A ordem cronológica fica em `TradeTimeline.Order` (data; no mesmo dia, compras antes; depois o id). É o único lugar que ordena operações: a verificação de quantidade, o `GET` e o futuro módulo `position` usam ele.
- `IAssetRepository.GetByIdAsync` passa a carregar as operações. Uma consulta só, sem método novo: o uso é pessoal e um ativo tem poucas operações.
- A data de hoje vem de `TimeProvider`, convertida para `America/Sao_Paulo` na `Application`. Os testes de domínio passam a data por parâmetro.
- `RemoveTrade` do caso de uso responde 404 quando a operação não pertence ao ativo, antes de chamar o domínio.
- Taxa é opcional no `POST` (padrão 0). Tipo, data, quantidade e preço são obrigatórios.

## Riscos

| Risco | Mitigação |
|---|---|
| Remover a navegação `Trade.Asset` ou converter os valores gerar migration | `has-pending-model-changes` na T3; colunas continuam `numeric(18,6)` |
| Remover uma operação da coleção não apagar a linha | Relação obrigatória: o EF apaga o órfão; coberto pelo teste de integração do `DELETE` |
| Duas requisições simultâneas passarem pela regra e deixarem a quantidade negativa | Aceito no V1 (uso pessoal, um usuário); registrado no código como atalho |
