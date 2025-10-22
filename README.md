# EscolaAPI

API de exemplo para gerenciar alunos, mensalidades e notas.

## Como rodar com Docker

1. Ajuste connection string em appsettings.json para apontar para um SQL Server acessível pelo container (ou use uma string para um SQL externo).
2. Build da imagem:
   docker build -t escolaapi .
3. Rodar container:
   docker run -d -p 5000:80 --name escolaapi escolaapi

A API ficará exposta em http://localhost:5000
