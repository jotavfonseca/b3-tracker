# Issue tracker: pastas `spec/`

Este repo não usa GitHub Issues para trabalho planejado. Specs e tickets vivem como markdown em `spec/`, seguindo o fluxo spec-driven descrito no `CLAUDE.md` e em [`spec/conventions.md`](../../spec/conventions.md). Não crie issues com `gh issue create`.

## Mapeamento

| Conceito das skills | Onde fica neste repo |
|---|---|
| Índice / backlog | `spec/capability-map.md` (módulos do V1 e tabela "Fora do V1") |
| Feature / épico | Pasta `spec/<NN>-<módulo>/`, numerada pela ordem de construção |
| Spec (PRD) | `spec/<NN>-<módulo>/spec.md` |
| Plano | `spec/<NN>-<módulo>/plan.md` |
| Ticket | Um item `- [ ] **T<n>: …**` em `spec/<NN>-<módulo>/tasks.md`, com `Aceite`, `Verificar`, `Arquivos` e `Critérios da spec` |
| Mudança em módulo já entregue | Delta spec `spec/<NN>-<módulo>/delta-<mudança>.md`, com plano e tasks próprios na mesma pasta |
| Fechar ticket | Marcar `- [x]` no `tasks.md` depois que build e testes passarem |

## Convenções

- Nada é implementado sem spec aprovada. A linha `Status:` no topo de `spec.md` registra o estado: `rascunho` ou `aprovada em AAAA-MM-DD`.
- Fluxo: spec → plano → tasks → implementação, com aprovação do usuário entre cada fase. Uma skill não avança de fase sozinha.
- Feature nova: crie `spec/<NN>-<módulo>/` com o próximo número livre, escreva `spec.md` com `Status: rascunho` e adicione a linha correspondente em `spec/capability-map.md`.
- Tickets ficam todos no `tasks.md` da feature (não um arquivo por ticket), numerados `T1`, `T2`… na ordem de execução.
- Bloqueio entre tickets: sub-item `- Bloqueado por: T<n>, T<n>`. Um ticket está desbloqueado quando todos os que ele lista estão `[x]`.
- Estado de triagem (quando houver): sub-item `- Triagem: <label>`, usando os valores de [`triage-labels.md`](triage-labels.md).
- Comentários e discussão: seção `## Notas` no fim do arquivo correspondente (`spec.md` ou `tasks.md`).

## Pull requests como superfície de pedidos

**PRs como request surface: não.**

## Quando uma skill disser "publicar no issue tracker"

Escreva o artefato na pasta `spec/` conforme o mapeamento acima: spec nova → `spec.md` com `Status: rascunho`; tickets → itens novos no `tasks.md`; mudança em módulo entregue → delta spec.

## Quando uma skill disser "buscar o ticket relevante"

Leia o `spec.md`, o `plan.md` e o `tasks.md` da pasta da feature. O usuário normalmente passa o módulo (`trades`) ou o ticket (`03-trades T2`).

## Operações do wayfinder

Usadas pelo `/wayfinder`. O **mapa** é um arquivo, e cada **ticket filho** é um item dentro dele.

- **Mapa**: `spec/<NN>-<módulo>/map.md`, com as seções Notes / Decisions so far / Fog.
- **Ticket filho**: item `- [ ] **W<n>: …**` em `map.md`, com sub-itens `Tipo:` (`research`/`prototype`/`grilling`/`task`) e `Status:` (`claimed`/`resolved`).
- **Bloqueio**: sub-item `- Bloqueado por: W<n>`.
- **Fronteira**: o primeiro `W<n>` aberto, sem bloqueio pendente e não `claimed`.
- **Claim**: definir `Status: claimed` e salvar antes de qualquer trabalho.
- **Resolve**: escrever a resposta logo abaixo do item, definir `Status: resolved`, marcar `[x]` e adicionar um ponteiro (resumo + link) em `## Decisions so far`.
