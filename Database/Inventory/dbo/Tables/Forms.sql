CREATE TABLE [dbo].[Forms] (
    [FormID]     INT          IDENTITY (1, 1) NOT NULL,
    [FormName]   VARCHAR (50) NOT NULL,
    [Status]     VARCHAR (20) NOT NULL,
    [TargetLink] VARCHAR (50) NULL,
    CONSTRAINT [PK_Forms] PRIMARY KEY CLUSTERED ([FormID] ASC)
);

