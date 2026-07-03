# Controle de Gastos Residenciais

Sistema de controle de gastos residenciais com cadastro de pessoas, cadastro de
transações (receitas/despesas) e consulta de totais.

- **Back-end:** .NET 8 (ASP.NET Core Web API) + Entity Framework Core + SQLite
- **Front-end:** React + TypeScript (Vite)
- **Persistência:** banco de dados SQLite (`gastos.db`), gerado automaticamente
  na primeira execução da API. Os dados continuam salvos mesmo após fechar a aplicação.

## Estrutura do projeto

```
GastosResidenciais/
├── backend/
│   └── GastosResidenciais.Api/
│       ├── Controllers/     # Endpoints da API (Pessoas, Transacoes, Totais)
│       ├── Models/          # Entidades de domínio (Pessoa, Transacao, TipoTransacao)
│       ├── DTOs/            # Objetos de entrada/saída da API
│       └── Data/            # DbContext (EF Core)
└── frontend/
    └── src/
        ├── components/      # PessoasTab, TransacoesTab, TotaisTab
        ├── api.ts           # Camada de comunicação com a API
        └── types.ts         # Tipos TypeScript compartilhados
```

## Como executar

### 1. Back-end (API)

Pré-requisito: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado.

```bash
cd backend/GastosResidenciais.Api
dotnet restore
dotnet run
```

A API sobe em `http://localhost:5000` (Swagger disponível em `http://localhost:5000/swagger`).
Na primeira execução, o arquivo `gastos.db` (SQLite) é criado automaticamente na
pasta do projeto — não é necessário rodar migrations manualmente.

### 2. Front-end (React)

Pré-requisito: [Node.js 18+](https://nodejs.org/).

```bash
cd frontend
npm install
npm run dev
```

A aplicação sobe em `http://localhost:5173` e já está configurada para
conversar com a API em `http://localhost:5000`.

> Importante: inicie o back-end antes do front-end, pois a interface depende da API.

## Regras de negócio implementadas

- **Pessoas:** criação, listagem e exclusão. Identificador gerado automaticamente (GUID).
- **Exclusão em cascata:** ao deletar uma pessoa, todas as suas transações são
  apagadas junto (configurado via `DeleteBehavior.Cascade` no EF Core).
- **Transações:** criação e listagem (sem edição/exclusão, conforme especificação).
- **Validação de pessoa existente:** o `PessoaId` informado numa transação
  precisa existir no cadastro de pessoas, senão a API rejeita a criação.
- **Menores de idade:** pessoas com menos de 18 anos só podem ter transações
  do tipo Despesa; tentativas de cadastrar Receita são bloqueadas pela API
  (e o front-end já trava a opção na interface como reforço visual).
- **Totais:** para cada pessoa, soma de receitas, soma de despesas e saldo
  (receitas − despesas); ao final, total geral somando todas as pessoas.

## Principais endpoints da API

| Método | Rota                  | Descrição                                   |
|--------|-----------------------|----------------------------------------------|
| GET    | `/api/pessoas`        | Lista todas as pessoas                        |
| POST   | `/api/pessoas`        | Cria uma pessoa (`{ nome, idade }`)           |
| DELETE | `/api/pessoas/{id}`   | Remove uma pessoa (e suas transações)         |
| GET    | `/api/transacoes`     | Lista todas as transações                     |
| POST   | `/api/transacoes`     | Cria uma transação (`{ descricao, valor, tipo, pessoaId }`) |
| GET    | `/api/totais`         | Retorna totais por pessoa + total geral       |
