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

INSERT INTO ParqueDb.dbo.Recompensas (Nombre,Descripcion,CostoPuntos,CantidadDisponible,NivelMembresiaRequerido) VALUES
	 (N'Llavero del gusano loco',N'Pequeño llavero coleccionable inspirado en la atracción clásica. Ideal para fans del parque.',1,9997,NULL),
	 (N'Merienda power del parque',N'Combo de refresco + papas + churros. La mejor mezcla para seguir sumando puntos como campeón.',5,98,0),
	 (N'5 Puntos extra en Diseño de Aplicaciones 2',N'Bonificación académica!!! Hay quien lo llamaría un 1up.',22222,3,2),
	 (N'Sticker “Sobreviví al Tren Fantasma”',N'Sticker oficial para los valientes… o para quienes gritaron más que los niños.',1,997,NULL),
	 (N'Cubo Rubik',N'Cubo de velocidad para quienes disfrutan de desafíos.',10,104,NULL),
	 (N'Pelota de fútbol profesional',N'Pelota oficial lista para picados de fin de semana, recreos o juntadas con amigos.',10,75,NULL),
	 (N'Entradas para La Bajada',N'Dos entradas para disfrutar de uno de los eventos más divertidos que da comienzo al verano uruguayo.',5,0,1),
	 (N'Viaje all Inclusive a Punta Cana',N'Paquete ultra premium que ofrece playa, comida, reposera y cero responsabilidades. Todo incluido.',100000,2,2),
	 (N'Gorra del parque',N'Gorra clásica con el logo del parque, perfecta para el sol, la lluvia o para disimular el pelo después de subir al Mambo.',2,996,NULL),
	 (N'Mochila básica del parque',N'Mochila liviana y resistente para llevar abrigo, snacks o todo lo que vas comprando en el parque. Ideal para uso diario.',5,98,NULL);

INSERT INTO ParqueDb.dbo.Atracciones (Nombre,TipoDeAtraccion,EdadMinima,CapacidadMaxima,CapacidadLibre,Descripcion) VALUES
	 (N'Gusano loco',0,4,20,20,N'Montaña rusa infantil con curvas suaves y recorrido corto, ideal para niños pequeños y familias.'),
	 (N'Tren fantasma',1,7,15,15,N'Recorrido oscuro con efectos visuales y sonoros que simula una travesía por escenarios tenebrosos y sorpresas repentinas.'),
	 (N'Barco pirata',0,12,32,32,N'Gran barco oscilante que se eleva de un lado al otro generando sensación de caída y vértigo.'),
	 (N'Mambo',1,12,20,20,N'Plataforma circular que gira y se inclina de forma impredecible, generando movimientos intensos y bruscos para los visitantes.'),
	 (N'Show de magia del lago',2,2,10000,10000,N'Show familiar con un mago residente que realiza trucos clásicos, humor y participación del público. Esta descripción es muy larga a propósito, para llegar a 500 caracteres, así que voy agregando texto de relleno para completar el máximo permitido por el foro. El espectáculo combina luces, música y pequeñas ilusiones pensadas para entretener tanto a niños como adultos, y sigue sumando texto para llegar al tamaño requerido......................................................................... :)'),
	 (N'Indianápolis',3,10,10,9,N'Pista de autos eléctricos donde los visitantes pueden conducir y competir de forma segura en un circuito cerrado.'),
	 (N'Sombrillitas',1,13,25,25,N''),
	 (N'Autitos chocadores',1,8,13,13,N'Zona de autos eléctricos donde los visitantes pueden manejar y chocar entre sí.'),
	 (N'Tiro al blanco',3,5,2,2,N'Puesto clásico de feria donde los visitantes disparan a objetivos móviles para ganar puntos o premios.'),
	 (N'Montaña rusa principal',0,18,30,30,N'');
INSERT INTO ParqueDb.dbo.Atracciones (Nombre,TipoDeAtraccion,EdadMinima,CapacidadMaxima,CapacidadLibre,Descripcion) VALUES
	 (N'Ómnibus loco',1,10,20,20,N'Ómnibus escolar temático que se eleva y baja en forma pendular, simulando un viaje caótico con movimiento lateral suave pero constante.');

