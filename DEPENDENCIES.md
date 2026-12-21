i

# Documentation des dépendances entre couches (`Demo`)

Ce document détaille **qui dépend de qui** dans l'architecture **Clean Architecture + CQRS** du projet `Demo` :

- au niveau de la **compilation** (`ProjectReference` dans les `.csproj` et packages NuGet) ;
- au niveau de l'**exécution** (Injection de Dépendances dans `Program.cs` et `DependencyInjection.cs`).

---

## 1. Vue d'ensemble (Compilation vs Exécution)

### Dépendances de compilation (`.csproj`)

```mermaid
flowchart TD
    WebAPI["Demo.WebAPI"]
    App["Demo.Application"]
    Infra["Demo.Infrastructure"]
    Domain["Demo.Domain"]

    WebAPI -->|"ProjectReference"| App
    WebAPI -->|"ProjectReference"| Infra
    Infra -->|"ProjectReference"| App
    App -->|"ProjectReference"| Domain
    Infra -.->|"Accès transitif via Application"| Domain
```

```text
Demo.WebAPI
 ├──▶ Demo.Application ──▶ Demo.Domain
 └──▶ Demo.Infrastructure ──▶ Demo.Application ──▶ Demo.Domain
```

> **Principe clé :** Les flèches pointent **toujours vers le centre (`Demo.Domain`)**.
> `Demo.Domain` ne dépend de **personne**.

---

## 2. Tableau récapitulatif par couche

| Couche                            | Dépendances Projets (`.csproj`)                   | Packages NuGet                                                                                                                                | Qui dépend d'elle ?                            | Ce qu'elle n'a PAS le droit d'utiliser                 |
| :-------------------------------- | :--------------------------------------------------- | :-------------------------------------------------------------------------------------------------------------------------------------------- | :---------------------------------------------- | :----------------------------------------------------- |
| **`Demo.Domain`**         | *Aucune*                                           | *Aucun*                                                                                                                                     | `Application`, `Infrastructure`, `WebAPI` | EF Core, Npgsql, MediatR, ASP.NET Core                 |
| **`Demo.Application`**    | `Demo.Domain`                                      | `MediatR` (`12.4.1`)                                                                                                                      | `Infrastructure`, `WebAPI`                  | EF Core, Npgsql, `AppDbContext`, Controllers HTTP    |
| **`Demo.Infrastructure`** | `Demo.Application` *(+ `Domain` en transitif)* | `Npgsql.EntityFrameworkCore.PostgreSQL` (`10.0.0`)                                                                                        | `WebAPI`                                      | Controllers HTTP, MediatR handlers                     |
| **`Demo.WebAPI`**         | `Demo.Application`, `Demo.Infrastructure`        | `Microsoft.AspNetCore.OpenApi` (`11.0.0`), `Microsoft.EntityFrameworkCore.Design` (`10.0.0`), `Swashbuckle.AspNetCore` (`11.0.1`) | *Point d'entrée*                             | Accès direct à `AppDbContext` dans les Controllers |

---

## 3. Détail couche par couche

### 3.1 `Demo.Domain` (`src/Demo.Domain/Demo.Domain.csproj`)

- **Références projets :** Aucune.
- **Packages NuGet :** Aucun.
- **Ce qu'elle contient :**
  - `Entity/` : `Ingredient`, `Plat`, `Recette`
  - `Common/` : `TriParameters`
  - `Interface/` : `IIngredientRepository`, `IPlatRepository`, `IRecetteRepository`, `IUnitOfWork`
- **Qui l'utilise :**
  - `Demo.Application` utilise les **Entités**, `TriParameters` et les **Interfaces** (`I*Repository`, `IUnitOfWork`).
  - `Demo.Infrastructure` utilise les **Entités**, `TriParameters` et **implémente** les **Interfaces**.
  - `Demo.WebAPI` (`PlatsController.GetTries`) utilise `TriParameters` (`Demo.Domain.Common`).

---

### 3.2 `Demo.Application` (`src/Demo.Application/Demo.Application.csproj`)

- **Références projets :**
  - `..\Demo.Domain\Demo.Domain.csproj`
- **Packages NuGet :**
  - `MediatR` (`12.4.1`)
