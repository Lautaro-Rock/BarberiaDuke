
--EDITAR INSUMO
USE BarberiaDB;

GO

ALTER PROCEDURE sp_EditarInsumo
@IdInsumo INT,
@NombreInsumo NVARCHAR(50)=NULL,
@MarcaInsumo NVARCHAR(50)=NULL,
@Precio DECIMAL=0,
@Stock INT=0,
@FechaIngreso DATE
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF NOT EXISTS(SELECT 1 FROM Insumo WHERE idInsumo=@IdInsumo)
THROW 50001,'Error en la base de datos insumo no encontrado',1;

UPDATE Insumo
SET NombreInsumo = ISNULL(@NombreInsumo,NombreInsumo),Marca= ISNULL(@MarcaInsumo,Marca), Precio= CASE WHEN @Precio = 0 THEN Precio ELSE @Precio END, Stock = CASE WHEN @Stock = 0 THEN Stock ELSE @Stock END,FechaIngreso= @FechaIngreso WHERE idInsumo = @IdInsumo;
COMMIT TRANSACTION
END TRY
BEGIN CATCH

  IF @@TRANCOUNT > 0
  ROLLBACK TRANSACTION;
  THROW;

END CATCH
END

GO

ALTER PROCEDURE FiltrarClientesOrdenado
AS
BEGIN
    BEGIN TRY

SELECT
C.idCliente AS N_Cliente,
C.Nombre AS Cliente,
C.Telefono AS Telefono,
C.FechaRegistro AS Registro
FROM Cliente AS C 
WHERE Activo=1 ORDER BY idCliente ASC;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;

GO

ALTER PROCEDURE sp_EditarServicio
@IdTipoCorte INT,
@NombreServicio NVARCHAR(50)=NULL,
@PrecioServicio DECIMAL(10,2) = 0
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

UPDATE TipoCorte SET NombreCorte=ISNULL(@NombreServicio,NombreCorte),PrecioCorte=CASE WHEN @PrecioServicio=0 THEN PrecioCorte ELSE @PrecioServicio END WHERE idTipoCorte=@IdTipoCorte;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

  IF @@TRANCOUNT > 0
  ROLLBACK TRANSACTION;
  THROW;

END CATCH
END

GO


ALTER PROCEDURE sp_NewTurno
@idBarbero INT,
@idTipoCorte INT,
@idCliente INT,
@Estado BIT,
@FechaEstado DATETIME,
@PrecioFinal DECIMAL
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF EXISTS( SELECT 1 FROM Turno WHERE idBarbero = @idBarbero  AND CONVERT(DATETIME, CONVERT(VARCHAR(16), FechaHora, 120)) = CONVERT(DATETIME, CONVERT(VARCHAR(16), @FechaEstado, 120)))
   THROW 500000, 'Error, el barbero ya tiene un turno en ese horario', 1;

IF NOT EXISTS(SELECT 1 FROM Barbero WHERE idBarbero=@idBarbero)
THROW 500001,'Error barbero no encontrado en la base de datos',1;

IF NOT EXISTS(SELECT 1 FROM TipoCorte WHERE idTipoCorte=@idTipoCorte)
THROW 500002,'Error tipo corte no encontrado en la base de datos',1;

DECLARE @InsumoUsado INT = 1;
DECLARE @InsumoUsadoGuantes INT = 2;

IF EXISTS (SELECT 1 FROM TipoCorte WHERE (NombreCorte LIKE '%Corte%' OR NombreCorte LIKE '%corte%') AND idTipoCorte = @idTipoCorte)
BEGIN
UPDATE Insumo SET Stock = Stock - @InsumoUsado WHERE IdInsumo = ( SELECT TOP 1 IdInsumo  FROM Insumo WHERE NombreInsumo COLLATE Latin1_General_CI_AI LIKE '%navaja%' OR NombreInsumo COLLATE Latin1_General_CI_AI LIKE '%navajas%' AND Activo=1 ORDER BY FechaIngreso ASC);
UPDATE Insumo SET Stock = Stock - @InsumoUsadoGuantes WHERE IdInsumo = (SELECT TOP 1 IdInsumo   FROM Insumo  WHERE NombreInsumo COLLATE Latin1_General_CI_AI LIKE '%guant%' AND Activo=1 ORDER BY FechaIngreso ASC);
UPDATE Insumo SET Stock = Stock - @InsumoUsado WHERE IdInsumo = ( SELECT TOP 1 IdInsumo  FROM Insumo WHERE NombreInsumo COLLATE Latin1_General_CI_AI LIKE '%cuello%' OR NombreInsumo COLLATE Latin1_General_CI_AI LIKE '%cuellos%' AND Activo=1 ORDER BY FechaIngreso ASC);
END

IF NOT EXISTS(SELECT 1 FROM Cliente WHERE idCliente=@idCliente)
THROW 500003,'Error cliente no encontrado en la base de datos',1; 

INSERT INTO Turno(idBarbero,idTipoCorte,idCliente,Activo,FechaHora,PrecioFinal)
VALUES(@idBarbero,@idTipoCorte,@idCliente,@Estado,@FechaEstado,@PrecioFinal);

COMMIT TRANSACTION
END TRY
BEGIN CATCH

  IF @@TRANCOUNT > 0
  ROLLBACK TRANSACTION;
  THROW;

END CATCH
END

GO

CREATE TRIGGER tgr_InabilitarProducto
ON Turno
AFTER INSERT
AS
BEGIN
BEGIN TRY

BEGIN TRANSACTION

UPDATE Insumo SET Activo=0 WHERE Stock<=0;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

IF @@TRANCOUNT>0
ROLLBACK TRANSACTION
THROW;

END CATCH
END
