/* =====================================================================
   EdgeTrade — P2P Foreign Exchange Marketplace
   Database setup script for SQL Server LocalDB ((localdb)\MSSQLLocalDB)

   Run:  sqlcmd -S "(localdb)\MSSQLLocalDB" -f 65001 -i setup.sql

   WARNING: Re-running this script DROPS and recreates every EdgeTrade
   table and reseeds the demo data. All existing data is lost.

   Seeded logins (password for all accounts: 1234)
     admin   (Admin,  base BDT)     rafiq   (Trader, base BDT)
     tanvir  (Trader, base USD)     nusrat  (Trader, base EUR)
     farhana (Trader, base BDT)     imran   (Trader, base AED)
     sadia   (Trader, base BDT)     mehedi  (Trader, base BDT)
     arif    (Trader, base GBP)

   60 active currencies; starting rates are a snapshot of open.er-api.com
   (BDT per unit) and are refreshed by LiveApiRateService at runtime.

   Rate convention: Currencies.LastApiRateToBdt = BDT value of 1 unit.
   Cross rate (price of 1 TARGET in BASE) = TargetRateToBdt / BaseRateToBdt
   ===================================================================== */

SET NOCOUNT ON;
GO

IF DB_ID(N'EdgeTradeDB') IS NULL
BEGIN
    CREATE DATABASE EdgeTradeDB;
END
GO

USE EdgeTradeDB;
GO

/* ---------- Drop in dependency order ---------- */
IF OBJECT_ID(N'dbo.AuditLogs',        N'U') IS NOT NULL DROP TABLE dbo.AuditLogs;
IF OBJECT_ID(N'dbo.Withdrawals',      N'U') IS NOT NULL DROP TABLE dbo.Withdrawals;
IF OBJECT_ID(N'dbo.CurrencyRateHistory', N'U') IS NOT NULL DROP TABLE dbo.CurrencyRateHistory;
IF OBJECT_ID(N'dbo.TargetWatchers',   N'U') IS NOT NULL DROP TABLE dbo.TargetWatchers;
IF OBJECT_ID(N'dbo.DepositRequests',  N'U') IS NOT NULL DROP TABLE dbo.DepositRequests;
IF OBJECT_ID(N'dbo.Trades',           N'U') IS NOT NULL DROP TABLE dbo.Trades;
IF OBJECT_ID(N'dbo.MarketOrders',     N'U') IS NOT NULL DROP TABLE dbo.MarketOrders;
IF OBJECT_ID(N'dbo.Wallets',          N'U') IS NOT NULL DROP TABLE dbo.Wallets;
IF OBJECT_ID(N'dbo.PlatformSettings', N'U') IS NOT NULL DROP TABLE dbo.PlatformSettings;
IF OBJECT_ID(N'dbo.Users',            N'U') IS NOT NULL DROP TABLE dbo.Users;
IF OBJECT_ID(N'dbo.Currencies',       N'U') IS NOT NULL DROP TABLE dbo.Currencies;
GO

/* ---------- Currencies ---------- */
CREATE TABLE dbo.Currencies
(
    CurrencyCode      CHAR(3)        NOT NULL CONSTRAINT PK_Currencies PRIMARY KEY,
    CurrencyName      NVARCHAR(50)   NOT NULL,
    Symbol            NVARCHAR(5)    NOT NULL,
    LastApiRateToBdt  DECIMAL(18,6)  NOT NULL CONSTRAINT CK_Currencies_Rate CHECK (LastApiRateToBdt > 0),
    IsActive          BIT            NOT NULL CONSTRAINT DF_Currencies_IsActive DEFAULT (1),
    UpdatedAt         DATETIME2(0)   NOT NULL CONSTRAINT DF_Currencies_UpdatedAt DEFAULT (GETDATE())
);
GO

/* ---------- Users ---------- */
CREATE TABLE dbo.Users
(
    UserId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    FullName      NVARCHAR(100)  NOT NULL,
    Username      NVARCHAR(30)   NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
    PasswordHash  NVARCHAR(64)   NOT NULL,
    Email         NVARCHAR(100)  NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
    Phone         NVARCHAR(20)   NULL,
    Role          NVARCHAR(10)   NOT NULL CONSTRAINT DF_Users_Role DEFAULT (N'Trader')
                  CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Trader')),
    Status        NVARCHAR(10)   NOT NULL CONSTRAINT DF_Users_Status DEFAULT (N'Active')
                  CONSTRAINT CK_Users_Status CHECK (Status IN (N'Active', N'Pending', N'Suspended')),
    BaseCurrency  CHAR(3)        NOT NULL CONSTRAINT DF_Users_BaseCurrency DEFAULT ('BDT')
                  CONSTRAINT FK_Users_BaseCurrency REFERENCES dbo.Currencies (CurrencyCode),
    CreatedAt     DATETIME2(0)   NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (GETDATE())
);
GO

/* ---------- Wallets ---------- */
CREATE TABLE dbo.Wallets
(
    WalletId             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Wallets PRIMARY KEY,
    UserId               INT            NOT NULL CONSTRAINT FK_Wallets_User REFERENCES dbo.Users (UserId),
    CurrencyCode         CHAR(3)        NOT NULL CONSTRAINT FK_Wallets_Currency REFERENCES dbo.Currencies (CurrencyCode),
    AvailableBalance     DECIMAL(18,4)  NOT NULL CONSTRAINT DF_Wallets_Available DEFAULT (0)
                         CONSTRAINT CK_Wallets_Available CHECK (AvailableBalance >= 0),
    EscrowLockedBalance  DECIMAL(18,4)  NOT NULL CONSTRAINT DF_Wallets_Escrow DEFAULT (0)
                         CONSTRAINT CK_Wallets_Escrow CHECK (EscrowLockedBalance >= 0),
    UpdatedAt            DATETIME2(0)   NOT NULL CONSTRAINT DF_Wallets_UpdatedAt DEFAULT (GETDATE()),
    CONSTRAINT UQ_Wallets_User_Currency UNIQUE (UserId, CurrencyCode)
);
GO