INSERT INTO ParqueDb.dbo.ConfiguracionesEstrategiasPuntuacion (NombreEstrategiaActiva,FechaYHoraUltimoCambio) VALUES
	 (N'Atracción','2027-01-01 16:36:00.0000000');

INSERT INTO ParqueDb.dbo.ConfiguracionesFechaHora (FechaConfigurada) VALUES
	 ('2027-01-01 17:01:00.0000000');

INSERT INTO ParqueDb.dbo.Eventos (Nombre,FechaYHoraInicio,FechaYHoraFin,Aforo,CuposDisponibles,CostoAdicional) VALUES
	 (N'Noche del Terror en el Tren Fantasma','2026-10-31 21:00:00.0000000','2026-11-01 01:00:00.0000000',50,50,100),
	 (N'Día del niño en el parque','2026-08-10 12:00:00.0000000','2026-08-10 16:00:00.0000000',100,98,50),
	 (N'Festival de adrenalina del parque','2027-06-20 15:00:00.0000000','2027-06-20 19:00:00.0000000',105,103,200),
	 (N'Día de la familia y los juegos','2027-01-01 16:00:00.0000000','2027-01-01 20:00:00.0000000',1,0,150),
	 (N'Gran aventura nocturna','2027-07-30 21:00:00.0000000','2027-07-31 01:00:00.0000000',40,38,300);

     INSERT INTO ParqueDb.dbo.AtraccionEventoEspecial (AtraccionesIncluidasId,EventoEspecialId) VALUES
	 (2,1),
	 (3,3),
	 (4,3),
	 (8,3),
	 (10,3),
	 (1,4),
	 (6,4),
	 (7,4),
	 (8,4),
	 (9,4);
INSERT INTO ParqueDb.dbo.AtraccionEventoEspecial (AtraccionesIncluidasId,EventoEspecialId) VALUES
	 (2,5),
	 (3,5),
	 (4,5),
	 (10,5);

INSERT INTO ParqueDb.dbo.Usuarios (Nombre,Apellido,Email,Roles,FechaNacimiento,Membresia,Pulsera,ContrasenaEncriptada) VALUES
	 (N'Admin',N'Sistema',N'admin@sistema.com',N'Administrador',NULL,NULL,NULL,N'$2a$11$18KEGTcEvPUiB.ac0KgpHuutdDOgKyoZx5umY/fzGoALTWLe87gM.'),
	 (N'Francisco',N'Bouza',N'fran@bouza.com',N'Visitante','2010-02-07 02:00:00.0000000',2,N'49282BD7-8B40-454B-9CDC-C486B6D1EA82',N'$2a$11$vFzywQbJw2w9utVC1WHaaOk5Jw3kLlFCKV5yrm/CBrOv30r2Tx3wa'),
	 (N'Nicolás',N'Fierro',N'nico@fierro.com',N'Visitante','2009-03-27 03:00:00.0000000',2,N'8E0025E7-D2E2-4CCF-8EB4-969F77AC9C95',N'$2a$11$flJhARSTa8TpaoeDHyOm0u1CJSN/dLpOdUfih9mv77yJP9YZEgchK'),
	 (N'Sofía',N'Duclos',N'sofi@duclos.com',N'Visitante','2007-06-20 03:00:00.0000000',1,N'3DEB0082-36DF-4D45-A442-A2FA10FF6B13',N'$2a$11$S5RnLzDiwcMmzcEHtf603.MZjK4JhcnDWGMplrsddYMhio/GkOsHC'),
	 (N'Mateo',N'Saravia',N'mate@saravia.com',N'Visitante','2014-12-11 02:00:00.0000000',1,N'D2C0E230-40FF-4FBE-B458-E4EED4B01D53',N'$2a$11$wWt7EYWU1uIY4AKymBsApe6JMfAIA.yvHGIuHCC5Mh1a4tMkFJSve'),
	 (N'Bruno',N'Acosta',N'bru@acosta.com',N'Visitante','2015-08-13 03:00:00.0000000',1,N'180562F2-1B47-4DF1-AD13-5782B5C01A09',N'$2a$11$duOlNrGCkCPA2c/hYAntnOGa2YKUloZVoLa9HJdLy2Fi80QAqZmkO'),
	 (N'Manuel',N'Graña',N'manu@grana.com',N'Visitante','2016-05-11 03:00:00.0000000',1,N'65E10372-722C-4B59-BC87-FBC81761D656',N'$2a$11$dot8wwwxuZgiQe/uOjXNZ.cSOmruZV9TwVy8UHAXwuINnGl0RyuQK'),
	 (N'Flan',N'Con dulce',N'flan@flan.com',N'Visitante','2016-02-11 03:00:00.0000000',0,N'A44DAFF3-ED6D-4574-8087-19446C7ADD17',N'$2a$11$i7Yyb2QjlQpWVagXyS8Hj.V4k52i2kTYsrn/sIM73iAd0z5jsPH96'),
	 (N'Strogonoff',N'De la abuela',N'strogo@abuela.com',N'Visitante','2020-10-16 03:00:00.0000000',0,N'D21FBA18-F0A4-4A06-8984-43FB226092EC',N'$2a$11$cB8Ji9C1FZ0t5qlAWXMNt.EHusJHJVhdEeZtw1Ri3K8AFIT99u9nq'),
	 (N'Robert',N'Martin',N'uncle@bob.com',N'Visitante','1952-12-05 03:00:00.0000000',0,N'CBF84FCB-E24F-4922-879F-58F3A5DF85E3',N'$2a$11$upxWnX2Z9cCUO21f/uHrU.2gwRwixJrRZ2czhgLBh29WpaxIWn6zW');
