# Clean Architecture — Indépendance de `Demo.Application` et DIP

## 1. Garder `Demo.Application` indépendant des bibliothèques techniques

En Clean Architecture, le sens des dépendances est strict :

```text
Demo.WebAPI  →  Demo.Infrastructure  →  Demo.Application  →  Demo.Domain
```

- `RegisterUserCommandHandler.cs` est dans **`Demo.Application`** (la logique métier / cas d'usage).
- `BCrypt.Net-Next` est une **dépendance technique**, installée uniquement dans **`Demo.Infrastructure`** (`Demo.Infrastructure.csproj`).
- Sans `IPasswordHasher`, il faudrait installer `BCrypt.Net-Next` dans `Demo.Application` (la logique métier dépendrait alors d'un choix technique précis).

### Vérification dans les `.csproj`

| Projet | Contenu |
|---|---|
| `Demo.Domain.csproj` | **0 package externe** (C# pur : entités et interfaces de repositories). |
| `Demo.Application.csproj` | Uniquement `MediatR` pour orchestrer les Commands/Queries (**aucun** EF Core, Npgsql, BCrypt, JWT ou SMTP). |
| `Demo.Infrastructure.csproj` | Toute la technique : `Npgsql.EntityFrameworkCore.PostgreSQL`, `BCrypt.Net-Next`, `System.IdentityModel.Tokens.Jwt`, `EmailService`. |
| `Demo.WebAPI.csproj` | La couche HTTP/API : `JwtBearer`, `Swagger`, `OpenApi`. |

---

## 2. Le principe d'inversion de dépendance (DIP)

- Les **interfaces** vivent dans les couches **internes** :
  - `IUserRepository`, `IUnitOfWork`, etc. → `Demo.Domain/Interface/`
  - `IPasswordHasher`, `IAuthService`, `IJwtTokenGenerator`, `IEmailService` → `Demo.Application/Security/`
- Les **implémentations** vivent dans la couche **externe** : `Demo.Infrastructure`.
- `DependencyInjection.cs` (appelé dans `Program.cs`) relie les interfaces aux implémentations :

```csharp
services.AddScoped<IPasswordHasher, PasswordHasher>();
services.AddScoped<IUserRepository, UserRepository>();
services.AddScoped<IEmailService, EmailService>();
```

### Pourquoi passer par `IPasswordHasher` ?

1. **Ne pas coupler** `Demo.Application` à `BCrypt.Net-Next`.
2. **Centraliser** la logique de hachage dans un seul fichier (`PasswordHasher.cs`) alors qu'elle est utilisée dans `RegisterUserCommandHandler`, `ResetPasswordCommandHandler` et `AuthService`.
3. **Faciliter les tests unitaires** en pouvant remplacer BCrypt par un faux hasher rapide.

---

## 3. Rôle des couches pour la validation et les exceptions

| Couche | Rôle | Exemple dans le projet |
|---|---|---|
| `Demo.Domain` | Règles métier pures / invariants d'entité | `User.SetPasswordResetToken(...)`, `User.ResetPassword(...)` |
| `Demo.Application` | Validations de cas d'usage et `throw` des exceptions métier | Email déjà utilisé dans `RegisterUserCommandHandler`, longueur minimale du mot de passe |
| `Demo.Infrastructure` | Garanties techniques / base de données | Index unique sur `Email` dans `AppDbContext` |
| `Demo.WebAPI` | Attrape les exceptions et retourne le code HTTP adapté | `UsersController` (`400 Bad Request`, `401 Unauthorized`, `409 Conflict`) |