/* ---------- MarketOrders ---------- */
CREATE TABLE dbo.MarketOrders
(
    OrderId             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MarketOrders PRIMARY KEY,
    CreatorUserId       INT            NOT NULL CONSTRAINT FK_MarketOrders_Creator REFERENCES dbo.Users (UserId),
    OrderSide           NVARCHAR(10)   NOT NULL CONSTRAINT CK_MarketOrders_Side CHECK (OrderSide IN (N'SellOffer', N'BuyBid')),
    BaseCurrency        CHAR(3)        NOT NULL CONSTRAINT FK_MarketOrders_Base  REFERENCES dbo.Currencies (CurrencyCode),
    QuoteCurrency       CHAR(3)        NOT NULL CONSTRAINT FK_MarketOrders_Quote REFERENCES dbo.Currencies (CurrencyCode),
    TotalQuantity       DECIMAL(18,4)  NOT NULL CONSTRAINT CK_MarketOrders_Total CHECK (TotalQuantity > 0),
    RemainingQuantity   DECIMAL(18,4)  NOT NULL,
    MinOrderLimit       DECIMAL(18,4)  NOT NULL CONSTRAINT CK_MarketOrders_Min CHECK (MinOrderLimit > 0),
    MaxOrderLimit       DECIMAL(18,4)  NOT NULL,
    OfferedRate         DECIMAL(18,6)  NOT NULL CONSTRAINT CK_MarketOrders_Rate CHECK (OfferedRate > 0),
    EscrowLockedAmount  DECIMAL(18,4)  NOT NULL CONSTRAINT DF_MarketOrders_Escrow DEFAULT (0)
                        CONSTRAINT CK_MarketOrders_Escrow CHECK (EscrowLockedAmount >= 0),
    Status              NVARCHAR(16)   NOT NULL CONSTRAINT DF_MarketOrders_Status DEFAULT (N'Open')
                        CONSTRAINT CK_MarketOrders_Status CHECK (Status IN (N'Open', N'PartiallyFilled', N'Filled', N'Cancelled')),
    CreatedAt           DATETIME2(0)   NOT NULL CONSTRAINT DF_MarketOrders_CreatedAt DEFAULT (GETDATE()),
    CONSTRAINT CK_MarketOrders_Pair      CHECK (BaseCurrency <> QuoteCurrency),
    CONSTRAINT CK_MarketOrders_Remaining CHECK (RemainingQuantity >= 0 AND RemainingQuantity <= TotalQuantity),
    CONSTRAINT CK_MarketOrders_Limits    CHECK (MaxOrderLimit >= MinOrderLimit)
);
GO

CREATE INDEX IX_MarketOrders_Book ON dbo.MarketOrders (QuoteCurrency, OrderSide, Status) INCLUDE (BaseCurrency, OfferedRate);
CREATE INDEX IX_MarketOrders_Creator ON dbo.MarketOrders (CreatorUserId, Status);
GO

/* ---------- Trades ---------- */
CREATE TABLE dbo.Trades
(
    TradeId            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Trades PRIMARY KEY,
    OrderId            INT            NOT NULL CONSTRAINT FK_Trades_Order  REFERENCES dbo.MarketOrders (OrderId),
    BuyerUserId        INT            NOT NULL CONSTRAINT FK_Trades_Buyer  REFERENCES dbo.Users (UserId),
    SellerUserId       INT            NOT NULL CONSTRAINT FK_Trades_Seller REFERENCES dbo.Users (UserId),
    BaseCurrency       CHAR(3)        NOT NULL CONSTRAINT FK_Trades_Base  REFERENCES dbo.Currencies (CurrencyCode),
    QuoteCurrency      CHAR(3)        NOT NULL CONSTRAINT FK_Trades_Quote REFERENCES dbo.Currencies (CurrencyCode),
    TradedQuantity     DECIMAL(18,4)  NOT NULL CONSTRAINT CK_Trades_Qty CHECK (TradedQuantity > 0),
    AgreedRate         DECIMAL(18,6)  NOT NULL CONSTRAINT CK_Trades_Rate CHECK (AgreedRate > 0),
    QuoteTotalAmount   DECIMAL(18,4)  NOT NULL,
    PlatformFeeAmount  DECIMAL(18,4)  NOT NULL CONSTRAINT DF_Trades_Fee DEFAULT (0),
    ExecutedAt         DATETIME2(0)   NOT NULL CONSTRAINT DF_Trades_ExecutedAt DEFAULT (GETDATE()),
    /* Held-trade workflow: funds stay held by EdgeTrade (in escrow) until the seller confirms the
       payment arrived and an admin approves. Only Completed trades have moved any money. */
    Status             NVARCHAR(16)   NOT NULL CONSTRAINT DF_Trades_Status DEFAULT (N'Completed')
                       CONSTRAINT CK_Trades_Status CHECK (Status IN (N'AwaitingSeller', N'AwaitingAdmin', N'Completed', N'Rejected')),
    OrderEscrowUsed    DECIMAL(18,4)  NOT NULL CONSTRAINT DF_Trades_OrderEscrow DEFAULT (0)
                       CONSTRAINT CK_Trades_OrderEscrow CHECK (OrderEscrowUsed >= 0),
    SellerConfirmedAt  DATETIME2(0)   NULL,
    ReviewedByAdminId  INT            NULL CONSTRAINT FK_Trades_Admin REFERENCES dbo.Users (UserId),
    ReviewedAt         DATETIME2(0)   NULL,
    AdminNote          NVARCHAR(200)  NULL,
    CONSTRAINT CK_Trades_NoSelfTrade CHECK (BuyerUserId <> SellerUserId)
);
GO

CREATE INDEX IX_Trades_Buyer  ON dbo.Trades (BuyerUserId, ExecutedAt);
CREATE INDEX IX_Trades_Seller ON dbo.Trades (SellerUserId, ExecutedAt);
CREATE INDEX IX_Trades_Pair   ON dbo.Trades (BaseCurrency, QuoteCurrency, ExecutedAt);
CREATE INDEX IX_Trades_Status ON dbo.Trades (Status) INCLUDE (BuyerUserId, SellerUserId);
GO

/* ---------- DepositRequests ---------- */
CREATE TABLE dbo.DepositRequests
(
    RequestId          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DepositRequests PRIMARY KEY,
    UserId             INT            NOT NULL CONSTRAINT FK_DepositRequests_User REFERENCES dbo.Users (UserId),
    CurrencyCode       CHAR(3)        NOT NULL CONSTRAINT FK_DepositRequests_Currency REFERENCES dbo.Currencies (CurrencyCode),
    Amount             DECIMAL(18,4)  NOT NULL CONSTRAINT CK_DepositRequests_Amount CHECK (Amount > 0),
    PaymentMethod      NVARCHAR(30)   NOT NULL,
    ReferenceNo        NVARCHAR(50)   NOT NULL,
    Status             NVARCHAR(10)   NOT NULL CONSTRAINT DF_DepositRequests_Status DEFAULT (N'Pending')
                       CONSTRAINT CK_DepositRequests_Status CHECK (Status IN (N'Pending', N'Approved', N'Rejected')),
    ReviewedByAdminId  INT            NULL CONSTRAINT FK_DepositRequests_Admin REFERENCES dbo.Users (UserId),
    AdminNote          NVARCHAR(200)  NULL,
    RequestedAt        DATETIME2(0)   NOT NULL CONSTRAINT DF_DepositRequests_RequestedAt DEFAULT (GETDATE()),
    ReviewedAt         DATETIME2(0)   NULL
);
GO

