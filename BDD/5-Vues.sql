
/*
Sujet: Projet final (Gestion des activités d'un centre de loisirs)
Fichier: 5-Vues.sql
Date: 11-28-2026
Étudiantes : Laura Caleno et Daphnée Lebel
*/


-- VUE 1 : Participant ayant le plus de séances
-- Affiche tous les participants ayant le nombre maximal de séances.

CREATE OR REPLACE VIEW vue_participant_plus_actif AS
SELECT
    a.numero_id,
    a.nom,
    a.prenom,
    COUNT(i.id) AS nombre_seances
FROM Adherent a
INNER JOIN Inscription i
    ON a.numero_id = i.numero_adherent
GROUP BY
    a.numero_id,
    a.nom,
    a.prenom
HAVING COUNT(i.id) = (
    SELECT MAX(statistiques.nombre_seances)
    FROM (
        SELECT COUNT(*) AS nombre_seances
        FROM Inscription
        GROUP BY numero_adherent
    ) AS statistiques
);

SELECT * FROM vue_participant_plus_actif;


-- VUE 2 : Prix moyen des activités par participant
-- Calcule le prix moyen des activités auxquelles
-- chaque participant est inscrit.

CREATE OR REPLACE VIEW vue_prix_moyen_par_participant AS
SELECT
    a.numero_id,
    a.nom,
    a.prenom,
    ROUND(AVG(ac.prix_vente), 2) AS prix_moyen
FROM Adherent a
INNER JOIN Inscription i
    ON a.numero_id = i.numero_adherent
INNER JOIN Seance s
    ON i.seance_id = s.id
INNER JOIN Activite ac
    ON s.nom_activite = ac.nom
GROUP BY
    a.numero_id,
    a.nom,
    a.prenom;

SELECT * FROM vue_prix_moyen_par_participant;


-- VUE 3 : Notes d'appréciation pour chaque activité
-- Affiche les notes attribuées par les participants.
-- Les inscriptions sans note sont exclues.

CREATE OR REPLACE VIEW vue_notes_par_activite AS
SELECT
    ac.nom AS activite,
    a.numero_id,
    a.prenom,
    a.nom AS nom_adherent,
    i.note_du_client AS note
FROM Activite ac
INNER JOIN Seance s
    ON ac.nom = s.nom_activite
INNER JOIN Inscription i
    ON s.id = i.seance_id
INNER JOIN Adherent a
    ON i.numero_adherent = a.numero_id
WHERE i.note_du_client IS NOT NULL;

SELECT * FROM vue_notes_par_activite;


-- VUE 4 : Moyenne générale des notes
-- Calcule la moyenne de toutes les notes attribuées.

CREATE OR REPLACE VIEW vue_moyenne_generale_notes AS
SELECT
    ROUND(AVG(note_du_client), 2) AS moyenne_generale
FROM Inscription
WHERE note_du_client IS NOT NULL;

SELECT * FROM vue_moyenne_generale_notes;


-- VUE 5 : Nombre de participants par activité
-- Affiche également les activités sans participant.

CREATE OR REPLACE VIEW vue_participants_par_activite AS
SELECT
    ac.nom AS activite,
    COUNT(DISTINCT i.numero_adherent) AS nombre_participants
FROM Activite ac
LEFT JOIN Seance s
    ON ac.nom = s.nom_activite
LEFT JOIN Inscription i
    ON s.id = i.seance_id
GROUP BY ac.nom;

SELECT * FROM vue_participants_par_activite;


-- VUE 6 : Moyenne des participants par mois
-- Calcule le nombre moyen de participants par séance
-- pour chaque mois et chaque année.
-- Les séances sans participant sont incluses.

CREATE OR REPLACE VIEW vue_moyenne_participants_par_mois AS
SELECT
    statistiques.annee,
    statistiques.mois,
    ROUND(AVG(statistiques.nombre_participants), 2)
        AS moyenne_participants
FROM (
    SELECT
        YEAR(s.date) AS annee,
        MONTH(s.date) AS mois,
        s.id AS id_seance,
        COUNT(i.id) AS nombre_participants
    FROM Seance s
    LEFT JOIN Inscription i
        ON s.id = i.seance_id
    GROUP BY
        YEAR(s.date),
        MONTH(s.date),
        s.id
) AS statistiques
GROUP BY
    statistiques.annee,
    statistiques.mois;

SELECT *
FROM vue_moyenne_participants_par_mois
ORDER BY annee, mois;


-- VUE 7 : Prix moyen par activité pour chaque participant
-- Affiche le prix moyen associé à chaque activité
-- à laquelle un participant est inscrit.

CREATE OR REPLACE VIEW vue_prix_moyen_activite_participant AS
SELECT
    ac.nom AS nom_activite,
    a.numero_id AS numero_adherent,
    a.prenom,
    a.nom AS nom_adherent,
    ROUND(AVG(ac.prix_vente), 2) AS prix_moyen
FROM Activite ac
INNER JOIN Seance s
    ON ac.nom = s.nom_activite
INNER JOIN Inscription i
    ON s.id = i.seance_id
INNER JOIN Adherent a
    ON i.numero_adherent = a.numero_id
GROUP BY
    ac.nom,
    a.numero_id,
    a.prenom,
    a.nom;

SELECT * FROM vue_prix_moyen_activite_participant;


-- Vérification des vues créées

SHOW FULL TABLES WHERE Table_type = 'VIEW';
