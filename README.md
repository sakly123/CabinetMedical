# CabinetMedical

## Vue d’ensemble
Projet .NET (ASP.NET Core MVC) pour la gestion d’un cabinet médical.

Le projet est organisé en 4 couches principales :
- **CabinetMedical.Core** : modèles (entités) du domaine.
- **CabinetMedical.Infrastructure** : accès aux données (DbContext, configuration EF Core).
- **CabinetMedical.Services** : services applicatifs (interfaces + implémentations) pour CRUD / recherche.
- **CabinetMedical.Web** : UI MVC (Controllers + Views) + Identity (authentification/autorisation).

---

## CabinetMedical.Web

### Program.cs
Point d’entrée de l’application Web.

- **AddControllersWithViews()** : active MVC.
- **AddDbContext<AppDbContext>()** : configure EF Core avec **SQLite**.
  - Utilise la connection string `DefaultConnection` (dans `appsettings*.json`).
- **AddIdentity<IdentityUser, IdentityRole>()** : configure ASP.NET Identity.
  - Règles de mot de passe : longueur min 6, exigence chiffre oui.
  - Stockage Identity via EF Core : `.AddEntityFrameworkStores<AppDbContext>()`
- **ConfigureApplicationCookie()** : redirections de login/access denied.
  - `LoginPath = /Account/Login`
  - `AccessDeniedPath = /Account/AccessDenied`

#### Seed (rôles + utilisateurs par défaut)
Au démarrage, l’application crée :
- Rôles : `Admin`, `Secretaire`
- Utilisateurs :
  - `admin@cabinet.dz` avec mot de passe `Admin@123!` et rôle `Admin`
  - `secretaire@cabinet.dz` avec mot de passe `Secr@123!` et rôle `Secretaire`

#### Pipeline HTTP
- Exception handler / HSTS (hors développement)
- `UseHttpsRedirection`, `UseStaticFiles`, `UseRouting`
- `UseAuthentication`, `UseAuthorization`
- Route par défaut : `{controller=Home}/{action=Index}/{id?}`

---

## Contrôleurs Web (MVC)
Chaque contrôleur expose des actions **Index/Details/Create/Edit/Delete** et utilise EF Core directement via `AppDbContext`.
Les accès sont contrôlés par `[Authorize]` et/ou `[Authorize(Roles="Admin")]`.

### AccountController
Gère la connexion/déconnexion.

- **Login (GET)** : affiche la vue `Views/Account/Login.cshtml`.
- **Login (POST)**
  - Appelle `SignInManager.PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure:false)`
  - Si OK : `RedirectToAction("Index","Home")`
  - Sinon : `ViewBag.Error = "Email ou mot de passe incorrect."`
- **Logout (POST)**
  - `SignOutAsync()` puis redirection `RedirectToAction("Login")`
- **AccessDenied (GET, AllowAnonymous)**
  - Affiche la vue d’erreur d’accès `Views/Account/AccessDenied.cshtml`

---

### AdministrationController [Authorize(Roles = "Admin")]
Gestion utilisateurs Identity.

- **Index (GET)**
  - Récupère `UserManager.Users`.
  - Pour chaque user : `GetRolesAsync(user)` puis construit `UserRoleViewModel`.
- **Create (GET)**
  - Prépare `ViewBag.Roles = new SelectList(new[] { "Admin", "Secretaire" })`
- **Create (POST)**
  - Valide le modèle (`ModelState.IsValid`)
  - Crée un `IdentityUser` (UserName/Email = model.Email)
  - `CreateAsync(user, model.Password)` puis `AddToRoleAsync(user, model.Role)`
  - En cas d’erreur : ajoute `ModelState.AddModelError` pour chaque error.
- **Delete (POST)**
  - Cherche user par `id`.
  - Empêche suppression de son propre compte :
    - `if (user.Email == User.Identity!.Name)`
  - Supprime : `DeleteAsync(user)`.

**ViewModels internes**
- `UserRoleViewModel` : `{ Id, Email, Role }`
- `CreateUserViewModel` : `Email`, `Password`, `Role` (avec DataAnnotations)

---

### HomeController [Authorize]

- **Index (GET)**
  - Utilise `AppDbContext` pour compter :
    - Patients
    - RDV
    - Consultations
    - Ordonnances
  - Met les résultats dans `ViewBag` et retourne la vue.

---

### PatientController [Authorize]
- Règles : **Admin + Secrétaire** pour consulter et rechercher ; **Admin** pour CRUD.

- **Index (GET)**
  - `Index(string search)`
  - Utilise `AsQueryable()` puis `Where` sur `NomPat` et `PrenPat`.
