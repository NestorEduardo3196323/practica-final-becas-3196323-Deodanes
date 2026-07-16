CREATE DATABASE IF NOT EXISTS becas_joven_lourdes
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE becas_joven_lourdes;

DROP TABLE IF EXISTS aspirantes;
DROP TABLE IF EXISTS tipos_beca;

CREATE TABLE tipos_beca (
    id_tipo       INT AUTO_INCREMENT,
    nombre        VARCHAR(60)  NOT NULL,
    monto_mensual DECIMAL(8,2) NOT NULL,
    cupo_anual    INT          NOT NULL,
    activo        TINYINT(1)   NOT NULL DEFAULT 1,
    PRIMARY KEY (id_tipo),
    UNIQUE KEY uq_tipos_beca_nombre (nombre)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE aspirantes (
    id_aspirante        INT AUTO_INCREMENT,
    dui                 VARCHAR(10)  NOT NULL,
    nombres             VARCHAR(60)  NOT NULL,
    apellidos           VARCHAR(60)  NOT NULL,
    fecha_nacimiento    DATE         NOT NULL,
    sexo                CHAR(1)      NOT NULL,
    telefono            VARCHAR(9)   NOT NULL,
    correo              VARCHAR(80)  NULL,
    institucion_estudio VARCHAR(100) NOT NULL,
    promedio            DECIMAL(4,2) NOT NULL,
    ingreso_familiar    DECIMAL(8,2) NOT NULL,
    id_tipo             INT          NOT NULL,
    fecha_registro      DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id_aspirante),
    UNIQUE KEY uq_aspirantes_dui (dui),
    CONSTRAINT ck_aspirantes_sexo CHECK (sexo IN ('F', 'M')),
    CONSTRAINT fk_aspirantes_tipos_beca FOREIGN KEY (id_tipo) REFERENCES tipos_beca (id_tipo)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
