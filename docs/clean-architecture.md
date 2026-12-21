# Pourquoi passer par `IPasswordHasher` en Clean Architecture ?

## 1. Garder `Demo.Application` indépendant des bibliothèques techniques

En Clean Architecture, le sens des dépendances est strict :

```text
Demo.WebAPI  →  Demo.Infrastructure  →  Demo.Application  →  Demo.Domain
```

- `RegisterUserCommandHandler.cs` est dans **`Demo.Application`** (la logique métier).
- `BCrypt.Net-Next` est une **dépendance technique**, installée uniquement dans **`Demo.Infrastructure`** (`Demo.Infrastructure.csproj`).
- Sans `IPasswordHasher`, il faudrait installer `BCrypt.Net-Next` dans `Demo.Application` (la logique métier dépendrait alors d'un choix technique précis).

## 2. Changer d'algorithme en 1 seul fichier

Chez toi, le hachage/vérification est déjà utilisé à **3 endroits** :

- `RegisterUserCommandHandler.cs` (`Hash`)
- `ResetPasswordCommandHandler.cs` (`Hash`)
- `AuthService.cs` (`Verify`)

Si demain tu passes de **BCrypt** à **Argon2** ou **PBKDF2** (ou si tu modifies le `workFactor` de BCrypt), avec `IPasswordHasher` tu ne modifies que `PasswordHasher.cs`. Aucun handler ne change.

## 3. Tester les handlers facilement et rapidement (tests unitaires)

BCrypt est volontairement **lent** (pour ralentir les attaques par force brute). Dans un test unitaire de `RegisterUserCommandHandler`, grâce à `IPasswordHasher`, tu peux injecter un faux hasher (mock/fake) instantané au lieu de faire tourner BCrypt à chaque test.

## 4. Éviter les problèmes d'exécution / de runtime

Dans un gros projet, c'est ce qu'on appelle le **principe d'inversion de dépendance (DIP)** : le code métier déclare *de quoi il a besoin* (`IPasswordHasher`), et l'Infrastructure fournit *comment c'est fait* (`PasswordHasher`).

> **Et côté performance ?**
> L'appel via une interface en .NET ne coûte pratiquement **rien** (quelques nanosecondes), alors que BCrypt lui-même prend **dizaines/centaines de millisecondes**. Le « chemin plus long » n'existe qu'à la lecture du code, pas à l'exécution.
