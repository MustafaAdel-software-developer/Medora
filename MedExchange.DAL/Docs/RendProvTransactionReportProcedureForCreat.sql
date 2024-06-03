USE [MedxServices]
GO

/****** Object:  StoredProcedure [dbo].[OrderReport]    Script Date: 1/27/2025 10:09:54 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO




CREATE PROCEDURE [dbo].[OrderReport]
AS
BEGIN
    WITH LastSuccessfulRun AS (
        SELECT TOP 1 
            CAST(FinishedAt AS DATE) AS LastRunDate 
        FROM CronJobs 
        WHERE Status = 2 AND Name= 'rendProvTransactionReport'
        ORDER BY FinishedAt DESC
    ),
    FilteredOrders AS (
        SELECT 
            Id,
            Status,
            CreatedAt,
			UpdatedAt,
            OrderTrackingNumber,
			ServiceId
        FROM Orders o
        CROSS JOIN LastSuccessfulRun ls
        WHERE 
            CAST(o.CreatedAt AS DATE) >= ls.LastRunDate 
            OR CAST(o.UpdatedAt AS DATE) >= ls.LastRunDate
    ),
    OrderCounts AS (
        SELECT 
            COUNT(CASE WHEN Status IN(1,3,5)THEN 1 END) AS Submitted,
            COUNT(CASE WHEN Status = 8 THEN 1 END) AS Approved,
            COUNT(CASE WHEN Status = 9 OR Status = 10 THEN 1 END) AS PendingResultsOrders,
            COUNT(CASE WHEN Status = 13 AND CAST(UpdatedAt AS DATE) = CAST(GETDATE() AS DATE) THEN 1 END) AS CompletedOrdersToday
        FROM FilteredOrders
    ),
    RenderProviders AS (
        SELECT 
            o.Id AS OrderId, 
            e.Name AS RenderProviderName
        FROM FilteredOrders o
        LEFT JOIN Services s ON o.ServiceId = s.Id
        LEFT JOIN Entity e ON s.EntityId = e.Id
    ),
    OrderedByUsers AS (
        SELECT 
            o.Id AS OrderId, 
            u.FirstName AS StaffLoginFirstName,
            u.LastName AS StaffLoginLastName,
            eu.LastLoginTime
        FROM FilteredOrders o
        LEFT JOIN Services s ON o.ServiceId = s.Id
        LEFT JOIN Entity e ON s.EntityId = e.Id
        LEFT JOIN EntityUsers eu ON e.Id = eu.EntityID
        LEFT JOIN [identity].Users u ON eu.ApplicationUserId = u.Id
        WHERE eu.LastLoginTime IS NOT NULL
    ),
    LatestOrderedByUser AS (
        SELECT
            OrderId,
            StaffLoginFirstName,
            StaffLoginLastName,
            LastLoginTime,
            ROW_NUMBER() OVER (PARTITION BY OrderId ORDER BY LastLoginTime DESC) AS RowNum
        FROM OrderedByUsers
    )
    SELECT
        o.OrderTrackingNumber,
        o.Status,
        o.CreatedAt,
        o.UpdatedAt,
        oc.Submitted,
        oc.Approved,
        oc.PendingResultsOrders,
        oc.CompletedOrdersToday,
        rp.RenderProviderName,
        lobu.StaffLoginFirstName + ' ' + lobu.StaffLoginLastName AS StaffLoginName,
        lobu.LastLoginTime
    FROM FilteredOrders o 
    CROSS JOIN OrderCounts oc
    LEFT JOIN RenderProviders rp ON o.Id = rp.OrderId
    LEFT JOIN LatestOrderedByUser lobu ON o.Id = lobu.OrderId AND lobu.RowNum = 1
    CROSS JOIN LastSuccessfulRun ls
    WHERE 
        ls.LastRunDate IS NOT NULL
END
GO


