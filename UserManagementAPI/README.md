# UserManagementAPI

An ASP.NET Core minimal API targeting .NET 10. Configure JWT validation, then
run it locally with:

```sh
export Authentication__Jwt__Authority="https://identity-provider.example/"
export Authentication__Jwt__Audience="user-management-api"
dotnet run
```

In Development, the OpenAPI document is available at `/openapi/v1.json`.
All endpoints, including OpenAPI, require a valid bearer token.
Example requests for the endpoints are in [UserManagementAPI.http](./UserManagementAPI.http);
set `API_BEARER_TOKEN` in a local `.env` file for those requests.

JWT validation requires either an external identity provider's `Authority` and
`Audience`, or an `Issuer`, `Audience`, and `SigningKey`. The symmetric
HS256 signing key must be at least 32 bytes and must be provided via a secret
store or environment variable, never committed to source control.

## User endpoints

| Method | Route | Behavior |
|---|---|---|
| GET | `/api/users` | List users |
| GET | `/api/users/{id}` | Get a user; returns 404 when missing |
| POST | `/api/users` | Create a user; returns 201 and a `Location` header |
| PUT | `/api/users/{id}` | Update a user's name and email; returns 404 when missing |
| DELETE | `/api/users/{id}` | Delete a user; returns 204 or 404 when missing |

User data is held in a thread-safe in-memory store and is lost when the
application stops. Create and update requests require a name and a valid email
address.

## Middleware

The pipeline handles unhandled exceptions first, then logs requests and final
response statuses, followed by status-code pages, HTTPS redirection,
authentication, and authorization. Logging wraps authentication so denied
requests are included in audit logs. Exception responses use
`{"error":"Internal server error."}`; other empty error responses use Problem
Details.

## How Microsoft Copilot assisted

- Scaffolded the ASP.NET Core startup with built-in OpenAPI, Problem Details,
  and a health-check endpoint.
- Generated the user request/response contracts, CRUD route definitions, and
  service abstraction with in-memory storage.
- Added request validation, HTTP status and `Location` behavior, and runnable
  `.http` examples for exercising the API.
- Added JWT Bearer validation, audit request/response logging, and centralized
  exception handling, while ordering logging before authentication so rejected
  requests are audited.
- Built the project and used HTTP requests to verify the CRUD flows, validation,
  missing-user responses, and generated OpenAPI document.
