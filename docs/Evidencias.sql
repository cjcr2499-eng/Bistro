USE BistroDB;
GO
-- Seguridad: tamaños, sin mostrar hashes ni salts.
SELECT NombreUsuario,DATALENGTH(PasswordHash) AS BytesHash,DATALENGTH(PasswordSalt) AS BytesSalt,PasswordIteraciones,Activo FROM Usuarios;
SELECT COUNT(*) AS GruposSaltDuplicado FROM (SELECT PasswordSalt FROM Usuarios GROUP BY PasswordSalt HAVING COUNT(*)>1) D;
SELECT U.NombreUsuario,R.Nombre AS Rol FROM Usuarios U JOIN UsuarioRoles UR ON U.Id=UR.UsuarioId JOIN Roles R ON R.Id=UR.RolId;
-- Catálogo y mesas.
SELECT P.Id,P.Nombre,C.Nombre AS Categoria,P.Precio,P.Activo FROM Productos P JOIN Categorias C ON C.Id=P.CategoriaId;
SELECT M.Numero,M.Capacidad,CASE WHEN M.Activa=0 THEN 'Inactiva' WHEN EXISTS(SELECT 1 FROM Pedidos P WHERE P.MesaId=M.Id AND P.Estado IN ('Abierto','Preparando','Listo','Entregado')) THEN 'Ocupada' WHEN EXISTS(SELECT 1 FROM Reservas R WHERE R.MesaId=M.Id AND R.Estado IN ('Pendiente','Confirmada') AND R.Inicio<=SYSUTCDATETIME() AND R.Fin>SYSUTCDATETIME()) THEN 'Reservada' ELSE 'Disponible' END AS Estado FROM Mesas M;
-- Reservas y pedidos.
SELECT R.Id,C.Nombre,M.Numero,DATEADD(HOUR,-6,R.Inicio) AS InicioLocal,DATEADD(HOUR,-6,R.Fin) AS FinLocal,R.Personas,R.Estado FROM Reservas R JOIN Clientes C ON C.Id=R.ClienteId JOIN Mesas M ON M.Id=R.MesaId;
SELECT P.Id,M.Numero,P.Estado,COALESCE(SUM(D.Cantidad*D.PrecioUnitario),0) AS Total FROM Pedidos P JOIN Mesas M ON M.Id=P.MesaId LEFT JOIN DetallesPedido D ON D.PedidoId=P.Id GROUP BY P.Id,M.Numero,P.Estado;
SELECT P.Id AS Comanda,PR.Nombre,D.Cantidad,D.Observaciones,P.Estado FROM Pedidos P JOIN DetallesPedido D ON D.PedidoId=P.Id JOIN Productos PR ON PR.Id=D.ProductoId WHERE P.Estado IN ('Preparando','Listo');
-- Pagos y reportes.
SELECT Metodo,COUNT(*) AS Cobros,SUM(Monto) AS Total FROM Pagos GROUP BY Metodo;
SELECT CAST(DATEADD(HOUR,-6,Fecha) AS date) AS Fecha,COUNT(*) AS Cobros,SUM(Monto) AS Ingresos,AVG(Monto) AS TicketPromedio FROM Pagos GROUP BY CAST(DATEADD(HOUR,-6,Fecha) AS date);
-- Integridad: las consultas siguientes deben devolver cero filas.
SELECT MesaId,COUNT(*) AS PedidosActivos FROM Pedidos WHERE Estado IN ('Abierto','Preparando','Listo','Entregado') GROUP BY MesaId HAVING COUNT(*)>1;
SELECT A.Id AS Reserva1,B.Id AS Reserva2,A.MesaId FROM Reservas A JOIN Reservas B ON A.MesaId=B.MesaId AND A.Id<B.Id AND A.Inicio<B.Fin AND A.Fin>B.Inicio WHERE A.Estado IN ('Pendiente','Confirmada') AND B.Estado IN ('Pendiente','Confirmada');
SELECT PedidoId,COUNT(*) AS Cobros FROM Pagos GROUP BY PedidoId HAVING COUNT(*)>1;
SELECT P.Id,P.Estado,PA.Id AS Pago FROM Pedidos P LEFT JOIN Pagos PA ON PA.PedidoId=P.Id WHERE (P.Estado='Pagado' AND PA.Id IS NULL) OR (P.Estado<>'Pagado' AND PA.Id IS NOT NULL);
SELECT PA.PedidoId,PA.Monto,COALESCE(SUM(D.Cantidad*D.PrecioUnitario),0) AS Consumo FROM Pagos PA LEFT JOIN DetallesPedido D ON D.PedidoId=PA.PedidoId GROUP BY PA.PedidoId,PA.Monto HAVING COALESCE(SUM(D.Cantidad*D.PrecioUnitario),0)<>PA.Monto;
