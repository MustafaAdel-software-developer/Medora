USE [MedxServices]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


Create PROCEDURE UpdateRemittanceAdviceNoticeEmail
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE bai
    SET bai.RemittanceAdviceNoticeEmail = e.TechnicalSupportEmail
    FROM BankAccountInfos bai
    INNER JOIN Entity e ON bai.EntityId = e.Id
    WHERE bai.RemittanceAdviceNoticeEmail IS NULL;
END;
GO


