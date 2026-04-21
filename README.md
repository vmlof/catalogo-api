# CatalogoAPI - Gerenciamento de Produtos e Categorias

## 🚀 Tecnologias Utilizadas

- **Runtime:** .NET 10.0
- **Linguagem:** C#
- **Banco de Dados:** PostgreSQL
- **ORM:** Entity Framework Core
- **Documentação:** OpenAPI com **Scalar** para interface visual
- **Mapeamento:** Extension Methods para conversão de DTOs

---

## 📋 Pré-requisitos

Antes de começar, você precisará instalar as seguintes ferramentas em sua máquina:

1.  **[.NET SDK 10.0](https://dotnet.microsoft.com/download/dotnet/10.0):** Necessário para compilar e rodar a aplicação.
2.  **[PostgreSQL](https://www.postgresql.org/download/):** Banco de dados relacional.
3.  **Ferramentas do EF Core:** Para gerenciar as migrações do banco de dados.

---

## 🛠️ Passo a Passo para Configuração

### 1. Instalar as Ferramentas do Entity Framework Core
Abra o seu terminal (PowerShell ou CMD) e execute o seguinte comando para instalar as ferramentas globais do EF Core:

```bash
dotnet tool install --global dotnet-ef
```

*Nota: Se você já tiver instalado, pode atualizar com `dotnet tool update --global dotnet-ef`.*

### 2. Configurar o Banco de Dados (PostgreSQL)
Certifique-se de que o serviço do PostgreSQL está rodando. 

1. Localize o arquivo `CatalogoAPI/appsettings.json`.
2. Altere a `DefaultConnection` com as suas credenciais locais:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=5432;Database=CatalogDB;User Id=SEU_USUARIO;Password=SUA_SENHA;"
}
```

*Dica: Caso você não tenha criado um perfil novo no PostgreSQL, o usuário padrão é `postgres`.*

### 3. Aplicar as Migrações
Com o banco de dados configurado, você precisa criar as tabelas. Navegue até a pasta raiz do projeto no terminal e execute:

```bash
dotnet ef database update --project CatalogoAPI
```

Este comando lerá as migrações existentes na pasta `Migrations` e criará a estrutura no seu PostgreSQL.

---

## 🏃 Como Executar a Aplicação

1. No terminal, dentro da pasta do projeto, execute:
   ```bash
   dotnet run --project CatalogoAPI
   ```

2. A aplicação iniciará e você verá logs indicando as URLs (`https://localhost:7058` ou `http://localhost:5078`).

### Acessando a Documentação (Scalar)
A API utiliza o **Scalar**, uma interface moderna para testar seus endpoints.
- Com a aplicação rodando, acesse: `http://localhost:5078/scalar/v1` (ajuste a porta se necessário).

---

## 📂 Estrutura do Projeto

- **Models:** Entidades do banco de dados (`Product`, `Category`).
- **DTOs:** Objetos de transferência de dados para segurança e performance.
- **Context:** Configuração do Entity Framework (`AppDbContext`).
- **Repositories:** Camada de acesso direto ao banco de dados.
- **Services:** Camada de lógica de negócio.
- **Controllers:** Endpoints da API.

---

## 📑 Principais Endpoints

### Categorias (`/api/categories`)
- `GET /api/categories` - Lista todas as categorias.
- `GET /api/categories/{id}` - Obtém uma categoria específica.
- `POST /api/categories` - Cria uma nova categoria.
- `DELETE /api/categories/{id}` - Remove uma categoria.

### Produtos (`/api/products`)
- `GET /api/products` - Lista todos os produtos.
- `GET /api/products/{id}` - Obtém detalhes de um produto.
- `GET /api/products?categoryName={category}` - Lista todos os produtos de uma categoria.
- `POST /api/products` - Adiciona um novo produto.
- `DELETE /api/products/{id}` - Remove um produto.

---

## ⚙️ CORS (Cross-Origin Resource Sharing)
A API já está configurada para aceitar requisições de um frontend React rodando em `http://localhost:5173`. Caso precise alterar, verifique o arquivo `Program.cs`.

---
