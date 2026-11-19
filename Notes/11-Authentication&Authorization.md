# Why API Security Matters

An API without identity has no control over who can access it or what they
can do.

> **Open API = No Identity = No Control**

## Authentication and Authorization

- **Authentication:** Who are you?
- **Authorization:** What are you allowed to do?

Identity is not the same as permission. Mixing authentication and
authorization is a common source of real-world security bugs.

## JWT-Based Security

JSON Web Tokens (JWTs) are a suitable approach for securing this API because
they are:

- **Stateless:** They scale cleanly without requiring server-side session
  storage.
- **Standard:** JWT is a widely used approach for API authentication.
- **Separated from business logic:** Identity information is carried in the
  token while application services remain focused on business operations.
- **Aligned with future evolution:** JWT-based security supports adding
  authorization rules as the system grows.

## Where Authentication Runs

```text
Request -> Middleware (authentication runs here) -> Controller -> Response
```

The required JWT NuGet packages are listed in the
[project setup guide](01-project-setup.md).