INSERT INTO ParqueDb.dbo.Usuarios (Nombre,Apellido,Email,Roles,FechaNacimiento,Membresia,Pulsera,ContrasenaEncriptada) VALUES
	 (N'Alan',N'Turing',N'alan@turing.com',N'Visitante','1912-06-23 03:44:51.0000000',0,N'7C47E762-4104-4CDB-A8F3-A4970F49E054',N'$2a$11$ZaAn60ivdpDfH6CNxDf5ou3deSGlZ1vmOPPqKdweqOIcjuZF..xdK'),
	 (N'Juan',N'Pérez',N'juan@perez.com',N'Operador',NULL,NULL,NULL,N'$2a$11$JA/oJHrijHObY2AFz6cv1..reASSuvsyAsGHtdPGCNqePi2c4Jota'),
	 (N'IneAnaMarti',N':)',N'ine@ana.marti',N'Administrador,Operador,Visitante','2020-02-29 03:00:00.0000000',2,N'B328FCE4-50F2-4723-9616-7906EDF2E6C5',N'$2a$11$fkg2ZuF.eqSp1zRdxIbNUu7r1POIcZFAijkSgPgecI529IHhI9uNa');
INSERT INTO ParqueDb.dbo.UsuarioPuntos (Fecha,UsuarioId,Puntos,EstrategiaActiva,Origen) VALUES
	 ('2025-12-19 10:15:00.0000000',6,10,N'Hora',N'Atracción: Tiro al blanco'),
	 ('2026-10-21 11:19:00.0000000',4,20,N'Hora',N'Atracción: Ómnibus loco'),
	 ('2027-01-01 08:02:00.0000000',2,10,N'Combo',N'Atracción: Mambo'),
	 ('2027-01-01 08:06:00.0000000',2,10,N'Evento',N'Atracción: Autitos chocadores'),
	 ('2027-01-01 08:15:00.0000000',2,6,N'Atracción',N'Atracción: Show de magia del lago'),
	 ('2027-01-01 08:15:00.0000000',2,-2,N'Atracción',N'Recompensa: Gorra del parque'),
	 ('2027-01-01 08:30:00.0000000',3,10,N'Hora',N'Atracción: Tiro al blanco'),
	 ('2027-01-01 08:35:00.0000000',3,10,N'Hora',N'Atracción: Sombrillitas'),
	 ('2027-01-01 08:40:00.0000000',4,10,N'Atracción',N'Atracción: Montaña rusa principal'),
	 ('2027-01-01 09:00:00.0000000',5,8,N'Atracción',N'Atracción: Tren fantasma');
