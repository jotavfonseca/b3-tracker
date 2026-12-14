# Spec: assets — V1 (retroativa)

Status: aprovada em 2026-12-14
Módulo do [mapa de capacidades](../capability-map.md): `assets` · depende de `foundation`
Herda as [convenções do projeto](../conventions.md).

> **Spec retroativa.** Parte deste módulo foi escrita antes do processo de specs: a entidade `Asset`, o enum `AssetType`, os contratos `CreateAssetRequest`/`AssetResponse` e a tabela `Assets` na migration `InitialCreate`. Esta spec descreve o que existe e define o que muda.

## Objetivo

Permitir cadastrar e consultar os ativos da B3 que o usuário acompanha. O ativo é a raiz do agregado onde os módulos `trades` e `position` vão colocar operações e posição, então ele precisa nascer com o domínio rico definido no [ADR 0003](../../docs/adr/0003-clean-architecture-ddd.md).

## Estado atual (antes desta spec)

| Item | Situação |
|---|---|
| `Domain/Assets/Asset.cs` | Entidade anêmica: setters públicos, `Ticker` como `string` sem validação |
| `Domain/Assets/AssetType.cs` | `Stock`, `Fii`, `Etf`, `Bdr` (mantido) |
| `Api/Assets/CreateAssetRequest.cs`, `AssetResponse.cs` | Contratos sem uso: nenhum endpoint existe |
| Tabela `Assets` | `Id`, `Ticker` (até 12 caracteres, único), `Type` (texto) |

## Suposições

1. O ticker segue o formato de ações, FIIs, ETFs e BDRs da B3: 4 letras e 1 ou 2 dígitos (`PETR4`, `MXRF11`, `BOVA11`, `AAPL34`). A entrada é normalizada (espaços removidos, letras maiúsculas) antes de validar.
2. O sufixo `F` do mercado fracionário (`PETR4F`) é rejeitado: é o mesmo ativo, e aceitá-lo duplicaria a posição.
3. O tipo do ativo é informado pelo usuário; o sistema não deduz o tipo pelo ticker.
4. Não há schema novo: a tabela atual comporta o modelo rico.

## Comportamento

### API

| Método e rota | Sucesso | Erros |
|---|---|---|
| `POST /assets` com `{ "ticker": "petr4", "type": "Stock" }` | `201 Created`, `Location: /assets/{id}`, corpo `{ id, ticker: "PETR4", type: "Stock" }` | `400` ticker em formato inválido ou tipo desconhecido; `409` ticker já cadastrado |
| `GET /assets` | `200` com a lista ordenada por ticker | — |
| `GET /assets/{id}` | `200` com o ativo | `404` |

Todos os erros saem como Problem Details (RFC 9457). Os de validação trazem o campo inválido em `errors`.

### Contrato de erros (passa a valer para todos os módulos)

Este é o primeiro módulo com regra de negócio, então ele define o mapeamento de erros. Depois de implementado, a tabela vai para o `conventions.md`.

| Exceção | Camada | HTTP |
|---|---|---|
| `DomainValidationException` (valor inválido: ticker mal formado, quantidade ≤ 0) | Domain | 400 |
| `BusinessRuleException` (regra de negócio violada: vender acima da posição) | Domain | 422 |
| `ConflictException` (já existe: ticker duplicado) | Application | 409 |
| `NotFoundException` | Application | 404 |
| qualquer outra | — | 500, sem detalhes |

## Modelo de domínio

- `Ticker`: value object. Normaliza, valida o formato e é imutável. Igualdade por valor.
- `Asset`: raiz de agregado, `sealed`, sem setters públicos. Criado por `Asset.Create(Ticker, AssetType)`. Ainda guarda a coleção de operações (privada), que o módulo `trades` vai usar.
- Persistência: `Ticker` mapeado com conversão de valor para a coluna existente; coleção de operações mapeada por campo privado.

## Camadas

| Camada | Entrega |
|---|---|
| Domain | `Ticker`, `Asset` rico, `DomainValidationException`, `BusinessRuleException` |
| Application | `IAssetRepository`, `IUnitOfWork`, casos de uso `CreateAsset`, `ListAssets`, `GetAsset`, `ConflictException`, `NotFoundException`, `AddApplication` |
| Infrastructure | `AssetRepository`, configuração EF do `Asset` em arquivo próprio (`Persistence/Configurations/`), `UnitOfWork` |
| Api | `Api/Assets/AssetsEndpoints.cs` usando os contratos existentes, handler único de exceções → Problem Details |

## Critérios de sucesso

1. `POST /assets` com `" petr4 "` cria `PETR4` e retorna 201 com `Location`.
2. Ticker inválido (`PETR`, `PETR4F`, `12345`, vazio) retorna 400 com o campo `ticker` em `errors`.
3. Cadastrar um ticker que já existe retorna 409, inclusive quando a diferença é só maiúscula/minúscula.
4. `GET /assets` retorna os ativos ordenados por ticker; `GET /assets/{id}` inexistente retorna 404.
5. `Asset` e `Ticker` não têm setters públicos; o único jeito de criar um ativo é pela fábrica.
6. O handler de exceções mapeia as quatro exceções da tabela de erros para os status indicados.
7. `dotnet ef migrations has-pending-model-changes` não acusa diferença (nenhum schema novo).
8. Nascem os projetos `Domain.Tests` e `Application.Tests`, com os testes da seção abaixo.

## Testes obrigatórios

| Nível | Cenário |
|---|---|
| Domain | `Ticker` aceita os formatos válidos e normaliza; rejeita cada formato inválido do critério 2 |
| Domain | `Ticker` com o mesmo valor são iguais |
| Application | `CreateAsset` lança `ConflictException` quando o ticker já existe (repositório falso) |
| Integração | Critérios 1 a 4 de ponta a ponta, com Postgres real |

## Fora do escopo (adiado)

| Ideia | Por quê |
|---|---|
| Editar ou excluir ativo | Não é necessário para registrar operações no V1 |
| Deduzir o tipo pelo ticker | Regras da B3 têm exceções; o usuário informa |
| Nome da empresa, setor e cotação | Depende de fonte externa (`quotes`, V2) |
| Paginação em `GET /assets` | Uso pessoal: poucos ativos |

## Perguntas resolvidas

1. Erros: valor inválido retorna 400 e regra de negócio violada retorna 422 (como na tabela do contrato de erros).
