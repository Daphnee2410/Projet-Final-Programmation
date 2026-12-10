/*
Sujet: Project final (Gestion des activites d'un centre de loisirs)
Fichier: 2-Donnees
Date: 11-28-2026
Étudiantes : Laura Caleno Et Daphnée Lebel
 */

-- 1. Administrateurs
-- Mot de passe en clair pour correspondre a l'authentification actuelle de l'application.

INSERT INTO Administrateur (nom_utilisateur, mot_de_passe)
VALUES
    ('admin01', 'admin'),
    ('admin02', 'admin')
ON DUPLICATE KEY UPDATE
    mot_de_passe = VALUES(mot_de_passe);


-- 2. Types d'activites

INSERT IGNORE INTO TypeActivite (nom_type)
VALUES
    ('Sport'),
    ('Loisir'),
    ('Autre'),
    ('Culture'),
    ('Bien-etre');


-- 3. Categories

INSERT IGNORE INTO Categorie (nom)
VALUES
    ('Sport'),
    ('Loisir'),
    ('Culture'),
    ('Bien-être'),
    ('Arts');


-- 4. Activites
-- Images reelles utilisees pour illustrer les activites.

INSERT INTO Activite (nom, image_url, cout_org, prix_vente, nom_type)
VALUES
    ('Badminton',
     'https://images.unsplash.com/photo-1785488806636-abe2e1a29c5f?auto=format&fit=crop&fm=jpg&ixlib=rb-4.1.0&q=60&w=1200',
     8.00, 12.00, 'Sport'),

    ('Basketball',
     'https://images.unsplash.com/photo-1636662978233-bbaf957292c9?auto=format&fit=crop&fit=crop&w=1200&q=80',
     7.00, 11.00, 'Sport'),

    ('Bricolage',
     'https://i0.wp.com/cairosworkshop.com/wp-content/uploads/2023/04/IMG_0581.jpg?fit=2000%2C1333&ssl=1',
     9.00, 14.00, 'Autre'),

    ('Cuisine',
     'https://cdn.dorik.com/627d4e23b22ee00011a32572/64eb7b98b8f9d40029aafd1c/images/cours-cuisine_fyfelshi.jpg',
     12.00, 18.00, 'Loisir'),

    ('Danse',
     'https://www.wstudio.app/baile/hero-baile-image.jpg',
     7.00, 11.00, 'Loisir'),

    ('Échecs',
     'https://images.unsplash.com/photo-1646109324562-aab0ec63a54f?auto=format&fit=crop&fm=jpg&ixlib=rb-4.0.3&q=80&w=1200',
     5.00, 8.00, 'Loisir'),

    ('Football',
     'https://www.soccerlandcatalunya.com/media/items/medium/32cd5-football04.jpg',
     6.00, 10.00, 'Sport'),

    ('Jardinage',
     'https://images.unsplash.com/photo-1597868165956-03a6827955b1?fit=fillmax&fm=jpg&ixlib=rb-4.0.3&q=80',
     5.00, 9.00, 'Autre'),

    ('Yoga',
     'https://images.squarespace-cdn.com/content/v1/55df87ece4b0e7ba5dab91fb/1637697567097-2P6V28F33XZZA62C6TF1/IMG_3100.jpg?format=1000w',
     6.00, 10.00, 'Bien-etre'),

    ('Photographie',
     'https://images.unsplash.com/photo-1661668724998-fd8c24e1cd1a?auto=format&fit=crop&fm=jpg&ixlib=rb-4.0.3&q=80&w=1200',
     8.00, 13.00, 'Culture')

ON DUPLICATE KEY UPDATE
    image_url = VALUES(image_url),
    cout_org = VALUES(cout_org),
    prix_vente = VALUES(prix_vente),
    nom_type = VALUES(nom_type);


-- 5. Adherents
-- Le trigger calcule l'age et genere le numero si numero_id est vide.
-- L'age est NULL pour laisser le trigger effectuer le calcul.
-- Le mot de passe de test est test123 pour les comptes de demonstration.

INSERT INTO Adherent
    (numero_id, nom, prenom, adresse, date_naissance, age, mdp)
