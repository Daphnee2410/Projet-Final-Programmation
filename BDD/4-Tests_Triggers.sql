
/*
Sujet: Projet final (Gestion des activités d'un centre de loisirs)
Fichier: 4-Tests_Triggers.sql
Date: 11-30-2026
Étudiantes : Laura Caleno et Daphnée Lebel
*/

-- Test 1 : Generation des identifiants et calcul de l'age

SELECT numero_id,
       nom,
       prenom,
       date_naissance,
       age,
       TIMESTAMPDIFF(YEAR, date_naissance, CURDATE()) AS age_calcule
FROM Adherent;


-- Test 2 : Verification des places disponibles

SELECT a.nom AS activite,
       s.id AS seance,
       s.nb_place_max,
       s.nb_place_occupe,
       s.nb_place_max - s.nb_place_occupe AS places_disponibles,
       COUNT(i.id) AS participants
FROM Seance s
    JOIN Activite a ON a.nom = s.nom_activite
    LEFT JOIN Inscription i ON i.seance_id = s.id
GROUP BY s.id,
         a.nom,
         s.nb_place_max,
         s.nb_place_occupe;


-- Test 3 : Verification des inscriptions

SELECT a.prenom,
       a.nom,
       ac.nom AS activite,
       s.date,
       i.note_du_client
FROM Inscription i
    JOIN Adherent a
        ON a.numero_id = i.numero_adherent
    JOIN Seance s
        ON s.id = i.seance_id
    JOIN Activite ac
        ON ac.nom = s.nom_activite;


-- Test 4 : Verification de l'age minimum
-- Resultat attendu : aucune ligne.

SELECT numero_id,
       nom,
       prenom,
       age
FROM Adherent
WHERE age < 18;


-- Test 5 : Verification de la capacite des seances
-- Resultat attendu : aucune ligne.

SELECT id,
       nom_activite,
       nb_place_max,
       nb_place_occupe
FROM Seance
WHERE nb_place_occupe > nb_place_max
   OR nb_place_occupe < 0;


-- Test 6 : Verification du nombre de places occupees
-- Resultat attendu : aucune ligne.

SELECT s.id,
       s.nom_activite,
       s.nb_place_occupe,
       COUNT(i.id) AS nombre_inscriptions
FROM Seance s
    LEFT JOIN Inscription i ON i.seance_id = s.id
GROUP BY s.id,
         s.nom_activite,
         s.nb_place_occupe
HAVING s.nb_place_occupe <> COUNT(i.id);


-- Test 7 : Verification des inscriptions multiples
-- Resultat attendu : aucune ligne selon le trigger actuel.

SELECT i.numero_adherent,
       s.nom_activite,
       COUNT(*) AS nombre_inscriptions
FROM Inscription i
    JOIN Seance s ON s.id = i.seance_id
GROUP BY i.numero_adherent,
         s.nom_activite
HAVING COUNT(*) > 1;


-- Test 8 : Verification de l'existence des triggers

SHOW TRIGGERS;

-- Test 9 : Verification de la duree des seances
-- Resultat attendu : aucune ligne.

SELECT id,
       nom_activite,
       duree_minutes
FROM Seance
WHERE duree_minutes IS NULL
   OR duree_minutes <= 0;
