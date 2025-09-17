USE BarberiaDB;
GO
--CREATE PROCEDURES 
--LOGEAR USUARIO
ALTER PROCEDURE sp_LogearUsuario
    @Email NVARCHAR(50),
    @Password NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdBarbero
    FROM Barbero
    WHERE Email = @Email AND Password = @Password;
END

GO

--REGISTRAR NUEVO CLIENTE
CREATE PROCEDURE sp_NuevoClienteDuke
@NombreCliente NVARCHAR(50),
@Telefono NVARCHAR(50),
@FechaRegistro DATETIME
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

INSERT INTO Cliente(Nombre,Telefono,FechaRegistro)
VALUES(@NombreCliente,@Telefono,@FechaRegistro);

COMMIT TRANSACTION
END TRY
BEGIN CATCH

IF @@TRANCOUNT>0
ROLLBACK TRANSACTION
THROW;

END CATCH
END

GO

--EDITAR CLIENTES
CREATE PROCEDURE sp_EditarClienteDuke
@N_Cliente INT,
@NombreCliente NVARCHAR(50)=NULL,
@Telefono NVARCHAR(50)=NULL,
@FechaRegistro DATETIME=NULL
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION
UPDATE Cliente SET Nombre=ISNULL(@NombreCliente,Nombre),Telefono=ISNULL(@Telefono,Telefono),FechaRegistro=ISNULL(@FechaRegistro,FechaRegistro) WHERE idCliente=@N_Cliente;
COMMIT TRANSACTION
END TRY
BEGIN CATCH

IF @@TRANCOUNT>0
ROLLBACK TRANSACTION
THROW;

END CATCH
END

GO

--BAJA LOGICA CLIENTES 
ALTER PROCEDURE sp_EliminarClienteDuke
    @N_Cliente INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;
        UPDATE Cliente
        SET Activo=0
        WHERE idCliente = @N_Cliente;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END

GO

--AGREGAR BARBERO
CREATE PROCEDURE sp_NuevoBarbero
@Nombre NVARCHAR(50),
@Email NVARCHAR(50),
@Password NVARCHAR(50),
@Estado BIT
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF EXISTS(SELECT 1 FROM Barbero WHERE Email=@Email)
THROW 500001,'Error el email ya se encuentra registrado en la base de datos',1;

INSERT INTO Barbero(Nombre,Email,Password,Activo)
VALUES(@Nombre,@Email,@Password,@Estado);

COMMIT TRANSACTION
END TRY
BEGIN CATCH

  IF @@TRANCOUNT > 0
  ROLLBACK TRANSACTION;
  THROW;

END CATCH
END

GO

--INABILITAR BARBERO
ALTER PROCEDURE sp_InabilitarBarbero
@IdBarbero INT,
@Estado BIT
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF NOT EXISTS(SELECT 1 FROM Barbero WHERE idBarbero=@IdBarbero)
THROW 500001,'Error no se encontro al usuario en la base de datos',1;

UPDATE Barbero SET Activo=@Estado WHERE idBarbero=@IdBarbero;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

  IF @@TRANCOUNT > 0
  ROLLBACK TRANSACTION;
  THROW;

END CATCH
END

GO

--EDITAR BARBERO
CREATE PROCEDURE sp_EditarBarbero
@IdBarbero INT,
@Nombre NVARCHAR(50)=NULL,
@Correo NVARCHAR(50)=NULL,
@Password NVARCHAR(50)=NULL,
@Estado BIT
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF NOT EXISTS(SELECT 1 FROM Barbero WHERE idBarbero=@IdBarbero)
THROW 50001,'Error en la base de datos barbero no encontrado',1;

UPDATE Barbero SET Nombre=ISNULL(@Nombre,Nombre),Email=ISNULL(@Correo,Email),@Password=ISNULL(@Password,Password),Activo=@Estado Where idBarbero=@IdBarbero;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

  IF @@TRANCOUNT > 0
  ROLLBACK TRANSACTION;
  THROW;

END CATCH
END

GO

--CREAR NUEVO INSUMO
CREATE PROCEDURE sp_NuevoInsumoDuke
@Nombre NVARCHAR(50),
@Precio DECIMAL,
@Marca NVARCHAR(50),
@Stock INT,
@FechaIngreso DATE
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

INSERT INTO Insumo(NombreInsumo,Precio,Marca,Stock,FechaIngreso)
VALUES(@Nombre,@Precio,@Marca,@Stock,@FechaIngreso);

COMMIT TRANSACTION
END TRY
BEGIN CATCH

  IF @@TRANCOUNT > 0
  ROLLBACK TRANSACTION;
  THROW;