/* ---------- TargetWatchers ---------- */
CREATE TABLE dbo.TargetWatchers
(
    WatcherId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TargetWatchers PRIMARY KEY,
    UserId         INT            NOT NULL CONSTRAINT FK_TargetWatchers_User REFERENCES dbo.Users (UserId),
    BaseCurrency   CHAR(3)        NOT NULL CONSTRAINT FK_TargetWatchers_Base  REFERENCES dbo.Currencies (CurrencyCode),
    QuoteCurrency  CHAR(3)        NOT NULL CONSTRAINT FK_TargetWatchers_Quote REFERENCES dbo.Currencies (CurrencyCode),
    Direction      NVARCHAR(10)   NOT NULL CONSTRAINT CK_TargetWatchers_Direction CHECK (Direction IN (N'BuyBelow', N'SellAbove')),
    TargetRate     DECIMAL(18,6)  NOT NULL CONSTRAINT CK_TargetWatchers_Rate CHECK (TargetRate > 0),
    Amount         DECIMAL(18,4)  NOT NULL CONSTRAINT CK_TargetWatchers_Amount CHECK (Amount > 0),
    Status         NVARCHAR(10)   NOT NULL CONSTRAINT DF_TargetWatchers_Status DEFAULT (N'Watching')
                   CONSTRAINT CK_TargetWatchers_Status CHECK (Status IN (N'Watching', N'Triggered', N'Cancelled')),
    CreatedAt      DATETIME2(0)   NOT NULL CONSTRAINT DF_TargetWatchers_CreatedAt DEFAULT (GETDATE()),
    CONSTRAINT CK_TargetWatchers_Pair CHECK (BaseCurrency <> QuoteCurrency)
);
GO

/* ---------- PlatformSettings (single row) ---------- */
CREATE TABLE dbo.PlatformSettings
(
    SettingId           INT            NOT NULL CONSTRAINT PK_PlatformSettings PRIMARY KEY
                        CONSTRAINT CK_PlatformSettings_Single CHECK (SettingId = 1),
    MaxPriceBandPct     DECIMAL(5,2)   NOT NULL CONSTRAINT DF_PlatformSettings_Band DEFAULT (5.00)
                        CONSTRAINT CK_PlatformSettings_Band CHECK (MaxPriceBandPct > 0 AND MaxPriceBandPct <= 50),
    PlatformFeePct      DECIMAL(5,2)   NOT NULL CONSTRAINT DF_PlatformSettings_Fee DEFAULT (0.50)
                        CONSTRAINT CK_PlatformSettings_Fee CHECK (PlatformFeePct >= 0 AND PlatformFeePct <= 10),
    DailyLimitBdt       DECIMAL(18,2)  NOT NULL CONSTRAINT DF_PlatformSettings_Limit DEFAULT (500000.00)
                        CONSTRAINT CK_PlatformSettings_Limit CHECK (DailyLimitBdt > 0),
    TotalEarnedFeesBdt  DECIMAL(18,4)  NOT NULL CONSTRAINT DF_PlatformSettings_Fees DEFAULT (0),
    UpdatedAt           DATETIME2(0)   NOT NULL CONSTRAINT DF_PlatformSettings_UpdatedAt DEFAULT (GETDATE())
);
GO

/* ---------- CurrencyRateHistory (daily live-API snapshots for trend charts) ---------- */
CREATE TABLE dbo.CurrencyRateHistory
(
    HistoryId     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CurrencyRateHistory PRIMARY KEY,
    CurrencyCode  CHAR(3)        NOT NULL CONSTRAINT FK_CurrencyRateHistory_Currency REFERENCES dbo.Currencies (CurrencyCode),
    RateDate      DATE           NOT NULL,
    RateToBdt     DECIMAL(18,6)  NOT NULL CONSTRAINT CK_CurrencyRateHistory_Rate CHECK (RateToBdt > 0),
    UpdatedAt     DATETIME2(0)   NOT NULL CONSTRAINT DF_CurrencyRateHistory_UpdatedAt DEFAULT (GETDATE()),
    CONSTRAINT UQ_CurrencyRateHistory_Day UNIQUE (CurrencyCode, RateDate)
);
GO

/* ---------- Withdrawals (completed payouts from Available balance) ---------- */
CREATE TABLE dbo.Withdrawals
(
    WithdrawalId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Withdrawals PRIMARY KEY,
    UserId        INT            NOT NULL CONSTRAINT FK_Withdrawals_User REFERENCES dbo.Users (UserId),
    CurrencyCode  CHAR(3)        NOT NULL CONSTRAINT FK_Withdrawals_Currency REFERENCES dbo.Currencies (CurrencyCode),
    Amount        DECIMAL(18,4)  NOT NULL CONSTRAINT CK_Withdrawals_Amount CHECK (Amount > 0),
    Destination   NVARCHAR(100)  NOT NULL,
    Status        NVARCHAR(10)   NOT NULL CONSTRAINT DF_Withdrawals_Status DEFAULT (N'Completed')
                  CONSTRAINT CK_Withdrawals_Status CHECK (Status IN (N'Completed', N'Pending', N'Failed')),
    CreatedAt     DATETIME2(0)   NOT NULL CONSTRAINT DF_Withdrawals_CreatedAt DEFAULT (GETDATE())
);
GO

/* ---------- AuditLogs (system activity feed for admins) ---------- */
CREATE TABLE dbo.AuditLogs
(
    LogId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AuditLogs PRIMARY KEY,
    Actor      NVARCHAR(30)   NOT NULL,
    Action     NVARCHAR(300)  NOT NULL,
    Level      NVARCHAR(10)   NOT NULL CONSTRAINT DF_AuditLogs_Level DEFAULT (N'info')
               CONSTRAINT CK_AuditLogs_Level CHECK (Level IN (N'info', N'success', N'warning', N'error')),
    CreatedAt  DATETIME2(0)   NOT NULL CONSTRAINT DF_AuditLogs_CreatedAt DEFAULT (GETDATE())
);
GO