INSERT INTO ParqueDb.dbo.UsuarioPuntos (Fecha,UsuarioId,Puntos,EstrategiaActiva,Origen) VALUES
	 ('2027-01-01 09:10:00.0000000',5,4,N'Atracción',N'Atracción: Tiro al blanco'),
	 ('2027-01-01 09:15:00.0000000',6,4,N'Atracción',N'Atracción: Indianápolis'),
	 ('2027-01-01 09:20:00.0000000',7,6,N'Atracción',N'Atracción: Show de magia del lago'),
	 ('2027-01-01 10:00:00.0000000',9,10,N'Combo',N'Atracción: Show de magia del lago'),
	 ('2027-01-01 10:05:00.0000000',10,4,N'Atracción',N'Atracción: Tiro al blanco'),
	 ('2027-01-01 10:10:00.0000000',11,8,N'Atracción',N'Atracción: Mambo'),
	 ('2027-01-01 10:15:00.0000000',13,4,N'Atracción',N'Atracción: Tiro al blanco'),
	 ('2027-01-01 16:10:00.0000000',8,20,N'Evento',N'Atracción: Indianápolis (Durante evento especial)'),
	 ('2027-01-01 16:20:00.0000000',8,20,N'Evento',N'Atracción: Tiro al blanco (Durante evento especial)'),
	 ('2027-01-01 16:20:00.0000000',2,-5,N'Evento',N'Recompensa: Merienda power del parque');
INSERT INTO ParqueDb.dbo.UsuarioPuntos (Fecha,UsuarioId,Puntos,EstrategiaActiva,Origen) VALUES
	 ('2027-01-01 16:20:00.0000000',3,-1,N'Evento',N'Recompensa: Llavero del gusano loco'),
	 ('2027-01-01 16:20:00.0000000',3,-5,N'Evento',N'Recompensa: Mochila básica del parque'),
	 ('2027-01-01 16:20:00.0000000',3,-10,N'Evento',N'Recompensa: Pelota de fútbol profesional'),
	 ('2027-01-01 16:20:00.0000000',4,-1,N'Evento',N'Recompensa: Sticker “Sobreviví al Tren Fantasma”'),
	 ('2027-01-01 16:20:00.0000000',4,-1,N'Evento',N'Recompensa: Sticker “Sobreviví al Tren Fantasma”'),
	 ('2027-01-01 16:20:00.0000000',5,-5,N'Evento',N'Recompensa: Merienda power del parque'),
	 ('2027-01-01 16:23:00.0000000',5,-2,N'Evento',N'Recompensa: Gorra del parque'),
	 ('2027-01-01 16:26:00.0000000',6,-10,N'Evento',N'Recompensa: Cubo Rubik'),
	 ('2027-01-01 16:26:00.0000000',6,-1,N'Evento',N'Recompensa: Llavero del gusano loco'),
	 ('2027-01-01 16:26:00.0000000',7,-2,N'Evento',N'Recompensa: Gorra del parque');
INSERT INTO ParqueDb.dbo.UsuarioPuntos (Fecha,UsuarioId,Puntos,EstrategiaActiva,Origen) VALUES
	 ('2027-01-01 16:26:00.0000000',8,-10,N'Evento',N'Recompensa: Pelota de fútbol profesional'),
	 ('2027-01-01 16:26:00.0000000',8,-10,N'Evento',N'Recompensa: Pelota de fútbol profesional'),
	 ('2027-01-01 16:26:00.0000000',8,-10,N'Evento',N'Recompensa: Pelota de fútbol profesional'),
	 ('2027-01-01 16:30:00.0000000',8,-10,N'Evento',N'Recompensa: Pelota de fútbol profesional'),
	 ('2027-01-01 16:30:00.0000000',2,-5,N'Evento',N'Recompensa: Entradas para La Bajada'),
	 ('2027-01-01 16:35:00.0000000',9,-5,N'Evento',N'Recompensa: Mochila básica del parque'),
	 ('2027-01-01 16:35:00.0000000',9,-1,N'Evento',N'Recompensa: Llavero del gusano loco'),
	 ('2027-01-01 16:36:00.0000000',10,-1,N'Evento',N'Recompensa: Sticker “Sobreviví al Tren Fantasma”'),
	 ('2027-01-01 16:36:00.0000000',11,-2,N'Evento',N'Recompensa: Gorra del parque');