VALUES
    ('', 'Trudel', 'Alice', '125 rue des Fleurs, Trois-Rivieres', '2003-05-15', NULL, 'test123'),
    ('', 'Martin', 'Lucas', '45 rue Notre-Dame, Trois-Rivieres', '2001-08-22', NULL, 'test123'),
    ('', 'Gagnon', 'Emma', '89 avenue Royale, Trois-Rivieres', '1999-03-10', NULL, 'test123'),
    ('', 'Roy', 'Nathan', '12 rue Saint-Paul, Trois-Rivieres', '2004-11-02', NULL, 'test123'),
    ('', 'Cote', 'Camille', '78 boulevard des Chenaux, Trois-Rivieres', '2000-06-18', NULL, 'test123'),
    ('', 'Bouchard', 'Thomas', '34 rue Laviolette, Trois-Rivieres', '2002-09-12', NULL, 'test123'),
    ('', 'Fortin', 'Lea', '56 rue Sainte-Cecile, Trois-Rivieres', '2005-01-25', NULL, 'test123'),
    ('', 'Morin', 'Gabriel', '91 rue Fusey, Trois-Rivieres', '1998-12-04', NULL, 'test123'),
    ('', 'Lavoie', 'Sarah', '23 rue des Pins, Trois-Rivieres', '2003-07-30', NULL, 'test123'),
    ('', 'Pelletier', 'Alex', '67 rue Saint-Maurice, Trois-Rivieres', '2001-04-09', NULL, 'test123');


-- 6. Seances

INSERT INTO Seance
    (date, heure, duree_minutes, nb_place_max, nb_place_occupe, nom_activite)
VALUES
    ('2026-12-10', '09:00:00', 120, 15, 0, 'Badminton'),
    ('2026-12-11', '10:00:00', 120, 12, 0, 'Basketball'),
    ('2026-12-12', '14:00:00', 120, 10, 0, 'Bricolage'),
    ('2026-12-13', '13:00:00', 120, 12, 0, 'Cuisine'),
    ('2026-12-14', '18:00:00', 90, 15, 0, 'Danse'),
    ('2026-12-15', '10:00:00', 120, 10, 0, 'Échecs'),
    ('2026-12-16', '09:00:00', 90, 15, 0, 'Football'),
    ('2026-12-17', '17:00:00', 60, 12, 0, 'Jardinage'),
    ('2026-12-18', '15:00:00', 120, 10, 0, 'Yoga'),
    ('2026-12-19', '13:00:00', 120, 12, 0, 'Photographie');



-- 7. Inscriptions
-- Les triggers mettent a jour le nombre de places occupees.

DROP TEMPORARY TABLE IF EXISTS tmp_inscriptions;

CREATE TEMPORARY TABLE tmp_inscriptions AS
SELECT
    s.id AS seance_id,
    a.numero_id AS numero_adherent,
    v.note
FROM
(
    SELECT 'Alice' AS prenom, 'Badminton' AS activite, 4.5 AS note
    UNION ALL SELECT 'Lucas', 'Basketball', 4.0
    UNION ALL SELECT 'Emma', 'Bricolage', 5.0
    UNION ALL SELECT 'Nathan', 'Cuisine', 3.5
    UNION ALL SELECT 'Camille', 'Danse', 4.5
    UNION ALL SELECT 'Thomas', 'Échecs', 4.0
    UNION ALL SELECT 'Lea', 'Football', 5.0
    UNION ALL SELECT 'Gabriel', 'Jardinage', 4.5
    UNION ALL SELECT 'Sarah', 'Yoga', 4.0
    UNION ALL SELECT 'Alex', 'Photographie', 4.5
) AS v
INNER JOIN Adherent a
    ON a.prenom = v.prenom
INNER JOIN Seance s
    ON s.nom_activite = v.activite;

INSERT INTO Inscription (
    seance_id,
    numero_adherent,
    note_du_client
)
SELECT
    t.seance_id,
    t.numero_adherent,
    t.note
FROM tmp_inscriptions t
WHERE NOT EXISTS
(
    SELECT 1
    FROM Inscription i
    WHERE i.numero_adherent = t.numero_adherent
      AND i.seance_id = t.seance_id
);

DROP TEMPORARY TABLE IF EXISTS tmp_inscriptions;


-- 8. Verification des donnees

SELECT 'Administrateur' AS table_nom, COUNT(*) AS total FROM Administrateur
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
