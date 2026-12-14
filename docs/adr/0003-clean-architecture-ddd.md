# 0003. Clean Architecture com DDD tático no backend

- **Data:** 2026-12-14
- **Status:** Aceita

## Contexto

A stack do backend (.NET, EF Core e PostgreSQL) foi definida no [ADR 0001](0001-stack-tecnologica.md). O frontend Next.js só consome a API e não tem regra de negócio ([ADR 0002](0002-frontend-nextjs.md)), então toda a regra vive no backend.

O backend começou como um único projeto (`B3Tracker.Api`) com pastas `Domain`, `Data`, `Contracts` e `Endpoints`. As entidades `Asset` e `Trade` são anêmicas: têm setters públicos e nenhuma regra.

A parte valiosa do sistema são as regras de negócio: o preço médio ponderado, a posição por ativo e a proibição de vender mais do que se tem. Essas regras precisam ser testáveis sem banco e sem HTTP, e não podem ser contornadas por quem altera uma entidade de fora.

O projeto também é um portfólio. A arquitetura precisa ser reconhecível por quem avalia, mas sem cerimônia que um app desse tamanho não justifica.

## Decisão

### Camadas (Clean Architecture)

Quatro projetos, com dependências apontando para dentro:

```
Api ──────────► Application ──► Domain
 │                   ▲
 └──► Infrastructure ┘
```

- **Domain:** entidades, value objects e exceções de domínio. Não referencia nenhum projeto nem pacote.
- **Application:** casos de uso e as portas que eles precisam (ex.: `IAssetRepository`, `IUnitOfWork`). Referencia só `Domain`.
- **Infrastructure:** EF Core, `AppDbContext`, migrations e implementação das portas. Referencia `Application`.
- **Api:** endpoints, contratos HTTP, Problem Details e composição da injeção de dependências. Referencia `Application` e `Infrastructure`.

A regra de dependência é garantida pelas referências entre projetos: o compilador recusa o código que a viola.

Dentro de cada camada, o código é organizado por feature, com o nome do módulo do mapa de capacidades (`Domain/Assets/`, `Application/Assets/`).

### DDD tático

- **Agregados com invariantes:** `Asset` é raiz de agregado. As regras (quantidade positiva, não vender acima da posição) ficam dentro dele. Entidades não têm setters públicos e são criadas por métodos de fábrica que validam. As entidades atuais ainda são anêmicas: essa regra passa a valer para `Asset` no módulo `assets` e para `Trade` no módulo `trades`, onde ela ganha regras.
- **Value objects** para conceitos com validação própria: ticker, dinheiro e quantidade.
- **Repositórios por agregado**, definidos como portas na `Application`, não um repositório genérico.
- **Erros de domínio** são exceções de domínio, convertidas em Problem Details (RFC 9457) por um único handler na Api.
- **Casos de uso** são classes simples, uma por caso de uso, injetadas por DI.

### O que fica de fora no V1

| Padrão | Por que não |
|---|---|
| MediatR | Indireção sem ganho: com poucos casos de uso, chamar a classe direto é mais claro e mais fácil de navegar |
| CQRS (modelos separados de leitura e escrita) | Leituras e escritas usam o mesmo modelo sem problema de desempenho nem de complexidade |
| AutoMapper | Mapeamento explícito (`AssetDto.From(asset)`) é curto e o compilador verifica |
| Repositório genérico sobre o EF | Esconde o que o EF já oferece e não expressa a linguagem do domínio |
| Biblioteca de Result | Exceções de domínio mais um handler central cobrem os casos do V1 |
| Testes de arquitetura (NetArchTest) | As referências entre projetos já impedem a dependência errada |

Se o projeto crescer a ponto de algum desses resolver um problema real, a adoção é registrada num novo ADR.

## Alternativas consideradas

| Alternativa | Por que não |
|---|---|
| Manter um projeto só, com pastas | Nada impede o `Domain` de usar EF ou ASP.NET; a separação depende só de disciplina |
| Vertical Slice Architecture | Boa opção para CRUD, mas o domínio aqui tem regras que se beneficiam de um modelo rico e isolado |
| Modelo anêmico com serviços | As regras ficariam espalhadas em serviços e poderiam ser contornadas alterando a entidade direto |

## Consequências

**Positivas**

- As regras de negócio ficam testáveis sem banco e sem HTTP.
- A direção das dependências é verificada pelo compilador.
- Cada módulo novo tem lugar definido em cada camada.

**Negativas / pontos de atenção**

- Mais projetos e mais arquivos do que num projeto único.
- Mapeamento entre entidade, DTO e contrato HTTP feito à mão.
- O EF Core precisa de configuração para entidades sem setters públicos e para value objects (campos privados, conversões).