- **Details (GET)**
  - Inclut : `RDVs`, `Consultation`, `Assurance`
  - Recherche via `.FirstOrDefaultAsync(p => p.NumPat == id)`
- **Create (GET/POST)** [Authorize(Roles="Admin")]
  - GET retourne la vue.
  - POST : si `ModelState.IsValid` alors `_context.Patients.Add(patient)` + `SaveChangesAsync`.
- **Edit (GET/POST)** [Authorize(Roles="Admin")]
  - GET charge via `FindAsync(id)`.
  - POST : `_context.Patients.Update(patient)`.
- **Delete (POST)** [Authorize(Roles="Admin")]
  - `_context.Patients.Remove(patient)`.

---

### RdvController [Authorize]
- Règles : **Admin + Secrétaire** pour Index/Details ; **Admin** pour CRUD.

- **Index (GET)**
  - `Index(string search, DateTime? date)`
  - Inclut `Patient`
  - Recherche par : `Patient.NomPat`, `Patient.PrenPat`, `ValRdv`
  - Filtre par date si `date.HasValue` : `r.DateRdv.Date == date.Value.Date`
  - Trie par `DateRdv`, puis `HeurRdv`.
- **Details (GET)**
  - Inclut `Patient`.
  - Lookup par `NumRdv`.
- **Create (GET/POST)** [Authorize(Roles="Admin")]
  - GET prépare `ViewBag.Patients` pour la liste déroulante.
  - POST : `_context.RDVs.Add(rdv)`.
- **Edit (GET/POST)** [Authorize(Roles="Admin")]
  - GET charge via `FindAsync`.
  - POST : `_context.RDVs.Update(rdv)`.
- **Delete (POST)** [Authorize(Roles="Admin")]
  - `_context.RDVs.Remove(rdv)`.

---

### ConsultationController [Authorize(Roles = "Admin")]
- Accès : **Admin uniquement**.

- **Index (GET)**
  - Inclut `Patient` et `Ordonnance`.
  - Recherche par `Patient.NomPat`, `Patient.PrenPat`, `DaigCons`.
  - Trie : `OrderByDescending(c => c.DateCons)`.
- **Details (GET)**
  - Inclut `Patient` et `Ordonnance`.
- **Create (GET)**
  - Paramètre `int? numPat` pour pré-remplir.
  - Prépare `ViewBag.Patients`.
  - Crée un `Consultation` initial : `DateCons = DateTime.Today`.
- **Create (POST)**
  - Ajoute si `ModelState.IsValid`.
- **Edit (GET/POST)**
  - GET : `FindAsync(id)`.
  - POST : `Update(consultation)`.
- **Delete (POST)**
  - Supprime la consultation.

---

### ApciController [Authorize(Roles = "Admin")]
- CRUD ordinaire sur `APCI`.

- **Index**
  - Recherche sur : `NomDoct`, `SpcDoct`, `DescApci`.
- **Details**
  - Inclut `Patients` (selon navigation dans l’entité).
- **Create/Edit/Delete**
  - Modèle pris tel quel, avec `ModelState.IsValid`.

---

### AssuranceController [Authorize(Roles = "Admin")]
- CRUD sur `Assurance`.

- **Index**
  - Inclut `Patient`.
  - Recherche : `TypeCans` ou `Patient.NomPat`.
- **Details**
  - Inclut `Patient`.
- **Create (GET)**
  - Prépare `ViewBag.Patients`.
  - Initialise `DateValCans = DateTime.Today`.
- **Create/Edit/Delete**
  - CRUD EF Core.

---

### CertificatController [Authorize(Roles = "Admin")]
- CRUD sur `Certificat`.

- **Index**
  - Inclut `Patient`.
  - Recherche : `Patient.NomPat` ou `ComCart`.
- **Create (GET)**
  - Initialise `DateCart = DateTime.Today`.
  - `ViewBag.Patients` selon `numPat`.
- **Create/Edit/Delete**
  - CRUD EF Core.

---

### OrdonnanceController [Authorize(Roles = "Admin")]
- CRUD sur `Ordonnance`.

- **Index**
  - Inclut `Consultation` puis `Patient`.
  - Recherche : `NomMedc` ou `Consultation.Patient.NomPat`.
  - Trie : `OrderByDescending(o => o.DateOrdnn)`.
- **Create (GET)**
  - Initialise `DateOrdnn = DateTime.Today`.
  - Prépare `ViewBag.Consultations` avec un label combinant patient + date.
- **Edit/Delete**
  - CRUD EF Core.

---

## CabinetMedical.Core (Modèles / Entités)

