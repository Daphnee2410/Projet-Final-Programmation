/*
Sujet: Project final (Gestion des activites d'un centre de loisirs)
Date: 11-28-2026
Étudiantes : Laura Caleno Et Daphnée Lebel
 */

-- 1. Creation des tables:
-- Administrateur
CREATE TABLE IF NOT EXISTS Administrateur
(
    id_administrateur INT AUTO_INCREMENT,
    nom_utilisateur VARCHAR(50) NOT NULL,
    mot_de_passe VARCHAR(255) NOT NULL,
    CONSTRAINT pk_administrateur PRIMARY KEY (id_administrateur),
    CONSTRAINT uq_administrateur_username UNIQUE (nom_utilisateur)
);


-- Adherent
CREATE TABLE IF NOT EXISTS Adherent
(
    numero_id VARCHAR(20) NOT NULL,
    nom VARCHAR(100) NOT NULL,
    prenom VARCHAR(100) NOT NULL,
    adresse VARCHAR(255) NOT NULL,
    date_naissance DATE NOT NULL,
    age INT NOT NULL DEFAULT 0,
    mdp VARCHAR(255) NOT NULL,
    CONSTRAINT pk_adherent PRIMARY KEY (numero_id),
    CONSTRAINT chk_adherent_age CHECK (age >= 18)
);

-- TypeActivite
    CREATE TABLE IF NOT EXISTS TypeActivite
(
    nom_type VARCHAR(100) NOT NULL,
    CONSTRAINT pk_type_activite PRIMARY KEY (nom_type)
);

-- Activite
CREATE TABLE IF NOT EXISTS Activite
(
    nom VARCHAR(100) NOT NULL,
    image_url VARCHAR(500) NULL,
    cout_org DECIMAL(10,2) NOT NULL,
    prix_vente DECIMAL(10,2) NOT NULL,
    nom_type VARCHAR(100) NOT NULL,
    CONSTRAINT pk_activite PRIMARY KEY (nom),
    CONSTRAINT fk_activite_type
        FOREIGN KEY (nom_type) REFERENCES TypeActivite(nom_type)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_activite_cout CHECK (cout_org >= 0),
    CONSTRAINT chk_activite_prix CHECK (prix_vente >= 0)
);


-- Table des categories
CREATE TABLE IF NOT EXISTS Categorie
(
    id_categorie INT AUTO_INCREMENT,
    nom VARCHAR(100) NOT NULL,
    CONSTRAINT pk_categorie PRIMARY KEY (id_categorie),
    CONSTRAINT uq_categorie_nom UNIQUE (nom)
);


-- Seance
CREATE TABLE IF NOT EXISTS Seance
(
    id INT AUTO_INCREMENT,
    date DATE NOT NULL,
    heure TIME NOT NULL,
    duree_minutes INT NOT NULL,
    nb_place_max INT NOT NULL,
    nb_place_occupe INT NOT NULL DEFAULT 0,
    nom_activite VARCHAR(100) NOT NULL,
    CONSTRAINT pk_seance PRIMARY KEY (id),
    CONSTRAINT fk_seance_activite
        FOREIGN KEY (nom_activite) REFERENCES Activite(nom)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT chk_seance_duree CHECK (duree_minutes > 0),
    CONSTRAINT chk_seance_places CHECK (
        nb_place_max > 0 AND nb_place_occupe >= 0
        AND nb_place_occupe <= nb_place_max
    )
);

-- Inscription
CREATE TABLE IF NOT EXISTS Inscription
(
    id INT AUTO_INCREMENT,
    seance_id INT NOT NULL,
    numero_adherent VARCHAR(20) NOT NULL,
    note_du_client DECIMAL(2,1) NULL,
    CONSTRAINT pk_inscription PRIMARY KEY (id),
    CONSTRAINT fk_inscription_adherent
        FOREIGN KEY (numero_adherent) REFERENCES Adherent(numero_id)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_inscription_seance
        FOREIGN KEY (seance_id) REFERENCES Seance(id)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT uq_inscription_adherent_seance UNIQUE (numero_adherent, seance_id),
    CONSTRAINT chk_inscription_note CHECK (
        note_du_client IS NULL OR (note_du_client >= 1 AND note_du_client <= 5)
    )
);