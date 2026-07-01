CREATE TABLE [dbo].[Privileges] (
    [PrivilegeID]      INT          IDENTITY (1, 1) NOT NULL,
    [Type]             VARCHAR (50) NOT NULL,
    [ReferenceID]      INT          NOT NULL,
    [DetailID]         INT          NULL,
    [ViewPermission]   BIT          NULL,
    [WritePermission]  BIT          NULL,
    [DeletePermission] BIT          NULL,
    [CreatedBy]        INT          NULL,
    [CreatedDate]      DATETIME     NULL,
    [ModifiedBy]       INT          NULL,
    [ModifiedDate]     DATETIME     NULL,
    CONSTRAINT [PK_Privileges] PRIMARY KEY CLUSTERED ([PrivilegeID] ASC),
    CONSTRAINT [FK_Privileges_MenuDetail] FOREIGN KEY ([DetailID]) REFERENCES [dbo].[MenuDetail] ([DetailID])
);

