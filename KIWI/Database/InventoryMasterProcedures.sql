
GO
CREATE TABLE [dbo].[Tbl_Account_group] (
    [id]                      INT            IDENTITY (0, 1) NOT NULL,
    [name]                    NVARCHAR (100) NULL,
    [code]                    NVARCHAR (20)  NULL,
    [account_nature_id]       INT            NULL,
    [created_date]            DATETIME       NULL,
    [user_id]                 INT            NULL,
    [account_group_master_id] INT            NULL,
    [branch_id]               INT            NULL,
    CONSTRAINT [PK_Tbl_Account_group] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Account_ledger_posting]...';


GO
CREATE TABLE [dbo].[Tbl_Account_ledger_posting] (
    [id]                BIGINT          IDENTITY (0, 1) NOT NULL,
    [voucher_master_id] BIGINT          NULL,
    [ledger_id]         INT             NULL,
    [voucher_type_id]   INT             NULL,
    [credit]            DECIMAL (18, 2) NULL,
    [debit]             DECIMAL (18, 2) NULL,
    [user_id]           INT             NULL,
    [branch_id]         INT             NULL,
    [row_date]          DATETIME        NULL,
    [Delete_Status]     INT             NULL,
    CONSTRAINT [PK_Tbl_Account_ledger_posting] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Branch]...';


GO
CREATE TABLE [dbo].[Tbl_Branch] (
    [id]           INT            IDENTITY (0, 1) NOT NULL,
    [name]         VARCHAR (50)   NULL,
    [code]         VARCHAR (50)   NULL,
    [address]      NVARCHAR (MAX) NULL,
    [gst_number]   NVARCHAR (50)  NULL,
    [email]        NVARCHAR (MAX) NULL,
    [user_id]      INT            NULL,
    [created_Date] DATETIME       NULL,
    [CompanyId]    INT            NULL,
    CONSTRAINT [PK_Tbl_Branch] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Color]...';


GO
CREATE TABLE [dbo].[Tbl_Color] (
    [id]           INT           IDENTITY (0, 1) NOT NULL,
    [name]         NVARCHAR (20) NOT NULL,
    [code]         NVARCHAR (10) NOT NULL,
    [created_date] DATETIME      NOT NULL,
    [user_id]      INT           NOT NULL,
    CONSTRAINT [PK_Tbl_Color] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Company]...';


GO
CREATE TABLE [dbo].[Tbl_Company] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [CompanyName]  NVARCHAR (200) NULL,
    [Address]      NVARCHAR (500) NULL,
    [Logopath]     NVARCHAR (500) NULL,
    [GstNumber]    NVARCHAR (50)  NULL,
    [Pincode]      NVARCHAR (20)  NULL,
    [MobileNumber] NVARCHAR (30)  NULL,
    [Mail]         NVARCHAR (254) NULL,
    [DbName]       NVARCHAR (128) NULL,
    CONSTRAINT [PK_Tbl_Company] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Credential_form]...';


GO
CREATE TABLE [dbo].[Tbl_Credential_form] (
    [id]            INT           NOT NULL,
    [function_name] VARCHAR (100) NOT NULL,
    [category]      VARCHAR (100) NOT NULL,
    [head]          VARCHAR (100) NOT NULL,
    CONSTRAINT [PK_Tbl_User_credential] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Damage_details]...';


GO
CREATE TABLE [dbo].[Tbl_Damage_details] (
    [id]               BIGINT          IDENTITY (0, 1) NOT NULL,
    [damage_master_id] BIGINT          NULL,
    [stock_item_id]    INT             NULL,
    [color_id]         INT             NULL,
    [qty]              DECIMAL (18, 2) NULL,
    [Box_number]       VARCHAR (100)   NULL,
    [rate]             DECIMAL (18, 2) NULL,
    [amount]           DECIMAL (18, 2) NULL,
    [user_id]          INT             NULL,
    [row_date]         DATETIME        NULL,
    [DeleteStatus]     INT             NULL,
    CONSTRAINT [PK_Tbl_Damage_details] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Damage_master]...';


GO
CREATE TABLE [dbo].[Tbl_Damage_master] (
    [id]                BIGINT   IDENTITY (0, 1) NOT NULL,
    [voucher_master_id] BIGINT   NULL,
    [ledger_id]         BIGINT   NULL,
    [user_id]           INT      NULL,
    [branch_id]         INT      NULL,
    [row_date]          DATETIME NULL,
    CONSTRAINT [PK_Tbl_Damage_master] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Duties_and_taxes]...';


GO
CREATE TABLE [dbo].[Tbl_Duties_and_taxes] (
    [id]               INT            IDENTITY (0, 1) NOT NULL,
    [name]             NVARCHAR (100) NOT NULL,
    [code]             NVARCHAR (20)  NOT NULL,
    [output_ledger_id] INT            NOT NULL,
    [input_ledger_id]  INT            NOT NULL,
    [created_date]     DATETIME       NOT NULL,
    [user_id]          INT            NOT NULL,
    CONSTRAINT [PK_Tbl_Duties_and_taxes] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Financial_year]...';


GO
CREATE TABLE [dbo].[Tbl_Financial_year] (
    [id]           INT           IDENTITY (0, 1) NOT NULL,
    [name]         NVARCHAR (50) NOT NULL,
    [start_date]   DATETIME      NOT NULL,
    [end_date]     DATETIME      NOT NULL,
    [is_current]   BIT           NOT NULL,
    [created_date] DATETIME      NOT NULL,
    [user_id]      INT           NOT NULL,
    CONSTRAINT [PK_Tbl_Financial_year] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Item_group]...';


GO
CREATE TABLE [dbo].[Tbl_Item_group] (
    [id]           INT           IDENTITY (0, 1) NOT NULL,
    [name]         NVARCHAR (50) NOT NULL,
    [code]         NVARCHAR (20) NOT NULL,
    [created_date] DATETIME      NOT NULL,
    [user_id]      INT           NOT NULL,
    CONSTRAINT [PK_Tbl_Item_group] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Ledger]...';


GO
CREATE TABLE [dbo].[Tbl_Ledger] (
    [id]               INT            IDENTITY (0, 1) NOT NULL,
    [name]             NVARCHAR (MAX) NULL,
    [code]             NVARCHAR (20)  NULL,
    [account_group_id] INT            NULL,
    [ledger_kind]      NVARCHAR (20)  NULL,
    [phone]            NVARCHAR (20)  NULL,
    [email]            NVARCHAR (MAX) NULL,
    [Address]          NVARCHAR (MAX) NULL,
    [is_active]        BIT            NULL,
    [created_date]     DATETIME       NULL,
    [user_id]          INT            NULL,
    CONSTRAINT [PK_Tbl_Ledger] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Payment]...';


GO
CREATE TABLE [dbo].[Tbl_Payment] (
    [id]             BIGINT          IDENTITY (0, 1) NOT NULL,
    [payment_mode]   VARCHAR (100)   NULL,
    [payment_date]   DATETIME        NULL,
    [from_ledger_id] BIGINT          NULL,
    [to_ledger_id]   BIGINT          NULL,
    [amount]         DECIMAL (18, 2) NULL,
    [description]    NVARCHAR (MAX)  NULL,
    [invoice_number] VARCHAR (50)    NULL,
    [user_id]        INT             NULL,
    [branch_id]      INT             NULL,
    CONSTRAINT [PK_Tbl_Payment] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Purchase_invoice_details]...';


GO
CREATE TABLE [dbo].[Tbl_Purchase_invoice_details] (
    [id]                         BIGINT          IDENTITY (0, 1) NOT NULL,
    [purchase_invoice_master_id] BIGINT          NULL,
    [stock_item_id]              INT             NULL,
    [color_id]                   INT             NULL,
    [qty]                        DECIMAL (18, 2) NULL,
    [Box_number]                 VARCHAR (100)   NULL,
    [rate]                       DECIMAL (18, 2) NULL,
    [amount]                     DECIMAL (18, 2) NULL,
    [user_id]                    INT             NULL,
    [row_date]                   DATETIME        NULL,
    [DeleteStatus]               INT             NULL,
    CONSTRAINT [PK_Tbl_Purchase_invoice_details] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Purchase_invoice_master]...';


GO
CREATE TABLE [dbo].[Tbl_Purchase_invoice_master] (
    [id]                BIGINT   IDENTITY (0, 1) NOT NULL,
    [voucher_master_id] BIGINT   NULL,
    [ledger_id]         BIGINT   NULL,
    [user_id]           INT      NULL,
    [branch_id]         INT      NULL,
    [row_date]          DATETIME NULL,
    CONSTRAINT [PK_Tbl_Purchase_invoice_master] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Purchase_return_details]...';


GO
CREATE TABLE [dbo].[Tbl_Purchase_return_details] (
    [id]                        BIGINT          IDENTITY (0, 1) NOT NULL,
    [purchase_return_master_id] BIGINT          NULL,
    [stock_item_id]             INT             NULL,
    [color_id]                  INT             NULL,
    [rate]                      DECIMAL (18, 2) NULL,
    [qty]                       DECIMAL (18, 2) NULL,
    [Box_number]                VARCHAR (100)   NULL,
    [amount]                    DECIMAL (18, 2) NULL,
    [user_id]                   INT             NULL,
    [row_date]                  DATETIME        NULL,
    [DeleteStatus]              INT             NULL,
    CONSTRAINT [PK_Tbl_Purchase_return_details] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Purchase_return_master]...';


GO
CREATE TABLE [dbo].[Tbl_Purchase_return_master] (
    [id]                BIGINT   IDENTITY (0, 1) NOT NULL,
    [voucher_master_id] BIGINT   NULL,
    [ledger_id]         BIGINT   NULL,
    [user_id]           INT      NULL,
    [branch_id]         INT      NULL,
    [row_date]          DATETIME NULL,
    CONSTRAINT [PK_Tbl_Purchase_return_master] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Reciept]...';


GO
CREATE TABLE [dbo].[Tbl_Reciept] (
    [id]             BIGINT          IDENTITY (0, 1) NOT NULL,
    [Reciept_mode]   VARCHAR (100)   NULL,
    [Reciept_date]   DATETIME        NULL,
    [from_ledger_id] BIGINT          NULL,
    [to_ledger_id]   BIGINT          NULL,
    [amount]         DECIMAL (18, 2) NULL,
    [description]    NVARCHAR (MAX)  NULL,
    [invoice_number] VARCHAR (50)    NULL,
    [user_id]        INT             NULL,
    [branch_id]      INT             NULL,
    CONSTRAINT [PK_Tbl_Reciept] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Sales_invoice_details]...';


GO
CREATE TABLE [dbo].[Tbl_Sales_invoice_details] (
    [id]                      BIGINT          IDENTITY (0, 1) NOT NULL,
    [sales_invoice_master_id] BIGINT          NULL,
    [stock_item_id]           INT             NULL,
    [color_id]                INT             NULL,
    [qty]                     DECIMAL (18, 2) NULL,
    [Box_number]              VARCHAR (100)   NULL,
    [rate]                    DECIMAL (18, 2) NULL,
    [amount]                  DECIMAL (18, 2) NULL,
    [user_id]                 INT             NULL,
    [row_date]                DATETIME        NULL,
    [DeleteStatus]            INT             NULL,
    CONSTRAINT [PK_Tbl_Sales_invoice_details] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Sales_invoice_master]...';


GO
CREATE TABLE [dbo].[Tbl_Sales_invoice_master] (
    [id]                BIGINT   IDENTITY (0, 1) NOT NULL,
    [voucher_master_id] BIGINT   NULL,
    [ledger_id]         BIGINT   NULL,
    [user_id]           INT      NULL,
    [branch_id]         INT      NULL,
    [row_date]          DATETIME NULL,
    [deletestatus]      INT      NULL,
    CONSTRAINT [PK_Tbl_Sales_invoice_master] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Sales_return_details]...';


GO
CREATE TABLE [dbo].[Tbl_Sales_return_details] (
    [id]                     BIGINT          IDENTITY (0, 1) NOT NULL,
    [sales_return_master_id] BIGINT          NULL,
    [stock_item_id]          INT             NULL,
    [color_id]               INT             NULL,
    [qty]                    DECIMAL (18, 2) NULL,
    [Box_number]             VARCHAR (100)   NULL,
    [rate]                   DECIMAL (18, 2) NULL,
    [amount]                 DECIMAL (18, 2) NULL,
    [user_id]                INT             NULL,
    [row_date]               DATETIME        NULL,
    [DeleteStatus]           INT             NULL,
    CONSTRAINT [PK_Tbl_Sales_return_details] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Sales_return_master]...';


GO
CREATE TABLE [dbo].[Tbl_Sales_return_master] (
    [id]                BIGINT   IDENTITY (0, 1) NOT NULL,
    [voucher_master_id] BIGINT   NULL,
    [ledger_id]         BIGINT   NULL,
    [user_id]           INT      NULL,
    [branch_id]         INT      NULL,
    [row_date]          DATETIME NULL,
    CONSTRAINT [PK_Tbl_Sales_return_master] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Settings]...';


GO
CREATE TABLE [dbo].[Tbl_Settings] (
    [SettingsId]   INT           IDENTITY (1, 1) NOT NULL,
    [UserId]       INT           NULL,
    [ModeType]     TINYINT       NULL,
    [CreatedDate]  DATETIME2 (0) NULL,
    [ModifiedDate] DATETIME2 (0) NULL,
    CONSTRAINT [PK_Tbl_Settings] PRIMARY KEY CLUSTERED ([SettingsId] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Stock_item]...';


GO
CREATE TABLE [dbo].[Tbl_Stock_item] (
    [id]              INT           IDENTITY (0, 1) NOT NULL,
    [stock_item_name] NVARCHAR (50) NOT NULL,
    [stock_item_code] NVARCHAR (10) NOT NULL,
    [item_group_id]   INT           NOT NULL,
    [created_date]    DATETIME      NOT NULL,
    [user_id]         INT           NOT NULL,
    [is_active]       BIT           NOT NULL,
    CONSTRAINT [PK_Tbl_Stock_item] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_User]...';


GO
CREATE TABLE [dbo].[Tbl_User] (
    [user_id]            INT            IDENTITY (0, 1) NOT NULL,
    [user_name]          NVARCHAR (50)  NULL,
    [user_password]      NVARCHAR (MAX) NULL,
    [user_email]         NVARCHAR (50)  NULL,
    [user_address]       NVARCHAR (MAX) NULL,
    [user_pincode]       NVARCHAR (20)  NULL,
    [user_mobile]        NVARCHAR (20)  NULL,
    [user_alt_mobile]    NVARCHAR (20)  NULL,
    [user_aadhar_number] NVARCHAR (100) NULL,
    [user_created_date]  DATETIME       NULL,
    [user_branch_id]     INT            NULL,
    [CompanyId]          INT            NULL,
    [IsAdmin]            BIT            NULL,
    [IsSuperAdmin]       BIT            NULL,
    [TokenNumber]        NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_Tbl_User] PRIMARY KEY CLUSTERED ([user_id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_User_cradential]...';


GO
CREATE TABLE [dbo].[Tbl_User_cradential] (
    [id]                  INT            IDENTITY (0, 1) NOT NULL,
    [user_id]             INT            NULL,
    [credential_form_ids] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_Tbl_User_cradential] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Voucher_master]...';


GO
CREATE TABLE [dbo].[Tbl_Voucher_master] (
    [id]              BIGINT          IDENTITY (0, 1) NOT NULL,
    [invoice_number]  VARCHAR (50)    NULL,
    [voucher_type_id] INT             NULL,
    [ledger_id]       INT             NULL,
    [total_qty]       DECIMAL (18, 2) NULL,
    [total_amount]    DECIMAL (18, 2) NULL,
    [voucher_date]    DATETIME        NULL,
    [user_id]         INT             NULL,
    [branch_id]       INT             NULL,
    [rowdate]         DATETIME        NULL,
    CONSTRAINT [PK_Tbl_Voucher_master] PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Table [dbo].[Tbl_Voucher_type]...';


GO
CREATE TABLE [dbo].[Tbl_Voucher_type] (
    [id]                        INT             IDENTITY (0, 1) NOT NULL,
    [name]                      NVARCHAR (100)  NOT NULL,
    [code]                      NVARCHAR (50)   NOT NULL,
    [voucher_type_master_id]    INT             NOT NULL,
    [is_active]                 BIT             NOT NULL,
    [voucher_account_ledger_id] INT             NOT NULL,
    [user_id]                   INT             NOT NULL,
    [created_date]              DATETIME        NOT NULL,
    [row_date]                  DATETIME        NOT NULL,
    [round_off_ledger_id]       DECIMAL (18, 2) NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);


GO
PRINT N'Creating Procedure [dbo].[SP_ClaimUserSession]...';


GO

CREATE   PROCEDURE dbo.SP_ClaimUserSession
	@UserId INT, @TokenNumber NVARCHAR(64), @Force BIT
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;
	BEGIN TRANSACTION;
	UPDATE dbo.Tbl_User WITH (UPDLOCK, ROWLOCK)
	SET TokenNumber = @TokenNumber
	WHERE user_id = @UserId
	  AND (NULLIF(TokenNumber, N'') IS NULL OR @Force = 1);
	IF @@ROWCOUNT = 1
	BEGIN COMMIT; SELECT 1; RETURN; END;
	IF EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_id = @UserId AND NULLIF(TokenNumber, N'') IS NOT NULL)
	BEGIN COMMIT; SELECT 2; RETURN; END;
	COMMIT;
	SELECT 0;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Color_Create]...';


GO

CREATE   PROCEDURE [dbo].[SP_Color_Create]
	@Name NVARCHAR(20), @Code NVARCHAR(10), @UserId INT, @CreatedDate DATETIME
AS
BEGIN
	SET NOCOUNT ON;
	INSERT INTO [dbo].[Tbl_Color] ([name], [code], [created_date], [user_id])
	VALUES (@Name, @Code, @CreatedDate, @UserId);
	SELECT CONVERT(INT, SCOPE_IDENTITY());
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Color_Delete]...';


GO

CREATE   PROCEDURE [dbo].[SP_Color_Delete]
	@Id INT
