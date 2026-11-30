/*
Sujet: Project final (Gestion des activites d'un centre de loisirs)
Fichier: 4-Tests_Triggers.sql
Date: 11-30-2026
Étudiantes : Laura Caleno Et Daphnée Lebel
 */

-- Test 1 : Génération des identifiants et calcul de l'âge
SELECT numero_identification,
       nom,
       prenom,
       date_naissance,
       age
FROM Adherent;

-- Test 2 : Places disponibles
SELECT a.nom                   AS activite,
       s.places_max,
       s.places_disponibles,
       COUNT(i.id_inscription) AS participants
FROM Seance s
         JOIN Activite a ON a.id_activite = s.id_activite
         LEFT JOIN Inscription i ON i.id_seance = s.id_seance
GROUP BY s.id_seance,
         a.nom,
         s.places_max,
         s.places_disponibles;

-- Test 3 : Vérifier les inscriptions
SELECT a.prenom,
       a.nom,
       ac.nom AS activite,
       i.note
FROM Inscription i
         JOIN Adherent a
              ON a.numero_identification = i.numero_identification
         JOIN Seance s
              ON s.id_seance = i.id_seance
         JOIN Activite ac
              ON ac.id_activite = s.id_activite;