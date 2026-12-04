-- PolarisCar database schema for SQL Server / SQL LocalDB
-- Target: PolarisCarDb
-- The application also creates missing tables and seeds development users through DbInitializer.

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
SET NOCOUNT ON;
GO

IF DB_ID(N'PolarisCarDb') IS NULL
BEGIN
	CREATE DATABASE [PolarisCarDb];
END
GO

USE [PolarisCarDb];
GO

IF OBJECT_ID(N'dbo.NotificationOutboxMessages', N'U') IS NULL
CREATE TABLE [dbo].[NotificationOutboxMessages]
(
	[Id] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [PK_NotificationOutboxMessages] PRIMARY KEY,
	[WorkOrderId] UNIQUEIDENTIFIER NOT NULL,
	[EventType] NVARCHAR(100) NOT NULL,
	[Channel] NVARCHAR(100) NOT NULL CONSTRAINT [DF_NotificationOutboxMessages_Channel] DEFAULT (N'Email'),
	[Recipient] NVARCHAR(320) NOT NULL,
	[RecipientUserId] UNIQUEIDENTIFIER NOT NULL,
	[PayloadJson] NVARCHAR(MAX) NOT NULL,
	[DedupKey] NVARCHAR(200) NOT NULL,
	[CreatedAtUtc] DATETIMEOFFSET NOT NULL,
	[Attempts] INT NOT NULL CONSTRAINT [DF_NotificationOutboxMessages_Attempts] DEFAULT (0),
	[NextAttemptAtUtc] DATETIMEOFFSET NOT NULL,
	[SentAtUtc] DATETIMEOFFSET NULL,
	[LastError] NVARCHAR(4000) NULL,
	CONSTRAINT [UQ_NotificationOutboxMessages_DedupKey] UNIQUE ([DedupKey])
);
GO

IF OBJECT_ID(N'dbo.WorkOrderHistory', N'U') IS NULL
CREATE TABLE [dbo].[WorkOrderHistory]
(
	[Id] BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_WorkOrderHistory] PRIMARY KEY,
	[WorkOrderId] UNIQUEIDENTIFIER NOT NULL,
	[TimestampUtc] DATETIMEOFFSET NOT NULL,
	[UserId] UNIQUEIDENTIFIER NULL,
	[UserName] NVARCHAR(200) NOT NULL,
	[ActorRole] NVARCHAR(50) NULL,
	[Action] NVARCHAR(200) NOT NULL,
	[FromStatus] NVARCHAR(50) NULL,
	[ToStatus] NVARCHAR(50) NULL,
	[Field] NVARCHAR(200) NULL,
	[OldValue] NVARCHAR(4000) NULL,
	[NewValue] NVARCHAR(4000) NULL,
	[Comment] NVARCHAR(4000) NULL,
	CONSTRAINT [CK_WorkOrderHistory_ActorRole] CHECK ([ActorRole] IS NULL OR [ActorRole] IN (N'Initiator', N'Owner', N'Approver')),
	CONSTRAINT [CK_WorkOrderHistory_FromStatus] CHECK ([FromStatus] IS NULL OR [FromStatus] IN (N'Draft', N'Open', N'Containment', N'RootCauseAnalysis', N'CorrectiveAction', N'Verification', N'Closed', N'Cancelled')),
	CONSTRAINT [CK_WorkOrderHistory_ToStatus] CHECK ([ToStatus] IS NULL OR [ToStatus] IN (N'Draft', N'Open', N'Containment', N'RootCauseAnalysis', N'CorrectiveAction', N'Verification', N'Closed', N'Cancelled'))
);
GO

IF OBJECT_ID(N'dbo.WorkOrderAttachments', N'U') IS NULL
CREATE TABLE [dbo].[WorkOrderAttachments]
(
	[Id] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [PK_WorkOrderAttachments] PRIMARY KEY,
	[WorkOrderId] UNIQUEIDENTIFIER NOT NULL,
	[FileName] NVARCHAR(255) NOT NULL,
	[ContentType] NVARCHAR(255) NOT NULL CONSTRAINT [DF_WorkOrderAttachments_ContentType] DEFAULT (N'application/octet-stream'),
	[SizeBytes] BIGINT NOT NULL,
	[StoredName] NVARCHAR(255) NOT NULL,
	[Sha256] NVARCHAR(128) NOT NULL,
	[UploadedById] UNIQUEIDENTIFIER NOT NULL,
	[UploadedAtUtc] DATETIMEOFFSET NOT NULL,
	[DeletedById] UNIQUEIDENTIFIER NULL,
	[DeletedAtUtc] DATETIMEOFFSET NULL,
	CONSTRAINT [CK_WorkOrderAttachments_SizeBytes] CHECK ([SizeBytes] > 0)
);
GO

