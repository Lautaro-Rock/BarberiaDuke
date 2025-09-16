USE BarberiaDB;
GO
ALTER VIEW Vw_ListarClientesDuke AS
SELECT
C.idCliente AS N_Cliente,
C.Nombre AS Cliente,
C.Telefono AS Telefono,
C.FechaRegistro AS Registro
FROM Cliente AS C 
WHERE Activo=1;

GO

SELECT * FROM Vw_ListarClientesDuke;

GO

ALTER VIEW Vw_ListarBarberos AS
SELECT 
B.idBarbero,
B.Nombre,
B.Email,
B.Password,
B.Activo
FROM Barbero AS B;

GO

SELECT * FROM Vw_ListarBarberos;

GO

ALTER VIEW Vw_ListarInsumos AS
SELECT
I.idInsumo,
I.NombreInsumo,
I.Marca,
I.Precio,
I.FechaIngreso,
I.Stock
FROM Insumo AS I
WHERE I.Activo=1;

GO

SELECT * FROM Vw_ListarInsumos;

GO

ALTER VIEW Vw_ListarServicios AS
SELECT
TC.idTipoCorte AS N_Servicio,
TC.NombreCorte AS Servicio,
TC.PrecioCorte AS Precio
FROM TipoCorte AS TC
WHERE Activo=1;

GO

SELECT * FROM Vw_ListarServicios;

GO

ALTER VIEW Vw_ListarTurnos AS
SELECT DISTINCT
T.idTurno AS N_Corte,
B.Nombre AS Barbero,
C.Nombre,
T.FechaHora,
T.PrecioFinal,
T.Activo AS Estado
FROM Turno AS T 
INNER JOIN Barbero AS B ON T.idBarbero=B.idBarbero
INNER JOIN TipoCorte AS TC ON T.idTipoCorte=T.idTipoCorte
INNER JOIN Cliente AS C ON T.idCliente=C.idCliente
WHERE T.Activo=1;

GO

SELECT * FROM Vw_ListarTurnos;

GO

ALTER VIEW Vw_SelectSemanal AS
SELECT 
    B.Nombre AS Barbero,
    C.Nombre AS Cliente,
    AC.NombreCorte AS Servicio,
    AC.PrecioCorte AS Precio,
    CAST(T.FechaHora AS DATE) AS FechaServicio, -- <- solo fecha
    P.MetodoPago AS MetodoPago,
    SUM(AC.PrecioCorte) OVER(ORDER BY T.idTurno ASC) AS Acumulado
FROM Pago AS P
INNER JOIN Turno AS T ON P.idTurno=T.idTurno
INNER JOIN Barbero AS B ON T.idBarbero=B.idBarbero
INNER JOIN Cliente AS C ON T.idCliente=C.idCliente
INNER JOIN TipoCorte AS AC ON T.idTipoCorte=AC.idTipoCorte
WHERE T.Activo=0;


GO

SELECT * FROM Vw_SelectSemanal;

GO

ALTER VIEW Vw_SelectCliente AS
SELECT
T.idTurno AS N_Turno,
C.Nombre AS Cliente,
CAST(T.FechaHora AS DATE) AS FechaTurno
FROM Cliente AS C
INNER JOIN Turno AS T ON C.idCliente=T.idCliente
WHERE T.Activo=0;

GO

SELECT * FROM Vw_SelectCliente; 

GO

ALTER VIEW Vw_Egresos AS
SELECT
I.NombreInsumo AS Insumo,
I.Marca AS Marca,
CAST(I.FechaIngreso AS DATE) AS FechaTurno,
I.Precio,
SUM(I.Precio)OVER(ORDER BY I.IdInsumo DESC) AS Acumulado
FROM Insumo AS I;

GO

SELECT * FROM Vw_Egresos;

GO

CREATE VIEW Vw_IngresosMetodoEfectivo AS
SELECT
P.MetodoPago AS Metodo,
T.PrecioFinal AS Precio,
SUM(T.PrecioFinal)OVER(ORDER BY T.idTurno DESC) AS Acumulado
FROM Pago AS P
INNER JOIN Turno AS T ON T.idTurno=P.idTurno
WHERE P.MetodoPago='Efectivo';

GO

CREATE VIEW Vw_IngresosMetodoMercado AS
SELECT
P.MetodoPago AS Metodo,
T.PrecioFinal AS Precio,
SUM(T.PrecioFinal)OVER(ORDER BY T.idTurno DESC) AS Acumulado
FROM Pago AS P
INNER JOIN Turno AS T ON T.idTurno=P.idTurno
WHERE P.MetodoPago='Mercado Pago';

GO

CREATE VIEW Vw_IngresosMetodOtro AS
SELECT
P.MetodoPago AS Metodo,
T.PrecioFinal AS Precio,
SUM(T.PrecioFinal)OVER(ORDER BY T.idTurno DESC) AS Acumulado
FROM Pago AS P
INNER JOIN Turno AS T ON T.idTurno=P.idTurno
WHERE P.MetodoPago='Otro';

GO

ALTER VIEW Vw_IngresosPorMetodo AS
SELECT
    P.MetodoPago AS Metodo,
    SUM(T.PrecioFinal) AS Total
FROM Pago AS P
INNER JOIN Turno AS T ON T.idTurno = P.idTurno
GROUP BY P.MetodoPago;


GO

SELECT * FROM Vw_IngresosPorMetodo;

GO


