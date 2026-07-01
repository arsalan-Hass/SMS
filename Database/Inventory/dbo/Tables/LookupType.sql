CREATE TABLE [dbo].[LookupType] (
    [LookupTypeId]  INT           NOT NULL,
    [LookupValueId] INT           NOT NULL,
    [Type]          VARCHAR (50)  NOT NULL,
    [Values]        VARCHAR (250) NOT NULL,
    [Text]          VARCHAR (100) NOT NULL,
    [IsActive]      BIT           NOT NULL,
    [CreatedDate]   DATETIME      NULL,
    [CreatedBy]     INT           NULL,
    [ModifiedBy]    INT           NULL,
    [ModifiedDate]  DATETIME      NULL,
    [Fixed]         BIT           NOT NULL,
    [RefLookupType] VARCHAR (50)  NULL,
    [Format]        VARCHAR (10)  NULL,
    [Symbol]        VARCHAR (10)  NULL,
    [SymbolSide]    VARCHAR (10)  NULL
);

