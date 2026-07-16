USE SisBecas_DB;
GO

INSERT INTO dbo.tipos_beca (nombre, monto_mensual, cupo_anual, activo) VALUES
    (N'Técnica',        50.00,  30, 1),
    (N'Universitaria', 100.00,  20, 1),
    (N'Complementaria', 30.00,  50, 1),
    (N'Excelencia',    150.00,  10, 1);
GO
