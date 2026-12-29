# Explication de la page de test SignalR (`wwwroot/index.html`)

Cette page sert de **client web minimal** pour recevoir en direct les notifications envoyées par ton API ASP.NET Core via **SignalR** (sans avoir besoin de créer un projet React/Angular).

Elle doit être placée dans **`src/Demo.WebAPI/wwwroot/index.html`** et ouverte via **`http://localhost:5112/index.html`** (servie par `app.UseStaticFiles()` dans `Program.cs`).

---

## 1. Vue d'ensemble du flux

```mermaid
sequenceDiagram
    actor User as Navigateur (index.html)
    actor Swagger as Swagger
    participant API as Demo.WebAPI (SignalR Hub)
    participant Hdl as CreateIngredientCommandHandler
    participant Svc as NotificationService

    User->>API: connection.start() → /hubs/notifications
    API-->>User: Connecté (WebSocket ouvert)
    Swagger->>Hdl: POST /api/Ingredients
    Hdl->>Svc: NotifyAllAsync("Nouvel ingrédient...")
    Svc->>API: Clients.All.SendAsync("ReceiveNotification", message)
    API-->>User: Push temps réel ("ReceiveNotification")
    Note over User: connection.on(...) ajoute un <li> en haut de la liste
```

---

## 2. Explication bloc par bloc

### A. La structure HTML (l'affichage)

```html
<h2>Notifications SignalR (en direct)</h2>
<p>Statut : <strong id="status">Connexion...</strong></p>
<ul id="messages"></ul>
```

- `id="status"` : affiche l'état de la connexion (`Connexion...`, puis `Connecté ✅` ou `Erreur : ...`).
- `id="messages"` : une liste `<ul>` vide dans laquelle chaque notification reçue sera ajoutée en `<li>`.

---

### B. Chargement de la bibliothèque cliente SignalR

```html
<script src="https://cdnjs.cloudflare.com/ajax/libs/microsoft-signalr/8.0.7/signalr.min.js"></script>
```