IF OBJECT_ID(N'dbo.WorkOrders', N'U') IS NULL
CREATE TABLE [dbo].[WorkOrders]
(
	[Id] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [PK_WorkOrders] PRIMARY KEY,
	[Number] NVARCHAR(30) NOT NULL,
	[Title] NVARCHAR(200) NOT NULL,
	[Description] NVARCHAR(4000) NOT NULL,
	[Source] NVARCHAR(100) NOT NULL,
	[Severity] NVARCHAR(50) NOT NULL,
	[Status] NVARCHAR(50) NOT NULL,
	[Plant] NVARCHAR(100) NOT NULL,
	[Line] NVARCHAR(100) NULL,
	[PartNumber] NVARCHAR(100) NULL,
	[InitiatorId] UNIQUEIDENTIFIER NOT NULL,
	[OwnerId] UNIQUEIDENTIFIER NULL,
	[ApproverId] UNIQUEIDENTIFIER NULL,
	[DueDate] DATE NULL,
	[ContainmentAction] NVARCHAR(4000) NULL,
	[RootCause] NVARCHAR(4000) NULL,
	[CorrectiveActionPlan] NVARCHAR(4000) NULL,
	[VerificationNotes] NVARCHAR(4000) NULL,
	[CreatedAtUtc] DATETIMEOFFSET NOT NULL,
	[UpdatedAtUtc] DATETIMEOFFSET NOT NULL,
	[ClosedAtUtc] DATETIMEOFFSET NULL,
	[IsDeleted] BIT NOT NULL CONSTRAINT [DF_WorkOrders_IsDeleted] DEFAULT (0),
	[DeletedAtUtc] DATETIMEOFFSET NULL,
	[DeletedById] UNIQUEIDENTIFIER NULL,
	[DeleteReason] NVARCHAR(4000) NULL,
	[ConcurrencyToken] UNIQUEIDENTIFIER NOT NULL,
	CONSTRAINT [UQ_WorkOrders_Number] UNIQUE ([Number]),
	CONSTRAINT [CK_WorkOrders_Source] CHECK ([Source] IN (N'InternalAudit', N'CustomerComplaint', N'ProductionNonconformance', N'Supplier')),
	CONSTRAINT [CK_WorkOrders_Severity] CHECK ([Severity] IN (N'Low', N'Medium', N'High', N'Critical')),
	CONSTRAINT [CK_WorkOrders_Status] CHECK ([Status] IN (N'Draft', N'Open', N'Containment', N'RootCauseAnalysis', N'CorrectiveAction', N'Verification', N'Closed', N'Cancelled'))
);
GO

IF OBJECT_ID(N'dbo.UserSessions', N'U') IS NULL
CREATE TABLE [dbo].[UserSessions]
(
	[Id] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [PK_UserSessions] PRIMARY KEY,
	[UserId] UNIQUEIDENTIFIER NOT NULL,
	[Role] NVARCHAR(50) NOT NULL,
	[CreatedAtUtc] DATETIMEOFFSET NOT NULL,
	[ExpiresAtUtc] DATETIMEOFFSET NOT NULL,
	[RevokedAtUtc] DATETIMEOFFSET NULL,
	CONSTRAINT [CK_UserSessions_Role] CHECK ([Role] IN (N'Initiator', N'Owner', N'Approver'))
);
GO

