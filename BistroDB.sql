-- BistroDB: instalacion nueva. No contiene cuentas ni datos personales.
USE [master];
IF DB_ID(N'BistroDB') IS NOT NULL
    THROW 50001, N'BistroDB ya existe. No se modificara la base existente.', 1;

EXEC(N'CREATE DATABASE [BistroDB]');
EXEC(N'ALTER DATABASE [BistroDB] SET AUTO_CLOSE OFF');
EXEC(N'ALTER DATABASE [BistroDB] SET RECOVERY SIMPLE');
EXEC(N'USE [BistroDB];
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

/****** Object:  Table [dbo].[Categorias]    Script Date: 12/5/2026 12:32:43 AM ******/
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[Categorias](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](80) NOT NULL,
	[Activo] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

/****** Object:  Table [dbo].[Clientes]    Script Date: 12/5/2026 12:32:43 AM ******/
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[Clientes](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](100) NOT NULL,
	[Telefono] [nvarchar](25) NULL,
	[Activo] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

/****** Object:  Table [dbo].[DetallesPedido]    Script Date: 12/5/2026 12:32:43 AM ******/
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[DetallesPedido](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PedidoId] [int] NOT NULL,
	[ProductoId] [int] NOT NULL,
	[Cantidad] [int] NOT NULL,
	[PrecioUnitario] [decimal](12, 2) NOT NULL,
	[Observaciones] [nvarchar](300) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

/****** Object:  Table [dbo].[Mesas]    Script Date: 12/5/2026 12:32:43 AM ******/
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[Mesas](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Numero] [int] NOT NULL,
	[Capacidad] [int] NOT NULL,
	[Activa] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Numero] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

