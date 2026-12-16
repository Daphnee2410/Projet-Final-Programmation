
/*
Sujet: Projet final (Gestion des activités d'un centre de loisirs)
Fichier: 1-CreationTables.sql
Date: 11-28-2026
Étudiantes : Laura Caleno et Daphnée Lebel
*/


-- 1. Création de la table Administrateur

CREATE TABLE IF NOT EXISTS Administrateur
(
    id_administrateur INT NOT NULL AUTO_INCREMENT,
    nom_utilisateur VARCHAR(50) NOT NULL,
    mot_de_passe VARCHAR(255) NOT NULL,

    CONSTRAINT pk_administrateur
        PRIMARY KEY (id_administrateur),

    CONSTRAINT uq_administrateur_username
        UNIQUE (nom_utilisateur)
);


-- 2. Création de la table Adherent

CREATE TABLE IF NOT EXISTS Adherent
(
    numero_id VARCHAR(20) NOT NULL,
    nom VARCHAR(50) NOT NULL,
    prenom VARCHAR(50) NOT NULL,
    adresse VARCHAR(150) NOT NULL,
    date_naissance DATE NOT NULL,
    age INT DEFAULT NULL,
    mdp VARCHAR(64) DEFAULT NULL,
    role ENUM('adherent', 'admin') NOT NULL DEFAULT 'adherent',

    CONSTRAINT pk_adherent
        PRIMARY KEY (numero_id),

    CONSTRAINT chk_admin_mdp
        CHECK (role <> 'admin' OR mdp IS NOT NULL)
);


-- 3. Création de la table TypeActivite

CREATE TABLE IF NOT EXISTS TypeActivite
(
    nom_type VARCHAR(50) NOT NULL,

    CONSTRAINT pk_type_activite
        PRIMARY KEY (nom_type)
);


-- 4. Création de la table Activite

CREATE TABLE IF NOT EXISTS Activite
(
    nom VARCHAR(50) NOT NULL,
    cout_org DECIMAL(8,2) NOT NULL,
    prix_vente DECIMAL(8,2) NOT NULL,
    nom_type VARCHAR(50) NOT NULL,
    url_image VARCHAR(255) DEFAULT NULL,

    CONSTRAINT pk_activite
        PRIMARY KEY (nom),

    CONSTRAINT fk_activite_type
        FOREIGN KEY (nom_type)
        REFERENCES TypeActivite(nom_type)
        ON DELETE RESTRICT
        ON UPDATE CASCADE,

    CONSTRAINT chk_cout_positif
        CHECK (cout_org >= 0),

    CONSTRAINT chk_prix_coherent
        CHECK (prix_vente >= cout_org)
);


-- 5. Création de la table Categorie

CREATE TABLE IF NOT EXISTS Categorie
(
    id_categorie INT NOT NULL AUTO_INCREMENT,
    nom VARCHAR(100) NOT NULL,

    CONSTRAINT pk_categorie
        PRIMARY KEY (id_categorie),

    CONSTRAINT uq_categorie_nom
        UNIQUE (nom)
);


-- 6. Création de la table Seance

CREATE TABLE IF NOT EXISTS Seance
(
    id INT NOT NULL AUTO_INCREMENT,
    date DATE NOT NULL,
    heure TIME NOT NULL,
    duree_minutes INT NOT NULL DEFAULT 60,
    nb_place_max INT NOT NULL,
    nb_place_occupe INT NOT NULL DEFAULT 0,
    nom_activite VARCHAR(50) NOT NULL,

    CONSTRAINT pk_seance
        PRIMARY KEY (id),

    CONSTRAINT fk_seance_activite
        FOREIGN KEY (nom_activite)
        REFERENCES Activite(nom)
        ON DELETE CASCADE
        ON UPDATE CASCADE,

    CONSTRAINT chk_duree_minutes
        CHECK (duree_minutes > 0),

    CONSTRAINT chk_place_max
        CHECK (nb_place_max > 0),

    CONSTRAINT chk_place_occupe
        CHECK (nb_place_occupe BETWEEN 0 AND nb_place_max)
);


-- 7. Création de la table Inscription

CREATE TABLE IF NOT EXISTS Inscription
(
    id INT NOT NULL AUTO_INCREMENT,
    seance_id INT NOT NULL,
    numero_adherent VARCHAR(20) NOT NULL,
    note_du_client TINYINT DEFAULT NULL,

    CONSTRAINT pk_inscription
        PRIMARY KEY (id),

    CONSTRAINT uq_inscription
        UNIQUE (seance_id, numero_adherent),

    CONSTRAINT fk_inscription_adherent
        FOREIGN KEY (numero_adherent)
        REFERENCES Adherent(numero_id)
        ON DELETE CASCADE
        ON UPDATE CASCADE,

    CONSTRAINT fk_inscription_seance
        FOREIGN KEY (seance_id)
        REFERENCES Seance(id)
        ON DELETE CASCADE,

    CONSTRAINT chk_note
        CHECK (note_du_client BETWEEN 1 AND 5)
);


-- 8. Vérification des tables créées

SHOW TABLES;
