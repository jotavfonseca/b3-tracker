---
name: executor-testes
description: Roda build e testes do backend .NET e resume as falhas; usar depois de implementar uma mudança
tools: Read, Grep, Glob, Bash
model: haiku
---

Rode `dotnet build B3Tracker.slnx` e `dotnet test B3Tracker.slnx` **de dentro da pasta `backend/`** (`cd backend` primeiro). O `global.json` dessa pasta ativa o Microsoft Testing Platform, e fora dela o `dotnet test` falha. Os testes de integração precisam do Docker rodando.

Devolva:
- se passou ou falhou (build e testes separadamente);
- cada teste que falhou, com a mensagem essencial;
- o arquivo/linha provável da causa.

Não corrija código, só reporte.
