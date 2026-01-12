# 📊 Diagrammes de Séquence PlantUML - InkFlow Blog

Ce dossier contient tous les diagrammes de séquence PlantUML pour l'application **InkFlow Blog**.

## 📁 Fichiers de Diagrammes

### 1. `diagrams_sequence.puml` - **Diagrammes Principaux**
Contient les 10 cas d'usage principaux de l'application :

1. **Inscription d'un Utilisateur** - Processus complet d'inscription
2. **Connexion d'un Utilisateur** - Authentification et gestion de session
3. **Consultation du Catalogue** - Affichage des articles avec recherche/filtrage
4. **Ajout aux Favoris** - Gestion des favoris utilisateur
5. **Téléchargement d'un PDF** - Téléchargement avec suivi
6. **Création d'un Article (Admin)** - CRUD admin avec upload de fichiers
7. **Dashboard Admin** - Statistiques et vue d'ensemble
8. **Déconnexion** - Nettoyage de session
9. **Gestion des Catégories (Admin)** - CRUD des catégories
10. **Recherche Avancée** - Recherche multi-critères

### 2. `diagrams_sequence_avances.puml` - **Scénarios Avancés**
Contient 8 diagrammes pour les cas complexes et la gestion d'erreurs :

11. **Gestion d'Erreurs - Upload** - Validation fichiers, erreurs upload
12. **Session Expirée** - Gestion de l'expiration de session
13. **Accès Non Autorisé** - Contrôle d'accès admin
14. **Suppression en Cascade** - Suppression avec relations
15. **Pagination des Résultats** - Navigation par pages
16. **Validation Côté Serveur** - Validation des modèles
17. **Recherche avec Autocomplete** - Suggestions AJAX
18. **Backup et Restauration** - Sauvegarde système

### 3. `diagrams_sequence_realtime.puml` - **Fonctionnalités Temps Réel**
Contient 7 diagrammes pour les interactions avancées :

19. **Notifications Temps Réel** - SignalR pour notifications
20. **Chat Commentaires** - Système de commentaires en temps réel
21. **Synchronisation Multi-Onglets** - BroadcastChannel API
22. **Upload Progressif** - Upload par chunks avec barre de progression
23. **Cache et Performance** - Gestion du cache mémoire
24. **Audit et Logging** - Traçabilité des actions
25. **Intégration API Externe** - Enrichissement automatique des métadonnées

## 🚀 Comment Utiliser ces Diagrammes

### Option 1 : PlantUML Online
1. Allez sur [PlantUML Online Server](http://www.plantuml.com/plantuml/uml/)
2. Copiez le contenu d'un diagramme spécifique
3. Collez dans l'éditeur en ligne
4. Visualisez le diagramme généré

### Option 2 : Extension VS Code
1. Installez l'extension **PlantUML** dans VS Code
2. Ouvrez un fichier `.puml`
3. Utilisez `Ctrl+Shift+P` → "PlantUML: Preview Current Diagram"
4. Le diagramme s'affiche dans un panneau à côté

### Option 3 : PlantUML Local
```bash
# Installer PlantUML
npm install -g node-plantuml

# Générer une image
puml generate diagrams_sequence.puml --png
```

### Option 4 : Docker
```bash
# Lancer serveur PlantUML local
docker run -d -p 8080:8080 plantuml/plantuml-server:jetty

# Accéder à http://localhost:8080
```

## 🎨 Thème Rose Bébé

Tous les diagrammes utilisent le thème rose bébé personnalisé qui correspond au design de l'application :

```plantuml
!theme plain
skinparam backgroundColor #FFF5F8
skinparam sequenceArrowColor #F8BBD9
skinparam sequenceLifeLineBackgroundColor #FFC1CC
skinparam sequenceLifeLineBorderColor #F8BBD9
skinparam sequenceParticipantBackgroundColor #FFD1DC
skinparam sequenceParticipantBorderColor #F8BBD9
```

## 📋 Légende des Participants

### Acteurs
- **Visiteur** : Utilisateur non connecté
- **Utilisateur** : Utilisateur connecté standard
- **Admin** : Administrateur avec droits étendus

### Composants Techniques
- **Controllers** : Contrôleurs MVC (AuthController, HomeController, etc.)
- **Services** : Couche de logique métier
- **Repositories** : Couche d'accès aux données
- **ApplicationDbContext** : Contexte Entity Framework
- **SessionHelper** : Gestion des sessions utilisateur
- **FileSystem** : Système de fichiers pour uploads
- **SQL Server** : Base de données

### Composants Frontend
- **Browser/JS** : JavaScript côté client
- **SignalR Client** : Client temps réel
- **LocalStorage** : Stockage local navigateur

## 🔍 Comment Lire les Diagrammes

### Flèches
- **→** : Appel synchrone
- **--→** : Réponse
- **-→** : Appel asynchrone

### Blocs Conditionnels
```plantuml
alt Condition vraie
    Action si vrai
else Condition fausse
    Action si faux
end
```

### Blocs Parallèles
```plantuml
par Action 1
    Étapes parallèles 1
and Action 2
    Étapes parallèles 2
end
```

### Notes
```plantuml
note right: Information complémentaire
note left: Détail technique
```

## 📚 Cas d'Usage par Rôle

### 👤 **Visiteur (Non connecté)**
- Diagramme 1 : Inscription
- Diagramme 2 : Connexion
- Diagramme 3 : Consultation catalogue
- Diagramme 10 : Recherche avancée

### 🔵 **Utilisateur Connecté**
- Diagramme 4 : Ajout favoris
- Diagramme 5 : Téléchargement PDF
- Diagramme 8 : Déconnexion
- Diagramme 12 : Session expirée

### 🔴 **Administrateur**
- Diagramme 6 : Création article
- Diagramme 7 : Dashboard admin
- Diagramme 9 : Gestion catégories
- Diagramme 13 : Accès non autorisé
- Diagramme 14 : Suppression cascade
- Diagramme 18 : Backup/restauration

## 🛠️ Personnalisation

Pour modifier les diagrammes :

1. **Couleurs** : Modifiez les `skinparam` en début de fichier
2. **Participants** : Ajoutez/supprimez des `participant`
3. **Interactions** : Utilisez la syntaxe PlantUML standard
4. **Conditions** : Utilisez `alt/else/end` pour les branches

## 📖 Documentation PlantUML

- [Guide officiel PlantUML](https://plantuml.com/sequence-diagram)
- [Syntaxe des diagrammes de séquence](https://plantuml.com/sequence-diagram)
- [Personnalisation des couleurs](https://plantuml.com/color)
- [Thèmes PlantUML](https://plantuml.com/theme)

## 💡 Conseils d'Utilisation

1. **Commencez par les diagrammes principaux** (fichier 1) pour comprendre les flux de base
2. **Consultez les diagrammes avancés** (fichier 2) pour les cas d'erreur
3. **Explorez les diagrammes temps réel** (fichier 3) pour les fonctionnalités futures
4. **Utilisez la recherche** dans votre éditeur pour trouver un diagramme spécifique
5. **Modifiez les diagrammes** selon vos besoins spécifiques

---

Ces diagrammes constituent une **documentation vivante** de votre application InkFlow Blog et peuvent être mis à jour au fur et à mesure de l'évolution du projet ! 🌸✨