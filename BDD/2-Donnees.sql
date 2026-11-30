/*
Sujet: Project final (Gestion des activites d'un centre de loisirs)
Fichier: 2-Donnees
Date: 11-28-2026
Étudiantes : Laura Caleno Et Daphnée Lebel
 */

-- 1. Administrateurs
INSERT INTO Administrateur (nom_utilisateur, mot_de_passe)
VALUES ('admin01', SHA2('Centre2026!', 256)),
       ('admin02', SHA2('Centre2026!', 256));


-- 2. Categories
INSERT INTO Categorie (nom)
VALUES ('Escalade'),
       ('Raquette'),
       ('Cirque'),
       ('Tricot'),
       ('Danse'),
       ('Musique'),
       ('Natation'),
       ('Yoga'),
       ('Cuisine'),
       ('Photographie');


-- 3. Activites
INSERT INTO Activite
    (nom, image_url, cout_organisation, prix_vente, id_categorie)
VALUES ('Escalade debutant', 'https://example.com/escalade.jpg', 150, 225,
        (SELECT id_categorie FROM Categorie WHERE nom = 'Escalade')),

       ('Raquette en foret', 'https://example.com/raquette.jpg', 80, 120,
        (SELECT id_categorie FROM Categorie WHERE nom = 'Raquette')),

       ('Cirque pour adultes', 'https://example.com/cirque.jpg', 100, 160,
        (SELECT id_categorie FROM Categorie WHERE nom = 'Cirque')),

       ('Atelier tricot', 'https://example.com/tricot.jpg', 30, 55,
        (SELECT id_categorie FROM Categorie WHERE nom = 'Tricot')),

       ('Danse contemporaine', 'https://example.com/danse.jpg', 60, 95,
        (SELECT id_categorie FROM Categorie WHERE nom = 'Danse')),

       ('Initiation guitare', 'https://example.com/guitare.jpg', 90, 140,
        (SELECT id_categorie FROM Categorie WHERE nom = 'Musique')),

       ('Natation adulte', 'https://example.com/natation.jpg', 70, 110,
        (SELECT id_categorie FROM Categorie WHERE nom = 'Natation')),

       ('Yoga relaxation', 'https://example.com/yoga.jpg', 40, 70,
        (SELECT id_categorie FROM Categorie WHERE nom = 'Yoga')),

       ('Cuisine italienne', 'https://example.com/cuisine.jpg', 85, 130,
        (SELECT id_categorie FROM Categorie WHERE nom = 'Cuisine')),

       ('Photographie numerique', 'https://example.com/photo.jpg', 50, 90,
        (SELECT id_categorie FROM Categorie WHERE nom = 'Photographie'));


-- 4. Adherents
-- Le numero et l'age sont generes par le trigger

INSERT INTO Adherent
    (numero_identification, nom, prenom, adresse, date_naissance)
VALUES ('', 'Trudel', 'Alice', '125 rue des Fleurs, Trois-Rivieres', '2003-05-15'),
       ('', 'Martin', 'Lucas', '45 rue Notre-Dame, Trois-Rivieres', '2001-08-22'),
       ('', 'Gagnon', 'Emma', '89 avenue Royale, Trois-Rivieres', '1999-03-10'),
       ('', 'Roy', 'Nathan', '12 rue Saint-Paul, Trois-Rivieres', '2004-11-02'),
       ('', 'Cote', 'Camille', '78 boulevard des Chenaux, Trois-Rivieres', '2000-06-18'),
       ('', 'Bouchard', 'Thomas', '34 rue Laviolette, Trois-Rivieres', '2002-09-12'),
       ('', 'Fortin', 'Lea', '56 rue Sainte-Cecile, Trois-Rivieres', '2005-01-25'),
       ('', 'Morin', 'Gabriel', '91 rue Fusey, Trois-Rivieres', '1998-12-04'),
       ('', 'Lavoie', 'Sarah', '23 rue des Pins, Trois-Rivieres', '2003-07-30'),
       ('', 'Pelletier', 'Alex', '67 rue Saint-Maurice, Trois-Rivieres', '2001-04-09');


