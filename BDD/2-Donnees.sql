
/*
Sujet: Projet final (Gestion des activités d'un centre de loisirs)
Fichier: 2-Donnees.sql
Date: 11-28-2026
Étudiantes : Laura Caleno et Daphnée Lebel
*/


-- 1. Administrateurs
-- Comptes fictifs utilisés pour la démonstration.

INSERT IGNORE INTO Administrateur
    (nom_utilisateur, mot_de_passe)
VALUES
    ('admin01', 'admin'),
    ('admin02', 'admin');


-- 2. Types d'activités

INSERT IGNORE INTO TypeActivite (nom_type)
VALUES
    ('Sport'),
    ('Loisir'),
    ('Autre'),
    ('Culture'),
    ('Bien-etre');


-- 3. Catégories

INSERT IGNORE INTO Categorie (nom)
VALUES
    ('Sport'),
    ('Loisir'),
    ('Culture'),
    ('Bien-être'),
    ('Arts');


-- 4. Activités

INSERT INTO Activite
    (nom, url_image, cout_org, prix_vente, nom_type)
VALUES
    ('Badminton',
     'https://images.unsplash.com/photo-1785488806636-abe2e1a29c5f?w=1200&q=80',
     8.00, 12.00, 'Sport'),

    ('Basketball',
     'https://images.unsplash.com/photo-1636662978233-bbaf957292c9?w=1200&q=80',
     7.00, 11.00, 'Sport'),

    ('Bricolage',
     'https://i0.wp.com/cairosworkshop.com/wp-content/uploads/2023/04/IMG_0581.jpg',
     9.00, 14.00, 'Autre'),

    ('Cuisine',
     'https://cdn.dorik.com/627d4e23b22ee00011a32572/64eb7b98b8f9d40029aafd1c/images/cours-cuisine_fyfelshi.jpg',
     12.00, 18.00, 'Loisir'),

    ('Danse',
     'https://www.wstudio.app/baile/hero-baile-image.jpg',
     7.00, 11.00, 'Loisir'),

    ('Échecs',
     'https://images.unsplash.com/photo-1646109324562-aab0ec63a54f?w=1200&q=80',
     5.00, 8.00, 'Loisir'),

    ('Football',
     'https://www.soccerlandcatalunya.com/media/items/medium/32cd5-football04.jpg',
     6.00, 10.00, 'Sport'),

    ('Jardinage',
     'https://images.unsplash.com/photo-1597868165956-03a6827955b1?w=1200&q=80',
     5.00, 9.00, 'Autre'),

    ('Yoga',
     'https://images.squarespace-cdn.com/content/v1/55df87ece4b0e7ba5dab91fb/1637697567097-2P6V28F33XZZA62C6TF1/IMG_3100.jpg?format=1000w',
     6.00, 10.00, 'Bien-etre'),

    ('Photographie',
     'https://images.unsplash.com/photo-1661668724998-fd8c24e1cd1a?w=1200&q=80',
     8.00, 13.00, 'Culture')

ON DUPLICATE KEY UPDATE
    nom = Activite.nom;


-- 5. Adhérents
-- Les identifiants sont fixes pour éviter les doublons.
-- Le trigger calcule automatiquement l'âge.
-- Les mots de passe sont fictifs.

INSERT INTO Adherent
    (numero_id, nom, prenom, adresse,
     date_naissance, age, mdp, role)
VALUES
    ('AT-2003-101', 'Trudel', 'Alice',
     '125 rue des Fleurs, Trois-Rivieres',
     '2003-05-15', NULL, 'test123', 'adherent'),

    ('LM-2001-102', 'Martin', 'Lucas',
     '45 rue Notre-Dame, Trois-Rivieres',
     '2001-08-22', NULL, 'test123', 'adherent'),

    ('EG-1999-103', 'Gagnon', 'Emma',
     '89 avenue Royale, Trois-Rivieres',
     '1999-03-10', NULL, 'test123', 'adherent'),

    ('NR-2004-104', 'Roy', 'Nathan',
     '12 rue Saint-Paul, Trois-Rivieres',
     '2004-11-02', NULL, 'test123', 'adherent'),

    ('CC-2000-105', 'Cote', 'Camille',
     '78 boulevard des Chenaux, Trois-Rivieres',
     '2000-06-18', NULL, 'test123', 'adherent'),

    ('TB-2002-106', 'Bouchard', 'Thomas',
     '34 rue Laviolette, Trois-Rivieres',
     '2002-09-12', NULL, 'test123', 'adherent'),

    ('LF-2005-107', 'Fortin', 'Lea',
     '56 rue Sainte-Cecile, Trois-Rivieres',
     '2005-01-25', NULL, 'test123', 'adherent'),

    ('GM-1998-108', 'Morin', 'Gabriel',
     '91 rue Fusey, Trois-Rivieres',
     '1998-12-04', NULL, 'test123', 'adherent'),

    ('SL-2003-109', 'Lavoie', 'Sarah',
     '23 rue des Pins, Trois-Rivieres',
     '2003-07-30', NULL, 'test123', 'adherent'),

    ('AP-2001-110', 'Pelletier', 'Alex',
     '67 rue Saint-Maurice, Trois-Rivieres',
     '2001-04-09', NULL, 'test123', 'adherent')