- **Dépendances internes (dans le code) :**
  - **DTOs** (`IngredientDto`, `PlatDto`, `RecetteDto`) : aucune dépendance externe (types C# purs).
  - **Commands & Queries** (`Create*`, `Update*`, `Delete*`, `GetAll*`, `Get*ById`, `GetPlatTriesQuery`) : dépendent uniquement de `MediatR` (`IRequest<T>`) et parfois de `Demo.Domain.Common` (`TriParameters`).
  - **Command Handlers** : dépendent des **interfaces** du Domain (`IIngredientRepository`, `IPlatRepository`, `IRecetteRepository`, `IUnitOfWork`) et des **Entités** du Domain (`Ingredient`, `Plat`, `Recette`).
  - **Query Handlers** : dépendent uniquement de l'interface repository correspondante et de `MediatR`.
  - **`DependencyInjection.cs`** :
    ```csharp
    services.AddMediatR(cfg =>
        cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
    ```

    Enregistre automatiquement tous les `IRequestHandler<,>` de `Demo.Application`.

---

### 3.3 `Demo.Infrastructure` (`src/Demo.Infrastructure/Demo.Infrastructure.csproj`)

- **Références projets :**
  - `..\Demo.Application\Demo.Application.csproj` *(donne aussi accès à `Demo.Domain`)*
- **Packages NuGet :**
  - `Npgsql.EntityFrameworkCore.PostgreSQL` (`10.0.0`)
- **Dépendances internes (dans le code) :**
  - **`Persistence/AppDbContext.cs`** : dépend d'EF Core et des Entités du Domain (`Ingredient`, `Plat`, `Recette`) pour mapper les tables PostgreSQL (`ingredient`, `plat`, `recette`).
  - **`Persistence/UnitOfWork.cs`** : dépend de `IUnitOfWork` (`Domain`) et `AppDbContext` (`Infrastructure`).
  - **`Repositories/*Repository.cs`** : dépendent de `I*Repository` (`Domain`), `AppDbContext` (`Infrastructure`) et `TriParameters` (`Domain.Common`).
  - **`Migrations/*`** : générées par EF Core à partir d'`AppDbContext`.
  - **`DependencyInjection.cs` (`AddInfrastructure`)** : branche les implémentations concrètes sur les interfaces du Domain :
    ```csharp
    services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connectionString));

    services.AddScoped<IIngredientRepository, IngredientRepository>();
    services.AddScoped<IPlatRepository, PlatRepository>();
    services.AddScoped<IRecetteRepository, RecetteRepository>();
    services.AddScoped<IUnitOfWork, UnitOfWork>();
    ```

---

### 3.4 `Demo.WebAPI` (`src/Demo.WebAPI/Demo.WebAPI.csproj`)

- **Références projets :**
  - `..\Demo.Application\Demo.Application.csproj`
  - `..\Demo.Infrastructure\Demo.Infrastructure.csproj`
- **Packages NuGet :**
  - `Microsoft.AspNetCore.OpenApi` (`11.0.0`)
  - `Microsoft.EntityFrameworkCore.Design` (`10.0.0`) *(uniquement utilisé par l'outil `dotnet ef` pour lire `AppDbContext` au moment des migrations)*
  - `Swashbuckle.AspNetCore` (`11.0.1`) *(interface Swagger UI)*
- **Dépendances internes (dans le code) :**
  - **`Program.cs`** : seul point qui relie `Application` et `Infrastructure` au démarrage :
    ```csharp
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);
    ```
  - **`Controllers/*Controller.cs`** (`IngredientsController`, `PlatsController`, `RecettesController`) :
    - Dépendent d'`ASP.NET Core` (`ControllerBase`), de `MediatR` (`IMediator`) et des `Commands` / `Queries` / `DTOs` de `Demo.Application` *(plus `TriParameters` de `Demo.Domain.Common` pour `PlatsController.GetTries`)*.
    - **Ne dépendent pas** d'`AppDbContext` ni des classes `*Repository`.

---

## 4. Inversion de dépendance : Compilation vs Exécution

C'est le point le plus important à comprendre : **comment `Application` peut exécuter du code d'`Infrastructure` sans dépendre d'`Infrastructure` ?**

```text
À LA COMPILATION :
  CreateIngredientCommandHandler (Application) ──▶ IIngredientRepository (Domain)
                                                   IUnitOfWork (Domain)
  IngredientRepository (Infrastructure) ─────────▶ IIngredientRepository (Domain)
  UnitOfWork (Infrastructure) ───────────────────▶ IUnitOfWork (Domain)

À L'EXÉCUTION (grâce à DependencyInjection.cs + Program.cs) :
  IngredientsController ──▶ IMediator.Send(command)
                              │
                              ▼
  CreateIngredientCommandHandler
    ├── appelle IIngredientRepository ──(DI)──▶ IngredientRepository (Infrastructure)
    └── appelle IUnitOfWork           ──(DI)──▶ UnitOfWork (Infrastructure)
                                                    │
                                                    ▼
                                                AppDbContext ──▶ PostgreSQL
```

1. **Pendant la compilation** : `CreateIngredientCommandHandler` ne connaît que les interfaces `IIngredientRepository` et `IUnitOfWork` (qui vivent dans `Demo.Domain`).
2. **Au démarrage (`Program.cs`)** : `AddInfrastructure(...)` enregistre dans le conteneur DI de .NET :
   - `IIngredientRepository` -> `IngredientRepository`
   - `IPlatRepository` -> `PlatRepository`
   - `IRecetteRepository` -> `RecetteRepository`
   - `IUnitOfWork` -> `UnitOfWork`
3. **Pendant une requête HTTP** : quand MediatR instancie le handler, .NET injecte automatiquement les classes concrètes d'`Infrastructure`.

---

## 5. Règles à respecter pour vos prochains développements

1. **Jamais de `using Demo.Infrastructure` dans `Demo.Domain` ou `Demo.Application`.**
2. **Jamais de DTO (`*Dto`) dans `Demo.Domain` ou `Demo.Infrastructure`** (les repositories renvoient des entités du Domain ; les handlers convertissent en DTO).
3. **Jamais d'`AppDbContext` dans un Controller** : un Controller envoie toujours une `Command` ou une `Query` via `mediator.Send(...)`.
4. **Toute nouvelle interface ajoutée dans `Demo.Domain/Interface`** doit être implémentée dans `Demo.Infrastructure` et enregistrée dans `src/Demo.Infrastructure/DependencyInjection.cs`.
