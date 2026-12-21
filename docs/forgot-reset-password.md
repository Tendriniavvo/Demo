# Forgot Password & Reset Password (version simplifiée sans token)

Ce document explique le fonctionnement des deux endpoints de récupération et de réinitialisation de mot de passe dans l'API `Demo`.

---

## Vue d'ensemble

```mermaid
sequenceDiagram
    participant C as Client
    participant API as UsersController
    participant H as Handler (Application)
    participant DB as PostgreSQL (User)
    participant E as EmailService

    Note over C,E: 1. Forgot Password
    C->>API: POST /api/users/forgot-password { email }
    API->>H: ForgotPasswordCommand
    H->>DB: GetByEmailAsync(email)
    alt Utilisateur trouvé
        H->>H: Génère un mot de passe temporaire (12 car. hex)
        H->>H: Hash avec BCrypt
        H->>DB: Remplace HashPassword en base
        H->>E: SendPasswordResetEmailAsync(email, temporaryPassword)
    end
    API-->>C: 200 OK (même message que l'email existe ou non)

    Note over C,E: 2. Reset Password
    C->>API: POST /api/users/reset-password { email, newPassword }
    API->>H: ResetPasswordCommand
    H->>DB: GetByEmailAsync(email)
    alt Utilisateur trouvé et newPassword >= 8 caractères
        H->>H: Hash newPassword avec BCrypt
        H->>DB: Met à jour HashPassword
        API-->>C: 200 OK
    else Utilisateur introuvable ou mot de passe trop court
        API-->>C: 400 Bad Request
    end
```

---

## 1. Forgot Password — `POST /api/users/forgot-password`

**Requête JSON :**
```json
{
  "email": "user@example.com"
}
```

**Déroulement étape par étape :**

1. **Contrôleur** — [`src/Demo.WebAPI/Controllers/UsersController.cs`](../src/Demo.WebAPI/Controllers/UsersController.cs)
   - Reçoit `ForgotPasswordCommand(string Email)`.
   - Envoie la commande à MediatR.
   - Retourne toujours **`200 OK`** (`"Si cet email existe, un mot de passe temporaire a été envoyé."`) afin de ne pas révéler si l'email existe ou non en base.

2. **Commande & Handler** —
   - [`src/Demo.Application/Features/User/ForgotPassword/ForgotPasswordCommand.cs`](../src/Demo.Application/Features/User/ForgotPassword/ForgotPasswordCommand.cs)
   - [`src/Demo.Application/Features/User/ForgotPassword/ForgotPasswordCommandHandler.cs`](../src/Demo.Application/Features/User/ForgotPassword/ForgotPasswordCommandHandler.cs)
   - Cherche l'utilisateur par email via `IUserRepository.GetByEmailAsync(request.Email, ct)`.
   - Si l'utilisateur n'existe pas, s'arrête silencieusement (`return Unit.Value;`).
   - Génère un **mot de passe temporaire de 12 caractères hexadécimaux** (`Convert.ToHexString(RandomNumberGenerator.GetBytes(6))`).
   - Hache ce mot de passe temporaire avec **BCrypt** via `IPasswordHasher.Hash(...)`.
   - Appelle `user.ResetPassword(newHash)` pour remplacer l'ancien hash.
   - Sauvegarde en base via `IUserRepository.UpdateAsync(...)` puis `IUnitOfWork.SaveChangesAsync(ct)`.
   - Appelle `IEmailService.SendPasswordResetEmailAsync(user.Email, temporaryPassword, ct)`.

3. **Envoi / Log** — [`src/Demo.Infrastructure/Email/EmailService.cs`](../src/Demo.Infrastructure/Email/EmailService.cs)
   - En développement, écrit le mot de passe temporaire dans les **logs de la console** pour faciliter les tests.
   - En production, c'est cette classe qu'il faut brancher sur un vrai serveur SMTP / SendGrid.

---

## 2. Reset Password — `POST /api/users/reset-password`

**Requête JSON :**
```json
{
  "email": "user@example.com",
  "newPassword": "NouveauMotDePasse123"
}
```

**Déroulement étape par étape :**

1. **Contrôleur** — [`src/Demo.WebAPI/Controllers/UsersController.cs`](../src/Demo.WebAPI/Controllers/UsersController.cs)
   - Reçoit `ResetPasswordCommand(string Email, string NewPassword)`.
   - Retourne **`200 OK`** (`"Mot de passe réinitialisé avec succès."`) en cas de succès.
   - Retourne **`400 Bad Request`** avec le message d'erreur si une `InvalidOperationException` est levée.

