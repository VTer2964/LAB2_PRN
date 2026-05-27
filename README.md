# LAB 2 - Advanced REST API & Security

ASP.NET Core LMS REST API implementing the Lab 2 requirements:

- 3-layer architecture: API, Services, Repositories, Models.
- JSON and XML content negotiation with HTTP 406 for unsupported formats.
- Request, response, entity model separation.
- Data annotations, FluentValidation, and a custom FPTU student-code rule.
- Search, sort, paging, field selection, and expansion on students.
- Attribute routing, route constraints, nested resources, named routes, and API versioning.
- Global exception middleware and request logging middleware.
- JWT login, role authorization, admin-only endpoint, refresh-token flow, and hashed passwords.
- Swagger/OpenAPI with JWT Authorize support.
- Dockerfile and docker-compose for API + SQL Server.

## Run with Docker

```powershell
docker compose up --build
```

Swagger:

```text
http://localhost:8080/swagger
```

Seeded users:

```text
admin / 123456   Role: Admin
student / 123456 Role: Student
```

Useful endpoints:

```text
POST /api/auth/login
POST /api/auth/refresh-token
GET  /api/v1/students
GET  /api/v2/students
GET  /api/v1/students/{id}?includeCourses=true
GET  /api/v1/courses/{courseId}/students
GET  /api/v1/admin/health
```

Content negotiation examples:

```text
Accept: application/json
Accept: application/xml
Accept: text/plain -> 406
```
