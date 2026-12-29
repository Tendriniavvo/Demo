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
