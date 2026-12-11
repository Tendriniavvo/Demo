CREATE TABLE ingredient (
    id            SERIAL PRIMARY KEY,
    nom           VARCHAR(255) NOT NULL,
    prix NUMERIC(10,2) NOT NULL,
    type          VARCHAR(50)  NOT NULL
);

CREATE TABLE plat (
    id         SERIAL PRIMARY KEY,
    nom        VARCHAR(255) NOT NULL,
    prix_vente NUMERIC(10,2) NOT NULL,
    categorie  VARCHAR(50)
);

CREATE TABLE recette (
    id           SERIAL PRIMARY KEY,
    plat_id      INT NOT NULL UNIQUE REFERENCES plat(id) ON DELETE CASCADE,
    instructions TEXT
);

CREATE TABLE recette_ingredient (
    recette_id    INT NOT NULL REFERENCES recette(id)    ON DELETE CASCADE,
    ingredient_id INT NOT NULL REFERENCES ingredient(id),
    quantite      NUMERIC(10,3) NOT NULL CHECK (quantite > 0),
    PRIMARY KEY (recette_id, ingredient_id)
);