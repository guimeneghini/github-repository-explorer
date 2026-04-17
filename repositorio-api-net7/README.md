# Repositorio API

API ASP.NET Core responsavel por:

- buscar repositorios publicos no GitHub
- marcar e remover favoritos
- retornar resultados ordenados por relevancia

O projeto executavel da API fica em:

- `repositorio-api-net7\RepositorioApi`

## Requisitos

- .NET SDK instalado

## Como executar

```powershell
cd C:\Dev\TesteDEV\repositorio-api-net7\RepositorioApi
dotnet run --launch-profile RepositorioApi
```

Endpoints locais:

- `https://localhost:55007`
- `http://localhost:55008`

Swagger:

- `https://localhost:55007/swagger`
- `http://localhost:55008/swagger`

## Estrutura

- `Domain`: entidades de dominio
- `Application`: DTOs, interfaces e regras de negocio
- `Infrastructure`: integracao com GitHub e armazenamento em memoria
- `Controllers`: endpoints HTTP
- `RepositorioApi.Tests`: testes unitarios

## Endpoints

### Buscar repositorios

```http
GET /api/repositories/search?name=angular
```

### Buscar por relevancia

```http
GET /api/repositories/relevant?name=angular
```

Regra de relevancia:

1. mais estrelas
2. em empate, mais forks
3. em empate, mais watchers

### Listar favoritos

```http
GET /api/favorites
```

### Adicionar favorito

```http
POST /api/favorites
Content-Type: application/json
```

Exemplo de payload:

```json
{
  "id": 28457823,
  "name": "angular",
  "fullName": "angular/angular",
  "description": "Deliver web apps with confidence.",
  "url": "https://github.com/angular/angular",
  "stars": 98000,
  "forks": 26000,
  "watchers": 98000
}
```

### Remover favorito

```http
DELETE /api/favorites/{repositoryId}
```

## Persistencia em memoria

Os favoritos ficam somente em memoria do processo da API, usando:

- `Infrastructure/Persistence/InMemoryFavoriteRepositoryStore.cs`

Ao reiniciar a API, os favoritos sao perdidos.

## Testes

```powershell
cd C:\Dev\TesteDEV\repositorio-api-net7\RepositorioApi
dotnet test RepositorioApi.Tests\RepositorioApi.Tests.csproj
```