CREATE INDEX IX_AuditLogs_CreatedAt ON dbo.AuditLogs (CreatedAt DESC);
GO

/* =====================================================================
   SEED DATA
   ===================================================================== */

INSERT INTO dbo.Currencies (CurrencyCode, CurrencyName, Symbol, LastApiRateToBdt, IsActive) VALUES
    ('BDT', N'Bangladeshi Taka', N'৳', 1.000000, 1),
    ('USD', N'US Dollar', N'$', 124.823133, 1),
    ('EUR', N'Euro', N'€', 135.070675, 1),
    ('GBP', N'British Pound', N'£', 161.919129, 1),
    ('SAR', N'Saudi Riyal', N'SR', 33.286169, 1),
    ('AED', N'UAE Dirham', N'Dh', 33.988600, 1),
    ('INR', N'Indian Rupee', N'₹', 1.340925, 1),
    ('PKR', N'Pakistani Rupee', N'Rs', 0.451728, 1),
    ('LKR', N'Sri Lankan Rupee', N'Rs', 0.375124, 1),
    ('NPR', N'Nepalese Rupee', N'Rs', 0.838069, 1),
    ('MYR', N'Malaysian Ringgit', N'RM', 29.948673, 1),
    ('SGD', N'Singapore Dollar', N'S$', 96.439607, 1),
    ('THB', N'Thai Baht', N'฿', 3.688680, 1),
    ('IDR', N'Indonesian Rupiah', N'Rp', 0.006770, 1),
    ('PHP', N'Philippine Peso', N'₱', 1.946270, 1),
    ('VND', N'Vietnamese Dong', N'₫', 0.004759, 1),
    ('CNY', N'Chinese Yuan', N'CN¥', 18.704360, 1),
    ('HKD', N'Hong Kong Dollar', N'HK$', 15.933772, 1),
    ('JPY', N'Japanese Yen', N'¥', 0.776551, 1),
    ('KRW', N'South Korean Won', N'₩', 0.094584, 1),
    ('TWD', N'New Taiwan Dollar', N'NT$', 3.789565, 1),
    ('AUD', N'Australian Dollar', N'A$', 82.651792, 1),
    ('NZD', N'New Zealand Dollar', N'NZ$', 67.324469, 1),
    ('CAD', N'Canadian Dollar', N'C$', 87.498227, 1),
    ('CHF', N'Swiss Franc', N'Fr', 146.661293, 1),
    ('SEK', N'Swedish Krona', N'kr', 12.047282, 1),
    ('NOK', N'Norwegian Krone', N'kr', 12.656966, 1),
    ('DKK', N'Danish Krone', N'kr', 18.081062, 1),
    ('PLN', N'Polish Zloty', N'zł', 30.440516, 1),
    ('CZK', N'Czech Koruna', N'Kč', 5.549682, 1),
    ('HUF', N'Hungarian Forint', N'Ft', 0.365774, 1),
    ('RON', N'Romanian Leu', N'lei', 25.294041, 1),
    ('TRY', N'Turkish Lira', N'₺', 2.448839, 1),
    ('RUB', N'Russian Ruble', N'₽', 1.509053, 1),
    ('UAH', N'Ukrainian Hryvnia', N'₴', 2.754119, 1),
    ('ZAR', N'South African Rand', N'R', 7.184882, 1),
    ('EGP', N'Egyptian Pound', N'E£', 2.316429, 1),
    ('NGN', N'Nigerian Naira', N'₦', 0.091367, 1),
    ('KES', N'Kenyan Shilling', N'KSh', 0.958814, 1),
    ('MAD', N'Moroccan Dirham', N'DH', 12.298064, 1),
    ('QAR', N'Qatari Riyal', N'QR', 34.292070, 1),
    ('KWD', N'Kuwaiti Dinar', N'KD', 401.129681, 1),
    ('BHD', N'Bahraini Dinar', N'BD', 331.976418, 1),
    ('OMR', N'Omani Rial', N'RO', 324.640070, 1),
    ('JOD', N'Jordanian Dinar', N'JD', 176.055195, 1),
    ('ILS', N'Israeli New Shekel', N'₪', 38.305849, 1),
    ('IQD', N'Iraqi Dinar', N'ID', 0.082330, 1),
    ('MXN', N'Mexican Peso', N'Mex$', 6.342079, 1),
    ('BRL', N'Brazilian Real', N'R$', 22.224600, 1),
    ('ARS', N'Argentine Peso', N'AR$', 0.077166, 1),
    ('CLP', N'Chilean Peso', N'CL$', 0.122194, 1),
    ('COP', N'Colombian Peso', N'CO$', 0.035974, 1),
    ('PEN', N'Peruvian Sol', N'S/', 35.872499, 1),
    ('MVR', N'Maldivian Rufiyaa', N'Rf', 8.085592, 1),
    ('MMK', N'Myanmar Kyat', N'K', 0.059398, 1),
    ('KZT', N'Kazakhstani Tenge', N'₸', 0.273014, 1),
    ('BND', N'Brunei Dollar', N'B$', 96.439681, 1),
    ('GHS', N'Ghanaian Cedi', N'GH₵', 10.495904, 1),
    ('ETB', N'Ethiopian Birr', N'Br', 0.770595, 1),
    ('ISK', N'Icelandic Krona', N'kr', 0.986444, 1);
GO

INSERT INTO dbo.PlatformSettings (SettingId, MaxPriceBandPct, PlatformFeePct, DailyLimitBdt, TotalEarnedFeesBdt)
VALUES (1, 5.00, 0.50, 500000.00, 418.25);
GO

/* SHA-256('1234') lowercase hex */
DECLARE @pwd NVARCHAR(64) = N'03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4';

