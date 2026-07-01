CREATE TYPE [dbo].[Add_Update_UserRolePrivileges] AS TABLE (
    [Type]             VARCHAR (50) NOT NULL,
    [ReferenceID]      INT          NOT NULL,
    [DetailID]         INT          NULL,
    [ViewPermission]   BIT          NULL,
    [WritePermission]  BIT          NULL,
    [DeletePermission] BIT          NULL,
    [CreatedBy]        INT          NULL,
    [CreatedDate]      DATETIME     NULL,
    [ModifiedBy]       INT          NULL,
    [ModifiedDate]     DATETIME     NULL);

