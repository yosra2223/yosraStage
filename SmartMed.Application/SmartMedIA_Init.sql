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
CREATE TABLE [IA_AuditLogs] (
    [AuditId] int NOT NULL IDENTITY,
    [TableName] nvarchar(max) NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [DateTime] datetime2 NOT NULL,
    [NewValues] nvarchar(max) NOT NULL,
    [PrimaryKey] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_IA_AuditLogs] PRIMARY KEY ([AuditId])
);

CREATE TABLE [IA_Benchmarks] (
    [Id] int NOT NULL IDENTITY,
    [Prompt] nvarchar(max) NOT NULL,
    [Response] nvarchar(max) NOT NULL,
    [Score] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [Source] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_IA_Benchmarks] PRIMARY KEY ([Id])
);

CREATE TABLE [IA_Corrections] (
    [CorrectionId] int NOT NULL IDENTITY,
    [ResponseId] int NOT NULL,
    [CorrectedText] nvarchar(max) NOT NULL,
    [CorrectionReason] nvarchar(max) NOT NULL,
    [CorrectedBy] nvarchar(max) NOT NULL,
    [CorrectedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_IA_Corrections] PRIMARY KEY ([CorrectionId])
);

CREATE TABLE [IA_LearningEvents] (
    [LearningId] int NOT NULL IDENTITY,
    [InputData] nvarchar(max) NOT NULL,
    [OutputData] nvarchar(max) NOT NULL,
    [Confidence] real NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [Source] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_IA_LearningEvents] PRIMARY KEY ([LearningId])
);

CREATE TABLE [IA_MedicalCases] (
    [Id] int NOT NULL IDENTITY,
    [Nom] nvarchar(450) NOT NULL,
    [Symptomes] nvarchar(max) NOT NULL,
    [Diagnostic] nvarchar(max) NOT NULL,
    [Recommandation] nvarchar(max) NOT NULL,
    [Valide] bit NOT NULL,
    CONSTRAINT [PK_IA_MedicalCases] PRIMARY KEY ([Id])
);

CREATE TABLE [IA_ModelOptions] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [SystemPrompt] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_IA_ModelOptions] PRIMARY KEY ([Id])
);

CREATE TABLE [IA_Models] (
    [ModelId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Version] nvarchar(max) NOT NULL,
    [Source] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [RegisteredAt] datetime2 NOT NULL,
    CONSTRAINT [PK_IA_Models] PRIMARY KEY ([ModelId])
);

CREATE TABLE [IA_Prompts] (
    [PromptId] int NOT NULL IDENTITY,
    [SessionId] uniqueidentifier NOT NULL,
    [ModelId] int NOT NULL,
    [PromptText] nvarchar(max) NOT NULL,
    [PromptType] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_IA_Prompts] PRIMARY KEY ([PromptId])
);

CREATE TABLE [IA_Responses] (
    [ResponseId] int NOT NULL IDENTITY,
    [PromptId] int NOT NULL,
    [ResponseText] nvarchar(max) NOT NULL,
    [TokensUsed] int NOT NULL,
    [LatencyMs] int NOT NULL,
    [Confidence] real NOT NULL,
    [GeneratedAt] datetime2 NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_IA_Responses] PRIMARY KEY ([ResponseId])
);

CREATE TABLE [IA_Sessions] (
    [SessionId] uniqueidentifier NOT NULL,
    [UserReference] nvarchar(max) NOT NULL,
    [StartedAt] datetime2 NOT NULL,
    [Context] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_IA_Sessions] PRIMARY KEY ([SessionId])
);

CREATE TABLE [IA_SimulationCases] (
    [CaseId] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Symptoms] nvarchar(max) NOT NULL,
    [ExpectedDiagnosis] nvarchar(max) NOT NULL,
    [DifficultyLevel] nvarchar(max) NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_IA_SimulationCases] PRIMARY KEY ([CaseId])
);

CREATE TABLE [IA_SimulationRuns] (
    [RunId] int NOT NULL IDENTITY,
    [CaseId] int NOT NULL,
    [ModelId] int NOT NULL,
    [PromptText] nvarchar(max) NOT NULL,
    [ResponseText] nvarchar(max) NOT NULL,
    [Score] real NOT NULL,
    [Passed] bit NOT NULL,
    [ExecutedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_IA_SimulationRuns] PRIMARY KEY ([RunId])
);

CREATE TABLE [IA_StorageRegistry] (
    [StorageId] int NOT NULL IDENTITY,
    [EntityType] nvarchar(max) NOT NULL,
    [EntityId] int NOT NULL,
    [SerializedJson] nvarchar(max) NOT NULL,
    [StoredAt] datetime2 NOT NULL,
    [IsLegacy] bit NOT NULL,
    CONSTRAINT [PK_IA_StorageRegistry] PRIMARY KEY ([StorageId])
);

CREATE TABLE [IA_TokenUsage] (
    [UsageId] int NOT NULL IDENTITY,
    [ResponseId] int NOT NULL,
    [PromptTokens] int NOT NULL,
    [ResponseTokens] int NOT NULL,
    [TotalTokens] AS [PromptTokens] + [ResponseTokens] PERSISTED,
    CONSTRAINT [PK_IA_TokenUsage] PRIMARY KEY ([UsageId])
);

CREATE INDEX [IX_IA_MedicalCases_Nom] ON [IA_MedicalCases] ([Nom]);

CREATE INDEX [IX_IA_Prompts_ModelId_SessionId] ON [IA_Prompts] ([ModelId], [SessionId]);

CREATE INDEX [IX_IA_Responses_PromptId] ON [IA_Responses] ([PromptId]);

CREATE INDEX [IX_IA_SimulationRuns_ModelId_CaseId] ON [IA_SimulationRuns] ([ModelId], [CaseId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930123414_InitialSmartMedIA', N'9.0.9');

COMMIT;
GO

