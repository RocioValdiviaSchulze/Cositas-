# Cositas-
Evaluación proyecto personal Rocío Valdivia
La aplicación es un sistema llamado "Inventario de Cositas" que cuenta con 3 tablas... -Usuarios -Categorias -Productos Cada tabla tiene el CRUD, aunque me quedaron algunos detalles.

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
