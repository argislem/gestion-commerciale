IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Clients] (
    [Id] int NOT NULL IDENTITY,
    [Nom] nvarchar(100) NOT NULL,
    [Prenom] nvarchar(100) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Telephone] nvarchar(20) NOT NULL,
    [Adresse] nvarchar(200) NOT NULL,
    [DateCreation] datetime2 NOT NULL,
    CONSTRAINT [PK_Clients] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Produits] (
    [Id] int NOT NULL IDENTITY,
    [Reference] nvarchar(50) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [PrixHT] decimal(18,2) NOT NULL,
    [Stock] int NOT NULL,
    [DateCreation] datetime2 NOT NULL,
    CONSTRAINT [PK_Produits] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Commandes] (
    [Id] int NOT NULL IDENTITY,
    [NumeroCommande] nvarchar(max) NOT NULL,
    [DateCommande] datetime2 NOT NULL,
    [Statut] nvarchar(max) NOT NULL,
    [TotalHT] decimal(18,2) NOT NULL,
    [TotalTTC] decimal(18,2) NOT NULL,
    [ClientId] int NOT NULL,
    CONSTRAINT [PK_Commandes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Commandes_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [LigneCommandes] (
    [Id] int NOT NULL IDENTITY,
    [ProduitId] int NOT NULL,
    [CommandeId] int NOT NULL,
    [Quantite] int NOT NULL,
    [PrixUnitaire] decimal(18,2) NOT NULL,
    [TotalLigne] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_LigneCommandes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_LigneCommandes_Commandes_CommandeId] FOREIGN KEY ([CommandeId]) REFERENCES [Commandes] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_LigneCommandes_Produits_ProduitId] FOREIGN KEY ([ProduitId]) REFERENCES [Produits] ([Id]) ON DELETE NO ACTION
);
GO

CREATE INDEX [IX_Commandes_ClientId] ON [Commandes] ([ClientId]);
GO

CREATE INDEX [IX_LigneCommandes_CommandeId] ON [LigneCommandes] ([CommandeId]);
GO

CREATE INDEX [IX_LigneCommandes_ProduitId] ON [LigneCommandes] ([ProduitId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260707141501_InitialCreate', N'8.0.8');
GO

COMMIT;
GO

