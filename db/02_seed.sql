/* Datos de prueba (ficticios) */
USE ElevaTechDB;
GO

INSERT INTO Cliente (RazonSocial, Direccion, Contacto) VALUES
 (N'Edificio Residencial Los Álamos', N'Av. Arequipa 1234, Lince', N'999000111'),
 (N'Planta Industrial Andina SAC',    N'Av. Argentina 4500, Callao', N'999000222'),
 (N'Condominio Vista Mar',            N'Av. La Marina 2100, San Miguel', N'999000333');

INSERT INTO Equipo (IdCliente, Tipo, CodigoSerie, Ubicacion) VALUES
 (1, N'Ascensor',           N'ASC-001', N'Torre A'),
 (1, N'Ascensor',           N'ASC-002', N'Torre B'),
 (2, N'Activo industrial',  N'IND-010', N'Línea 1'),
 (2, N'Aire acondicionado', N'AC-003',  N'Oficinas'),
 (3, N'Ascensor',           N'ASC-004', N'Sótano 2');

INSERT INTO Tecnico (Nombre, DNI, Especialidad, Usuario, Clave) VALUES
 (N'Tecnico Prueba 1', '10000001', N'Ascensores',         N'tec01', N'1234'),
 (N'Tecnico Prueba 2', '10000002', N'Aire acondicionado', N'tec02', N'1234');

INSERT INTO OrdenTrabajo (IdEquipo, IdTecnico, FechaProgramada, Estado) VALUES
 (1, 1, DATEADD(DAY, 1, GETDATE()), N'Pendiente'),
 (2, 1, DATEADD(DAY, 2, GETDATE()), N'Pendiente'),
 (5, 1, DATEADD(DAY, 3, GETDATE()), N'En proceso'),
 (3, 2, DATEADD(DAY, 1, GETDATE()), N'Pendiente'),
 (4, 2, DATEADD(DAY, 4, GETDATE()), N'Pendiente');
GO

-------------------------

/* =========================================================================
   ElevaTech - Script de Datos de Prueba (02_seed.sql)
   Compatible con ElevaTechDB (SQL Server 2022)
   ========================================================================= */
USE ElevaTechDB;
GO
SET NOCOUNT ON;

/* =========================================================================
   1. LIMPIEZA Y REINICIO DE IDENTIFICADORES (orden inverso a las FK)
   ========================================================================= */
DELETE FROM Evidencia;
DELETE FROM ItemChecklist;
DELETE FROM Inspeccion;
DELETE FROM OrdenTrabajo;
DELETE FROM Equipo;
DELETE FROM Tecnico;
DELETE FROM Cliente;

DBCC CHECKIDENT ('Evidencia',     RESEED, 0);
DBCC CHECKIDENT ('ItemChecklist', RESEED, 0);
DBCC CHECKIDENT ('Inspeccion',    RESEED, 0);
DBCC CHECKIDENT ('OrdenTrabajo',  RESEED, 0);
DBCC CHECKIDENT ('Equipo',        RESEED, 0);
DBCC CHECKIDENT ('Tecnico',       RESEED, 0);
DBCC CHECKIDENT ('Cliente',       RESEED, 0);
GO

/* =========================================================================
   2. CLIENTES (10 empresas, edificios e instituciones en Lima y Callao)
   ========================================================================= */
INSERT INTO Cliente (RazonSocial, Direccion, Contacto) VALUES
 (N'Edificio Residencial Los Álamos',    N'Av. Arequipa 1234, Lince',                  N'999000111'), -- ID 1
 (N'Planta Industrial Andina SAC',       N'Av. Argentina 4500, Callao',                N'999000222'), -- ID 2
 (N'Condominio Vista Mar',               N'Av. La Marina 2100, San Miguel',            N'999000333'), -- ID 3
 (N'Centro Empresarial San Isidro',      N'Av. Javier Prado Este 492, San Isidro',     N'987654321'), -- ID 4
 (N'Clínica Santa Beatriz S.A.',         N'Av. Petit Thouars 1850, Lince',             N'987111222'), -- ID 5
 (N'Almacenes Logísticos del Sur SAC',   N'Panamericana Sur Km 18.5, Villa El Salvador', N'987333444'), -- ID 6
 (N'Mall del Sur Lima SAC',              N'Av. Los Lirios 301, San Juan de Miraflores', N'986444555'), -- ID 7
 (N'Torre Corporativa Miraflores',       N'Av. Alfredo Benavides 1555, Miraflores',    N'985777888'), -- ID 8
 (N'Universidad Tecnológica del Pacífico', N'Av. Universitaria 1801, Pueblo Libre',    N'984222333'), -- ID 9
 (N'Laboratorios FarmaSalud SAC',        N'Av. Nicolás Ayllón 2890, Ate',              N'983999000'); -- ID 10