AS
BEGIN
	SET NOCOUNT ON;
	DELETE FROM [dbo].[Tbl_Color] WHERE [id] = @Id;
	SELECT @@ROWCOUNT;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_CreateDutiesAndTaxes]...';


GO

CREATE PROCEDURE [dbo].[SP_CreateDutiesAndTaxes]
    @name              NVARCHAR(100),
    @code              NVARCHAR(20),
    @output_ledger_id  INT,
    @input_ledger_id   INT,
    @user_id           INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Tbl_Duties_and_taxes WHERE code = @code)
    BEGIN
        SELECT -1;
        RETURN;
    END

    INSERT INTO Tbl_Duties_and_taxes
        (name, code, output_ledger_id, input_ledger_id, created_date, user_id)
    VALUES
        (@name, @code, @output_ledger_id, @input_ledger_id, GETDATE(), @user_id);
END
GO
PRINT N'Creating Procedure [dbo].[SP_CreateLedger]...';


GO

CREATE PROCEDURE [dbo].[SP_CreateLedger]
    @name             NVARCHAR(MAX),
    @code             NVARCHAR(20),
    @account_group_id INT,
    @ledger_kind      NVARCHAR(20),
    @phone            NVARCHAR(20)  = NULL,
    @email            NVARCHAR(MAX) = NULL,
    @Address          NVARCHAR(MAX) = NULL,
    @is_active        BIT,
    @user_id          INT
AS
BEGIN
    SET NOCOUNT ON;
        IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Ledger] WHERE [code] = @code)
        BEGIN
            SELECT 1 AS Result;
            RETURN;
        END
        IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Ledger] WHERE [phone] = @phone)
        BEGIN
            SELECT 2 AS Result;
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Ledger] WHERE [email] = @email)
        BEGIN
            SELECT 3 AS Result;
            RETURN;
        END

        INSERT INTO [dbo].[Tbl_Ledger]
            ([name], [code], [account_group_id], [ledger_kind], [phone], [email],
             [Address], [is_active], [created_date], [user_id])
        VALUES
            (@name, @code, @account_group_id, @ledger_kind, @phone, @email,
             @Address, @is_active, GETDATE(), @user_id);

        SELECT 0 AS Result;
END
GO
PRINT N'Creating Procedure [dbo].[SP_DeleteAccountGroup]...';


GO
CREATE PROCEDURE [dbo].[SP_DeleteAccountGroup]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM [dbo].[Tbl_Account_group]
    WHERE [id] = @Id;

    IF @@ROWCOUNT = 0
        SELECT 0 AS Result;
    ELSE
        SELECT 1 AS Result;
END
GO
PRINT N'Creating Procedure [dbo].[SP_DeleteBranch]...';


GO

CREATE PROCEDURE [dbo].[SP_DeleteBranch]
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

        DELETE FROM dbo.Tbl_Branch
        WHERE id = @id;

        SELECT @@ROWCOUNT AS RowsAffected;
END
GO
PRINT N'Creating Procedure [dbo].[SP_DeleteDutiesAndTaxes]...';


GO

-- DELETE: returns rows affected
CREATE PROCEDURE [dbo].[SP_DeleteDutiesAndTaxes]
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Tbl_Duties_and_taxes WHERE id = @id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_DeleteLedger]...';


GO
CREATE PROCEDURE [dbo].[SP_DeleteLedger]
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM [dbo].[Tbl_Ledger] WHERE [id] = @id;

    IF @@ROWCOUNT > 0
        SELECT 1 AS Result;
    ELSE
        SELECT 0 AS Result;
END
GO
PRINT N'Creating Procedure [dbo].[SP_DeleteSalesInvoice]...';


GO

CREATE   PROCEDURE dbo.SP_DeleteSalesInvoice
	@SalesInvoiceMasterId BIGINT,
	@BranchId INT
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;

	DECLARE @VoucherMasterId BIGINT;

	SELECT @VoucherMasterId = sim.voucher_master_id
	FROM dbo.Tbl_Sales_invoice_master sim
	INNER JOIN dbo.Tbl_Voucher_master vm ON vm.id = sim.voucher_master_id
	WHERE sim.id = @SalesInvoiceMasterId
	  AND sim.branch_id = @BranchId
	  AND vm.branch_id = @BranchId
	  AND vm.voucher_type_id = 1;

	IF @VoucherMasterId IS NULL
	BEGIN
		SELECT 0;
		RETURN;
	END;

	BEGIN TRY
		BEGIN TRANSACTION;

		UPDATE dbo.Tbl_Account_ledger_posting
		SET Delete_Status = 1
		WHERE voucher_master_id = @VoucherMasterId
		  AND branch_id = @BranchId
		  AND ISNULL(Delete_Status, 0) = 0;

		DELETE FROM dbo.Tbl_Sales_invoice_details
		WHERE sales_invoice_master_id = @SalesInvoiceMasterId;

		DELETE FROM dbo.Tbl_Sales_invoice_master
		WHERE id = @SalesInvoiceMasterId AND branch_id = @BranchId;

		DELETE FROM dbo.Tbl_Voucher_master
		WHERE id = @VoucherMasterId AND branch_id = @BranchId AND voucher_type_id = 1;

		COMMIT TRANSACTION;
		SELECT 1;
	END TRY
	BEGIN CATCH
		IF XACT_STATE() <> 0
			ROLLBACK TRANSACTION;
		THROW;
	END CATCH;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_DeleteVoucherType]...';


GO


CREATE PROCEDURE [dbo].[SP_DeleteVoucherType]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM [dbo].[Tbl_Voucher_type] WHERE [id] = @Id;

    SELECT @@ROWCOUNT;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GenerateInvoiceNumber]...';


GO
CREATE PROCEDURE [dbo].[SP_GenerateInvoiceNumber]
    @branch_id INT,
    @prefix    VARCHAR(10) = 'PI'
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @branch_code VARCHAR(20);
    DECLARE @start       VARCHAR(40);
    DECLARE @next        BIGINT;
    DECLARE @invoice     VARCHAR(60);

    SELECT @branch_code = code
    FROM dbo.Tbl_Branch
    WHERE id = @branch_id;

    SET @start = @branch_code + '-' + @prefix + '-';

    SELECT @next = ISNULL(MAX(TRY_CAST(SUBSTRING(invoice_number, LEN(@start) + 1, 20) AS BIGINT)), 0) + 1
    FROM dbo.Tbl_Voucher_master
    WHERE invoice_number LIKE @start + '%' and branch_id=@branch_id;

    SET @invoice = @start + CAST(@next AS VARCHAR(20));

    -- compare against ALL rows (no branch filter); skip forward until unused
    WHILE EXISTS (SELECT 1 FROM dbo.Tbl_Voucher_master WHERE invoice_number = @invoice  and branch_id=@branch_id)
    BEGIN
        SET @next += 1;
        SET @invoice = @start + CAST(@next AS VARCHAR(20));
    END

    SELECT @invoice AS invoice_number;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GeneratePaymentInvoiceNumber]...';


GO
CREATE PROCEDURE [dbo].[SP_GeneratePaymentInvoiceNumber]
    @branch_id INT,
    @prefix    VARCHAR(10) = 'PM'
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @branch_code VARCHAR(20);
    DECLARE @start       VARCHAR(40);
    DECLARE @next        BIGINT;
    DECLARE @invoice     VARCHAR(60);

    SELECT @branch_code = code
    FROM dbo.Tbl_Branch
    WHERE id = @branch_id;

    IF @branch_code IS NULL
    BEGIN
        RAISERROR('Branch not found.', 16, 1);
        RETURN;
    END

    SET @start = @branch_code + '-' + @prefix + '-';

    -- starting point: highest number + 1 (all rows, no branch filter)
    SELECT @next = ISNULL(MAX(TRY_CAST(SUBSTRING(invoice_number, LEN(@start) + 1, 20) AS BIGINT)), 0) + 1
    FROM dbo.Tbl_Payment
    WHERE LEFT(invoice_number, LEN(@start)) = @start and branch_id=@branch_id;

    SET @invoice = @start + CAST(@next AS VARCHAR(20));

    -- compare against ALL rows; skip forward until unused
    WHILE EXISTS (SELECT 1 FROM dbo.Tbl_Payment WHERE invoice_number = @invoice and branch_id=@branch_id)
    BEGIN
        SET @next += 1;
        SET @invoice = @start + CAST(@next AS VARCHAR(20));
    END

    SELECT @invoice AS invoice_number;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GenerateReceiptInvoiceNumber]...';


GO
CREATE PROCEDURE [dbo].[SP_GenerateReceiptInvoiceNumber]
    @branch_id INT,
    @prefix    VARCHAR(10) = 'RC'
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @branch_code VARCHAR(20);
    DECLARE @start       VARCHAR(40);
    DECLARE @last        BIGINT;

    SELECT @branch_code = code
    FROM dbo.Tbl_Branch
    WHERE id = @branch_id;

    SET @start = @branch_code + '-' + @prefix + '-';

    SELECT @last = MAX(TRY_CAST(SUBSTRING(invoice_number, LEN(@start) + 1, 20) AS BIGINT))
    FROM dbo.Tbl_Reciept
    WHERE branch_id = @branch_id
      AND LEFT(invoice_number, LEN(@start)) = @start;

    SELECT @start + CAST(ISNULL(@last, 0) + 1 AS VARCHAR(20)) AS invoice_number;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetAccountGroupById]...';


GO

CREATE PROCEDURE [dbo].[SP_GetAccountGroupById]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [id],
        [name],
        [code],
        [account_nature_id],
        [created_date],
        [account_group_master_id]
    FROM [dbo].[Tbl_Account_group]
    WHERE [id] = @Id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetAllAccountGroup]...';


GO

CREATE PROCEDURE [dbo].[SP_GetAllAccountGroup]
@BranchId int=0,
@CompanyId int=0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [id],
        [name],
        [code],
        [account_nature_id],
        CASE [account_nature_id]
            WHEN 1 THEN 'Asset'
            WHEN 2 THEN 'Income'
            WHEN 3 THEN 'Liability'
            WHEN 4 THEN 'Expenses'
            ELSE '-'
        END AS [nature_name],
        [created_date],
        us.[user_id]
    FROM [dbo].[Tbl_Account_group] ag 
    join Tbl_User as us
    On us.user_id=ag.user_id
    where id!=0 and  us.CompanyId=@CompanyId
    AND(@BranchId=0 or us.user_branch_id=@BranchId)
    ORDER BY [name];
END
GO
PRINT N'Creating Procedure [dbo].[sp_GetAllBranch]...';


GO

CREATE PROCEDURE [dbo].[sp_GetAllBranch]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id, name, code, address, gst_number, email
    FROM dbo.Tbl_Branch where id!=0
    ORDER BY id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetAllColor]...';


GO

CREATE   PROCEDURE [dbo].[SP_GetAllColor]
@BranchId int=0,
@CompanyId int=0
AS
BEGIN
	SET NOCOUNT ON;
	SELECT [id], [name], [code], [created_date], cl.[user_id]
	FROM [dbo].[Tbl_Color] as cl
	JOIN Tbl_User as us
	ON us.user_id=cl.user_id
	where cl.id!=0 AND us.CompanyId=@CompanyId
	AND (us.user_branch_id=@BranchId or @BranchId=0)

	ORDER BY [name];
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetAllDutiesAndTaxes]...';


GO

-- GET ALL
CREATE PROCEDURE [dbo].[SP_GetAllDutiesAndTaxes]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id, name, code, created_date
    FROM Tbl_Duties_and_taxes where id!=0
    ORDER BY name;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetAllItemGroup]...';


GO
CREATE PROCEDURE [dbo].[SP_GetAllItemGroup]
AS
BEGIN
    SELECT
        Id,
        Name,
        Code,
        created_date,
        user_id
    FROM Tbl_Item_group where Id!=0
    ORDER BY Id DESC;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetAllLedger]...';


GO
-- GET ALL
CREATE   PROCEDURE [dbo].[SP_GetAllLedger]
@branchId int=0,
@companyId int=0,
@ledgerType varchar(50)=''
AS
BEGIN
    SET NOCOUNT ON;

    SELECT l.[id], l.[name], l.[code], l.[account_group_id],
           ag.[name] AS accountgroupname,
           l.[ledger_kind], l.[phone], l.[email], l.[Address]
          , l.[is_active], l.[created_date], l.[user_id]
    FROM [dbo].[Tbl_Ledger] AS l
    JOIN [dbo].[Tbl_Account_Group] AS ag ON ag.[id] = l.[account_group_id]
    Join Tbl_User as us
    On us.user_id=l.user_id
    where l.Id!=0 AND us.CompanyId=@companyId
    AND (@branchId=0 or us.user_branch_id=@branchId)
    AND (@ledgerType='' or l.ledger_kind=@ledgerType)
    ORDER BY l.[name];
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetAllPayment]...';


GO
CREATE PROCEDURE [dbo].[SP_GetAllPayment]
    @FromDate  date = NULL,
    @ToDate    date = NULL,
    @BranchId  int = 0,
    @IsAdmin   bit,
    @CompanyId int = 0,
    @InvoiceNo varchar(100) = ''
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.[id], p.[invoice_number], p.[amount],
        p.[from_ledger_id] AS [credit_ledger_id], cl.[name] AS [credit_ledger_name],
        p.[to_ledger_id] AS [debit_ledger_id], dl.[name] AS [debit_ledger_name],
        p.[payment_date] AS [transaction_date], p.[description]
    FROM [dbo].[Tbl_Payment] AS p
    INNER JOIN [dbo].[Tbl_Ledger] AS cl ON cl.[id] = p.[from_ledger_id]
    INNER JOIN [dbo].[Tbl_Ledger] AS dl ON dl.[id] = p.[to_ledger_id]
    INNER JOIN [dbo].[Tbl_Branch] AS branch ON branch.[id] = p.[branch_id]
    WHERE p.[id] != 0
      AND (@FromDate IS NULL OR p.[payment_date] >= @FromDate)
      AND (@ToDate IS NULL OR p.[payment_date] < DATEADD(DAY, 1, @ToDate))
      AND (ISNULL(@InvoiceNo, '') = '' OR p.[invoice_number] LIKE '%' + @InvoiceNo + '%')
      AND branch.[CompanyId] = @CompanyId
      AND (
            (@IsAdmin = 1 AND (@BranchId = 0 OR p.[branch_id] = @BranchId))
            OR (@IsAdmin = 0 AND p.[branch_id] = @BranchId)
          )
    ORDER BY  p.[id] DESC;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetAllPurchaseInvoice]...';


GO


CREATE PROCEDURE [dbo].[SP_GetAllPurchaseInvoice]
    @FromDate  DATE,
    @ToDate    DATE,
    @BranchId  INT,
    @IsAdmin   INT,
    @CompanyId INT,
    @InvoiceNo NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;


    DECLARE @ToDateEnd DATE = DATEADD(DAY, 1, @ToDate);


    SELECT
        pim.voucher_master_id AS id,
        vm.voucher_date,
        vm.invoice_number,
        vm.total_amount,
        vm.total_qty,
        ld.name AS ledgername
    FROM dbo.Tbl_Purchase_invoice_master pim
    INNER JOIN dbo.Tbl_Voucher_master vm ON vm.id = pim.voucher_master_id
    INNER JOIN dbo.Tbl_Ledger ld         ON ld.id = vm.ledger_id
    INNER JOIN dbo.Tbl_Branch branch     ON branch.id = pim.branch_id      -- adjust, see note below
    WHERE vm.voucher_date >= @FromDate
      AND vm.voucher_date <  @ToDateEnd
      AND (@InvoiceNo IS NULL OR @InvoiceNo = '' OR vm.invoice_number = @InvoiceNo)
      AND (
            (@IsAdmin = 1 AND @BranchId = 0 AND branch.CompanyId = @CompanyId)
         OR (@IsAdmin = 1 AND @BranchId > 0 AND pim.branch_id = @BranchId AND branch.CompanyId = @CompanyId)
         OR (@IsAdmin <> 1 AND pim.branch_id = @BranchId AND branch.CompanyId = @CompanyId)
          )
    ORDER BY pim.voucher_master_id DESC;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetAllPurchaseReturn]...';


GO

CREATE PROCEDURE [dbo].[SP_GetAllPurchaseReturn]
    @FromDate  DATETIME     = NULL,
    @ToDate    DATETIME     = NULL,
    @BranchId  INT          = 0,
    @IsAdmin   INT          = 0,
    @CompanyId INT          = 0,
    @InvoiceNo NVARCHAR(50) = ''
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @FromDay  DATETIME = CONVERT(DATETIME, CONVERT(DATE, ISNULL(@FromDate, '1900-01-01')));
    DECLARE @ToDayEnd DATETIME = DATEADD(DAY, 1, CONVERT(DATETIME, CONVERT(DATE, ISNULL(@ToDate, GETDATE()))));

    SELECT
        rm.[id],
        vm.[invoice_number],
        rm.[ledger_id],
        ld.[name]          AS [ledgername],
        vm.[voucher_date],
        vm.[total_amount],
		vm.[total_qty]
    FROM [dbo].[Tbl_Purchase_return_master] AS rm
    INNER JOIN [dbo].[Tbl_Voucher_master]   AS vm ON vm.[id] = rm.[voucher_master_id]
    INNER JOIN [dbo].[Tbl_User]             AS us ON us.[user_id] = vm.[user_id]
    LEFT  JOIN [dbo].[Tbl_Ledger]           AS ld ON ld.[id] = rm.[ledger_id]
    WHERE rm.[id] <> 0
      AND us.[CompanyId] = @CompanyId
      AND vm.[voucher_date] >= @FromDay
      AND vm.[voucher_date] <=  @ToDayEnd
      AND (@InvoiceNo = '' OR vm.[invoice_number] = @InvoiceNo)
      AND (
            (@IsAdmin  = 1 AND (@BranchId = 0 OR vm.[branch_id] = @BranchId)) 
         OR (@IsAdmin <> 1 AND vm.[branch_id] = @BranchId)
          )
    ORDER BY rm.[id] DESC;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetAllReciept]...';


GO

