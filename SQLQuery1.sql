 CREATE DATABASE usuariosencryptt;
 GO
 
 USE usuariosencryptt;
 GO
 
 CREATE TABLE Roles(
 	IdRol INT PRIMARY KEY IDENTITY(1,1),
 	NombreRol NVARCHAR(50) UNIQUE NOT NULL);
 GO

 CREATE TABLE Usuarios (
 	IdUsuario INT PRIMARY KEY IDENTITY,
 	NombreUsuario NVARCHAR(100),
 	EmailUsuario NVARCHAR(100) UNIQUE,
 	claveUsuario NVARCHAR(255),
 	RolId INT,
 	FOREIGN KEY (RolId) REFERENCES Roles(IdRol));
 GO
 
 INSERT INTO Roles (NombreRol)
 VALUES ('Administrador'), ('Empleado');

 select * from Usuarios
