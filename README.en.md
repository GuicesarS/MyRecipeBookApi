# 🍳 My Recipe Book API

[🇧🇷 Português](./README.md) · 🇺🇸 English

[![CI](https://github.com/GuicesarS/MyRecipeBookApi/actions/workflows/ci.yml/badge.svg)](https://github.com/GuicesarS/MyRecipeBookApi/actions/workflows/ci.yml)

A **.NET 8** REST API for people who love cooking: register your recipes, organise ingredients and instructions, and generate new ideas from the ingredients you have.

## Features

- User registration and login, with JWT and refresh tokens
- Google login
- Create, edit, delete and filter recipes, with a cover image
- Recipe generation with Google Gemini from a list of ingredients
- Account deletion processed asynchronously through an Azure Service Bus queue

## Tech stack

- .NET 8, ASP.NET Core, Entity Framework Core, FluentValidation
- SQL Server, with FluentMigrator migrations
- Swagger, Docker, GitHub Actions, Azure DevOps Pipelines

## Structure

| Folder | Content |
| --- | --- |
| `src/Backend/MyRecipeBook.API` | Controllers, filters and API configuration |
| `src/Backend/MyRecipeBook.Application` | Use cases and validation |
| `src/Backend/MyRecipeBook.Domain` | Entities and contracts |
| `src/Backend/MyRecipeBook.Infrastructure` | Data access and external services |
| `src/Shared` | Requests, responses and exceptions |
| `tests` | Use case, validator and API integration tests |

## Getting started

```bash
git clone https://github.com/GuicesarS/MyRecipeBookApi
cd MyRecipeBookApi/src/Backend/MyRecipeBook.API
dotnet user-secrets set "Settings:Jwt:SigningKey" "<random key, at least 32 characters>"
dotnet run
```

In development the API uses a local SQL Server with Windows authentication. For another server, also set `ConnectionStrings:Connection`. All available settings are listed in `appsettings.Example.json`. **Never commit real credentials.**

## Tests

The tests need no database or external services:

```bash
dotnet test MyRecipeBook.sln
```
