# Guide complet — Demo (.NET / Clean Architecture + CQRS + PostgreSQL)

Ce fichier regroupe :

1. **Toutes les commandes nécessaires** (création, packages, build, migrations EF Core, lancement, test).
2. **Qui dépend de qui** entre les 4 couches (`Domain`, `Application`, `Infrastructure`, `WebAPI`).
3. **L'explication de chaque fichier avec son code exact**, d'où il vient et quelle méthode il appelle.
4. **Toutes les commandes nécessaires** (création, packages, build, migrations EF Core, lancement, test).
5. **Qui dépend de qui** entre les 4 couches (`Domain`, `Application`, `Infrastructure`, `WebAPI`).
6. **L'explication de chaque fichier avec son code exact**, d'où il vient et quelle méthode il appelle.

---

## 1. Toutes les commandes nécessaires et leur rôle (depuis `D:\ITU\AllForOne\Demo`)

#### A. Initialisation du projet (création, références et packages)

```powershell
dotnet new sln -n Demo
```

- **Rôle** : Crée le fichier solution (`Demo.slnx`) qui regroupe tous les projets au même endroit.

```powershell
dotnet new classlib -n Demo.Domain -o src/Demo.Domain
dotnet new classlib -n Demo.Application -o src/Demo.Application
dotnet new classlib -n Demo.Infrastructure -o src/Demo.Infrastructure
dotnet new webapi -n Demo.WebAPI -o src/Demo.WebAPI
```

- **Rôle** : Crée les 4 couches dans le dossier `src/` : 3 bibliothèques de classes (`classlib`) et 1 projet API Web (`webapi`). `-n` fixe le nom du projet, `-o` fixe le dossier de sortie.

```powershell
dotnet sln Demo.slnx add src/Demo.Domain/Demo.Domain.csproj
dotnet sln Demo.slnx add src/Demo.Application/Demo.Application.csproj
dotnet sln Demo.slnx add src/Demo.Infrastructure/Demo.Infrastructure.csproj
dotnet sln Demo.slnx add src/Demo.WebAPI/Demo.WebAPI.csproj
```

- **Rôle** : Rattache chaque `.csproj` au fichier solution `Demo.slnx` pour pouvoir compiler tout d'un coup avec `dotnet build Demo.slnx`.

```powershell
dotnet add src/Demo.Application/Demo.Application.csproj reference src/Demo.Domain/Demo.Domain.csproj
dotnet add src/Demo.Infrastructure/Demo.Infrastructure.csproj reference src/Demo.Application/Demo.Application.csproj
dotnet add src/Demo.WebAPI/Demo.WebAPI.csproj reference src/Demo.Application/Demo.Application.csproj src/Demo.Infrastructure/Demo.Infrastructure.csproj
```

- **Rôle** : Définit qui a le droit d'utiliser le code de qui (Clean Architecture) :
  - `Application` peut utiliser `Domain`.
  - `Infrastructure` peut utiliser `Application` (et `Domain` par transition).
  - `WebAPI` peut utiliser `Application` et `Infrastructure` pour brancher la DI au démarrage.

```powershell
dotnet add src/Demo.Application/Demo.Application.csproj package MediatR --version 12.4.1
```

- **Rôle** : Installe **MediatR** dans `Application` pour faire le lien entre `Command`/`Query` et leurs `Handler` (pattern CQRS).

```powershell
dotnet add src/Demo.Infrastructure/Demo.Infrastructure.csproj package Npgsql.EntityFrameworkCore.PostgreSQL --version 10.0.0
```

