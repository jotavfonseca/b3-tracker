# Spec: trades — V1

Status: aprovada em 2026-12-14
Módulo do [mapa de capacidades](../capability-map.md): `trades` · depende de `assets`
Herda as [convenções do projeto](../conventions.md) e o [contrato de erros](../conventions.md#contrato-de-erros).

## Objetivo

Registrar as compras e vendas de cada ativo, garantindo que o histórico nunca fique inconsistente: em nenhum momento a quantidade em carteira pode ficar negativa. As operações são a base do cálculo de posição e preço médio (módulo `position`).

## Suposições

1. A operação pertence ao agregado `Asset`: só é criada ou removida através dele, porque a regra "não vender acima da posição" depende de todas as operações do ativo.
2. A regra vale **na linha do tempo**, não só no saldo final. As operações são reprocessadas em ordem cronológica a cada inclusão ou exclusão, e a quantidade não pode ficar negativa em nenhum ponto. Exemplo: com uma compra de 100 em 10/03, uma venda de 50 em 05/03 é rejeitada, mesmo que o saldo final seja positivo.
3. No mesmo dia, as compras são processadas antes das vendas. Assim, comprar e vender no mesmo dia (day trade) é aceito.
4. Quantidade é `decimal` maior que zero, preço unitário maior que zero, taxas maiores ou iguais a zero. Valores em reais. Todos com até 6 casas decimais e menores que 10¹² (o que a coluna `numeric(18,6)` guarda sem arredondar).
5. A data da operação não pode estar no futuro (comparada com a data atual de São Paulo).
6. Não há schema novo: a tabela `Trades` atual comporta o modelo.

## Comportamento

### API

As rotas ficam aninhadas no ativo porque a operação faz parte do agregado.

| Método e rota | Sucesso | Erros |
|---|---|---|
| `POST /assets/{assetId}/trades` com `{ "type": "Buy", "date": "2026-03-10", "quantity": 100, "unitPrice": 32.15, "fees": 4.90 }` | `201 Created`, `Location: /assets/{assetId}/trades/{id}`, corpo com a operação | `400` valor inválido; `404` ativo inexistente; `422` a operação deixaria a quantidade negativa em algum ponto |
| `GET /assets/{assetId}/trades` | `200` com as operações em ordem cronológica (mesmo dia: compras antes) | `404` ativo inexistente |
| `DELETE /assets/{assetId}/trades/{tradeId}` | `204 No Content` | `404` ativo ou operação inexistente; `422` a remoção deixaria a quantidade negativa (ex.: remover a compra que sustenta uma venda) |

Mensagem do 422, para o usuário entender: "A venda de {qtd} em {data} deixaria a quantidade de {ticker} negativa."

## Modelo de domínio

- `Trade`: entidade interna do agregado, `sealed`, sem setters públicos, sem fábrica pública. Só o `Asset` cria.
- `Quantity` e `Money`: value objects com a validação da suposição 4.
- `Asset.RegisterTrade(type, date, quantity, unitPrice, fees, today)` e `Asset.RemoveTrade(tradeId)`: aplicam a mudança, reprocessam a linha do tempo e lançam `BusinessRuleException` se a quantidade ficar negativa. A data atual entra por parâmetro para o domínio continuar testável sem relógio.
- O reprocessamento cronológico vive num único lugar do domínio, porque o módulo `position` vai estendê-lo com o custo.

## Camadas

| Camada | Entrega |
|---|---|
| Domain | `Trade` rico, `Quantity`, `Money`, `RegisterTrade`, `RemoveTrade`, reprocessamento cronológico |
| Application | Casos de uso `RegisterTrade`, `ListTrades`, `RemoveTrade`; `IAssetRepository` passa a carregar o ativo com as operações; relógio (`TimeProvider`) para a data atual |
| Infrastructure | Configuração EF do `Trade` em arquivo próprio |
| Api | `Api/Trades/TradesEndpoints.cs` e contratos |

## Critérios de sucesso

1. Registrar uma compra válida retorna 201, e ela aparece em `GET /assets/{id}/trades`.
2. Vender mais do que a quantidade em carteira retorna 422 e nada é gravado.
3. A regra vale na linha do tempo (suposição 2) e o day trade é aceito (suposição 3).
4. Remover uma compra que sustenta uma venda posterior retorna 422 e nada é removido.
5. Quantidade ≤ 0, preço ≤ 0, taxa < 0, tipo desconhecido ou data futura retornam 400.
6. Operação ou ativo inexistente retornam 404.
7. `Trade` não tem setters públicos nem construtor acessível fora do agregado.

## Testes obrigatórios

| Nível | Cenário |
|---|---|
| Domain | Compra simples; venda parcial; venda total (zera); venda acima da posição (rejeitada) |
| Domain | Venda com data anterior à compra que a sustentaria (rejeitada) |
| Domain | Compra e venda no mesmo dia (aceita) |
| Domain | Remoção de compra que sustenta venda (rejeitada); remoção de venda (aceita) |
| Domain | Cada valor inválido da suposição 4 e data futura |
| Integração | Critérios 1, 2, 4, 5 e 6 de ponta a ponta |

## Fora do escopo (adiado)

| Ideia | Por quê |
|---|---|
| Editar operação | Excluir e registrar de novo resolve no V1, com a mesma validação |
| Eventos corporativos (desdobramento, grupamento, bonificação) | Mudam quantidade e preço médio sem operação; entram com `dividends`/`tax` |
| Day trade com regras próprias | Só importa para imposto (`tax`, V2) |
| Importar nota de corretagem | Módulo `import`, V2 |

## Perguntas resolvidas

1. No mesmo dia, as compras são processadas antes das vendas (suposição 3).