CREATE   PROCEDURE [dbo].[SP_GetAllReciept]
 @FromDate  date = NULL,
    @ToDate    date = NULL,
    @BranchId  int = 0,
    @IsAdmin   bit,
    @CompanyId int = 0,
    @InvoiceNo varchar(100) = ''
AS
BEGIN
	SET NOCOUNT ON;
	SELECT
		r.[id], r.[invoice_number], r.[amount],
		r.[to_ledger_id] AS [credit_ledger_id], cl.[name] AS [credit_ledger_name],
		r.[from_ledger_id] AS [debit_ledger_id], dl.[name] AS [debit_ledger_name],
		r.[Reciept_date] AS [transaction_date], r.[description]
	FROM [dbo].[Tbl_Reciept] AS r
	JOIN [dbo].[Tbl_Ledger] AS cl ON cl.[id] = r.[to_ledger_id]
	JOIN [dbo].[Tbl_Ledger] AS dl ON dl.[id] = r.[from_ledger_id]
    INNER JOIN [dbo].[Tbl_Branch] AS branch ON branch.[id] = r.[branch_id]
	WHERE r.[id] != 0
      AND (@FromDate IS NULL OR r.Reciept_date >= @FromDate)
      AND (@ToDate IS NULL OR r.Reciept_date < DATEADD(DAY, 1, @ToDate))
      AND (ISNULL(@InvoiceNo, '') = '' OR r.[invoice_number] LIKE '%' + @InvoiceNo + '%')
      AND branch.[CompanyId] = @CompanyId
      AND (
            (@IsAdmin = 1 AND (@BranchId = 0 OR r.[branch_id] = @BranchId))
            OR (@IsAdmin = 0 AND r.[branch_id] = @BranchId)
          )
    ORDER BY r.[id] DESC;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetAllSalesInvoice]...';


GO

CREATE PROCEDURE [dbo].[SP_GetAllSalesInvoice]
    @FromDate  DATETIME,
    @ToDate    DATETIME,
    @BranchId  INT,
    @IsAdmin   INT,
    @CompanyId INT,
    @InvoiceNo NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sim.id,
        sim.id AS sales_invoice_master_id,
        vm.invoice_number,
        sim.ledger_id,
        ISNULL(customer.name, N'') AS customer_name,
        ISNULL(branch.name, N'') AS branch_name,
        vm.voucher_date,
        vm.total_amount,
        vm.total_qty

    FROM dbo.Tbl_Sales_invoice_master sim

    INNER JOIN dbo.Tbl_Voucher_master vm
        ON vm.id = sim.voucher_master_id

    INNER JOIN dbo.Tbl_Ledger customer
        ON customer.id = sim.ledger_id

    INNER JOIN dbo.Tbl_Branch branch
        ON branch.id = sim.branch_id

    WHERE sim.id != 0
      AND vm.voucher_date >= @FromDate
      AND vm.voucher_date <= @ToDate
      AND ISNULL(sim.deletestatus, 0) = 0

      AND (
            @InvoiceNo IS NULL
            OR @InvoiceNo = ''
            OR vm.invoice_number = @InvoiceNo
          )

      AND (
            -- Admin: All branches under the company
            (@IsAdmin = 1
                AND @BranchId = 0
                AND branch.CompanyId = @CompanyId)

            OR

            -- Admin: Selected branch
            (@IsAdmin = 1
                AND @BranchId > 0
                AND sim.branch_id = @BranchId
                AND branch.CompanyId = @CompanyId)

            OR

            -- Normal user: Own branch and own entries
            (@IsAdmin <> 1
                AND sim.branch_id = @BranchId
                AND branch.CompanyId = @CompanyId)
          )

    ORDER BY vm.voucher_date DESC, sim.id DESC;

END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetAllSalesReturn]...';


GO
CREATE PROCEDURE [dbo].[SP_GetAllSalesReturn]
    @FromDate  DATETIME      = NULL,
    @ToDate    DATETIME      = NULL,
    @BranchId  INT,
    @IsAdmin   INT,
    @CompanyId INT,
    @InvoiceNo NVARCHAR(50)  = ''
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FromDay DATETIME = CONVERT(DATETIME, CONVERT(DATE, ISNULL(@FromDate, '1900-01-01')));
    DECLARE @ToDayEnd DATETIME = DATEADD(DAY, 1, CONVERT(DATETIME, CONVERT(DATE, ISNULL(@ToDate, GETDATE()))));

    SELECT
        pim.voucher_master_id AS id,
        vm.voucher_date,
        vm.invoice_number,
        vm.total_amount,
        ld.name AS ledgername,
		vm.total_qty
    FROM dbo.Tbl_Sales_return_master pim
    INNER JOIN dbo.Tbl_Voucher_master vm ON vm.id = pim.voucher_master_id
    INNER JOIN dbo.Tbl_Ledger ld         ON ld.id = vm.ledger_id
    INNER JOIN dbo.Tbl_Branch branch     ON branch.id = pim.branch_id
    WHERE vm.voucher_date >= @FromDay
      AND vm.voucher_date <  @ToDayEnd
      AND (@InvoiceNo = '' OR vm.invoice_number = @InvoiceNo)
      AND (
            (@IsAdmin = 1  AND @BranchId = 0 AND branch.CompanyId = @CompanyId)
         OR (@IsAdmin = 1  AND @BranchId > 0 AND pim.branch_id = @BranchId AND branch.CompanyId = @CompanyId)
         OR (@IsAdmin <> 1 AND pim.branch_id = @BranchId AND branch.CompanyId = @CompanyId)
          )
    ORDER BY pim.voucher_master_id DESC;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetAllVoucherType]...';


GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[SP_GetAllVoucherType]
@branch_id int=0,
@company_id int=0,
@vouchertypemaster_id int=0
AS
BEGIN
	SET NOCOUNT ON;

	select id,name,code,created_date,is_active from Tbl_Voucher_type as vt
	join Tbl_User as us
	On us.user_id=vt.user_id

	where id!=0 and us.CompanyId=@company_id
	AND (@branch_id=0 or us.user_branch_id=@branch_id)
	AND (@vouchertypemaster_id=0 or vt.voucher_type_master_id=@vouchertypemaster_id)
	
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetBranchById]...';


GO

CREATE PROCEDURE [dbo].[SP_GetBranchById]
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id, name, code, address, gst_number, email
    FROM dbo.Tbl_Branch
    WHERE id = @id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetColorById]...';


GO

CREATE   PROCEDURE [dbo].[SP_GetColorById]
	@Id INT
AS
BEGIN
	SET NOCOUNT ON;
	SELECT [id], [name], [code], [created_date], [user_id]
	FROM [dbo].[Tbl_Color]
	WHERE [id] = @Id;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetCredentialCategories]...';


GO

CREATE PROCEDURE SP_GetCredentialCategories
AS
BEGIN
	SET NOCOUNT ON;

	SELECT DISTINCT category
	FROM Tbl_Credential_form
	WHERE NULLIF(LTRIM(RTRIM(category)), '') IS NOT NULL
	ORDER BY category;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetCredentialFunctions]...';


GO

CREATE PROCEDURE [dbo].[SP_GetCredentialFunctions]
	@category VARCHAR(100)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT id, function_name, category, ISNULL(head, '') AS head
	FROM Tbl_Credential_form
	WHERE category = @category
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetCredentialUsers]...';


GO

CREATE PROCEDURE [dbo].[SP_GetCredentialUsers]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		u.user_id,
		u.user_name AS username,
		b.name AS branch_name,
		u.user_address AS address
	FROM Tbl_User AS u
	INNER JOIN Tbl_Branch AS b ON b.id = u.user_branch_id
	ORDER BY u.user_id;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetDiscountAccountLedgers]...';


GO
CREATE PROCEDURE [dbo].[SP_GetDiscountAccountLedgers]
AS
BEGIN
    SET NOCOUNT ON;

    Select ld.id,ld.name from Tbl_Ledger as ld
    join Tbl_Account_group as ag
    on ag.id=ld.account_group_id
    where account_group_master_id=1
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetDutiesAndTaxesById]...';


GO
CREATE PROCEDURE [dbo].[SP_GetDutiesAndTaxesById]
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT dt.id, dt.name, dt.code, dt.output_ledger_id, dt.input_ledger_id,dt.created_date,ld1.name as inputledgername,ld2.name as outputledgername
    FROM Tbl_Duties_and_taxes as dt
    Join Tbl_Ledger as ld1
    on ld1.id=dt.input_ledger_id
    join Tbl_Ledger as ld2
    on ld2.Id=dt.output_ledger_id
    WHERE dt.id = @id
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetItemGroupById]...';


GO
CREATE PROCEDURE [dbo].[SP_GetItemGroupById]
    @Id INT
AS
BEGIN
      SELECT
        Id,
        Name,
        Code,
        created_date,
        user_id
    FROM Tbl_Item_group
    WHERE Id = @Id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetLedgerById]...';


GO

-- GET BY ID
CREATE   PROCEDURE [dbo].[SP_GetLedgerById]
    @id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT l.[id], l.[name], l.[code], l.[account_group_id],
           ag.[name] AS accountgroupname,
           l.[ledger_kind], l.[phone], l.[email], l.[Address],
           l.[is_active], l.[created_date], l.[user_id]
    FROM [dbo].[Tbl_Ledger] AS l
    JOIN [dbo].[Tbl_Account_Group] AS ag ON ag.[id] = l.[account_group_id]
    WHERE l.[id] = @id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetLedgerDetailedReport]...';


GO
CREATE PROCEDURE [dbo].[SP_GetLedgerDetailedReport]
	@ledger_id BIGINT,
	@branchId int=0,
    @companyId int=0
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		l.[name] AS [ledger_name],
		COALESCE(
			NULLIF(LTRIM(RTRIM(vm.[invoice_number])), ''),
			NULLIF(LTRIM(RTRIM(pay.[invoice_number])), ''),
			NULLIF(LTRIM(RTRIM(rc.[invoice_number])), ''),
			''
		) AS [invoice_number],
		ISNULL(p.[credit], 0) AS [credit],
		ISNULL(p.[debit], 0) AS [debit],
		COALESCE(
			NULLIF(LTRIM(RTRIM(vm.[voucher_date])), ''),
			NULLIF(LTRIM(RTRIM(pay.[Payment_date])), ''),
			NULLIF(LTRIM(RTRIM(rc.[Reciept_date])), ''),
			''
		) AS [transaction_date]
	FROM [dbo].[Tbl_Account_ledger_posting] AS p
	INNER JOIN [dbo].[Tbl_Ledger] AS l
		ON l.[id] = p.[ledger_id]
	LEFT JOIN [dbo].[Tbl_Voucher_master] AS vm
		ON vm.[id] = p.[voucher_master_id]
	LEFT JOIN [dbo].Tbl_Payment as pay
	on pay.id=p.voucher_master_id
	LEFT JOIN [dbo].Tbl_Reciept as rc
	on rc.id=p.voucher_master_id
	join Tbl_Branch as br
	on br.id=p.branch_id
	WHERE p.[ledger_id] = @ledger_id
		AND ISNULL(p.[Delete_Status], 0) = 0
		AND br.CompanyId=@companyId
		AND (P.branch_id=@branchId or @branchId=0)
	ORDER BY vm.[voucher_date], p.[id];
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetLedgerReport]...';


GO
CREATE PROCEDURE [dbo].[SP_GetLedgerReport]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		l.[id] AS [ledger_id],
		l.[name] AS [ledger_name],
		COALESCE(SUM(CASE WHEN ISNULL(p.[credit], 0) > 0 THEN p.[credit] ELSE 0 END), 0) AS [total_credit],
		COALESCE(SUM(CASE WHEN ISNULL(p.[debit], 0) > 0 THEN p.[debit] ELSE 0 END), 0) AS [total_debit],
		COALESCE(SUM(ISNULL(p.[debit], 0) - ISNULL(p.[credit], 0)), 0) AS [balance]
	FROM [dbo].[Tbl_Ledger] AS l
	 JOIN [dbo].[Tbl_Account_ledger_posting] AS p
		ON p.[ledger_id] = l.[id]
		AND ISNULL(p.[Delete_Status], 0) = 0
	GROUP BY l.[id], l.[name]
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetOrCreateUserTheme]...';


GO

CREATE   PROCEDURE dbo.SP_GetOrCreateUserTheme
	@UserId INT
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @ModeType TINYINT;


		SELECT @ModeType = ModeType
		FROM dbo.Tbl_Settings
		WHERE UserId = @UserId;

		IF @ModeType IS NULL
		BEGIN
			INSERT INTO dbo.Tbl_Settings (UserId, ModeType)
			VALUES (@UserId, 1);

			SET @ModeType = 1;
		END;

		SELECT @ModeType AS ModeType;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetOtherServiceAccountLedgers]...';


GO


CREATE PROCEDURE [dbo].[SP_GetOtherServiceAccountLedgers]
AS
BEGIN
    SET NOCOUNT ON;

    Select ld.id,ld.name from Tbl_Ledger as ld
    join Tbl_Account_group as ag
    on ag.id=ld.account_group_id
    where account_group_master_id=1
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetPaymentById]...';


GO

CREATE   PROCEDURE [dbo].[SP_GetPaymentById]
	@id BIGINT
AS
BEGIN
	SET NOCOUNT ON;
	SELECT [id], [invoice_number], [payment_mode], [payment_date], [from_ledger_id], [to_ledger_id],
		   [amount], [description], [user_id], [branch_id]
	FROM [dbo].[Tbl_Payment]
	WHERE [id] = @id;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetProfitLossReport]...';


GO
CREATE   PROCEDURE [dbo].[SP_GetProfitLossReport]
	@from_date DATE,
	@to_date DATE,
	@branch_id int =0,
    @company_id int=0
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @to_date_exclusive DATETIME = DATEADD(DAY, 1, CAST(@to_date AS DATETIME));

	;WITH IncomeTransactions AS
	(
		SELECT
			vm.id AS voucher_master_id,
			vm.voucher_date AS transaction_date,
			vm.invoice_number,
			'Sales' AS transaction_type,
			'Sales invoice income' AS description,
			ISNULL(vm.total_amount, 0) AS amount
		FROM Tbl_Sales_invoice_master AS sim
		INNER JOIN Tbl_Voucher_master AS vm ON vm.id = sim.voucher_master_id
		INNER JOIN Tbl_User as us
		ON us.user_id=vm.user_id
		WHERE sim.id!=0
		AND us.CompanyId=@company_id
		AND (@branch_id=0 or vm.branch_id=@branch_id) 
		AND vm.voucher_date >= CAST(@from_date AS DATETIME)
			AND vm.voucher_date < @to_date_exclusive
	),
	ExpenseTransactions AS
	(
		SELECT
			vm.id AS voucher_master_id,
			vm.voucher_date AS transaction_date,
			vm.invoice_number,
			'Purchase' AS transaction_type,
			'Purchase invoice expense' AS description,
			ISNULL(vm.total_amount, 0) AS amount
		FROM Tbl_Purchase_invoice_master AS pim
		INNER JOIN Tbl_Voucher_master AS vm ON vm.id = pim.voucher_master_id
		INNER JOIN Tbl_User as us
		ON us.user_id=vm.user_id
		WHERE us.CompanyId=@company_id
		AND (@branch_id=0 or vm.branch_id=@branch_id)
		AND pim.id!=0
		AND vm.voucher_date >= CAST(@from_date AS DATETIME)
	    AND vm.voucher_date < @to_date_exclusive
	),
	Transactions AS
	(
		SELECT * FROM IncomeTransactions
		UNION ALL
		SELECT * FROM ExpenseTransactions
	)
	SELECT * INTO #ProfitLossTransactions FROM Transactions;

	SELECT
		ISNULL(SUM(CASE WHEN transaction_type = 'Sales' THEN amount ELSE 0 END), 0) AS total_income,
		ISNULL(SUM(CASE WHEN transaction_type = 'Purchase' THEN amount ELSE 0 END), 0) AS total_expenses,
		ISNULL(SUM(CASE WHEN transaction_type = 'Sales' THEN amount ELSE 0 END), 0) -
			ISNULL(SUM(CASE WHEN transaction_type = 'Purchase' THEN amount ELSE 0 END), 0) AS gross_profit,
		ISNULL(SUM(CASE WHEN transaction_type = 'Sales' THEN amount ELSE 0 END), 0) -
			ISNULL(SUM(CASE WHEN transaction_type = 'Purchase' THEN amount ELSE 0 END), 0) AS net_profit,
		CASE
			WHEN ISNULL(SUM(CASE WHEN transaction_type = 'Sales' THEN amount ELSE 0 END), 0) = 0 THEN 0
			ELSE
				(
					(
						ISNULL(SUM(CASE WHEN transaction_type = 'Sales' THEN amount ELSE 0 END), 0)
						- ISNULL(SUM(CASE WHEN transaction_type = 'Purchase' THEN amount ELSE 0 END), 0)
					) * 100.0
				) / ISNULL(SUM(CASE WHEN transaction_type = 'Sales' THEN amount ELSE 0 END), 0)
		END AS profit_loss_percentage
	FROM #ProfitLossTransactions;

	SELECT
		transaction_date,
		invoice_number,
		transaction_type,
		description,
		amount
	FROM #ProfitLossTransactions
	ORDER BY transaction_date DESC, voucher_master_id DESC;

	DROP TABLE #ProfitLossTransactions;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetPurchaseInvoiceDetailsReport]...';


GO


CREATE PROCEDURE SP_GetPurchaseInvoiceDetailsReport
	@purchase_invoice_master_id BIGINT
AS
BEGIN
	SET NOCOUNT ON;
	SELECT 
		si.stock_item_name,
		pid.[rate],
		ISNULL(pid.[amount], 0) AS amount,
		ISNULL(pid.qty,0) AS amount,
		pid.box_number
	FROM Tbl_Purchase_invoice_details pid
	JOIN Tbl_Stock_item as si
	 ON pid.[stock_item_id] = si.[id]
	WHERE 
		pid.[purchase_invoice_master_id] = @purchase_invoice_master_id
	ORDER BY 
		pid.[id];
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetPurchaseInvoiceMasterIdByVoucherMaster]...';


GO


