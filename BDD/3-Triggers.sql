/*
Sujet: Project final (Gestion des activites d'un centre de loisirs)
Fichier: 3-Triggers.sql
Date: 11-28-2026
Étudiantes : Laura Caleno Et Daphnée Lebel
 */

-- 1. generation automatique du numéro et l'âge
DELIMITER $$
CREATE TRIGGER trg_adherent_before_insert
    BEFORE INSERT
    ON Adherent
    FOR EACH ROW
BEGIN
    DECLARE v_numero VARCHAR(20);
    DECLARE v_existe INT DEFAULT 1;

    -- Verifier que l'adherent a au moins 18 ans
    SET NEW.age = TIMESTAMPDIFF(YEAR, NEW.date_naissance, CURDATE());

    IF NEW.age < 18 THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'L adherent doit avoir au moins 18 ans.';
    END IF;

    -- Generer un numero unique
    WHILE v_existe > 0
        DO

            SET v_numero = CONCAT(
                    UPPER(LEFT(NEW.prenom, 1)),
                    UPPER(LEFT(NEW.nom, 1)),
                    '-',
                    YEAR(NEW.date_naissance),
                    '-',
                    LPAD(FLOOR(100 + RAND() * 900), 3, '0')
                           );

            SELECT COUNT(*)
            INTO v_existe
            FROM Adherent
            WHERE numero_identification = v_numero;

        END WHILE;

    SET NEW.numero_identification = v_numero;

END$$

-- 2. Recalcul de l'âge lors d'une modification

CREATE TRIGGER trg_adherent_before_update
    BEFORE UPDATE
    ON Adherent
    FOR EACH ROW
BEGIN

    SET NEW.age = TIMESTAMPDIFF(
            YEAR,
            NEW.date_naissance,
            CURDATE()
                  );

    IF NEW.age < 18 THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Un adherent doit avoir au moins 18 ans.';
    END IF;

END$$

-- 3. Verification des inscriptions

CREATE TRIGGER trg_inscription_before_insert
    BEFORE INSERT
    ON Inscription
    FOR EACH ROW
BEGIN
    DECLARE v_places INT;
    DECLARE v_activite INT;
    DECLARE v_nombre INT DEFAULT 0;

    -- Recuperer les places et l'activite de la seance
    SELECT places_disponibles, id_activite
    INTO v_places, v_activite
    FROM Seance
    WHERE id_seance = NEW.id_seance;

    -- Verifier que la seance existe
    IF v_activite IS NULL THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'La seance selectionnee nexiste pas.';
    END IF;

    -- Verifier les places disponibles
    IF v_places <= 0 THEN
        SIGNAL SQLSTATE '45001'
            SET MESSAGE_TEXT = 'Il ne reste plus de places disponibles.';
    END IF;

    -- Verifier si l'adherent participe deja a cette activite
    SELECT COUNT(*)
    INTO v_nombre
    FROM Inscription i
             INNER JOIN Seance s
                        ON i.id_seance = s.id_seance
    WHERE i.numero_identification = NEW.numero_identification
      AND s.id_activite = v_activite;

    IF v_nombre > 0 THEN
        SIGNAL SQLSTATE '45002'
            SET MESSAGE_TEXT = 'L adherent est deja inscrit a cette activite.';
    END IF;

END$$

-- 4. Disminution des places après une inscription

CREATE TRIGGER trg_inscription_after_insert
    AFTER INSERT
    ON Inscription
    FOR EACH ROW
BEGIN

    UPDATE Seance
    SET places_disponibles = places_disponibles - 1
    WHERE id_seance = NEW.id_seance;

END$$


-- 5. Liberation d'une place après une annulation

CREATE TRIGGER trg_inscription_after_delete
    AFTER DELETE
    ON Inscription
    FOR EACH ROW
BEGIN

    UPDATE Seance
    SET places_disponibles =
            LEAST(places_disponibles + 1, places_max)
    WHERE id_seance = OLD.id_seance;

END$$


DELIMITER ;

SHOW TRIGGERS;
