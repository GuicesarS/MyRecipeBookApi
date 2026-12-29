# 🍳 My Recipe Book API

🇧🇷 Português · [🇺🇸 English](./README.en.md)

[![CI](https://github.com/GuicesarS/MyRecipeBookApi/actions/workflows/ci.yml/badge.svg)](https://github.com/GuicesarS/MyRecipeBookApi/actions/workflows/ci.yml)


## 📖 Sobre o Projeto
O **My Recipe Book API** é uma aplicação desenvolvida em **.NET 8** para quem ama cozinhar e compartilhar receitas.  
A ideia é simples: permitir que usuários cadastrem suas receitas, organizem ingredientes e instruções, e tornem a experiência culinária mais prática e divertida.

---

## 🚀 Funcionalidades
- 👤 **Cadastro de Usuários**: registro com nome, email e senha  
- 🍲 **Gerenciamento de Receitas**: criar, editar, excluir e filtrar receitas  
- 📸 **Upload de Imagem**: ilustre suas receitas com fotos  
- 🔑 **Login com Google**: autenticação via conta Google  
- 🤖 **Integração com GoogleAI - Gemini**: geração de receitas a partir de ingredientes fornecidos  
- 📩 **Mensageria**: Service Bus (Queue) para gerenciar exclusão de contas  
- 🔐 **Segurança**: autenticação com JWT & Refresh Token  

---

## 🛠️ Tecnologias Utilizadas
- **.NET 8**  
- **Entity Framework Core**  
- **SQLServer**  
- **Swagger**  
- **Docker**  
- **Azure DevOps & Pipelines**  
- **FluentValidation**  
- **GitFlow**  

---

## 🏗️ Arquitetura
- 📐 **DDD & SOLID**: design modular e sustentável  
- 🔄 **Injeção de Dependências**: modularidade e testabilidade  
- 🧪 **Testes Unitários e de Integração**: garantia de qualidade  
- 🌱 **Migrações de Banco de Dados**: evolução controlada do schema  

| Pasta | Conteúdo |
| --- | --- |
| `src/Backend/MyRecipeBook.API` | Controllers, filtros e configuração da API |
| `src/Backend/MyRecipeBook.Application` | Casos de uso e validações |
| `src/Backend/MyRecipeBook.Domain` | Entidades e contratos |
| `src/Backend/MyRecipeBook.Infrastructure` | Acesso a dados e serviços externos |
| `src/Shared` | Requests, responses e exceções |
| `tests` | Testes de casos de uso, validadores e integração da API |

---

## ⚡ Getting Started
### 📥 Instalação
```bash
git clone https://github.com/GuicesarS/MyRecipeBookApi
```

Configure os segredos com `dotnet user-secrets` (ou variáveis de ambiente, por exemplo `Settings__Jwt__SigningKey`). As chaves disponíveis estão em `appsettings.Example.json`. **Nunca faça commit de credenciais reais.**

```bash
cd src/Backend/MyRecipeBook.API
dotnet user-secrets set "Settings:Jwt:SigningKey" "<chave aleatória com pelo menos 32 caracteres>"
cd ../../..
```

Em desenvolvimento, a API usa o SQL Server local com autenticação do Windows. Para outro servidor, defina também `ConnectionStrings:Connection`.

```bash
dotnet run --project src/Backend/MyRecipeBook.API
```

### 🧪 Testes
Os testes não precisam de banco de dados nem de serviços externos:
```bash
dotnet test MyRecipeBook.sln
```

---
