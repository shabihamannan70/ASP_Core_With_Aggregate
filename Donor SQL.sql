Use DonorDbContext_EF
Go
CREATE OR ALTER PROCEDURE spManageDonor
    @Action NVARCHAR(10),              
    @DonorId INT = NULL,               
    @DonorName NVARCHAR(50) = NULL,
    @Image NVARCHAR(150) = NULL,
    @Email NVARCHAR(50) = NULL,
    @Phone NVARCHAR(50) = NULL,
    @IsMember BIT = NULL,
    @DonationsJson NVARCHAR(MAX) = NULL 
AS
BEGIN
    SET NOCOUNT ON;
    -- Transaction safely shuru kora
    BEGIN TRANSACTION;

    BEGIN TRY
        -- 1. INSERT LOGIC
        IF @Action = 'INSERT'
        BEGIN
            -- Table names updated to plural (Donors and Donations)
            INSERT INTO Donors (DonorName, [Image], Email, Phone, IsMember)
            VALUES (@DonorName, @Image, @Email, @Phone, @IsMember);
            
            DECLARE @NewDonorId INT = SCOPE_IDENTITY();

            INSERT INTO Donations (Amount, DonationDate, DonorId)
            SELECT Amount, DonationDate, @NewDonorId
            FROM OPENJSON(@DonationsJson)
            WITH (
                Amount MONEY '$.Amount',
                DonationDate DATE '$.DonationDate'
            );
        END

        -- 2. UPDATE LOGIC
        ELSE IF @Action = 'UPDATE'
        BEGIN
            UPDATE Donors 
            SET DonorName = @DonorName, 
                [Image] = @Image, 
                Email = @Email, 
                Phone = @Phone, 
                IsMember = @IsMember
            WHERE DonorId = @DonorId;

            DELETE FROM Donations WHERE DonorId = @DonorId;

            INSERT INTO Donations (Amount, DonationDate, DonorId)
            SELECT Amount, DonationDate, @DonorId
            FROM OPENJSON(@DonationsJson)
            WITH (
                Amount MONEY '$.Amount',
                DonationDate DATE '$.DonationDate'
            );
        END

        -- 3. DELETE LOGIC
        ELSE IF @Action = 'DELETE'
        BEGIN
            DELETE FROM Donations WHERE DonorId = @DonorId;
            DELETE FROM Donors WHERE DonorId = @DonorId;
        END

        -- Shob thik thakle transaction Commit hobe
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        -- Kono error hole pura kajti cancel (Rollback) hobe
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        
        -- Error-ti pass kora jeno C# side-e bujha jay
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END
GO