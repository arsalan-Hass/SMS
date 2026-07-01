CREATE TABLE [dbo].[Roles] (
    [RoleID]       INT           IDENTITY (1, 1) NOT NULL,
    [RoleName]     NVARCHAR (50) NOT NULL,
    [Status]       NVARCHAR (50) NOT NULL,
    [CreatedBy]    INT           NULL,
    [CreatedDate]  DATETIME      NULL,
    [ModifiedBy]   INT           NULL,
    [ModifiedDate] DATETIME      NULL,
    [isDeleted]    BIT           CONSTRAINT [DF_Roles_isDeleted] DEFAULT ((0)) NULL,
    [isDefault]    BIT           CONSTRAINT [DF_Roles_isDefault] DEFAULT ((0)) NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED ([RoleID] ASC)
);



