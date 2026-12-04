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
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204105641_Baseline'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261204105641_Baseline', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204112620_AddProfilesAndProjects'
)
BEGIN
    CREATE TABLE [EmployeeProfiles] (
        [Id] int NOT NULL IDENTITY,
        [Phone] nvarchar(30) NULL,
        [EmergencyContact] nvarchar(150) NULL,
        [EmployeeId] int NOT NULL,
        CONSTRAINT [PK_EmployeeProfiles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EmployeeProfiles_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Employees] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204112620_AddProfilesAndProjects'
)
BEGIN
    CREATE TABLE [Projects] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(20) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Budget] decimal(18,2) NOT NULL,
        [StartDate] date NOT NULL,
        CONSTRAINT [PK_Projects] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204112620_AddProfilesAndProjects'
)
BEGIN
    CREATE TABLE [ProjectAssignments] (
        [EmployeeId] int NOT NULL,
        [ProjectId] int NOT NULL,
        [Role] nvarchar(50) NOT NULL,
        [HoursPerWeek] int NOT NULL,
        [AssignedOn] date NOT NULL,
        CONSTRAINT [PK_ProjectAssignments] PRIMARY KEY ([EmployeeId], [ProjectId]),
        CONSTRAINT [FK_ProjectAssignments_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Employees] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ProjectAssignments_Projects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [Projects] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204112620_AddProfilesAndProjects'
)
BEGIN
    CREATE UNIQUE INDEX [IX_EmployeeProfiles_EmployeeId] ON [EmployeeProfiles] ([EmployeeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204112620_AddProfilesAndProjects'
)
BEGIN
    CREATE INDEX [IX_ProjectAssignments_ProjectId] ON [ProjectAssignments] ([ProjectId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204112620_AddProfilesAndProjects'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Projects_Code] ON [Projects] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204112620_AddProfilesAndProjects'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261204112620_AddProfilesAndProjects', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204115337_AddProjectEndDate'
)
BEGIN
    ALTER TABLE [Projects] ADD [EndDate] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204115337_AddProjectEndDate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261204115337_AddProjectEndDate', N'10.0.15');
END;

COMMIT;
GO

