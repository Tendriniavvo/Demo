CREATE TABLE ingredient (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    nom VARCHAR(255) NOT NULL,
    prix NUMERIC(10,2) NOT NULL,
    type VARCHAR(50) NOT NULL 
);

CREATE TABLE plat (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    nom VARCHAR(255) NOT NULL,
    prix NUMERIC(10,2) NOT NULL,
    info VARCHAR(255)
);

CREATE TABLE recette (
    id            UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    plat_id       UUID NOT NULL UNIQUE REFERENCES plat(id) ON DELETE CASCADE,
    ingredient_id UUID NOT NULL REFERENCES ingredient(id),
    instructions  VARCHAR(255)
);