/* =========================================================================
   3. EQUIPOS (24 activos: 9 Ascensores, 9 Aire acondicionado, 6 Industriales)
   ========================================================================= */
INSERT INTO Equipo (IdCliente, Tipo, CodigoSerie, Ubicacion) VALUES
 -- Cliente 1: Edificio Residencial Los Álamos (IDs 1..3)
 (1, N'Ascensor',           N'ASC-001', N'Torre A - Hall Principal'),
 (1, N'Ascensor',           N'ASC-002', N'Torre B - Hall Principal'),
 (1, N'Aire acondicionado', N'AC-001',  N'Lobby y Recepción'),
 -- Cliente 2: Planta Industrial Andina SAC (IDs 4..6)
 (2, N'Activo industrial',  N'IND-010', N'Línea de Producción 1'),
 (2, N'Activo industrial',  N'IND-011', N'Línea de Empaque 2'),
 (2, N'Aire acondicionado', N'AC-003',  N'Oficinas Administrativas'),
 -- Cliente 3: Condominio Vista Mar (IDs 7..8)
 (3, N'Ascensor',           N'ASC-004', N'Torre Mar - Sótano 2'),
 (3, N'Ascensor',           N'ASC-005', N'Torre Sol - Sótano 1'),
 -- Cliente 4: Centro Empresarial San Isidro (IDs 9..11)
 (4, N'Ascensor',           N'ASC-006', N'Batería Ejecutiva Piso 1-15'),
 (4, N'Aire acondicionado', N'AC-004',  N'Sala de Servidores Piso 4'),
 (4, N'Aire acondicionado', N'AC-005',  N'Directorio Piso 12'),
 -- Cliente 5: Clínica Santa Beatriz S.A. (IDs 12..13)
 (5, N'Ascensor',           N'ASC-007', N'Montacamillas Emergencia'),
 (5, N'Aire acondicionado', N'AC-006',  N'Unidad de Cuidados Intensivos'),
 -- Cliente 6: Almacenes Logísticos del Sur SAC (IDs 14..15)
 (6, N'Activo industrial',  N'IND-012', N'Montacargas Hidráulico Bahía 3'),
 (6, N'Activo industrial',  N'IND-013', N'Faja Transportadora Principal'),
 -- Cliente 7: Mall del Sur Lima SAC (IDs 16..17)
 (7, N'Ascensor',           N'ASC-008', N'Panorámico Patio de Comidas'),
 (7, N'Aire acondicionado', N'AC-007',  N'Chiller Central Nivel 2'),
 -- Cliente 8: Torre Corporativa Miraflores (IDs 18..19)
 (8, N'Ascensor',           N'ASC-009', N'Ascensor VIP Piso 1-20'),
 (8, N'Aire acondicionado', N'AC-008',  N'Data Center Sótano 1'),
 -- Cliente 9: Universidad Tecnológica del Pacífico (IDs 20..21)
 (9, N'Ascensor',           N'ASC-010', N'Pabellón A - Biblioteca'),
 (9, N'Aire acondicionado', N'AC-009',  N'Auditorio Magno'),
 -- Cliente 10: Laboratorios FarmaSalud SAC (IDs 22..24)
 (10, N'Activo industrial', N'IND-014', N'Autoclave Esterilización N° 1'),
 (10, N'Activo industrial', N'IND-015', N'Compresor Neumático Planta'),
 (10, N'Aire acondicionado', N'AC-010', N'Sala Limpia ISO-7');

/* =========================================================================
   4. TÉCNICOS (6 técnicos: 4 con carga operativa y 2 libres/disponibles)
   ========================================================================= */
