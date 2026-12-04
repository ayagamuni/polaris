-- Run in sqlcmd mode and supply the target database name, for example:
-- sqlcmd -S "(localdb)\MSSQLLocalDB" -v DatabaseName="PolarisCarDb" -i car-database.sql
-- sqlcmd -S "(localdb)\MSSQLLocalDB" -v DatabaseName="PolarisCarDb_Dev" -i car-database.sql

PRINT N'Creating or updating database [$(DatabaseName)]';
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
SET NOCOUNT ON;
GO

IF DB_ID(N'$(DatabaseName)') IS NULL
BEGIN
	CREATE DATABASE [$(DatabaseName)];
END
GO

USE [$(DatabaseName)];
GO

IF SCHEMA_ID(N'qa') IS NULL
BEGIN
	EXEC(N'CREATE SCHEMA qa AUTHORIZATION dbo;');
END
GO

IF OBJECT_ID(N'qa.vwOpenOverdueCorrectiveActionRequest', N'V') IS NOT NULL DROP VIEW qa.vwOpenOverdueCorrectiveActionRequest;
IF OBJECT_ID(N'qa.vwCarDashboardSummary', N'V') IS NOT NULL DROP VIEW qa.vwCarDashboardSummary;
IF OBJECT_ID(N'qa.vwCorrectiveActionRequestExport', N'V') IS NOT NULL DROP VIEW qa.vwCorrectiveActionRequestExport;
GO

IF OBJECT_ID(N'qa.NotificationOutbox', N'U') IS NOT NULL DROP TABLE qa.NotificationOutbox;
IF OBJECT_ID(N'qa.CarAttachment', N'U') IS NOT NULL DROP TABLE qa.CarAttachment;
IF OBJECT_ID(N'qa.CarComment', N'U') IS NOT NULL DROP TABLE qa.CarComment;
IF OBJECT_ID(N'qa.CarHistory', N'U') IS NOT NULL DROP TABLE qa.CarHistory;
IF OBJECT_ID(N'qa.UserRoleGrant', N'U') IS NOT NULL DROP TABLE qa.UserRoleGrant;
IF OBJECT_ID(N'qa.AppRole', N'U') IS NOT NULL DROP TABLE qa.AppRole;
IF OBJECT_ID(N'qa.CorrectiveActionRequest', N'U') IS NOT NULL DROP TABLE qa.CorrectiveActionRequest;
IF OBJECT_ID(N'qa.Part', N'U') IS NOT NULL DROP TABLE qa.Part;
IF OBJECT_ID(N'qa.WorkCenter', N'U') IS NOT NULL DROP TABLE qa.WorkCenter;
IF OBJECT_ID(N'qa.Plant', N'U') IS NOT NULL DROP TABLE qa.Plant;
IF OBJECT_ID(N'qa.AppUser', N'U') IS NOT NULL DROP TABLE qa.AppUser;
IF OBJECT_ID(N'qa.CarStatus', N'U') IS NOT NULL DROP TABLE qa.CarStatus;
IF OBJECT_ID(N'qa.SeverityLevel', N'U') IS NOT NULL DROP TABLE qa.SeverityLevel;
IF OBJECT_ID(N'qa.CarSource', N'U') IS NOT NULL DROP TABLE qa.CarSource;
IF OBJECT_ID(N'qa.CarNumberSequence', N'SO') IS NOT NULL DROP SEQUENCE qa.CarNumberSequence;
GO

CREATE TABLE qa.CarSource
(
	CarSourceId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CarSource PRIMARY KEY,
	SourceName NVARCHAR(100) NOT NULL,
	CONSTRAINT UQ_CarSource_SourceName UNIQUE (SourceName)
);
GO

CREATE TABLE qa.SeverityLevel
(
	SeverityLevelId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SeverityLevel PRIMARY KEY,
	SeverityName NVARCHAR(30) NOT NULL,
	SortOrder TINYINT NOT NULL,
	CONSTRAINT UQ_SeverityLevel_SeverityName UNIQUE (SeverityName),
	CONSTRAINT UQ_SeverityLevel_SortOrder UNIQUE (SortOrder)
);
GO

CREATE TABLE qa.CarStatus
(
	CarStatusId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CarStatus PRIMARY KEY,
	StatusName NVARCHAR(40) NOT NULL,
	SortOrder TINYINT NOT NULL,
	IsTerminal BIT NOT NULL CONSTRAINT DF_CarStatus_IsTerminal DEFAULT (0),
	CONSTRAINT UQ_CarStatus_StatusName UNIQUE (StatusName),
	CONSTRAINT UQ_CarStatus_SortOrder UNIQUE (SortOrder)
);
GO

CREATE TABLE qa.AppRole
(
	AppRoleId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AppRole PRIMARY KEY,
	RoleName NVARCHAR(100) NOT NULL,
	RoleDescription NVARCHAR(250) NULL,
	CONSTRAINT UQ_AppRole_RoleName UNIQUE (RoleName)
);
GO

CREATE TABLE qa.AppUser
(
	AppUserId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AppUser PRIMARY KEY,
	UserName NVARCHAR(100) NULL,
	DisplayName NVARCHAR(200) NULL,
	EmailAddress NVARCHAR(320) NOT NULL,
	AuthProvider NVARCHAR(40) NULL,
	ProviderSubject NVARCHAR(200) NULL,
	IsActive BIT NOT NULL CONSTRAINT DF_AppUser_IsActive DEFAULT (1),
	CreatedAtUtc DATETIMEOFFSET(0) NOT NULL CONSTRAINT DF_AppUser_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
	CONSTRAINT UQ_AppUser_EmailAddress UNIQUE (EmailAddress)
);
GO

