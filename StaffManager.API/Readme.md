# StaffManager

Résumé rapide
StaffManager est une API REST minimaliste pour gérer des employés, services et présences. Elle utilise .NET 10, Entity Framework Core et JWT pour l'authentification.

Technologies
- .NET 10 (C# 14)
- Entity Framework Core (SQL Server)
- Auth: JWT (HMAC-SHA256)
- Hashing mots de passe: `BCrypt.Net`
- Minimal APIs (fichier `Program.cs`)

Fonctionnalités principales
- Gestion des utilisateurs (authentification, changement / réinitialisation de mot de passe)
- CRUD pour les `Employee` et `Service`
- Enregistrement des `Presence` (check-in / check-out)
- Endpoints de reporting (présences par période, employés par service)
- Rôles : `AdminRH`, `Employe`

Points d'entrée (exemples)
- `POST /auth/login` — obtention d'un JWT
- `POST /auth/change-password` — changer mot de passe (requiert token)
- `POST /presences` — check-in (requiert token)
- `PUT /presences/{id}/checkout` — check-out
- `GET /employees`, `POST /employees`, `PUT /employees/{id}`, `DELETE /employees/{id}`

Configuration importante
- `appsettings.json` contient :
  - `ConnectionStrings:DefaultConnection` (SQL Server)
  - `Jwt:Key` et `Jwt:Issuer`
- Le serveur lit la clé via `builder.Configuration["Jwt:Key"]` et la convertit avec `Encoding.ASCII.GetBytes(...)`.
- Attention : la clé JWT doit être suffisamment longue (>256 bits pour HMAC-SHA256). En production, stocker la clé dans un secret manager (Azure Key Vault, variables d'environnement, etc.) et préférer une clé encodée en Base64 ou une paire asymétrique (RSA).

Sécurité & bonnes pratiques
- Ne pas committer de secrets dans le repo. Utiliser variables d'environnement ou secret store.
- Valider la longueur de la clé JWT au démarrage et logguer une erreur explicite si insuffisante.
- Envisager l'usage d'algorithmes asymétriques pour une sécurité renforcée et rotation des clés.
- Ne pas exposer les mots de passe temporaires dans les réponses en production.

Organisation du code (repères)
- `Program.cs` — configuration DI, auth, routes
- `StaffManagerApplication.Services` — logique métier (`AuthService`, `EmployeeService`, ...)
- `StaffManagerInfrastructure.Data` — `AppDbContext`
- `StaffManagerDomain.Models` — entités (`User`, `Employee`, `Presence`, ...)
- `StaffManagerApplication.DTOs` — DTOs pour les endpoints

Développement & exécution
- Restaurez les packages : `dotnet restore`
- Appliquez les migrations EF si nécessaire : `dotnet ef database update`
- Lancez : `dotnet run`
- Pour tester localement, configurez `Jwt:Key` en variable d'environnement ou modifiez `appsettings.Development.json` (dev uniquement).

Checklist rapide avant mise en production
- [ ] Remplacer `Jwt:Key` par secret sécurisé / Base64
- [ ] Activer `ValidateIssuer` et `ValidateAudience` avec valeurs réelles
- [ ] Désactiver l'exposition des mots de passe temporaires
- [ ] Configurer HTTPS stricte et CORS selon le besoin
- [ ] Ajouter logs et surveillance

Contact & contribution
- Ajouter `CONTRIBUTING.md` pour règles de commit, style et CI
- Ajouter `.editorconfig` (style de codage obligatoire)

Licence
- Indiquer la licence du projet (ex. `MIT`) dans la racine.
