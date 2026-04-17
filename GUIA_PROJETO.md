# Guia do Projeto

## Visao geral

Este projeto implementa o desafio tecnico de busca de repositorios do GitHub com:

- API em ASP.NET Core
- frontend em Angular
- favoritos mantidos em memoria
- listagem por relevancia

O objetivo da solucao foi separar responsabilidades e manter a regra de negocio no back end.

## Estrutura do repositorio

- `repositorio-api-net7/RepositorioApi`: API principal
- `repositorio-web-angular`: frontend Angular

## Requisitos atendidos

- busca de repositorios publicos por nome
- integracao com a API publica do GitHub
- favoritos sem banco de dados
- endpoint de relevancia
- testes unitarios da regra de relevancia
- separacao entre camadas no back end
- Angular consumindo a API com modelos tipados

## Como executar

### Back end

```powershell
cd C:\Dev\TesteDEV\repositorio-api-net7\RepositorioApi
dotnet run --launch-profile RepositorioApi
```

Swagger:

- `https://localhost:55007/swagger`
- `http://localhost:55008/swagger`

### Front end

```powershell
cd C:\Dev\TesteDEV\repositorio-web-angular
npm install
npm start
```

Frontend:

- `http://localhost:4200`

### Subir os dois juntos

No diretorio do front:

```powershell
npm run start:all
```

Esse comando abre a API em uma janela separada e mantem o Angular no terminal atual.

## Como usar

1. Inicie a API
2. Inicie o front
3. Abra `http://localhost:4200`
4. Digite um termo de busca
5. Escolha um modo:
   - `Busca padrao`
   - `Ordenar por relevancia`
6. Clique em `Buscar repositorios`
7. Favorite ou desfavorite repositorios

## Relevancia

A ordenacao de relevancia segue prioridade estrita:

1. repositorio com mais estrelas
2. em empate, repositorio com mais forks
3. em novo empate, repositorio com mais watchers

Essa regra e aplicada na API, nao no front.

## Favoritos

Os favoritos sao mantidos em memoria pela API durante a execucao.

Isso significa:

- nao existe banco de dados
- nao existe persistencia em arquivo
- ao reiniciar a API, a lista de favoritos e perdida

## Principais arquivos

### Back end

- `repositorio-api-net7/RepositorioApi/Program.cs`
- `repositorio-api-net7/RepositorioApi/Application/Services/RepositoryService.cs`
- `repositorio-api-net7/RepositorioApi/Application/Services/RelevanceCalculator.cs`
- `repositorio-api-net7/RepositorioApi/Infrastructure/GitHub/GitHubRepositoryClient.cs`
- `repositorio-api-net7/RepositorioApi/Infrastructure/Persistence/InMemoryFavoriteRepositoryStore.cs`

### Front end

- `repositorio-web-angular/src/app/services/repositorio.service.ts`
- `repositorio-web-angular/src/app/pages/repositorios/repos.component.ts`
- `repositorio-web-angular/src/app/models/repository.model.ts`
- `repositorio-web-angular/src/environments/environment.ts`

## Validacao

### Front

```powershell
cd C:\Dev\TesteDEV\repositorio-web-angular
npm run build
```

### Back

```powershell
cd C:\Dev\TesteDEV\repositorio-api-net7\RepositorioApi
dotnet test RepositorioApi.Tests\RepositorioApi.Tests.csproj
```

Se o build ou teste da API falhar com arquivo em uso, pare a API antes de executar os comandos.