- **Rôle** : Installe le pilote **Entity Framework Core pour PostgreSQL** dans `Infrastructure` (permet d'utiliser `options.UseNpgsql(...)`).

```powershell
dotnet add src/Demo.WebAPI/Demo.WebAPI.csproj package Microsoft.EntityFrameworkCore.Design --version 10.0.0
```

- **Rôle** : Fournit les outils de design EF Core au projet de démarrage (`WebAPI`) pour que la commande `dotnet ef migrations add` puisse lire `AppDbContext` et générer les migrations.

```powershell
dotnet add src/Demo.WebAPI/Demo.WebAPI.csproj package Swashbuckle.AspNetCore
```

- **Rôle** : Installe **Swagger / Swagger UI** dans `WebAPI` pour tester les endpoints depuis le navigateur (`/swagger`).

```powershell
dotnet new tool-manifest --force
dotnet tool install dotnet-ef --version 10.0.0
```

- **Rôle** : Crée le fichier `dotnet-tools.json` et installe localement l'outil en ligne de commande `dotnet-ef` (indispensable pour exécuter `dotnet ef migrations ...` et `dotnet ef database ...`).

---

### B. Commandes quotidiennes (Build, Migrations, Base de données, Run)

```powershell
dotnet build Demo.slnx
```

- **Rôle** : Restaure les dépendances si besoin et compile les 4 projets de la solution pour vérifier qu'il n'y a aucune erreur C#.

```powershell
dotnet ef migrations add NomDeLaMigration --project src/Demo.Infrastructure --startup-project src/Demo.WebAPI
```

- **Rôle** : Compare `AppDbContext.cs` avec `AppDbContextModelSnapshot.cs` et génère les fichiers C# de migration (`Up` / `Down`) dans `Demo.Infrastructure/Migrations/`.
  - `--project src/Demo.Infrastructure` : indique où se trouve `AppDbContext` et où créer la migration.
  - `--startup-project src/Demo.WebAPI` : indique où se trouvent `Program.cs` et `appsettings.json` (la chaîne de connexion).

```powershell
dotnet ef database update --project src/Demo.Infrastructure --startup-project src/Demo.WebAPI
```

- **Rôle** : Exécute les migrations qui n'ont pas encore été appliquées sur PostgreSQL (crée la base `DemoDb` si besoin et crée/modifie les tables).

```powershell
dotnet ef migrations list --project src/Demo.Infrastructure --startup-project src/Demo.WebAPI
```

- **Rôle** : Affiche toutes les migrations existantes et indique si chacune est déjà appliquée ou en attente `(Pending)` dans PostgreSQL.

```powershell
dotnet ef migrations remove --project src/Demo.Infrastructure --startup-project src/Demo.WebAPI
```

- **Rôle** : Supprime la toute dernière migration générée (utile si vous avez fait une erreur avant de lancer `database update`).

```powershell
dotnet run --project src/Demo.WebAPI
```

- **Rôle** : Compile et démarre le serveur Web API sur `http://localhost:5112` (Swagger accessible sur `http://localhost:5112/swagger`).

```powershell
Invoke-RestMethod -Uri "http://localhost:5112/api/ingredients" -Method Post -ContentType "application/json" -Body '{"nom":"Farine","prix":2.5,"type":"solide"}'
```

- **Rôle** : Envoie une requête HTTP `POST` en JSON depuis PowerShell vers l'API (alternative à Swagger pour insérer un ingrédient).

# 7. Tester un POST en PowerShell (dans un 2e terminal pendant que l'API tourne)

Invoke-RestMethod -Uri "http://localhost:5112/api/ingredients" -Method Post -ContentType "application/json" -Body '{"nom":"Farine","prix":2.5,"type":"solide"}'

```

---

## 2. Qui dépend de qui ?

```text
Demo.WebAPI
   ├── dépend de ──▶ Demo.Application ── dépend de ──▶ Demo.Domain
   └── dépend de ──▶ Demo.Infrastructure ── dépend de ──▶ Demo.Application ──▶ Demo.Domain
```

| Couche                   | Dépend de                                             | Ne connaît jamais                         | Rôle                                                                                          |
| :----------------------- | :----------------------------------------------------- | :----------------------------------------- | :--------------------------------------------------------------------------------------------- |
| **Domain**         | Rien (C# pur)                                          | EF Core, PostgreSQL, MediatR, HTTP         | Contient les entités (`Ingredient`) et les interfaces (`IIngredientRepository`)           |
| **Application**    | `Domain` + `MediatR`                               | EF Core, PostgreSQL, HTTP (`Controller`) | Contient les `Command` / `Query` + leurs `Handler` + les `DTO`                         |
| **Infrastructure** | `Application` + `Domain` + `Npgsql EF Core`      | HTTP (`Controller`)                      | Implémente `IIngredientRepository`, configure `AppDbContext` et stocke les `Migrations` |
| **WebAPI**         | `Application` + `Infrastructure` + `Swashbuckle` | Les détails SQL                           | Reçoit les requêtes HTTP, appelle `mediator.Send(...)` (MediatR) et expose Swagger         |

---

## 3. Explication de chaque fichier avec son code (de `Domain` jusqu'à `Migration`)

---

### ÉTAPE 1 — Couche `Demo.Domain`

#### 1.1 `src/Demo.Domain/Entity/Ingredient.cs`

- **Rôle** : Représente la table métier `Ingredient`. C'est ici qu'on génère l'`Id` (`Guid.NewGuid()`) et qu'on protège les données (pas de nom vide, pas de prix négatif).
- **Appelé par** : `CreateIngredientCommandHandler`, `UpdateIngredientCommandHandler`, et lu par `IngredientRepository` / `AppDbContext`.
- **Dépend de** : Personne.

```csharp
namespace Demo.Domain.Entity;

public class Ingredient
{
    public Guid Id { get; private set; }
    public string Nom { get; private set; } = string.Empty;
    public double Prix { get; private set; }
    public string Type { get; private set; } = string.Empty;

    // Obligatoire pour qu'Entity Framework Core puisse créer l'objet depuis PostgreSQL
    private Ingredient()
    {
    }

    // Utilisé par CreateIngredientCommandHandler pour créer un nouvel ingrédient
    public Ingredient(string nom, double prix, string type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom);
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentOutOfRangeException.ThrowIfNegative(prix);

    // Utilisé par CreateIngredientCommandHandler pour créer un nouvel ingrédient
    public Ingredient(string nom, double prix, string type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom);
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentOutOfRangeException.ThrowIfNegative(prix);

        Id = Guid.NewGuid();
        Nom = nom.Trim();
        Prix = prix;
        Type = type.Trim();
    }

    // Utilisé par UpdateIngredientCommandHandler pour modifier un ingrédient existant
    public void Update(string nom, double prix, string type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom);
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentOutOfRangeException.ThrowIfNegative(prix);

        Nom = nom.Trim();
        Prix = prix;
        Type = type.Trim();
    }
}
```

#### 1.2 `src/Demo.Domain/Interface/IIngredientRepository.cs`

- **Rôle** : Contrat qui liste ce qu'on a le droit de faire sur la base de données pour `Ingredient`, **sans dire comment** (pas de code SQL ni EF Core ici).
- **Utilisé par** : Tous les `*Handler` dans `Demo.Application`.
- **Implémenté par** : `IngredientRepository` dans `Demo.Infrastructure`.

```csharp
using Demo.Domain.Entity;
namespace Demo.Domain.Interface;

public interface IIngredientRepository
{
    Task<Ingredient?> GetByIdAsync(Guid id , CancellationToken ct = default);
    Task<IReadOnlyList<Ingredient>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Ingredient ingre , CancellationToken ct = default);
    Task UpdateAsync(Ingredient ingredient , CancellationToken ct = default);
    Task DeleteAsync(Ingredient ingredient , CancellationToken ct = default);
}
```

        Id = Guid.NewGuid();
        Nom = nom.Trim();
        Prix = prix;
        Type = type.Trim();
    }

    // Utilisé par UpdateIngredientCommandHandler pour modifier un ingrédient existant
    public void Update(string nom, double prix, string type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom);
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentOutOfRangeException.ThrowIfNegative(prix);

        Nom = nom.Trim();
        Prix = prix;
        Type = type.Trim();
    }
}

```

#### 1.2 `src/Demo.Domain/Interface/IIngredientRepository.cs`
- **Rôle** : Contrat qui liste ce qu'on a le droit de faire sur la base de données pour `Ingredient`, **sans dire comment** (pas de code SQL ni EF Core ici).
- **Utilisé par** : Tous les `*Handler` dans `Demo.Application`.
- **Implémenté par** : `IngredientRepository` dans `Demo.Infrastructure`.

```csharp
using Demo.Domain.Entity;
namespace Demo.Domain.Interface;

public interface IIngredientRepository
{
    Task<Ingredient?> GetByIdAsync(Guid id , CancellationToken ct = default);
    Task<IReadOnlyList<Ingredient>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Ingredient ingre , CancellationToken ct = default);
    Task UpdateAsync(Ingredient ingredient , CancellationToken ct = default);
    Task DeleteAsync(Ingredient ingredient , CancellationToken ct = default);
}
```

---

### ÉTAPE 2 — Couche `Demo.Application` (CQRS + MediatR)

#### 2.1 `src/Demo.Application/DependencyInjection.cs`

