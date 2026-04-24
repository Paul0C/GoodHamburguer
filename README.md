# GoodHamburguer

Teste técnico — sistema de pedidos de lanchonete.

- **Backend**: ASP.NET Core 10 (API), EF Core + SQL Server, CQRS com MediatR, FluentValidation.
- **Frontend**: Blazor WebAssembly (.NET 10).
- **Banco**: SQL Server 2022.

## Estrutura

O backend foi desenvolvido com base na Clean Architecture, promovendo separação de responsabilidades e baixo acoplamento. Foram aplicados os padrões CQRS para organização das operações e uma modelagem de domínio rico, concentrando as regras de negócio nas entidades.

```
src/
  Backend/
    GoodHamburguer.API/            # Web API
    GoodHamburguer.Application/    # Use case
    GoodHamburguer.Domain/         # Regras de negócio
    GoodHamburguer.InfraStructure/ # EF Core, repositories, migrations
  Frontend/
    GoodHamburguer/                # Blazor WASM
tests/
  Domain/                          # Testes unitários de domínio (xUnit + FluentAssertions)
```

## Pré-requisitos

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

## Rodar

```bash
docker compose up --build
```

## Acessar

| Serviço    | URL                             |
|------------|---------------------------------|
| Frontend   | <http://localhost:5019>         |
| Backend    | <http://localhost:5136>         |


## Rodar testes locais

```bash
dotnet test tests/tests.csproj
```

## Rodar localmente

🖥️ Rodando localmente

Caso queira rodar o projeto manualmente:

🔧 Backend (API)
1. Acesse a pasta do backend:

```bash
cd src/Backend/GoodHamburguer.API
```


2. Restaure os pacotes:

```bash
dotnet restore
```

3. Configure a connection string no appsettings.json apontando para seu SQL Server local.
4. Execute as migrations:

```bash
dotnet ef database update
```
5. Inicie a API:

```bash
dotnet run
```

A API estará disponível em algo como:

http://localhost:5136


🎨 Frontend (Blazor WebAssembly)
1. Acesse a pasta do frontend:

```bash
cd src/Frontend/GoodHamburguer
```

2. Restaure os pacotes:

```bash
dotnet restore
```

3. Inicie a aplicação:

```bash
dotnet run
```

O frontend estará disponível em:

http://localhost:5019