INSERT INTO Tecnico (Nombre, DNI, Especialidad, Usuario, Clave) VALUES
 (N'Carlos Mendoza Ríos',   '45128931', N'Ascensores',         N'tec01', N'1234'), -- ID 1 (Ascensores)
 (N'Luis Fernando Paredes', '46239012', N'Aire acondicionado', N'tec02', N'1234'), -- ID 2 (Aire acondicionado)
 (N'Jorge Ramírez Quispe',  '47340123', N'Activo industrial',  N'tec03', N'1234'), -- ID 3 (Activo industrial)
 (N'Miguel Ángel Torres',   '48451234', N'Ascensores',         N'tec04', N'1234'), -- ID 4 (Disponible hoy)
 (N'Roberto Salazar Vega',  '49562345', N'Aire acondicionado', N'tec05', N'1234'), -- ID 5 (Aire acondicionado)
 (N'Andrés Castro Huamán',  '40673456', N'Activo industrial',  N'tec06', N'1234'); -- ID 6 (Disponible hoy)

/* =========================================================================
   5. ÓRDENES DE TRABAJO EN DICIEMBRE 2026 (26 órdenes en total)
      - 10 Completadas (del 01 al 06 de diciembre de 2026 -> pinta 6 días)
      - 5 En proceso   (06 y 07 de diciembre de 2026)
      - 11 Pendientes  (del 07 al 16 de diciembre de 2026)
   ========================================================================= */
INSERT INTO OrdenTrabajo (IdEquipo, IdTecnico, FechaProgramada, Estado) VALUES
 -- COMPLETADAS (IDs 1..10)
 (1,  1, '2026-12-01 09:30:00', N'Completada'), -- Orden 1:  ASC-001 (tec01)
 (4,  3, '2026-12-01 14:15:00', N'Completada'), -- Orden 2:  IND-010 (tec03)
 (10, 2, '2026-12-02 10:00:00', N'Completada'), -- Orden 3:  AC-004  (tec02)
 (12, 1, '2026-12-03 08:45:00', N'Completada'), -- Orden 4:  ASC-007 (tec01)
 (17, 5, '2026-12-03 15:30:00', N'Completada'), -- Orden 5:  AC-007  (tec05)
 (22, 3, '2026-12-04 11:00:00', N'Completada'), -- Orden 6:  IND-014 (tec03)
 (16, 1, '2026-12-05 09:15:00', N'Completada'), -- Orden 7:  ASC-008 (tec01)
 (19, 2, '2026-12-05 16:00:00', N'Completada'), -- Orden 8:  AC-008  (tec02)
 (20, 1, '2026-12-06 08:30:00', N'Completada'), -- Orden 9:  ASC-010 (tec01)
 (24, 5, '2026-12-06 11:45:00', N'Completada'), -- Orden 10: AC-010  (tec05)

 -- EN PROCESO (IDs 11..15)
 (7,  1, '2026-12-06 14:00:00', N'En proceso'), -- Orden 11: ASC-004 (tec01)
 (11, 2, '2026-12-06 15:00:00', N'En proceso'), -- Orden 12: AC-005  (tec02)
 (5,  3, '2026-12-06 16:30:00', N'En proceso'), -- Orden 13: IND-011 (tec03)
 (18, 1, '2026-12-07 09:00:00', N'En proceso'), -- Orden 14: ASC-009 (tec01)
 (21, 5, '2026-12-07 10:30:00', N'En proceso'), -- Orden 15: AC-009  (tec05)

 -- PENDIENTES (IDs 16..26)
 (2,  1, '2026-12-07 14:00:00', N'Pendiente'),  -- Orden 16: ASC-002 (tec01)
 (9,  1, '2026-12-08 09:00:00', N'Pendiente'),  -- Orden 17: ASC-006 (tec01)
 (8,  1, '2026-12-09 11:00:00', N'Pendiente'),  -- Orden 18: ASC-005 (tec01)
 (3,  2, '2026-12-07 11:00:00', N'Pendiente'),  -- Orden 19: AC-001  (tec02)
 (6,  2, '2026-12-08 15:00:00', N'Pendiente'),  -- Orden 20: AC-003  (tec02)
 (13, 2, '2026-12-10 09:30:00', N'Pendiente'),  -- Orden 21: AC-006  (tec02)
 (14, 3, '2026-12-08 10:00:00', N'Pendiente'),  -- Orden 22: IND-012 (tec03)
 (15, 3, '2026-12-11 14:30:00', N'Pendiente'),  -- Orden 23: IND-013 (tec03)
 (23, 3, '2026-12-14 09:00:00', N'Pendiente'),  -- Orden 24: IND-015 (tec03)
 (1,  1, '2026-12-15 10:00:00', N'Pendiente'),  -- Orden 25: ASC-001 (tec01 - preventivo quincenal)
 (10, 5, '2026-12-16 11:00:00', N'Pendiente');  -- Orden 26: AC-004  (tec05 - seguimiento)

