# MagicVilla API

![ASP.NET Core 10](https://img.shields.io/badge/ASP.NET%20Core%2010-57606A?style=flat)
![SQLite](https://img.shields.io/badge/SQLite-57606A?style=flat)
[![Build and tests](https://github.com/ddcsilva/MagicVilla-API-Net-Core/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/ddcsilva/MagicVilla-API-Net-Core/actions/workflows/ci.yml)

Manage a catalog of vacation villas through a REST API. Each listing includes a rate, floor area, guest capacity, image URL and amenities. Use JSON Patch to change a single rate or PUT to replace an entire listing.

[Getting started](#getting-started) · [Endpoints](#endpoints) · [Tests](#tests) · [Origin and credits](#origin-and-credits)

Once the API is running, look up the first of five sample villas in a second terminal.

```sh
curl http://localhost:5162/api/Vilas/1
```

On a fresh database, the response is `200 OK` and includes these fields. The API uses Portuguese field names.

```json
{
  "id": 1,
  "nome": "Vista da Piscina",
  "tarifa": 1000.0,
  "metrosQuadrados": 100,
  "ocupacao": 2
}
```

<a id="como-executar"></a>

## Getting started

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), then run these commands in a terminal.

```sh
git clone https://github.com/ddcsilva/MagicVilla-API-Net-Core.git
cd MagicVilla-API-Net-Core
dotnet run --project src/MagicVilla.API --launch-profile http
```

Open [Swagger UI](http://localhost:5162/swagger) to try the endpoints or inspect the [OpenAPI document](http://localhost:5162/swagger/v1/swagger.json).

In development, EF Core applies pending migrations at startup. The first run creates `src/MagicVilla.API/magicvilla.db` and inserts five sample villas. The SQLite file stays out of Git and preserves changes between runs.

**Local demo only.** All endpoints, including writes, are open without authentication. The project covers the catalog only. Reservations and payments are outside its scope.

<a id="experimente-uma-alteração-de-tarifa"></a>

## Change a rate

To change the rate for **Vista da Piscina** from 1000 to 850.50, send a single `replace` operation.

```sh
curl -i -X PATCH http://localhost:5162/api/Vilas/1 \
  -H 'Content-Type: application/json-patch+json' \
  -d '[{"op":"replace","path":"/tarifa","value":850.50}]'
```

Expect `204 No Content`. Repeat the GET request above to verify the new rate.

PATCH accepts 1–20 operations per request. You can use `add`, `remove`, `replace` and `test` on editable fields. The ID is immutable. If any operation fails or the resulting listing is invalid, the API saves none of the changes.

<a id="rotas"></a>

## Endpoints

| Method | Path | Action | Success |
| --- | --- | --- | --- |
| GET | `/api/Vilas` | List villas in ascending ID order | `200` |
| GET | `/api/Vilas/{id}` | Retrieve one villa | `200` |
| POST | `/api/Vilas` | Create a listing and return its URL in the `Location` header | `201` |
| PUT | `/api/Vilas/{id}` | Replace a listing. The body ID must match the path ID. | `204` |
| PATCH | `/api/Vilas/{id}` | Update selected fields with JSON Patch | `204` |
| DELETE | `/api/Vilas/{id}` | Delete a listing | `204` |

<a id="exemplo-de-cadastro"></a>

### Create a villa

Send this body to `POST /api/Vilas` with `Content-Type: application/json`.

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

### Common errors

| Status | What to check |
| --- | --- |
| `400` | Use a positive ID and a nonblank name of up to 50 characters. The rate must be between 0.01 and 999,999,999.99. Floor area and guest capacity must be positive integers. Provide a valid image URL. |
| `404` | The requested villa does not exist. |
| `409` | Another villa already has that name. Comparison ignores case and surrounding whitespace. |
| `415` | For PATCH, set the content type to `application/json-patch+json`. |

<a id="implementação-e-testes"></a>

## Technical decisions

- **Atomic updates.** The [ASP.NET Core controller](src/MagicVilla.API/Controllers/VilasController.cs) applies each patch to a separate data transfer object. It validates the complete result before updating the tracked entity, so a failed operation cannot leave a partial edit.
- **Unique names.** The [data model](src/MagicVilla.API/Data/MagicVillaContext.cs) defines a unique index on the normalized name. SQLite enforces the rule even when two clients submit the same name concurrently. The [repository](src/MagicVilla.API/Repository/VilaRepository.cs) uses asynchronous EF Core queries and translates the constraint violation into a name conflict.

## Tests

Run the integration suite from the repository root.

```sh
dotnet test src/MagicVilla.sln -c Release
```

The [xUnit suite](src/MagicVilla.Tests/VilasTests.cs) starts the API with `WebApplicationFactory` and creates a temporary SQLite database for each test. It covers migrations, the full listing lifecycle, input validation, duplicate names, failed patches and the Swagger examples.

<a id="origem-e-escopo"></a>

## Origin and credits

MagicVilla started in July 2023 as an exercise from [RESTful Web API – The Complete Guide (.NET 7 API), Part 1](https://www.udemy.com/course/restful-api-with-asp-dot-net-core-web-api/) by Bhrugen Patel (DotNetMastery). Udemy now lists the course as *RESTful Web API in .NET Core – The Beginners Guide (.NET 10)*.

The [2023 README](https://github.com/ddcsilva/MagicVilla-API-Net-Core/blob/2e13d77dc02e0963e65d2da5b8f9425bbb3109f6/README.md) records the original study goals. The later .NET 10 revision of this repository replaced SQL Server LocalDB with SQLite for local development, fixed PUT and PATCH behavior, and added integration tests and a [GitHub Actions workflow](.github/workflows/ci.yml).