END CATCH
END

GO
--EDITAR INSUMO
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

--NUEVO SERVICIO
ALTER PROCEDURE sp_NuevoServicio
@NombreServicio NVARCHAR(50),
@PrecioServicio DECIMAL(10,2) 
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

INSERT INTO TipoCorte(NombreCorte,PrecioCorte)
VALUES(@NombreServicio,@PrecioServicio);

COMMIT TRANSACTION
END TRY
BEGIN CATCH

  IF @@TRANCOUNT > 0
  ROLLBACK TRANSACTION;
  THROW;

END CATCH
END

GO

--EDITAR SERVICIO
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

--DAR DE BAJA SERVICIO
ALTER PROCEDURE sp_EliminarServicio
@idServicio INT
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

UPDATE TipoCorte SET Activo=0 WHERE idTipoCorte=@idServicio;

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

ALTER PROCEDURE sp_EliminarTurno
@idTurno INT
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF NOT EXISTS(SELECT 1 FROM Turno WHERE idTurno=@IdTurno)
THROW 500001,'Error el turno no fue encontrado',1;

UPDATE Turno SET Activo=0 WHERE idTurno=@idTurno;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

  IF @@TRANCOUNT > 0
  ROLLBACK TRANSACTION;
  THROW;

END CATCH
END

GO

ALTER PROCEDURE sp_EditarTurno
@IdTurno INT,
@IdBarbero INT,
@IdTipoCorte INT,
@IdCliente INT,
@Estado BIT,
@FechaHora DATETIME,
@PrecioServicio DECIMAL
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF EXISTS( SELECT 1 FROM Turno WHERE idBarbero = @idBarbero  AND CONVERT(DATETIME, CONVERT(VARCHAR(16), FechaHora, 120)) = CONVERT(DATETIME, CONVERT(VARCHAR(16), @FechaHora, 120)))
   THROW 500000, 'Error, el barbero ya tiene un turno en ese horario', 1;


UPDATE Turno SET idBarbero=@IdBarbero,idTipoCorte=@IdTipoCorte,idCliente=@IdCliente,Activo=@Estado,FechaHora=@FechaHora,PrecioFinal=@PrecioServicio WHERE idTurno=@IdTurno;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

  IF @@TRANCOUNT > 0
  ROLLBACK TRANSACTION;
  THROW;

END CATCH
END

GO

CREATE PROCEDURE sp_NewPagoBarber
@idTurno INT,
@FechaPago DATETIME,
@MetodoPago NVARCHAR(50)
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF NOT EXISTS(SELECT 1 FROM Turno WHERE idTurno=@IdTurno)
THROW 500001,'Error el turno no fue encontrado',1;

INSERT INTO Pago(idTurno,FechaPago,MetodoPago)
VALUES(@idTurno,@FechaPago,@MetodoPago);

COMMIT TRANSACTION
END TRY
BEGIN CATCH

  IF @@TRANCOUNT > 0
  ROLLBACK TRANSACTION;
  THROW;

END CATCH
END

GO

ALTER PROCEDURE sp_IngresoSemanales
    @FechaReferenciaSemana DATE
AS
BEGIN
    BEGIN TRY
        -- Configurar lunes como primer día de la semana
        SET DATEFIRST 1;

        -- Calcular inicio y fin de la semana
        DECLARE @InicioSemana DATE;
        DECLARE @FinDeLaSemana DATE;

        SET @InicioSemana = DATEADD(DAY, 1 - DATEPART(WEEKDAY, @FechaReferenciaSemana), @FechaReferenciaSemana);
        SET @FinDeLaSemana = DATEADD(DAY, 6, @InicioSemana);

        -- Seleccionar registros de la semana
        SELECT *
        FROM Vw_SelectSemanal
        WHERE FechaServicio BETWEEN @InicioSemana AND @FinDeLaSemana
        ORDER BY Acumulado ;

    END TRY
    BEGIN CATCH
        PRINT 'Error en el procedimiento almacenado: ' + ERROR_MESSAGE();
    END CATCH
END;

GO


GO

ALTER PROCEDURE sp_FiltrarDiaBarberia
 @FechaReferenciaDia DATE
AS
BEGIN
    BEGIN TRY
        SELECT *
        FROM Vw_SelectSemanal R
        WHERE CAST(R.FechaServicio AS DATE) = @FechaReferenciaDia;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END

GO


ALTER PROCEDURE sp_FiltrarDesdeHasta
 @FechaReferenciaDia DATE,
 @FechaReferenciaFin DATE
