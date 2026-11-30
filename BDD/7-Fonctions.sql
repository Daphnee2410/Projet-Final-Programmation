/*
Sujet: Project final (Gestion des activites d'un centre de loisirs)
Fichier: 7-Fonctions.sql
Date: 11-28-2026
Étudiantes : Laura Caleno Et Daphnée Lebel
 */


-- 1. Calcules l'âge d'un adherent

DELIMITER $$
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
    WHERE numero_identification = p_numero_identification;
    RETURN v_nombre;
END$$


-- 3. Moyenne des notes d'une activite
CREATE FUNCTION fn_MoyenneNotesActivite(
    p_id_activite INT
)
    RETURNS DECIMAL(4, 2)
    NOT DETERMINISTIC
    READS SQL DATA
BEGIN
    DECLARE v_moyenne DECIMAL(4, 2);
    SELECT ROUND(AVG(i.note), 2)
    INTO v_moyenne
    FROM Inscription i
             INNER JOIN Seance s
                        ON i.id_seance = s.id_seance
    WHERE s.id_activite = p_id_activite;
    RETURN v_moyenne;
END$$


-- 4. Nombre de places disponibles d'une seance
CREATE FUNCTION fn_NombrePlacesDisponibles(
    p_id_seance INT
)
    RETURNS INT
    NOT DETERMINISTIC
    READS SQL DATA
BEGIN
    DECLARE v_places INT DEFAULT 0;
    SELECT COALESCE(MAX(places_disponibles), 0)
    INTO v_places
    FROM Seance
    WHERE id_seance = p_id_seance;
    RETURN v_places;
END$$

-- 5. Calculer le benefice par participant

DROP FUNCTION IF EXISTS fn_CalculerBeneficeActivite$$
CREATE FUNCTION fn_CalculerBeneficeActivite(
    p_id_activite INT
)
    RETURNS DECIMAL(10, 2)
    NOT DETERMINISTIC
    READS SQL DATA
BEGIN
    DECLARE v_benefice DECIMAL(10, 2) DEFAULT 0;
    SELECT COALESCE(
                   MAX(prix_vente - cout_organisation),
                   0
           )
    INTO v_benefice
    FROM Activite
    WHERE id_activite = p_id_activite;
    RETURN v_benefice;
END$$

DELIMITER ;