ON DUPLICATE KEY UPDATE
    numero_id = Adherent.numero_id;


-- 6. Séances
-- Les séances sont réparties sur plusieurs mois.
-- Une séance existante n'est pas ajoutée une deuxième fois.

INSERT INTO Seance
    (date, heure, duree_minutes,
     nb_place_max, nb_place_occupe, nom_activite)

SELECT v.date_seance,
       v.heure_seance,
       v.duree,
       v.places,
       0,
       v.activite
FROM
(
    SELECT '2026-10-10' AS date_seance,
           '09:00:00' AS heure_seance,
           120 AS duree,
           15 AS places,
           'Badminton' AS activite

    UNION ALL SELECT '2026-10-15', '10:00:00',
                     120, 12, 'Basketball'

    UNION ALL SELECT '2026-10-20', '14:00:00',
                     120, 10, 'Bricolage'

    UNION ALL SELECT '2026-11-05', '13:00:00',
                     120, 12, 'Cuisine'

    UNION ALL SELECT '2026-11-10', '18:00:00',
                     90, 15, 'Danse'

    UNION ALL SELECT '2026-11-15', '10:00:00',
                     120, 10, 'Échecs'

    UNION ALL SELECT '2026-11-20', '09:00:00',
                     90, 15, 'Football'

    UNION ALL SELECT '2026-12-17', '17:00:00',
                     60, 12, 'Jardinage'

    UNION ALL SELECT '2026-12-18', '15:00:00',
                     120, 10, 'Yoga'

    UNION ALL SELECT '2026-12-19', '13:00:00',
                     120, 12, 'Photographie'

    UNION ALL SELECT '2027-01-10', '10:00:00',
                     60, 15, 'Yoga'

    UNION ALL SELECT '2027-02-15', '14:00:00',
                     90, 20, 'Football'
) AS v

WHERE NOT EXISTS
(
    SELECT 1
    FROM Seance s
    WHERE s.nom_activite = v.activite
      AND s.date = v.date_seance
      AND s.heure = v.heure_seance
);


-- 7. Inscriptions
-- Les notes sont des nombres entiers entre 1 et 5.
-- Les triggers actualisent les places occupées.


-- 7.1. Suppression des anciennes tables temporaires

DROP TEMPORARY TABLE IF EXISTS tmp_inscriptions_valides;
DROP TEMPORARY TABLE IF EXISTS tmp_inscriptions;


-- 7.2. Préparation des inscriptions

CREATE TEMPORARY TABLE tmp_inscriptions AS

SELECT a.numero_id AS numero_adherent,
       s.id AS seance_id,
       v.note