- **Rôle** : Enregistre MediatR et scanne automatiquement tout le projet `Demo.Application` pour trouver tous les `CommandHandler` et `QueryHandler`.
- **Appelé par** : `Program.cs` (`builder.Services.AddApplication()`).

```csharp
using Microsoft.Extensions.DependencyInjection;

namespace Demo.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        return services;
    }
}
```

#### 2.2 `src/Demo.Application/Ingredient/IngredientDto.cs`

- **Rôle** : Objet simple renvoyé par l'API (au lieu de renvoyer directement l'entité `Domain`).
- **Utilisé par** : Tous les `Handler` et `IngredientsController`.

```csharp
namespace Demo.Application.Ingredient;

public record IngredientDto(Guid Id, string Nom, double Prix, string Type);
```

#### 2.3 `CreateIngredientCommand.cs` & `CreateIngredientCommandHandler.cs`

- **Rôle** :
  - `CreateIngredientCommand` transporte les données envoyées par le client (`Nom`, `Prix`, `Type`).
  - `CreateIngredientCommandHandler.Handle(...)` crée l'entité `Ingredient` (`Domain`), demande à `IIngredientRepository.AddAsync(...)` de l'enregistrer, puis renvoie un `IngredientDto`.
- **Appelé par** : `IngredientsController.Create(...)` via `mediator.Send(command)`.
- **Appelle** : `new Ingredient(...)` (`Domain/Entity/Ingredient.cs`) et `_repository.AddAsync(...)` (`IIngredientRepository` -> exécuté par `Infrastructure/Repositories/IngredientRepository.cs`).

```csharp
// CreateIngredientCommand.cs
using MediatR;

namespace Demo.Application.Ingredient.Commands.CreateIngredient;

public record CreateIngredientCommand(string Nom, double Prix, string Type) : IRequest<IngredientDto>;
```

```csharp
// CreateIngredientCommandHandler.cs
using Demo.Domain.Interface;
using MediatR;
using IngredientEntity = Demo.Domain.Entity.Ingredient;

namespace Demo.Application.Ingredient.Commands.CreateIngredient;

public class CreateIngredientCommandHandler : IRequestHandler<CreateIngredientCommand, IngredientDto>
{
    private readonly IIngredientRepository _repository;

    public CreateIngredientCommandHandler(IIngredientRepository repository)
    {
        _repository = repository;
    }

    public async Task<IngredientDto> Handle(CreateIngredientCommand request, CancellationToken cancellationToken)
    {
        var ingredient = new IngredientEntity(request.Nom, request.Prix, request.Type);
        await _repository.AddAsync(ingredient, cancellationToken);

        return new IngredientDto(ingredient.Id, ingredient.Nom, ingredient.Prix, ingredient.Type);
    }
}
```

#### 2.4 `UpdateIngredientCommand.cs` & `UpdateIngredientCommandHandler.cs`

- **Rôle** : Met à jour un ingrédient existant.
- **Appelé par** : `IngredientsController.Update(...)`.
- **Appelle** : `_repository.GetByIdAsync(...)`, `ingredient.Update(...)` (`Domain`), puis `_repository.UpdateAsync(...)`.

```csharp
// UpdateIngredientCommand.cs
using MediatR;

namespace Demo.Application.Ingredient.Commands.UpdateIngredient;

public record UpdateIngredientCommand(Guid Id, string Nom, double Prix, string Type) : IRequest<IngredientDto?>;
```

```csharp
// UpdateIngredientCommandHandler.cs
using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Ingredient.Commands.UpdateIngredient;

public class UpdateIngredientCommandHandler : IRequestHandler<UpdateIngredientCommand, IngredientDto?>
{
    private readonly IIngredientRepository _repository;

    public UpdateIngredientCommandHandler(IIngredientRepository repository)
    {
        _repository = repository;
    }

    public async Task<IngredientDto?> Handle(UpdateIngredientCommand request, CancellationToken cancellationToken)
    {
        var ingredient = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (ingredient is null)
            return null;

        ingredient.Update(request.Nom, request.Prix, request.Type);
        await _repository.UpdateAsync(ingredient, cancellationToken);

        return new IngredientDto(ingredient.Id, ingredient.Nom, ingredient.Prix, ingredient.Type);
    }
}
```

#### 2.5 `DeleteIngredientCommand.cs` & `DeleteIngredientCommandHandler.cs`

- **Rôle** : Supprime un ingrédient par son `Id`. Retourne `false` si inexistant, `true` si supprimé.
- **Appelé par** : `IngredientsController.Delete(...)`.
- **Appelle** : `_repository.GetByIdAsync(...)` puis `_repository.DeleteAsync(...)`.

```csharp
// DeleteIngredientCommand.cs
using MediatR;

namespace Demo.Application.Ingredient.Commands.DeleteIngredient;

public record DeleteIngredientCommand(Guid Id) : IRequest<bool>;
```

```csharp
// DeleteIngredientCommandHandler.cs
using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Ingredient.Commands.DeleteIngredient;

public class DeleteIngredientCommandHandler : IRequestHandler<DeleteIngredientCommand, bool>
{
    private readonly IIngredientRepository _repository;

    public DeleteIngredientCommandHandler(IIngredientRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteIngredientCommand request, CancellationToken cancellationToken)
    {
        var ingredient = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (ingredient is null)
            return false;

        await _repository.DeleteAsync(ingredient, cancellationToken);
        return true;
    }
}
```

#### 2.6 `GetAllIngredientsQuery.cs` & `GetAllIngredientsQueryHandler.cs`

- **Rôle** : Lit tous les ingrédients (lecture seule = `Query`).
- **Appelé par** : `IngredientsController.GetAll(...)`.
- **Appelle** : `_repository.GetAllAsync(...)`.

```csharp
// GetAllIngredientsQuery.cs
using MediatR;

namespace Demo.Application.Ingredient.Queries.GetAllIngredients;

public record GetAllIngredientsQuery() : IRequest<IReadOnlyList<IngredientDto>>;
```

```csharp
// GetAllIngredientsQueryHandler.cs
using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Ingredient.Queries.GetAllIngredients;

public class GetAllIngredientsQueryHandler : IRequestHandler<GetAllIngredientsQuery, IReadOnlyList<IngredientDto>>
{
    private readonly IIngredientRepository _repository;

    public GetAllIngredientsQueryHandler(IIngredientRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<IngredientDto>> Handle(GetAllIngredientsQuery request, CancellationToken cancellationToken)
    {
        var ingredients = await _repository.GetAllAsync(cancellationToken);
        return ingredients
            .Select(i => new IngredientDto(i.Id, i.Nom, i.Prix, i.Type))
            .ToList();
    }
}
```

