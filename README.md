# SimpleWebApi

A simple RESTful Web API built with .NET 9, demonstrating clean architecture patterns and layered application design.

---

## ⚠️ AI Usage Disclaimer

**This documentation was generated with the assistance of AI tools.** AI was used **only for documenting purposes** - all application code, architecture decisions, and implementations were created by human developers.

---

## 🌟 Features

### Key Highlights

| Feature | Description |
|---------|-------------|
| **RESTful API Design** | Follows REST principles with proper HTTP verbs and status codes |
| **Global Exception Handling** | Filters error messages between client-facing and backend logging |
| **Clean Architecture** | Separated concerns across multiple layers |
| **AutoMapper Integration** | Seamless object mapping between layers |
| **Password Hashing** | Secure password storage using PBKDF2 with SHA256 |

### Global Exception Handling

The API implements a sophisticated exception handling mechanism that:

- **Separates concerns**: Distinguishes between messages safe for clients and detailed logs for backend monitoring
- **Maps exceptions to HTTP status codes**: Automatically converts domain exceptions to appropriate HTTP responses
- **Uses translation keys**: Supports internationalization-ready error messages
- **Prevents information leakage**: Internal server errors return generic messages while logging full details

---

## ⚠️ Important Notice

This project is a **naive implementation** intended for educational and demonstration purposes. Please note:

- **Not Production-Ready**: Some implementations are not fully secure nor optimized for a production environment
- **Synchronous Operations**: Could improve by leveraging more async methods on the repositories
- **No Transaction Support**: Could improve by using transaction-based database queries for ease of rollback
- **Exception Handling**: Better handling of exceptions could be implemented in some services
- **In-Memory Database**: Currently uses an in-memory database for simplicity

---

## 📁 Project Structure

```
SimpleWebApi/
├── SimpleWebApi/                    # Web API Layer (Presentation)
├── SimpleWebApi.Application/        # Application Layer (Use Cases)
├── SimpleWebApi.Domain/             # Domain Layer (Business Logic)
├── SimpleWebApi.Infra/              # Infrastructure Layer (Data Access)
├── SimpleWebApi.Common/             # Shared Components
├── SimpleWebApi.Tests/              # API Integration Tests
├── SimpleWebApi.Application.Tests/  # Application Layer Tests
└── SimpleWebApi.Domain.Tests/       # Domain Layer Tests
```

### Documentation Links

| Project | Description | Documentation |
|---------|-------------|---------------|
| [SimpleWebApi](./SimpleWebApi/) | Web API & Controllers | [README](./SimpleWebApi/README.md) |
| [SimpleWebApi.Application](./SimpleWebApi.Application/) | Application Services | [README](./SimpleWebApi.Application/README.md) |
| [SimpleWebApi.Domain](./SimpleWebApi.Domain/) | Domain Services & Models | [README](./SimpleWebApi.Domain/README.md) |
| [SimpleWebApi.Infra](./SimpleWebApi.Infra/) | Data Access & Repositories | [README](./SimpleWebApi.Infra/README.md) |
| [SimpleWebApi.Common](./SimpleWebApi.Common/) | Shared Exceptions & Enums | [README](./SimpleWebApi.Common/README.md) |

### Test Projects

| Project | Description | Documentation |
|---------|-------------|---------------|
| [SimpleWebApi.Tests](./SimpleWebApi.Tests/) | API Integration Tests | [README](./SimpleWebApi.Tests/README.md) |
| [SimpleWebApi.Application.Tests](./SimpleWebApi.Application.Tests/) | Application Layer Tests | [README](./SimpleWebApi.Application.Tests/README.md) |
| [SimpleWebApi.Domain.Tests](./SimpleWebApi.Domain.Tests/) | Domain Layer Tests | [README](./SimpleWebApi.Domain.Tests/README.md) |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Visual Studio 2022 (17.12+) or VS Code with C# extension

### Running Locally