CREATE   PROCEDURE [dbo].[SP_GetPurchaseInvoiceMasterIdByVoucherMaster]
	@voucher_master_id BIGINT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT TOP (1) [id]
	FROM [dbo].[Tbl_Purchase_invoice_master]
	WHERE [voucher_master_id] = @voucher_master_id;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetPurchaseReturnById]...';


GO

CREATE   PROCEDURE [dbo].[SP_GetPurchaseReturnById]
	@purchase_return_master_id BIGINT
AS
BEGIN
	SET NOCOUNT ON;
	SELECT
		rm.[id] AS [purchase_return_master_id], vm.[id] AS [voucher_master_id], vm.[invoice_number],
		vm.[voucher_type_id], rm.[ledger_id],ld.name as ledger_name, rm.[branch_id], rm.[user_id], rm.[row_date] AS [voucher_date],
		vm.[total_amount], vm.[total_qty],
		rd.[id] AS [purchase_return_details_id], rd.[stock_item_id], si.[stock_item_name],
		rd.[color_id], co.[name] AS [color_name], rd.[rate], rd.[amount] AS [detail_total_amount],rd.qty,rd.box_number
	FROM [dbo].[Tbl_Purchase_return_master] AS rm
	INNER JOIN [dbo].[Tbl_Voucher_master] AS vm ON vm.[id] = rm.[voucher_master_id]
	INNER JOIN [dbo].[Tbl_Purchase_return_details] AS rd ON rd.[purchase_return_master_id] = rm.[id]
	JOIN [dbo].[Tbl_Stock_item] AS si ON si.[id] = rd.[stock_item_id]
	JOIN [dbo].[Tbl_Color] AS co ON co.[id] = rd.[color_id]
	Join Tbl_ledger as ld
	On ld.id=rm.ledger_id
	WHERE rm.[id] = @purchase_return_master_id and ISNULL(rd.DeleteStatus,0)=0
	ORDER BY rd.[id];
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetPurchaseSummaryReport]...';


GO

CREATE PROCEDURE [dbo].[SP_GetPurchaseSummaryReport]
	@from_date DATETIME,
	@to_date DATETIME,
	@branch_id int=0,
    @company_id int=0
AS
BEGIN
	SET NOCOUNT ON;
	SELECT 
		pim.[id] AS purchase_invoice_master_id,
		vm.[invoice_number],
		vm.[voucher_date],
		us.user_name AS created_user,
		ISNULL(vm.[total_amount], 0) AS total_amount,
		ISNULL(vm.[total_qty], 0) AS total_qty
	FROM 
		[Tbl_Purchase_invoice_master] pim
		join Tbl_Voucher_master as vm
		on vm.id=pim.voucher_master_id
		join Tbl_User as us
		on us.user_id=vm.user_id
	WHERE pim.id!=0
		AND us.CompanyId=@company_id
		AND (@branch_id=0 or vm.branch_id=@branch_id)
	    AND	CAST(vm.[voucher_date] AS DATE) >= CAST(@from_date AS DATE)
		AND CAST(vm.[voucher_date] AS DATE) <= CAST(@to_date AS DATE)
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetRecieptById]...';


GO


CREATE   PROCEDURE [dbo].[SP_GetRecieptById]
	@id BIGINT
AS
BEGIN
	SET NOCOUNT ON;
	SELECT [id], [invoice_number], [Reciept_mode], [Reciept_date], [from_ledger_id], [to_ledger_id],
		   [amount], [description], [user_id], [branch_id]
	FROM [dbo].[Tbl_Reciept]
	WHERE [id] = @id;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetRoundOffAccountLedgers]...';


GO

CREATE PROCEDURE [dbo].[SP_GetRoundOffAccountLedgers]
AS
BEGIN
    SET NOCOUNT ON;

    Select ld.id,ld.name from Tbl_Ledger as ld
    join Tbl_Account_group as ag
    on ag.id=ld.account_group_id
    where account_group_master_id=1
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetSalesAccountLedgers]...';


GO

Create PROCEDURE [dbo].[SP_GetSalesAccountLedgers]
AS
BEGIN
    SET NOCOUNT ON;

    Select ld.id,ld.name from Tbl_Ledger as ld
    join Tbl_Account_group as ag
    on ag.id=ld.account_group_id
    where account_group_master_id=1
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetSalesInvoiceDetailsForEdit]...';


GO


CREATE   PROCEDURE [dbo].[SP_GetSalesInvoiceDetailsForEdit]
	@sales_invoice_master_id BIGINT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		sim.[id] AS [sales_invoice_master_id],
		vm.[id] AS [voucher_master_id],
		vm.[invoice_number],
		vm.[voucher_type_id],
		vm.[ledger_id],
		vm.[branch_id],
		vm.[user_id],
		vm.[voucher_date],
		vm.[total_amount],
		vm.[total_qty],
		sid.[id] AS [sales_invoice_details_id],
		sid.[stock_item_id],
		sid.[color_id],
		sid.[rate],
		sid.[amount] AS amount,
		sid.box_number,
		sid.[qty] AS qty
		,si.stock_item_name,co.name as color

	FROM [dbo].[Tbl_Sales_invoice_master] AS sim
	INNER JOIN [dbo].[Tbl_Voucher_master] AS vm ON vm.[id] = sim.[voucher_master_id]
	INNER JOIN [dbo].[Tbl_Sales_invoice_details] AS sid ON sid.[sales_invoice_master_id] = sim.[id]
	JOIN [dbo].[Tbl_Stock_item] AS si ON si.[id] = sid.[stock_item_id]
	JOIN [dbo].[Tbl_Color] AS co ON co.[id] = sid.[color_id]
	WHERE sim.[id] = @sales_invoice_master_id and ISNULL(sid.DeleteStatus,0)=0
	ORDER BY sid.[id];
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetSalesInvoiceDetailsReport]...';


GO
CREATE PROCEDURE SP_GetSalesInvoiceDetailsReport
	@sales_invoice_master_id BIGINT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		si.stock_item_name,
		sid.rate,
		sid.amount,
		sid.qty,
		sid.box_number
	FROM Tbl_Sales_invoice_details sid
	JOIN Tbl_Stock_item si ON sid.stock_item_id = si.id
	WHERE sid.sales_invoice_master_id = @sales_invoice_master_id

END
GO
PRINT N'Creating Procedure [dbo].[SP_GetSalesReturnById]...';


GO

CREATE   PROCEDURE [dbo].[SP_GetSalesReturnById]
	@sales_return_master_id BIGINT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		rm.[id] AS [sales_return_master_id],
		vm.[id] AS [voucher_master_id],
		vm.[invoice_number],
		vm.[voucher_type_id],
		rm.[ledger_id],
		rm.[branch_id],
		rm.[user_id],
		rm.[row_date] AS [voucher_date],
		vm.[total_amount],
		vm.[total_qty],
		rd.[id] AS [sales_return_details_id],
		rd.[stock_item_id],
		si.[stock_item_name],
		rd.[color_id],
		co.[name] AS [color_name],
		rd.[rate],
		rd.[amount] AS amount,
		rd.qty,
		rd.box_number
	FROM [dbo].[Tbl_Sales_return_master] AS rm
	JOIN [dbo].[Tbl_Voucher_master] AS vm ON vm.[id] = rm.[voucher_master_id]
	JOIN [dbo].[Tbl_Sales_return_details] AS rd ON rd.[sales_return_master_id] = rm.[id]
	JOIN [dbo].[Tbl_Stock_item] AS si ON si.[id] = rd.[stock_item_id]
	JOIN [dbo].[Tbl_Color] AS co ON co.[id] = rd.[color_id]
	WHERE rm.voucher_master_id = @sales_return_master_id and ISNULL(rd.DeleteStatus,0)=0
	ORDER BY rd.[id];
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetSalesSummaryReport]...';


GO

CREATE PROCEDURE [dbo].[SP_GetSalesSummaryReport]
	@from_date DATETIME,
	@to_date DATETIME,
	@branch_id int =0,
	@company_id int=0
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		vm.invoice_number,
		vm.voucher_date,
		u.user_name AS created_user,
		vm.total_amount,
		vm.total_qty,
		sim.id as sales_invoice_master_id
	FROM Tbl_Sales_invoice_master sim
	JOIN Tbl_Voucher_master vm ON sim.voucher_master_id = vm.id
	JOIN Tbl_User u ON vm.user_id = u.user_id
	WHERE vm.voucher_date >= @from_date
	  AND vm.voucher_date <=@to_date
	  AND u.CompanyId=@company_id
	  AND (@branch_id=0 or u.user_branch_id=@branch_id)
	  AND sim.id!=0
	ORDER BY vm.voucher_date DESC;

END
GO
PRINT N'Creating Procedure [dbo].[SP_GetUserById]...';


GO

CREATE PROCEDURE [dbo].[SP_GetUserById]
    @user_id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT [user_id],
           [user_name],
           [user_email],
           [user_mobile],
           [user_branch_id]
    FROM [dbo].[Tbl_User]
    WHERE [user_id] = @user_id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetUserCredentials]...';


GO

CREATE PROCEDURE SP_GetUserCredentials
	@user_id INT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT TOP (1) credential_form_ids
	FROM Tbl_User_cradential
	WHERE user_id = @user_id
	ORDER BY id DESC;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetUserPermissionDetails]...';


GO
CREATE  PROCEDURE [dbo].[SP_GetUserPermissionDetails]
    @user_id INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ids NVARCHAR(MAX) =
        ISNULL((SELECT TOP (1) credential_form_ids
                FROM Tbl_User_cradential
                WHERE user_id = @user_id
                ORDER BY id DESC), '');

    SELECT
        f.function_name,
        CAST(CASE WHEN EXISTS (SELECT 1
                               FROM STRING_SPLIT(@ids, ',') AS s
                               WHERE TRY_CAST(LTRIM(RTRIM(s.value)) AS INT) = f.id)
                  THEN 1 ELSE 0 END AS BIT) AS [checked]
    FROM Tbl_Credential_form AS f
    ORDER BY f.id;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_GetVoucherMasterDetails]...';


GO

CREATE PROCEDURE [dbo].[SP_GetVoucherMasterDetails]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        vm.id,
        vm.invoice_number   AS InvoiceNumber,
        vm.voucher_type_id  AS VoucherTypeId,
        vm.voucher_date     AS VoucherDate,
        vm.ledger_id        AS LedgerId,
        vm.total_amount as TotalAmount,
        vm.total_qty as TotalQty
    FROM [dbo].[Tbl_Voucher_master] vm
    JOIN [dbo].[Tbl_Voucher_type] vt
        ON vt.id = vm.voucher_type_id
    JOIN [dbo].[Tbl_Ledger] l
        ON l.id = vm.ledger_id
    WHERE vm.id = @Id
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetVoucherTypeById]...';


GO
CREATE PROCEDURE [dbo].[SP_GetVoucherTypeById]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

   SELECT [id], [name], [code], [voucher_type_master_id], [is_active],
           [voucher_account_ledger_id]
    FROM [dbo].[Tbl_Voucher_type]
    WHERE [id] = @Id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_GetVoucherTypeLedgersById]...';


GO
CREATE PROCEDURE [dbo].[SP_GetVoucherTypeLedgersById]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

   SELECT 
           [voucher_account_ledger_id], [round_Off_ledger_id]
    FROM [dbo].[Tbl_Voucher_type]
    WHERE [id] = @Id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_InsertAccountGroup]...';


GO

CREATE PROCEDURE [dbo].[SP_InsertAccountGroup]
    @Name NVARCHAR(100),
    @Code NVARCHAR(50),
    @AccountNatureId INT,
    @UserId INT,
    @AccountGroupMasterId INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[Tbl_Account_group]
        ([name], [code], [account_nature_id], [created_date], [user_id],[account_group_master_id])
    VALUES
        (@Name, @Code, @AccountNatureId, GETDATE(), @UserId,@AccountGroupMasterId);
        SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewId;
END
GO
PRINT N'Creating Procedure [dbo].[SP_InsertAccountLedgerPosting]...';


GO
CREATE PROCEDURE dbo.SP_InsertAccountLedgerPosting
    @voucher_master_id BIGINT        = 0,
    @ledger_id         INT           = 0,
    @voucher_type_id   INT           = 0,
    @credit            DECIMAL(18,2) = 0,
    @debit             DECIMAL(18,2) = 0,
    @user_id           INT           = 0,
    @branch_id         INT           = 0,
    @Delete_Status     INT           = 0
AS
BEGIN
    SET NOCOUNT ON;

        INSERT INTO Tbl_Account_ledger_posting
        (
            voucher_master_id,
            ledger_id,
            voucher_type_id,
            credit,
            debit,
            user_id,
            branch_id,
            row_date,
            Delete_Status
        )
        VALUES
        (
            @voucher_master_id,
            @ledger_id,
            @voucher_type_id,
            @credit,
            @debit,
            @user_id,
            @branch_id,
            GETDATE(),
            @Delete_Status
        );

        SELECT CAST(SCOPE_IDENTITY() AS BIGINT) AS id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_InsertBranch]...';


GO

CREATE PROCEDURE [dbo].[SP_InsertBranch]
    @name         VARCHAR(50)    = NULL,
    @code         VARCHAR(20)    = NULL,
    @address      NVARCHAR(MAX)  = NULL,
    @gst_number   NVARCHAR(50)   = NULL,
    @email        NVARCHAR(MAX)  = NULL,
    @user_id      INT            = NULL
    AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Branch] WHERE [name] = @name)
    BEGIN
        SELECT -1;
        RETURN;
    END
     IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Branch] WHERE [code] = @code)
    BEGIN
        SELECT -2;
        RETURN;
    END

        INSERT INTO dbo.Tbl_Branch
            (name, code, address, gst_number, email, user_id, created_date)
        VALUES
            (@name, @code, @address, @gst_number, @email, @user_id, GETDATE());

        SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO
PRINT N'Creating Procedure [dbo].[SP_InsertPayment]...';


GO

CREATE   PROCEDURE [dbo].[SP_InsertPayment]
	@invoice_number VARCHAR(50),
	@payment_mode VARCHAR(20),
	@payment_date DATETIME,
	@from_ledger_id BIGINT,
	@to_ledger_id BIGINT,
	@amount DECIMAL(18,2),
	@description NVARCHAR(500),
	@user_id INT,
	@branch_id INT
AS
BEGIN
	SET NOCOUNT ON;
	INSERT INTO [dbo].[Tbl_Payment]
	(
		[payment_mode], [payment_date], [from_ledger_id], [to_ledger_id], [amount],
		[description], [invoice_number], [user_id], [branch_id]
	)
	VALUES
	(
		@payment_mode, GetDate(), @from_ledger_id, @to_ledger_id, @amount,
		@description, @invoice_number, @user_id, @branch_id
	);
	SELECT CONVERT(BIGINT, SCOPE_IDENTITY());
END;
GO
PRINT N'Creating Procedure [dbo].[SP_InsertPurchaseInvoiceDetails]...';


GO
CREATE PROCEDURE [dbo].[SP_InsertPurchaseInvoiceDetails]
    @purchaseinvoicemasterid BIGINT        = 0,
    @stockitemid              INT           = 0,
    @colorid                   INT           = 0,
    @rate                       DECIMAL(18,2) = 0,
    @amount					   DECIMAL(18,2) = 0,
    @userid                    INT           = 0,
	@qty					   DECIMAL(18,2) =0,
	@boxnumber				   varchar(100)=''
AS
BEGIN
    SET NOCOUNT ON;
        INSERT INTO dbo.Tbl_Purchase_invoice_details
        (
            purchase_invoice_master_id,
            stock_item_id,
            color_id,
            rate,
            amount,
            qty,
			box_number,
            user_id,
            row_date
        )
        VALUES
        (
            @purchaseinvoicemasterid,
            @stockitemid,
            @colorid,
            @rate,
            @amount,
            @qty,
			@boxnumber,
            @userid,
            GETDATE()
        );

        SELECT CAST(SCOPE_IDENTITY() AS BIGINT) AS id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_InsertPurchaseInvoiceMaster]...';


GO
CREATE PROCEDURE dbo.[SP_InsertPurchaseInvoiceMaster]
    @voucher_master_id BIGINT   = 0,
    @ledger_id         BIGINT   = 0,
    @user_id           INT      = 0,
    @branch_id         INT      = 0
AS
BEGIN
    SET NOCOUNT ON;
        INSERT INTO Tbl_Purchase_invoice_master
        (
            voucher_master_id,
            ledger_id,
            user_id,
            branch_id,
            row_date
        )
        VALUES
        (
            @voucher_master_id,
            @ledger_id,
            @user_id,
            @branch_id,
            GETDATE()
        );

        SELECT CAST(SCOPE_IDENTITY() AS BIGINT) AS id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_InsertPurchaseReturnDetails]...';


GO

CREATE  PROCEDURE [dbo].[SP_InsertPurchaseReturnDetails]
	@purchase_return_master_id BIGINT,
	@stock_item_id INT,
	@color_id INT,
	@rate DECIMAL(18,2),
	@amount DECIMAL(18,2),
	@qty DECIMAL(18,2),
	@boxnumber varchar(100)='',
	@user_id INT,
	@row_date DATETIME
AS
BEGIN
	SET NOCOUNT ON;
	INSERT INTO [dbo].[Tbl_Purchase_return_details]
		([purchase_return_master_id], [stock_item_id], [color_id],
		 [rate],[amount], [qty],box_number, [user_id], [row_date])
	VALUES
		(@purchase_return_master_id, @stock_item_id, @color_id,
		 @rate, @amount, @qty,@boxnumber, @user_id, @row_date);
	SELECT CONVERT(BIGINT, SCOPE_IDENTITY());
END;
GO
PRINT N'Creating Procedure [dbo].[SP_InsertPurchaseReturnMaster]...';


GO

CREATE   PROCEDURE [dbo].[SP_InsertPurchaseReturnMaster]
	@voucher_master_id BIGINT,
	@ledger_id BIGINT,
	@user_id INT,
	@branch_id INT,
	@row_date DATETIME
