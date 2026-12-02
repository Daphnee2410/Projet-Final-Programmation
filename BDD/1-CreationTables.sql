/*
Sujet: Project final (Gestion des activites d'un centre de loisirs)
Date: 11-28-2026
Étudiantes : Laura Caleno Et Daphnée Lebel
 */

-- 1. Creation des tables:
-- Administrateur
CREATE TABLE Administrateur
(
    id_administrateur INT AUTO_INCREMENT,
    nom_utilisateur   VARCHAR(50)  NOT NULL,
    mot_de_passe      VARCHAR(255) NOT NULL,
    CONSTRAINT pk_administrateur
        PRIMARY KEY (id_administrateur),
    CONSTRAINT uq_administrateur_username
        UNIQUE (nom_utilisateur)
);

-- Adherent
CREATE TABLE Adherent
(
    numero_identification VARCHAR(20)  NOT NULL,
    nom                   VARCHAR(100) NOT NULL,
    prenom                VARCHAR(100) NOT NULL,
    adresse               VARCHAR(255) NOT NULL,
    date_naissance        DATE         NOT NULL,
    age                   INT          NOT NULL DEFAULT 0,
    CONSTRAINT pk_adherent
        PRIMARY KEY (numero_identification),
    CONSTRAINT chk_adherent_age
        CHECK (age >= 18)
);

-- Categorie
CREATE TABLE Categorie
(
    id_categorie INT AUTO_INCREMENT,
    nom          VARCHAR(100) NOT NULL,

    CONSTRAINT pk_categorie
        PRIMARY KEY (id_categorie),

    CONSTRAINT uq_categorie_nom
        UNIQUE (nom)
);

-- Activite
CREATE TABLE Activite
(
    id_activite       INT AUTO_INCREMENT,
    nom               VARCHAR(100)   NOT NULL,
    image_url         VARCHAR(500),
    cout_organisation DECIMAL(10, 2) NOT NULL,
    prix_vente        DECIMAL(10, 2) NOT NULL,
    id_categorie      INT            NOT NULL,
    CONSTRAINT pk_activite
        PRIMARY KEY (id_activite),
    CONSTRAINT fk_activite_categorie
        FOREIGN KEY (id_categorie)
            REFERENCES Categorie (id_categorie)
            ON DELETE RESTRICT
            ON UPDATE CASCADE,
    CONSTRAINT chk_activite_cout
        CHECK (cout_organisation >= 0),

    CONSTRAINT chk_activite_prix
        CHECK (prix_vente >= 0)
);

-- Seance
CREATE TABLE Seance
(
    id_seance          INT AUTO_INCREMENT,
    id_activite        INT      NOT NULL,
    date_heure_debut   DATETIME NOT NULL,
    date_heure_fin     DATETIME NOT NULL,
    places_max         INT      NOT NULL,
    places_disponibles INT      NOT NULL,
    CONSTRAINT pk_seance
        PRIMARY KEY (id_seance),
    CONSTRAINT fk_seance_activite
        FOREIGN KEY (id_activite)
            REFERENCES Activite (id_activite)
            ON DELETE CASCADE
            ON UPDATE CASCADE,
    CONSTRAINT chk_seance_dates
        CHECK (date_heure_fin > date_heure_debut),
    CONSTRAINT chk_seance_places
        CHECK (
            places_max > 0
                AND places_disponibles >= 0
                AND places_disponibles <= places_max
            )
);

-- Inscription
CREATE TABLE Inscription
(
    id_inscription        INT AUTO_INCREMENT,
    numero_identification VARCHAR(20) NOT NULL,
    id_seance             INT         NOT NULL,
    note                  DECIMAL(2, 1),

    CONSTRAINT pk_inscription
        PRIMARY KEY (id_inscription),

    CONSTRAINT fk_inscription_adherent
        FOREIGN KEY (numero_identification)
            REFERENCES Adherent (numero_identification)
            ON DELETE CASCADE
            ON UPDATE CASCADE,

    CONSTRAINT fk_inscription_seance
        FOREIGN KEY (id_seance)
            REFERENCES Seance (id_seance)
            ON DELETE CASCADE
            ON UPDATE CASCADE,

    CONSTRAINT uq_inscription_adherent_seance
        UNIQUE (numero_identification, id_seance),

    CONSTRAINT chk_inscription_note
        CHECK (note IS NULL OR (note >= 0 AND note <= 5))
);

SELECT DISTINCT Activite.nom
FROM Inscription
INNER JOIN Seance
    ON Inscription.id_seance = Seance.id_seance
INNER JOIN Activite
    ON Seance.id_activite = Activite.id_activite
WHERE Inscription.numero_identification = 'AT-2003-205';

SELECT *
FROM Inscription;