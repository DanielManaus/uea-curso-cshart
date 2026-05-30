# LivrariaOnline API

Projeto final do modulo de C# da UEA: uma API REST de livraria online feita com ASP.NET Core, .NET 8, PostgreSQL, Entity Framework Core, JWT, DTOs, services e repositories.

## Equipe

- Thiago Serra Andrade Leite
- Daniel Oliveira da Silva
- Leandro Henrique de Souza Carrascosa
- Glaydson de Oliveira Araujo

## Requisitos atendidos

- API REST em ASP.NET Core e .NET 8.
- PostgreSQL como banco de dados.
- Entity Framework Core com provider Npgsql.
- Autenticacao com JWT Bearer Token.
- Senhas armazenadas com hash, nao em texto puro.
- Solution separada em `API`, `Application`, `Domain`, `Infrastructure` e `Exceptions`.
- DTOs para entrada e saida de dados.
- Services/casos de uso com regras de negocio fora dos controllers.
- Repositories e `DbContext` na camada `Infrastructure`.
- Swagger/OpenAPI habilitado para demonstracao.
- Docker Compose para subir o PostgreSQL.
- Arquivo `.http` e roteiro no README para testes manuais.

## Estrutura

```text
LivrariaOnline/
  LivrariaOnline.sln
  LivrariaOnline.API/
  LivrariaOnline.Application/
  LivrariaOnline.Domain/
  LivrariaOnline.Exceptions/
  LivrariaOnline.Infrastructure/
  livraria-db/
```

Fluxo da arquitetura:

```text
Cliente / Swagger / Postman
        -> LivrariaOnline.API
        -> LivrariaOnline.Application
        -> LivrariaOnline.Domain
        -> LivrariaOnline.Infrastructure
        -> PostgreSQL
```

Responsabilidade de cada projeto:

- `LivrariaOnline.API`: controllers, Swagger, JWT, middleware e `Program.cs`.
- `LivrariaOnline.Application`: DTOs, interfaces e services/casos de uso.
- `LivrariaOnline.Domain`: entidades, enum e contratos de repositories.
- `LivrariaOnline.Infrastructure`: `DbContext`, EF Core, repositories e ADO.NET.
- `LivrariaOnline.Exceptions`: excecoes customizadas e modelo padronizado de erro.

## Pre-requisitos

- .NET SDK 8 instalado.
- Docker Desktop ou Docker Engine com Docker Compose.
- Git, caso o projeto seja enviado por repositorio.
- Visual Studio, Visual Studio Code ou Rider para abrir o codigo.

## Como executar

Abra o terminal na pasta `LivrariaOnline`, onde esta o arquivo `LivrariaOnline.sln`.

1. Suba o PostgreSQL:

```powershell
cd .\livraria-db
docker compose up -d
cd ..
```

2. Restaure os pacotes:

```powershell
dotnet restore .\LivrariaOnline.sln
```

3. Compile o projeto:

```powershell
dotnet build .\LivrariaOnline.sln
```

4. Execute a API:

```powershell
dotnet run --project .\LivrariaOnline.API\LivrariaOnline.API.csproj --urls http://localhost:5164
```

5. Abra o Swagger no navegador:

```text
http://localhost:5164/swagger
```

## Banco de dados

O Docker Compose expõe o PostgreSQL em `localhost:5433` para evitar conflito com outras instalacoes locais de PostgreSQL.

Connection string usada pela API:

```text
Host=localhost;Port=5433;Database=livrariaonline_db;Username=livraria_user;Password=livraria_password
```

O metodo documentado para criar o banco e as tabelas e o script:

```text
livraria-db/init/01-create-tables.sql
```

Esse script e executado automaticamente pelo container PostgreSQL na primeira criacao do volume Docker.

O banco tambem recebe uma carga inicial de catalogo pelo script:

```text
livraria-db/init/02-seed-catalog.sql
```

Essa carga cria autores, categorias e 18 livros reais com ISBNs e precos em reais para demonstracao. Os precos sao fixos para manter a apresentacao previsivel; eles nao representam cotacao em tempo real de nenhuma loja.

Se o banco ja estava criado antes desse arquivo existir, aplique a carga sem apagar seus usuarios:

```powershell
cd .\livraria-db
Get-Content .\init\02-seed-catalog.sql | docker exec -i livrariaonline-postgres psql -U livraria_user -d livrariaonline_db
cd ..
```

Se precisar recriar o banco do zero durante testes:

```powershell
cd .\livraria-db
docker compose down -v
docker compose up -d
cd ..
```

## Autenticacao

Endpoints publicos:

- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/books`
- `GET /api/books/{id}`
- `GET /api/authors`
- `GET /api/categories`

Endpoints protegidos por JWT:

- `GET /api/auth/me`
- criacao, edicao e exclusao de livros
- criacao de autores e categorias
- criacao e consulta de pedidos
- relatorio de livros mais vendidos

Depois do login, copie o token retornado e use no Swagger em `Authorize` no formato:

```text
Bearer seu_token
```

## Principais endpoints

- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/auth/me`
- `POST /api/authors`
- `GET /api/authors`
- `GET /api/authors/{id}`
- `POST /api/categories`
- `GET /api/categories`
- `GET /api/categories/{id}`
- `POST /api/books`
- `GET /api/books`
- `GET /api/books/{id}`
- `GET /api/books?authorId=1`
- `GET /api/books?categoryId=1`
- `PUT /api/books/{id}`
- `DELETE /api/books/{id}`
- `POST /api/orders`
- `GET /api/orders/mine`
- `GET /api/orders/{id}`
- `GET /api/reports/top-selling-books?limit=5`

## Roteiro rapido de teste no Swagger

1. Registrar usuario em `POST /api/auth/register`.
2. Fazer login em `POST /api/auth/login`.
3. Copiar o token retornado.
4. Clicar em `Authorize` no Swagger e informar `Bearer seu_token`.
5. Criar autor em `POST /api/authors`.
6. Criar categoria em `POST /api/categories`.
7. Criar livro em `POST /api/books` ou usar um livro que ja veio na carga inicial.
8. Listar livros em `GET /api/books`.
9. Criar pedido em `POST /api/orders`.
10. Ver pedidos do usuario em `GET /api/orders/mine`.
11. Ver relatorio em `GET /api/reports/top-selling-books?limit=5`.

O arquivo `LivrariaOnline.API/LivrariaOnline.API.http` tambem pode ser usado no Visual Studio ou no VS Code com extensao REST Client para executar as mesmas chamadas.

## Exemplos de JSON para teste

Registrar usuario:

```json
{
  "name": "Maria Silva",
  "email": "maria@email.com",
  "password": "123456"
}
```

Criar autor:

```json
{
  "name": "Machado de Assis",
  "biography": "Autor brasileiro do Realismo."
}
```

Criar categoria:

```json
{
  "name": "Literatura Brasileira",
  "description": "Livros de autores brasileiros."
}
```

Criar livro:

```json
{
  "title": "Clean Architecture",
  "isbn": "9780134494166",
  "description": "Livro sobre arquitetura de software e organizacao de sistemas.",
  "price": 149.90,
  "stockQuantity": 10,
  "authorId": 1,
  "categoryId": 1
}
```

Criar pedido:

```json
{
  "items": [
    {
      "bookId": 1,
      "quantity": 2
    }
  ]
}
```

## Onde EF Core e usado

O EF Core e usado na camada `Infrastructure`:

- `Data/LivrariaDbContext.cs`
- `Data/Repositories/EFCUserRepository.cs`
- `Data/Repositories/EFCAuthorRepository.cs`
- `Data/Repositories/EFCCategoryRepository.cs`
- `Data/Repositories/EFCBookRepository.cs`
- `Data/Repositories/EFCOrderRepository.cs`
- `Data/EFCUnitOfWork.cs`

Ele faz o CRUD principal, valida relacionamentos, executa consultas LINQ e persiste pedidos no PostgreSQL.

## Onde ADO.NET e usado

O endpoint `GET /api/reports/top-selling-books` usa ADO.NET com `NpgsqlConnection`, `NpgsqlCommand` e `NpgsqlDataReader` no arquivo:

```text
LivrariaOnline.Infrastructure/Data/Repositories/NpgsqlReportRepository.cs
```

Esse endpoint demonstra SQL manual parametrizado, seguindo o conteudo das aulas de ADO.NET.

## Por que DTOs, services e repositories

DTOs evitam expor entidades diretamente nos contratos HTTP e deixam entrada/saida mais controladas.

Services concentram regras de negocio, como validar duplicidade, verificar estoque, criar pedidos e gerar respostas.

Repositories isolam o acesso ao banco, deixando controllers e services sem SQL direto e sem dependencia de detalhes do PostgreSQL.

## Preparacao para envio e apresentacao

Antes de enviar para o grupo ou professor:

- Confirme que o projeto compila com `dotnet build .\LivrariaOnline.sln`.
- Suba o banco com `docker compose up -d`.
- Abra o Swagger e execute o roteiro rapido de teste.
- Envie o projeto por repositorio Git, conforme solicitado no PDF do trabalho.
- Nao inclua pastas geradas como `bin/` e `obj/` no commit.

Para apresentar, demonstre nesta ordem: arquitetura da solution, carga inicial de livros, cadastro/login, uso do token JWT, listagem do catalogo, criacao de pedido e relatorio de livros mais vendidos.

## Problemas comuns

Se `docker` nao for reconhecido, instale/abra o Docker Desktop e tente novamente.

Se a API nao conectar no banco, confira se o container esta ativo e se a porta `5433` esta livre.

Se o Swagger nao abrir, confirme que a API esta rodando em `http://localhost:5164` e que o ambiente esta em `Development`.