#### 2.7 `GetIngredientByIdQuery.cs` & `GetIngredientByIdQueryHandler.cs`

- **Rôle** : Lit un seul ingrédient par son `Guid`.
- **Appelé par** : `IngredientsController.GetById(...)`.
- **Appelle** : `_repository.GetByIdAsync(...)`.

```csharp
// GetIngredientByIdQuery.cs
using MediatR;

namespace Demo.Application.Ingredient.Queries.GetIngredientById;

public record GetIngredientByIdQuery(Guid Id) : IRequest<IngredientDto?>;
```

```csharp
// GetIngredientByIdQueryHandler.cs
using Demo.Domain.Interface;
using MediatR;

namespace Demo.Application.Ingredient.Queries.GetIngredientById;

public class GetIngredientByIdQueryHandler : IRequestHandler<GetIngredientByIdQuery, IngredientDto?>
{
    private readonly IIngredientRepository _repository;

    public GetIngredientByIdQueryHandler(IIngredientRepository repository)
    {
        _repository = repository;
    }

    public async Task<IngredientDto?> Handle(GetIngredientByIdQuery request, CancellationToken cancellationToken)
    {
        var ingredient = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (ingredient is null)
            return null;

        return new IngredientDto(ingredient.Id, ingredient.Nom, ingredient.Prix, ingredient.Type);
    }
}
```

---

### ÉTAPE 3 — Couche `Demo.Infrastructure` (EF Core + PostgreSQL)

#### 3.1 `src/Demo.Infrastructure/Persistence/AppDbContext.cs`

- **Rôle** : Fait le pont entre vos classes C# (`Ingredient`) et les tables PostgreSQL (`ingredient`). C'est aussi ce fichier que lit `dotnet ef migrations add` pour savoir quelles tables créer.
- **Utilisé par** : `IngredientRepository` et les outils `dotnet ef`.
- **Dépend de** : `Ingredient` (`Domain`) et `Microsoft.EntityFrameworkCore`.

```csharp
using Demo.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace Demo.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Représente la table "ingredient" dans PostgreSQL
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Ingredient>(entity =>
        {
            entity.ToTable("ingredient");
            entity.HasKey(i => i.Id);

            entity.Property(i => i.Id).HasColumnName("id");
            entity.Property(i => i.Nom).HasColumnName("nom").HasMaxLength(255).IsRequired();
            entity.Property(i => i.Prix).HasColumnName("prix").IsRequired();
            entity.Property(i => i.Type).HasColumnName("type").HasMaxLength(50).IsRequired();
        });
    }
}
```

#### 3.2 `src/Demo.Infrastructure/Repositories/IngredientRepository.cs`

- **Rôle** : Implémentation concrète de `IIngredientRepository` avec EF Core. Traduit chaque appel (`AddAsync`, `GetByIdAsync`, etc.) en requêtes SQL sur PostgreSQL via `_context`.
- **Dépend de** : `IIngredientRepository` (`Domain`) et `AppDbContext` (`Infrastructure`).

#### 3.2 `src/Demo.Infrastructure/Repositories/IngredientRepository.cs`

- **Rôle** : Implémentation concrète de `IIngredientRepository` avec EF Core. Traduit chaque appel (`AddAsync`, `GetByIdAsync`, etc.) en requêtes SQL sur PostgreSQL via `_context`.
- **Dépend de** : `IIngredientRepository` (`Domain`) et `AppDbContext` (`Infrastructure`).

```csharp
using Demo.Domain.Entity;
using Demo.Domain.Interface;
using Demo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Demo.Infrastructure.Repositories;

public class IngredientRepository : IIngredientRepository
{
    private readonly AppDbContext _context;

    public IngredientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Ingredient?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Ingredients.FirstOrDefaultAsync(i => i.Id == id, ct);
    }

    public async Task<IReadOnlyList<Ingredient>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Ingredients
            .AsNoTracking()
            .OrderBy(i => i.Nom)
            .ToListAsync(ct);
    }

    public async Task AddAsync(Ingredient ingredient, CancellationToken ct = default)
    {
        await _context.Ingredients.AddAsync(ingredient, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Ingredient ingredient, CancellationToken ct = default)
    {
        _context.Ingredients.Update(ingredient);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Ingredient ingredient, CancellationToken ct = default)
    {
        _context.Ingredients.Remove(ingredient);
        await _context.SaveChangesAsync(ct);
    }
}
```

#### 3.3 `src/Demo.Infrastructure/DependencyInjection.cs`

- **Rôle** : Enregistre PostgreSQL (`AppDbContext`) et lie l'interface `IIngredientRepository` à la classe `IngredientRepository`.
- **Appelé par** : `Program.cs` (`builder.Services.AddInfrastructure(builder.Configuration)`).

```csharp
using Demo.Domain.Interface;
using Demo.Infrastructure.Persistence;
using Demo.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Demo.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Quand un Handler demande IIngredientRepository, DI fournit IngredientRepository
        services.AddScoped<IIngredientRepository, IngredientRepository>();

        return services;
    }
}
```

---

### ÉTAPE 4 — Les Migrations (`src/Demo.Infrastructure/Migrations/`)

#### 4.1 `20261214024319_InitialIngredient.cs`

- **Rôle** : Fichier généré automatiquement par `dotnet ef migrations add InitialIngredient`.
  - `Up(...)` est exécuté par `dotnet ef database update` pour **créer** la table dans PostgreSQL.
  - `Down(...)` permet de revenir en arrière et **supprimer** la table.

```csharp
public partial class InitialIngredient : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ingredient",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                nom = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                prix = table.Column<double>(type: "double precision", nullable: false),
                type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ingredient", x => x.id);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ingredient");
    }
}
```

#### 4.2 `20261214024319_InitialIngredient.Designer.cs` & `AppDbContextModelSnapshot.cs`

- **Rôle** :
  - `*.Designer.cs` : Métadonnées internes de cette migration (ne pas modifier à la main).
  - `AppDbContextModelSnapshot.cs` : Photo de l'état actuel de vos tables. À la prochaine commande `dotnet ef migrations add ...`, EF Core compare votre `AppDbContext.cs` actuel avec ce snapshot pour générer uniquement les différences.

---

### ÉTAPE 5 — Couche `Demo.WebAPI` (HTTP + Swagger + Démarrage)

#### 5.1 `src/Demo.WebAPI/Controllers/IngredientsController.cs`