- Charge le **client JavaScript officiel SignalR** (`signalR`) depuis un CDN (évite d'installer `npm` / `node_modules`).
- Sans cette ligne, `new signalR.HubConnectionBuilder()` n'existerait pas.
- *(Nécessite un accès internet pour charger le script au chargement de la page.)*

---

### C. Récupération des éléments HTML

```javascript
const statusEl = document.getElementById("status");
const listEl = document.getElementById("messages");
```

- Stocke des références vers `<strong id="status">` et `<ul id="messages">` pour pouvoir modifier la page facilement depuis JavaScript.

---

### D. Création de la connexion SignalR

```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/hubs/notifications")
    .withAutomaticReconnect()
    .build();
```

- **`HubConnectionBuilder()`** : prépare la configuration de la connexion vers le serveur SignalR.
- **`.withUrl("/hubs/notifications")`** : indique l'adresse du Hub sur ton API.
  - C'est une URL **relative** : elle utilise automatiquement la même origine que la page (`http://localhost:5112/hubs/notifications`).
  - Elle doit correspondre **exactement** à `app.MapHub<NotificationHub>("/hubs/notifications");` dans `Program.cs`.
- **`.withAutomaticReconnect()`** : si la connexion se coupe brièvement (ex. redémarrage réseau), le client tente automatiquement de se reconnecter.
- **`.build()`** : crée l'objet `connection` (mais **ne se connecte pas encore**).

---

### E. Écoute des notifications envoyées par le serveur

```javascript
connection.on("ReceiveNotification", (message) => {
    const li = document.createElement("li");
    li.textContent = message;
    listEl.prepend(li);
});
```

- **`connection.on("ReceiveNotification", ...)`** : s'abonne à l'événement nommé `"ReceiveNotification"`.
  - Ce nom doit être **strictement identique** à celui passé dans `SendAsync("ReceiveNotification", message, ...)` dans `NotificationService.cs`.
- **`(message) => { ... }`** : fonction exécutée automatiquement **à chaque fois** que le serveur envoie cet événement.
- **`document.createElement("li")`** + **`li.textContent = message`** : crée une nouvelle puce contenant le texte reçu (utilise `textContent` pour éviter l'injection HTML).
- **`listEl.prepend(li)`** : insère la nouvelle notification **en haut** de la liste (`append` l'ajouterait en bas).

> **Important :** `connection.on(...)` est déclaré **avant** `connection.start()` pour ne rater aucun message dès l'ouverture de la connexion.

---

### F. Démarrage de la connexion

```javascript
connection.start()
    .then(() => statusEl.textContent = "Connecté ✅")
    .catch(err => statusEl.textContent = "Erreur : " + err);
```

- **`connection.start()`** : lance la **négociation** (`POST /hubs/notifications/negotiate`) puis ouvre le canal temps réel (WebSocket si disponible, sinon Server-Sent Events ou Long Polling).
- **`.then(...)`** : si la connexion réussit, affiche **`Connecté ✅`**.
- **`.catch(...)`** : en cas d'échec, affiche le message d'erreur dans la page.

---

## 3. Correspondance serveur (C#) ↔ client (JS)

| Côté serveur (C#)                                     | Fichier                    | Côté client (`index.html`)                             |
| :------------------------------------------------------ | :------------------------- | :--------------------------------------------------------- |
| `app.UseStaticFiles();`                               | `Program.cs`             | Permet d'ouvrir `http://localhost:5112/index.html`       |
| `app.MapHub<NotificationHub>("/hubs/notifications");` | `Program.cs`             | `.withUrl("/hubs/notifications")`                        |
| `SendAsync("ReceiveNotification", message, ...)`      | `NotificationService.cs` | `connection.on("ReceiveNotification", (message) => ...)` |

---

## 4. Erreurs fréquentes

| Symptôme                                                  | Cause                                                                                                                                                | Solution                                                                                                             |
| :--------------------------------------------------------- | :--------------------------------------------------------------------------------------------------------------------------------------------------- | :------------------------------------------------------------------------------------------------------------------- |
| `404` sur `/index.html`                                | Dossier mal nommé (ex. `wwroot`) ou `app.UseStaticFiles()` manquant                                                                             | Vérifier que le dossier est exactement `wwwroot` et que `app.UseStaticFiles()` est dans `Program.cs`.         |
| `Failed to fetch` sur `negotiate`                      | Page ouverte en `file:///...` au lieu de `http://localhost:5112/index.html`, API arrêtée, ou redirection HTTP→HTTPS (`UseHttpsRedirection`) | Ouvrir `http://localhost:5112/index.html` (ou `https://localhost:7095/index.html` selon le profil de lancement). |
| `Connecté ✅` mais rien ne s'affiche après un `POST` | Nom d'événement différent entre `SendAsync` et `connection.on`                                                                                | Vérifier que les deux utilisent exactement `"ReceiveNotification"`.                                               |
| `signalR is not defined`                                 | Le script CDN n'a pas pu être chargé                                                                                                               | Vérifier la connexion internet ou télécharger `signalr.min.js` en local dans `wwwroot/`.                      |

---

## 5. Correspondance `app.MapHub(...)` ↔ `.withUrl(...)`

| Ligne | Rôle | Analogie |
| :--- | :--- | :--- |
| **`app.MapHub<NotificationHub>("/hubs/notifications");`** *(serveur, `Program.cs`)* | **Crée l'adresse** `/hubs/notifications` sur l'API et y branche `NotificationHub`. | Le serveur **choisit son numéro de téléphone**. |
| **`.withUrl("/hubs/notifications")`** *(client, `index.html`)* | **Indique au navigateur** à quelle adresse se connecter pour parler à ce Hub. | Le client **compose ce numéro** pour appeler. |

Au moment de `connection.start()` :
1. Le navigateur lit `.withUrl("/hubs/notifications")` → construit `http://localhost:5112/hubs/notifications`.
2. Il appelle `POST http://localhost:5112/hubs/notifications/negotiate`.
3. ASP.NET Core reconnaît `/hubs/notifications` grâce à `app.MapHub<NotificationHub>(...)` et ouvre la connexion WebSocket vers `NotificationHub`.

> **Règle :** les deux chemins doivent être **strictement identiques**, sinon le navigateur reçoit une **`404 Not Found`**.

---

## 6. C'est quoi un `Hub` ?

Un **Hub** (littéralement *« centre »* ou *« point de rencontre »*) est la **classe centrale de SignalR** à laquelle tous les clients temps réel se connectent.

Imagine une **salle de réunion** appelée `NotificationHub` :
- Chaque onglet navigateur qui ouvre `index.html` **entre dans la salle** et y reste connecté.
- Quand l'API appelle `hubContext.Clients.All.SendAsync(...)`, elle **annonce le message à toutes les personnes présentes dans cette salle**.

| | `Controller` (HTTP) | `Hub` (SignalR / WebSocket) |
| :--- | :--- | :--- |
| **Fonctionnement** | Le client demande → le serveur répond → **fini** | La connexion **reste ouverte** en permanence |
| **Qui parle en premier ?** | Toujours le client | **Le serveur peut pousser** un message à tout moment |
| **Adresse** | `/api/Ingredients` | `/hubs/notifications` |

**Pourquoi `NotificationHub` est vide dans ce projet ?**
```csharp
public class NotificationHub : Hub { }
```
Parce qu'ici, `index.html` ne fait **que recevoir** des notifications (sens serveur → client). On n'ajoute des méthodes dans le Hub que lorsque le **front** doit appeler le serveur en temps réel.

---

## 7. C'est quoi `IHubContext<NotificationHub>` ?

`IHubContext<NotificationHub>` est la **télécommande** fournie par SignalR (grâce à `builder.Services.AddSignalR();`) pour **envoyer des messages aux clients connectés à `NotificationHub` depuis l'extérieur du Hub** (par exemple depuis `NotificationService.cs`, un `Controller` ou un `Handler`).

- **Pourquoi ne pas faire `new NotificationHub()` ?**
  SignalR gère lui-même les connexions WebSocket actives et le cycle de vie du Hub. Un `new NotificationHub()` créé à la main ne connaîtrait **aucun client connecté**.
- **`<NotificationHub>`** indique **quel Hub** cibler (utile si l'API a plusieurs Hubs, ex. `NotificationHub` et `ChatHub`).
- Méthodes principales :
  - `hubContext.Clients.All.SendAsync(...)` → à **tous** les clients connectés
  - `hubContext.Clients.Group("Admins").SendAsync(...)` → à un **groupe** précis
  - `hubContext.Clients.User(userId).SendAsync(...)` → à **un utilisateur** précis

---

## 8. Pourquoi `NotificationService` est dans `Demo.WebAPI` (et pas `Demo.Infrastructure`) ?

| Service | De quoi il dépend | Couche |
| :--- | :--- | :--- |
| `IngredientRepository`, `PlatRepository`, `UnitOfWork` | **PostgreSQL / EF Core** | **`Demo.Infrastructure`** |
| `EmailService` | **SMTP (MailKit)** | **`Demo.Infrastructure`** |
| `PasswordHasher`, `JwtTokenGenerator`, `AuthService` | **Cryptographie (BCrypt / JWT)** | **`Demo.Infrastructure`** |
| `Controllers`, `Middlewares`, `NotificationHub`, **`NotificationService`** | **ASP.NET Core (HTTP / WebSockets / `IHubContext`)** | **`Demo.WebAPI`** |

**Règle simple :**
- Service qui parle à l'extérieur **sans serveur web** (BDD, SMTP, fichiers, API tierce, crypto) → **`Demo.Infrastructure`**.
- Service lié à **ASP.NET Core / au réseau** (`HttpContext`, `Controller`, `Middleware`, `Hub` SignalR) → **`Demo.WebAPI`**.

Côté métier, **`CreateIngredientCommandHandler`** ne connaît que l'interface `INotificationService` (`Demo.Domain.Interface`) — il ne dépend ni d'`Infrastructure` ni de `WebAPI`.

---

## 9. Cas d'un chat (quand le message vient du front)

Si le **front doit envoyer** des messages au serveur via SignalR, on ajoute des **méthodes publiques** dans le `Hub`.

**Côté serveur (`ChatHub.cs`) :**
```csharp
using Microsoft.AspNetCore.SignalR;

public class ChatHub : Hub
{
    // Méthode appelée par le front via connection.invoke("SendMessage", ...)
    public async Task SendMessage(string user, string message)
    {
        // Ici on est DANS le Hub : on a déjà accès à Clients (pas besoin de IHubContext)
        await Clients.All.SendAsync("ReceiveMessage", user, message);
    }
}
```

**Côté front (JavaScript) :**
```javascript
// 1. Écouter les messages venant du serveur (serveur -> front)
connection.on("ReceiveMessage", (user, message) => {
    console.log(`${user} : ${message}`);
});

// 2. Envoyer un message au serveur (front -> serveur)
await connection.invoke("SendMessage", "Tendry", "Bonjour tout le monde !");
```

**À retenir :**
- **`connection.invoke("SendMessage", ...)`** = le **front appelle** une méthode C# du Hub.
- **`Clients.All.SendAsync("ReceiveMessage", ...)`** ↔ **`connection.on("ReceiveMessage", ...)`** = le **serveur renvoie** le message aux clients connectés.
- Pour sauvegarder les messages en PostgreSQL dans une architecture CQRS, on peut injecter `IMediator` dans `ChatHub` et appeler `await mediator.Send(new SaveMessageCommand(...))` avant de diffuser.