/* =========================================================================
   6. INSPECCIONES COMPLETADAS EN DICIEMBRE 2026 (IDs 1..10 -> Órdenes 1..10)
      - 5 en estado 'Bien'
      - 2 en estado 'Regular'
      - 3 en estado 'Malo' (uno por cada tipo de equipo para alertas urgentes)
   ========================================================================= */
INSERT INTO Inspeccion (IdOrden, FechaHoraReal, Observaciones, EstadoGeneral) VALUES
 (1,  '2026-12-01 11:10:00', N'Cabina, poleas y frenos electromecánicos operando dentro de parámetros.',                   N'Bien'),
 (2,  '2026-12-01 16:05:00', N'Desgaste leve en faja de transmisión; se recomienda reemplazo en próxima visita.',            N'Regular'),
 (3,  '2026-12-02 11:45:00', N'URGENTE: Fuga de gas refrigerante R-410A y temperatura crítica en Sala de Servidores.',         N'Malo'),
 (4,  '2026-12-03 10:20:00', N'Montacamillas de emergencia operativo; sensores de puerta y nivelación conformes.',           N'Bien'),
 (5,  '2026-12-03 17:10:00', N'Chiller central limpio, presiones estables y drenaje sin obstrucciones.',                     N'Bien'),
 (6,  '2026-12-04 13:00:00', N'URGENTE: Válvula de alivio con pérdida de presión y sobrecalentamiento en resistencia.',        N'Malo'),
 (7,  '2026-12-05 11:30:00', N'URGENTE: Vibración anormal en motor de tracción y desnivelación de 2 cm en piso 2.',          N'Malo'),
 (8,  '2026-12-05 17:40:00', N'Equipo de precisión en Data Center operando a 19.5°C constantes.',                            N'Bien'),
 (9,  '2026-12-06 10:15:00', N'Luz de emergencia de cabina con baja intensidad; batería de respaldo por renovar.',           N'Regular'),
 (10, '2026-12-06 13:20:00', N'Filtros HEPA verificados y presión diferencial conforme en Sala Limpia ISO-7.',               N'Bien');

/* =========================================================================
   7. CHECKLIST DE 5 ÍTEMS POR PROTOCOLO DE EQUIPO (50 registros: Bien/Regular/Malo)
   ========================================================================= */