CREATE UNIQUE INDEX UX_AppUser_AuthProvider_Subject
	ON qa.AppUser (AuthProvider, ProviderSubject)
	WHERE AuthProvider IS NOT NULL AND ProviderSubject IS NOT NULL;
GO

CREATE TABLE qa.UserRoleGrant
(
	AppUserId INT NOT NULL,
	AppRoleId INT NOT NULL,
	GrantedAtUtc DATETIMEOFFSET(0) NOT NULL CONSTRAINT DF_UserRoleGrant_GrantedAtUtc DEFAULT (SYSUTCDATETIME()),
	GrantedByAppUserId INT NULL,
	CONSTRAINT PK_UserRoleGrant PRIMARY KEY (AppUserId, AppRoleId),
	CONSTRAINT FK_UserRoleGrant_AppUser FOREIGN KEY (AppUserId) REFERENCES qa.AppUser (AppUserId),
	CONSTRAINT FK_UserRoleGrant_AppRole FOREIGN KEY (AppRoleId) REFERENCES qa.AppRole (AppRoleId),
	CONSTRAINT FK_UserRoleGrant_GrantedBy FOREIGN KEY (GrantedByAppUserId) REFERENCES qa.AppUser (AppUserId)
);
GO

CREATE TABLE qa.Plant
(
	PlantId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Plant PRIMARY KEY,
	PlantName NVARCHAR(200) NOT NULL,
	CONSTRAINT UQ_Plant_PlantName UNIQUE (PlantName)
);
GO

CREATE TABLE qa.WorkCenter
(
	WorkCenterId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_WorkCenter PRIMARY KEY,
	PlantId INT NOT NULL,
	WorkCenterName NVARCHAR(100) NOT NULL,
	CONSTRAINT FK_WorkCenter_Plant FOREIGN KEY (PlantId) REFERENCES qa.Plant (PlantId),
	CONSTRAINT UQ_WorkCenter_Plant_WorkCenterName UNIQUE (PlantId, WorkCenterName)
);
GO

CREATE TABLE qa.Part
(
	PartId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Part PRIMARY KEY,
	PartNumber NVARCHAR(50) NOT NULL,
	PartDescription NVARCHAR(200) NULL,
	CONSTRAINT UQ_Part_PartNumber UNIQUE (PartNumber)
);
GO

CREATE TABLE qa.CorrectiveActionRequest
(
	CarId UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_CorrectiveActionRequest PRIMARY KEY CONSTRAINT DF_CorrectiveActionRequest_CarId DEFAULT (NEWSEQUENTIALID()),
	CarNumber NVARCHAR(20) NOT NULL,
	Title NVARCHAR(200) NOT NULL,
	[Description] NVARCHAR(4000) NOT NULL,
	CarSourceId INT NOT NULL,
	SeverityLevelId INT NOT NULL,
	PlantId INT NOT NULL,
	WorkCenterId INT NULL,
	PartId INT NULL,
	InitiatorAppUserId INT NOT NULL,
	OwnerAppUserId INT NULL,
	ApproverAppUserId INT NULL,
	DueDate DATE NULL,
	ContainmentAction NVARCHAR(4000) NULL,
	RootCause NVARCHAR(4000) NULL,
	CorrectiveActionPlan NVARCHAR(4000) NULL,
	VerificationNotes NVARCHAR(4000) NULL,
	CarStatusId INT NOT NULL,
	CreatedAtUtc DATETIMEOFFSET(0) NOT NULL,
	ClosedAtUtc DATETIMEOFFSET(0) NULL,
	CancellationComment NVARCHAR(4000) NULL,
	RowVersion ROWVERSION NOT NULL,
	CONSTRAINT UQ_CorrectiveActionRequest_CarNumber UNIQUE (CarNumber),
	CONSTRAINT FK_CorrectiveActionRequest_CarSource FOREIGN KEY (CarSourceId) REFERENCES qa.CarSource (CarSourceId),
	CONSTRAINT FK_CorrectiveActionRequest_SeverityLevel FOREIGN KEY (SeverityLevelId) REFERENCES qa.SeverityLevel (SeverityLevelId),
	CONSTRAINT FK_CorrectiveActionRequest_Plant FOREIGN KEY (PlantId) REFERENCES qa.Plant (PlantId),
	CONSTRAINT FK_CorrectiveActionRequest_WorkCenter FOREIGN KEY (WorkCenterId) REFERENCES qa.WorkCenter (WorkCenterId),
	CONSTRAINT FK_CorrectiveActionRequest_Part FOREIGN KEY (PartId) REFERENCES qa.Part (PartId),
	CONSTRAINT FK_CorrectiveActionRequest_Initiator FOREIGN KEY (InitiatorAppUserId) REFERENCES qa.AppUser (AppUserId),
	CONSTRAINT FK_CorrectiveActionRequest_Owner FOREIGN KEY (OwnerAppUserId) REFERENCES qa.AppUser (AppUserId),
	CONSTRAINT FK_CorrectiveActionRequest_Approver FOREIGN KEY (ApproverAppUserId) REFERENCES qa.AppUser (AppUserId),
	CONSTRAINT FK_CorrectiveActionRequest_CarStatus FOREIGN KEY (CarStatusId) REFERENCES qa.CarStatus (CarStatusId),
	CONSTRAINT CK_CorrectiveActionRequest_DueDate CHECK (DueDate IS NULL OR DueDate >= CONVERT(DATE, CreatedAtUtc)),
	CONSTRAINT CK_CorrectiveActionRequest_WorkCenterPlant CHECK (WorkCenterId IS NULL OR PlantId IS NOT NULL),
	CONSTRAINT CK_CorrectiveActionRequest_ClosedAt CHECK (ClosedAtUtc IS NULL OR ClosedAtUtc >= CreatedAtUtc)
);
GO

