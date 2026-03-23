# ProductManagement API

API RESTful para gestão de produtos, desenvolvida como desafio técnico Full Stack Sênior.

## Tecnologias

- **.NET 10** — Web API
- **Entity Framework Core 10** — InMemory (dev/testes)
- **AutoMapper 16** — mapeamento de objetos
- **FluentValidation 12** — validação de inputs
- **Swashbuckle (Swagger)** — documentação interativa
- **xUnit + Moq + FluentAssertions** — testes unitários
- **Docker** — containerização
- **GitHub Actions** — CI/CD

---

## Arquitetura

Clean Architecture com separação em 4 camadas:

```
src/
├── ProductManagement.Domain/          # Entidades e interfaces (núcleo, sem dependências)
├── ProductManagement.Application/     # Casos de uso, DTOs, validações, AutoMapper
├── ProductManagement.Infrastructure/  # EF Core, repositórios, DI
└── ProductManagement.API/             # Controllers, middleware, Swagger, bootstrap
tests/
└── ProductManagement.Application.Tests/  # Testes unitários do ProductService
```

**Fluxo de dependências:**
```
API → Application → Domain
Infrastructure → Application
API → Infrastructure (somente para registro de DI)
```

---

## Como rodar

### Com Docker (recomendado)

```bash
docker-compose up --build
```

API disponível em: `http://localhost:8080`
Swagger: `http://localhost:8080/swagger`

### Localmente (.NET 10 SDK)

```bash
dotnet restore
dotnet run --project src/ProductManagement.API
```

Swagger: `https://localhost:{porta}/swagger`

### Testes

```bash
dotnet test
```

---

## Endpoints

| Método | Rota | Descrição |
|--------|------|-----------|
| `GET` | `/api/products` | Lista paginada (query: `name`, `page`, `pageSize`) |
| `GET` | `/api/products/{id}` | Busca por ID |
| `POST` | `/api/products` | Cria produto |
| `PUT` | `/api/products/{id}` | Atualiza produto |
| `DELETE` | `/api/products/{id}` | Remove produto |

### Exemplo de payload (POST/PUT)

```json
{
  "name": "Notebook Pro",
  "description": "Notebook de alto desempenho",
  "price": 4999.99,
  "stockQuantity": 10
}
```

### Exemplo de resposta paginada (GET)

```json
{
  "items": [...],
  "totalCount": 42,
  "page": 1,
  "pageSize": 10,
  "totalPages": 5
}
```

---

## Decisões técnicas

- **Clean Architecture**: separa as regras de negócio de frameworks e infraestrutura, facilitando testes e troca de provedor de banco futuramente.
- **EF Core InMemory**: escolhido para agilizar o setup do desafio, sem necessidade de banco externo. Troca para SQLite ou SQL Server requer apenas mudar a configuração em `DependencyInjection.cs`.
- **FluentValidation**: validações expressivas e centralizadas na camada Application, desacopladas do controller.
- **Middleware global de erros**: captura qualquer exceção não tratada e retorna resposta JSON padronizada com status 500.
- **AutoMapper 16**: mapeamento declarativo com `Profile`, sem lógica de negócio nos mapeamentos.
- **Primary constructors (.NET 9+)**: utilizados em services, repositories e controllers para código mais conciso.
- **Paginação nativa**: implementada diretamente no repositório via `Skip/Take`, retornando `PagedResult<T>` genérico.

---

## Pontos que faria diferente com mais tempo

- **Banco de dados persistente**: substituir InMemory por SQLite ou PostgreSQL com migrations versionadas.
- **Result Pattern**: retornar `Result<T>` em vez de `null` nos casos de não encontrado, evitando null checks e tornando os erros explícitos.
- **CQRS com MediatR**: separar comandos (write) de queries (read) para maior escalabilidade e clareza de intenção.
- **Testes de integração**: cobrir os endpoints com `WebApplicationFactory<Program>` e banco real.
- **Autenticação/Autorização**: JWT com roles para proteger endpoints de escrita.
- **Logging estruturado**: Serilog com sink para arquivo ou serviço de observabilidade.
- **Health checks**: endpoint `/health` para monitoramento em produção.
- **Rate limiting**: proteção contra abuso da API.