INSERT INTO dbo.Users (FullName, Username, PasswordHash, Email, Phone, Role, Status, BaseCurrency, CreatedAt) VALUES
    (N'Platform Administrator', N'admin',   @pwd, N'admin@edgetrade.local',   N'+8801700000000', N'Admin',  N'Active', 'BDT', DATEADD(DAY, -60, GETDATE())),
    (N'Rafiqul Islam',          N'rafiq',   @pwd, N'rafiq@edgetrade.local',   N'+8801711111111', N'Trader', N'Active', 'BDT', DATEADD(DAY, -45, GETDATE())),
    (N'Tanvir Ahmed',           N'tanvir',  @pwd, N'tanvir@edgetrade.local',  N'+8801722222222', N'Trader', N'Active', 'USD', DATEADD(DAY, -40, GETDATE())),
    (N'Nusrat Jahan',           N'nusrat',  @pwd, N'nusrat@edgetrade.local',  N'+8801733333333', N'Trader', N'Active', 'EUR', DATEADD(DAY, -38, GETDATE())),
    (N'Farhana Kabir',          N'farhana', @pwd, N'farhana@edgetrade.local', N'+8801744444444', N'Trader', N'Active', 'BDT', DATEADD(DAY, -33, GETDATE())),
    (N'Imran Chowdhury',        N'imran',   @pwd, N'imran@edgetrade.local',   N'+971501234567',  N'Trader', N'Active', 'AED', DATEADD(DAY, -30, GETDATE())),
    (N'Sadia Rahman',           N'sadia',   @pwd, N'sadia@edgetrade.local',   N'+8801755555555', N'Trader', N'Active', 'BDT', DATEADD(DAY, -26, GETDATE())),
    (N'Mehedi Hasan',           N'mehedi',  @pwd, N'mehedi@edgetrade.local',  N'+8801766666666', N'Trader', N'Active', 'BDT', DATEADD(DAY, -21, GETDATE())),
    (N'Arif Hossain',           N'arif',    @pwd, N'arif@edgetrade.local',    N'+447700900123',  N'Trader', N'Active', 'GBP', DATEADD(DAY, -14, GETDATE()));
GO

/* One wallet per user per active currency, all starting at zero. */
INSERT INTO dbo.Wallets (UserId, CurrencyCode, AvailableBalance, EscrowLockedBalance)
SELECT u.UserId, c.CurrencyCode, 0, 0
FROM dbo.Users u CROSS JOIN dbo.Currencies c
WHERE c.IsActive = 1;

/* Available (spendable) balances. Escrow is derived from open orders further down. */
UPDATE w SET w.AvailableBalance = v.Amount
FROM dbo.Wallets w
INNER JOIN dbo.Users u ON u.UserId = w.UserId
INNER JOIN (VALUES
    (N'rafiq',   'BDT', 285000.0000), (N'rafiq',   'USD',    520.0000), (N'rafiq',   'EUR',   100.0000),
    (N'rafiq',   'GBP',     50.0000), (N'rafiq',   'SAR',    800.0000),
    (N'tanvir',  'USD',   3000.0000), (N'tanvir',  'BDT',   8977.5000), (N'tanvir',  'EUR',   150.0000),
    (N'nusrat',  'EUR',   1500.0000), (N'nusrat',  'USD',    500.0000), (N'nusrat',  'BDT', 10000.0000),
    (N'farhana', 'BDT', 340000.0000), (N'farhana', 'USD',    850.0000), (N'farhana', 'EUR',   200.0000),
    (N'farhana', 'SGD',    120.0000), (N'farhana', 'SAR',    500.0000),
    (N'imran',   'AED',  18000.0000), (N'imran',   'SAR',   2500.0000), (N'imran',   'BDT', 45000.0000),
    (N'imran',   'KWD',     40.0000), (N'imran',   'QAR',   1200.0000),
    (N'sadia',   'BDT', 260000.0000), (N'sadia',   'USD',    150.0000), (N'sadia',   'INR', 25000.0000),
    (N'sadia',   'CNY',   1500.0000), (N'sadia',   'AUD',    300.0000),
    (N'mehedi',  'BDT', 198000.0000), (N'mehedi',  'SAR',    800.0000), (N'mehedi',  'MYR',   650.0000),
    (N'mehedi',  'JPY',  90000.0000), (N'mehedi',  'GBP',     75.0000),
    (N'arif',    'GBP',   2400.0000), (N'arif',    'USD',    900.0000), (N'arif',    'BDT', 60000.0000),
    (N'arif',    'CAD',    400.0000), (N'arif',    'EUR',    350.0000)
) v (Username, CurrencyCode, Amount) ON v.Username = u.Username AND v.CurrencyCode = w.CurrencyCode;
GO

/* ---------- Market orders ----------
   Rates are set relative to the seeded API benchmark (PctVsApi), all well inside ±5%.
   Prices are rounded like real P2P ads: 2 dp when >= 10, 4 dp when >= 1, otherwise 6 dp. */
CREATE TABLE #SeedOrders
(
    SeedKey VARCHAR(20) NOT NULL PRIMARY KEY, Maker NVARCHAR(30) NOT NULL, Side NVARCHAR(10) NOT NULL,
    BaseCcy CHAR(3) NOT NULL, QuoteCcy CHAR(3) NOT NULL, TotalQty DECIMAL(18,4) NOT NULL, RemainingQty DECIMAL(18,4) NOT NULL,
    MinLimit DECIMAL(18,4) NOT NULL, MaxLimit DECIMAL(18,4) NOT NULL, PctVsApi DECIMAL(9,4) NOT NULL,
    Status NVARCHAR(16) NOT NULL, HoursAgo INT NOT NULL
);

