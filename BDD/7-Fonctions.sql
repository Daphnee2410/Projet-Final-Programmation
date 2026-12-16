
/*
Sujet: Projet final (Gestion des activités d'un centre de loisirs)
Fichier: 7-Fonctions.sql
Date: 11-28-2026
Étudiantes : Laura Caleno et Daphnée Lebel
*/

DELIMITER $$


-- 1. Calculer l'age d'un adherent
-- Calcule l'age a partir de la date de naissance
-- et de la date actuelle.

DROP FUNCTION IF EXISTS fn_CalculerAge$$

CREATE FUNCTION fn_CalculerAge(
    p_date_naissance DATE
)
RETURNS INT
NOT DETERMINISTIC
NO SQL
BEGIN

    IF p_date_naissance IS NULL THEN
        RETURN NULL;
    END IF;

    RETURN TIMESTAMPDIFF(
        YEAR,
        p_date_naissance,
        CURDATE()
    );

END$$


-- 2. Nombre de seances d'un adherent
-- Retourne le nombre total d'inscriptions de l'adherent.

DROP FUNCTION IF EXISTS fn_NombreSeancesAdherent$$

CREATE FUNCTION fn_NombreSeancesAdherent(
    p_numero_identification VARCHAR(20)
)
RETURNS INT
NOT DETERMINISTIC
READS SQL DATA
BEGIN

    DECLARE v_nombre INT DEFAULT 0;

    SELECT COUNT(*)
    INTO v_nombre
    FROM Inscription
    WHERE numero_adherent = p_numero_identification;

    RETURN v_nombre;

END$$


-- 3. Moyenne des notes d'une activite
-- Calcule la moyenne des notes attribuees a une activite.
-- Retourne NULL si aucune note n'a ete attribuee.

DROP FUNCTION IF EXISTS fn_MoyenneNotesActivite$$

CREATE FUNCTION fn_MoyenneNotesActivite(
    p_nom_activite VARCHAR(50)
)
RETURNS DECIMAL(4, 2)
NOT DETERMINISTIC
READS SQL DATA
BEGIN

    DECLARE v_moyenne DECIMAL(4, 2);

    SELECT ROUND(AVG(i.note_du_client), 2)
    INTO v_moyenne
    FROM Inscription i
    INNER JOIN Seance s
        ON i.seance_id = s.id
    WHERE s.nom_activite = p_nom_activite
      AND i.note_du_client IS NOT NULL;

    RETURN v_moyenne;

END$$


-- 4. Nombre de places disponibles d'une seance
-- Calcule la difference entre la capacite maximale
-- et le nombre de places occupees.
-- Retourne 0 si la seance n'existe pas.

DROP FUNCTION IF EXISTS fn_NombrePlacesDisponibles$$

CREATE FUNCTION fn_NombrePlacesDisponibles(
    p_id_seance INT
)
RETURNS INT
NOT DETERMINISTIC
READS SQL DATA
BEGIN

    DECLARE v_places INT DEFAULT 0;

    SELECT COALESCE(
        MAX(nb_place_max - nb_place_occupe),
        0
    )
    INTO v_places
    FROM Seance
    WHERE id = p_id_seance;

    RETURN v_places;

END$$


-- 5. Calculer le benefice par participant
-- Calcule la difference entre le prix de vente
-- et le cout d'organisation d'une activite.
-- Retourne 0 si l'activite n'existe pas.

DROP FUNCTION IF EXISTS fn_CalculerBeneficeActivite$$

CREATE FUNCTION fn_CalculerBeneficeActivite(
    p_nom_activite VARCHAR(50)
)
RETURNS DECIMAL(10, 2)
NOT DETERMINISTIC
READS SQL DATA
BEGIN

    DECLARE v_benefice DECIMAL(10, 2) DEFAULT 0;

    SELECT COALESCE(
        MAX(prix_vente - cout_org),
        0
    )
    INTO v_benefice
    FROM Activite
    WHERE nom = p_nom_activite;

    RETURN v_benefice;

END$$


DELIMITER ;


-- 6. Verification des fonctions creees

SHOW FUNCTION STATUS
WHERE Db = DATABASE();


-- 7. Tests des fonctions


-- TEST 1 : Calcul de l'age des adherents

SELECT
    numero_id,
    nom,
    prenom,
    date_naissance,
    age AS age_enregistre,
    fn_CalculerAge(date_naissance) AS age_calcule
FROM Adherent;


-- TEST 2 : Nombre de seances par adherent

SELECT
    numero_id,
    nom,
    prenom,
    fn_NombreSeancesAdherent(numero_id) AS nombre_seances
FROM Adherent;


-- TEST 3 : Moyenne des notes par activite

SELECT
    nom AS activite,
    fn_MoyenneNotesActivite(nom) AS moyenne_notes
FROM Activite;


-- TEST 4 : Nombre de places disponibles par seance

SELECT
    id,
    nom_activite,
    date,
    nb_place_max,
    nb_place_occupe,
    fn_NombrePlacesDisponibles(id) AS places_disponibles
FROM Seance;


-- TEST 5 : Benefice par participant pour chaque activite

SELECT
    nom AS activite,
    cout_org,
    prix_vente,
    fn_CalculerBeneficeActivite(nom) AS benefice
FROM Activite;
