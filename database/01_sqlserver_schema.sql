IF DB_ID('SisBecas_DB') IS NULL
    CREATE DATABASE SisBecas_DB;
GO

USE SisBecas_DB;
GO

IF OBJECT_ID('dbo.aspirantes', 'U') IS NOT NULL
    DROP TABLE dbo.aspirantes;
GO

IF OBJECT_ID('dbo.tipos_beca', 'U') IS NOT NULL
    DROP TABLE dbo.tipos_beca;
GO

CREATE TABLE dbo.tipos_beca (
    id_tipo       INT IDENTITY(1,1) NOT NULL,
    nombre        VARCHAR(60)  NOT NULL,
    monto_mensual DECIMAL(8,2) NOT NULL,
    cupo_anual    INT          NOT NULL,
    activo        BIT          NOT NULL CONSTRAINT DF_tipos_beca_activo DEFAULT (1),
    CONSTRAINT PK_tipos_beca PRIMARY KEY (id_tipo),
    CONSTRAINT UQ_tipos_beca_nombre UNIQUE (nombre)
);
GO

CREATE TABLE dbo.aspirantes (
    id_aspirante        INT IDENTITY(1,1) NOT NULL,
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
    fecha_registro      DATETIME     NOT NULL CONSTRAINT DF_aspirantes_fecha_registro DEFAULT (GETDATE()),
    CONSTRAINT PK_aspirantes PRIMARY KEY (id_aspirante),
    CONSTRAINT UQ_aspirantes_dui UNIQUE (dui),
    CONSTRAINT CK_aspirantes_sexo CHECK (sexo IN ('F', 'M')),
    CONSTRAINT FK_aspirantes_tipos_beca FOREIGN KEY (id_tipo) REFERENCES dbo.tipos_beca (id_tipo)
);
GO