INSERT INTO #SeedOrders VALUES
    /* Seller ads (asks) priced in BDT */
    ('S-TAN-USD',  N'tanvir',  N'SellOffer', 'USD', 'BDT',   1000,   800,    50,   500,  0.35, N'PartiallyFilled', 72),
    ('S-FAR-USD',  N'farhana', N'SellOffer', 'USD', 'BDT',   2500,  2500,   100,  1500,  0.60, N'Open',            30),
    ('S-MEH-USD',  N'mehedi',  N'SellOffer', 'USD', 'BDT',    600,   450,    20,   450,  0.15, N'PartiallyFilled', 20),
    ('S-ARI-USD',  N'arif',    N'SellOffer', 'USD', 'BDT',    300,   300,    25,   300,  1.10, N'Open',             6),
    ('S-NUS-EUR',  N'nusrat',  N'SellOffer', 'EUR', 'BDT',    400,   400,    20,   400, -0.40, N'Open',            48),
    ('S-SAD-EUR',  N'sadia',   N'SellOffer', 'EUR', 'BDT',    900,   700,    50,   500,  0.50, N'PartiallyFilled', 26),
    ('S-ARI-GBP',  N'arif',    N'SellOffer', 'GBP', 'BDT',    350,   350,    20,   350,  0.30, N'Open',            12),
    ('S-RAF-GBP',  N'rafiq',   N'SellOffer', 'GBP', 'BDT',    150,   150,    10,   150,  0.80, N'Open',            40),
    ('S-IMR-AED',  N'imran',   N'SellOffer', 'AED', 'BDT',   5000,  5000,   200,  3000,  0.25, N'Open',            18),
    ('S-IMR-SAR',  N'imran',   N'SellOffer', 'SAR', 'BDT',   4000,  3200,   100,  2000,  0.45, N'PartiallyFilled', 50),
    ('S-FAR-SAR',  N'farhana', N'SellOffer', 'SAR', 'BDT',   1500,  1500,   100,  1500,  0.90, N'Open',             9),
    ('S-SAD-INR',  N'sadia',   N'SellOffer', 'INR', 'BDT',  80000, 80000,  5000, 40000,  0.20, N'Open',            15),
    ('S-MEH-MYR',  N'mehedi',  N'SellOffer', 'MYR', 'BDT',   2000,  2000,   100,  1000,  0.55, N'Open',            22),
    ('S-FAR-SGD',  N'farhana', N'SellOffer', 'SGD', 'BDT',    800,   800,    50,   800,  0.40, N'Open',            28),
    ('S-ARI-CAD',  N'arif',    N'SellOffer', 'CAD', 'BDT',    700,   700,    50,   700,  0.70, N'Open',            33),
    ('S-SAD-AUD',  N'sadia',   N'SellOffer', 'AUD', 'BDT',    900,   900,    50,   600,  0.35, N'Open',            36),
    ('S-MEH-JPY',  N'mehedi',  N'SellOffer', 'JPY', 'BDT', 250000,250000, 10000,100000,  0.60, N'Open',            44),
    ('S-IMR-KWD',  N'imran',   N'SellOffer', 'KWD', 'BDT',    120,   120,    10,   120,  0.50, N'Open',             5),
    ('S-IMR-QAR',  N'imran',   N'SellOffer', 'QAR', 'BDT',   3000,  3000,   100,  1500,  0.30, N'Open',            11),
    ('S-FAR-OMR',  N'farhana', N'SellOffer', 'OMR', 'BDT',    200,   200,    10,   200,  0.65, N'Open',            16),
    ('S-SAD-CNY',  N'sadia',   N'SellOffer', 'CNY', 'BDT',   6000,  6000,   500,  3000,  0.40, N'Open',            21),
    /* Seller ads priced in other users' base currencies */
    ('S-NUS-USDE', N'nusrat',  N'SellOffer', 'USD', 'EUR',    250,   250,    25,   250,  0.40, N'Open',            24),
    ('S-RAF-EURU', N'rafiq',   N'SellOffer', 'EUR', 'USD',    300,   300,    20,   300,  0.50, N'Open',            19),
    ('S-MEH-GBPU', N'mehedi',  N'SellOffer', 'GBP', 'USD',    200,   200,    20,   200,  0.35, N'Open',            27),
    ('S-FAR-SARA', N'farhana', N'SellOffer', 'SAR', 'AED',   2000,  2000,   100,  2000,  0.30, N'Open',            14),
    ('S-SAD-USDA', N'sadia',   N'SellOffer', 'USD', 'AED',    500,   500,    50,   500,  0.45, N'Open',            31),
    ('S-RAF-USDG', N'rafiq',   N'SellOffer', 'USD', 'GBP',    400,   400,    50,   400,  0.30, N'Open',            23),
    /* Buyer ads (bids) priced in BDT */
    ('B-RAF-USD',  N'rafiq',   N'BuyBid',    'USD', 'BDT',    300,   300,    50,   300, -0.60, N'Open',            24),
    ('B-SAD-USD',  N'sadia',   N'BuyBid',    'USD', 'BDT',   1200,  1200,   100,   800, -0.30, N'Open',            13),
    ('B-MEH-USD',  N'mehedi',  N'BuyBid',    'USD', 'BDT',    500,   500,    50,   500, -0.95, N'Open',             8),
    ('B-TAN-GBP',  N'tanvir',  N'BuyBid',    'GBP', 'BDT',     50,    50,    10,    50, -0.70, N'Open',            12),
    ('B-FAR-EUR',  N'farhana', N'BuyBid',    'EUR', 'BDT',    600,   600,    50,   600, -0.45, N'Open',            17),
    ('B-RAF-SAR',  N'rafiq',   N'BuyBid',    'SAR', 'BDT',   2500,  2500,   100,  2500, -0.35, N'Open',            29),
    ('B-SAD-AED',  N'sadia',   N'BuyBid',    'AED', 'BDT',   3000,  3000,   100,  1500, -0.50, N'Open',            10),
    ('B-MEH-INR',  N'mehedi',  N'BuyBid',    'INR', 'BDT',  50000, 50000,  5000, 50000, -0.40, N'Open',            35),
    ('B-FAR-MYR',  N'farhana', N'BuyBid',    'MYR', 'BDT',   1500,  1500,   100,  1500, -0.30, N'Open',            20),
    ('B-RAF-SGD',  N'rafiq',   N'BuyBid',    'SGD', 'BDT',    400,   400,    50,   400, -0.55, N'Open',             7),
    ('B-ARI-KWD',  N'arif',    N'BuyBid',    'KWD', 'BDT',     60,    60,     5,    60, -0.40, N'Open',            15),
    /* Buyer ads priced in other base currencies */
    ('B-TAN-EURU', N'tanvir',  N'BuyBid',    'EUR', 'USD',    200,   200,    10,   200, -0.55, N'Open',             6),
    ('B-NUS-GBPE', N'nusrat',  N'BuyBid',    'GBP', 'EUR',    150,   150,    10,   150, -0.40, N'Open',            18),
    ('B-IMR-USDA', N'imran',   N'BuyBid',    'USD', 'AED',    800,   800,    50,   800, -0.35, N'Open',            25),
    ('B-ARI-EURG', N'arif',    N'BuyBid',    'EUR', 'GBP',    300,   300,    20,   300, -0.45, N'Open',            30),
    ('B-RAF-USDE', N'rafiq',   N'BuyBid',    'USD', 'EUR',    200,   200,    20,   200, -0.50, N'Open',            22),
    /* Closed history (no escrow) */
    ('H-FAR-USD',  N'farhana', N'SellOffer', 'USD', 'BDT',    500,     0,    50,   500,  0.40, N'Filled',         130),
    ('H-RAF-EUR',  N'rafiq',   N'BuyBid',    'EUR', 'BDT',    100,     0,    20,   100, -0.30, N'Filled',          90),
    ('H-SAD-GBP',  N'sadia',   N'BuyBid',    'GBP', 'BDT',    200,   200,    20,   200, -0.80, N'Cancelled',      100);

CREATE TABLE #OrderMap (SeedKey VARCHAR(20) NOT NULL PRIMARY KEY, OrderId INT NOT NULL);

