# Projet-Final-Programmation

## Projet final – Programmation d'interface graphique

**Application : CentreLoisirs**

## 1. Présentation du projet

CentreLoisirs est une application de bureau développée dans le cadre du projet final du cours de programmation d'interface graphique.

L'application permet de gérer les activités d'un centre de loisirs, ses adhérents, les séances proposées et les inscriptions des participants.

Elle propose deux types d'accès : un espace administrateur pour gérer les différentes données du centre et un espace adhérent pour consulter les activités et participer à celles-ci.

## 2. Auteures

Projet réalisé par :

- **Daphnée Lebel**
- **Laura Caleno**

## 3. Fonctionnalités

### Gestion des adhérents
- Ajouter un adhérent.
- Consulter les adhérents.
- Modifier les informations d'un adhérent.
- Supprimer un adhérent.

### Gestion des activités
- Ajouter, modifier et supprimer des activités.
- Consulter les détails d'une activité.
- Associer les activités à leurs types et catégories.
- Consulter les séances associées aux activités.
- Afficher les évaluations et les notes moyennes.

### Gestion des séances
- Ajouter, modifier et supprimer des séances.
- Consulter les détails d'une séance.
- Consulter la liste des participants.
- Vérifier les places disponibles.

### Gestion des inscriptions
- Inscrire un adhérent à une séance.
- Vérifier les inscriptions existantes.
- Empêcher un adhérent de s'inscrire à plusieurs séances d'une même activité.
- Retirer un participant d'une séance.

### Évaluations
- Permettre aux adhérents inscrits d'évaluer une activité.
- Enregistrer les évaluations dans la base de données.
- Afficher la note moyenne des activités.

### Gestion des administrateurs
- Authentification des administrateurs.
- Accès aux fonctionnalités administratives.
- Ajout d'administrateurs.

### Fonctionnalités complémentaires
- Recherche d'activités.
- Affichage dynamique du catalogue.
- Exportation de données au format CSV.
- Consultation de statistiques.
- Utilisation de vues SQL.

## 4. Technologies utilisées

| Technologie | Utilisation |
|---|---|
| C# | Programmation de l'application |
| WinUI 3 | Interface graphique |
| XAML | Conception des interfaces |
| MySQL | Gestion de la base de données |
| Visual Studio | Environnement de développement |
| Git | Gestion des versions |
| GitHub | Hébergement du projet |

## 5. Structure du projet

Le dépôt est organisé de la manière suivante :

```text
Projet-Final-Programmation/
│
├── CentreLoisirs/
│   ├── Assets/
│   ├── Helpers/
│   ├── Models/
│   ├── Properties/
│   ├── Singletons/
│   ├── Views/
│   ├── App.xaml
│   ├── App.xaml.cs
│   ├── GestionFenetre.cs
│   ├── MainPage.xaml
│   ├── MainPage.xaml.cs
│   ├── MainWindow.xaml
│   ├── MainWindow.xaml.cs
│   └── CentreLoisirs.csproj
│
├── BDD/
│   └── Scripts et fichiers de la base de données
│
├── Rapport_Prog.docx
├── README.md
└── .gitignore
```

### Description des dossiers

- **Assets :** ressources utilisées dans l'application.
- **Helpers :** classes et outils auxiliaires.
- **Models :** classes représentant les entités et les données.
- **Properties :** propriétés et configurations du projet.
- **Singletons :** gestion de la connexion et des opérations avec la base de données.
- **Views :** pages et interfaces graphiques.
- **BDD :** scripts et fichiers liés à la base de données.
- **Rapport_Prog.docx :** rapport du projet.

## 6. Prérequis

Pour exécuter l'application, les éléments suivants sont nécessaires :

- Windows.
- Visual Studio avec les composants de développement WinUI 3.
- .NET compatible avec le projet.
- MySQL Server.
- MySQL Workbench ou un outil équivalent.

## 7. Installation et configuration

### Étape 1 – Cloner le dépôt

Ouvrir un terminal et exécuter :

```bash
git clone https://github.com/Daphnee2410/Projet-Final-Programmation.git
```

### Étape 2 – Ouvrir le projet

1. Ouvrir Visual Studio.
2. Ouvrir le dossier `CentreLoisirs`.
3. Ouvrir le fichier `CentreLoisirs.csproj` ou la solution si elle est disponible.
4. Attendre la restauration des dépendances nécessaires.

### Étape 3 – Configurer la base de données

1. Démarrer le serveur MySQL.
2. Ouvrir MySQL Workbench.
3. Consulter les fichiers disponibles dans le dossier `BDD`.
4. Créer la base de données et exécuter les scripts SQL fournis.

### Étape 4 – Configurer la connexion

Dans le projet, ouvrir la classe `DatabaseSingleton` située dans le dossier `Singletons`.

Vérifier la chaîne de connexion MySQL et adapter les paramètres à votre environnement local :

- Serveur.
- Port.
- Nom de la base de données.
- Nom d'utilisateur.
- Mot de passe.

Ne pas publier de véritables mots de passe ou informations confidentielles dans le dépôt GitHub.

### Étape 5 – Démarrer l'application

1. Vérifier que MySQL est en fonctionnement.
2. Vérifier la chaîne de connexion.
3. Sélectionner le projet `CentreLoisirs` comme projet de démarrage.
4. Lancer l'application avec `F5` dans Visual Studio.

## 8. Utilisation de l'application

### Espace administrateur

L'administrateur dispose des fonctionnalités de gestion du centre de loisirs :

- Gestion des adhérents.
- Gestion des activités.
- Gestion des séances.
- Consultation des participants.
- Gestion des inscriptions.
- Gestion des administrateurs.
- Consultation des statistiques.
- Exportation des données.

### Espace adhérent

L'adhérent peut accéder aux fonctionnalités qui lui sont destinées :

- Consulter le catalogue des activités.
- Rechercher une activité.
- Consulter les séances disponibles.
- S'inscrire à une séance.
- Évaluer une activité à laquelle il est inscrit.

## 9. Base de données

L'application utilise MySQL pour stocker et gérer les informations.

Les principales entités utilisées comprennent :

- Administrateur
- Adherent
- Activite
- TypeActivite
- Categorie
- Seance
- Inscription

Les relations entre ces entités permettent notamment de gérer les activités, les séances, les participants et les évaluations.

## 10. Tests réalisés

Les principales fonctionnalités développées ont été testées :

- Démarrage et navigation de l'application.
- Connexion et déconnexion des administrateurs et des adhérents.
- Ajout, modification et suppression des adhérents.
- Ajout, modification et suppression des activités.
- Consultation des détails des activités.
- Ajout, modification et suppression des séances.
- Consultation des participants.
- Inscription et retrait des adhérents.
- Vérification des places disponibles.
- Évaluation des activités.
- Exportation CSV.
- Consultation des statistiques.


**Projet académique – Programmation d'interface graphique**

Développé par Daphnée Lebel et Laura Caleno.
