# Plano: foundation — V1

Spec: [spec.md](spec.md) (aprovada em 2026-12-14)
Tasks: [tasks.md](tasks.md)

## Abordagem

Este módulo reorganiza o backend sem mudar comportamento, então cada task termina com o build verde e a migration íntegra. Primeiro vêm as decisões (ADRs), depois a configuração compartilhada da solução, depois a divisão em camadas (de dentro para fora: `Domain`, depois `Application` e `Infrastructure`), depois o que a `Api` expõe, os testes de integração e por fim o CI.

## Ordem e dependências

```
T1 ADRs ─────────────────────────────────────────────┐
T2 Directory.Build/Packages.props, .editorconfig     │
 └─ T3 projeto Domain                                │
     └─ T4 projetos Application e Infrastructure     │
         └─ T5 Api: Problem Details, health, Scalar  │
             └─ T6 testes de integração              │
                 └─ T7 CI + repositório público ◄────┘
```

T1 não depende de nada e pode ser feita a qualquer momento antes de T7. O resto é sequencial: cada camada só compila depois da anterior existir.

## Checkpoints

| Depois de | Verificação | Quem |
|---|---|---|
| T2 | `dotnet build` com 0 warnings e `dotnet format --verify-no-changes` | `executor-testes` |
| T4 | build + `dotnet ef database update` num banco vazio + `dotnet ef migrations has-pending-model-changes` sem diferença | `executor-testes` + manual |
| T6 | `dotnet test backend/B3Tracker.slnx` com Docker rodando | `executor-testes` |
| T7 | CI verde no primeiro push | GitHub Actions |

Depois de cada task: `revisor` sobre o diff e, em seguida, a sua revisão. Commit só quando você pedir, um por task, em Conventional Commits.

## Riscos

| Risco | Mitigação |
|---|---|
| Versões diferentes dos pacotes Microsoft 11.0.x geram o warning NU1605 (downgrade), que vira erro com `TreatWarningsAsErrors` | Central Package Management com todos os pacotes `Microsoft.*`/EF na mesma versão patch, alinhada com o que o `Npgsql.EntityFrameworkCore.PostgreSQL` exige |
| Mover as migrations de projeto quebra o vínculo com o `AppDbContext` (namespace nos atributos `[DbContext]` e no snapshot) | Atualizar namespaces e `using` dos três arquivos da migration; verificar com `has-pending-model-changes` e com `database update` num banco vazio |
| Ativar `TreatWarningsAsErrors` expõe warnings já existentes | Corrigir no T2, sem `#pragma` nem `NoWarn` |
| Testcontainers no Windows depende do Docker Desktop em modo Linux | Pré-requisito documentado; no CI o runner `ubuntu-latest` já tem Docker |
| Testar o 500 com Problem Details sem expor endpoint de teste na Api | A factory de teste registra um `IStartupFilter` com um middleware que lança exceção num caminho só de teste |
| CI não pode ser testado antes de o repositório existir | T7 termina só com o primeiro push verde; até lá a task fica aberta |

## Decisões tomadas no plano

- Central Package Management (`Directory.Packages.props`): com 5 projetos, evita versões divergentes do mesmo pacote. Vai ser registrado na spec como parte da estrutura.
- O `AssetsEndpoints.cs` vazio é apagado no T5. O módulo `assets` recria o arquivo com conteúdo.
- O registro de DI de cada camada fica numa extensão própria (`AddInfrastructure`), chamada pelo `Program.cs`. `Application` só ganha a sua quando tiver o primeiro caso de uso.