CREATE INDEX IX_CorrectiveActionRequest_Status_DueDate
	ON qa.CorrectiveActionRequest (CarStatusId, DueDate)
	INCLUDE (SeverityLevelId, OwnerAppUserId, PlantId, WorkCenterId);
GO

CREATE INDEX IX_CorrectiveActionRequest_Plant_Status
	ON qa.CorrectiveActionRequest (PlantId, CarStatusId, SeverityLevelId)
	INCLUDE (DueDate, OwnerAppUserId);
GO

CREATE INDEX IX_CorrectiveActionRequest_Owner_Status
	ON qa.CorrectiveActionRequest (OwnerAppUserId, CarStatusId)
	INCLUDE (DueDate, SeverityLevelId, PlantId)
	WHERE OwnerAppUserId IS NOT NULL;
GO

CREATE INDEX IX_CorrectiveActionRequest_PartId
	ON qa.CorrectiveActionRequest (PartId)
	WHERE PartId IS NOT NULL;
GO

CREATE TABLE qa.CarComment
(
	CarCommentId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CarComment PRIMARY KEY,
	CarId UNIQUEIDENTIFIER NOT NULL,
	CommentText NVARCHAR(4000) NOT NULL,
	CreatedByAppUserId INT NOT NULL,
	CreatedAtUtc DATETIMEOFFSET(0) NOT NULL CONSTRAINT DF_CarComment_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
	IsSystemGenerated BIT NOT NULL CONSTRAINT DF_CarComment_IsSystemGenerated DEFAULT (0),
	RowVersion ROWVERSION NOT NULL,
	CONSTRAINT FK_CarComment_Car FOREIGN KEY (CarId) REFERENCES qa.CorrectiveActionRequest (CarId),
	CONSTRAINT FK_CarComment_CreatedBy FOREIGN KEY (CreatedByAppUserId) REFERENCES qa.AppUser (AppUserId),
	CONSTRAINT CK_CarComment_Text CHECK (LEN(LTRIM(RTRIM(CommentText))) > 0)
);
GO

CREATE INDEX IX_CarComment_CarId_CreatedAtUtc
	ON qa.CarComment (CarId, CreatedAtUtc DESC);
GO

CREATE TABLE qa.CarAttachment
(
	CarAttachmentId UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_CarAttachment PRIMARY KEY CONSTRAINT DF_CarAttachment_Id DEFAULT (NEWSEQUENTIALID()),
	CarId UNIQUEIDENTIFIER NOT NULL,
	OriginalFileName NVARCHAR(255) NOT NULL,
	StoredFileName NVARCHAR(260) NOT NULL,
	ContentType NVARCHAR(127) NOT NULL,
	FileExtension NVARCHAR(20) NOT NULL,
	SizeBytes BIGINT NOT NULL,
	Sha256Hash CHAR(64) NOT NULL,
	UploadedByAppUserId INT NOT NULL,
	UploadedAtUtc DATETIMEOFFSET(0) NOT NULL CONSTRAINT DF_CarAttachment_UploadedAtUtc DEFAULT (SYSUTCDATETIME()),
	DeletedByAppUserId INT NULL,
	DeletedAtUtc DATETIMEOFFSET(0) NULL,
	IsDeleted AS CAST(CASE WHEN DeletedAtUtc IS NULL THEN 0 ELSE 1 END AS BIT) PERSISTED,
	RowVersion ROWVERSION NOT NULL,
	CONSTRAINT FK_CarAttachment_Car FOREIGN KEY (CarId) REFERENCES qa.CorrectiveActionRequest (CarId),
	CONSTRAINT FK_CarAttachment_UploadedBy FOREIGN KEY (UploadedByAppUserId) REFERENCES qa.AppUser (AppUserId),
	CONSTRAINT FK_CarAttachment_DeletedBy FOREIGN KEY (DeletedByAppUserId) REFERENCES qa.AppUser (AppUserId),
	CONSTRAINT CK_CarAttachment_SizeBytes CHECK (SizeBytes > 0 AND SizeBytes <= 26214400),
	CONSTRAINT CK_CarAttachment_DeleteColumns CHECK
	(
		(DeletedAtUtc IS NULL AND DeletedByAppUserId IS NULL)
		OR
		(DeletedAtUtc IS NOT NULL AND DeletedByAppUserId IS NOT NULL)
	)
);
GO

CREATE INDEX IX_CarAttachment_CarId_IsDeleted
	ON qa.CarAttachment (CarId, IsDeleted, UploadedAtUtc DESC);
GO

CREATE TABLE qa.CarHistory
(
	CarHistoryId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CarHistory PRIMARY KEY,
	CarId UNIQUEIDENTIFIER NOT NULL,
	OccurredAtUtc DATETIMEOFFSET(0) NOT NULL CONSTRAINT DF_CarHistory_OccurredAtUtc DEFAULT (SYSUTCDATETIME()),
	PerformedByAppUserId INT NOT NULL,
	ActionType NVARCHAR(50) NOT NULL,
	FieldName NVARCHAR(128) NULL,
	FromCarStatusId INT NULL,
	ToCarStatusId INT NULL,
	OldValue NVARCHAR(4000) NULL,
	NewValue NVARCHAR(4000) NULL,
	Comment NVARCHAR(4000) NULL,
	CorrelationId UNIQUEIDENTIFIER NULL,
	CONSTRAINT FK_CarHistory_Car FOREIGN KEY (CarId) REFERENCES qa.CorrectiveActionRequest (CarId),
	CONSTRAINT FK_CarHistory_PerformedBy FOREIGN KEY (PerformedByAppUserId) REFERENCES qa.AppUser (AppUserId),
	CONSTRAINT FK_CarHistory_FromStatus FOREIGN KEY (FromCarStatusId) REFERENCES qa.CarStatus (CarStatusId),
	CONSTRAINT FK_CarHistory_ToStatus FOREIGN KEY (ToCarStatusId) REFERENCES qa.CarStatus (CarStatusId)
);
GO

