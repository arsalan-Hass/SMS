CREATE TABLE [dbo].[Supplier] (
    [ID]             INT            IDENTITY (1, 1) NOT NULL,
    [CompanyName]    NVARCHAR (500) NOT NULL,
    [ContactPerson]  NVARCHAR (500) NOT NULL,
    [Address]        NVARCHAR (200) NOT NULL,
    [ContactNumber1] NVARCHAR (50)  NULL,
    [ContactNumber2] NVARCHAR (50)  NULL,
    [CreatedBy]      INT            NULL,
    [CreatedDate]    DATETIME       NULL,
    [ModifiedBy]     INT            NULL,
    [ModifiedDate]   DATETIME       NULL,
    [Status]         NVARCHAR (50)  NULL,
    [SupplierCode]   NVARCHAR (200) NULL,
    [IsDeleted]      BIT            NULL,
    CONSTRAINT [PK_Supplier] PRIMARY KEY CLUSTERED ([ID] ASC)
);