FROM
(
    SELECT 'AT-2003-101' AS numero,
           'Badminton' AS activite,
           '2026-10-10' AS date_seance,
           '09:00:00' AS heure_seance,
           5 AS note

    UNION ALL SELECT 'LM-2001-102', 'Basketball',
                     '2026-10-15', '10:00:00', 4

    UNION ALL SELECT 'EG-1999-103', 'Bricolage',
                     '2026-10-20', '14:00:00', 5

    UNION ALL SELECT 'NR-2004-104', 'Cuisine',
                     '2026-11-05', '13:00:00', 3

    UNION ALL SELECT 'CC-2000-105', 'Danse',
                     '2026-11-10', '18:00:00', 4

    UNION ALL SELECT 'TB-2002-106', 'Échecs',
                     '2026-11-15', '10:00:00', 4

    UNION ALL SELECT 'LF-2005-107', 'Football',
                     '2026-11-20', '09:00:00', 5

    UNION ALL SELECT 'GM-1998-108', 'Jardinage',
                     '2026-12-17', '17:00:00', NULL

    UNION ALL SELECT 'SL-2003-109', 'Yoga',
                     '2026-12-18', '15:00:00', NULL

    UNION ALL SELECT 'AP-2001-110', 'Photographie',
                     '2026-12-19', '13:00:00', NULL

    UNION ALL SELECT 'AT-2003-101', 'Danse',
                     '2026-11-10', '18:00:00', 5

    UNION ALL SELECT 'AT-2003-101', 'Football',
                     '2026-11-20', '09:00:00', 4

    UNION ALL SELECT 'AT-2003-101', 'Yoga',
                     '2026-12-18', '15:00:00', NULL

    UNION ALL SELECT 'LM-2001-102', 'Football',
                     '2026-11-20', '09:00:00', 3

    UNION ALL SELECT 'EG-1999-103', 'Danse',
                     '2026-11-10', '18:00:00', 5
) AS v

INNER JOIN Adherent a
    ON a.numero_id = v.numero

INNER JOIN Seance s
    ON s.id = (
        SELECT MIN(s2.id)
        FROM Seance s2
        WHERE s2.nom_activite = v.activite
          AND s2.date = v.date_seance
          AND s2.heure = v.heure_seance
    );


-- 7.3. Vérification des inscriptions déjà existantes
-- Cette étape est séparée de l'insertion pour éviter
-- un conflit avec les triggers qui modifient Seance.

CREATE TEMPORARY TABLE tmp_inscriptions_valides AS

SELECT t.seance_id,
       t.numero_adherent,
       t.note

FROM tmp_inscriptions t

INNER JOIN Seance s
    ON s.id = t.seance_id

WHERE NOT EXISTS
(
    SELECT 1
    FROM Inscription i
    INNER JOIN Seance s2
        ON s2.id = i.seance_id
    WHERE i.numero_adherent = t.numero_adherent
      AND s2.nom_activite = s.nom_activite
);


-- 7.4. Ajout des inscriptions validées
-- La requête ne consulte plus directement la table Seance.
-- Le trigger AFTER INSERT augmente les places occupées.

INSERT INTO Inscription
    (seance_id, numero_adherent, note_du_client)

SELECT seance_id,
       numero_adherent,
       note
FROM tmp_inscriptions_valides;


-- 7.5. Suppression des tables temporaires

DROP TEMPORARY TABLE IF EXISTS tmp_inscriptions_valides;
DROP TEMPORARY TABLE IF EXISTS tmp_inscriptions;


-- 8. Vérification du nombre de données

SELECT 'Administrateur' AS table_nom,
       COUNT(*) AS total
FROM Administrateur

UNION ALL

SELECT 'Adherent', COUNT(*) FROM Adherent

UNION ALL

SELECT 'TypeActivite', COUNT(*) FROM TypeActivite

UNION ALL

SELECT 'Categorie', COUNT(*) FROM Categorie

UNION ALL

SELECT 'Activite', COUNT(*) FROM Activite

UNION ALL

SELECT 'Seance', COUNT(*) FROM Seance

UNION ALL

SELECT 'Inscription', COUNT(*) FROM Inscription;


-- 9. Vérification du nombre total d'occurrences

SELECT
    (SELECT COUNT(*) FROM Administrateur)
    + (SELECT COUNT(*) FROM Adherent)
    + (SELECT COUNT(*) FROM TypeActivite)
    + (SELECT COUNT(*) FROM Categorie)
    + (SELECT COUNT(*) FROM Activite)
    + (SELECT COUNT(*) FROM Seance)
    + (SELECT COUNT(*) FROM Inscription)
    AS total_occurrences;


-- 10. Vérification de la cohérence des places occupées
-- Résultat attendu : aucune ligne.

SELECT s.id,
       s.nom_activite,
       s.nb_place_occupe,
       COUNT(i.id) AS nombre_inscriptions

FROM Seance s

LEFT JOIN Inscription i
    ON i.seance_id = s.id

GROUP BY s.id,
         s.nom_activite,
         s.nb_place_occupe

HAVING s.nb_place_occupe <> COUNT(i.id);