1. **Clone the repository**
   ```bash
   git clone https://github.com/Arthurobdfv/SimpleWebApi.git
   cd SimpleWebApi
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Run the API**
   ```bash
   cd SimpleWebApi
   dotnet run
   ```

5. **Access the API**
   - Base URL: `http://localhost:5013`
   - OpenAPI/Swagger (Development): `http://localhost:5013/openapi/v1.json`

### Running Tests

```bash
# Run all tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test project
dotnet test SimpleWebApi.Domain.Tests
```

---

## 📡 API Endpoints

### User Controller

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/User` | Register a new user |
| `GET` | `/User` | Get user by email |
| `PATCH` | `/User` | Update user information |

### Example Requests

**Register User**
```http
POST /User
Content-Type: application/json

{
    "email": "user@example.com",
    "password": "securePassword123",
    "name": "John Doe"
}
```

**Get User**
```http
GET /User?email=user@example.com
```

**Update User**
```http
PATCH /User
Content-Type: application/json

{
    "id": 1,
    "email": "newemail@example.com",
    "password": "newPassword123"
}
```

---

## 🏗️ Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                      SimpleWebApi                            │
│                   (Presentation Layer)                       │
│  ┌─────────────┐  ┌──────────────────┐  ┌────────────────┐  │
│  │ Controllers │  │ Exception Filter │  │   AutoMapper   │  │
│  └─────────────┘  └──────────────────┘  └────────────────┘  │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                  SimpleWebApi.Application                    │
│                    (Application Layer)                       │
│  ┌─────────────────────────────────────────────────────┐    │
│  │              UserApplicationService                  │    │
│  │         (Orchestrates domain operations)            │    │
│  └─────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                    SimpleWebApi.Domain                       │
│                     (Domain Layer)                           │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────────────┐  │
│  │ UserService │  │ HashService │  │ AuthenticationHelpers│  │
│  └─────────────┘  └─────────────┘  └─────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                    SimpleWebApi.Infra                        │
│                  (Infrastructure Layer)                      │
│  ┌──────────────────┐  ┌────────────────┐  ┌─────────────┐  │
│  │  UserRepository  │  │ SimpleWebContext│  │   Models    │  │
│  └──────────────────┘  └────────────────┘  └─────────────┘  │
└─────────────────────────────────────────────────────────────┘
```

---

## 🔧 Configuration

The application uses the following default configuration:

| Setting | Value |
|---------|-------|
| Database | In-Memory (Entity Framework Core) |
| Port | 5013 (HTTP) |
| OpenAPI | Enabled in Development environment |

---

## 📦 Dependencies

| Package | Version | Purpose |
|---------|---------|---------|
| AutoMapper | 16.0.0 | Object-object mapping |
| Microsoft.AspNetCore.OpenApi | 9.0.12 | OpenAPI documentation |
| Microsoft.EntityFrameworkCore.InMemory | - | In-memory database |
| FluentAssertions | - | Test assertions |
| Moq | - | Mocking framework |
| xUnit | - | Test framework |

---

## 🔒 Security Features

### Password Hashing

| Feature | Implementation |
|---------|----------------|
| Algorithm | PBKDF2 with SHA256 |
| Iterations | 10,000 |
| Salt Size | 24 bytes (192 bits) |
| Hash Size | 24 bytes (192 bits) |

### Exception Handling

- Internal errors return generic messages to clients
- Full exception details are logged server-side
- Custom exceptions map to appropriate HTTP status codes

---

## 🛣️ Roadmap / Improvement Opportunities

- [ ] Add more async methods on repository layer
- [ ] Implement transaction-based database queries
- [ ] Improve exception handling in services
- [ ] Add password verification endpoint
- [ ] Implement JWT authentication
- [ ] Add request validation middleware
- [ ] Replace in-memory database with SQL Server/PostgreSQL
- [ ] Add Docker Compose for local development

---

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).