- **Rôle** : Point d'entrée HTTP (`/api/ingredients`). Reçoit les appels de Swagger/clients, crée la `Command` ou `Query` correspondante et l'envoie à MediatR (`mediator.Send(...)`).
- **Dépend de** : `MediatR` (`IMediator`) et les `Command`/`Query`/`IngredientDto` de `Demo.Application`.

```csharp
using Demo.Application.Ingredient;
using Demo.Application.Ingredient.Commands.CreateIngredient;
using Demo.Application.Ingredient.Commands.DeleteIngredient;
using Demo.Application.Ingredient.Commands.UpdateIngredient;
using Demo.Application.Ingredient.Queries.GetAllIngredients;
using Demo.Application.Ingredient.Queries.GetIngredientById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Demo.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IngredientsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<IngredientDto>>> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllIngredientsQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<IngredientDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetIngredientByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<IngredientDto>> Create([FromBody] CreateIngredientCommand command, CancellationToken ct)
    {
        var created = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<IngredientDto>> Update(Guid id, [FromBody] UpdateIngredientRequest request, CancellationToken ct)
    {
        var updated = await mediator.Send(new UpdateIngredientCommand(id, request.Nom, request.Prix, request.Type), ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeleteIngredientCommand(id), ct);
        return deleted ? NoContent() : NotFound();
    }
}

public record UpdateIngredientRequest(string Nom, double Prix, string Type);
```

#### 5.2 `src/Demo.WebAPI/Program.cs`

- **Rôle** : Démarre l'application, branche les services (`Controllers`, `Swagger`, `AddApplication()`, `AddInfrastructure(...)`) et active Swagger en mode développement.

```csharp
using Demo.Application;
using Demo.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
```

#### 5.3 `src/Demo.WebAPI/appsettings.json` & `Properties/launchSettings.json`

- `appsettings.json` : Contient la chaîne de connexion `DefaultConnection` (`Host=localhost;Port=5432;Database=DemoDb;Username=postgres;Password=postgres`) lue par `Infrastructure/DependencyInjection.cs`.
- `Properties/launchSettings.json` : Définit les ports locaux (`http://localhost:5112` et `https://localhost:7095`) et `ASPNETCORE_ENVIRONMENT=Development` (ce qui active Swagger).

---

## 4. Reproduire exactement la même chose pour `Plat` et `Recette`

1. **Domain** : Ajouter `private Plat() {}` et `Update(...)` dans `Plat.cs` (et pareil dans `Recette.cs`).
2. **Infrastructure** :
   - Ajouter `public DbSet<Plat> Plats => Set<Plat>();` et son `modelBuilder.Entity<Plat>(...)` dans `AppDbContext.cs`.
   - Créer `PlatRepository.cs` implémentant `IPlatRepository`.
   - Ajouter `services.AddScoped<IPlatRepository, PlatRepository>();` dans `Demo.Infrastructure/DependencyInjection.cs`.
3. **Migration** :
   ```powershell
   dotnet ef migrations add AddPlatAndRecette --project src/Demo.Infrastructure --startup-project src/Demo.WebAPI
   dotnet ef database update --project src/Demo.Infrastructure --startup-project src/Demo.WebAPI
   ```
4. **Application** : Créer `PlatDto`, `Commands/` (`CreatePlat`, `UpdatePlat`, `DeletePlat`) et `Queries/` (`GetAllPlats`, `GetPlatById`) avec leurs `Handler`.
5. **WebAPI** : Créer `PlatsController.cs` qui injecte `IMediator` et appelle `mediator.Send(...)`.

---

## 5. Glossaire : explication de `CancellationToken`, `.AsNoTracking()` et de toutes les fonctions utilisées

### A. Asynchrone & Annulation

#### `CancellationToken ct = default`

- **C'est quoi ?** Un « signal d'annulation » propagé du contrôleur HTTP jusqu'à PostgreSQL.
- **À quoi ça sert ?** Si l'utilisateur ferme son navigateur ou annule une requête longue, ASP.NET Core déclenche le `CancellationToken`, ce qui permet à EF Core d'annuler la requête SQL en cours au lieu de gaspiller du CPU et des connexions.
- **`= default`** : rend le paramètre optionnel (si l'appelant ne fournit pas de token, C# passe `CancellationToken.None`).

#### `async` / `await` / `Task` / `Task<T>`

- **`Task`** : représente une opération asynchrone qui ne renvoie pas de valeur (équivalent asynchrone de `void`).
- **`Task<T>`** : représente une opération asynchrone qui renverra une valeur de type `T` (ex. `Task<Plat?>`, `Task<bool>`).
- **`async`** : autorise l'utilisation de `await` dans la méthode.
- **`await`** : attend la fin de l'opération (ex. requête PostgreSQL) **sans bloquer le thread** du serveur web.

#### `Task.CompletedTask`

- **C'est quoi ?** Une `Task` déjà terminée.
- **Pourquoi l'utiliser dans `UpdateAsync` / `DeleteAsync` ?** Parce que `_context.Plats.Update(...)` et `.Remove(...)` sont synchrones en mémoire (ils marquent juste l'entité comme modifiée/supprimée avant `UnitOfWork.SaveChangesAsync`), mais l'interface demande un retour `Task`.

---

### B. Entity Framework Core (Repositories & `AppDbContext`)

#### `.AsNoTracking()`

- **C'est quoi ?** Une option EF Core utilisée en lecture (`GetAllAsync`).
- **À quoi ça sert ?** Normalement, EF Core garde en mémoire une copie (« tracking ») de chaque objet lu pour détecter d'éventuelles modifications avant `SaveChangesAsync()`.
- **Pourquoi l'ajouter sur `GetAllAsync` ?** Quand on veut seulement **afficher** une liste (sans la modifier), `.AsNoTracking()` désactive ce suivi : c'est **plus rapide** et consomme **moins de mémoire**.
- **Attention** : On ne met **pas** `.AsNoTracking()` dans `GetByIdAsync` si cet objet va ensuite être modifié (`Update`) ou supprimé (`Delete`).

#### `.FirstOrDefaultAsync(i => i.Id == id, ct)`

- Exécute un `SELECT ... LIMIT 1` en base pour trouver le premier élément correspondant à la condition. Retourne `null` s'il n'existe pas.

#### `.ToListAsync(ct)`

- Exécute réellement la requête SQL sur PostgreSQL et matérialise toutes les lignes dans une `List<T>`.

#### `.OrderBy(i => i.Nom)`

