
/*
Sujet: Projet final (Gestion des activités d'un centre de loisirs)
Fichier: 6-Procedures.sql
Date: 11-30-2026
Étudiantes : Laura Caleno et Daphnée Lebel
*/

DELIMITER $$


-- 1. Ajouter un adherent
-- Verifie les informations obligatoires et ajoute un adherent.
-- Le trigger genere automatiquement son numero et son age.

DROP PROCEDURE IF EXISTS sp_AjouterAdherent$$

CREATE PROCEDURE sp_AjouterAdherent(
    IN p_nom VARCHAR(50),
    IN p_prenom VARCHAR(50),
    IN p_adresse VARCHAR(150),
    IN p_date_naissance DATE,
    IN p_mdp VARCHAR(64)
)
BEGIN

    IF p_nom IS NULL OR TRIM(p_nom) = ''
        OR p_prenom IS NULL OR TRIM(p_prenom) = ''
        OR p_adresse IS NULL OR TRIM(p_adresse) = ''
        OR p_date_naissance IS NULL
        OR p_mdp IS NULL OR TRIM(p_mdp) = '' THEN

        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Tous les champs de l''adherent sont obligatoires.';

    END IF;

    -- L'identifiant et l'age sont generes par le trigger.

    INSERT INTO Adherent (
        numero_id,
        nom,
        prenom,
        adresse,
        date_naissance,
        age,
        mdp,
        role
    )
    VALUES (
        '',
        p_nom,
        p_prenom,
        p_adresse,
        p_date_naissance,
        NULL,
        p_mdp,
        'adherent'
    );

    SELECT numero_id,
           nom,
           prenom,
           age
    FROM Adherent
    WHERE nom = p_nom
      AND prenom = p_prenom
      AND adresse = p_adresse
      AND date_naissance = p_date_naissance
      AND role = 'adherent'
    ORDER BY numero_id DESC
    LIMIT 1;

END$$


-- 2. Modifier un adherent
-- Modifie les informations personnelles d'un adherent.
-- Le trigger recalcule automatiquement son age.

DROP PROCEDURE IF EXISTS sp_ModifierAdherent$$

CREATE PROCEDURE sp_ModifierAdherent(
    IN p_numero_id VARCHAR(20),
    IN p_nom VARCHAR(50),
    IN p_prenom VARCHAR(50),
    IN p_adresse VARCHAR(150),
    IN p_date_naissance DATE
)
BEGIN

    -- Verifier l'existence de l'adherent.

    IF NOT EXISTS (
        SELECT 1
        FROM Adherent
        WHERE numero_id = p_numero_id
    ) THEN

        SIGNAL SQLSTATE '45005'
            SET MESSAGE_TEXT = 'Adherent introuvable.';

    END IF;

    -- Verifier les informations obligatoires.

    IF p_nom IS NULL OR TRIM(p_nom) = ''
        OR p_prenom IS NULL OR TRIM(p_prenom) = ''
        OR p_adresse IS NULL OR TRIM(p_adresse) = ''
        OR p_date_naissance IS NULL THEN

        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Les informations de l''adherent sont invalides.';

    END IF;

    UPDATE Adherent
    SET nom = p_nom,
        prenom = p_prenom,
        adresse = p_adresse,
        date_naissance = p_date_naissance
    WHERE numero_id = p_numero_id;

    -- Le trigger BEFORE UPDATE recalcule l'age.

    SELECT numero_id,
           nom,
           prenom,
           adresse,
           date_naissance,
           age,
           role
    FROM Adherent
    WHERE numero_id = p_numero_id;

END$$


-- 3. Supprimer un adherent
-- Supprime les inscriptions avant de supprimer l'adherent.
-- Les triggers liberent automatiquement les places occupees.

DROP PROCEDURE IF EXISTS sp_SupprimerAdherent$$

CREATE PROCEDURE sp_SupprimerAdherent(
    IN p_numero_id VARCHAR(20)
)
BEGIN

    -- Verifier l'existence de l'adherent.

    IF NOT EXISTS (
        SELECT 1
        FROM Adherent
        WHERE numero_id = p_numero_id
    ) THEN

        SIGNAL SQLSTATE '45005'
            SET MESSAGE_TEXT = 'Impossible de supprimer : adherent introuvable.';

    END IF;

    -- Supprimer les inscriptions de l'adherent.
    -- Le trigger AFTER DELETE libere les places.

    DELETE
    FROM Inscription
    WHERE numero_adherent = p_numero_id;

    -- Supprimer ensuite l'adherent.

    DELETE
    FROM Adherent
    WHERE numero_id = p_numero_id;

    SELECT 'Adherent supprime avec succes.' AS resultat;