INSERT INTO ParqueDb.dbo.Sesiones (UsuarioId,Token,Activa) VALUES
	 (1,N'917f3e55-fd0d-4271-965b-7604057a2963',0),
	 (13,N'ab16882b-2fad-4a07-89f2-0e609a79a139',0),
	 (2,N'124fb829-c6c6-42df-93cd-597f9fb3dc3a',0),
	 (3,N'2a6b39fa-b51f-4abc-b230-f8d628c787aa',0),
	 (4,N'3cb2fe6d-e721-4a10-95e4-e96dca7c5508',0),
	 (5,N'2ea043d8-6c99-4ab9-9703-d5567c33a566',0),
	 (6,N'2003b227-d1b1-43fa-a408-aa9f9373ae1a',0),
	 (7,N'73904393-e695-4048-88bd-68340b051908',0),
	 (8,N'1a4df603-9007-4b5e-bfe2-2171c814520d',0),
	 (9,N'f07d52db-314f-43d6-9b87-724e747178fe',0);
INSERT INTO ParqueDb.dbo.Sesiones (UsuarioId,Token,Activa) VALUES
	 (10,N'f65bebcc-0fe2-43ca-b513-0e273b29f16c',0),
	 (11,N'f05c4f00-ba23-414c-8953-7bb537c56afc',0),
	 (13,N'fce0b3e1-f37b-48b3-aec0-b31abebc7e81',1),
	 (2,N'99df03bf-aad7-4e9f-9cb6-59534cd5cd0d',0),
	 (3,N'ec44e31a-7f25-40b0-9ea4-a2948a633a10',0),
	 (4,N'f907a3ea-4c31-4e24-920d-472a35be9247',0),
	 (5,N'5d75f6fd-606f-426a-bc8c-9c0ed525f1c9',0),
	 (6,N'20267a14-0722-4605-a51d-ccc88062a877',0),
	 (7,N'03ca7c99-34a3-4f10-bd17-03b80ca4fb12',0),
	 (8,N'b0993790-e24f-4e53-af2f-6b6c5f272d93',0);
INSERT INTO ParqueDb.dbo.Sesiones (UsuarioId,Token,Activa) VALUES
	 (2,N'7f9b9f02-80af-4260-b98c-1e20471a9bc5',0),
	 (9,N'9f025258-ce52-4e5f-93b9-4698fb4b210d',0),
	 (10,N'a2baba14-1989-444d-a849-5e3592846863',0),
	 (11,N'f8fe5e0f-1413-4a7c-9321-d66a0a77ab31',1);

INSERT INTO ParqueDb.dbo.MantenimientosPreventivos (Descripcion,FechaInicio,Duracion) VALUES
	 (N'Revisión preventiva del sistema de frenado principal y ajuste de los módulos de desaceleración.','2026-01-09 20:00:00.0000000',3),
	 (N'Inspección preventiva de las barras de seguridad y verificación de los sistemas de bloqueo de los asientos.','2027-01-01 17:00:00.0000000',5);

INSERT INTO ParqueDb.dbo.Canjes (FechaCanje,UsuarioId,RecompensaId) VALUES
	 ('2027-01-01 08:15:00.0000000',2,9),
	 ('2027-01-01 16:20:00.0000000',2,2),
	 ('2027-01-01 16:20:00.0000000',3,1),
	 ('2027-01-01 16:20:00.0000000',3,10),
	 ('2027-01-01 16:20:00.0000000',3,6),
	 ('2027-01-01 16:20:00.0000000',4,4),
	 ('2027-01-01 16:20:00.0000000',4,4),
	 ('2027-01-01 16:20:00.0000000',5,2),
	 ('2027-01-01 16:23:00.0000000',5,9),
	 ('2027-01-01 16:26:00.0000000',6,5);
INSERT INTO ParqueDb.dbo.Canjes (FechaCanje,UsuarioId,RecompensaId) VALUES
	 ('2027-01-01 16:26:00.0000000',6,1),
	 ('2027-01-01 16:26:00.0000000',7,9),
	 ('2027-01-01 16:26:00.0000000',8,6),
	 ('2027-01-01 16:26:00.0000000',8,6),
	 ('2027-01-01 16:26:00.0000000',8,6),
	 ('2027-01-01 16:30:00.0000000',8,6),
	 ('2027-01-01 16:30:00.0000000',2,7),
	 ('2027-01-01 16:35:00.0000000',9,10),
	 ('2027-01-01 16:35:00.0000000',9,1),
	 ('2027-01-01 16:36:00.0000000',10,4);