IF OBJECT_ID(N'dbo.UserRoles', N'U') IS NULL
CREATE TABLE [dbo].[UserRoles]
(
	[UserId] UNIQUEIDENTIFIER NOT NULL,
	[Role] NVARCHAR(50) NOT NULL,
	CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [Role]),
	CONSTRAINT [CK_UserRoles_Role] CHECK ([Role] IN (N'Initiator', N'Owner', N'Approver'))
);
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE [dbo].[Users]
(
	[Id] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [PK_Users] PRIMARY KEY,
	[Username] NVARCHAR(100) NOT NULL,
	[DisplayName] NVARCHAR(200) NOT NULL,
	[Email] NVARCHAR(320) NOT NULL,
	[PasswordHash] NVARCHAR(512) NOT NULL,
	[IsActive] BIT NOT NULL CONSTRAINT [DF_Users_IsActive] DEFAULT (1),
	[CreatedAtUtc] DATETIMEOFFSET NOT NULL,
	[LastLoginAtUtc] DATETIMEOFFSET NULL,
	CONSTRAINT [UQ_Users_Username] UNIQUE ([Username]),
	CONSTRAINT [UQ_Users_Email] UNIQUE ([Email])
);
GO

IF NOT EXISTS
(
	SELECT 1
	FROM sys.foreign_keys
	WHERE [name] = N'FK_UserRoles_User'
	  AND [parent_object_id] = OBJECT_ID(N'dbo.UserRoles')
)
ALTER TABLE [dbo].[UserRoles] WITH CHECK
ADD CONSTRAINT [FK_UserRoles_User]
FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE;
GO

IF NOT EXISTS
(
	SELECT 1
	FROM sys.foreign_keys
	WHERE [name] = N'FK_UserSessions_User'
	  AND [parent_object_id] = OBJECT_ID(N'dbo.UserSessions')
)
ALTER TABLE [dbo].[UserSessions] WITH CHECK
ADD CONSTRAINT [FK_UserSessions_User]
FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE;
GO

IF NOT EXISTS
(
	SELECT 1
	FROM sys.foreign_keys
	WHERE [name] = N'FK_WorkOrderAttachments_WorkOrder'
	  AND [parent_object_id] = OBJECT_ID(N'dbo.WorkOrderAttachments')
)
ALTER TABLE [dbo].[WorkOrderAttachments] WITH CHECK
ADD CONSTRAINT [FK_WorkOrderAttachments_WorkOrder]
FOREIGN KEY ([WorkOrderId]) REFERENCES [dbo].[WorkOrders] ([Id]) ON DELETE CASCADE;
GO

IF NOT EXISTS
(
	SELECT 1
	FROM sys.foreign_keys
	WHERE [name] = N'FK_WorkOrderHistory_WorkOrder'
	  AND [parent_object_id] = OBJECT_ID(N'dbo.WorkOrderHistory')
)
ALTER TABLE [dbo].[WorkOrderHistory] WITH CHECK
ADD CONSTRAINT [FK_WorkOrderHistory_WorkOrder]
FOREIGN KEY ([WorkOrderId]) REFERENCES [dbo].[WorkOrders] ([Id]) ON DELETE CASCADE;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_WorkOrders_Status_DueDate' AND [object_id] = OBJECT_ID(N'dbo.WorkOrders'))
CREATE INDEX [IX_WorkOrders_Status_DueDate] ON [dbo].[WorkOrders] ([Status], [DueDate]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_WorkOrders_OwnerId_Status' AND [object_id] = OBJECT_ID(N'dbo.WorkOrders'))
CREATE INDEX [IX_WorkOrders_OwnerId_Status] ON [dbo].[WorkOrders] ([OwnerId], [Status]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_WorkOrderAttachments_WorkOrderId' AND [object_id] = OBJECT_ID(N'dbo.WorkOrderAttachments'))
CREATE INDEX [IX_WorkOrderAttachments_WorkOrderId] ON [dbo].[WorkOrderAttachments] ([WorkOrderId]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_WorkOrderHistory_WorkOrderId' AND [object_id] = OBJECT_ID(N'dbo.WorkOrderHistory'))
CREATE INDEX [IX_WorkOrderHistory_WorkOrderId] ON [dbo].[WorkOrderHistory] ([WorkOrderId]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_UserSessions_UserId' AND [object_id] = OBJECT_ID(N'dbo.UserSessions'))
CREATE INDEX [IX_UserSessions_UserId] ON [dbo].[UserSessions] ([UserId]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_NotificationOutboxMessages_NextAttemptAtUtc' AND [object_id] = OBJECT_ID(N'dbo.NotificationOutboxMessages'))
CREATE INDEX [IX_NotificationOutboxMessages_NextAttemptAtUtc] ON [dbo].[NotificationOutboxMessages] ([NextAttemptAtUtc]);
GO

PRINT N'PolarisCarDb schema is ready.';
GO