### Patient
- Clé : `NumPat`
- Champs : `NomPat`, `PrenPat`, `DateNaissancePat`, `SexPat`, `AddrPat`, `NumTel`, `CodeApci`
- Navigations :
  - `ICollection<RDV> RDVs`
  - `Consultation? Consultation`
  - `Assurance? Assurance`
  - `Certificat? Certificat`

### RDV
- Clé : `NumRdv`
- Champs : `DateRdv`, `HeurRdv`, `ValRdv`, `NumPat`
- Navigation : `Patient? Patient`

### Consultation
- Clé : `NumCons`
- Champs : `DateCons`, `DaigCons`, `NumPat`
- Navigation : `Patient? Patient`, `Ordonnance? Ordonnance`

### Assurance
- Clé : `NumMatPat`
- Champs : `TypeCans`, `DateValCans`, `NumPat`
- Navigation : `Patient? Patient`

### Ordonnance
- Clé : `NumOrdnn`
- Champs : `DateOrdnn`, `NomMedc`, `FormMedc`, `NumCons`
- Navigation : `Consultation? Consultation`

### Certificat
- Clé : `NumCart`
- Champs : `DateCart`, `ComCart`, `NomJour`, `NumPat`
- Navigation : `Patient? Patient`

### APCI
- Clé : `NumApci`
- Champs : `NomDoct`, `SpcDoct`, `TelCab`, `DescApci`, `CodApci`, `NumMat`
- Navigation : `ICollection<Patient> Patients` (selon modèle)

---

## CabinetMedical.Infrastructure (Données / EF Core)

### AppDbContext
Hérite de `IdentityDbContext<IdentityUser, IdentityRole, string>`.

- DbSets :
  - `Patients`, `RDVs`, `Consultations`, `Assurances`, `Ordonnances`, `Certificats`, `APCIs`

### OnModelCreating (config relationnelle)
- **Patient**
  - Clé : `NumPat`
  - Longueurs max + required (Nom/Pren/...)
- **RDV**
  - Clé : `NumRdv`
  - FK `NumPat` vers `Patient`.
  - `OnDelete(DeleteBehavior.Cascade)`
- **Consultation**
  - Clé : `NumCons`
  - Relation 1-1 avec `Patient` via FK `NumPat`.
  - Cascade.
- **Assurance**
  - Clé : `NumMatPat`
  - Relation 1-1 avec `Patient` via FK `NumPat`.
  - Cascade.
- **Ordonnance**
  - Clé : `NumOrdnn`
  - Relation 1-1 avec `Consultation` via FK `NumCons`.
  - Cascade.
- **Certificat**
  - Clé : `NumCart`
  - Relation 1-1 avec `Patient` via FK `NumPat`.
  - Cascade.
- **APCI**
  - Clé : `NumApci`
  - Longueurs + required pour `NomDoct`, etc.

### AppDbContextFactory
Support design-time (migrations EF Core).
- Utilise SQLite : `Data Source=CabinetMedical.db`

---

## CabinetMedical.Services (Interfaces + Implémentations)
Objectif : encapsuler la logique CRUD / recherche avec EF Core.

### ServiceExtensions
Méthode d’enregistrement DI :
- `AddScoped<IPatientService, PatientService>()`
- `AddScoped<IRdvService, RdvService>()`
- `AddScoped<IConsultationService, ConsultationService>()`
- `AddScoped<IOrdonnanceService, OrdonnanceService>()`
- `AddScoped<ICertificatService, CertificatService>()`
- `AddScoped<IApciService, ApciService>()`
- `AddScoped<IAssuranceService, AssuranceService>()`

> Remarque : d’après `Web/Program.cs`, l’appel à `AddCabinetServices()` n’apparaît pas dans le fichier que j’ai lu : les contrôleurs utilisent directement `AppDbContext`.

---

## Interfaces (Services)

### IApciService
- `GetAllAsync()` : liste triée.
- `GetByIdAsync(int id)` : renvoie `APCI` ou `null`.
- `SearchAsync(string query)` : recherche texte.
- `CreateAsync(APCI apci)` : crée et retourne l’objet.
- `UpdateAsync(APCI apci)` : bool succès.
- `DeleteAsync(int id)` : bool succès.

### IPatientService
- `GetAllAsync()`, `GetByIdAsync(int id)` (inclut navigations)
- `SearchAsync(string query)`
- `CreateAsync`, `UpdateAsync`, `DeleteAsync`
- `CountAsync()`
- `CountBySexeAsync(string sexe)`

