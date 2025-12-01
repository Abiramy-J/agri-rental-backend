USE AgriRentalDb_Dev;
GO

-- Drop the unique index on OwnerId to allow multiple machines per owner
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Machines_OwnerId' AND object_id = OBJECT_ID('dbo.Machines') AND is_unique = 1)
BEGIN
    DROP INDEX IX_Machines_OwnerId ON dbo.Machines;
    PRINT 'Dropped unique index IX_Machines_OwnerId';

    -- Create a non-unique index for performance
    CREATE NONCLUSTERED INDEX IX_Machines_OwnerId ON dbo.Machines (OwnerId);
    PRINT 'Created non-unique index IX_Machines_OwnerId for query performance';
END
ELSE
BEGIN
    PRINT 'Unique index IX_Machines_OwnerId does not exist or is already non-unique';
END
GO

PRINT 'Machine owners can now have multiple machines!';