AS
BEGIN
    BEGIN TRY
        SELECT *
        FROM Vw_SelectSemanal R
        WHERE R.FechaServicio BETWEEN @FechaReferenciaDia AND @FechaReferenciaFin;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END

GO

CREATE PROCEDURE sp_IngresoClienteSemanal
@FechaReferenciaSemana DATE
AS
BEGIN
BEGIN TRY
     SET DATEFIRST 1;  -- lunes primer día de la semana 
     DECLARE @InicioSemana DATE;
     SET @InicioSemana = DATEADD(DAY, 1 - DATEPART(WEEKDAY, @FechaReferenciaSemana), @FechaReferenciaSemana);

     DECLARE @FinDeLaSemana DATE;
    SET @FinDeLaSemana = DATEADD(DAY, 7 - DATEPART(WEEKDAY, @FechaReferenciaSemana), @FechaReferenciaSemana);

SELECT *
FROM Vw_SelectCliente R
WHERE R.FechaTurno BETWEEN @InicioSemana AND @FinDeLaSemana;

END TRY
BEGIN CATCH

  IF @@TRANCOUNT > 0
  ROLLBACK TRANSACTION;
  THROW;

END CATCH
END

GO

CREATE OR ALTER PROCEDURE sp_ReporteMensualClientes
    @FechaReferenciaSemana DATE
AS
BEGIN
    BEGIN TRY
        DECLARE @InicioMes DATE = DATEFROMPARTS(YEAR(@FechaReferenciaSemana), MONTH(@FechaReferenciaSemana), 1);
        DECLARE @FinMes DATE = EOMONTH(@FechaReferenciaSemana);

        SELECT * FROM Vw_SelectCliente R WHERE R.FechaTurno BETWEEN @InicioMes AND @FinMes;
    END TRY
    BEGIN CATCH
        PRINT 'Error en el procedimiento almacenado: ' + ERROR_MESSAGE();
    END CATCH
END;

GO


CREATE OR ALTER PROCEDURE sp_ReporteClienteFiltro
    @ClienteFiltrado NVARCHAR(50)
AS
BEGIN
    BEGIN TRY
        SELECT * FROM Vw_SelectCliente R WHERE R.Cliente=@ClienteFiltrado;
    END TRY
    BEGIN CATCH
        PRINT 'Error en el procedimiento almacenado: ' + ERROR_MESSAGE();
    END CATCH
END;

GO

CREATE PROCEDURE sp_EgresoSemanal
@FechaReferenciaSemana DATE
AS
BEGIN
BEGIN TRY
     SET DATEFIRST 1;  -- lunes primer día de la semana 
     DECLARE @InicioSemana DATE;
     SET @InicioSemana = DATEADD(DAY, 1 - DATEPART(WEEKDAY, @FechaReferenciaSemana), @FechaReferenciaSemana);

     DECLARE @FinDeLaSemana DATE;
    SET @FinDeLaSemana = DATEADD(DAY, 7 - DATEPART(WEEKDAY, @FechaReferenciaSemana), @FechaReferenciaSemana);

SELECT *
FROM Vw_Egresos R
WHERE R.FechaTurno BETWEEN @InicioSemana AND @FinDeLaSemana;

END TRY
BEGIN CATCH

  IF @@TRANCOUNT > 0
  ROLLBACK TRANSACTION;
  THROW;

END CATCH
END

GO

CREATE OR ALTER PROCEDURE sp_EgresosMensuales
    @FechaReferenciaSemana DATE
AS
BEGIN
    BEGIN TRY
        DECLARE @InicioMes DATE = DATEFROMPARTS(YEAR(@FechaReferenciaSemana), MONTH(@FechaReferenciaSemana), 1);
        DECLARE @FinMes DATE = EOMONTH(@FechaReferenciaSemana);

        SELECT * FROM Vw_Egresos R WHERE R.FechaTurno BETWEEN @InicioMes AND @FinMes;
    END TRY
    BEGIN CATCH
        PRINT 'Error en el procedimiento almacenado: ' + ERROR_MESSAGE();
    END CATCH
END;

GO

CREATE OR ALTER PROCEDURE sp_EgresosAnuales
    @FechaReferencia DATE
AS
BEGIN
    BEGIN TRY
        DECLARE @InicioAnio DATE = DATEFROMPARTS(YEAR(@FechaReferencia), 1, 1);
        DECLARE @FinAnio DATE = DATEFROMPARTS(YEAR(@FechaReferencia), 12, 31);

        SELECT * 
        FROM Vw_Egresos R
        WHERE R.FechaTurno BETWEEN @InicioAnio AND @FinAnio;
    END TRY
    BEGIN CATCH
        PRINT 'Error en el procedimiento almacenado: ' + ERROR_MESSAGE();
    END CATCH
