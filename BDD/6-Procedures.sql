/*
Sujet: Project final (Gestion des activites d'un centre de loisirs)
Fichier: 6-Procedures.sql
Date: 11-30-2026
Étudiantes : Laura Caleno Et Daphnée Lebel
 */


-- 1. Ajouter un adherent

DELIMITER $$
DROP PROCEDURE IF EXISTS sp_AjouterAdherent$$

CREATE PROCEDURE sp_AjouterAdherent(
    IN p_nom VARCHAR(100),
    IN p_prenom VARCHAR(100),
    IN p_adresse VARCHAR(255),
    IN p_date_naissance DATE
)
BEGIN

    IF p_nom IS NULL OR TRIM(p_nom) = ''
        OR p_prenom IS NULL OR TRIM(p_prenom) = ''
        OR p_adresse IS NULL OR TRIM(p_adresse) = ''
        OR p_date_naissance IS NULL THEN

        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Tous les champs de l adherent sont obligatoires.';

    END IF;

    -- L'identifiant et l'age sont generes par le trigger.
    INSERT INTO Adherent (numero_identification,
                          nom,
                          prenom,
                          adresse,
                          date_naissance)
    VALUES ('',
            p_nom,
            p_prenom,
            p_adresse,
            p_date_naissance);

    SELECT numero_identification,
           nom,
           prenom,
           age
    FROM Adherent
    WHERE nom = p_nom
      AND prenom = p_prenom
      AND adresse = p_adresse
      AND date_naissance = p_date_naissance
    ORDER BY numero_identification DESC
    LIMIT 1;

END$$

-- 2. Modifier un adherent

DROP PROCEDURE IF EXISTS sp_ModifierAdherent$$

CREATE PROCEDURE sp_ModifierAdherent(
    IN p_numero_identification VARCHAR(20),
    IN p_nom VARCHAR(100),
    IN p_prenom VARCHAR(100),
    IN p_adresse VARCHAR(255),
    IN p_date_naissance DATE
)
BEGIN

    IF NOT EXISTS (SELECT 1
                   FROM Adherent
                   WHERE numero_identification = p_numero_identification) THEN

        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Adherent introuvable.';

    END IF;

    IF p_nom IS NULL OR TRIM(p_nom) = ''
        OR p_prenom IS NULL OR TRIM(p_prenom) = ''
        OR p_adresse IS NULL OR TRIM(p_adresse) = ''
        OR p_date_naissance IS NULL THEN

        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Les informations de l adherent sont invalides.';

    END IF;

    UPDATE Adherent
    SET nom            = p_nom,
        prenom         = p_prenom,
        adresse        = p_adresse,
        date_naissance = p_date_naissance
    WHERE numero_identification = p_numero_identification;

    -- Le trigger BEFORE UPDATE recalcule l'age automatiquement

    SELECT *
    FROM Adherent
    WHERE numero_identification = p_numero_identification;

END$$


-- 3. Supprimer un adherent

DROP PROCEDURE IF EXISTS sp_SupprimerAdherent$$

CREATE PROCEDURE sp_SupprimerAdherent(
    IN p_numero_identification VARCHAR(20)
)
BEGIN

    IF NOT EXISTS (SELECT 1
                   FROM Adherent
                   WHERE numero_identification = p_numero_identification) THEN

        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Impossible de supprimer : adherent introuvable.';

    END IF;

    -- Supprimer les inscriptions une par une
    -- Le trigger AFTER DELETE liberera les places

    DELETE
    FROM Inscription
    WHERE numero_identification = p_numero_identification;

    -- Supprimer ensuite l'adherent

    DELETE
    FROM Adherent
    WHERE numero_identification = p_numero_identification;

    SELECT 'Adherent supprime avec succes.' AS resultat;

END$$


-- 4. Inscrire un adherent a une seance

DROP PROCEDURE IF EXISTS sp_InscrireAdherent$$

CREATE PROCEDURE sp_InscrireAdherent(
    IN p_numero_identification VARCHAR(20),
    IN p_id_seance INT,
    IN p_note DECIMAL(2, 1)
)
BEGIN

    -- Verifier l'existence de l'adherent.

    IF NOT EXISTS (SELECT 1
                   FROM Adherent
                   WHERE numero_identification = p_numero_identification) THEN

        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Adherent introuvable.';

    END IF;

    -- Verifier l'existence de la seance.

    IF NOT EXISTS (SELECT 1
                   FROM Seance
                   WHERE id_seance = p_id_seance) THEN

        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Seance introuvable.';

    END IF;

    -- Verifier la validite de la note.

    IF p_note IS NOT NULL AND (p_note < 0 OR p_note > 5) THEN

        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'La note doit etre comprise entre 0 et 5.';

    END IF;

    -- Le trigger BEFORE INSERT verifie les places
    -- et les inscriptions multiples.

    INSERT INTO Inscription (numero_identification,
                             id_seance,
                             note)
    VALUES (p_numero_identification,
            p_id_seance,
            p_note);

    -- Le trigger AFTER INSERT diminue les places disponibles

    SELECT 'Inscription effectuee avec succes.' AS resultat;

END$$

-- 5. Creer une seance

DROP PROCEDURE IF EXISTS sp_CreerSeance$$

CREATE PROCEDURE sp_CreerSeance(
    IN p_id_activite INT,
    IN p_date_heure_debut DATETIME,
    IN p_date_heure_fin DATETIME,
    IN p_places_max INT
)
BEGIN

    -- Verifier l'existence de l'activite.

    IF NOT EXISTS (SELECT 1
                   FROM Activite
                   WHERE id_activite = p_id_activite) THEN

        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Activite introuvable.';

    END IF;

    -- Verifier les dates.

    IF p_date_heure_debut IS NULL
        OR p_date_heure_fin IS NULL
        OR p_date_heure_fin <= p_date_heure_debut THEN

        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Les dates de la seance sont invalides.';

    END IF;

    -- Verifier le nombre de places.

    IF p_places_max IS NULL OR p_places_max <= 0 THEN

        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Le nombre de places doit etre positif.';

    END IF;

    -- Creer la seance (Au depart, toutes les places sont disponibles)

    INSERT INTO Seance (id_activite,
                        date_heure_debut,
                        date_heure_fin,
                        places_max,
                        places_disponibles)
    VALUES (p_id_activite,
            p_date_heure_debut,
            p_date_heure_fin,
            p_places_max,
            p_places_max);

    SELECT id_seance,
           id_activite,
           date_heure_debut,
           date_heure_fin,
           places_max,
           places_disponibles
    FROM Seance
    WHERE id_seance = LAST_INSERT_ID();

END$$


DELIMITER ;