INSERT INTO ItemChecklist (IdInspeccion, NombreItem, Resultado, Observacion) VALUES
 -- Inspección 1: ASC-001 (Ascensor - Bien)
 (1, N'Sistema de tracción y cables',       N'Bien',    NULL),
 (1, N'Frenos electromecánicos',            N'Bien',    NULL),
 (1, N'Nivelación en pisos',                N'Bien',    NULL),
 (1, N'Sensores de apertura de puertas',    N'Bien',    NULL),
 (1, N'Iluminación y alarma de emergencia', N'Bien',    NULL),

 -- Inspección 2: IND-010 (Activo industrial - Regular)
 (2, N'Estado de motor y transmisión',      N'Regular', N'Faja presenta desgaste superficial en borde interno'),
 (2, N'Tablero eléctrico y protecciones',   N'Bien',    NULL),
 (2, N'Sistema de lubricación',             N'Bien',    NULL),
 (2, N'Sensores y paradas de emergencia',   N'Bien',    NULL),
 (2, N'Estructura y anclajes',              N'Bien',    NULL),

 -- Inspección 3: AC-004 (Aire acondicionado - Malo)
 (3, N'Presión de gas refrigerante',        N'Malo',    N'Baja presión detectada por fuga en válvula de servicio'),
 (3, N'Temperatura de salida de aire',      N'Malo',    N'Salida a 24.5°C, fuera de rango permitido para servidores'),
 (3, N'Limpieza de filtros y serpentín',    N'Regular', N'Acumulación moderada de polvo en serpentín evaporador'),
 (3, N'Consumo eléctrico del compresor',    N'Bien',    NULL),
 (3, N'Drenaje de condensado',              N'Bien',    NULL),

 -- Inspección 4: ASC-007 (Ascensor - Bien)
 (4, N'Sistema de tracción y cables',       N'Bien',    NULL),
 (4, N'Frenos electromecánicos',            N'Bien',    NULL),
 (4, N'Nivelación en pisos',                N'Bien',    NULL),
 (4, N'Sensores de apertura de puertas',    N'Bien',    NULL),
 (4, N'Iluminación y alarma de emergencia', N'Bien',    NULL),

 -- Inspección 5: AC-007 (Aire acondicionado - Bien)
 (5, N'Presión de gas refrigerante',        N'Bien',    NULL),
 (5, N'Temperatura de salida de aire',      N'Bien',    NULL),
 (5, N'Limpieza de filtros y serpentín',    N'Bien',    NULL),
 (5, N'Consumo eléctrico del compresor',    N'Bien',    NULL),
 (5, N'Drenaje de condensado',              N'Bien',    NULL),

 -- Inspección 6: IND-014 (Activo industrial - Malo)
 (6, N'Estado de motor y transmisión',      N'Bien',    NULL),
 (6, N'Tablero eléctrico y protecciones',   N'Malo',    N'Contactor principal con recalentamiento en fase R'),
 (6, N'Sistema de lubricación',             N'Bien',    NULL),
 (6, N'Sensores y paradas de emergencia',   N'Malo',    N'Válvula de alivio no retiene presión nominal de esterilización'),
 (6, N'Estructura y anclajes',              N'Bien',    NULL),

 -- Inspección 7: ASC-008 (Ascensor - Malo)
 (7, N'Sistema de tracción y cables',       N'Malo',    N'Vibración excesiva en rodamiento de polea tractora'),
 (7, N'Frenos electromecánicos',            N'Regular', N'Requiere recalibración de zapata izquierda'),
 (7, N'Nivelación en pisos',                N'Malo',    N'Desfase de 2 cm respecto al nivel de piso 2'),
 (7, N'Sensores de apertura de puertas',    N'Bien',    NULL),
 (7, N'Iluminación y alarma de emergencia', N'Bien',    NULL),

 -- Inspección 8: AC-008 (Aire acondicionado - Bien)
 (8, N'Presión de gas refrigerante',        N'Bien',    NULL),
 (8, N'Temperatura de salida de aire',      N'Bien',    NULL),
 (8, N'Limpieza de filtros y serpentín',    N'Bien',    NULL),
 (8, N'Consumo eléctrico del compresor',    N'Bien',    NULL),
 (8, N'Drenaje de condensado',              N'Bien',    NULL),

 -- Inspección 9: ASC-010 (Ascensor - Regular)
 (9, N'Sistema de tracción y cables',       N'Bien',    NULL),
 (9, N'Frenos electromecánicos',            N'Bien',    NULL),
 (9, N'Nivelación en pisos',                N'Bien',    NULL),
 (9, N'Sensores de apertura de puertas',    N'Bien',    NULL),
 (9, N'Iluminación y alarma de emergencia', N'Regular', N'Batería de luz de emergencia con autonomía reducida'),

 -- Inspección 10: AC-010 (Aire acondicionado - Bien)
 (10, N'Presión de gas refrigerante',       N'Bien',    NULL),
 (10, N'Temperatura de salida de aire',     N'Bien',    NULL),
 (10, N'Limpieza de filtros y serpentín',   N'Bien',    NULL),
 (10, N'Consumo eléctrico del compresor',   N'Bien',    NULL),
 (10, N'Drenaje de condensado',             N'Bien',    NULL);
GO