CREATE INDEX IX_CarHistory_CarId_OccurredAtUtc
	ON qa.CarHistory (CarId, OccurredAtUtc DESC);
GO

CREATE TRIGGER qa.trgCarHistoryImmutable
ON qa.CarHistory
AFTER UPDATE, DELETE
AS
BEGIN
	SET NOCOUNT ON;
	THROW 51000, N'qa.CarHistory is append-only and cannot be updated or deleted.', 1;
END;
GO

CREATE TABLE qa.NotificationOutbox
(
	NotificationOutboxId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_NotificationOutbox PRIMARY KEY,
	CarId UNIQUEIDENTIFIER NULL,
	PlantId INT NULL,
	EventType NVARCHAR(50) NOT NULL,
	ChannelName NVARCHAR(20) NOT NULL,
	RecipientAppUserId INT NULL,
	RecipientAddress NVARCHAR(320) NULL,
	SubjectLine NVARCHAR(200) NULL,
	PayloadJson NVARCHAR(MAX) NOT NULL,
	DedupKey NVARCHAR(200) NOT NULL,
	CreatedAtUtc DATETIMEOFFSET(0) NOT NULL CONSTRAINT DF_NotificationOutbox_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
	AvailableAtUtc DATETIMEOFFSET(0) NOT NULL CONSTRAINT DF_NotificationOutbox_AvailableAtUtc DEFAULT (SYSUTCDATETIME()),
	NextAttemptAtUtc DATETIMEOFFSET(0) NOT NULL CONSTRAINT DF_NotificationOutbox_NextAttemptAtUtc DEFAULT (SYSUTCDATETIME()),
	LastAttemptAtUtc DATETIMEOFFSET(0) NULL,
	SentAtUtc DATETIMEOFFSET(0) NULL,
	Attempts INT NOT NULL CONSTRAINT DF_NotificationOutbox_Attempts DEFAULT (0),
	LastError NVARCHAR(2000) NULL,
	ProviderMessageId NVARCHAR(200) NULL,
	CONSTRAINT FK_NotificationOutbox_Car FOREIGN KEY (CarId) REFERENCES qa.CorrectiveActionRequest (CarId),
	CONSTRAINT FK_NotificationOutbox_Plant FOREIGN KEY (PlantId) REFERENCES qa.Plant (PlantId),
	CONSTRAINT FK_NotificationOutbox_Recipient FOREIGN KEY (RecipientAppUserId) REFERENCES qa.AppUser (AppUserId),
	CONSTRAINT UQ_NotificationOutbox_DedupKey UNIQUE (DedupKey),
	CONSTRAINT CK_NotificationOutbox_ChannelName CHECK (ChannelName IN (N'Email', N'Teams')),
	CONSTRAINT CK_NotificationOutbox_Attempts CHECK (Attempts >= 0),
	CONSTRAINT CK_NotificationOutbox_Recipient CHECK (RecipientAppUserId IS NOT NULL OR RecipientAddress IS NOT NULL)
);
GO

CREATE INDEX IX_NotificationOutbox_Dispatch
	ON qa.NotificationOutbox (SentAtUtc, NextAttemptAtUtc, AvailableAtUtc)
	INCLUDE (Attempts, ChannelName, EventType)
	WHERE SentAtUtc IS NULL;
GO

CREATE SEQUENCE qa.CarNumberSequence
	AS INT
	START WITH 1
	INCREMENT BY 1;
GO

CREATE VIEW qa.vwCorrectiveActionRequestExport
AS
SELECT
	car.CarNumber AS [Number],
	car.Title,
	car.[Description],
	src.SourceName AS [Source],
	sev.SeverityName AS Severity,
	plant.PlantName AS Plant,
	wc.WorkCenterName AS [Line],
	part.PartNumber,
	initiator.EmailAddress AS Initiator,
	owner.EmailAddress AS Owner,
	approver.EmailAddress AS Approver,
	car.DueDate,
	car.ContainmentAction,
	car.RootCause,
	car.CorrectiveActionPlan,
	car.VerificationNotes,
	status.StatusName AS [Status],
	car.CreatedAtUtc AS CreatedAt,
	car.ClosedAtUtc AS ClosedAt,
	car.CancellationComment
FROM qa.CorrectiveActionRequest AS car
INNER JOIN qa.CarSource AS src
	ON src.CarSourceId = car.CarSourceId
INNER JOIN qa.SeverityLevel AS sev
	ON sev.SeverityLevelId = car.SeverityLevelId
INNER JOIN qa.Plant AS plant
	ON plant.PlantId = car.PlantId
LEFT JOIN qa.WorkCenter AS wc
	ON wc.WorkCenterId = car.WorkCenterId
LEFT JOIN qa.Part AS part
	ON part.PartId = car.PartId
INNER JOIN qa.AppUser AS initiator
	ON initiator.AppUserId = car.InitiatorAppUserId
LEFT JOIN qa.AppUser AS owner
	ON owner.AppUserId = car.OwnerAppUserId
LEFT JOIN qa.AppUser AS approver
	ON approver.AppUserId = car.ApproverAppUserId
INNER JOIN qa.CarStatus AS status
	ON status.CarStatusId = car.CarStatusId;
GO