AS
BEGIN
	SET NOCOUNT ON;
	INSERT INTO [dbo].[Tbl_Purchase_return_master]
		([voucher_master_id], [ledger_id], [user_id], [branch_id], [row_date])
	VALUES
		(@voucher_master_id, @ledger_id, @user_id, @branch_id, @row_date);
	SELECT CONVERT(BIGINT, SCOPE_IDENTITY());
END;
GO
PRINT N'Creating Procedure [dbo].[SP_InsertReciept]...';


GO

CREATE   PROCEDURE [dbo].[SP_InsertReciept]
	@invoice_number VARCHAR(50),
	@reciept_mode VARCHAR(100),
	@reciept_date DATETIME,
	@from_ledger_id BIGINT,
	@to_ledger_id BIGINT,
	@amount DECIMAL(18,2),
	@description NVARCHAR(MAX),
	@user_id INT,
	@branch_id INT
AS
BEGIN
	SET NOCOUNT ON;
	INSERT INTO [dbo].[Tbl_Reciept]
	(
		[Reciept_mode], [Reciept_date], [from_ledger_id], [to_ledger_id], [amount],
		[description], [invoice_number], [user_id], [branch_id]
	)
	VALUES
	(
		@reciept_mode, GETDATE(), @from_ledger_id, @to_ledger_id, @amount,
		@description, @invoice_number, @user_id, @branch_id
	);
	SELECT CONVERT(BIGINT, SCOPE_IDENTITY());
END;
GO
PRINT N'Creating Procedure [dbo].[SP_InsertSalesInvoiceDetails]...';


GO
/* Create sales invoice details */
CREATE PROCEDURE [dbo].[SP_InsertSalesInvoiceDetails]
    @sales_invoice_master_id BIGINT,
    @stock_item_id INT,
    @color_id INT,
    @rate DECIMAL(18, 2),
    @amount DECIMAL(18, 2),
    @qty DECIMAL(18, 2),
	@boxnumber varchar(100)='',
    @user_id INT,
    @row_date DATETIME
AS
BEGIN
    SET NOCOUNT ON;


    INSERT INTO [dbo].[Tbl_Sales_invoice_details]
    (
        [sales_invoice_master_id],
        [stock_item_id],
        [color_id],
        [rate],
        [amount],
        qty,
		box_number,
        [user_id],
        [row_date]
    )
    VALUES
    (
        @sales_invoice_master_id,
        @stock_item_id,
        @color_id,
        @rate,
        @amount,
        @qty,
		@boxnumber,
        @user_id,
        @row_date
    );


    SELECT CONVERT(BIGINT, SCOPE_IDENTITY()) AS SalesInvoiceDetailsId;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_InsertSalesInvoiceMaster]...';


GO


/* Create sales invoice master */
CREATE PROCEDURE [dbo].[SP_InsertSalesInvoiceMaster]
    @voucher_master_id BIGINT,
    @ledger_id BIGINT,
    @user_id INT,
    @branch_id INT,
    @row_date DATETIME
AS
BEGIN
    SET NOCOUNT ON;


    INSERT INTO [dbo].[Tbl_Sales_invoice_master]
    (
        [voucher_master_id],
        [ledger_id],
        [user_id],
        [branch_id],
        [row_date]
    )
    VALUES
    (
        @voucher_master_id,
        @ledger_id,
        @user_id,
        @branch_id,
        @row_date
    );


    SELECT CONVERT(BIGINT, SCOPE_IDENTITY()) AS SalesInvoiceMasterId;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_InsertSalesReturnDetails]...';


GO
CREATE   PROCEDURE [dbo].[SP_InsertSalesReturnDetails]
	@sales_return_master_id BIGINT,
	@stock_item_id INT,
	@color_id INT,
	@rate DECIMAL(18, 2),
	@amount DECIMAL(18, 2),
	@qty DECIMAL(18, 2),
	@boxnumber varchar(100)='',
	@user_id INT
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO [dbo].[Tbl_Sales_return_details]
		([sales_return_master_id], [stock_item_id], [color_id],
		 [rate],[amount], [qty],box_number, [user_id], [row_date])
	VALUES
		(@sales_return_master_id, @stock_item_id, @color_id,
		 @rate, @amount,@qty,@boxnumber, @user_id, getdate());

	SELECT CONVERT(BIGINT, SCOPE_IDENTITY());
END;
GO
PRINT N'Creating Procedure [dbo].[SP_InsertSalesReturnMaster]...';


GO

CREATE   PROCEDURE [dbo].[SP_InsertSalesReturnMaster]
	@voucher_master_id BIGINT,
	@ledger_id BIGINT,
	@user_id INT,
	@branch_id INT,
	@row_date DATETIME
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO [dbo].[Tbl_Sales_return_master]
		([voucher_master_id], [ledger_id], [user_id], [branch_id], [row_date])
	VALUES
		(@voucher_master_id, @ledger_id, @user_id, @branch_id, @row_date);

	SELECT CONVERT(BIGINT, SCOPE_IDENTITY());
END;
GO
PRINT N'Creating Procedure [dbo].[SP_InsertVoucherMaster]...';


GO
CREATE PROCEDURE [dbo].[SP_InsertVoucherMaster]
    @invoicenumber             VARCHAR(50)    = '',
    @vouchertypeid             INT            = 0,
    @ledgerid                  INT            = 0,
    @totalamount               DECIMAL(18,2)  = 0,
    @totalqty                  DECIMAL(18,2)  = 0,
    @voucherdate               DATETIME       = NULL,
    @userid                    INT            = 0,
    @branchid                  INT            = 0
AS
BEGIN
    SET NOCOUNT ON;
        INSERT INTO Tbl_Voucher_master
        (
            invoice_number,
            voucher_type_id,
            ledger_id,
            total_amount,
			total_qty,
            voucher_date,
            user_id,
            branch_id,
            rowdate
        )
        VALUES
        (
            @invoicenumber,
            @vouchertypeid,
            @ledgerid,
            @totalamount,
            @totalqty,
            @voucherdate,
            @userid,
            @branchid,
            GETDATE()
        ); 
        SELECT CAST(SCOPE_IDENTITY() AS bigint);

END
GO
PRINT N'Creating Procedure [dbo].[SP_InsertVoucherType]...';


GO

CREATE   PROCEDURE [dbo].[SP_InsertVoucherType]
    @Name                        NVARCHAR(100),
    @Code                        NVARCHAR(50),
    @VoucherTypeMasterId         INT,
    @IsActive                    BIT,
    @VoucherAccountLedgerId      INT,
    @RoundOffLedgerId            INT,
    @UserId                      INT
AS
BEGIN

    IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Voucher_type] WHERE [name] = @Name)
    BEGIN
        SELECT -1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Voucher_type] WHERE [code] = @Code)
    BEGIN
        SELECT -2;
        RETURN;
    END
    INSERT INTO [dbo].[Tbl_Voucher_type]
    (
        [name],
        [code],
        [voucher_type_master_id],
        [is_active],
        [voucher_account_ledger_id],
        [round_Off_ledger_id],
        [user_id],
        [created_date],
        [row_date]
    )
    VALUES
    (
        @Name,
        @Code,
        @VoucherTypeMasterId,
        @IsActive,
        @VoucherAccountLedgerId,
        @RoundOffLedgerId,
        @UserId,
        GETDATE(),
        GETDATE()
    );
    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO
PRINT N'Creating Procedure [dbo].[SP_IsCurrentUserSession]...';


GO

CREATE   PROCEDURE dbo.SP_IsCurrentUserSession @UserId INT, @TokenNumber NVARCHAR(64)
AS
BEGIN
	SET NOCOUNT ON;
	SELECT CASE WHEN EXISTS
		(SELECT 1 FROM dbo.Tbl_User WHERE user_id = @UserId AND TokenNumber = @TokenNumber)
		THEN 1 ELSE 0 END;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_ItemGroup_Create]...';


GO
CREATE PROCEDURE [dbo].[SP_ItemGroup_Create]
    @Name NVARCHAR(100),
    @Code NVARCHAR(50),
    @CreatedDate DATETIME,
    @UserId INT
AS
BEGIN
    INSERT INTO Tbl_Item_group
    (
        name,
        code,
        created_date,
        user_id
    )
    VALUES
    (
        @Name,
        @Code,
        @CreatedDate,
        @UserId
    );

    SELECT SCOPE_IDENTITY();
END
GO
PRINT N'Creating Procedure [dbo].[SP_ItemGroup_Delete]...';


GO
CREATE PROCEDURE [dbo].[SP_ItemGroup_Delete]
    @Id INT
AS
BEGIN
    DELETE FROM Tbl_Item_group
    WHERE Id = @Id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_ItemGroup_Update]...';


GO
CREATE PROCEDURE [dbo].[SP_ItemGroup_Update]
    @Id INT,
    @Name NVARCHAR(100),
    @Code NVARCHAR(50),
    @UserId INT
AS
BEGIN
    UPDATE ItemGroup
    SET
        Name = @Name,
        Code = @Code,
        UserId = @UserId,
        RowDate = getdate()
    WHERE Id = @Id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_Notifications_GetLastWeekTopSellingItem]...';


GO

CREATE   PROCEDURE dbo.SP_Notifications_GetLastWeekTopSellingItem
	@CompanyId INT,
	@BranchId INT,
	@WeekStart DATETIME2(0),
	@WeekEnd DATETIME2(0)
AS
BEGIN
	SET NOCOUNT ON;

	IF @WeekEnd <= @WeekStart OR NOT EXISTS
	(
		SELECT 1 FROM dbo.Tbl_Branch WHERE id = @BranchId AND CompanyId = @CompanyId
	)
		RETURN;

	SELECT TOP (1)
		item.id AS StockItemId,
		item.stock_item_name AS ItemName,
		COUNT(*) AS QuantitySold
	FROM dbo.Tbl_Sales_invoice_details detail
	INNER JOIN dbo.Tbl_Sales_invoice_master invoice
		ON invoice.id = detail.sales_invoice_master_id
	INNER JOIN dbo.Tbl_Voucher_master voucher
		ON voucher.id = invoice.voucher_master_id
	INNER JOIN dbo.Tbl_Branch branch
		ON branch.id = invoice.branch_id
		AND branch.CompanyId = @CompanyId
	INNER JOIN dbo.Tbl_Stock_item item
		ON item.id = detail.stock_item_id
	WHERE invoice.branch_id = @BranchId
	  AND voucher.voucher_date >= @WeekStart
	  AND voucher.voucher_date < @WeekEnd
	  AND ISNULL(detail.DeleteStatus, 0) = 0
	GROUP BY item.id, item.stock_item_name
	ORDER BY COUNT(*) DESC, item.stock_item_name ASC;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_PurchaseInvoiceDetailsDelete]...';


GO

CREATE PROCEDURE [dbo].[SP_PurchaseInvoiceDetailsDelete]
    @Id BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[Tbl_Purchase_invoice_details]
    SET DeleteStatus = 1
    WHERE id = @Id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_PurchaseInvoiceDetailsGetIdsByMasterId]...';


GO

CREATE PROCEDURE [dbo].[SP_PurchaseInvoiceDetailsGetIdsByMasterId]
    @masterId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id
    FROM [dbo].[Tbl_Purchase_invoice_details]
    WHERE purchase_invoice_master_id = @masterId and ISNULL(DeleteStatus,0)=0;
END
GO
PRINT N'Creating Procedure [dbo].[SP_PurchaseReturnDetailsDelete]...';


GO

CREATE PROCEDURE [dbo].[SP_PurchaseReturnDetailsDelete]
    @Id BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[Tbl_Purchase_return_details]
    SET DeleteStatus = 1
    WHERE id = @Id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_PurchaseReturnDetailsGetIdsByMasterId]...';


GO

CREATE PROCEDURE [dbo].[SP_PurchaseReturnDetailsGetIdsByMasterId]
    @masterId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id
    FROM [dbo].[Tbl_Purchase_return_details]
    WHERE purchase_return_master_id = @masterId and ISNULL(DeleteStatus,0)=0;;
END
GO
PRINT N'Creating Procedure [dbo].[SP_ReleaseUserSession]...';


GO

CREATE   PROCEDURE dbo.SP_ReleaseUserSession @UserId INT, @TokenNumber NVARCHAR(64)
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE dbo.Tbl_User SET TokenNumber = NULL
	WHERE user_id = @UserId AND TokenNumber = @TokenNumber;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_CreateBranch]...';


GO

CREATE   PROCEDURE dbo.SP_Saas_CreateBranch
	@CompanyId INT, @UserId INT, @Name NVARCHAR(100), @Code NVARCHAR(30), @Address NVARCHAR(500)
AS
BEGIN
	SET NOCOUNT ON;
	IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Company WHERE Id = @CompanyId) SELECT 0;
	ELSE IF EXISTS (SELECT 1 FROM dbo.Tbl_Branch WHERE CompanyId = @CompanyId AND (name = @Name OR code = @Code)) SELECT -1;
	ELSE
	BEGIN
		INSERT dbo.Tbl_Branch (name, code, address, gst_number, email, user_id, CompanyId)
		VALUES (@Name, @Code, @Address, N'', N'', @UserId, @CompanyId);
		SELECT CONVERT(INT, SCOPE_IDENTITY());
	END;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_CreateCompany]...';


GO
CREATE   PROCEDURE dbo.SP_Saas_CreateCompany
	@CompanyName NVARCHAR(200), @Address NVARCHAR(500), @LogoPath NVARCHAR(500),
	@GstNumber NVARCHAR(50), @Pincode NVARCHAR(20), @MobileNumber NVARCHAR(30),
	@Mail NVARCHAR(254), @DbName NVARCHAR(128)
AS
BEGIN
	SET NOCOUNT ON;
	IF EXISTS (SELECT 1 FROM dbo.Tbl_Company WHERE DbName = @DbName)
	BEGIN SELECT -1; RETURN; END;
	INSERT dbo.Tbl_Company (CompanyName, Address, Logopath, GstNumber, Pincode, MobileNumber, Mail, DbName)
	VALUES (@CompanyName, @Address, @LogoPath, @GstNumber, @Pincode, @MobileNumber, @Mail, @DbName);
	SELECT CONVERT(INT, SCOPE_IDENTITY());
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_GetAdminById]...';


GO

CREATE   PROCEDURE dbo.SP_Saas_GetAdminById @UserId INT
AS
BEGIN
	SET NOCOUNT ON;
	SELECT user_id AS UserId, user_name AS Username, user_email AS Email,
		   user_address AS Address, user_pincode AS Pincode, user_mobile AS Mobile
	FROM dbo.Tbl_User
	WHERE user_id = @UserId AND IsAdmin = 1 AND IsSuperAdmin = 0;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_GetAdmins]...';


GO

CREATE   PROCEDURE dbo.SP_Saas_GetAdmins
AS
BEGIN
	SET NOCOUNT ON;
	SELECT u.user_id AS UserId, u.user_name AS Username, u.user_email AS Email,
		   c.Id AS CompanyId, c.CompanyName
	FROM dbo.Tbl_User u
	INNER JOIN dbo.Tbl_Company c ON c.Id = u.CompanyId
	WHERE u.IsAdmin = 1 AND u.IsSuperAdmin = 0
	ORDER BY c.CompanyName, u.user_name;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_GetBranches]...';


GO

CREATE   PROCEDURE dbo.SP_Saas_GetBranches @CompanyId INT
AS
BEGIN
	SET NOCOUNT ON;
	SELECT id AS Id, name AS Name, code AS Code, address AS Address
	FROM dbo.Tbl_Branch
	WHERE CompanyId = @CompanyId AND code <> CONCAT(N'MAIN-', @CompanyId)
	ORDER BY name;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_GetCompanies]...';


GO

CREATE   PROCEDURE dbo.SP_Saas_GetCompanies
AS
BEGIN
	SET NOCOUNT ON;
	SELECT c.Id, c.CompanyName, c.Address, c.Logopath, c.GstNumber, c.Pincode,
		   c.MobileNumber, c.Mail, c.DbName
	FROM dbo.Tbl_Company c
	ORDER BY c.CompanyName;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_GetCompanyById]...';


GO



CREATE   PROCEDURE dbo.SP_Saas_GetCompanyById @CompanyId INT
AS
BEGIN
	SET NOCOUNT ON;
	SELECT Id, CompanyName, Address, Logopath, GstNumber, Pincode, MobileNumber, Mail, DbName
	FROM dbo.Tbl_Company WHERE Id = @CompanyId;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_GetSalesInvoicePrint]...';


GO
CREATE   PROCEDURE [dbo].[SP_Saas_GetSalesInvoicePrint]
	@CompanyId INT, @InvoiceId BIGINT
AS
BEGIN
	SET NOCOUNT ON;
	SELECT c.CompanyName, isnull(c.Logopath,'') AS LogoPath,
		   b.address AS BranchAddress, ISNULL(l.name, N'') AS CustomerName,
		   ISNULL(l.Address, N'') AS CustomerAddress, vm.invoice_number AS InvoiceNumber,
		   vm.voucher_date AS InvoiceDate,
		   vm.total_amount,vm.total_qty,
		   si.stock_item_name AS Description,co.name AS Details,
		   sid.rate,
		   sid.amount
	FROM dbo.Tbl_Sales_invoice_master sim
	INNER JOIN dbo.Tbl_Voucher_master vm ON vm.id = sim.voucher_master_id
	INNER JOIN dbo.Tbl_Branch b ON b.id = sim.branch_id AND b.CompanyId = @CompanyId
	INNER JOIN dbo.Tbl_Company c ON c.Id = b.CompanyId
	Inner JOIN dbo.Tbl_Ledger l ON l.id = sim.ledger_id
	INNER JOIN dbo.Tbl_Sales_invoice_details sid ON sid.sales_invoice_master_id = sim.id AND ISNULL(sid.DeleteStatus, 0) = 0
	INNER JOIN dbo.Tbl_Stock_item si ON si.id = sid.stock_item_id
	INNER JOIN dbo.Tbl_Color co ON co.id = sid.color_id
	WHERE sim.id = @InvoiceId
	ORDER BY sid.id;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_GetTenantUser]...';


GO