END;

GO

CREATE PROCEDURE sp_FiltrarDiaEgreso
 @FechaReferenciaDia DATE
AS
BEGIN
    BEGIN TRY
        SELECT *
        FROM Vw_Egresos R
        WHERE CAST(R.FechaTurno AS DATE) = @FechaReferenciaDia;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END

GO

CREATE PROCEDURE sp_FiltrarDesdeHastaEgreso
 @FechaReferenciaDia DATE,
 @FechaReferenciaFin DATE
AS
BEGIN
    BEGIN TRY
        SELECT *
        FROM Vw_Egresos R
        WHERE R.FechaTurno BETWEEN @FechaReferenciaDia AND @FechaReferenciaFin;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END

GO

CREATE PROCEDURE sp_IngresoMetodoSemanal
@FechaReferenciaSemana DATE
AS
BEGIN
BEGIN TRY
    SET DATEFIRST 1;  
    
    DECLARE @InicioSemana DATE;
    SET @InicioSemana = DATEADD(DAY, 1 - DATEPART(WEEKDAY, @FechaReferenciaSemana), @FechaReferenciaSemana);

    DECLARE @FinDeLaSemana DATE;
    SET @FinDeLaSemana = DATEADD(DAY, 7 - DATEPART(WEEKDAY, @FechaReferenciaSemana), @FechaReferenciaSemana);

    SELECT 
        P.MetodoPago AS Metodo,
        SUM(T.PrecioFinal) AS Total
    FROM Pago AS P
    INNER JOIN Turno AS T ON T.idTurno = P.idTurno
    WHERE T.FechaHora BETWEEN @InicioSemana AND @FinDeLaSemana
    GROUP BY P.MetodoPago;

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH
END

GO


CREATE PROCEDURE sp_IngresoMetodoMensual
    @FechaReferenciaMes DATE
AS
BEGIN
    BEGIN TRY
        -- Calcular primer y último día del mes
        DECLARE @InicioMes DATE = DATEFROMPARTS(YEAR(@FechaReferenciaMes), MONTH(@FechaReferenciaMes), 1);
        DECLARE @FinMes DATE = EOMONTH(@FechaReferenciaMes);

        -- Seleccionar totales por método de pago del mes
        SELECT 
            P.MetodoPago AS Metodo,
            SUM(T.PrecioFinal) AS Total
        FROM Pago AS P
        INNER JOIN Turno AS T ON T.idTurno = P.idTurno
        WHERE T.FechaHora BETWEEN @InicioMes AND @FinMes
        GROUP BY P.MetodoPago
        ORDER BY Metodo;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;

GO

ALTER PROCEDURE sp_BarberoSemanal
    @FechaReferenciaSemana DATE
AS
BEGIN
    BEGIN TRY
        -- Configurar lunes como primer día de la semana
        SET DATEFIRST 1;  

        -- Calcular inicio (lunes) y fin (domingo) de la semana
        DECLARE @InicioSemana DATE = DATEADD(DAY, 1 - DATEPART(WEEKDAY, @FechaReferenciaSemana), @FechaReferenciaSemana);
        DECLARE @FinSemana DATE   = DATEADD(DAY, 6, @InicioSemana);

        -- Seleccionar totales por barbero en la semana
        SELECT
            B.Nombre AS Barbero,
            SUM(T.PrecioFinal) AS Acumulado
        FROM Barbero AS B
        INNER JOIN Turno AS T ON B.idBarbero = T.idBarbero
        WHERE T.FechaHora BETWEEN @InicioSemana AND @FinSemana
        GROUP BY B.Nombre
        ORDER BY Barbero;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;


GO

CREATE PROCEDURE sp_IngresoBarberoMensual
    @FechaReferenciaMes DATE
AS
BEGIN
    BEGIN TRY
        -- Calcular primer y último día del mes
        DECLARE @InicioMes DATE = DATEFROMPARTS(YEAR(@FechaReferenciaMes), MONTH(@FechaReferenciaMes), 1);
        DECLARE @FinMes DATE = EOMONTH(@FechaReferenciaMes);

        -- Seleccionar totales por método de pago del mes
      SELECT
      B.Nombre AS Barbero,
      SUM(T.PrecioFinal) AS Acumulado
      FROM Barbero AS B
      INNER JOIN Turno AS T ON B.idBarbero=T.idBarbero
      GROUP BY B.Nombre
      ORDER BY Barbero;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;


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
