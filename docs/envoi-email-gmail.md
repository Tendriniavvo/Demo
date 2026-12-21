# Envoi d'e-mail avec Gmail (SMTP & App Password)

Ce document explique comment fonctionne l'envoi d'e-mail dans le projet `Demo` (utilisé par la fonctionnalité **Forgot Password**), comment le configurer avec **Gmail**, et comment diagnostiquer les erreurs les plus courantes.

---

## 1. Objectif

1. **Vérifier l'identité de l'utilisateur** : seul le propriétaire de la boîte e-mail associée au compte reçoit le mot de passe temporaire (l'API ne le renvoie jamais dans la réponse HTTP).
2. **Respecter la Clean Architecture (DIP)** : la couche `Demo.Application` dépend uniquement de l'interface `IEmailService`, tandis que l'implémentation technique Gmail vit dans `Demo.Infrastructure`.

---

## 2. Architecture & fichiers impliqués

```mermaid
sequenceDiagram
    participant C as Client
    participant API as UsersController
    participant H as ForgotPasswordCommandHandler
    participant I as IEmailService (Application)
    participant S as EmailService (Infrastructure)
    participant G as Gmail SMTP (smtp.gmail.com)

    C->>API: POST /api/users/forgot-password { email }
    API->>H: ForgotPasswordCommand
    H->>H: Génère un mot de passe temporaire + hash BCrypt
    H->>I: SendPasswordResetEmailAsync(email, temporaryPassword)
    I-->>S: Implémentation injectée par DI
    S->>G: Connexion TLS + AUTH (App Password) + SendMail
    G-->>C: E-mail reçu dans la boîte de réception
    API-->>C: 200 OK
```

| Couche | Fichier | Rôle |
|---|---|---|
| **Application** | [`src/Demo.Application/Security/IEmailService.cs`](../src/Demo.Application/Security/IEmailService.cs) | Contrat d'envoi d'e-mail (`SendPasswordResetEmailAsync`). |
| **Application** | [`src/Demo.Application/Features/User/ForgotPassword/ForgotPasswordCommandHandler.cs`](../src/Demo.Application/Features/User/ForgotPassword/ForgotPasswordCommandHandler.cs) | Génère le mot de passe temporaire, le hache en base, puis appelle `IEmailService`. |
| **Infrastructure** | [`src/Demo.Infrastructure/Email/EmailSettings.cs`](../src/Demo.Infrastructure/Email/EmailSettings.cs) | Classe de configuration (`Host`, `Port`, `Username`, `AppPassword`, `FromName`). |
| **Infrastructure** | [`src/Demo.Infrastructure/Email/EmailService.cs`](../src/Demo.Infrastructure/Email/EmailService.cs) | Implémentation SMTP Gmail de `IEmailService`. |
| **Infrastructure** | [`src/Demo.Infrastructure/DependencyInjection.cs`](../src/Demo.Infrastructure/DependencyInjection.cs) | Charge `EmailSettings` depuis la configuration et enregistre `IEmailService` → `EmailService`. |
| **WebAPI** | [`src/Demo.WebAPI/appsettings.json`](../src/Demo.WebAPI/appsettings.json) | Contient la section `EmailSettings` (ou mieux : surchargée via `dotnet user-secrets`). |

---

## 3. Configuration Gmail (App Password)

Google n'accepte **pas** le mot de passe habituel d'un compte Gmail pour SMTP : il faut générer un **App Password** (mot de passe d'application de 16 caractères).

1. Activer la **validation en deux étapes (2FA)** sur le compte Google.
2. Ouvrir **Compte Google → Sécurité → Mots de passe des applications** (<https://myaccount.google.com/apppasswords>).
3. Créer un nouveau mot de passe (ex. `DemoAPI`) → Google fournit 16 caractères (ex. `abcd efgh ijkl mnop`).

### Configuration dans `appsettings.json` (format)

```json
"EmailSettings": {
  "Host": "smtp.gmail.com",
  "Port": 587,
  "Username": "ton.email@gmail.com",
  "AppPassword": "REMPLACER_PAR_APP_PASSWORD_16_CARACTERES",
  "FromName": "DemoAPI"
}
```

> **Sécurité** : ne jamais commiter son vrai `AppPassword` dans Git. En local, préférer **User Secrets** :
> ```powershell
> dotnet user-secrets init --project src\Demo.WebAPI
> dotnet user-secrets set "EmailSettings:Username" "ton.email@gmail.com" --project src\Demo.WebAPI
> dotnet user-secrets set "EmailSettings:AppPassword" "abcdefghijklmnop" --project src\Demo.WebAPI
> ```
> Les `user-secrets` surchargent automatiquement les valeurs de `appsettings.json` en mode `Development`.

---

## 4. Fonctionnement du code actuel (`EmailService.cs`)

```csharp
using var client = new SmtpClient(settings.Host, settings.Port)
{
    EnableSsl = true,
    Credentials = new NetworkCredential(settings.Username, settings.AppPassword.Replace(" ", ""))
};

using var message = new MailMessage(
    settings.Username,
    email,
    "Code de vérification",
    $"Votre mot de passe temporaire est : {temporaryPassword}");

await client.SendMailAsync(message, ct);
```

- `settings.Host` / `settings.Port` : serveur SMTP et port chargés depuis `EmailSettings` (ex. `smtp.gmail.com` et `587` ou `465`).
- `settings.Username` : **adresse e-mail expéditrice** (`From`) — c'est le compte Gmail de ton application qui **envoie** l'e-mail (configuré avec son App Password).
- `settings.AppPassword.Replace(" ", "")` : supprime les espaces affichés par Google dans les 16 caractères.
- `EnableSsl = true` : active le chiffrement TLS (STARTTLS sur le port `587`).
- `email` : **adresse e-mail destinataire** (`To`) — c'est le compte de l'utilisateur qui **reçoit** l'e-mail (celui envoyé dans `POST /api/users/forgot-password`).
- `temporaryPassword` : mot de passe temporaire généré par `ForgotPasswordCommandHandler` (haché avec BCrypt en base, envoyé en clair uniquement par e-mail).

> **Expéditrice vs Destinataire** :
> - **Expéditrice (`From`)** = *qui envoie* le message (`settings.Username`, ex. `monapp@gmail.com`).
> - **Destinataire (`To`)** = *qui reçoit* le message (`email`, ex. `client@gmail.com`).
> *(En test local, les deux peuvent être la même adresse Gmail.)*

---

## 5. Résolution des erreurs courantes

| Erreur | Cause probable | Solution |
|---|---|---|
| `535: 5.7.8 Username and Password not accepted (BadCredentials)` | L'e-mail ou l'App Password est incorrect, révoqué, ou la 2FA n'est pas activée. | Vérifier `EmailSettings:Username`, vérifier la 2FA, régénérer un nouvel App Password et mettre à jour `user-secrets` / `appsettings.json`. |
| `Unable to read data from the transport connection: The connection was closed` (`SmtpClient`) | `System.Net.Mail.SmtpClient` (déprécié) ferme mal la session après un refus d'authentification ou un `STARTTLS` strict. | Utiliser **`MailKit`** (déjà installé dans `Demo.Infrastructure.csproj`) sur le port `465` (`SecureSocketOptions.SslOnConnect`) en gardant uniquement `AUTH PLAIN` pour obtenir le vrai message d'erreur Gmail. |
| Le mot de passe en base change même si l'e-mail échoue | `ForgotPasswordCommandHandler` appelle `uow.SaveChangesAsync(ct)` avant `SendPasswordResetEmailAsync(...)`. | Tester d'abord avec une config SMTP valide ; en amélioration, on peut sauvegarder après l'envoi ou utiliser un token temporaire. |

### Tester la connectivité réseau vers Gmail SMTP

```powershell
Test-NetConnection smtp.gmail.com -Port 587
Test-NetConnection smtp.gmail.com -Port 465
```

Si `TcpTestSucceeded` vaut `True`, le réseau et le VPN (ex. NetBird `wt0`) ne bloquent pas la connexion vers Gmail.

---

## 6. Note sur `System.Net.Mail.SmtpClient` vs `MailKit`

- `System.Net.Mail.SmtpClient` fonctionne sans package externe, mais Microsoft déconseille son usage pour les nouveaux projets (gestion TLS/erreurs limitée).
- **`MailKit`** est déjà présent dans `Demo.Infrastructure.csproj` : grâce à `IEmailService`, on peut basculer de l'un à l'autre en modifiant uniquement `EmailService.cs`.
