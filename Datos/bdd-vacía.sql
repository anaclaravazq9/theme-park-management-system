-- DROP SCHEMA dbo;

-- CREATE SCHEMA dbo;
-- ParqueDb.dbo.Atracciones definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.Atracciones;

CREATE TABLE ParqueDb.dbo.Atracciones (
	Id int IDENTITY(1,1) NOT NULL,
	Nombre nvarchar(450) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	TipoDeAtraccion int NOT NULL,
	EdadMinima int NOT NULL,
	CapacidadMaxima int NOT NULL,
	CapacidadLibre int NOT NULL,
	Descripcion nvarchar(500) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT PK_Atracciones PRIMARY KEY (Id)
);
 CREATE UNIQUE NONCLUSTERED INDEX IX_Atracciones_Nombre ON ParqueDb.dbo.Atracciones (  Nombre ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueDb.dbo.ConfiguracionesEstrategiasPuntuacion definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.ConfiguracionesEstrategiasPuntuacion;

CREATE TABLE ParqueDb.dbo.ConfiguracionesEstrategiasPuntuacion (
	Id int IDENTITY(1,1) NOT NULL,
	NombreEstrategiaActiva nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	FechaYHoraUltimoCambio datetime2 NOT NULL,
	CONSTRAINT PK_ConfiguracionesEstrategiasPuntuacion PRIMARY KEY (Id)
);


-- ParqueDb.dbo.ConfiguracionesFechaHora definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.ConfiguracionesFechaHora;

CREATE TABLE ParqueDb.dbo.ConfiguracionesFechaHora (
	Id int IDENTITY(1,1) NOT NULL,
	FechaConfigurada datetime2 NULL,
	CONSTRAINT PK_ConfiguracionesFechaHora PRIMARY KEY (Id)
);


-- ParqueDb.dbo.Eventos definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.Eventos;

CREATE TABLE ParqueDb.dbo.Eventos (
	Id int IDENTITY(1,1) NOT NULL,
	Nombre nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	FechaYHoraInicio datetime2 NOT NULL,
	FechaYHoraFin datetime2 NOT NULL,
	Aforo int NOT NULL,
	CuposDisponibles int NOT NULL,
	CostoAdicional int NOT NULL,
	CONSTRAINT PK_Eventos PRIMARY KEY (Id)
);


-- ParqueDb.dbo.MantenimientosPreventivos definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.MantenimientosPreventivos;

CREATE TABLE ParqueDb.dbo.MantenimientosPreventivos (
	Id int IDENTITY(1,1) NOT NULL,
	Descripcion nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	FechaInicio datetime2 NOT NULL,
	Duracion int NOT NULL,
	CONSTRAINT PK_MantenimientosPreventivos PRIMARY KEY (Id)
);


-- ParqueDb.dbo.Recompensas definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.Recompensas;

CREATE TABLE ParqueDb.dbo.Recompensas (
	Id int IDENTITY(1,1) NOT NULL,
	Nombre nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Descripcion nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CostoPuntos int NOT NULL,
	CantidadDisponible int NOT NULL,
	NivelMembresiaRequerido int NULL,
	CONSTRAINT PK_Recompensas PRIMARY KEY (Id)
);


-- ParqueDb.dbo.Sesiones definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.Sesiones;

CREATE TABLE ParqueDb.dbo.Sesiones (
	Id int IDENTITY(1,1) NOT NULL,
	UsuarioId int NOT NULL,
	Token nvarchar(450) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Activa bit DEFAULT CONVERT([bit],(0)) NOT NULL,
	CONSTRAINT PK_Sesiones PRIMARY KEY (Id)
);
 CREATE UNIQUE NONCLUSTERED INDEX IX_Sesiones_Token ON ParqueDb.dbo.Sesiones (  Token ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueDb.dbo.Usuarios definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.Usuarios;

CREATE TABLE ParqueDb.dbo.Usuarios (
	Id int IDENTITY(1,1) NOT NULL,
	Nombre nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Apellido nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Email nvarchar(450) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Roles nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	FechaNacimiento datetime2 NULL,
	Membresia int NULL,
	Pulsera uniqueidentifier NULL,
	ContrasenaEncriptada nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT PK_Usuarios PRIMARY KEY (Id)
);
 CREATE UNIQUE NONCLUSTERED INDEX IX_Usuarios_Email ON ParqueDb.dbo.Usuarios (  Email ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueDb.dbo.[__EFMigrationsHistory] definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.[__EFMigrationsHistory];

CREATE TABLE ParqueDb.dbo.[__EFMigrationsHistory] (
	MigrationId nvarchar(150) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	ProductVersion nvarchar(32) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY (MigrationId)
);


-- ParqueDb.dbo.AtraccionEventoEspecial definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.AtraccionEventoEspecial;

CREATE TABLE ParqueDb.dbo.AtraccionEventoEspecial (
	AtraccionesIncluidasId int NOT NULL,
	EventoEspecialId int NOT NULL,
	CONSTRAINT PK_AtraccionEventoEspecial PRIMARY KEY (AtraccionesIncluidasId,EventoEspecialId),
	CONSTRAINT FK_AtraccionEventoEspecial_Atracciones_AtraccionesIncluidasId FOREIGN KEY (AtraccionesIncluidasId) REFERENCES ParqueDb.dbo.Atracciones(Id) ON DELETE CASCADE,
	CONSTRAINT FK_AtraccionEventoEspecial_Eventos_EventoEspecialId FOREIGN KEY (EventoEspecialId) REFERENCES ParqueDb.dbo.Eventos(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_AtraccionEventoEspecial_EventoEspecialId ON ParqueDb.dbo.AtraccionEventoEspecial (  EventoEspecialId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueDb.dbo.Canjes definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.Canjes;

CREATE TABLE ParqueDb.dbo.Canjes (
	Id int IDENTITY(1,1) NOT NULL,
	FechaCanje datetime2 NOT NULL,
	UsuarioId int NOT NULL,
	RecompensaId int NOT NULL,
	CONSTRAINT PK_Canjes PRIMARY KEY (Id),
	CONSTRAINT FK_Canjes_Recompensas_RecompensaId FOREIGN KEY (RecompensaId) REFERENCES ParqueDb.dbo.Recompensas(Id),
	CONSTRAINT FK_Canjes_Usuarios_UsuarioId FOREIGN KEY (UsuarioId) REFERENCES ParqueDb.dbo.Usuarios(Id)
);


-- ParqueDb.dbo.Incidencia definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.Incidencia;

CREATE TABLE ParqueDb.dbo.Incidencia (
	Id int IDENTITY(1,1) NOT NULL,
	Nombre nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Descripcion nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Fecha datetime2 NOT NULL,
	AtraccionId int NOT NULL,
	FechaFin datetime2 NULL,
	CONSTRAINT PK_Incidencia PRIMARY KEY (Id),
	CONSTRAINT FK_Incidencia_Atracciones_AtraccionId FOREIGN KEY (AtraccionId) REFERENCES ParqueDb.dbo.Atracciones(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_Incidencia_AtraccionId ON ParqueDb.dbo.Incidencia (  AtraccionId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueDb.dbo.Ticket definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.Ticket;

CREATE TABLE ParqueDb.dbo.Ticket (
	Id int IDENTITY(1,1) NOT NULL,
	QR uniqueidentifier NOT NULL,
	Fecha datetime2 NOT NULL,
	TipoTicket nvarchar(8) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	UsuarioId int NOT NULL,
	EventoId int NULL,
	CONSTRAINT PK_Ticket PRIMARY KEY (Id),
	CONSTRAINT FK_Ticket_Eventos_EventoId FOREIGN KEY (EventoId) REFERENCES ParqueDb.dbo.Eventos(Id) ON DELETE CASCADE,
	CONSTRAINT FK_Ticket_Usuarios_UsuarioId FOREIGN KEY (UsuarioId) REFERENCES ParqueDb.dbo.Usuarios(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_Ticket_EventoId ON ParqueDb.dbo.Ticket (  EventoId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Ticket_UsuarioId ON ParqueDb.dbo.Ticket (  UsuarioId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueDb.dbo.UsuarioPuntos definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.UsuarioPuntos;

CREATE TABLE ParqueDb.dbo.UsuarioPuntos (
	Fecha datetime2 NOT NULL,
	UsuarioId int NOT NULL,
	Puntos int NOT NULL,
	EstrategiaActiva nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS DEFAULT N'' NOT NULL,
	Origen nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS DEFAULT N'' NOT NULL,
	Id int IDENTITY(1,1) NOT NULL,
	CONSTRAINT PK_UsuarioPuntos PRIMARY KEY (Id),
	CONSTRAINT FK_UsuarioPuntos_Usuarios_UsuarioId FOREIGN KEY (UsuarioId) REFERENCES ParqueDb.dbo.Usuarios(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_UsuarioPuntos_UsuarioId ON ParqueDb.dbo.UsuarioPuntos (  UsuarioId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueDb.dbo.Visitas definition

-- Drop table

-- DROP TABLE ParqueDb.dbo.Visitas;

CREATE TABLE ParqueDb.dbo.Visitas (
	Id int IDENTITY(1,1) NOT NULL,
	FechaYHoraIngreso datetime2 NOT NULL,
	FechaYHoraEgreso datetime2 NULL,
	UsuarioId int NOT NULL,
	AtraccionId int NOT NULL,
	TicketId int NOT NULL,
	FueDuranteEventoEspecial bit NOT NULL,
	CONSTRAINT PK_Visitas PRIMARY KEY (Id),
	CONSTRAINT FK_Visitas_Atracciones_AtraccionId FOREIGN KEY (AtraccionId) REFERENCES ParqueDb.dbo.Atracciones(Id),
	CONSTRAINT FK_Visitas_Ticket_TicketId FOREIGN KEY (TicketId) REFERENCES ParqueDb.dbo.Ticket(Id),
	CONSTRAINT FK_Visitas_Usuarios_UsuarioId FOREIGN KEY (UsuarioId) REFERENCES ParqueDb.dbo.Usuarios(Id)
);
 CREATE NONCLUSTERED INDEX IX_Visitas_AtraccionId ON ParqueDb.dbo.Visitas (  AtraccionId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Visitas_TicketId ON ParqueDb.dbo.Visitas (  TicketId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Visitas_UsuarioId ON ParqueDb.dbo.Visitas (  UsuarioId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;

INSERT INTO ParqueDb.dbo.Usuarios (Nombre, Apellido, Email, ContrasenaEncriptada, Roles)
VALUES ('Admin', 'Sistema', 'admin@sistema.com', 
        '$2a$11$18KEGTcEvPUiB.ac0KgpHuutdDOgKyoZx5umY/fzGoALTWLe87gM.', -- Admin1234$
        'Administrador');