CREATE   PROCEDURE dbo.SP_Saas_GetTenantUser @CompanyId INT, @UserId INT
AS
BEGIN
	SET NOCOUNT ON;
	SELECT user_id AS UserId, user_name AS Username, user_email AS Email,
		   user_address AS Address, user_pincode AS Pincode, user_mobile AS Mobile,
		   user_alt_mobile AS AlternateMobile, user_aadhar_number AS Adhar,
		   user_branch_id AS BranchId
	FROM dbo.Tbl_User
	WHERE user_id = @UserId AND CompanyId = @CompanyId AND IsAdmin = 0 AND IsSuperAdmin = 0;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_GetUserById]...';


GO

CREATE   PROCEDURE dbo.SP_Saas_GetUserById @UserId INT
AS
BEGIN
	SET NOCOUNT ON;
	SELECT user_id, user_name, user_email, user_mobile, user_branch_id,
		   CompanyId, IsAdmin, IsSuperAdmin
	FROM dbo.Tbl_User WHERE user_id = @UserId;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_GetUsers]...';


GO

CREATE   PROCEDURE dbo.SP_Saas_GetUsers @CompanyId INT
AS
BEGIN
	SET NOCOUNT ON;
	SELECT u.user_id AS UserId, u.user_name AS Username, u.user_email AS Email,
		   b.name AS BranchName, u.IsAdmin
	FROM dbo.Tbl_User u
	LEFT JOIN dbo.Tbl_Branch b ON b.id = u.user_branch_id
	WHERE u.CompanyId = @CompanyId AND u.IsSuperAdmin = 0
	ORDER BY u.IsAdmin DESC, u.user_name;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_UpdateAdmin]...';


GO

CREATE   PROCEDURE dbo.SP_Saas_UpdateAdmin
	@UserId INT, @Username NVARCHAR(100), @PasswordHash NVARCHAR(255),
	@Email NVARCHAR(254), @Address NVARCHAR(500), @Pincode NVARCHAR(20), @Mobile NVARCHAR(30)
AS
BEGIN
	SET NOCOUNT ON;
	IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_id = @UserId AND IsAdmin = 1 AND IsSuperAdmin = 0) SELECT 0;
	ELSE IF EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_name = @Username AND user_id <> @UserId) SELECT -1;
	ELSE IF EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_email = @Email AND user_id <> @UserId) SELECT -2;
	ELSE IF EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_mobile = @Mobile AND user_id <> @UserId) SELECT -3;
	ELSE
	BEGIN
		UPDATE dbo.Tbl_User
		SET user_name = @Username,
			user_password = COALESCE(@PasswordHash, user_password),
			user_email = @Email, user_address = @Address, user_pincode = @Pincode, user_mobile = @Mobile
		WHERE user_id = @UserId AND IsAdmin = 1 AND IsSuperAdmin = 0;
		SELECT @@ROWCOUNT;
	END;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_UpdateBranch]...';


GO

CREATE   PROCEDURE dbo.SP_Saas_UpdateBranch
	@CompanyId INT, @BranchId INT, @Name NVARCHAR(100), @Code NVARCHAR(30), @Address NVARCHAR(500)
AS
BEGIN
	SET NOCOUNT ON;
	IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Branch WHERE id = @BranchId AND CompanyId = @CompanyId AND code <> CONCAT(N'MAIN-', @CompanyId)) SELECT 0;
	ELSE IF EXISTS (SELECT 1 FROM dbo.Tbl_Branch WHERE CompanyId = @CompanyId AND id <> @BranchId AND (name = @Name OR code = @Code)) SELECT -1;
	ELSE
	BEGIN
		UPDATE dbo.Tbl_Branch SET name = @Name, code = @Code, address = @Address
		WHERE id = @BranchId AND CompanyId = @CompanyId;
		SELECT @@ROWCOUNT;
	END;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_UpdateCompany]...';


GO
CREATE   PROCEDURE dbo.SP_Saas_UpdateCompany
	@Id INT, @CompanyName NVARCHAR(200), @Address NVARCHAR(500), @LogoPath NVARCHAR(500),
	@GstNumber NVARCHAR(50), @Pincode NVARCHAR(20), @MobileNumber NVARCHAR(30),
	@Mail NVARCHAR(254), @DbName NVARCHAR(128)
AS
BEGIN
	SET NOCOUNT ON;
	IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Company WHERE Id = @Id) SELECT 0;
	ELSE IF EXISTS (SELECT 1 FROM dbo.Tbl_Company WHERE DbName = @DbName AND Id <> @Id) SELECT -1;
	ELSE
	BEGIN
		UPDATE dbo.Tbl_Company
		SET CompanyName = @CompanyName, Address = @Address, Logopath = @LogoPath,
			GstNumber = @GstNumber, Pincode = @Pincode, MobileNumber = @MobileNumber,
			Mail = @Mail, DbName = @DbName
		WHERE Id = @Id;
		SELECT @@ROWCOUNT;
	END;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_UpdateTenantUser]...';


GO

CREATE   PROCEDURE dbo.SP_Saas_UpdateTenantUser
	@CompanyId INT, @UserId INT, @BranchId INT, @Username NVARCHAR(100), @PasswordHash NVARCHAR(255),
	@Email NVARCHAR(254), @Address NVARCHAR(500), @Pincode NVARCHAR(20), @Mobile NVARCHAR(30),
	@AlternateMobile NVARCHAR(30), @Adhar NVARCHAR(30)
AS
BEGIN
	SET NOCOUNT ON;
	IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_id = @UserId AND CompanyId = @CompanyId AND IsAdmin = 0 AND IsSuperAdmin = 0) SELECT 0;
	ELSE IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Branch WHERE id = @BranchId AND CompanyId = @CompanyId) SELECT 0;
	ELSE IF EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_name = @Username AND user_id <> @UserId) SELECT -1;
	ELSE IF EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_email = @Email AND user_id <> @UserId) SELECT -2;
	ELSE IF EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_mobile = @Mobile AND user_id <> @UserId) SELECT -3;
	ELSE
	BEGIN
		UPDATE dbo.Tbl_User
		SET user_name = @Username, user_password = COALESCE(@PasswordHash, user_password),
			user_email = @Email, user_address = @Address, user_pincode = @Pincode,
			user_mobile = @Mobile, user_alt_mobile = @AlternateMobile,
			user_aadhar_number = @Adhar, user_branch_id = @BranchId
		WHERE user_id = @UserId AND CompanyId = @CompanyId AND IsAdmin = 0 AND IsSuperAdmin = 0;
		SELECT @@ROWCOUNT;
	END;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_SalesInvoiceDetailsDelete]...';


GO

CREATE PROCEDURE [dbo].[SP_SalesInvoiceDetailsDelete]
    @Id BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[Tbl_Sales_invoice_details]
    SET DeleteStatus = 1
    WHERE id = @Id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_SalesInvoiceDetailsGetIdsByMasterId]...';


GO

CREATE PROCEDURE [dbo].[SP_SalesInvoiceDetailsGetIdsByMasterId]
    @masterId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id
    FROM [dbo].[Tbl_Sales_invoice_details]
    WHERE sales_invoice_master_id = @masterId and ISNULL(DeleteStatus,0)=0;;
END
GO
PRINT N'Creating Procedure [dbo].[SP_SalesReturnDetailsDelete]...';


GO

CREATE PROCEDURE [dbo].[SP_SalesReturnDetailsDelete]
    @Id BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[Tbl_Sales_return_details]
    SET DeleteStatus = 1
    WHERE id = @Id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_SalesReturnDetailsGetIdsByMasterId]...';


GO
CREATE PROCEDURE [dbo].[SP_SalesReturnDetailsGetIdsByMasterId]
    @masterId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id
    FROM [dbo].[Tbl_Sales_return_details]
    WHERE sales_return_master_id = @MasterId and ISNULL(DeleteStatus,0)=0;;
END
GO
PRINT N'Creating Procedure [dbo].[SP_SaveUserCredentials]...';


GO

CREATE PROCEDURE [dbo].[SP_SaveUserCredentials]
	@user_id INT,
	@credential_form_ids NVARCHAR(MAX)
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @Success BIT = 0;

		IF EXISTS (SELECT 1 FROM Tbl_User_cradential WHERE user_id = @user_id)
		BEGIN
			UPDATE Tbl_User_cradential
			SET credential_form_ids = ISNULL(@credential_form_ids, '')
			WHERE user_id = @user_id;
		END
		ELSE
		BEGIN
			INSERT INTO Tbl_User_cradential (user_id, credential_form_ids)
			VALUES (@user_id, ISNULL(@credential_form_ids, ''));
		END;

		IF @@ROWCOUNT > 0
			SET @Success = 1;
	SELECT @Success AS IsSuccess;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_SaveUserTheme]...';


GO
CREATE   PROCEDURE dbo.SP_SaveUserTheme
	@UserId INT,
	@ModeType TINYINT
AS
BEGIN
	SET NOCOUNT ON;
		UPDATE dbo.Tbl_Settings
		SET ModeType = @ModeType,
			ModifiedDate = GETDATE()
		WHERE UserId = @UserId;

		IF @@ROWCOUNT = 0
		BEGIN
			INSERT INTO dbo.Tbl_Settings (UserId, ModeType)
			VALUES (@UserId, @ModeType);
		END;

		SELECT CAST(1 AS INT);
END;
GO
PRINT N'Creating Procedure [dbo].[SP_StockItem_Create]...';


GO
CREATE   PROCEDURE [dbo].[SP_StockItem_Create]
	@Name NVARCHAR(50), @Code NVARCHAR(10), @ItemGroupId INT,
	@UserId INT, @CreatedDate DATETIME, @IsActive BIT
AS
BEGIN
	SET NOCOUNT ON;
	INSERT INTO [dbo].[Tbl_Stock_item]
		([stock_item_name], [stock_item_code], [item_group_id], [created_date], [user_id], [is_active])
	VALUES
		(@Name, @Code, @ItemGroupId, @CreatedDate, @UserId, @IsActive);
	SELECT CONVERT(INT, SCOPE_IDENTITY());
END;
GO
PRINT N'Creating Procedure [dbo].[SP_StockItem_GetAll]...';


GO
CREATE PROCEDURE [dbo].[SP_StockItem_GetAll]
@BranchId int=0,
@CompanyId int=0
AS
BEGIN
    SELECT
         [id]
      ,[stock_item_name] as name
      ,[stock_item_code]
      ,[created_date]
      ,[is_active]
    FROM Tbl_Stock_item as si
    JOIN Tbl_User as us
    ON us.user_id=si.user_id
    where id!=0 
    and us.CompanyId=@CompanyId
    and (us.user_branch_id=@BranchId or @BranchId=0)
    ORDER BY Id DESC;
END
GO
PRINT N'Creating Procedure [dbo].[SP_StockItem_GetById]...';


GO
CREATE   PROCEDURE dbo.SP_StockItem_GetById
	@Id INT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		id,
		stock_item_name,
		stock_item_code,
		item_group_id,
		created_date,
		user_id,
		is_active
	FROM dbo.Tbl_Stock_item
	WHERE id = @Id;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_StockItem_Update]...';


GO

CREATE   PROCEDURE dbo.SP_StockItem_Update
	@Id INT,
	@Name NVARCHAR(200),
	@Code NVARCHAR(100),
	@ItemGroupId INT,
	@IsActive BIT
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE dbo.Tbl_Stock_item
	SET stock_item_name = @Name,
		stock_item_code = @Code,
		item_group_id = @ItemGroupId,
		is_active = @IsActive
	WHERE id = @Id;

	SELECT CONVERT(INT, @@ROWCOUNT);
END;
GO
PRINT N'Creating Procedure [dbo].[SP_UpdateAccountGroup]...';


GO

CREATE PROCEDURE [dbo].[SP_UpdateAccountGroup]
    @Id INT,
    @Name NVARCHAR(100),
    @Code NVARCHAR(50),
    @AccountNatureId INT,
    @AccountGroupMasterId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Account_group]
               WHERE [name] = @Name AND [id] <> @Id)
    BEGIN
        SELECT 0 AS Result;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Account_group]
               WHERE [code] = @Code AND [id] <> @Id)
    BEGIN
        SELECT 0 AS Result;
        RETURN;
    END

    UPDATE [dbo].[Tbl_Account_group]
    SET [name] = @Name,
        [code] = @Code,
        [account_nature_id] = @AccountNatureId,
        [account_group_master_id]=@AccountGroupMasterId
    WHERE [id] = @Id;

    IF @@ROWCOUNT = 0
    BEGIN
        SELECT 0 AS Result;
        RETURN;
    END

    SELECT 1 AS Result;
END
GO
PRINT N'Creating Procedure [dbo].[SP_UpdateBranch]...';


GO

CREATE PROCEDURE [dbo].[SP_UpdateBranch]
    @id           INT,
    @name         VARCHAR(50)    = NULL,
    @code         VARCHAR(50)    = NULL,
    @address      NVARCHAR(MAX)  = NULL,
    @gst_number   NVARCHAR(50)   = NULL,
    @email        NVARCHAR(MAX)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

     IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Branch] WHERE [name] = @name and id!=@id)
 BEGIN
     SELECT -1;
     RETURN;
 END
 IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Branch] WHERE [code] = @code and id!=@id)
 BEGIN
     SELECT -1;
     RETURN;
 END

        UPDATE dbo.Tbl_Branch
        SET name       = @name,
            code       = @code,
            address    = @address,
            gst_number = @gst_number,
            email      = @email
        WHERE id = @id;

        SELECT @@ROWCOUNT AS RowsAffected;
END
GO
PRINT N'Creating Procedure [dbo].[SP_UpdateColor]...';


GO

CREATE   PROCEDURE [dbo].[SP_UpdateColor]
	@Id INT, @Name NVARCHAR(20), @Code NVARCHAR(10)
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE [dbo].[Tbl_Color] SET [name] = @Name, [code] = @Code WHERE [id] = @Id;
	SELECT @@ROWCOUNT;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_UpdateDeleteStatusAccountLedgerPosting]...';


GO
CREATE PROCEDURE [dbo].[SP_UpdateDeleteStatusAccountLedgerPosting]
    @Id BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[Tbl_Account_ledger_posting]
    SET [Delete_Status] = 1
    WHERE [voucher_master_id] = @Id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_UpdateDutiesAndTaxes]...';


GO

CREATE PROCEDURE [dbo].[SP_UpdateDutiesAndTaxes]
    @id                INT,
    @name              NVARCHAR(100),
    @code              NVARCHAR(20),
    @output_ledger_id  INT,
    @input_ledger_id   INT,
    @user_id           INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Tbl_Duties_and_taxes WHERE code = @code AND id <> @id)
    BEGIN
        SELECT -1;
        RETURN;
    END

    UPDATE Tbl_Duties_and_taxes
    SET name             = @name,
        code             = @code,
        output_ledger_id = @output_ledger_id,
        input_ledger_id  = @input_ledger_id,
        user_id          = @user_id
    WHERE id = @id;

END
GO
PRINT N'Creating Procedure [dbo].[SP_UpdateLedger]...';


GO

CREATE PROCEDURE [dbo].[SP_UpdateLedger]
    @id               INT,
    @name             NVARCHAR(MAX),
    @code             NVARCHAR(20),
    @account_group_id INT,
    @ledger_kind      NVARCHAR(20),
    @phone            NVARCHAR(20)  = NULL,
    @email            NVARCHAR(MAX) = NULL,
    @Address          NVARCHAR(MAX) = NULL,
    @is_active        BIT
AS
BEGIN
    SET NOCOUNT ON;
        IF NOT EXISTS (SELECT 1 FROM [dbo].[Tbl_Ledger] WHERE [id] = @id)
        BEGIN
            SELECT 0 AS Result;
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Ledger]
                   WHERE [code] = @code AND [id] <> @id)
        BEGIN
            SELECT 0 AS Result;
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Ledger]
                       WHERE [phone] = @phone AND [id] <> @id)
        BEGIN
            SELECT 0 AS Result;
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Ledger]
                       WHERE [email] = @email AND [id] <> @id)
        BEGIN
            SELECT 0 AS Result;
            RETURN;
        END

        UPDATE [dbo].[Tbl_Ledger]
        SET [name]             = @name,
            [code]             = @code,
            [account_group_id] = @account_group_id,
            [ledger_kind]      = @ledger_kind,
            [phone]            = @phone,
            [email]            = @email,
            [Address]          = @Address,
            [is_active]        = @is_active
        WHERE [id] = @id;

        SELECT 1 AS Result;
END
GO
PRINT N'Creating Procedure [dbo].[SP_UpdatePayment]...';


GO

