# Repositorio Web Angular

Frontend Angular usado como apoio para consumir a API do desafio e exibir:

- busca de repositorios publicos do GitHub
- ordenacao padrao
- ordenacao por relevancia
- favoritos mantidos em memoria pela API

## Requisitos

- Node.js instalado
- API em execucao

## Como executar

No diretorio do front:

```powershell
cd C:\Dev\TesteDEV\repositorio-web-angular
npm install
npm start
```

Aplicacao:

- `http://localhost:4200`

Se quiser subir front e back com um comando a partir desta pasta:

```powershell
npm run start:all
```

## Como o front funciona

O front consome a API configurada em:

- `src/environments/environment.ts`
- `src/environments/environment.prod.ts`

Service principal:

- `src/app/services/repositorio.service.ts`

Pagina principal:

- `src/app/pages/repositorios/repos.component.ts`

## Modos de busca

### Busca padrao

Usa o endpoint:

- `GET /api/repositories/search?name={termo}`

Exibe os repositorios na ordem retornada pela busca.

### Ordenar por relevancia

Usa o endpoint:

- `GET /api/repositories/relevant?name={termo}`

Exibe os repositorios ordenados pela regra de negocio da API:

1. mais estrelas
2. em empate, mais forks
3. em empate, mais watchers

## Favoritos

O front usa os endpoints:

- `GET /api/favorites`
- `POST /api/favorites`
- `DELETE /api/favorites/{repositoryId}`

Os favoritos nao sao persistidos no navegador. Eles sao mantidos em memoria no back end enquanto a API estiver em execucao.

## Build

```powershell
npm run build
```

Saida:

- `dist/repositorio-web-angular`