- Ajoute un `ORDER BY nom` à la requête SQL pour trier les résultats par ordre alphabétique.

#### `.AddAsync(entity, ct)` / `.Update(entity)` / `.Remove(entity)`

- **`.AddAsync(...)`** : indique à EF Core d'insérer (`INSERT`) cette nouvelle entité lors du prochain `SaveChangesAsync`.
- **`.Update(...)`** : indique à EF Core de mettre à jour (`UPDATE`) cette entité lors du prochain `SaveChangesAsync`.
- **`.Remove(...)`** : indique à EF Core de supprimer (`DELETE`) cette entité lors du prochain `SaveChangesAsync`.

#### `SaveChangesAsync(ct)` (dans `UnitOfWork`)

- C'est la méthode qui **envoie réellement** tous les `INSERT`, `UPDATE` et `DELETE` en attente vers PostgreSQL dans une transaction. Si tout réussit, elle retourne le nombre de lignes modifiées (`Task<int>`).

#### `DbSet<T>` (`public DbSet<Ingredient> Ingredients => Set<Ingredient>();`)

- Représente une table dans `AppDbContext` et permet de faire des requêtes LINQ dessus (`_context.Ingredients...`).

#### `OnModelCreating` & Fluent API (`ToTable`, `HasKey`, `Property`, `HasColumnName`, `HasMaxLength`, `IsRequired`)

- **`ToTable("ingredient")`** : fixe le nom exact de la table PostgreSQL.
- **`HasKey(i => i.Id)`** : définit la clé primaire (`PRIMARY KEY`).
- **`HasColumnName("nom")`** : fixe le nom exact de la colonne en base.
- **`HasMaxLength(255)`** : limite la taille en base (`VARCHAR(255)`).
- **`IsRequired()`** : rend la colonne `NOT NULL`.

---

### C. C# moderne, LINQ & Validation

#### Constructeur primaire (`public class XxxHandler(IRepo repo, IUnitOfWork uow) : IRequestHandler<...>`)

- Syntaxe C# 12+ qui remplace le champ `private readonly` + le constructeur classique : les dépendances sont écrites directement après le nom de la classe et utilisables dans toutes les méthodes du handler.

#### `public class` vs `public record` vs `public sealed record`

| Type                               | Modifiable ?                            | Héritable ?                                    | Égalité                             | Où l'utiliser dans le projet                                                                                                 |
| :--------------------------------- | :-------------------------------------- | :---------------------------------------------- | :------------------------------------ | :---------------------------------------------------------------------------------------------------------------------------- |
| **`public class`**         | Oui (méthodes comme `Update(...)`)   | Oui                                             | Par référence (adresse mémoire)    | **Entités** (`Ingredient`, `Plat`, `Recette`), **Handlers**, **Repositories**, **Controllers** |
| **`public record`**        | Non (immuable par défaut via `init`) | Oui                                             | Par valeur (contenu des propriétés) | **DTOs**, **Commands**, **Queries**                                                                         |
| **`public sealed record`** | Non (immuable par défaut via `init`) | **Non** (`sealed` interdit l'héritage) | Par valeur                            | **DTOs**, **Commands**, **Queries** (recommandé pour les messages CQRS)                                    |

- **Pourquoi pas `public class` pour les Commands, Queries et DTOs ?**

  - Avec `public class`, il faut écrire plus de code (constructeur + propriétés), l'objet est souvent modifiable par erreur en cours de traitement, et `a == b` compare les adresses mémoire au lieu des données.
  - Un `record` tient en **1 seule ligne** (`public record IngredientDto(Guid Id, string Nom, double Prix, string Type);`), garantit l'**immuabilité** (personne ne peut altérer la commande entre le Controller et le Handler) et génère automatiquement `Equals`, `GetHashCode` et `ToString`.
  - À l'inverse, on **garde `public class` pour les Entités** (`Domain/Entity`) car EF Core a besoin de suivre l'objet en mémoire et de pouvoir modifier son état via `Update(...)`.
- **Pourquoi ajouter `sealed` (`public sealed record`) plutôt que `public record` ?**

  1. **Éviter l'héritage sur un message CQRS** : une `Command` ou une `Query` doit être un message exact et fermé pour MediatR (si quelqu'un hérite d'une `Command`, le routage MediatR et la comparaison d'égalité entre parent/enfant deviennent ambigus).
  2. **Performance (.NET JIT)** : comme `sealed` garantit qu'il n'existe aucune sous-classe, le compilateur .NET (JIT) peut optimiser les appels de méthodes (`Equals`, `GetHashCode`, `ToString`, dispatch) sans vérification virtuelle.
  3. **Intention claire** : indique immédiatement aux autres développeurs que ce DTO / cette requête est un modèle final qu'on ne doit pas étendre par héritage.

