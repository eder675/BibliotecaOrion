SELECT @@SERVERNAME;

CREATE DATABASE BibliotecaOrionDB;
GO

USE BibliotecaOrionDB;
GO

CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(50) NOT NULL,
    Apellido NVARCHAR(50) NOT NULL,
    Anio NVARCHAR(10) NOT NULL,
    Carnet NVARCHAR(20) NOT NULL,
    Carrera NVARCHAR(100) NOT NULL,
    Contrasena NVARCHAR(50) NOT NULL
);

INSERT INTO Usuarios (Nombre, Apellido, Anio, Carnet, Carrera, Contrasena)
VALUES ('Admin', 'admin', '2° Año', 'CM2025001', 'Ingeniería en Sistemas', '1234');

SELECT * FROM Usuarios;

CREATE TABLE Libros (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Categoria NVARCHAR(100) NOT NULL,
    Proveedor NVARCHAR(100) NOT NULL,
    Editorial NVARCHAR(100) NOT NULL,
    Estado NVARCHAR(20) NOT NULL
);

INSERT INTO Libros (Nombre, Categoria, Proveedor, Editorial, Estado) VALUES
('Cien Años de Soledad', 'Novela', 'Distribuidora Alfa', 'Editorial Sudamericana', 'Disponible'),
('El Principito', 'Ficción', 'Libros LTDA', 'Reynal & Hitchcock', 'Disponible'),
('Matemáticas I', 'Educativo', 'Educa S.A.', 'Santillana', 'No Disponible'),
('Historia Universal', 'Historia', 'ProveBooks', 'McGraw-Hill', 'Disponible'),
('Don Quijote de la Mancha', 'Novela', 'Distribuidora Cervantes', 'Planeta', 'Disponible'),
('Álgebra de Baldor', 'Educativo', 'Educa S.A.', 'Publicaciones Cultural', 'Disponible'),
('La Odisea', 'Clásico', 'Libros Clásicos', 'Penguin Books', 'No Disponible'),
('El Arte de la Guerra', 'Estrategia', 'ProveBooks', 'Ediciones Gredos', 'Disponible'),
('Biología Moderna', 'Educativo', 'Distribuidora Alfa', 'McGraw-Hill', 'Disponible'),
('Crónica de una Muerte Anunciada', 'Novela', 'Libros LTDA', 'Editorial Norma', 'Disponible'),
('Cálculo I', 'Educativo', 'Educa S.A.', 'Pearson', 'No Disponible'),
('Programación en C#', 'Tecnología', 'ProveBooks', 'Microsoft Press', 'Disponible'),
('La Divina Comedia', 'Clásico', 'Libros Clásicos', 'Editorial Porrúa', 'Disponible'),
('Física General', 'Educativo', 'Distribuidora Alfa', 'Santillana', 'No Disponible'),
('Química Básica', 'Educativo', 'Distribuidora Alfa', 'McGraw-Hill', 'Disponible'),
('1984', 'Ficción', 'Libros LTDA', 'Secker & Warburg', 'Disponible'),
('El Código Da Vinci', 'Misterio', 'Libros LTDA', 'Doubleday', 'No Disponible'),
('La Sombra del Viento', 'Novela', 'Distribuidora Cervantes', 'Planeta', 'Disponible'),
('Aprende Java', 'Tecnología', 'ProveBooks', 'Oracle Press', 'Disponible'),
('Geografía Mundial', 'Educativo', 'Educa S.A.', 'Santillana', 'No Disponible'),
('Introducción a la Filosofía', 'Filosofía', 'ProveBooks', 'Siglo XXI', 'Disponible'),
('Microeconomía', 'Economía', 'Distribuidora Alfa', 'Pearson', 'No Disponible'),
('Marketing Digital', 'Negocios', 'Libros LTDA', 'Anaya Multimedia', 'Disponible'),
('Redes de Computadoras', 'Tecnología', 'ProveBooks', 'McGraw-Hill', 'Disponible');

CREATE TABLE Prestamos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NombreUsuario NVARCHAR(100) NOT NULL,
    ApellidoUsuario NVARCHAR(100) NOT NULL,
    LibroPrestado NVARCHAR(100) NOT NULL,
    FechaPrestamo DATE NOT NULL DEFAULT(GETDATE()),
    Carnet NVARCHAR(50) NOT NULL,
    Carrera NVARCHAR(100) NOT NULL
);

-- Procedimiento para iniciar sesión
CREATE PROCEDURE sp_LoginUsuario
    @Carnet NVARCHAR(20),
    @Contrasena NVARCHAR(50)
AS
BEGIN
    SELECT * FROM Usuarios
    WHERE Carnet = @Carnet AND Contrasena = @Contrasena;
END;
GO

-- Procedimiento para registrar un nuevo usuario
CREATE PROCEDURE sp_RegistrarUsuario
    @Nombre NVARCHAR(50),
    @Apellido NVARCHAR(50),
    @Anio NVARCHAR(10),
    @Carnet NVARCHAR(20),
    @Carrera NVARCHAR(100),
    @Contrasena NVARCHAR(50)
AS
BEGIN
    INSERT INTO Usuarios (Nombre, Apellido, Anio, Carnet, Carrera, Contrasena)
    VALUES (@Nombre, @Apellido, @Anio, @Carnet, @Carrera, @Contrasena);
END;
GO

-- Procedimiento para buscar libros disponibles por nombre
CREATE PROCEDURE sp_BuscarLibroPorNombre
    @Nombre NVARCHAR(100)
AS
BEGIN
    SELECT * FROM Libros
    WHERE Nombre LIKE '%' + @Nombre + '%' AND Estado = 'Disponible';
END;
GO

-- Procedimiento para prestar un libro
CREATE PROCEDURE sp_PrestarLibro
    @NombreUsuario NVARCHAR(100),
    @ApellidoUsuario NVARCHAR(100),
    @LibroPrestado NVARCHAR(100),
    @Carnet NVARCHAR(50),
    @Carrera NVARCHAR(100)
AS
BEGIN
    -- Insertar el préstamo
    INSERT INTO Prestamos (NombreUsuario, ApellidoUsuario, LibroPrestado, Carnet, Carrera)
    VALUES (@NombreUsuario, @ApellidoUsuario, @LibroPrestado, @Carnet, @Carrera);

    -- Actualizar el estado del libro a 'No Disponible'
    UPDATE Libros
    SET Estado = 'No Disponible'
    WHERE Nombre = @LibroPrestado;
END;
GO

-- Procedimiento para devolver un libro
CREATE PROCEDURE sp_DevolverLibro
    @LibroNombre NVARCHAR(100)
AS
BEGIN
    UPDATE Libros
    SET Estado = 'Disponible'
    WHERE Nombre = @LibroNombre;
END;
GO

-- Verificación final
SELECT * FROM Prestamos;
SELECT * FROM Libros;