INSERT INTO ParqueDb.dbo.Canjes (FechaCanje,UsuarioId,RecompensaId) VALUES
	 ('2027-01-01 16:36:00.0000000',11,9);

INSERT INTO ParqueDb.dbo.Incidencia (Nombre,Descripcion,Fecha,AtraccionId,FechaFin) VALUES
	 (N'Incidencia temporal',N'incidencia temporal por mantenimiento preventivo, Revisión preventiva del sistema de frenado principal y ajuste de los módulos de desaceleración.','2026-01-09 20:00:00.0000000',10,'2026-01-09 23:00:00.0000000'),
	 (N'Incidencia temporal',N'incidencia temporal por mantenimiento preventivo, Inspección preventiva de las barras de seguridad y verificación de los sistemas de bloqueo de los asientos.','2027-01-01 17:00:00.0000000',3,'2027-01-01 22:00:00.0000000'),
	 (N'Juguete perdido',N'Un niño perdió un juguete dentro de la maquinaria y hay que revisar la zona.','2025-11-14 16:53:54.5474848',1,NULL),
	 (N'Vómito',N' Un visitante vomitó durante el funcionamiento y la atracción requiere limpieza y ventilación antes de volver a operar.','2027-01-01 16:20:00.0000000',4,NULL);

INSERT INTO ParqueDb.dbo.Ticket (QR,Fecha,TipoTicket,UsuarioId,EventoId) VALUES
	 (N'D14FC197-24E4-4D50-AC27-48C3B73DA44C','2026-06-06 03:00:00.0000000',N'General',2,NULL),
	 (N'B279C57C-B21F-4752-A45E-CFE62E1A4CEC','2026-08-10 00:00:00.0000000',N'Especial',2,2),
	 (N'1B6B4E22-8A2E-45D5-9EA5-08FF5D5C1D37','2027-01-01 03:00:00.0000000',N'General',2,NULL),
	 (N'CAC8AE55-5EF6-4961-A36A-7DF3EE314FE5','2027-01-01 03:00:00.0000000',N'General',3,NULL),
	 (N'191B0F67-7509-4801-B8A1-3EB673D21066','2027-07-30 00:00:00.0000000',N'Especial',3,5),
	 (N'50F6AFD1-6D2F-43B2-B99E-9189FBA324C2','2026-07-22 03:00:00.0000000',N'General',4,NULL),
	 (N'9DAAFC35-9DE1-4945-80FB-EFFFAF4C3F8D','2026-10-21 03:00:00.0000000',N'General',4,NULL),
	 (N'F71830E7-C5EC-46EB-B912-1F44B61E9593','2027-06-20 00:00:00.0000000',N'Especial',4,3),
	 (N'87AD50DA-17B0-4F7F-94E8-47B3F0AF0B35','2027-01-01 03:00:00.0000000',N'General',4,NULL),
	 (N'F9173B5B-F738-4306-A18A-50C13AB7E53F','2027-01-01 03:00:00.0000000',N'General',5,NULL);
INSERT INTO ParqueDb.dbo.Ticket (QR,Fecha,TipoTicket,UsuarioId,EventoId) VALUES
	 (N'9C179590-5332-418D-9858-FA2E1D5E1C09','2027-07-30 00:00:00.0000000',N'Especial',5,5),
	 (N'3D9FA8A4-FD5E-4840-80C4-D2149923364F','2027-03-20 03:00:00.0000000',N'General',5,NULL),
	 (N'B442B159-9BFB-4E39-B877-9E97E12A18BF','2027-01-01 03:00:00.0000000',N'General',6,NULL),
	 (N'7C71A4DF-6051-4CC4-997C-FA4499E94234','2025-12-19 03:00:00.0000000',N'General',6,NULL),
	 (N'B0C1E4D2-722A-4448-9C48-9849B4209926','2027-04-16 03:00:00.0000000',N'General',6,NULL),
	 (N'CF206983-FDD6-419F-85B3-40D86E1FDDDB','2027-01-01 03:00:00.0000000',N'General',7,NULL),
	 (N'4A495B89-7B7B-4142-9BE7-8404E6A4B4D4','2027-06-20 00:00:00.0000000',N'Especial',7,3),
	 (N'1E45BEF0-4F68-494C-B7E2-3166F304D820','2027-02-11 03:00:00.0000000',N'General',7,NULL),
	 (N'41E19E94-F9A2-433B-B27B-CE41C32A1EDC','2027-01-01 00:00:00.0000000',N'Especial',8,4),
	 (N'777FE3A3-E6D7-4FA7-A06B-EF3BA0153860','2026-02-19 03:00:00.0000000',N'General',8,NULL);