*(Note : dans ce projet, les fichiers utilisent actuellement `public record` ; vous pouvez ajouter `sealed` devant chacun — ex. `public sealed record CreateIngredientCommand(...)` — sans rien changer d'autre.)*

#### `IReadOnlyList<T>`

- Interface indiquant une liste qu'on peut lire/parcourir (`foreach`, `.Count`, `[index]`), mais qu'on ne doit pas modifier (pas d'`.Add()` ou `.Remove()`).

#### `.Select(i => new IngredientDto(...)).ToList()`

- **`.Select(...)`** (LINQ) transforme chaque entité `Ingredient` en `IngredientDto` (projection).
- **`.ToList()`** exécute cette transformation en mémoire pour produire la liste finale.

#### `Guid.NewGuid()`

- Génère un identifiant unique universel (UUID v4) en C# lors de la création de l'entité.

#### `ArgumentException.ThrowIfNullOrWhiteSpace(nom)` & `ArgumentOutOfRangeException.ThrowIfNegative(prix)`

- Méthodes de garde intégrées à .NET : lèvent immédiatement une exception si `nom` est `null`/vide/espaces ou si `prix < 0`, garantissant qu'aucune entité invalide n'existe en mémoire.

#### `is null` et `?` (`PlatDto?`)

- **`?`** indique que la valeur peut être `null` (ex. quand un `GetById` ou `Update` ne trouve pas l'élément en base).
- **`is null`** est la façon recommandée et sûre en C# moderne de tester la nullité.

---

### D. MediatR (CQRS)

#### `IRequest<TResponse>`

- Marque un `record` comme une requête MediatR (`Command` ou `Query`) qui attend une réponse de type `TResponse` (ex. `IRequest<IngredientDto>`, `IRequest<bool>`).

#### `IRequestHandler<TRequest, TResponse>`

- Interface implémentée par le handler qui traite `TRequest` et renvoie `Task<TResponse>` via sa méthode `Handle(...)`.

#### `IMediator` et `mediator.Send(request, ct)`

- `IMediator` est le médiateur injecté dans le contrôleur. `mediator.Send(...)` trouve automatiquement le handler correspondant à la `Command` ou `Query` et exécute `Handle(...)`.

---

### E. ASP.NET Core WebAPI & Injection de Dépendances

#### `AddScoped<IInterface, Implementation>()`

- Enregistre un service dans le conteneur d'injection de dépendances avec une durée de vie **par requête HTTP** (`Scoped`) : une même instance de `AppDbContext` / `UnitOfWork` / Repository est partagée pendant toute la durée d'une requête HTTP, puis libérée à la fin.

#### Attributs de contrôleur (`[ApiController]`, `[Route]`, `[HttpGet]`, `[HttpPost]`, `[HttpPut]`, `[HttpDelete]`)

- **`[ApiController]`** : active les comportements automatiques d'API (validation du modèle, réponses 400 automatiques, binding JSON).
- **`[Route("api/[controller]")]`** : génère l'URL à partir du nom du contrôleur (`IngredientsController` -> `/api/ingredients`).
- **`[HttpGet]`, `[HttpGet("{id:guid}")]`, `[HttpPost]`, `[HttpPut("{id:guid}")]`, `[HttpDelete("{id:guid}")]`** : associent chaque méthode C# à un verbe HTTP et contraignent `{id:guid}` à être un `Guid` valide.

#### Attributs de provenance des paramètres (`[FromBody]`, `[FromQuery]`, `[FromRoute]`, etc.)

Ils indiquent à ASP.NET Core **où lire** la valeur d'un paramètre dans la requête HTTP :

| Attribut                     | Où sont lues les données ?                                        | Quand l'utiliser ?                                                                                               | Exemple concret                                         |
| :--------------------------- | :------------------------------------------------------------------ | :--------------------------------------------------------------------------------------------------------------- | :------------------------------------------------------ |
| **`[FromBody]`**     | Dans le **corps JSON** de la requête                         | `POST` / `PUT` / `PATCH` pour envoyer un objet complexe (création, modification)                          | `Create([FromBody] CreateIngredientCommand command)`  |
| **`[FromQuery]`**    | Dans l'URL **après `?`** (`?TriPar=prix&TriDesc=true`)   | `GET` pour **filtrer, trier ou paginer**                                                                 | `GetTries([FromQuery] TriParameters parametres)`      |
| **`[FromRoute]`**    | Directement dans le **chemin de l'URL** (`/api/plats/{id}`) | Identifier une ressource précise (`id`, `slug`). *(Implicite sur `{id:guid}` avec `[ApiController]`)* | `GetById([FromRoute] Guid id)`                        |
| **`[FromHeader]`**   | Dans les **en-têtes HTTP** (`Headers`)                     | Lire un token custom, langue (`Accept-Language`), clé API, version                                            | `Get([FromHeader(Name = "X-Api-Key")] string apiKey)` |
| **`[FromForm]`**     | Dans un formulaire **`multipart/form-data`**                | Upload de **fichiers** (`IFormFile`) ou formulaire HTML classique                                        | `Upload([FromForm] IFormFile image)`                  |
| **`[FromServices]`** | Depuis le **conteneur DI** (sans passer par HTTP)             | Injecter un service (`IMediator`, logger…) uniquement dans **une seule action** au lieu du constructeur | `Get([FromServices] IMediator mediator)`              |

**Comment choisir rapidement ?**

1. C'est un **ID dans l'URL** (`/api/ingredients/123-...`) → **`[FromRoute]`** (ou rien avec `[ApiController]`, il le détecte via `{id}`).
2. Ce sont des **critères de recherche / tri / pagination** dans l'URL (`?TriPar=nom&TriDesc=false`) → **`[FromQuery]`** *(car `GET` n'a pas de body)*.
3. C'est un **objet JSON** envoyé pour créer ou modifier (`POST`, `PUT`) → **`[FromBody]`**.
4. C'est un **fichier** envoyé → **`[FromForm]`**.
5. C'est une info technique dans les **en-têtes HTTP** → **`[FromHeader]`**.
6. On peut aussi **combiner** plusieurs sources dans une même méthode, comme dans `Update` :
   ```csharp
   [HttpPut("{id:guid}")]
   public async Task<ActionResult<PlatDto>> Update(
       [FromRoute] Guid id,                 // vient de l'URL : /api/plats/{id}
       [FromBody] UpdatePlatRequest request, // vient du JSON dans le Body
       CancellationToken ct)
   ```

#### Réponses HTTP (`Ok`, `CreatedAtAction`, `NoContent`, `NotFound`)

- **`Ok(result)`** -> `200 OK` avec les données JSON.
- **`CreatedAtAction(nameof(GetById), new { id = created.Id }, created)`** -> `201 Created` avec l'objet créé et l'en-tête `Location` pointant vers son URL `GET`.
- **`NoContent()`** -> `204 No Content` (succès d'une suppression sans corps de réponse).
- **`NotFound()`** -> `404 Not Found` (quand l'ID demandé n'existe pas).

---

## 6. Tri et Filtres simples (`Plat`) : étapes, code et méthodes utilisées

Au lieu d'un tri générique avec réflexion (`TriExtensions`), le tri et les filtres sont écrits **directement et simplement** dans `PlatRepository` avec des requêtes LINQ classiques (`Where`, `switch`, `OrderBy`).

### A. Les 4 étapes (de `Domain` jusqu'à `WebAPI`)

#### Étape 1 — `Domain` : définir les paramètres de tri et de filtre (`src/Demo.Domain/Common/TriParameters.cs`)

On regroupe dans une seule classe tous les critères que l'utilisateur peut envoyer dans l'URL :

```csharp
namespace Demo.Domain.Common;

public class TriParameters
{
    public string? TriPar { get; set; }
    public bool TriDesc { get; set; }

    public string? Nom { get; set; }
    public decimal? PrixMin { get; set; }
    public decimal? PrixMax { get; set; }
}
```

- `TriPar` : colonne de tri (`"nom"` ou `"prix"`).
- `TriDesc` : `false` = croissant (`ASC`), `true` = décroissant (`DESC`).
- `Nom`, `PrixMin`, `PrixMax` : filtres optionnels (tous nullables `?` pour n'être appliqués que s'ils sont renseignés).

#### Étape 2 — `Domain` : déclarer la méthode dans l'interface (`src/Demo.Domain/Interface/IPlatRepository.cs`)

```csharp
Task<List<Plat>> GetTriesAsync(TriParameters triParameters, CancellationToken ct = default);
```

#### Étape 3 — `Infrastructure` : filtrer et trier dans le Repository (`src/Demo.Infrastructure/Repositories/PlatRepository.cs`)

On construit la requête `IQueryable<Plat>` étape par étape, puis on l'exécute une seule fois à la fin avec `.ToListAsync(ct)` :

```csharp
public async Task<List<Plat>> GetTriesAsync(TriParameters parametres, CancellationToken ct = default)
{
    var query = _context.Plats.AsNoTracking();

    if (!string.IsNullOrWhiteSpace(parametres.Nom))
    {
        query = query.Where(p => p.Nom.Contains(parametres.Nom));
    }

    if (parametres.PrixMin.HasValue)
    {
        var prixMin = (double)parametres.PrixMin.Value;
        query = query.Where(p => p.Prix >= prixMin);
    }

    if (parametres.PrixMax.HasValue)
    {
        var prixMax = (double)parametres.PrixMax.Value;
        query = query.Where(p => p.Prix <= prixMax);
    }

    query = parametres.TriPar?.Trim().ToLowerInvariant() switch
    {
        "nom" => parametres.TriDesc ? query.OrderByDescending(p => p.Nom) : query.OrderBy(p => p.Nom),
        "prix" => parametres.TriDesc ? query.OrderByDescending(p => p.Prix) : query.OrderBy(p => p.Prix),
        _ => query
    };

    return await query.ToListAsync(ct);
}
```

> **Important :** Tant qu'on n'a pas appelé `.ToListAsync(ct)`, aucun SQL n'est envoyé à PostgreSQL. EF Core combine tous les `.Where(...)` et le `.OrderBy(...)` en **une seule requête SQL** `SELECT ... WHERE ... ORDER BY ...`.

#### Étape 4 — `Application` + `WebAPI` : Query, Handler et Endpoint

1. **Query** (`src/Demo.Application/Plat/Queries/GetPlatTries/GetPlatTriesQuery.cs`) :

   ```csharp
   public class GetPlatTriesQuery : IRequest<List<PlatDto>>
   {
       public TriParameters triParameters { get; set; } = new();
   }
   ```
2. **Handler** (`src/Demo.Application/Plat/Queries/GetPlatTries/GetPlatTriesQueryHndler.cs`) :

   ```csharp
   public class GetPlatTriesQueryHandler(
       IPlatRepository repository) : IRequestHandler<GetPlatTriesQuery, List<PlatDto>>
   {
       public async Task<List<PlatDto>> Handle(GetPlatTriesQuery request, CancellationToken ct)
       {
           var plats = await repository.GetTriesAsync(request.triParameters, ct);
           return plats.Select(plat => new PlatDto(plat.Id, plat.Nom, plat.Prix, plat.Info)).ToList();
       }
   }
   ```
3. **Controller** (`src/Demo.WebAPI/Controllers/PlatsControllers.cs`) :

   ```csharp
   [HttpGet("tries")]
   public async Task<IActionResult> GetTries([FromQuery] TriParameters triParameters, CancellationToken ct)
   {
       var result = await mediator.Send(new GetPlatTriesQuery { triParameters = triParameters }, ct);
       return Ok(result);
   }
   ```

   Exemple d'URL générée : `GET /api/Plats/tries?Nom=Pizza&PrixMin=5&PrixMax=20&TriPar=prix&TriDesc=true`

---

### B. Explication des méthodes et expressions utilisées

| Élément                                                        | Rôle et explication                                                                                                                                                       |
| :--------------------------------------------------------------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **`var query = _context.Plats.AsNoTracking();`**         | Crée une requête `IQueryable<Plat>` en lecture seule, sans encore interroger PostgreSQL.                                                                               |
| **`query.Where(p => ...)`**                              | Ajoute une condition `WHERE` à la requête SQL. Chaque `if` ajoute son `AND` uniquement si le filtre est fourni.                                                    |
| **`p.Nom.Contains(parametres.Nom)`**                     | Traduit par EF Core en SQL (`LIKE '%valeur%'`) pour rechercher les plats dont le nom contient le texte saisi.                                                            |
| **`.HasValue` et `.Value`**                            | Pour un type nullable (`decimal? PrixMin`), `.HasValue` vérifie qu'une valeur a bien été envoyée (`!= null`) et `.Value` récupère le nombre.                 |
| **`(double)parametres.PrixMin.Value`**                   | Convertit le `decimal` de `TriParameters` en `double`, car `Plat.Prix` est de type `double` (EF Core exige des types compatibles pour comparer `>=` / `<=`). |
| **`parametres.TriPar?.Trim().ToLowerInvariant()`**       | Nettoie la chaîne (`" Nom "` -> `"nom"`) tout en évitant une erreur si `TriPar` vaut `null` grâce à `?.`.                                                    |
| **`switch { "nom" => ..., "prix" => ..., _ => query }`** | Expression `switch` C# moderne : choisit le tri selon la colonne demandée. `_` est le cas par défaut (aucun tri si `TriPar` est vide ou inconnu).                  |
| **`cond ? a : b` (opérateur ternaire)**                 | Si `TriDesc` est `true`, applique `OrderByDescending` (`DESC`), sinon `OrderBy` (`ASC`).                                                                       |
| **`.ToListAsync(ct)`**                                   | Exécute enfin la requête SQL complète sur PostgreSQL et renvoie la `List<Plat>`.                                                                                      |
| **`[FromQuery]`**                                        | Lit `TriPar`, `TriDesc`, `Nom`, `PrixMin`, `PrixMax` directement depuis les paramètres d'URL (`?...`).                                                        |

---

### C. Comment reproduire le même filtre/tri sur `Ingredient` ?

1. Ajouter `Task<List<Ingredient>> GetTriesAsync(TriParameters parametres, CancellationToken ct = default);` dans `IIngredientRepository`.
2. Implémenter `GetTriesAsync` dans `IngredientRepository` sur `_context.Ingredients.AsNoTracking()` avec les mêmes `if` (`Nom`, `PrixMin`, `PrixMax`) et le `switch` sur `TriPar`.
3. Créer `GetIngredientTriesQuery` + `Handler` dans `Demo.Application` et `[HttpGet("tries")]` dans `IngredientsController`.
