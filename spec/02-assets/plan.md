# Plano: assets — V1

Spec: [spec.md](spec.md) (aprovada em 2026-12-14)
Tasks: [tasks.md](tasks.md)

## Abordagem

A implementação vai de dentro para fora, mas cada task termina com o build verde e os testes passando. A primeira task torna o domínio rico e já ajusta o mapeamento do EF, porque mudar `Asset` sem ajustar o EF quebra a `Infrastructure`. Depois vêm os casos de uso, a persistência, a Api com o contrato de erros e os testes de ponta a ponta.

## Ordem e dependências

```
T1 Domain rico + mapeamento EF + Domain.Tests
 └─ T2 Application: portas, casos de uso, exceções, Application.Tests
     └─ T3 Infrastructure: repositório e unit of work
         └─ T4 Api: endpoints e contrato de erros
             └─ T5 Testes de integração
                 └─ T6 Contrato de erros nas convenções
```

Tudo é sequencial: cada camada usa a anterior.

## Checkpoints

| Depois de | Verificação |
|---|---|
| T1 | Build, `Domain.Tests` e `dotnet ef migrations has-pending-model-changes` sem diferença |
| T3 | Build e todos os testes |
| T5 | `dotnet test` completo (com Docker) pelo `executor-testes`, depois o `revisor` |

## Decisões tomadas no plano

- `Ticker` vira coluna com conversão de valor (`HasConversion`), sem schema novo. Como o valor é sempre normalizado em maiúsculas, o índice único existente já impede duplicados que diferem só na caixa.
- `Asset` ganha um construtor privado sem parâmetros só para o EF, além da fábrica `Create`.
- A coleção de operações fica num campo privado (`_trades`) exposto como `IReadOnlyCollection<Trade>`. `Trade` continua anêmico até o módulo `trades`.
- As configurações do EF saem do `OnModelCreating` para classes `IEntityTypeConfiguration` em `Persistence/Configurations/`, aplicadas com `ApplyConfigurationsFromAssembly`.
- O contrato de erros fica num `IExceptionHandler` da Api. `DomainValidationException` carrega o nome do campo, para gerar `errors` no Problem Details de validação (400).
- Enums trafegam como texto no JSON (`"Stock"`), com `JsonStringEnumConverter` configurado na Api. Um tipo desconhecido vira 400.
- O teste do 422 usa o mesmo `IStartupFilter` dos testes de erro do `foundation`, porque nenhum endpoint do `assets` produz `BusinessRuleException`.

## Riscos

| Risco | Mitigação |
|---|---|
| A conversão de valor do `Ticker` muda o modelo do EF e gera migration | Conferir `has-pending-model-changes` no fim da T1; o tipo da coluna precisa continuar `varchar(12)` |
| `ExistsAsync` comparando `Ticker` não ser traduzido para SQL | Comparar o value object inteiro (`a.Ticker == ticker`), que o EF traduz pela conversão; coberto pelo teste de integração do 409 |
| Corpo de requisição inválido (JSON quebrado, enum desconhecido) não sair como Problem Details | Teste de integração específico para tipo desconhecido |
