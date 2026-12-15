# B3 Tracker

## Fluxo de trabalho

- Tarefas não triviais começam em plan mode (Opus), com o plano aprovado antes de implementar.
- Use o subagente `explorador` para pesquisas amplas no repositório antes de planejar.
- Depois de implementar, use `executor-testes` para validar e `revisor` para a primeira revisão do diff.
- Spec-driven development: nada é implementado sem spec aprovada. Cada feature tem uma pasta numerada pela ordem de construção, `spec/<NN>-<módulo>/` (ex.: `spec/02-assets/`), com `spec.md`, `plan.md` e `tasks.md`, e o índice é `spec/capability-map.md`. Fluxo spec → plano → tasks → implementação, com aprovação do usuário entre cada fase. Mudança em módulo já entregue ganha uma delta spec.

## Regras de engenharia

Detalhes (comandos, estrutura, estilo, testes e limites) em `spec/conventions.md`.

- Clean Architecture: `Domain` não depende de nada; `Application` depende só de `Domain`; `Infrastructure` implementa as portas da `Application`; `Api` é o composition root. O frontend Next.js (`frontend/`) só consome a API, nunca o banco.
- DDD tático: invariantes ficam dentro dos agregados, sem setters públicos em entidades; value objects para conceitos com validação (ticker, dinheiro, quantidade).
- SOLID e Clean Code: um caso de uso por classe, dependências por interface (porta) e funções pequenas com nomes do domínio.
- Sem MediatR, CQRS, AutoMapper ou repositório genérico no V1 (ADR 0003).
- Toda regra de negócio nova chega com teste. O build não pode ter warnings.
- Commits em Conventional Commits. Só faça commit ou push quando o usuário pedir.

## Agent skills

### Issue tracker

Specs e tickets ficam nas pastas `spec/<NN>-<módulo>/` (tickets são itens do `tasks.md`), não no GitHub Issues. Veja `docs/agents/issue-tracker.md`.

### Triage labels

Os cinco papéis padrão (`needs-triage`, `needs-info`, `ready-for-agent`, `ready-for-human`, `wontfix`), registrados como sub-item `Triagem:` no ticket. Veja `docs/agents/triage-labels.md`.

### Domain docs

Single-context: `GLOSSARY.md` na raiz e ADRs em `docs/adr/`. Veja `docs/agents/domain.md`.
