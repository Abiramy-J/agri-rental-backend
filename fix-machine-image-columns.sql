-- Fix database column sizes for machine images (base64 encoded images)
USE AgriRentalDb_Dev;
GO

-- Update Machines table - PrimaryImageUrl column
ALTER TABLE Machines
ALTER COLUMN PrimaryImageUrl NVARCHAR(MAX) NULL;
GO

-- Update MachineImages table - ImageUrl column
ALTER TABLE MachineImages
ALTER COLUMN ImageUrl NVARCHAR(MAX) NOT NULL;
GO

PRINT 'Machine image columns updated successfully to support base64 images';
