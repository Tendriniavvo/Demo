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

### A. Initialisation du projet (création, références et packages)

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
| **WebAPI**         | `Application` + `Infrastructure` + `Swashbuckle` | Les détails SQL                           | Reçoit les requêtes HTTP, appelle `_sender.Send(...)` (MediatR) et expose Swagger          |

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
- **Appelé par** : `IngredientsController.Create(...)` via `_sender.Send(command)`.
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

- **Rôle** : Point d'entrée HTTP (`/api/ingredients`). Reçoit les appels de Swagger/clients, crée la `Command` ou `Query` correspondante et l'envoie à MediatR (`_sender.Send(...)`).
- **Dépend de** : `MediatR` (`ISender`) et les `Command`/`Query`/`IngredientDto` de `Demo.Application`.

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
public class IngredientsController : ControllerBase
{
    private readonly ISender _sender;

    public IngredientsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<IngredientDto>>> GetAll(CancellationToken ct)
    {
        var result = await _sender.Send(new GetAllIngredientsQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<IngredientDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetIngredientByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<IngredientDto>> Create([FromBody] CreateIngredientCommand command, CancellationToken ct)
    {
        var created = await _sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<IngredientDto>> Update(Guid id, [FromBody] UpdateIngredientRequest request, CancellationToken ct)
    {
        var updated = await _sender.Send(new UpdateIngredientCommand(id, request.Nom, request.Prix, request.Type), ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await _sender.Send(new DeleteIngredientCommand(id), ct);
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
5. **WebAPI** : Créer `PlatsController.cs` qui injecte `ISender` et appelle `_sender.Send(...)`.
