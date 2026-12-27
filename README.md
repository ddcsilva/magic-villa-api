# MagicVilla API

[![Build e testes](https://github.com/ddcsilva/MagicVilla-API-Net-Core/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/ddcsilva/MagicVilla-API-Net-Core/actions/workflows/ci.yml)

API REST para gerenciar um catálogo de vilas de hospedagem. Cada vila tem uma tarifa, área em metros quadrados, capacidade de hóspedes, imagem e comodidades. É possível alterar só a tarifa com JSON Patch ou substituir o cadastro completo com PUT.

**ASP.NET Core 10** · **Entity Framework Core** · **SQLite** · **Swagger** · **xUnit**

## Como executar

Com o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) instalado, rode os comandos abaixo.

```bash
git clone https://github.com/ddcsilva/MagicVilla-API-Net-Core.git
cd MagicVilla-API-Net-Core
dotnet run --project src/MagicVilla.API --launch-profile http
```

Abra o [Swagger UI](http://localhost:5162/swagger) para testar as rotas ou consulte o [documento OpenAPI](http://localhost:5162/swagger/v1/swagger.json).

Na primeira execução em desenvolvimento, o EF Core aplica as migrações e cria `src/MagicVilla.API/magicvilla.db` com cinco vilas. O arquivo fica fora do Git e mantém as alterações entre execuções.

## Experimente uma alteração de tarifa

Em outro terminal, consulte a primeira vila. A tarifa inicial da **Vista da Piscina** é 1000.

```bash
curl http://localhost:5162/api/Vilas/1
```

Para ajustar a tarifa para 850,50, envie uma operação `replace`. A resposta esperada é `204 No Content`. Repita a consulta para conferir o novo valor.

```bash
curl -i -X PATCH http://localhost:5162/api/Vilas/1 \
  -H 'Content-Type: application/json-patch+json' \
  -d '[{"op":"replace","path":"/tarifa","value":850.50}]'
```

O PATCH aceita até 20 operações `add`, `remove`, `replace` ou `test` por requisição. Se uma delas falhar ou o resultado for inválido, a API descarta todas as alterações. O ID é imutável.

## Rotas

| Método | Caminho | Operação | Sucesso |
| --- | --- | --- | --- |
| GET | `/api/Vilas` | Listar por ordem de cadastro | `200` |
| GET | `/api/Vilas/{id}` | Consultar uma vila | `200` |
| POST | `/api/Vilas` | Cadastrar e obter a URL no cabeçalho `Location` | `201` |
| PUT | `/api/Vilas/{id}` | Substituir os dados, incluindo no corpo o mesmo ID da rota | `204` |
| PATCH | `/api/Vilas/{id}` | Alterar campos com JSON Patch | `204` |
| DELETE | `/api/Vilas/{id}` | Excluir a vila | `204` |

### Exemplo de cadastro

Envie este JSON em `POST /api/Vilas` com `Content-Type: application/json`.

```json
{
  "nome": "Refúgio da Serra",
  "detalhes": "Vila com varanda e vista para o vale",
  "tarifa": 450.75,
  "metrosQuadrados": 80,
  "ocupacao": 3,
  "urlDaImagem": "https://example.org/serra.jpg",
  "comodidade": "Lareira, cozinha e Wi-Fi"
}
```

- **400** — verifique o ID e os campos obrigatórios. O nome admite até 50 caracteres. Tarifa, área e ocupação devem ser positivas, e a imagem precisa de uma URL válida.
- **404** — a vila solicitada não existe.
- **409** — o nome já está cadastrado. A comparação ignora maiúsculas, minúsculas e espaços nas extremidades.

## Implementação e testes

O [controller](src/MagicVilla.API/Controllers/VilasController.cs) recebe os DTOs e valida as alterações antes de atualizar a entidade. O [repositório](src/MagicVilla.API/Repository/VilaRepository.cs) faz as consultas assíncronas com EF Core. Um índice único no nome normalizado evita duplicatas mesmo em gravações simultâneas.

```bash
dotnet test src/MagicVilla.sln -c Release
```

Os [testes de integração](src/MagicVilla.Tests/VilasTests.cs) iniciam a API com `WebApplicationFactory` e usam um banco SQLite temporário por teste. Cobrem o ciclo de cadastro e exclusão, as migrações, a validação de dados, os conflitos de nome, a atomicidade do PATCH e os exemplos do Swagger.

## Origem e escopo

O projeto começou em julho de 2023 como exercício do curso [RESTful Web API – The Complete Guide (.NET 7 API), Parte 1](https://www.udemy.com/course/restful-api-with-asp-dot-net-core-web-api/), de Bhrugen Patel (DotNetMastery). A Udemy hoje apresenta a edição atualizada como *RESTful Web API in .NET Core – The Beginners Guide (.NET 10)*.

O [README de 2023](https://github.com/ddcsilva/MagicVilla-API-Net-Core/blob/2e13d77dc02e0963e65d2da5b8f9425bbb3109f6/README.md) registra o escopo do estudo original. A revisão para .NET 10 substituiu o SQL Server LocalDB por SQLite, corrigiu as atualizações e acrescentou testes automatizados com GitHub Actions.

O escopo é o catálogo de hospedagens para demonstração local. As rotas de escrita são abertas e a aplicação não inclui autenticação, reservas ou pagamentos.