CREATE VIEW qa.vwCarDashboardSummary
AS
SELECT
	status.StatusName,
	sev.SeverityName,
	COUNT_BIG(*) AS CarCount,
	SUM(CASE WHEN status.IsTerminal = 0 AND car.DueDate < CONVERT(DATE, SYSUTCDATETIME()) THEN 1 ELSE 0 END) AS OverdueCount
FROM qa.CorrectiveActionRequest AS car
INNER JOIN qa.CarStatus AS status
	ON status.CarStatusId = car.CarStatusId
INNER JOIN qa.SeverityLevel AS sev
	ON sev.SeverityLevelId = car.SeverityLevelId
GROUP BY status.StatusName, sev.SeverityName;
GO

CREATE VIEW qa.vwOpenOverdueCorrectiveActionRequest
AS
SELECT
	car.CarId,
	car.CarNumber,
	car.Title,
	status.StatusName,
	sev.SeverityName,
	plant.PlantName,
	wc.WorkCenterName,
	owner.EmailAddress AS OwnerEmail,
	car.DueDate,
	DATEDIFF(DAY, car.DueDate, CONVERT(DATE, SYSUTCDATETIME())) AS DaysOverdue
FROM qa.CorrectiveActionRequest AS car
INNER JOIN qa.CarStatus AS status
	ON status.CarStatusId = car.CarStatusId
INNER JOIN qa.SeverityLevel AS sev
	ON sev.SeverityLevelId = car.SeverityLevelId
INNER JOIN qa.Plant AS plant
	ON plant.PlantId = car.PlantId
LEFT JOIN qa.WorkCenter AS wc
	ON wc.WorkCenterId = car.WorkCenterId
LEFT JOIN qa.AppUser AS owner
	ON owner.AppUserId = car.OwnerAppUserId
WHERE status.IsTerminal = 0
	AND car.DueDate < CONVERT(DATE, SYSUTCDATETIME());
GO

DECLARE @CarSeed TABLE
(
	CarNumber NVARCHAR(20) NOT NULL,
	Title NVARCHAR(200) NOT NULL,
	[Description] NVARCHAR(4000) NOT NULL,
	SourceName NVARCHAR(100) NOT NULL,
	SeverityName NVARCHAR(30) NOT NULL,
	PlantName NVARCHAR(200) NOT NULL,
	WorkCenterName NVARCHAR(100) NULL,
	PartNumber NVARCHAR(50) NULL,
	InitiatorEmail NVARCHAR(320) NOT NULL,
	OwnerEmail NVARCHAR(320) NULL,
	ApproverEmail NVARCHAR(320) NULL,
	DueDate DATE NULL,
	ContainmentAction NVARCHAR(4000) NULL,
	RootCause NVARCHAR(4000) NULL,
	CorrectiveActionPlan NVARCHAR(4000) NULL,
	VerificationNotes NVARCHAR(4000) NULL,
	StatusName NVARCHAR(40) NOT NULL,
	CreatedAtUtc DATETIMEOFFSET(0) NOT NULL,
	ClosedAtUtc DATETIMEOFFSET(0) NULL,
	CancellationComment NVARCHAR(4000) NULL
);