END$$


-- 4. Inscrire un adherent a une seance
-- Verifie l'adherent, la seance et la note.
-- Les triggers verifient les places et les doublons.

DROP PROCEDURE IF EXISTS sp_InscrireAdherent$$

CREATE PROCEDURE sp_InscrireAdherent(
    IN p_numero_id VARCHAR(20),
    IN p_id_seance INT,
    IN p_note DECIMAL(10, 4)
)
BEGIN

    -- Verifier l'existence de l'adherent.

    IF NOT EXISTS (
        SELECT 1
        FROM Adherent
        WHERE numero_id = p_numero_id
    ) THEN

        SIGNAL SQLSTATE '45005'
            SET MESSAGE_TEXT = 'Adherent introuvable.';

    END IF;

    -- Verifier l'existence de la seance.

    IF NOT EXISTS (
        SELECT 1
        FROM Seance
        WHERE id = p_id_seance
    ) THEN

        SIGNAL SQLSTATE '45002'
            SET MESSAGE_TEXT = 'Seance introuvable.';

    END IF;

    -- Verifier que la note est un entier entre 1 et 5.
    -- NULL signifie que la note n'a pas encore ete attribuee.

    IF p_note IS NOT NULL AND (
        p_note < 1
        OR p_note > 5
        OR p_note <> FLOOR(p_note)
    ) THEN

        SIGNAL SQLSTATE '45006'
            SET MESSAGE_TEXT = 'La note doit etre un entier entre 1 et 5.';

    END IF;

    -- Le trigger BEFORE INSERT verifie les places
    -- et les inscriptions multiples.

    INSERT INTO Inscription (
        numero_adherent,
        seance_id,
        note_du_client
    )
    VALUES (
        p_numero_id,
        p_id_seance,
        p_note
    );

    -- Le trigger AFTER INSERT augmente le nombre
    -- de places occupees.

    SELECT 'Inscription effectuee avec succes.' AS resultat;

END$$


-- 5. Creer une seance
-- Verifie les informations de la seance.
-- Initialise le nombre de places occupees a zero.

DROP PROCEDURE IF EXISTS sp_CreerSeance$$

CREATE PROCEDURE sp_CreerSeance(
    IN p_nom_activite VARCHAR(50),
    IN p_date DATE,
    IN p_heure TIME,
    IN p_duree_minutes INT,
    IN p_places_max INT
)
BEGIN

    -- Verifier l'existence de l'activite.

    IF NOT EXISTS (
        SELECT 1
        FROM Activite
        WHERE nom = p_nom_activite
    ) THEN

        SIGNAL SQLSTATE '45007'
            SET MESSAGE_TEXT = 'Activite introuvable.';

    END IF;

    -- Verifier la date, l'heure et la duree.

    IF p_date IS NULL
        OR p_heure IS NULL
        OR p_duree_minutes IS NULL
        OR p_duree_minutes <= 0 THEN

        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'La date, l''heure ou la duree de la seance est invalide.';

    END IF;

    -- Verifier le nombre de places.

    IF p_places_max IS NULL OR p_places_max <= 0 THEN

        SIGNAL SQLSTATE '45008'
            SET MESSAGE_TEXT = 'Le nombre de places doit etre positif.';

    END IF;

    -- Creer la seance.
    -- Au depart, toutes les places sont disponibles.

    INSERT INTO Seance (
        date,
        heure,
        duree_minutes,
        nb_place_max,
        nb_place_occupe,
        nom_activite
    )
    VALUES (
        p_date,
        p_heure,
        p_duree_minutes,
        p_places_max,
        0,
        p_nom_activite
    );

    SELECT *
    FROM Seance
    WHERE id = LAST_INSERT_ID();

END$$


DELIMITER ;


-- 6. Verification des procedures creees

SHOW PROCEDURE STATUS
WHERE Db = DATABASE();
