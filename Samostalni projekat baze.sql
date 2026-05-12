CREATE DATABASE SamostalniProjekat;
GO
USE SamostalniProjekat;
GO

CREATE TABLE gradovi (
    id INT PRIMARY KEY IDENTITY(1,1),
    naziv NVARCHAR(100) NOT NULL,
    poreska_stopa DECIMAL(5, 2)
);

CREATE TABLE vlasnik (
    id INT PRIMARY KEY IDENTITY(1,1),
    ime NVARCHAR(50) NOT NULL,
    prezime NVARCHAR(50) NOT NULL,
    email NVARCHAR(100) UNIQUE,
    lozinka NVARCHAR(255) NOT NULL
);

CREATE TABLE tip_imovine (
    id INT PRIMARY KEY IDENTITY(1,1),
    vrsta NVARCHAR(50) NOT NULL
);

CREATE TABLE zona_oporezivanja (
    id INT PRIMARY KEY IDENTITY(1,1),
    grad_id INT NOT NULL,
    broj_zone INT NOT NULL,
    cena_kvadrata DECIMAL(18, 2),
    CONSTRAINT FK_Zona_Grad FOREIGN KEY (grad_id) REFERENCES gradovi(id)
);

CREATE TABLE cene_kvadrata (
    id INT PRIMARY KEY IDENTITY(1,1),
    cena DECIMAL(18, 2) NOT NULL,
    zona_id INT NOT NULL,
    tip_id INT NOT NULL,
    CONSTRAINT FK_Cene_Zona FOREIGN KEY (zona_id) REFERENCES zona_oporezivanja(id),
    CONSTRAINT FK_Cene_Tip FOREIGN KEY (tip_id) REFERENCES tip_imovine(id)
);

CREATE TABLE imovina (
    id INT PRIMARY KEY IDENTITY(1,1),
    vlasnik_id INT NOT NULL,
    adresa NVARCHAR(255) NOT NULL,
    cena_id INT NOT NULL,
    povrsina DECIMAL(10, 2) NOT NULL,
    CONSTRAINT FK_Imovina_Vlasnik FOREIGN KEY (vlasnik_id) REFERENCES vlasnik(id),
    CONSTRAINT FK_Imovina_Cena FOREIGN KEY (cena_id) REFERENCES cene_kvadrata(id)
);