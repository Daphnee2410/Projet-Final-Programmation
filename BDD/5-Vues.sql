/*
Sujet: Project final (Gestion des activites d'un centre de loisirs)
Fichier: 5-Vues.sql
Date: 11-28-2026
Étudiantes : Laura Caleno Et Daphnée Lebel
 */


-- VUE 1 : Participant ayant le plus de seances

CREATE OR REPLACE VIEW Vue_Participant_Plus_Actif AS
SELECT a.numero_identification,
       a.nom,
       a.prenom,
       COUNT(i.id_inscription) AS nombre_seances
FROM Adherent a
         INNER JOIN Inscription i
                    ON a.numero_identification = i.numero_identification
GROUP BY a.numero_identification,
         a.nom,
         a.prenom
HAVING COUNT(i.id_inscription) >= ALL (SELECT COUNT(*)
                                       FROM Inscription
                                       GROUP BY numero_identification);


-- VUE 2 : prix moyen des activites par participants

CREATE OR REPLACE VIEW Vue_Prix_Moyen_Par_Participant AS
SELECT a.numero_identification,
       a.nom,
       a.prenom,
       ROUND(AVG(ac.prix_vente), 2) AS prix_moyen
FROM Adherent a
         INNER JOIN Inscription i
                    ON a.numero_identification = i.numero_identification
         INNER JOIN Seance s
                    ON i.id_seance = s.id_seance
         INNER JOIN Activite ac
                    ON s.id_activite = ac.id_activite
GROUP BY a.numero_identification,
         a.nom,
         a.prenom;

-- VUE 3 : Notes d'appreciation pour chaque activite

CREATE OR REPLACE VIEW Vue_Notes_Par_Activite AS
SELECT ac.id_activite,
       ac.nom AS activite,
       a.numero_identification,
       a.prenom,
       a.nom  AS nom_adherent,
       i.note
FROM Activite ac
         INNER JOIN Seance s
                    ON ac.id_activite = s.id_activite
         INNER JOIN Inscription i
                    ON s.id_seance = i.id_seance
         INNER JOIN Adherent a
                    ON i.numero_identification = a.numero_identification
WHERE i.note IS NOT NULL;


-- VUE 4 : Moyenne des notes pour toutes les activites

CREATE OR REPLACE VIEW Vue_Moyenne_Generale_Notes AS
SELECT ROUND(AVG(note), 2) AS moyenne_generale
FROM Inscription
WHERE note IS NOT NULL;


-- VUE 5 : Nombre de participants par activite

CREATE OR REPLACE VIEW Vue_Participants_Par_Activite AS
SELECT ac.id_activite,
       ac.nom                                  AS activite,
       COUNT(DISTINCT i.numero_identification) AS nombre_participants
FROM Activite ac
         LEFT JOIN Seance s
                   ON ac.id_activite = s.id_activite
         LEFT JOIN Inscription i
                   ON s.id_seance = i.id_seance
GROUP BY ac.id_activite,
         ac.nom;


-- VUE 6 : Moyenne des participants par seance pour chaque mois

CREATE OR REPLACE VIEW Vue_Moyenne_Participants_Par_Mois AS
SELECT statistiques.annee,
       statistiques.mois,
       ROUND(AVG(statistiques.nombre_participants), 2)
           AS moyenne_participants
FROM (SELECT YEAR(s.date_heure_debut)  AS annee,
             MONTH(s.date_heure_debut) AS mois,
             s.id_seance,
             COUNT(i.id_inscription)   AS nombre_participants
      FROM Seance s
               LEFT JOIN Inscription i
                         ON s.id_seance = i.id_seance
      GROUP BY YEAR(s.date_heure_debut),
               MONTH(s.date_heure_debut),
               s.id_seance) AS statistiques
GROUP BY statistiques.annee,
         statistiques.mois;
