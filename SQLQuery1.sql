CREATE DATABASE VehicleDB;
GO

USE VehicleDB;
GO

CREATE TABLE VehiculePositions
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    VehiculeName NVARCHAR(50),
    Latitude FLOAT,
    Longitude FLOAT,
    Timestamp DATETIME
);