### IRdvService
- `GetAllAsync()` : inclut `Patient`, trie.
- `GetByIdAsync`
- `GetByPatientAsync(int numPat)`
- `GetByDateAsync(DateTime date)`
- `SearchAsync(string query)`
- `CreateAsync`, `UpdateAsync`, `DeleteAsync`
- `CountTodayAsync()`, `CountAsync()`

### IConsultationService
- `GetAllAsync()`, `GetByIdAsync`
- `SearchAsync`
- `CreateAsync`, `UpdateAsync`, `DeleteAsync`
- `CountAsync()`

### IOrdonnanceService
- `GetAllAsync()`, `GetByIdAsync`
- `SearchAsync`
- `CreateAsync`, `UpdateAsync`, `DeleteAsync`
- `CountAsync()`

### ICertificatService
- `GetAllAsync()`, `GetByIdAsync`
- `SearchAsync`
- `CreateAsync`, `UpdateAsync`, `DeleteAsync`
- `CountAsync()`

### IAssuranceService
- `GetAllAsync()` (inclut `Patient`)
- `GetByIdAsync`
- `SearchAsync`
- `CreateAsync`, `UpdateAsync`, `DeleteAsync`
- `CountAsync()`

---

## Implémentations (Services)

### ApciService
- `GetAllAsync` : `_context.APCIs.OrderBy(a => a.NomDoct).ToListAsync()`
- `GetByIdAsync` : `FirstOrDefaultAsync(a => a.NumApci == id)`
- `SearchAsync` : comparaison `ToLower()` sur `NomDoct` / `SpcDoct`
- `CreateAsync` : `Add` puis `SaveChangesAsync`
- `UpdateAsync` : charge l’entité puis remplace propriétés puis save
- `DeleteAsync` : `FindAsync` puis `Remove`

### PatientService
- `GetByIdAsync` : `Include` sur `RDVs`, `Consultation`, `Assurance`, `Certificat`
- `SearchAsync` : `NomPat`, `PrenPat`, `NumTel`
- `CreateAsync` : log avec `ILogger`
- `UpdateAsync` : remplace explicitement champs
- `DeleteAsync` : remove
- `CountBySexeAsync` : `CountAsync(p => p.SexPat == sexe)`

### RdvService
- `GetAllAsync` : inclut patient, trie `DateRdv desc` puis `HeurRdv`
- `GetByDateAsync` : charge tout puis filtre en mémoire (via `ToListAsync()` puis `Where`)
- `SearchAsync` : `NomPat`, `PrenPat`, `ValRdv`
- `CountTodayAsync` : charge tout puis compte ceux dont `DateRdv.Date == Today`

### ConsultationService
- `GetAllAsync` : inclut `Patient` et `Ordonnance`, trie desc sur `DateCons`
- `SearchAsync` : patient + description
- CRUD + `CountAsync`

### OrdonnanceService
- `GetAllAsync` : inclut `Consultation` puis `Patient`, trie desc sur `DateOrdnn`
- `SearchAsync` : `NomMedc` ou patient (via consultation)
- CRUD + `CountAsync`

### CertificatService
- `GetAllAsync` : inclut `Patient`, trie desc `DateCart`
- `SearchAsync` : patient nom ou `ComCart`
- CRUD + `CountAsync`

### AssuranceService
- `GetAllAsync` : inclut patient, trie `TypeCans`
- `SearchAsync` : `TypeCans` ou patient nom
- CRUD + `CountAsync`

---

## Où sont les Views ?
Elles sont dans `CabinetMedical.Web/Views/` (dossiers par entité : Patient, Rdv, Consultation, etc.).
Les contrôleurs retournent typiquement :
- `View(model)` pour GET/POST en cas d’erreur
- `RedirectToAction(nameof(Index))` après succès

---

## Lancer l’application
1. Ouvrir `CabinetMedical.slnx` (ou `CabinetMedical.sln` si disponible)
2. Lancer le projet `CabinetMedical.Web`
3. Une base SQLite sera utilisée (fichier `CabinetMedical.db` via `AppDbContextFactory` / config)
4. Connexion avec les comptes seed :
   - Admin : `admin@cabinet.dz` / `Admin@123!`
   - Secrétaire : `secretaire@cabinet.dz` / `Secr@123!`

---

## Note importante
Si tu veux une documentation **100% complète** “chaque méthode et chaque interface”, il faudra aussi :
- générer/consulter **tous** les fichiers (ex: controllers restants, vues, et potentiellement d’autres services/implémentations) de façon exhaustive.

Le README ci-dessus documente les fichiers que j’ai pu lire dans ce contexte (Program + principaux controllers + modèles + AppDbContext + la majorité des interfaces/implémentations de services).