-- 5. Seances
INSERT INTO Seance
(id_activite, date_heure_debut, date_heure_fin,
 places_max, places_disponibles)
VALUES ((SELECT id_activite FROM Activite WHERE nom = 'Escalade debutant'),
        '2026-12-02 09:00:00', '2026-12-02 11:00:00', 15, 15),

       ((SELECT id_activite FROM Activite WHERE nom = 'Raquette en foret'),
        '2026-12-03 10:00:00', '2026-12-03 12:00:00', 12, 12),

       ((SELECT id_activite FROM Activite WHERE nom = 'Cirque pour adultes'),
        '2026-12-04 14:00:00', '2026-12-04 16:00:00', 10, 10),

       ((SELECT id_activite FROM Activite WHERE nom = 'Atelier tricot'),
        '2026-12-05 13:00:00', '2026-12-05 15:00:00', 12, 12),

       ((SELECT id_activite FROM Activite WHERE nom = 'Danse contemporaine'),
        '2026-12-06 18:00:00', '2026-12-06 19:30:00', 15, 15),

       ((SELECT id_activite FROM Activite WHERE nom = 'Initiation guitare'),
        '2026-12-07 10:00:00', '2026-12-07 12:00:00', 10, 10),

       ((SELECT id_activite FROM Activite WHERE nom = 'Natation adulte'),
        '2026-12-08 09:00:00', '2026-12-08 10:30:00', 15, 15),

       ((SELECT id_activite FROM Activite WHERE nom = 'Yoga relaxation'),
        '2026-12-09 17:00:00', '2026-12-09 18:00:00', 12, 12),

       ((SELECT id_activite FROM Activite WHERE nom = 'Cuisine italienne'),
        '2026-12-10 15:00:00', '2026-12-10 17:00:00', 10, 10),

       ((SELECT id_activite FROM Activite WHERE nom = 'Photographie numerique'),
        '2026-12-11 13:00:00', '2026-12-11 15:00:00', 12, 12);


-- 6. Inscriptions
-- Le trigger diminue automatiquement les places disponibles
-- Recuperer les identifiants des adherents
SET @alice = (SELECT numero_identification
              FROM Adherent
              WHERE prenom = 'Alice');
SET @lucas = (SELECT numero_identification
              FROM Adherent
              WHERE prenom = 'Lucas');
SET @emma = (SELECT numero_identification
             FROM Adherent
             WHERE prenom = 'Emma');
SET @nathan = (SELECT numero_identification
               FROM Adherent
               WHERE prenom = 'Nathan');
SET @camille = (SELECT numero_identification
                FROM Adherent
                WHERE prenom = 'Camille');
SET @thomas = (SELECT numero_identification
               FROM Adherent
               WHERE prenom = 'Thomas');
SET @lea = (SELECT numero_identification
            FROM Adherent
            WHERE prenom = 'Lea');
SET @gabriel = (SELECT numero_identification
                FROM Adherent
                WHERE prenom = 'Gabriel');
SET @sarah = (SELECT numero_identification
              FROM Adherent
              WHERE prenom = 'Sarah');
SET @alex = (SELECT numero_identification
             FROM Adherent
             WHERE prenom = 'Alex');

-- Inserer les inscriptions

INSERT INTO Inscription
    (numero_identification, id_seance, note)
VALUES (@alice, 1, 4.5),
       (@lucas, 2, 4.0),
       (@emma, 3, 5.0),
       (@nathan, 4, 3.5),
       (@camille, 5, 4.5),
       (@thomas, 6, 4.0),
       (@lea, 7, 5.0),
       (@gabriel, 8, 4.5),
       (@sarah, 9, 4.0),
       (@alex, 10, 4.5);

-- Verification des donnees

SELECT 'Administrateur' AS table_nom, COUNT(*) AS total
FROM Administrateur

UNION ALL

SELECT 'Adherent', COUNT(*)
FROM Adherent

UNION ALL

SELECT 'Categorie', COUNT(*)
FROM Categorie

UNION ALL

SELECT 'Activite', COUNT(*)
FROM Activite

UNION ALL

SELECT 'Seance', COUNT(*)
FROM Seance

UNION ALL

SELECT 'Inscription', COUNT(*)
FROM Inscription;