INSERT INTO ParqueDb.dbo.Ticket (QR,Fecha,TipoTicket,UsuarioId,EventoId) VALUES
	 (N'D494F360-7802-421C-8346-37EA8D3A219F','2034-02-09 03:00:00.0000000',N'General',8,NULL),
	 (N'9BCFBD7F-7959-4E0B-AC77-45CF41945BD2','2027-01-01 03:00:00.0000000',N'General',9,NULL),
	 (N'83F9BE7F-A8D9-41E7-A74F-BF297144B2CF','2026-08-10 00:00:00.0000000',N'Especial',9,2),
	 (N'4A70DDC8-E8AF-411D-A3AB-346DE238D055','2027-01-01 03:00:00.0000000',N'General',10,NULL),
	 (N'BDD4E868-628E-4881-A84A-F881221283CB','2027-01-01 03:00:00.0000000',N'General',11,NULL),
	 (N'82956759-7D46-4796-8F3E-2CB07F484410','2027-01-01 03:00:00.0000000',N'General',13,NULL);

INSERT INTO ParqueDb.dbo.Visitas (FechaYHoraIngreso,FechaYHoraEgreso,UsuarioId,AtraccionId,TicketId,FueDuranteEventoEspecial) VALUES
	 ('2025-12-19 10:00:00.0000000','2025-12-19 10:15:00.0000000',6,9,14,0),
	 ('2026-10-21 11:00:00.0000000','2026-10-21 11:19:00.0000000',4,11,7,0),
	 ('2027-01-01 08:00:00.0000000','2027-01-01 08:02:00.0000000',2,4,3,0),
	 ('2027-01-01 08:03:00.0000000','2027-01-01 08:06:00.0000000',2,8,3,0),
	 ('2027-01-01 08:08:00.0000000','2027-01-01 08:15:00.0000000',2,5,3,0),
	 ('2027-01-01 08:15:00.0000000','2027-01-01 08:30:00.0000000',3,9,4,0),
	 ('2027-01-01 08:30:00.0000000','2027-01-01 08:35:00.0000000',3,7,4,0),
	 ('2027-01-01 08:35:00.0000000','2027-01-01 08:40:00.0000000',4,10,9,0),
	 ('2027-01-01 08:40:00.0000000','2027-01-01 09:00:00.0000000',5,2,10,0),
	 ('2027-01-01 09:00:00.0000000','2027-01-01 09:10:00.0000000',5,9,10,0);
INSERT INTO ParqueDb.dbo.Visitas (FechaYHoraIngreso,FechaYHoraEgreso,UsuarioId,AtraccionId,TicketId,FueDuranteEventoEspecial) VALUES
	 ('2027-01-01 09:10:00.0000000','2027-01-01 09:15:00.0000000',6,6,13,0),
	 ('2027-01-01 09:15:00.0000000','2027-01-01 09:20:00.0000000',7,5,16,0),
	 ('2027-01-01 09:20:00.0000000','2027-01-01 10:00:00.0000000',9,5,22,0),
	 ('2027-01-01 10:00:00.0000000','2027-01-01 10:05:00.0000000',10,9,24,0),
	 ('2027-01-01 10:05:00.0000000','2027-01-01 10:10:00.0000000',11,4,25,0),
	 ('2027-01-01 10:10:00.0000000','2027-01-01 10:15:00.0000000',13,9,26,0),
	 ('2027-01-01 16:01:00.0000000','2027-01-01 16:10:00.0000000',8,6,19,1),
	 ('2027-01-01 16:10:00.0000000','2027-01-01 16:20:00.0000000',8,9,19,1),
	 ('2027-01-01 16:20:00.0000000',NULL,8,6,19,1);