MERGE dbo.MarketOrders AS target
USING (
    SELECT s.SeedKey, u.UserId, s.Side, s.BaseCcy, s.QuoteCcy, s.TotalQty, s.RemainingQty, s.MinLimit, s.MaxLimit, s.Status,
           DATEADD(HOUR, -s.HoursAgo, GETDATE()) AS CreatedAt,
           CAST(ROUND(b.LastApiRateToBdt / q.LastApiRateToBdt * (1 + s.PctVsApi / 100),
                      CASE WHEN b.LastApiRateToBdt / q.LastApiRateToBdt >= 10 THEN 2
                           WHEN b.LastApiRateToBdt / q.LastApiRateToBdt >= 1  THEN 4 ELSE 6 END) AS DECIMAL(18,6)) AS Rate
    FROM #SeedOrders s
    INNER JOIN dbo.Users u ON u.Username = s.Maker
    INNER JOIN dbo.Currencies b ON b.CurrencyCode = s.BaseCcy
    INNER JOIN dbo.Currencies q ON q.CurrencyCode = s.QuoteCcy
) AS src
ON 1 = 0
WHEN NOT MATCHED THEN
    INSERT (CreatorUserId, OrderSide, BaseCurrency, QuoteCurrency, TotalQuantity, RemainingQuantity,
            MinOrderLimit, MaxOrderLimit, OfferedRate, EscrowLockedAmount, Status, CreatedAt)
    VALUES (src.UserId, src.Side, src.BaseCcy, src.QuoteCcy, src.TotalQty, src.RemainingQty,
            src.MinLimit, src.MaxLimit, src.Rate,
            CASE WHEN src.Status IN (N'Open', N'PartiallyFilled')
                 THEN CASE WHEN src.Side = N'SellOffer' THEN src.RemainingQty
                           ELSE CAST(ROUND(src.RemainingQty * src.Rate, 4) AS DECIMAL(18,4)) END
                 ELSE 0 END,
            src.Status, src.CreatedAt)
OUTPUT src.SeedKey, inserted.OrderId INTO #OrderMap (SeedKey, OrderId);

/* Escrow locked in each wallet = sum of that user's open orders in the escrow currency. */
UPDATE w SET w.EscrowLockedBalance = ISNULL(e.Locked, 0)
FROM dbo.Wallets w
LEFT JOIN (
    SELECT CreatorUserId AS UserId,
           CASE WHEN OrderSide = N'SellOffer' THEN BaseCurrency ELSE QuoteCurrency END AS CurrencyCode,
           SUM(EscrowLockedAmount) AS Locked
    FROM dbo.MarketOrders
    WHERE Status IN (N'Open', N'PartiallyFilled')
    GROUP BY CreatorUserId, CASE WHEN OrderSide = N'SellOffer' THEN BaseCurrency ELSE QuoteCurrency END
) e ON e.UserId = w.UserId AND e.CurrencyCode = w.CurrencyCode;

/* ---------- Executed trades (fill the partially filled / filled orders above) ----------
   QuoteTotal = qty x order rate; the 0.50% fee is paid by the seller in the quote currency. */
INSERT INTO dbo.Trades (OrderId, BuyerUserId, SellerUserId, BaseCurrency, QuoteCurrency, TradedQuantity, AgreedRate,
                        QuoteTotalAmount, PlatformFeeAmount, ExecutedAt)
SELECT m.OrderId,
       CASE WHEN o.OrderSide = N'SellOffer' THEN taker.UserId ELSE o.CreatorUserId END,
       CASE WHEN o.OrderSide = N'SellOffer' THEN o.CreatorUserId ELSE taker.UserId END,
       o.BaseCurrency, o.QuoteCurrency, t.Qty, o.OfferedRate,
       CAST(ROUND(t.Qty * o.OfferedRate, 4) AS DECIMAL(18,4)),
       CAST(ROUND(t.Qty * o.OfferedRate * 0.005, 4) AS DECIMAL(18,4)),
       DATEADD(HOUR, -t.HoursAgo, GETDATE())
FROM (VALUES
    ('S-TAN-USD', N'rafiq',   200, 24),
    ('S-MEH-USD', N'sadia',   150, 10),
    ('S-SAD-EUR', N'farhana', 200, 20),
    ('S-IMR-SAR', N'mehedi',  800, 48),
    ('H-FAR-USD', N'rafiq',   300, 120),
    ('H-FAR-USD', N'mehedi',  200, 100),
    ('H-RAF-EUR', N'nusrat',  100, 80)
) t (SeedKey, Taker, Qty, HoursAgo)
INNER JOIN #OrderMap m ON m.SeedKey = t.SeedKey
INNER JOIN dbo.MarketOrders o ON o.OrderId = m.OrderId
INNER JOIN dbo.Users taker ON taker.Username = t.Taker;

DROP TABLE #OrderMap;
DROP TABLE #SeedOrders;
GO

/* ---------- Deposit requests (2 pending for the admin queue + reviewed history) ---------- */
DECLARE @admin INT = (SELECT UserId FROM dbo.Users WHERE Username = N'admin');

INSERT INTO dbo.DepositRequests (UserId, CurrencyCode, Amount, PaymentMethod, ReferenceNo, Status, ReviewedByAdminId, AdminNote, RequestedAt, ReviewedAt)
SELECT u.UserId, v.Ccy, v.Amount, v.Method, v.Ref, v.Status,
       CASE WHEN v.Status = N'Pending' THEN NULL ELSE @admin END, v.Note,
       DATEADD(HOUR, -v.HoursAgo, GETDATE()),
       CASE WHEN v.Status = N'Pending' THEN NULL ELSE DATEADD(HOUR, -v.HoursAgo + 2, GETDATE()) END
FROM (VALUES
    (N'rafiq',   'BDT',  50000.0000, N'bKash',         N'BKS-7F3K92QX',       N'Pending',  CAST(NULL AS NVARCHAR(200)), 5),
    (N'nusrat',  'EUR',   1000.0000, N'Bank Transfer', N'SEPA-20261203-0042', N'Pending',  NULL, 2),
    (N'farhana', 'BDT', 100000.0000, N'Nagad',         N'NGD-55120931',       N'Approved', N'Verified with Nagad statement', 140),
    (N'imran',   'AED',   5000.0000, N'Bank Transfer', N'ENBD-TRX-778201',    N'Approved', N'Wire received', 96),
    (N'mehedi',  'USD',    300.0000, N'Card',          N'CARD-0091-4471',     N'Rejected', N'Reference not found', 60)
) v (Username, Ccy, Amount, Method, Ref, Status, Note, HoursAgo)
INNER JOIN dbo.Users u ON u.Username = v.Username;