/****** Object:  Table [dbo].[Pagos]    Script Date: 12/5/2026 12:32:43 AM ******/
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[Pagos](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PedidoId] [int] NOT NULL,
	[UsuarioId] [int] NOT NULL,
	[Monto] [decimal](14, 2) NOT NULL,
	[Metodo] [nvarchar](20) NOT NULL,
	[Fecha] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[PedidoId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

/****** Object:  Table [dbo].[Pedidos]    Script Date: 12/5/2026 12:32:43 AM ******/
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[Pedidos](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[MesaId] [int] NOT NULL,
	[UsuarioId] [int] NOT NULL,
	[ClienteId] [int] NULL,
	[Fecha] [datetime2](7) NOT NULL,
	[Estado] [nvarchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

/****** Object:  Table [dbo].[Productos]    Script Date: 12/5/2026 12:32:43 AM ******/
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[Productos](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CategoriaId] [int] NOT NULL,
	[Nombre] [nvarchar](100) NOT NULL,
	[Descripcion] [nvarchar](300) NULL,
	[Precio] [decimal](12, 2) NOT NULL,
	[Activo] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

/****** Object:  Table [dbo].[Reservas]    Script Date: 12/5/2026 12:32:43 AM ******/
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[Reservas](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[MesaId] [int] NOT NULL,
	[ClienteId] [int] NOT NULL,
	[Inicio] [datetime2](7) NOT NULL,
	[Fin] [datetime2](7) NOT NULL,
	[Personas] [int] NOT NULL,
	[Estado] [nvarchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

/****** Object:  Table [dbo].[Roles]    Script Date: 12/5/2026 12:32:43 AM ******/
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[Roles](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](50) NOT NULL,
	[Activo] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

/****** Object:  Table [dbo].[UsuarioRoles]    Script Date: 12/5/2026 12:32:43 AM ******/
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[UsuarioRoles](
	[UsuarioId] [int] NOT NULL,
	[RolId] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[UsuarioId] ASC,
	[RolId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

/****** Object:  Table [dbo].[Usuarios]    Script Date: 12/5/2026 12:32:43 AM ******/
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[Usuarios](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](100) NOT NULL,
	[NombreUsuario] [nvarchar](50) NOT NULL,
	[PasswordHash] [varbinary](32) NOT NULL,
	[PasswordSalt] [varbinary](32) NOT NULL,
	[PasswordIteraciones] [int] NOT NULL,
	[Activo] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[NombreUsuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

/****** Object:  Index [IX_Pedidos_Fecha]    Script Date: 12/5/2026 12:32:43 AM ******/
CREATE NONCLUSTERED INDEX [IX_Pedidos_Fecha] ON [dbo].[Pedidos]
(
	[Fecha] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

/****** Object:  Index [UX_Pedido_Mesa_Abierto]    Script Date: 12/5/2026 12:32:43 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_Pedido_Mesa_Abierto] ON [dbo].[Pedidos]
(
	[MesaId] ASC
)
WHERE ([Estado] IN (N''Abierto'', N''Preparando'', N''Listo'', N''Entregado''))
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

/****** Object:  Index [IX_Reservas_Mesa_Fecha]    Script Date: 12/5/2026 12:32:43 AM ******/
CREATE NONCLUSTERED INDEX [IX_Reservas_Mesa_Fecha] ON [dbo].[Reservas]
(
	[MesaId] ASC,
	[Inicio] ASC,
	[Fin] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

ALTER TABLE [dbo].[Categorias] ADD  DEFAULT ((1)) FOR [Activo];

ALTER TABLE [dbo].[Clientes] ADD  DEFAULT ((1)) FOR [Activo];

ALTER TABLE [dbo].[Mesas] ADD  DEFAULT ((1)) FOR [Activa];

ALTER TABLE [dbo].[Pagos] ADD  DEFAULT (sysutcdatetime()) FOR [Fecha];

ALTER TABLE [dbo].[Pedidos] ADD  DEFAULT (sysutcdatetime()) FOR [Fecha];

ALTER TABLE [dbo].[Pedidos] ADD  DEFAULT (N''Abierto'') FOR [Estado];

ALTER TABLE [dbo].[Productos] ADD  DEFAULT ((1)) FOR [Activo];

ALTER TABLE [dbo].[Reservas] ADD  DEFAULT (N''Pendiente'') FOR [Estado];

ALTER TABLE [dbo].[Roles] ADD  DEFAULT ((1)) FOR [Activo];

ALTER TABLE [dbo].[Usuarios] ADD  DEFAULT ((600000)) FOR [PasswordIteraciones];

ALTER TABLE [dbo].[Usuarios] ADD  DEFAULT ((1)) FOR [Activo];

ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD FOREIGN KEY([PedidoId])
REFERENCES [dbo].[Pedidos] ([Id]);

ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD FOREIGN KEY([ProductoId])
REFERENCES [dbo].[Productos] ([Id]);

ALTER TABLE [dbo].[Pagos]  WITH CHECK ADD FOREIGN KEY([PedidoId])
REFERENCES [dbo].[Pedidos] ([Id]);

ALTER TABLE [dbo].[Pagos]  WITH CHECK ADD FOREIGN KEY([UsuarioId])
REFERENCES [dbo].[Usuarios] ([Id]);

ALTER TABLE [dbo].[Pedidos]  WITH CHECK ADD FOREIGN KEY([ClienteId])
REFERENCES [dbo].[Clientes] ([Id]);

ALTER TABLE [dbo].[Pedidos]  WITH CHECK ADD FOREIGN KEY([MesaId])
REFERENCES [dbo].[Mesas] ([Id]);

ALTER TABLE [dbo].[Pedidos]  WITH CHECK ADD FOREIGN KEY([UsuarioId])
REFERENCES [dbo].[Usuarios] ([Id]);

ALTER TABLE [dbo].[Productos]  WITH CHECK ADD FOREIGN KEY([CategoriaId])
REFERENCES [dbo].[Categorias] ([Id]);

ALTER TABLE [dbo].[Reservas]  WITH CHECK ADD FOREIGN KEY([ClienteId])
REFERENCES [dbo].[Clientes] ([Id]);

ALTER TABLE [dbo].[Reservas]  WITH CHECK ADD FOREIGN KEY([MesaId])
REFERENCES [dbo].[Mesas] ([Id]);

ALTER TABLE [dbo].[UsuarioRoles]  WITH CHECK ADD FOREIGN KEY([RolId])
REFERENCES [dbo].[Roles] ([Id]);

ALTER TABLE [dbo].[UsuarioRoles]  WITH CHECK ADD FOREIGN KEY([UsuarioId])
REFERENCES [dbo].[Usuarios] ([Id]);

ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD CHECK  (([Cantidad]>(0)));

ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD CHECK  (([PrecioUnitario]>(0)));

ALTER TABLE [dbo].[Mesas]  WITH CHECK ADD CHECK  (([Capacidad]>(0)));

ALTER TABLE [dbo].[Mesas]  WITH CHECK ADD CHECK  (([Numero]>(0)));

ALTER TABLE [dbo].[Pagos]  WITH CHECK ADD CHECK  (([Metodo]=N''SINPE'' OR [Metodo]=N''Tarjeta'' OR [Metodo]=N''Efectivo''));

ALTER TABLE [dbo].[Pagos]  WITH CHECK ADD CHECK  (([Monto]>(0)));

ALTER TABLE [dbo].[Pedidos]  WITH CHECK ADD CHECK  (([Estado]=N''Cancelado'' OR [Estado]=N''Pagado'' OR [Estado]=N''Entregado'' OR [Estado]=N''Listo'' OR [Estado]=N''Preparando'' OR [Estado]=N''Abierto''));

ALTER TABLE [dbo].[Productos]  WITH CHECK ADD CHECK  (([Precio]>(0)));

ALTER TABLE [dbo].[Reservas]  WITH CHECK ADD CHECK  (([Fin]>[Inicio]));

ALTER TABLE [dbo].[Reservas]  WITH CHECK ADD CHECK  (([Estado]=N''Cancelada'' OR [Estado]=N''Atendida'' OR [Estado]=N''Confirmada'' OR [Estado]=N''Pendiente''));

ALTER TABLE [dbo].[Reservas]  WITH CHECK ADD CHECK  (([Personas]>(0)));

ALTER TABLE [dbo].[Usuarios]  WITH CHECK ADD CHECK  ((datalength([PasswordHash])=(32)));

ALTER TABLE [dbo].[Usuarios]  WITH CHECK ADD CHECK  ((datalength([PasswordSalt])=(32)));

ALTER TABLE [dbo].[Usuarios]  WITH CHECK ADD CHECK  (([PasswordIteraciones]>=(600000) AND [PasswordIteraciones]<=(5000000)));

INSERT INTO dbo.Roles (Nombre, Activo) VALUES (N''Administrador'',1),(N''Mesero'',1),(N''Cocina'',1),(N''Cajero'',1);
COMMIT TRANSACTION;');
