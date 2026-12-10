
/*
Sujet: Project final (Gestion des activites d'un centre de loisirs)
Fichier: 5-Vues.sql
Date: 11-28-2026
Étudiantes : Laura Caleno Et Daphnée Lebel
*/

-- VUE 1 : Participant ayant le plus de séances

CREATE OR REPLACE VIEW vue_participant_plus_actif AS
SELECT
    a.numero_id,
    a.nom,
    a.prenom,
    COUNT(i.id) AS nombre_seances
FROM adherent a
INNER JOIN inscription i
    ON a.numero_id = i.numero_adherent
GROUP BY
    a.numero_id,
    a.nom,
    a.prenom
HAVING COUNT(i.id) = (
    SELECT MAX(statistiques.nombre_seances)
    FROM (
        SELECT COUNT(*) AS nombre_seances
        FROM inscription
        GROUP BY numero_adherent
    ) AS statistiques
);

SELECT * FROM vue_participant_plus_actif;


-- VUE 2 : Prix moyen des activités par participant

CREATE OR REPLACE VIEW vue_prix_moyen_par_participant AS
SELECT
    a.numero_id,
    a.nom,
    a.prenom,
    ROUND(AVG(ac.prix_vente), 2) AS prix_moyen
FROM adherent a
INNER JOIN inscription i
    ON a.numero_id = i.numero_adherent
INNER JOIN seance s
    ON i.seance_id = s.id
INNER JOIN activite ac
    ON s.nom_activite = ac.nom
GROUP BY
    a.numero_id,
    a.nom,
    a.prenom;

SELECT * FROM vue_prix_moyen_par_participant;


-- VUE 3 : Notes d'appréciation pour chaque activité

CREATE OR REPLACE VIEW vue_notes_par_activite AS
SELECT
    ac.nom AS activite,
    a.numero_id,
    a.prenom,
    a.nom AS nom_adherent,
    i.note_du_client AS note
FROM activite ac
INNER JOIN seance s
    ON ac.nom = s.nom_activite
INNER JOIN inscription i
    ON s.id = i.seance_id
INNER JOIN adherent a
    ON i.numero_adherent = a.numero_id
WHERE i.note_du_client IS NOT NULL;

SELECT * FROM vue_notes_par_activite;


-- VUE 4 : Moyenne générale des notes

CREATE OR REPLACE VIEW vue_moyenne_generale_notes AS
SELECT
    ROUND(AVG(note_du_client), 2) AS moyenne_generale
FROM inscription
WHERE note_du_client IS NOT NULL;

SELECT * FROM vue_moyenne_generale_notes;


-- VUE 5 : Nombre de participants par activité

CREATE OR REPLACE VIEW vue_participants_par_activite AS
SELECT
    ac.nom AS activite,
    COUNT(DISTINCT i.numero_adherent) AS nombre_participants
FROM activite ac
LEFT JOIN seance s
    ON ac.nom = s.nom_activite
LEFT JOIN inscription i
    ON s.id = i.seance_id
GROUP BY ac.nom;

SELECT * FROM vue_participants_par_activite;


-- VUE 6 : Moyenne des participants par mois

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
    FROM seance s
    LEFT JOIN inscription i
        ON s.id = i.seance_id
    GROUP BY
        YEAR(s.date),
        MONTH(s.date),
        s.id
) AS statistiques
GROUP BY
    statistiques.annee,
    statistiques.mois;

SELECT * FROM vue_moyenne_participants_par_mois;


-- VUE 7 : Prix moyen par activité pour chaque participant

CREATE OR REPLACE VIEW vue_prix_moyen_activite_participant AS
SELECT
    ac.nom AS nom_activite,
    a.numero_id AS numero_adherent,
    a.prenom,
    a.nom AS nom_adherent,
    ROUND(AVG(ac.prix_vente), 2) AS prix_moyen
FROM activite ac
INNER JOIN seance s
    ON ac.nom = s.nom_activite
INNER JOIN inscription i
    ON s.id = i.seance_id
INNER JOIN adherent a
    ON i.numero_adherent = a.numero_id
GROUP BY
    ac.nom,
    a.numero_id,
    a.prenom,
    a.nom;

SELECT * FROM vue_prix_moyen_activite_participant;
