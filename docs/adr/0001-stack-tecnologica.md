# 0001. Stack tecnológica

- **Data:** 2026-12-01
- **Status:** Aceita (parcialmente substituída pelo [ADR 0002](0002-frontend-nextjs.md): seção "Frontend")

## Contexto

O b3-tracker é uma aplicação para acompanhar investimentos na B3: registro de operações de compra e venda, cálculo de posição e preço médio por ativo e, futuramente, cotações, proventos e apuração de imposto de renda.

Fatores que pesam na escolha:

- Os dados são relacionais (ativos, operações, proventos) e os cálculos financeiros exigem consistência e precisão decimal.
- O desenvolvimento local acontece em Windows, com Docker Desktop disponível.
- O projeto tem uma pessoa desenvolvendo, então a stack precisa ser produtiva, bem documentada e simples de subir do zero.

## Decisão

### Backend: .NET / C#

- ASP.NET Core Web API no .NET 11 (STS), em `backend/`. A versão STS foi escolhida no lugar do .NET 10 (LTS) porque ambas têm suporte até nov/2028 e a 11 traz os recursos mais recentes. A versão do SDK fica fixada em `backend/global.json`.
- Acesso a dados com Entity Framework Core e o provider `Npgsql.EntityFrameworkCore.PostgreSQL`.
- Schema do banco versionado com migrations do EF Core.
- Valores monetários e quantidades fracionárias usam `decimal` no C# e `numeric` no Postgres, nunca `float`/`double`.

### Frontend: React + TypeScript com Vite

> Substituída pelo [ADR 0002](0002-frontend-nextjs.md): o frontend passa a ser Next.js com TypeScript.

- SPA em `frontend/`, criada com Vite no template React + TypeScript.
- Comunicação com o backend via HTTP/JSON.

### Banco de dados: PostgreSQL 17 via Docker Compose

- Imagem oficial `postgres:17`, definida em `docker-compose.yaml`.
- Dados persistidos no volume nomeado `postgres_data`.
- Healthcheck com `pg_isready`; porta `5432` exposta para o host.
- Usuário, senha e banco são criados pela imagem na primeira inicialização, a partir de `POSTGRES_USER`, `POSTGRES_PASSWORD` e `POSTGRES_DB`.

### Configuração e segredos

- `.env` guarda os valores reais e é ignorado pelo git.
- `.env.example` é versionado, contém apenas placeholders e serve de modelo para quem clona o repositório.
- No backend, a connection string vem de user-secrets (desenvolvimento) ou variáveis de ambiente, nunca de um `appsettings.json` versionado.

## Alternativas consideradas

| Camada   | Alternativa          | Por que não                                                                                  |
|----------|----------------------|----------------------------------------------------------------------------------------------|
| Backend  | Node.js / TypeScript | Unificaria a linguagem com o frontend, mas o ecossistema de ORM e o suporte a `decimal` são menos maduros que EF Core + C#. |
| Backend  | Python (FastAPI)     | Boa produtividade, mas tipagem opcional e menor familiaridade com o ecossistema.             |
| Frontend | Angular              | Mais pesado e opinativo do que o necessário para um app desse tamanho.                       |
| Frontend | Blazor               | Manteria tudo em C#, mas tem ecossistema de componentes e bibliotecas de gráficos menor que o do React. |
| Banco    | SQLite               | Simples, mas limitado em tipos, concorrência e funções analíticas úteis para relatórios.     |
| Banco    | SQL Server           | Funciona bem com .NET, mas a imagem é mais pesada e o licenciamento é mais restrito que o do Postgres. |

## Consequências

**Positivas**

- Tipagem forte nas duas pontas (C# e TypeScript).
- Ecossistemas maduros e bem documentados (ASP.NET Core, EF Core, React, Vite).
- PostgreSQL é gratuito, robusto e tem bom suporte a `numeric` e consultas analíticas.
- O ambiente de banco sobe com um único `docker compose up -d`, igual em qualquer máquina.

**Negativas / pontos de atenção**

- Duas linguagens e dois toolchains (`dotnet` e `npm`) para manter.
- O Docker Desktop precisa estar rodando para o banco funcionar localmente.
- As credenciais do `.env` só são aplicadas quando o volume é criado. Trocar a senha depois exige `docker compose down -v`, que apaga os dados.
