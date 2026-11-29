CREATE TABLE IF NOT EXISTS equipe (
    nom VARCHAR(50) NOT NULL,
    ville VARCHAR(50) NOT NULL,
    logo VARCHAR(500) NOT NULL,
    PRIMARY KEY (nom)
);

INSERT INTO equipe (nom, ville, logo)
VALUES
('Lakers', 'Los Angeles', 'https://example.com/lakers.png'),
('Bulls', 'Chicago', 'https://example.com/bulls.png'),
('Celtics', 'Boston', 'https://example.com/celtics.png');