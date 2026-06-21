-- ============================================================
-- Script de criação do banco de dados - AddressManager
-- Banco: SQL Server
-- ============================================================

CREATE DATABASE AddressManager;
GO

USE AddressManager;
GO

-- Tabela de Usuários
CREATE TABLE Usuarios (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Nome     NVARCHAR(100) NOT NULL,
    Usuario  NVARCHAR(50)  NOT NULL,
    Senha    NVARCHAR(255) NOT NULL,           -- SHA-256 em hex (minúsculas)
    CONSTRAINT UQ_Usuarios_Usuario UNIQUE (Usuario)
);
GO

-- Tabela de Endereços
CREATE TABLE Enderecos (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Cep         NVARCHAR(9)   NOT NULL,
    Logradouro  NVARCHAR(200) NOT NULL,
    Complemento NVARCHAR(200) NULL,
    Bairro      NVARCHAR(100) NOT NULL,
    Cidade      NVARCHAR(100) NOT NULL,
    Uf          NVARCHAR(2)   NOT NULL,
    Numero      NVARCHAR(20)  NOT NULL,
    UserId      INT           NOT NULL,
    CONSTRAINT FK_Enderecos_Usuarios
        FOREIGN KEY (UserId) REFERENCES Usuarios(Id) ON DELETE CASCADE
);
GO

-- Índice para agilizar consultas por usuário
CREATE INDEX IX_Enderecos_UserId ON Enderecos(UserId);
GO

-- ============================================================
-- Usuário padrão para testes
-- Usuário: admin | Senha: admin123
-- Hash SHA-256 de "admin123" (UTF-8, hex minúsculas):
-- ============================================================
INSERT INTO Usuarios (Nome, Usuario, Senha)
VALUES (
    'Administrador',
    'admin',
    '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a'
);
GO
