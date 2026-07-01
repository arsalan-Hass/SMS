CREATE TYPE [dbo].[Course_Documents] AS TABLE (
    [DoucmentType] VARCHAR (50)   NOT NULL,
    [SectionId]    INT            NULL,
    [TargetLink]   VARCHAR (1000) NULL,
    [DocumentPath] VARCHAR (200)  NULL,
    [Title]        VARCHAR (100)  NOT NULL,
    [TeacherOnly]  VARCHAR (100)  NULL);

