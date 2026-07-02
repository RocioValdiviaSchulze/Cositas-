# Cositas-
Evaluación proyecto personal Rocío Valdivia
Pude crear el diseño de todas las pantallas para Usuario, Categoria y Producto.

Esta el crud completo de Usuario y Categoria, me faltaron algunas cosas en producto.

Tuve unos problemas con la base de datos, no me aparece que se guardan los usuarios... Pero cuando los ingreso en la pagina me aparece en la tablita.

Script

CREATE DATABASE Cositas;

USE Cositas;



CREATE TABLE Usuarios (

    id INT AUTO_INCREMENT PRIMARY KEY,

    nombre_completo VARCHAR(100) NOT NULL,

    correo VARCHAR(100) NOT NULL UNIQUE,

    contrasena VARCHAR(255) NOT NULL

);



CREATE TABLE Categorias (

    id INT AUTO_INCREMENT PRIMARY KEY,

    nombre VARCHAR(50) NOT NULL UNIQUE

);



CREATE TABLE Productos (

    id INT AUTO_INCREMENT PRIMARY KEY,

    nombre VARCHAR(100) NOT NULL,

    marca VARCHAR(50),

    precio DECIMAL(10, 2) NOT NULL,

    fecha_compra DATE,

    fecha_vencimiento DATE,

    cantidad INT NOT NULL,

    estado VARCHAR(20) NOT NULL

); 
