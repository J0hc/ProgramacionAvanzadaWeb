
IF DB_ID('ClinicaSaludsDB') IS NULL
BEGIN
    CREATE DATABASE ClinicaSaludsDB;
END
GO

USE ClinicaSaludsDB;
GO


IF OBJECT_ID('dbo.Citas', 'U') IS NOT NULL DROP TABLE dbo.Citas;
IF OBJECT_ID('dbo.Doctores', 'U') IS NOT NULL DROP TABLE dbo.Doctores;
IF OBJECT_ID('dbo.Pacientes', 'U') IS NOT NULL DROP TABLE dbo.Pacientes;
IF OBJECT_ID('dbo.Especialidades', 'U') IS NOT NULL DROP TABLE dbo.Especialidades;
IF OBJECT_ID('dbo.Usuarios', 'U') IS NOT NULL DROP TABLE dbo.Usuarios;
GO

-- Tabla de pacientes
CREATE TABLE dbo.Pacientes (
    PacienteId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Identificacion NVARCHAR(30) NOT NULL,
    Telefono NVARCHAR(20) NOT NULL,
    Correo NVARCHAR(100) NULL,
    FechaNacimiento DATE NULL
);
GO

--Tabla de especialidades
CREATE TABLE dbo.Especialidades (
    EspecialidadId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250) NULL
);
GO

-- Tabla de doctores
CREATE TABLE dbo.Doctores (
    DoctorId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(20) NULL,
    Correo NVARCHAR(100) NULL,
    EspecialidadId INT NOT NULL,
    CONSTRAINT FK_Doctores_Especialidades
        FOREIGN KEY (EspecialidadId)
        REFERENCES dbo.Especialidades(EspecialidadId)
);
GO

-- Tabla de citas
CREATE TABLE dbo.Citas (
    CitaId INT IDENTITY(1,1) PRIMARY KEY,
    PacienteId INT NOT NULL,
    DoctorId INT NOT NULL,
    Fecha DATE NOT NULL,
    Hora TIME NOT NULL,
    Estado NVARCHAR(30) NOT NULL,
    Motivo NVARCHAR(250) NULL,
    CONSTRAINT FK_Citas_Pacientes
        FOREIGN KEY (PacienteId)
        REFERENCES dbo.Pacientes(PacienteId),
    CONSTRAINT FK_Citas_Doctores
        FOREIGN KEY (DoctorId)
        REFERENCES dbo.Doctores(DoctorId)
);
GO

-- Tabla de usuarios del sistema
CREATE TABLE dbo.Usuarios (
    UsuarioId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Correo NVARCHAR(100) NOT NULL,
    Contrasena NVARCHAR(100) NOT NULL,
    Rol NVARCHAR(50) NOT NULL
);
GO

-- Datos de prueba
INSERT INTO dbo.Especialidades (Nombre, Descripcion)
VALUES 
('Medicina General', 'Atención médica general para pacientes.'),
('Pediatría', 'Atención médica para niños y adolescentes.'),
('Dermatología', 'Atención relacionada con la piel.');

INSERT INTO dbo.Pacientes (Nombre, Identificacion, Telefono, Correo, FechaNacimiento)
VALUES
('Carlos Ramírez', '101110111', '8888-1111', 'carlos@email.com', '1995-04-15'),
('María González', '202220222', '8888-2222', 'maria@email.com', '1988-09-20'),
('Ana Rodríguez', '303330333', '8888-3333', 'ana@email.com', '2001-01-10');

INSERT INTO dbo.Doctores (Nombre, Telefono, Correo, EspecialidadId)
VALUES
('Dr. Luis Méndez', '2222-1111', 'lmendez@clinica.com', 1),
('Dra. Sofía Vargas', '2222-2222', 'svargas@clinica.com', 2),
('Dr. Andrés Castro', '2222-3333', 'acastro@clinica.com', 3);

INSERT INTO dbo.Usuarios (Nombre, Correo, Contrasena, Rol)
VALUES
('Recepción Principal', 'recepcion@clinica.com', '12345', 'Recepcionista'),
('Administrador', 'admin@clinica.com', '12345', 'Administrador');

INSERT INTO dbo.Citas (PacienteId, DoctorId, Fecha, Hora, Estado, Motivo)
VALUES
(1, 1, '2026-07-15', '09:00', 'Programada', 'Consulta general'),
(2, 2, '2026-07-15', '10:30', 'Programada', 'Consulta pediátrica'),
(3, 3, '2026-07-16', '14:00', 'Programada', 'Revisión dermatológica');
GO

-- Consultas de verificación
SELECT * FROM dbo.Pacientes;
SELECT * FROM dbo.Especialidades;
SELECT * FROM dbo.Doctores;
SELECT * FROM dbo.Usuarios;
SELECT * FROM dbo.Citas;

-- Consulta con relaciones
SELECT 
    c.CitaId,
    p.Nombre AS Paciente,
    d.Nombre AS Doctor,
    e.Nombre AS Especialidad,
    c.Fecha,
    c.Hora,
    c.Estado,
    c.Motivo
FROM dbo.Citas c
INNER JOIN dbo.Pacientes p ON c.PacienteId = p.PacienteId
INNER JOIN dbo.Doctores d ON c.DoctorId = d.DoctorId
INNER JOIN dbo.Especialidades e ON d.EspecialidadId = e.EspecialidadId
ORDER BY c.Fecha, c.Hora;
GO