2. **Commande & Handler** —
   - [`src/Demo.Application/Features/User/ResetPassword/ResetPasswordCommand.cs`](../src/Demo.Application/Features/User/ResetPassword/ResetPasswordCommand.cs)
   - [`src/Demo.Application/Features/User/ResetPassword/ResetPasswordCommandHandler.cs`](../src/Demo.Application/Features/User/ResetPassword/ResetPasswordCommandHandler.cs)
   - Cherche l'utilisateur par email via `IUserRepository.GetByEmailAsync(request.Email, ct)`.
   - Si introuvable → lève `InvalidOperationException("Utilisateur introuvable.")`.
   - Vérifie la **longueur minimale** : `newPassword` doit contenir **au moins 8 caractères** → sinon lève `InvalidOperationException("Le mot de passe doit contenir au moins 8 caractères.")`.
   - Hache `request.NewPassword` avec **BCrypt** via `IPasswordHasher.Hash(...)`.
   - Appelle `user.ResetPassword(newHash)`.
   - Sauvegarde en base via `IUserRepository.UpdateAsync(...)` puis `IUnitOfWork.SaveChangesAsync(ct)`.

---

## Fichiers impliqués par couche

| Couche | Fichier | Rôle |
|---|---|---|
| **Domain** | [`src/Demo.Domain/Entity/User.cs`](../src/Demo.Domain/Entity/User.cs) | Entité `User` et méthode `ResetPassword(string newHashPassword)` |
| **Domain** | [`src/Demo.Domain/Interface/IUserRepository.cs`](../src/Demo.Domain/Interface/IUserRepository.cs) | Contrat `GetByEmailAsync` et `UpdateAsync` |
| **Application** | [`src/Demo.Application/Security/IPasswordHasher.cs`](../src/Demo.Application/Security/IPasswordHasher.cs) | Interface de hachage (`Hash`, `Verify`) |
| **Application** | [`src/Demo.Application/Security/IEmailService.cs`](../src/Demo.Application/Security/IEmailService.cs) | Interface d'envoi d'email (`SendPasswordResetEmailAsync`) |
| **Application** | [`src/Demo.Application/Features/User/ForgotPassword/ForgotPasswordCommand.cs`](../src/Demo.Application/Features/User/ForgotPassword/ForgotPasswordCommand.cs) | Commande `ForgotPassword` (`Email`) |
| **Application** | [`src/Demo.Application/Features/User/ForgotPassword/ForgotPasswordCommandHandler.cs`](../src/Demo.Application/Features/User/ForgotPassword/ForgotPasswordCommandHandler.cs) | Logique de génération et d'envoi du mot de passe temporaire |
| **Application** | [`src/Demo.Application/Features/User/ResetPassword/ResetPasswordCommand.cs`](../src/Demo.Application/Features/User/ResetPassword/ResetPasswordCommand.cs) | Commande `ResetPassword` (`Email`, `NewPassword`) |
| **Application** | [`src/Demo.Application/Features/User/ResetPassword/ResetPasswordCommandHandler.cs`](../src/Demo.Application/Features/User/ResetPassword/ResetPasswordCommandHandler.cs) | Vérification email + longueur >= 8 + mise à jour du hash |
| **Infrastructure** | [`src/Demo.Infrastructure/Repositories/UserRepository.cs`](../src/Demo.Infrastructure/Repositories/UserRepository.cs) | Implémentation EF Core de `IUserRepository` |
| **Infrastructure** | [`src/Demo.Infrastructure/Security/PasswordHasher.cs`](../src/Demo.Infrastructure/Security/PasswordHasher.cs) | Implémentation **BCrypt.Net-Next** de `IPasswordHasher` |
| **Infrastructure** | [`src/Demo.Infrastructure/Email/EmailService.cs`](../src/Demo.Infrastructure/Email/EmailService.cs) | Implémentation de `IEmailService` (log console en dev) |
| **Infrastructure** | [`src/Demo.Infrastructure/Persistence/AppDbContext.cs`](../src/Demo.Infrastructure/Persistence/AppDbContext.cs) | Mapping EF Core de la table `user` |
| **WebAPI** | [`src/Demo.WebAPI/Controllers/UsersController.cs`](../src/Demo.WebAPI/Controllers/UsersController.cs) | Endpoints HTTP `POST /api/users/forgot-password` et `POST /api/users/reset-password` |

---

> **Note de sécurité** : cette version simplifiée sans token est pratique pour apprendre et tester en local. En production, `reset-password` ne doit jamais permettre de changer le mot de passe uniquement avec un email (il faut vérifier l'ancien mot de passe ou un token/code temporaire envoyé par email).