CREATE   PROCEDURE [dbo].[SP_UpdatePayment]
	@id BIGINT,
	@payment_mode VARCHAR(100),
	@payment_date DATETIME,
	@from_ledger_id BIGINT,
	@to_ledger_id BIGINT,
	@amount DECIMAL(18,2),
	@description NVARCHAR(MAX),
	@user_id INT,
	@branch_id INT
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE [dbo].[Tbl_Payment]
	SET [payment_mode] = @payment_mode,
		[payment_date] = @payment_date,
		[from_ledger_id] = @from_ledger_id,
		[to_ledger_id] = @to_ledger_id,
		[amount] = @amount,
		[description] = @description,
		[user_id] = @user_id,
		[branch_id] = @branch_id
	WHERE [id] = @id;
	SELECT CAST(CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END;
GO
PRINT N'Creating Procedure [dbo].[SP_UpdatePurchaseInvoiceDetails]...';


GO
CREATE PROCEDURE [dbo].[SP_UpdatePurchaseInvoiceDetails]
    @id                       BIGINT,
    @stockitemid              INT           = NULL,
    @colorid                  INT           = NULL,
    @rate                     DECIMAL(18,2) = NULL,
    @amount					  DECIMAL(18,2) = NULL,
	@qty					  DECIMAL(18,2) = NULL,
	@boxnumber			      varchar(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
        UPDATE dbo.Tbl_Purchase_invoice_details
        SET 
            stock_item_id              = @stockitemid,
            color_id                   = @colorid,
            rate                       = @rate,
            amount					   = @amount,
            qty						   = @qty,
			box_number                  = @boxnumber
        WHERE id = @id;

        SELECT @@ROWCOUNT AS rows_affected;
END
GO
PRINT N'Creating Procedure [dbo].[SP_UpdatePurchaseInvoiceMaster]...';


GO
CREATE PROCEDURE SP_UpdatePurchaseInvoiceMaster
    @id                BIGINT,
    @ledger_id         BIGINT   = 0
AS
BEGIN
    SET NOCOUNT ON;
        UPDATE dbo.Tbl_Purchase_invoice_master
        SET 
            ledger_id = @ledger_id,
            row_date=GETDATE()
        WHERE id = @id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_UpdatePurchaseReturnDetails]...';


GO
CREATE   PROCEDURE [dbo].[SP_UpdatePurchaseReturnDetails]
	@purchase_return_details_id BIGINT,
	@rate DECIMAL(18,2),
	@amount DECIMAL(18,2),
	@qty DECIMAL(18, 2),
	@boxnumber varchar(100)=''
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE [dbo].[Tbl_Purchase_return_details]
	SET [rate] = @rate, [amount] = @amount, [qty] = @qty,[box_number]=@boxnumber, [row_date] = getdate()
	WHERE [id] = @purchase_return_details_id;
	SELECT CAST(CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END;
GO
PRINT N'Creating Procedure [dbo].[SP_UpdatePurchaseReturnMaster]...';


GO
CREATE   PROCEDURE [dbo].[SP_UpdatePurchaseReturnMaster]
	@purchase_return_master_id BIGINT,
	@voucher_master_id BIGINT,
	@ledger_id BIGINT,
	@total_amount DECIMAL(18,2),
	@total_qty DECIMAL(18,2)
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE [dbo].[Tbl_Purchase_return_master]
	SET [ledger_id] = @ledger_id
	WHERE [id] = @purchase_return_master_id;
	UPDATE [dbo].[Tbl_Voucher_master]
	SET [ledger_id] = @ledger_id,
		[total_amount] = @total_amount, [total_qty] = @total_qty
	WHERE [id] = @voucher_master_id;
	SELECT CAST(CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END;
GO
PRINT N'Creating Procedure [dbo].[SP_UpdateReciept]...';


GO

CREATE   PROCEDURE [dbo].[SP_UpdateReciept]
	@id BIGINT,
	@reciept_mode VARCHAR(100),
	@reciept_date DATETIME,
	@from_ledger_id BIGINT,
	@to_ledger_id BIGINT,
	@amount DECIMAL(18,2),
	@description NVARCHAR(MAX),
	@user_id INT,
	@branch_id INT
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE [dbo].[Tbl_Reciept]
	SET [Reciept_mode] = @reciept_mode,
		[Reciept_date] = @reciept_date,
		[from_ledger_id] = @from_ledger_id,
		[to_ledger_id] = @to_ledger_id,
		[amount] = @amount,
		[description] = @description,
		[user_id] = @user_id,
		[branch_id] = @branch_id
	WHERE [id] = @id;
	SELECT CAST(CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END;
GO
PRINT N'Creating Procedure [dbo].[SP_UpdateSalesInvoiceDetails]...';


GO
CREATE   PROCEDURE [dbo].[SP_UpdateSalesInvoiceDetails]
	@sales_invoice_details_id BIGINT,
	@rate DECIMAL(18,2),
	@amount DECIMAL(18,2),
	@qty DECIMAL(18, 2),
	@boxnumber varchar(100)=''
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE [dbo].[Tbl_Sales_invoice_details]
	SET [rate] = @rate, [amount] = @amount, [qty] = @qty,box_number=@boxnumber
	WHERE [id] = @sales_invoice_details_id;
	SELECT CAST(CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END;
GO
PRINT N'Creating Procedure [dbo].[SP_UpdateSalesInvoiceMaster]...';


GO
CREATE   PROCEDURE [dbo].[SP_UpdateSalesInvoiceMaster]
	@sales_invoice_master_id BIGINT,
	@voucher_master_id BIGINT,
	@ledger_id BIGINT,
	@total_amount DECIMAL(18,2),
	@total_qty DECIMAL(18,2)
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE [dbo].[Tbl_Sales_invoice_master]
	SET [ledger_id] = @ledger_id
	WHERE [id] = @sales_invoice_master_id;

	UPDATE [dbo].[Tbl_Voucher_master]
	SET [ledger_id] = @ledger_id,
		[total_amount] = @total_amount, [total_qty] = @total_qty
	WHERE [id] = @voucher_master_id;

	SELECT CAST(CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END;
GO
PRINT N'Creating Procedure [dbo].[SP_UpdateSalesReturnDetails]...';


GO

CREATE   PROCEDURE [dbo].[SP_UpdateSalesReturnDetails]
	@sales_return_details_id BIGINT,
	@rate DECIMAL(18, 2),
	@amount DECIMAL(18, 2),
	@qty DECIMAL(18, 2),
	@boxnumber varchar(100)=''
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE [dbo].[Tbl_Sales_return_details]
	SET [rate] = @rate,
		[amount] = @amount,
		[qty] = @qty,
		[box_number] = @boxnumber
	WHERE [id] = @sales_return_details_id;

	SELECT CAST(CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END;
GO
PRINT N'Creating Procedure [dbo].[SP_UpdateSalesReturnMaster]...';


GO
CREATE   PROCEDURE [dbo].[SP_UpdateSalesReturnMaster]
	@sales_return_master_id BIGINT,
	@voucher_master_id BIGINT,
	@ledger_id BIGINT,
	@total_amount DECIMAL(18, 2),
	@total_qty DECIMAL(18, 2)
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE [dbo].[Tbl_Sales_return_master]
	SET [ledger_id] = @ledger_id
	WHERE [id] = @sales_return_master_id;

	UPDATE [dbo].[Tbl_Voucher_master]
	SET [ledger_id] = @ledger_id,
		[total_amount] = @total_amount,
		[total_qty] = @total_qty
	WHERE [id] = @voucher_master_id;

	SELECT CAST(CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END;
GO
PRINT N'Creating Procedure [dbo].[SP_UpdateVoucherMaster]...';


GO
CREATE PROCEDURE dbo.[SP_UpdateVoucherMaster]
    @id                         BIGINT,
    @ledger_id                  INT            = 0,
    @total_amount               DECIMAL(18,2)  = 0,
    @total_qty					DECIMAL(18,2)  = 0
AS
BEGIN
    SET NOCOUNT ON;
        UPDATE Tbl_voucher_master
        SET 
            ledger_id                  = @ledger_id,
            total_amount               = @total_amount,
            total_qty                  = @total_qty,
            rowdate                    = GETDATE()
        WHERE id = @id;
END
GO
PRINT N'Creating Procedure [dbo].[SP_UpdateVoucherType]...';


GO
CREATE PROCEDURE [dbo].[SP_UpdateVoucherType]
    @Id INT, @Name NVARCHAR(100), @Code NVARCHAR(50), @VoucherTypeMasterId INT,
    @IsActive BIT, @VoucherAccountLedgerId INT, @RoundOffLedgerId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Voucher_type] WHERE [name] = @Name AND [id] <> @Id)
    BEGIN
        SELECT -1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM [dbo].[Tbl_Voucher_type] WHERE [code] = @Code AND [id] <> @Id)
    BEGIN
        SELECT -2;
        RETURN;
    END
    UPDATE [dbo].[Tbl_Voucher_type]
    SET [name] = @Name,
        [code] = @Code,
        [voucher_type_master_id] = @VoucherTypeMasterId,
        [is_active] = @IsActive,
        [voucher_account_ledger_id] = @VoucherAccountLedgerId,
        [round_Off_ledger_id] = @RoundOffLedgerId,
        [row_date] = GETDATE()
    WHERE [id] = @Id;

    SELECT @@ROWCOUNT;
END
GO
PRINT N'Creating Procedure [dbo].[SP_ValidateUser]...';


GO

CREATE PROCEDURE [dbo].[SP_ValidateUser]
    @user_name  NVARCHAR(50),
    @user_id    INT OUTPUT,
    @password   NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SET @user_id = 0;
    SET @password = NULL;

    SELECT @user_id  = [user_id],
           @password = [user_password]
    FROM [dbo].[Tbl_User]
    WHERE [user_name] = @user_name;
END
GO
PRINT N'Creating Procedure [dbo].[usp_InsertUser]...';


GO
CREATE PROCEDURE [dbo].[usp_InsertUser]
    @user_name           NVARCHAR(50),
    @password       NVARCHAR(MAX),
    @email          NVARCHAR(50),
    @address        NVARCHAR(MAX),
    @pincode        NVARCHAR(20),
    @mobile         NVARCHAR(20),
    @alt_mobile     NVARCHAR(20),
    @aadhar_number  NVARCHAR(100),
    @created_date DATETIME,
    @branch_id int,
    @new_user_id         INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM [dbo].[Tbl_User] WHERE [user_email] = @email)
        BEGIN
            SET @new_user_id = 0;
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM [dbo].[Tbl_User] WHERE [user_mobile] = @mobile)
        BEGIN
            SET @new_user_id = 0;
            RETURN;
        END
        INSERT INTO [dbo].[Tbl_User]
        (
            [user_name],
            [user_password],
            [user_email],
            [user_address],
            [user_pincode],
            [user_mobile],
            [user_alt_mobile],
            [user_aadhar_number],
            [user_created_date],
            [user_branch_id]
        )
        VALUES
        (
            @user_name,
            @password,
            @email,
            @address,
            @pincode,
            @mobile,
            @alt_mobile,
            @aadhar_number,
            @created_date,
            @branch_id
        );

        SET @new_user_id = SCOPE_IDENTITY();
END
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_CreateAdmin]...';


GO

CREATE   PROCEDURE [dbo].[SP_Saas_CreateAdmin]
	@CompanyId INT, @Username NVARCHAR(100), @PasswordHash NVARCHAR(255),
	@Email NVARCHAR(254), @Address NVARCHAR(500), @Pincode NVARCHAR(20), @Mobile NVARCHAR(30)
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;
	BEGIN TRY
		BEGIN TRANSACTION;
		IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Company WITH (UPDLOCK, HOLDLOCK) WHERE Id = @CompanyId)
		BEGIN ROLLBACK; SELECT 0; RETURN; END;
		IF EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE CompanyId = @CompanyId AND IsAdmin = 1 AND IsSuperAdmin = 0)
		BEGIN ROLLBACK; SELECT -1; RETURN; END;
		IF EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_name = @Username)
		BEGIN ROLLBACK; SELECT -2; RETURN; END;
		IF EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_email = @Email)
		BEGIN ROLLBACK; SELECT -3; RETURN; END;
		IF EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_mobile = @Mobile)
		BEGIN ROLLBACK; SELECT -4; RETURN; END;

		DECLARE @NewUserId INT;
		DECLARE @CreatedDate DATETIME = GETDATE();
		EXEC dbo.usp_InsertUser
			@user_name = @Username, @password = @PasswordHash, @email = @Email,
			@address = @Address, @pincode = @Pincode, @mobile = @Mobile,
			@alt_mobile = N'', @aadhar_number = N'', @created_date = @CreatedDate,
			@branch_id = 0, @new_user_id = @NewUserId OUTPUT;
		IF ISNULL(@NewUserId, 0) <= 0 THROW 51005, 'Administrator account could not be inserted.', 1;
		UPDATE dbo.Tbl_User SET CompanyId = @CompanyId, IsAdmin = 1, IsSuperAdmin = 0 WHERE user_id = @NewUserId;
		COMMIT TRANSACTION;
		SELECT @NewUserId;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
		THROW;
	END CATCH;
END;
GO
PRINT N'Creating Procedure [dbo].[SP_Saas_CreateUser]...';


GO

