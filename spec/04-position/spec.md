# Spec: position — V1

Status: aprovada em 2026-12-14
Módulo do [mapa de capacidades](../capability-map.md): `position` · depende de `trades`
Herda as [convenções do projeto](../conventions.md) e o contrato de erros da [spec de assets](../02-assets/spec.md#contrato-de-erros-passa-a-valer-para-todos-os-módulos).

## Objetivo

Mostrar, para cada ativo e para a carteira inteira, quanto o usuário tem e quanto pagou em média: quantidade, preço médio e custo total. É o número que a corretora mostra e que o usuário usa para declarar o imposto de renda, então o cálculo precisa seguir a regra da Receita Federal.

## Regra de cálculo (preço médio ponderado)

As operações são reprocessadas em ordem cronológica (a mesma ordem do módulo `trades`: por data, e no mesmo dia compras antes das vendas):

- **Compra:** `custo total += quantidade × preço unitário + taxas`; `quantidade += quantidade comprada`; `preço médio = custo total ÷ quantidade`.
- **Venda:** `quantidade -= quantidade vendida`; `custo total -= quantidade vendida × preço médio`. **O preço médio não muda** e as taxas da venda não entram no custo.
- **Quantidade zerada:** custo total e preço médio voltam a zero. A próxima compra começa um preço médio novo.

Exemplo (é um dos testes obrigatórios):

| Operação | Quantidade | Custo total | Preço médio |
|---|---|---|---|
| Compra 100 × R$ 10,00 + R$ 5,00 de taxa | 100 | R$ 1.005,00 | R$ 10,05 |
| Compra 50 × R$ 13,00 + R$ 2,50 de taxa | 150 | R$ 1.657,50 | R$ 11,05 |
| Venda 60 × R$ 15,00 + R$ 3,00 de taxa | 90 | R$ 994,50 | R$ 11,05 |
| Venda 90 × R$ 12,00 | 0 | R$ 0,00 | R$ 0,00 |
| Compra 10 × R$ 20,00 | 10 | R$ 200,00 | R$ 20,00 |

## Suposições

1. O cálculo usa `decimal` sem arredondamento intermediário. A API arredonda só na saída: preço médio com 4 casas e valores em reais com 2 casas, arredondamento bancário (`MidpointRounding.ToEven`).
2. A posição é calculada na hora, a partir das operações. Não há tabela de posição nem cache.
3. Resultado realizado (lucro ou prejuízo nas vendas) não entra no V1: é base do módulo `tax`.

## Comportamento

### API

| Método e rota | Sucesso | Erros |
|---|---|---|
| `GET /assets/{assetId}/position` | `200` com `{ assetId, ticker, type, quantity, averagePrice, totalCost }`; ativo sem operações vem com tudo zero | `404` ativo inexistente |
| `GET /portfolio` | `200` com `{ positions: [...], totalCost }`: só ativos com quantidade > 0, ordenados por ticker, e o custo total da carteira | — |

## Modelo de domínio

- `Position`: value object com `Quantity`, `AveragePrice` e `TotalCost`. Imutável, com métodos que aplicam uma compra ou uma venda e devolvem a posição nova.
- O reprocessamento cronológico do módulo `trades` passa a acumular uma `Position` em vez de só a quantidade. A checagem de quantidade negativa continua no mesmo lugar, então existe **uma** implementação da linha do tempo.
- `Asset.GetPosition()` devolve a posição atual.

## Camadas

| Camada | Entrega |
|---|---|
| Domain | `Position`, reprocessamento estendido, `Asset.GetPosition()` |
| Application | Casos de uso `GetAssetPosition` e `GetPortfolio`; `IAssetRepository` ganha a listagem de ativos com operações |
| Api | `Api/Positions/PositionsEndpoints.cs` e contratos, com o arredondamento da suposição 1 |

## Critérios de sucesso

1. A tabela de exemplo acima é reproduzida exatamente, linha a linha, num teste de domínio.
2. Taxas de venda não alteram preço médio nem custo total.
3. Depois de zerar, a próxima compra começa um preço médio novo.
4. `GET /assets/{id}/position` reflete inclusões e exclusões de operações imediatamente.
5. `GET /portfolio` não lista ativos zerados nem sem operações, e `totalCost` é a soma dos custos listados.
6. A regra de quantidade negativa do módulo `trades` continua passando em todos os testes depois da refatoração do reprocessamento.

## Testes obrigatórios

| Nível | Cenário |
|---|---|
| Domain | Cada linha da tabela de exemplo |
| Domain | Ativo sem operações: posição zero |
| Domain | Compras no mesmo dia com preços diferentes |
| Domain | Quantidade fracionária (`decimal`) sem perda de precisão no preço médio |
| Integração | Critérios 4 e 5 de ponta a ponta |

## Fora do escopo (adiado)

| Ideia | Por quê |
|---|---|
| Resultado realizado e apuração de IR | Módulo `tax`, V2 |
| Valor de mercado, rentabilidade e alocação por tipo | Dependem de cotações (`quotes`, V2) |
| Posição numa data passada | Útil para IR anual; entra com `tax` |
| Cache ou tabela de posição | Calcular na hora é rápido o bastante para uso pessoal |

## Perguntas resolvidas

1. Preço médio com 4 casas; valores em reais (custo total e total da carteira) com 2 casas, arredondamento bancário, só na saída da API (suposição 1).
