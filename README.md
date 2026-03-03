# ✅ TodoList API

API REST desenvolvida com **.NET 8**, **ASP.NET Core**, **Entity Framework Core** e **MySQL**, com foco em boas práticas de organização, separação de camadas e uso de métodos assíncronos para evitar bloqueio de threads.

---

## 🚀 Tecnologias Utilizadas

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- MySQL
- Swagger (OpenAPI)
- Migrations
- dotnet user-secrets
- C#

---

## 📂 Estrutura do Projeto

O projeto foi organizado separando responsabilidades:

- **Models** → Entidades do domínio  
- **DTOs** → Objetos de transferência de dados  
- **Data** → Contexto do banco de dados (DbContext)  
- **Controllers** → Endpoints da API  

Essa separação reduz acoplamento e facilita manutenção e evolução do projeto.

---

## ⚙️ Configuração do Banco de Dados

⚠️ **A connection string não está versionada no repositório.**

Para proteger informações sensíveis, utilize o `dotnet user-secrets`.

### 1️⃣ Inicializar o user-secrets

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=localhost;port=3306;database=TodoListDb;user=SEU_USUARIO;password=SUA_SENHA"
dotnet ef database update
```

## 🧠 Boas Práticas Aplicadas

- Uso de **métodos assíncronos (async/await)** para evitar bloqueio de threads e melhorar a escalabilidade da aplicação.
- Paginação no endpoint de listagem utilizando parâmetros `skip` e `take`.
- Separação entre entidade (Model) e objeto de transferência (DTO).
- Implementação de **soft delete** utilizando o campo `DeletedAt`.
- Organização do desenvolvimento por meio de **branches separadas para cada feature**.
- Uso de **migrations** para versionamento e controle da estrutura do banco de dados.

---

## 📌 Endpoints

Base URL:

```
/Todo
```

---

### 🔍 GET /Todo?skip={skip}&take={take}

Retorna lista paginada de tarefas ativas.

Exemplo:

```
GET /Todo?skip=0&take=10
```

---

### 🔍 GET /Todo/{id}

Retorna uma tarefa específica pelo ID.

---

### ➕ POST /Todo

Cria uma nova tarefa.

Body:

```json
{
  "name": "Estudar .NET",
  "description": "Praticar async/await e EF Core"
}
```

---

### ✏️ PUT /Todo/{id}

Atualiza nome e descrição da tarefa.

---

### 🗑️ DELETE /Todo/{id}

Realiza exclusão lógica (soft delete).

---

### ▶️ PATCH /finish/{id}

Marca a tarefa como **Finished**.

---

### 🔄 PATCH /start/{id}

Marca a tarefa como **InProgress**.

---

## 📖 Swagger

A API utiliza Swagger para documentação automática.

Após executar o projeto, acesse:

```
https://localhost:{porta}/swagger
```

---

## ▶️ Como Executar o Projeto

1. Clonar o repositório  
2. Configurar o `dotnet user-secrets`  
3. Executar as migrations  
4. Rodar a aplicação:

```bash
dotnet run
```

---

## 🎯 Objetivo do Projeto

Este projeto foi desenvolvido para consolidar fundamentos importantes do desenvolvimento Back-End:

- Persistência com Entity Framework Core
- Configuração segura de ambiente
- Estruturação de API REST
- Uso de métodos assíncronos
- Organização profissional do fluxo de desenvolvimento