GO
/****** Object:  StoredProcedure [dbo].[SP_Saas_CreateUser]    Script Date: 22-12-2026 11:52:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER   PROCEDURE [dbo].[SP_Saas_CreateUser]
	@CompanyId INT, @BranchId INT, @Username NVARCHAR(100), @PasswordHash NVARCHAR(255),
	@Email NVARCHAR(254), @Address NVARCHAR(500), @Pincode NVARCHAR(20), @Mobile NVARCHAR(30),
	@AlternateMobile NVARCHAR(30), @Adhar NVARCHAR(30)
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;
	BEGIN TRY
		BEGIN TRANSACTION;
		IF EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_name = @Username)
		BEGIN ROLLBACK; SELECT -2; RETURN; END;
		IF EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_email = @Email)
		BEGIN ROLLBACK; SELECT -3; RETURN; END;
		IF EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE user_mobile = @Mobile)
		BEGIN ROLLBACK; SELECT -4; RETURN; END;

		DECLARE @NewUserId INT;
		DECLARE @CreatedDate DATETIME = GETDATE();
		EXEC dbo.usp_InsertUser
			@user_name = @Username, @password = @PasswordHash, @email = @Email,
			@address = @Address, @pincode = @Pincode, @mobile = @Mobile,
			@alt_mobile = @AlternateMobile, @aadhar_number = @Adhar, @created_date = @CreatedDate,
			@branch_id = @BranchId, @new_user_id = @NewUserId OUTPUT;
		IF ISNULL(@NewUserId, 0) <= 0 THROW 51008, 'User account could not be inserted.', 1;
		UPDATE dbo.Tbl_User SET CompanyId = @CompanyId, IsAdmin = 0, IsSuperAdmin = 0 WHERE user_id = @NewUserId;
		COMMIT TRANSACTION;
		SELECT @NewUserId;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
		THROW;
	END CATCH;
END;

GO
PRINT N'Update complete.';

GO

INSERT INTO [dbo].[Tbl_Credential_form] ([id],[function_name], [category], [head])
VALUES
-- ================= MASTER > ACCOUNTS =================
(1,'Account Group',          'Masters', ''),
(2,'Account Group Add',      'Masters', 'Account Group'),
(3,'Account Group Update',   'Masters', 'Account Group'),
(4,'Account Group Delete',   'Masters', 'Account Group'),
(5,'Account Ledger',         'Masters', ''),
(6,'Account Ledger Add',     'Masters', 'Account Ledger'),
(7,'Account Ledger Update',  'Masters', 'Account Ledger'),
(8,'Account Ledger Delete',  'Masters', 'Account Ledger'),
(9,'Voucher Type',           'Masters', ''),
(10,'Voucher Type Add',       'Masters', 'Voucher Type'),
(11,'Voucher Type Update',    'Masters', 'Voucher Type'),
(12,'Voucher Type Delete',    'Masters', 'Voucher Type'),
(13,'Branch',                 'Masters', ''),
(14,'Branch Add',             'Masters', 'Branch'),
(15,'Branch Update',          'Masters', 'Branch'),
(16,'Branch Delete',          'Masters', 'Branch'),
-- ================= MASTER > INVENTORY =================
(17,'Item Group',             'Masters', ''),
(18,'Item Group Add',         'Masters', 'Item Group'),
(19,'Item Group Update',      'Masters', 'Item Group'),
(20,'Item Group Delete',      'Masters', 'Item Group'),
(21,'Item',                   'Masters', ''),
(22,'Item Add',               'Masters', 'Item'),
(23,'Item Update',            'Masters', 'Item'),
(24,'Item Delete',            'Masters', 'Item'),
(25,'Size',                   'Masters', ''),
(26,'Size Add',               'Masters', 'Size'),
(27,'Size Update',            'Masters', 'Size'),
(28,'Size Delete',            'Masters', 'Size'),
(29,'Colour',                 'Masters', ''),
(30,'Colour Add',             'Masters', 'Colour'),
(31,'Colour Update',          'Masters', 'Colour'),
(32,'Colour Delete',          'Masters', 'Colour'),
(33,'Design Style',           'Masters', ''),
(34,'Design Style Add',       'Masters', 'Design Style'),
(35,'Design Style Update',    'Masters', 'Design Style'),
(36,'Design Style Delete',    'Masters', 'Design Style'),
-- ================= BILLING =================
(37,'Sales Invoice',          'Billing', ''),
(38,'Sales Invoice Add',      'Billing', 'Sales Invoice'),
(39,'Sales Invoice Update',   'Billing', 'Sales Invoice'),
(40,'Sales Invoice Delete',   'Billing', 'Sales Invoice'),
(41,'Purchase Invoice',       'Billing', ''),
(42,'Purchase Invoice Add',   'Billing', 'Purchase Invoice'),
(43,'Purchase Invoice Update','Billing', 'Purchase Invoice'),
(44,'Purchase Invoice Delete','Billing', 'Purchase Invoice'),
(45,'Sales Return',           'Billing', ''),
(46,'Sales Return Add',       'Billing', 'Sales Return'),
(47,'Sales Return Update',    'Billing', 'Sales Return'),
(48,'Sales Return Delete',    'Billing', 'Sales Return'),
(49,'Purchase Return',        'Billing', ''),
(50,'Purchase Return Add',    'Billing', 'Purchase Return'),
(51,'Purchase Return Update', 'Billing', 'Purchase Return'),
(52,'Purchase Return Delete', 'Billing', 'Purchase Return'),
(53,'Receipt',                'Billing', ''),
(54,'Receipt Add',            'Billing', 'Receipt'),
(55,'Receipt Update',         'Billing', 'Receipt'),
(56,'Receipt Delete',         'Billing', 'Receipt'),
(57,'Payment',                'Billing', ''),
(58,'Payment Add',            'Billing', 'Payment'),
(59,'Payment Update',         'Billing', 'Payment'),
(60,'Payment Delete',         'Billing', 'Payment'),
-- ================= REPORT (1 row each) =================
(61,'Ledger Report',            'Report', ''),
(62,'Detailed Ledger Report',   'Report', ''),
(63,'Barcode Tracking Report',  'Report', ''),
(64,'Stock Report',             'Report', ''),
(65,'Sales Summary Report',     'Report', ''),
(66,'Purchase Summary Report',  'Report', ''),
(67,'Profit and Loss Report',   'Report', ''),
(68,'Outward Report',   'Report', '');

GO
CREATE PROCEDURE dbo.SP_Damage_GetAll
    @FromDate DATETIME,
    @ToDate DATETIME,
    @BranchId INT,
    @IsAdmin INT,
    @CompanyId INT,
    @InvoiceNo NVARCHAR(50) = ''
AS
BEGIN
    SET NOCOUNT ON;
    SELECT dm.id, dm.id AS damage_master_id, vm.id AS voucher_master_id,
           vm.invoice_number, dm.ledger_id, vm.voucher_date,
           vm.total_amount, vm.total_qty, l.name AS ledgername
    FROM dbo.Tbl_Damage_master dm
    INNER JOIN dbo.Tbl_Voucher_master vm ON vm.id = dm.voucher_master_id
    LEFT JOIN dbo.Tbl_Ledger l ON l.id = dm.ledger_id
    INNER JOIN dbo.Tbl_Branch b ON b.id = dm.branch_id
    WHERE vm.voucher_date >= @FromDate AND vm.voucher_date <= @ToDate
      AND (@InvoiceNo IS NULL OR @InvoiceNo = '' OR vm.invoice_number = @InvoiceNo)
      AND ((@IsAdmin = 1 AND (@BranchId = 0 OR dm.branch_id = @BranchId) AND b.CompanyId = @CompanyId)
        OR (@IsAdmin <> 1 AND dm.branch_id = @BranchId AND b.CompanyId = @CompanyId))
    ORDER BY vm.voucher_date DESC, dm.id DESC;
END;
GO

CREATE PROCEDURE dbo.SP_Damage_GetById
    @DamageMasterId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT dm.id AS damage_master_id, dm.voucher_master_id, dm.ledger_id,
           dm.user_id, dm.branch_id, dm.row_date AS voucher_date,
           vm.invoice_number, vm.voucher_type_id, vm.total_amount, vm.total_qty,
           dd.id AS damage_details_id, dd.stock_item_id, dd.color_id,
           dd.qty, dd.Box_number AS box_number, dd.rate, dd.amount,
           dd.user_id AS detail_user_id, dd.row_date AS detail_row_date
    FROM dbo.Tbl_Damage_master dm
    INNER JOIN dbo.Tbl_Voucher_master vm ON vm.id = dm.voucher_master_id
    INNER JOIN dbo.Tbl_Damage_details dd ON dd.damage_master_id = dm.id
    WHERE dm.id = @DamageMasterId AND ISNULL(dd.DeleteStatus, 0) = 0
    ORDER BY dd.id;
END;
GO

CREATE PROCEDURE dbo.SP_Damage_InsertMaster
    @voucher_master_id BIGINT,
    @ledger_id BIGINT,
    @user_id INT,
    @branch_id INT,
    @row_date DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Tbl_Damage_master (voucher_master_id, ledger_id, user_id, branch_id, row_date)
    VALUES (@voucher_master_id, @ledger_id, @user_id, @branch_id, @row_date);
    SELECT CONVERT(BIGINT, SCOPE_IDENTITY()) AS id;
END;
GO

CREATE PROCEDURE dbo.SP_Damage_InsertDetail
    @damage_master_id BIGINT,
    @stock_item_id INT,
    @color_id INT,
    @qty DECIMAL(18,2),
    @box_number VARCHAR(100) = '',
    @rate DECIMAL(18,2),
    @amount DECIMAL(18,2),
    @user_id INT,
    @row_date DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Tbl_Damage_details
        (damage_master_id, stock_item_id, color_id, qty, Box_number, rate, amount, user_id, row_date, DeleteStatus)
    VALUES
        (@damage_master_id, @stock_item_id, @color_id, @qty, @box_number, @rate, @amount, @user_id, @row_date, 0);
    SELECT CONVERT(BIGINT, SCOPE_IDENTITY()) AS id;
END;
GO

CREATE PROCEDURE dbo.SP_Damage_UpdateDetail
    @id BIGINT,
    @stock_item_id INT,
    @color_id INT,
    @qty DECIMAL(18,2),
    @box_number VARCHAR(100) = '',
    @rate DECIMAL(18,2),
    @amount DECIMAL(18,2),
    @user_id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Tbl_Damage_details
    SET stock_item_id = @stock_item_id, color_id = @color_id, qty = @qty,
        Box_number = @box_number, rate = @rate, amount = @amount,
        user_id = @user_id, row_date = GETDATE()
    WHERE id = @id AND ISNULL(DeleteStatus, 0) = 0;
    SELECT CONVERT(INT, @@ROWCOUNT) AS RowsAffected;
END;
GO

CREATE PROCEDURE dbo.SP_Damage_DeleteDetail
    @id BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Tbl_Damage_details SET DeleteStatus = 1 WHERE id = @id;
    SELECT CONVERT(INT, @@ROWCOUNT) AS RowsAffected;
END;
GO

CREATE PROCEDURE dbo.SP_Damage_Delete
    @DamageMasterId BIGINT,
    @BranchId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @VoucherMasterId BIGINT;
    SELECT @VoucherMasterId = voucher_master_id
    FROM dbo.Tbl_Damage_master
    WHERE id = @DamageMasterId AND branch_id = @BranchId;
    IF @VoucherMasterId IS NULL BEGIN SELECT 0; RETURN; END;
    BEGIN TRY
        BEGIN TRANSACTION;
        UPDATE dbo.Tbl_Account_ledger_posting SET Delete_Status = 1
        WHERE voucher_master_id = @VoucherMasterId AND branch_id = @BranchId;
        DELETE FROM dbo.Tbl_Damage_details WHERE damage_master_id = @DamageMasterId;
        DELETE FROM dbo.Tbl_Damage_master WHERE id = @DamageMasterId AND branch_id = @BranchId;
        DELETE FROM dbo.Tbl_Voucher_master WHERE id = @VoucherMasterId AND branch_id = @BranchId;
        COMMIT TRANSACTION;
        SELECT 1;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
GO

-- Zeroth row (key = 0) for every table. Safe to run again: existing rows are skipped.
SET NOCOUNT ON;
SET XACT_ABORT ON;   -- any error rolls back everything
BEGIN TRANSACTION;

-- Tbl_Company
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Company WHERE [Id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Company'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Company ON;

    INSERT INTO dbo.Tbl_Company ([Id], [CompanyName], [Address], [Logopath], [GstNumber], [Pincode], [MobileNumber], [Mail], [DbName])
    VALUES (0, N'', N'', N'', N'', N'', N'', N'', N'');

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Company'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Company OFF;
END;

-- Tbl_Branch
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Branch WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Branch'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Branch ON;

    INSERT INTO dbo.Tbl_Branch ([id], [name], [code], [address], [gst_number], [email], [user_id], [created_Date], [CompanyId])
    VALUES (0, '', '', N'', N'', N'', 0, '2015-05-05T00:00:00.000', 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Branch'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Branch OFF;
END;

-- Tbl_User
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_User WHERE [user_id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_User'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_User ON;

    INSERT INTO dbo.Tbl_User ([user_id], [user_name], [user_password], [user_email], [user_address], [user_pincode], [user_mobile], [user_alt_mobile], [user_aadhar_number], [user_created_date], [user_branch_id], [CompanyId], [IsAdmin], [IsSuperAdmin], [TokenNumber])
    VALUES (0, N'', N'', N'', N'', N'', N'', N'', N'', '2015-05-05T00:00:00.000', 0, 0, 0, 0, N'');

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_User'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_User OFF;
END;

-- Tbl_Settings
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Settings WHERE [SettingsId] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Settings'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Settings ON;

    INSERT INTO dbo.Tbl_Settings ([SettingsId], [UserId], [ModeType], [CreatedDate], [ModifiedDate])
    VALUES (0, 0, 0, '2015-05-05T00:00:00.000', '2015-05-05T00:00:00.000');

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Settings'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Settings OFF;
END;

-- Tbl_User_cradential
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_User_cradential WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_User_cradential'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_User_cradential ON;

    INSERT INTO dbo.Tbl_User_cradential ([id], [user_id], [credential_form_ids])
    VALUES (0, 0, N'');

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_User_cradential'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_User_cradential OFF;
END;

-- Tbl_Credential_form
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Credential_form WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Credential_form'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Credential_form ON;

    INSERT INTO dbo.Tbl_Credential_form ([id], [function_name], [category], [head])
    VALUES (0, '', '', '');

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Credential_form'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Credential_form OFF;
END;

-- Tbl_Financial_year
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Financial_year WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Financial_year'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Financial_year ON;

    INSERT INTO dbo.Tbl_Financial_year ([id], [name], [start_date], [end_date], [is_current], [created_date], [user_id])
    VALUES (0, N'', '2015-05-05T00:00:00.000', '2015-05-05T00:00:00.000', 0, '2015-05-05T00:00:00.000', 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Financial_year'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Financial_year OFF;
END;

-- Tbl_Account_group
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Account_group WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Account_group'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Account_group ON;

    INSERT INTO dbo.Tbl_Account_group ([id], [name], [code], [account_nature_id], [created_date], [user_id], [account_group_master_id], [branch_id])
    VALUES (0, N'', N'', 0, '2015-05-05T00:00:00.000', 0, 0, 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Account_group'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Account_group OFF;
END;

-- Tbl_Ledger
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Ledger WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Ledger'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Ledger ON;

    INSERT INTO dbo.Tbl_Ledger ([id], [name], [code], [account_group_id], [ledger_kind], [phone], [email], [Address], [is_active], [created_date], [user_id])
    VALUES (0, N'', N'', 0, N'', N'', N'', N'', 0, '2015-05-05T00:00:00.000', 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Ledger'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Ledger OFF;
END;

-- Tbl_Duties_and_taxes
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Duties_and_taxes WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Duties_and_taxes'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Duties_and_taxes ON;

    INSERT INTO dbo.Tbl_Duties_and_taxes ([id], [name], [code], [output_ledger_id], [input_ledger_id], [created_date], [user_id])
    VALUES (0, N'', N'', 0, 0, '2015-05-05T00:00:00.000', 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Duties_and_taxes'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Duties_and_taxes OFF;
END;

-- Tbl_Voucher_type
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Voucher_type WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Voucher_type'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Voucher_type ON;

    INSERT INTO dbo.Tbl_Voucher_type ([id], [name], [code], [voucher_type_master_id], [is_active], [voucher_account_ledger_id], [user_id], [created_date], [row_date], [round_off_ledger_id])
    VALUES (0, N'', N'', 0, 0, 0, 0, '2015-05-05T00:00:00.000', '2015-05-05T00:00:00.000', 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Voucher_type'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Voucher_type OFF;
END;

-- Tbl_Item_group
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Item_group WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Item_group'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Item_group ON;

    INSERT INTO dbo.Tbl_Item_group ([id], [name], [code], [created_date], [user_id])
    VALUES (0, N'', N'', '2015-05-05T00:00:00.000', 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Item_group'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Item_group OFF;
END;

-- Tbl_Stock_item
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Stock_item WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Stock_item'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Stock_item ON;

    INSERT INTO dbo.Tbl_Stock_item ([id], [stock_item_name], [stock_item_code], [item_group_id], [created_date], [user_id], [is_active])
    VALUES (0, N'', N'', 0, '2015-05-05T00:00:00.000', 0, 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Stock_item'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Stock_item OFF;
END;

-- Tbl_Color
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Color WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Color'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Color ON;

    INSERT INTO dbo.Tbl_Color ([id], [name], [code], [created_date], [user_id])
    VALUES (0, N'', N'', '2015-05-05T00:00:00.000', 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Color'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Color OFF;
END;

-- Tbl_Voucher_master
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Voucher_master WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Voucher_master'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Voucher_master ON;

    INSERT INTO dbo.Tbl_Voucher_master ([id], [invoice_number], [voucher_type_id], [ledger_id], [total_qty], [total_amount], [voucher_date], [user_id], [branch_id], [rowdate])
    VALUES (0, '', 0, 0, 0, 0, '2015-05-05T00:00:00.000', 0, 0, '2015-05-05T00:00:00.000');

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Voucher_master'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Voucher_master OFF;
END;

-- Tbl_Account_ledger_posting
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Account_ledger_posting WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Account_ledger_posting'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Account_ledger_posting ON;

    INSERT INTO dbo.Tbl_Account_ledger_posting ([id], [voucher_master_id], [ledger_id], [voucher_type_id], [credit], [debit], [user_id], [branch_id], [row_date], [Delete_Status])
    VALUES (0, 0, 0, 0, 0, 0, 0, 0, '2015-05-05T00:00:00.000', 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Account_ledger_posting'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Account_ledger_posting OFF;
END;

-- Tbl_Payment
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Payment WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Payment'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Payment ON;

    INSERT INTO dbo.Tbl_Payment ([id], [payment_mode], [payment_date], [from_ledger_id], [to_ledger_id], [amount], [description], [invoice_number], [user_id], [branch_id])
    VALUES (0, '', '2015-05-05T00:00:00.000', 0, 0, 0, N'', '', 0, 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Payment'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Payment OFF;
END;

-- Tbl_Reciept
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Reciept WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Reciept'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Reciept ON;

    INSERT INTO dbo.Tbl_Reciept ([id], [Reciept_mode], [Reciept_date], [from_ledger_id], [to_ledger_id], [amount], [description], [invoice_number], [user_id], [branch_id])
    VALUES (0, '', '2015-05-05T00:00:00.000', 0, 0, 0, N'', '', 0, 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Reciept'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Reciept OFF;
END;

-- Tbl_Purchase_invoice_master
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Purchase_invoice_master WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Purchase_invoice_master'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Purchase_invoice_master ON;

    INSERT INTO dbo.Tbl_Purchase_invoice_master ([id], [voucher_master_id], [ledger_id], [user_id], [branch_id], [row_date])
    VALUES (0, 0, 0, 0, 0, '2015-05-05T00:00:00.000');

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Purchase_invoice_master'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Purchase_invoice_master OFF;
END;

-- Tbl_Purchase_invoice_details
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Purchase_invoice_details WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Purchase_invoice_details'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Purchase_invoice_details ON;

    INSERT INTO dbo.Tbl_Purchase_invoice_details ([id], [purchase_invoice_master_id], [stock_item_id], [color_id], [qty], [Box_number], [rate], [amount], [user_id], [row_date], [DeleteStatus])
    VALUES (0, 0, 0, 0, 0, '', 0, 0, 0, '2015-05-05T00:00:00.000', 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Purchase_invoice_details'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Purchase_invoice_details OFF;
END;

-- Tbl_Purchase_return_master
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Purchase_return_master WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Purchase_return_master'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Purchase_return_master ON;

    INSERT INTO dbo.Tbl_Purchase_return_master ([id], [voucher_master_id], [ledger_id], [user_id], [branch_id], [row_date])
    VALUES (0, 0, 0, 0, 0, '2015-05-05T00:00:00.000');

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Purchase_return_master'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Purchase_return_master OFF;
END;

-- Tbl_Purchase_return_details
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Purchase_return_details WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Purchase_return_details'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Purchase_return_details ON;

    INSERT INTO dbo.Tbl_Purchase_return_details ([id], [purchase_return_master_id], [stock_item_id], [color_id], [rate], [qty], [Box_number], [amount], [user_id], [row_date], [DeleteStatus])
    VALUES (0, 0, 0, 0, 0, 0, '', 0, 0, '2015-05-05T00:00:00.000', 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Purchase_return_details'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Purchase_return_details OFF;
END;

-- Tbl_Sales_invoice_master
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Sales_invoice_master WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Sales_invoice_master'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Sales_invoice_master ON;

    INSERT INTO dbo.Tbl_Sales_invoice_master ([id], [voucher_master_id], [ledger_id], [user_id], [branch_id], [row_date], [deletestatus])
    VALUES (0, 0, 0, 0, 0, '2015-05-05T00:00:00.000', 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Sales_invoice_master'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Sales_invoice_master OFF;
END;

-- Tbl_Sales_invoice_details
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Sales_invoice_details WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Sales_invoice_details'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Sales_invoice_details ON;

    INSERT INTO dbo.Tbl_Sales_invoice_details ([id], [sales_invoice_master_id], [stock_item_id], [color_id], [qty], [Box_number], [rate], [amount], [user_id], [row_date], [DeleteStatus])
    VALUES (0, 0, 0, 0, 0, '', 0, 0, 0, '2015-05-05T00:00:00.000', 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Sales_invoice_details'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Sales_invoice_details OFF;
END;

-- Tbl_Sales_return_master
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Sales_return_master WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Sales_return_master'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Sales_return_master ON;

    INSERT INTO dbo.Tbl_Sales_return_master ([id], [voucher_master_id], [ledger_id], [user_id], [branch_id], [row_date])
    VALUES (0, 0, 0, 0, 0, '2015-05-05T00:00:00.000');

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Sales_return_master'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Sales_return_master OFF;
END;

-- Tbl_Sales_return_details
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Sales_return_details WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Sales_return_details'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Sales_return_details ON;

    INSERT INTO dbo.Tbl_Sales_return_details ([id], [sales_return_master_id], [stock_item_id], [color_id], [qty], [Box_number], [rate], [amount], [user_id], [row_date], [DeleteStatus])
    VALUES (0, 0, 0, 0, 0, '', 0, 0, 0, '2015-05-05T00:00:00.000', 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Sales_return_details'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Sales_return_details OFF;
END;

-- Tbl_Damage_master
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Damage_master WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Damage_master'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Damage_master ON;

    INSERT INTO dbo.Tbl_Damage_master ([id], [voucher_master_id], [ledger_id], [user_id], [branch_id], [row_date])
    VALUES (0, 0, 0, 0, 0, '2015-05-05T00:00:00.000');

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Damage_master'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Damage_master OFF;
END;

-- Tbl_Damage_details
IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_Damage_details WHERE [id] = 0)
BEGIN
    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Damage_details'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Damage_details ON;

    INSERT INTO dbo.Tbl_Damage_details ([id], [damage_master_id], [stock_item_id], [color_id], [qty], [Box_number], [rate], [amount], [user_id], [row_date], [DeleteStatus])
    VALUES (0, 0, 0, 0, 0, '', 0, 0, 0, '2015-05-05T00:00:00.000', 0);

    IF OBJECTPROPERTY(OBJECT_ID('dbo.Tbl_Damage_details'), 'TableHasIdentity') = 1 SET IDENTITY_INSERT dbo.Tbl_Damage_details OFF;
END;

COMMIT TRANSACTION;