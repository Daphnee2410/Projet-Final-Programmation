
/*
Sujet: Projet final (Gestion des activités d'un centre de loisirs)
Fichier: 3-Triggers.sql
Date: 11-28-2026
Étudiantes : Laura Caleno et Daphnée Lebel
*/

DELIMITER $$


-- 1. Génération automatique du numéro et de l'âge

DROP TRIGGER IF EXISTS trg_adherent_before_insert$$

CREATE TRIGGER trg_adherent_before_insert
BEFORE INSERT ON Adherent
FOR EACH ROW
BEGIN
    DECLARE v_numero VARCHAR(20);
    DECLARE v_existe INT DEFAULT 1;

    IF NEW.date_naissance IS NULL THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'La date de naissance est obligatoire.';
    END IF;

    SET NEW.age = TIMESTAMPDIFF(YEAR, NEW.date_naissance, CURDATE());

    IF NEW.age < 18 THEN
        SIGNAL SQLSTATE '45001'
            SET MESSAGE_TEXT = 'Un adherent doit avoir au moins 18 ans.';
    END IF;

    IF NEW.numero_id IS NULL OR TRIM(NEW.numero_id) = '' THEN
        WHILE v_existe > 0 DO
            SET v_numero = CONCAT(
                UPPER(LEFT(NEW.prenom, 1)),
                UPPER(LEFT(NEW.nom, 1)),
                '-',
                YEAR(NEW.date_naissance),
                '-',
                LPAD(FLOOR(100 + RAND() * 900), 3, '0')
            );

            SELECT COUNT(*) INTO v_existe
            FROM Adherent
            WHERE numero_id = v_numero;
        END WHILE;

        SET NEW.numero_id = v_numero;
    END IF;
END$$


-- 2. Recalcul de l'âge lors d'une modification

DROP TRIGGER IF EXISTS trg_adherent_before_update$$

CREATE TRIGGER trg_adherent_before_update
BEFORE UPDATE ON Adherent
FOR EACH ROW
BEGIN
    IF NEW.date_naissance IS NULL THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'La date de naissance est obligatoire.';
    END IF;

    SET NEW.age = TIMESTAMPDIFF(YEAR, NEW.date_naissance, CURDATE());

    IF NEW.age < 18 THEN
        SIGNAL SQLSTATE '45001'
            SET MESSAGE_TEXT = 'Un adherent doit avoir au moins 18 ans.';
    END IF;
END$$


-- 3. Vérification des inscriptions

DROP TRIGGER IF EXISTS trg_inscription_before_insert$$

CREATE TRIGGER trg_inscription_before_insert
BEFORE INSERT ON Inscription
FOR EACH ROW
BEGIN
    DECLARE v_places_max INT DEFAULT NULL;
    DECLARE v_places_occupees INT DEFAULT NULL;
    DECLARE v_activite VARCHAR(100) DEFAULT NULL;
    DECLARE v_nombre INT DEFAULT 0;

    SELECT nb_place_max, nb_place_occupe, nom_activite
    INTO v_places_max, v_places_occupees, v_activite
    FROM Seance
    WHERE id = NEW.seance_id
    FOR UPDATE;

    IF v_activite IS NULL THEN
        SIGNAL SQLSTATE '45002'
            SET MESSAGE_TEXT = 'La seance selectionnee n''existe pas.';
    END IF;

    IF v_places_occupees >= v_places_max THEN
        SIGNAL SQLSTATE '45003'
            SET MESSAGE_TEXT = 'Il ne reste plus de places disponibles.';
    END IF;

    SELECT COUNT(*) INTO v_nombre
    FROM Inscription i
    INNER JOIN Seance s ON s.id = i.seance_id
    WHERE i.numero_adherent = NEW.numero_adherent
      AND s.nom_activite = v_activite;

    IF v_nombre > 0 THEN
        SIGNAL SQLSTATE '45004'
            SET MESSAGE_TEXT = 'L''adherent est deja inscrit a cette activite.';
    END IF;
END$$


-- 4. Augmentation du nombre de places occupées
-- après une inscription

DROP TRIGGER IF EXISTS trg_inscription_after_insert$$

CREATE TRIGGER trg_inscription_after_insert
AFTER INSERT ON Inscription
FOR EACH ROW
BEGIN
    UPDATE Seance
    SET nb_place_occupe = nb_place_occupe + 1
    WHERE id = NEW.seance_id;
END$$


-- 5. Libération d'une place après une annulation

DROP TRIGGER IF EXISTS trg_inscription_after_delete$$

CREATE TRIGGER trg_inscription_after_delete
AFTER DELETE ON Inscription
FOR EACH ROW
BEGIN
    UPDATE Seance
    SET nb_place_occupe = GREATEST(nb_place_occupe - 1, 0)
    WHERE id = OLD.seance_id;
END$$


-- 6. Vérification de la durée minimale d'une séance

DROP TRIGGER IF EXISTS trg_seance_duree_minutes$$

CREATE TRIGGER trg_seance_duree_minutes
BEFORE INSERT ON Seance
FOR EACH ROW
BEGIN
    IF NEW.duree_minutes IS NULL OR NEW.duree_minutes <= 0 THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'La duree de la seance doit etre positive.';
    END IF;
END$$


DELIMITER ;

-- Vérification des déclencheurs créés

SHOW TRIGGERS;