INSERT INTO @CarSeed
(
	CarNumber, Title, [Description], SourceName, SeverityName, PlantName, WorkCenterName, PartNumber,
	InitiatorEmail, OwnerEmail, ApproverEmail, DueDate, ContainmentAction, RootCause,
	CorrectiveActionPlan, VerificationNotes, StatusName, CreatedAtUtc, ClosedAtUtc, CancellationComment
)
VALUES
(N'CAR-2026-0001', N'Torque check out of range', N'Final audit found low torque readings on a sample assembly.', N'Internal Audit', N'High', N'Acme Rockets - Plant 1', N'Assembly A', N'AR-1001', N'initiator-a@acme.test', N'owner-a@acme.test', N'approver-a@acme.test', '2026-09-20', N'Quarantined the affected assemblies.', N'The torque tool calibration had drifted.', N'Recalibrated the tool and added a weekly check.', N'Three follow-up checks met the target.', N'Closed', CAST(N'2026-09-01T09:00:00Z' AS DATETIMEOFFSET(0)), CAST(N'2026-09-17T15:00:00Z' AS DATETIMEOFFSET(0)), NULL),
(N'CAR-2026-0002', N'Duplicate inspection alert', N'An inspection alert was raised twice for the same fictional batch.', N'Production Nonconformance', N'Low', N'Acme Rockets - Plant 1', N'Assembly A', N'AR-1002', N'initiator-b@acme.test', N'owner-b@acme.test', N'approver-b@acme.test', '2026-09-22', NULL, NULL, NULL, NULL, N'Cancelled', CAST(N'2026-09-03T10:00:00Z' AS DATETIMEOFFSET(0)), NULL, N'Duplicate of a separately tracked CAR.'),
(N'CAR-2026-0003', N'Paint coverage low', N'Sample panels showed uneven paint coverage during inspection.', N'Customer Complaint', N'Medium', N'Acme Rockets - Plant 2', N'Coating A', N'AR-1003', N'initiator-a@acme.test', N'owner-c@acme.test', N'approver-a@acme.test', '2026-09-28', N'Held the affected sample panels.', N'A worn spray nozzle produced an uneven pattern.', N'Replaced the nozzle and added an inspection interval.', N'Inspection of the next three sample lots passed.', N'Closed', CAST(N'2026-09-10T08:30:00Z' AS DATETIMEOFFSET(0)), CAST(N'2026-10-03T14:00:00Z' AS DATETIMEOFFSET(0)), NULL),
(N'CAR-2026-0004', N'Misrouted label report', N'A test label was reported as a production labeling issue.', N'Internal Audit', N'Low', N'Acme Rockets - Plant 2', N'Packaging A', N'AR-1004', N'initiator-b@acme.test', N'owner-a@acme.test', N'approver-b@acme.test', '2026-10-22', N'Held the reported labels for review.', NULL, NULL, NULL, N'Cancelled', CAST(N'2026-10-01T11:00:00Z' AS DATETIMEOFFSET(0)), NULL, N'Review confirmed that the report came from a simulation.'),
(N'CAR-2026-0005', N'Fixture alignment drift', N'A fixture position shifted between routine checks.', N'Production Nonconformance', N'High', N'Acme Rockets - Plant 1', N'Assembly B', N'AR-1005', N'initiator-a@acme.test', N'owner-b@acme.test', N'approver-a@acme.test', '2026-11-15', N'Isolated the affected work and checked the fixture.', N'A locating pin had loosened during repeated use.', N'Replace the pin and add a documented inspection.', NULL, N'CorrectiveAction', CAST(N'2026-10-12T09:15:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0006', N'Packing label missing revision', N'A fictional shipment label omitted the document revision.', N'Customer Complaint', N'High', N'Acme Rockets - Plant 2', N'Packaging A', N'AR-1006', N'initiator-b@acme.test', N'owner-c@acme.test', N'approver-b@acme.test', '2026-11-25', N'Held the affected cartons for relabeling.', N'The print template did not include the revision field.', N'Update the template and verify the release checklist.', NULL, N'Verification', CAST(N'2026-10-20T13:00:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0007', N'Gauge readings inconsistent', N'Two checks of the same sample produced different gauge readings.', N'Production Nonconformance', N'Medium', N'Acme Rockets - Plant 1', N'Inspection A', N'AR-1007', N'initiator-a@acme.test', N'owner-a@acme.test', N'approver-a@acme.test', '2026-12-03', N'Set aside the gauge and used a verified replacement.', NULL, NULL, NULL, N'RootCauseAnalysis', CAST(N'2026-10-25T08:00:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0008', N'Material label mismatch', N'A received container label did not match the sample receipt.', N'Supplier', N'Critical', N'Acme Rockets - Plant 1', N'Receiving A', N'AR-1008', N'initiator-b@acme.test', N'owner-b@acme.test', N'approver-b@acme.test', '2026-11-25', NULL, NULL, NULL, NULL, N'Open', CAST(N'2026-10-28T10:20:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0009', N'Seal inspection rejects', N'A routine check found an increase in rejected seals.', N'Production Nonconformance', N'High', N'Acme Rockets - Plant 2', N'Assembly C', N'AR-1009', N'initiator-a@acme.test', N'owner-c@acme.test', N'approver-a@acme.test', '2026-11-27', N'Separated the affected samples for inspection.', NULL, NULL, NULL, N'Containment', CAST(N'2026-11-01T09:45:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0010', N'Carton count mismatch', N'The recorded carton count differed from the sample count.', N'Internal Audit', N'Medium', N'Acme Rockets - Plant 2', N'Packaging B', N'AR-1010', N'initiator-b@acme.test', N'owner-a@acme.test', N'approver-b@acme.test', '2026-12-10', N'Recounted and held the affected cartons.', N'A manual handoff omitted the final count update.', NULL, NULL, N'CorrectiveAction', CAST(N'2026-11-03T14:15:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0011', N'Work instruction missing step', N'A fictional work instruction did not include a final inspection step.', N'Internal Audit', N'Medium', N'Acme Rockets - Plant 1', N'Assembly A', N'AR-1011', N'initiator-a@acme.test', N'owner-b@acme.test', N'approver-a@acme.test', '2026-12-15', N'Added a temporary check for the affected work.', N'The document update did not include the final review change.', NULL, NULL, N'RootCauseAnalysis', CAST(N'2026-11-05T11:30:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0012', N'Weld sample inspection failure', N'A sample weld did not pass the documented visual check.', N'Production Nonconformance', N'Critical', N'Acme Rockets - Plant 1', N'Fabrication A', N'AR-1012', N'initiator-b@acme.test', N'owner-c@acme.test', N'approver-b@acme.test', '2026-12-18', N'Held the affected samples for review.', N'The setup checklist did not reflect the current setting.', N'Updated the checklist and retrained the sample team.', NULL, N'Verification', CAST(N'2026-11-07T08:40:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0013', N'Fastener bin mixed', N'A sample bin contained two different fastener sizes.', N'Production Nonconformance', N'Medium', N'Acme Rockets - Plant 2', N'Assembly C', N'AR-1013', N'initiator-a@acme.test', N'owner-a@acme.test', N'approver-a@acme.test', '2026-12-12', NULL, NULL, NULL, NULL, N'Containment', CAST(N'2026-11-10T09:10:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0014', N'Barcode unreadable', N'A printed barcode could not be read during a sample scan.', N'Customer Complaint', N'Medium', N'Acme Rockets - Plant 2', N'Packaging B', N'AR-1014', N'initiator-b@acme.test', N'owner-b@acme.test', N'approver-b@acme.test', '2026-12-01', NULL, NULL, NULL, NULL, N'Open', CAST(N'2026-11-14T12:00:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0015', N'Tooling sensor false alarm', N'A fixture sensor raised repeated false alarms in a test run.', N'Production Nonconformance', N'Low', N'Acme Rockets - Plant 1', N'Fabrication B', N'AR-1015', N'initiator-a@acme.test', N'owner-c@acme.test', N'approver-a@acme.test', '2026-12-20', N'Paused the affected test run and checked the fixture.', N'A connector was not seated securely.', N'Add a connector check to the setup instructions.', NULL, N'CorrectiveAction', CAST(N'2026-11-16T10:00:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0016', N'Surface blemishes during coating', N'Sample parts showed visible blemishes after coating.', N'Production Nonconformance', N'High', N'Acme Rockets - Plant 2', N'Coating A', N'AR-1016', N'initiator-b@acme.test', N'owner-a@acme.test', N'approver-b@acme.test', '2026-12-23', N'Separated the affected sample parts.', NULL, NULL, NULL, N'RootCauseAnalysis', CAST(N'2026-11-18T15:25:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0017', N'Incorrect carton divider', N'A sample carton used a divider of the wrong size.', N'Supplier', N'Low', N'Acme Rockets - Plant 2', N'Packaging A', N'AR-1017', N'initiator-a@acme.test', N'owner-b@acme.test', N'approver-a@acme.test', '2026-12-24', N'Held the remaining dividers for inspection.', NULL, NULL, NULL, N'Containment', CAST(N'2026-11-20T08:50:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0018', N'Training checklist incomplete', N'A sample training checklist was missing a review signature.', N'Internal Audit', N'Low', N'Acme Rockets - Plant 1', N'Training A', N'AR-1018', N'initiator-b@acme.test', N'owner-c@acme.test', N'approver-b@acme.test', '2026-12-09', NULL, NULL, NULL, NULL, N'Open', CAST(N'2026-11-22T13:30:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0019', N'Dimension check sheet missing', N'A fictional sample lot did not include its dimension check sheet.', N'Internal Audit', N'Medium', N'Acme Rockets - Plant 1', N'Inspection A', N'AR-1019', N'initiator-a@acme.test', NULL, NULL, NULL, NULL, NULL, NULL, NULL, N'Draft', CAST(N'2026-11-25T09:00:00Z' AS DATETIMEOFFSET(0)), NULL, NULL),
(N'CAR-2026-0020', N'Batch tag print shifted', N'A sample batch tag printed outside its expected label area.', N'Production Nonconformance', N'Medium', N'Acme Rockets - Plant 2', N'Packaging B', N'AR-1020', N'initiator-b@acme.test', N'owner-a@acme.test', N'approver-b@acme.test', '2026-12-31', NULL, NULL, NULL, NULL, N'Draft', CAST(N'2026-11-26T14:20:00Z' AS DATETIMEOFFSET(0)), NULL, NULL);

BEGIN TRANSACTION;

INSERT INTO qa.CarSource (SourceName)
SELECT sourceValues.SourceName
FROM (VALUES
	(N'Customer Complaint'),
	(N'Internal Audit'),
	(N'Production Nonconformance'),
	(N'Supplier')
) AS sourceValues(SourceName);

INSERT INTO qa.SeverityLevel (SeverityName, SortOrder)
VALUES
	(N'Critical', 1),
	(N'High', 2),
	(N'Medium', 3),
	(N'Low', 4);

INSERT INTO qa.CarStatus (StatusName, SortOrder, IsTerminal)
VALUES
	(N'Draft', 1, 0),
	(N'Open', 2, 0),
	(N'Containment', 3, 0),
	(N'RootCauseAnalysis', 4, 0),
	(N'CorrectiveAction', 5, 0),
	(N'Verification', 6, 0),
	(N'Closed', 7, 1),
	(N'Cancelled', 8, 1);

INSERT INTO qa.AppRole (RoleName, RoleDescription)
VALUES
	(N'Car.Initiator', N'Create CARs, edit drafts, open drafts and view CAR records.'),
	(N'Car.Owner', N'Progress assigned CARs through containment, root cause and corrective action.'),
	(N'Car.Approver', N'Approve, reject, cancel and reassign CARs.');

;WITH DistinctUsers AS
(
	SELECT N'system-seed@acme.test' AS EmailAddress, N'system-seed' AS UserName, N'Seed Import System' AS DisplayName
	UNION
	SELECT seed.InitiatorEmail, LEFT(seed.InitiatorEmail, CHARINDEX(N'@', seed.InitiatorEmail) - 1), NULL FROM @CarSeed AS seed
	UNION
	SELECT seed.OwnerEmail, LEFT(seed.OwnerEmail, CHARINDEX(N'@', seed.OwnerEmail) - 1), NULL FROM @CarSeed AS seed WHERE seed.OwnerEmail IS NOT NULL
	UNION
	SELECT seed.ApproverEmail, LEFT(seed.ApproverEmail, CHARINDEX(N'@', seed.ApproverEmail) - 1), NULL FROM @CarSeed AS seed WHERE seed.ApproverEmail IS NOT NULL
)
INSERT INTO qa.AppUser (EmailAddress, UserName, DisplayName)
SELECT users.EmailAddress, users.UserName, users.DisplayName
FROM DistinctUsers AS users;

;WITH RoleAssignments AS
(
	SELECT DISTINCT seed.InitiatorEmail AS EmailAddress, N'Car.Initiator' AS RoleName
	FROM @CarSeed AS seed
	UNION
	SELECT DISTINCT seed.OwnerEmail, N'Car.Owner'
	FROM @CarSeed AS seed
	WHERE seed.OwnerEmail IS NOT NULL
	UNION
	SELECT DISTINCT seed.ApproverEmail, N'Car.Approver'
	FROM @CarSeed AS seed
	WHERE seed.ApproverEmail IS NOT NULL
)
INSERT INTO qa.UserRoleGrant (AppUserId, AppRoleId, GrantedByAppUserId)
SELECT users.AppUserId, roles.AppRoleId, seedUser.AppUserId
FROM RoleAssignments AS assignments
INNER JOIN qa.AppUser AS users
	ON users.EmailAddress = assignments.EmailAddress
INNER JOIN qa.AppRole AS roles
	ON roles.RoleName = assignments.RoleName
CROSS JOIN qa.AppUser AS seedUser
WHERE seedUser.EmailAddress = N'system-seed@acme.test';

INSERT INTO qa.Plant (PlantName)
SELECT DISTINCT seed.PlantName
FROM @CarSeed AS seed
ORDER BY seed.PlantName;

INSERT INTO qa.WorkCenter (PlantId, WorkCenterName)
SELECT DISTINCT plant.PlantId, seed.WorkCenterName
FROM @CarSeed AS seed
INNER JOIN qa.Plant AS plant
	ON plant.PlantName = seed.PlantName
WHERE seed.WorkCenterName IS NOT NULL
ORDER BY plant.PlantId, seed.WorkCenterName;

INSERT INTO qa.Part (PartNumber)
SELECT DISTINCT seed.PartNumber
FROM @CarSeed AS seed
WHERE seed.PartNumber IS NOT NULL
ORDER BY seed.PartNumber;

INSERT INTO qa.CorrectiveActionRequest
(
	CarNumber, Title, [Description], CarSourceId, SeverityLevelId, PlantId, WorkCenterId, PartId,
	InitiatorAppUserId, OwnerAppUserId, ApproverAppUserId, DueDate, ContainmentAction, RootCause,
	CorrectiveActionPlan, VerificationNotes, CarStatusId, CreatedAtUtc, ClosedAtUtc, CancellationComment
)
SELECT
	seed.CarNumber,
	seed.Title,
	seed.[Description],
	sourceValues.CarSourceId,
	severityValues.SeverityLevelId,
	plant.PlantId,
	workCenter.WorkCenterId,
	part.PartId,
	initiator.AppUserId,
	owner.AppUserId,
	approver.AppUserId,
	seed.DueDate,
	seed.ContainmentAction,
	seed.RootCause,
	seed.CorrectiveActionPlan,
	seed.VerificationNotes,
	statusValues.CarStatusId,
	seed.CreatedAtUtc,
	seed.ClosedAtUtc,
	seed.CancellationComment
FROM @CarSeed AS seed
INNER JOIN qa.CarSource AS sourceValues
	ON sourceValues.SourceName = seed.SourceName
INNER JOIN qa.SeverityLevel AS severityValues
	ON severityValues.SeverityName = seed.SeverityName
INNER JOIN qa.Plant AS plant
	ON plant.PlantName = seed.PlantName
LEFT JOIN qa.WorkCenter AS workCenter
	ON workCenter.PlantId = plant.PlantId
	AND workCenter.WorkCenterName = seed.WorkCenterName
LEFT JOIN qa.Part AS part
	ON part.PartNumber = seed.PartNumber
INNER JOIN qa.AppUser AS initiator
	ON initiator.EmailAddress = seed.InitiatorEmail
LEFT JOIN qa.AppUser AS owner
	ON owner.EmailAddress = seed.OwnerEmail
LEFT JOIN qa.AppUser AS approver
	ON approver.EmailAddress = seed.ApproverEmail
INNER JOIN qa.CarStatus AS statusValues
	ON statusValues.StatusName = seed.StatusName;

INSERT INTO qa.CarHistory
(
	CarId,
	OccurredAtUtc,
	PerformedByAppUserId,
	ActionType,
	FieldName,
	FromCarStatusId,
	ToCarStatusId,
	OldValue,
	NewValue,
	Comment,
	CorrelationId
)
SELECT
	car.CarId,
	DATEADD(SECOND, 1, car.CreatedAtUtc),
	seedUser.AppUserId,
	N'SeedImported',
	NULL,
	NULL,
	car.CarStatusId,
	NULL,
	statusValues.StatusName,
	N'Imported from synthetic bootstrap snapshot. Notifications suppressed.',
	NEWID()
FROM qa.CorrectiveActionRequest AS car
INNER JOIN qa.CarStatus AS statusValues
	ON statusValues.CarStatusId = car.CarStatusId
CROSS JOIN qa.AppUser AS seedUser
WHERE seedUser.EmailAddress = N'system-seed@acme.test';

COMMIT TRANSACTION;

DECLARE @NextCarSequenceValue INT;
DECLARE @AlterSequenceSql NVARCHAR(200);

SELECT @NextCarSequenceValue = ISNULL(MAX(TRY_CONVERT(INT, RIGHT(CarNumber, 4))), 0) + 1
FROM qa.CorrectiveActionRequest
WHERE CarNumber LIKE N'CAR-[0-9][0-9][0-9][0-9]-%';

SET @AlterSequenceSql = N'ALTER SEQUENCE qa.CarNumberSequence RESTART WITH ' + CONVERT(NVARCHAR(20), @NextCarSequenceValue) + N';';

EXEC (@AlterSequenceSql);
GO

SELECT
	COUNT(*) AS TotalCars,
	SUM(CASE WHEN status.StatusName = N'Closed' THEN 1 ELSE 0 END) AS ClosedCars,
	SUM(CASE WHEN status.StatusName = N'Cancelled' THEN 1 ELSE 0 END) AS CancelledCars,
	SUM(CASE WHEN sev.SeverityName = N'Critical' THEN 1 ELSE 0 END) AS CriticalCars,
	(SELECT COUNT(*) FROM qa.CarHistory) AS HistoryRows,
	(SELECT COUNT(*) FROM qa.UserRoleGrant) AS RoleGrants,
	(SELECT COUNT(*) FROM qa.NotificationOutbox) AS PendingNotifications
FROM qa.CorrectiveActionRequest AS car
INNER JOIN qa.CarStatus AS status
	ON status.CarStatusId = car.CarStatusId
INNER JOIN qa.SeverityLevel AS sev
	ON sev.SeverityLevelId = car.SeverityLevelId;
GO