/* ---------- Withdrawals ---------- */
INSERT INTO dbo.Withdrawals (UserId, CurrencyCode, Amount, Destination, Status, CreatedAt)
SELECT u.UserId, v.Ccy, v.Amount, v.Destination, N'Completed', DATEADD(HOUR, -v.HoursAgo, GETDATE())
FROM (VALUES
    (N'rafiq',  'BDT', 15000.0000, N'bKash 017****1111',      50),
    (N'tanvir', 'USD',   200.0000, N'Chase Bank ****4821',    100),
    (N'imran',  'AED',  2000.0000, N'Emirates NBD ****9930',   70)
) v (Username, Ccy, Amount, Destination, HoursAgo)
INNER JOIN dbo.Users u ON u.Username = v.Username;

/* ---------- Target watchers ---------- */
INSERT INTO dbo.TargetWatchers (UserId, BaseCurrency, QuoteCurrency, Direction, TargetRate, Amount, Status)
SELECT u.UserId, v.BaseCcy, v.QuoteCcy, v.Direction, v.TargetRate, v.Amount, N'Watching'
FROM (VALUES
    (N'rafiq',   'USD', 'BDT', N'BuyBelow',  121.000000, 500.0000),
    (N'farhana', 'GBP', 'BDT', N'BuyBelow',  158.000000, 200.0000),
    (N'tanvir',  'EUR', 'USD', N'SellAbove',   1.120000, 300.0000)
) v (Username, BaseCcy, QuoteCcy, Direction, TargetRate, Amount)
INNER JOIN dbo.Users u ON u.Username = v.Username;
GO

/* ---------- Rate history: 30 prior days + today, for the trend charts ----------
   Demo history is a smooth deterministic wiggle (about ±1.5%) around the seeded rate;
   every live API fetch then upserts one real snapshot per currency per day. */
;WITH Days AS (
    SELECT TOP (30) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS d FROM sys.all_objects
)
INSERT INTO dbo.CurrencyRateHistory (CurrencyCode, RateDate, RateToBdt)
SELECT c.CurrencyCode,
       DATEADD(DAY, -Days.d, CAST(GETDATE() AS DATE)),
       CASE WHEN c.CurrencyCode = 'BDT' THEN 1
            ELSE CAST(c.LastApiRateToBdt * (1
                     + 0.0080 * SIN((Days.d + ASCII(c.CurrencyCode)) * 0.55)
                     + 0.0045 * SIN(Days.d * 1.7 + ASCII(SUBSTRING(c.CurrencyCode, 2, 1)))
                     - 0.0004 * Days.d) AS DECIMAL(18,6)) END
FROM dbo.Currencies c CROSS JOIN Days;

INSERT INTO dbo.CurrencyRateHistory (CurrencyCode, RateDate, RateToBdt)
SELECT CurrencyCode, CAST(GETDATE() AS DATE), LastApiRateToBdt FROM dbo.Currencies;
GO

/* ---------- Audit feed ---------- */
INSERT INTO dbo.AuditLogs (Actor, Action, Level, CreatedAt) VALUES
    (N'system',  N'EdgeTrade platform initialised with 60 currency corridors',              N'info',    DATEADD(HOUR, -150, GETDATE())),
    (N'admin',   N'Approved deposit NGD-55120931: credited 100,000.00 BDT to farhana',       N'success', DATEADD(HOUR, -138, GETDATE())),
    (N'rafiq',   N'Bought 300.00 USD from farhana on USD/BDT',                              N'info',    DATEADD(HOUR, -120, GETDATE())),
    (N'mehedi',  N'Bought 200.00 USD from farhana on USD/BDT',                              N'info',    DATEADD(HOUR, -100, GETDATE())),
    (N'admin',   N'Approved deposit ENBD-TRX-778201: credited 5,000.00 AED to imran',        N'success', DATEADD(HOUR, -94, GETDATE())),
    (N'nusrat',  N'Sold 100.00 EUR to rafiq on EUR/BDT',                                    N'info',    DATEADD(HOUR, -80, GETDATE())),
    (N'admin',   N'Rejected deposit CARD-0091-4471 for mehedi (reference not found)',        N'error',   DATEADD(HOUR, -58, GETDATE())),
    (N'rafiq',   N'Withdrew 15,000.00 BDT to bKash 017****1111',                             N'info',    DATEADD(HOUR, -50, GETDATE())),
    (N'mehedi',  N'Bought 800.00 SAR from imran on SAR/BDT',                                N'info',    DATEADD(HOUR, -48, GETDATE())),
    (N'rafiq',   N'Bought 200.00 USD from tanvir on USD/BDT',                               N'info',    DATEADD(HOUR, -24, GETDATE())),
    (N'farhana', N'Bought 200.00 EUR from sadia on EUR/BDT',                                N'info',    DATEADD(HOUR, -20, GETDATE())),
    (N'sadia',   N'Bought 150.00 USD from mehedi on USD/BDT',                               N'info',    DATEADD(HOUR, -10, GETDATE())),
    (N'rafiq',   N'Requested a deposit of 50,000.00 BDT via bKash',                          N'warning', DATEADD(HOUR, -5, GETDATE())),
    (N'nusrat',  N'Requested a deposit of 1,000.00 EUR via Bank Transfer',                   N'warning', DATEADD(HOUR, -2, GETDATE()));
GO

/* ---------- Summary ---------- */
SELECT 'Currencies' AS TableName, COUNT(*) AS [Rows] FROM dbo.Currencies
UNION ALL SELECT 'Users',               COUNT(*) FROM dbo.Users
UNION ALL SELECT 'Wallets',             COUNT(*) FROM dbo.Wallets
UNION ALL SELECT 'MarketOrders',        COUNT(*) FROM dbo.MarketOrders
UNION ALL SELECT 'Trades',              COUNT(*) FROM dbo.Trades
UNION ALL SELECT 'DepositRequests',     COUNT(*) FROM dbo.DepositRequests
UNION ALL SELECT 'Withdrawals',         COUNT(*) FROM dbo.Withdrawals
UNION ALL SELECT 'TargetWatchers',      COUNT(*) FROM dbo.TargetWatchers
UNION ALL SELECT 'PlatformSettings',    COUNT(*) FROM dbo.PlatformSettings
UNION ALL SELECT 'CurrencyRateHistory', COUNT(*) FROM dbo.CurrencyRateHistory
UNION ALL SELECT 'AuditLogs',           COUNT(*) FROM dbo.AuditLogs;
GO
