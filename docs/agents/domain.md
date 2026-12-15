# Docs de domínio

Como as skills de engenharia devem consumir a documentação de domínio deste repo ao explorar o código. Layout: **single-context**.

## Antes de explorar, leia

- **`GLOSSARY.md`** na raiz do repo.
- **`docs/adr/`**: os ADRs que tocam a área em que você vai trabalhar (hoje: 0001 stack, 0002 frontend Next.js, 0003 Clean Architecture + DDD tático).
- **`spec/conventions.md`** e a `spec.md` do módulo afetado: as specs são a fonte das regras de negócio.

Se algum desses arquivos não existir, **siga em silêncio**. Não aponte a ausência nem sugira criá-los de antemão. A skill `/domain-modeling` (via `/grill-with-docs` e `/improve-codebase-architecture`) cria o `GLOSSARY.md` e novos ADRs conforme termos e decisões forem resolvidos.

## Estrutura

```
/
├── GLOSSARY.md
├── docs/adr/
│   ├── 0001-stack-tecnologica.md
│   ├── 0002-frontend-nextjs.md
│   └── 0003-clean-architecture-ddd.md
├── spec/
└── backend/src/
```

## Use o vocabulário do glossário

Ao nomear um conceito de domínio (título de ticket, proposta de refactor, hipótese, nome de teste), use o termo definido no `GLOSSARY.md` e nas specs (ativo, operação, posição, preço médio, ticker…). Não troque por sinônimos que o glossário evita.

Se o conceito não estiver no glossário, isso é um sinal: ou você está inventando linguagem que o projeto não usa (reconsidere), ou há uma lacuna real (anote para o `/domain-modeling`).

## Sinalize conflitos com ADRs

Se a sua saída contradiz um ADR existente, diga isso explicitamente em vez de passar por cima:

> _Contradiz o ADR 0003 (sem MediatR no V1), mas vale reabrir porque…_
