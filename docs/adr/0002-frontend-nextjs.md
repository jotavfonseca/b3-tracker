# 0002. Frontend com Next.js

- **Data:** 2026-12-14
- **Status:** Aceita
- **Substitui:** a seção "Frontend" do [ADR 0001](0001-stack-tecnologica.md)

## Contexto

O ADR 0001 escolheu uma SPA em React + TypeScript criada com Vite. Nenhum código de frontend foi escrito desde então.

O b3-tracker passou a ter também o papel de portfólio: além de funcionar, precisa mostrar práticas e tecnologias usadas no mercado. Next.js é um dos frameworks React mais usados em projetos profissionais, e por isso é a escolha do projeto. Ele traz roteamento, renderização no servidor e uma estrutura de projeto definida, coisas que numa SPA com Vite seria preciso montar à mão.

A regra de negócio (preço médio, posição, validação de operações) fica no backend .NET ([ADR 0003](0003-clean-architecture-ddd.md)). Se o frontend também acessasse o banco, essa regra passaria a existir em dois lugares.

## Decisão

- Frontend em **Next.js com TypeScript e App Router**, em `frontend/`. A versão estável mais recente no momento da criação fica fixada no `package.json`.
- O Next.js **só consome a API .NET** via HTTP/JSON. Ele não acessa o Postgres, não usa ORM e não tem regra de negócio. Server Components e Server Actions podem chamar a API, nunca o banco.
- A URL da API vem de variável de ambiente, nunca fixa no código.
- As bibliotecas do frontend (UI, estado de servidor, formulários, testes) são definidas na spec do módulo `web-ui`, ainda a escrever.

## Alternativas consideradas

| Alternativa | Por que não |
|---|---|
| Manter React + Vite (ADR 0001) | Funciona, mas exige montar roteamento e estrutura à mão, e mostra menos do que o mercado procura |
| Next.js full stack, com Prisma acessando o Postgres | Duplicaria a regra de negócio entre TypeScript e C# e criaria dois donos do schema |
| Angular | Já descartado no ADR 0001: mais pesado e opinativo do que o necessário |

## Consequências

**Positivas**

- Roteamento, layouts e renderização no servidor prontos.
- Tecnologia alinhada com o que as vagas pedem.
- A regra de negócio continua em um só lugar, o backend.

**Negativas / pontos de atenção**

- Usando renderização no servidor, o frontend deixa de ser um site estático e precisa de um servidor Node para rodar.
- Em desenvolvimento passam a ser dois servidores (API .NET e Next.js). Chamadas feitas no navegador exigem CORS configurado na API.
- O App Router tem mais conceitos (Server e Client Components, cache) do que uma SPA simples.
