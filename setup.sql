/* =====================================================================
   EdgeTrade — P2P Foreign Exchange Marketplace
   Database setup script for SQL Server LocalDB ((localdb)\MSSQLLocalDB)

   Run:  sqlcmd -S "(localdb)\MSSQLLocalDB" -i setup.sql

   WARNING: Re-running this script DROPS and recreates every EdgeTrade
   table and reseeds the demo data. All existing data is lost.

   Seeded logins (password for all accounts: 1234)
     admin  (Admin,  base BDT)
     rafiq  (Trader, base BDT)
     tanvir (Trader, base USD)
     nusrat (Trader, base EUR)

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
    CONSTRAINT CK_Trades_NoSelfTrade CHECK (BuyerUserId <> SellerUserId)
);
GO

CREATE INDEX IX_Trades_Buyer  ON dbo.Trades (BuyerUserId, ExecutedAt);
CREATE INDEX IX_Trades_Seller ON dbo.Trades (SellerUserId, ExecutedAt);
CREATE INDEX IX_Trades_Pair   ON dbo.Trades (BaseCurrency, QuoteCurrency, ExecutedAt);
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

/* =====================================================================
   SEED DATA
   ===================================================================== */

INSERT INTO dbo.Currencies (CurrencyCode, CurrencyName, Symbol, LastApiRateToBdt, IsActive) VALUES
    ('BDT', N'Bangladeshi Taka', N'৳',   1.000000, 1),
    ('USD', N'US Dollar',        N'$', 122.000000, 1),
    ('EUR', N'Euro',             N'€', 132.500000, 1),
    ('GBP', N'British Pound',    N'£', 155.000000, 1),
    ('SAR', N'Saudi Riyal',      N'﷼',  32.530000, 1);
GO

INSERT INTO dbo.PlatformSettings (SettingId, MaxPriceBandPct, PlatformFeePct, DailyLimitBdt, TotalEarnedFeesBdt)
VALUES (1, 5.00, 0.50, 500000.00, 418.25);
GO

/* SHA-256('1234') lowercase hex */
DECLARE @pwd NVARCHAR(64) = N'03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4';

INSERT INTO dbo.Users (FullName, Username, PasswordHash, Email, Phone, Role, Status, BaseCurrency, CreatedAt) VALUES
    (N'Platform Administrator', N'admin',  @pwd, N'admin@edgetrade.local',  N'+8801700000000', N'Admin',  N'Active', 'BDT', DATEADD(DAY, -30, GETDATE())),
    (N'Rafiqul Islam',          N'rafiq',  @pwd, N'rafiq@edgetrade.local',  N'+8801711111111', N'Trader', N'Active', 'BDT', DATEADD(DAY, -20, GETDATE())),
    (N'Tanvir Ahmed',           N'tanvir', @pwd, N'tanvir@edgetrade.local', N'+8801722222222', N'Trader', N'Active', 'USD', DATEADD(DAY, -15, GETDATE())),
    (N'Nusrat Jahan',           N'nusrat', @pwd, N'nusrat@edgetrade.local', N'+8801733333333', N'Trader', N'Active', 'EUR', DATEADD(DAY, -10, GETDATE()));
GO

DECLARE @admin  INT = (SELECT UserId FROM dbo.Users WHERE Username = N'admin');
DECLARE @rafiq  INT = (SELECT UserId FROM dbo.Users WHERE Username = N'rafiq');
DECLARE @tanvir INT = (SELECT UserId FROM dbo.Users WHERE Username = N'tanvir');
DECLARE @nusrat INT = (SELECT UserId FROM dbo.Users WHERE Username = N'nusrat');

/* Wallets: one per user per active currency.
   EscrowLockedBalance equals the sum of EscrowLockedAmount of that user's open orders
   in that currency (SellOffer -> BaseCurrency qty, BuyBid -> QuoteCurrency qty*rate). */
INSERT INTO dbo.Wallets (UserId, CurrencyCode, AvailableBalance, EscrowLockedBalance) VALUES
    (@admin,  'BDT',      0.0000,     0.0000),
    (@admin,  'USD',      0.0000,     0.0000),
    (@admin,  'EUR',      0.0000,     0.0000),
    (@admin,  'GBP',      0.0000,     0.0000),
    (@admin,  'SAR',      0.0000,     0.0000),

    (@rafiq,  'BDT', 250000.0000, 36450.0000),  -- order: BuyBid  300 USD/BDT @ 121.50
    (@rafiq,  'USD',    200.0000,     0.0000),  -- bought in seed trade
    (@rafiq,  'EUR',      0.0000,     0.0000),
    (@rafiq,  'GBP',     50.0000,   150.0000),  -- order: SellOffer 150 GBP/BDT
    (@rafiq,  'SAR',      0.0000,     0.0000),

    (@tanvir, 'BDT',   8977.5000, 15400.0000),  -- order: BuyBid  100 GBP/BDT @ 154.00
    (@tanvir, 'USD',   3000.0000,  1016.0000),  -- SellOffer 800 USD/BDT + BuyBid 200 EUR/USD @ 1.08 (216)
    (@tanvir, 'EUR',      0.0000,     0.0000),
    (@tanvir, 'GBP',      0.0000,     0.0000),
    (@tanvir, 'SAR',      0.0000,     0.0000),

    (@nusrat, 'BDT',  10000.0000,     0.0000),
    (@nusrat, 'USD',    500.0000,   250.0000),  -- order: SellOffer 250 USD/EUR
    (@nusrat, 'EUR',   1500.0000,   400.0000),  -- order: SellOffer 400 EUR/BDT
    (@nusrat, 'GBP',      0.0000,     0.0000),
    (@nusrat, 'SAR',      0.0000,     0.0000);

/* Market orders (all within ±5% of the seeded benchmark cross rates) */
DECLARE @tanvirUsdSell INT;

INSERT INTO dbo.MarketOrders
    (CreatorUserId, OrderSide, BaseCurrency, QuoteCurrency, TotalQuantity, RemainingQuantity,
     MinOrderLimit, MaxOrderLimit, OfferedRate, EscrowLockedAmount, Status, CreatedAt)
VALUES
    (@tanvir, N'SellOffer', 'USD', 'BDT', 1000.0000, 800.0000, 50.0000, 500.0000, 122.500000,   800.0000, N'PartiallyFilled', DATEADD(DAY, -3, GETDATE()));
SET @tanvirUsdSell = CAST(SCOPE_IDENTITY() AS INT);

INSERT INTO dbo.MarketOrders
    (CreatorUserId, OrderSide, BaseCurrency, QuoteCurrency, TotalQuantity, RemainingQuantity,
     MinOrderLimit, MaxOrderLimit, OfferedRate, EscrowLockedAmount, Status, CreatedAt)
VALUES
    (@nusrat, N'SellOffer', 'EUR', 'BDT',  400.0000, 400.0000, 20.0000, 400.0000, 133.000000,   400.0000, N'Open', DATEADD(DAY, -2, GETDATE())),
    (@rafiq,  N'SellOffer', 'GBP', 'BDT',  150.0000, 150.0000, 10.0000, 150.0000, 156.000000,   150.0000, N'Open', DATEADD(DAY, -2, GETDATE())),
    (@nusrat, N'SellOffer', 'USD', 'EUR',  250.0000, 250.0000, 25.0000, 250.0000,   0.925000,   250.0000, N'Open', DATEADD(DAY, -1, GETDATE())),
    (@rafiq,  N'BuyBid',    'USD', 'BDT',  300.0000, 300.0000, 50.0000, 300.0000, 121.500000, 36450.0000, N'Open', DATEADD(DAY, -1, GETDATE())),
    (@tanvir, N'BuyBid',    'GBP', 'BDT',  100.0000, 100.0000, 10.0000, 100.0000, 154.000000, 15400.0000, N'Open', DATEADD(HOUR, -12, GETDATE())),
    (@tanvir, N'BuyBid',    'EUR', 'USD',  200.0000, 200.0000, 10.0000, 200.0000,   1.080000,   216.0000, N'Open', DATEADD(HOUR, -6, GETDATE()));

/* One executed trade: rafiq bought 200 USD from tanvir's sell offer @ 122.50 BDT.
   Quote total 24,500 BDT; 0.50% fee (122.50 BDT) deducted from seller proceeds. */
INSERT INTO dbo.Trades
    (OrderId, BuyerUserId, SellerUserId, BaseCurrency, QuoteCurrency, TradedQuantity, AgreedRate,
     QuoteTotalAmount, PlatformFeeAmount, ExecutedAt)
VALUES
    (@tanvirUsdSell, @rafiq, @tanvir, 'USD', 'BDT', 200.0000, 122.500000, 24500.0000, 122.5000, DATEADD(DAY, -1, GETDATE()));

/* Pending deposit requests awaiting admin approval */
INSERT INTO dbo.DepositRequests (UserId, CurrencyCode, Amount, PaymentMethod, ReferenceNo, Status, RequestedAt) VALUES
    (@rafiq,  'BDT', 50000.0000, N'bKash',         N'BKS-7F3K92QX',       N'Pending', DATEADD(HOUR, -5, GETDATE())),
    (@nusrat, 'EUR',  1000.0000, N'Bank Transfer', N'SEPA-20261203-0042', N'Pending', DATEADD(HOUR, -2, GETDATE()));

/* Target watcher: rafiq wants to buy 500 USD if it drops below 121.00 BDT */
INSERT INTO dbo.TargetWatchers (UserId, BaseCurrency, QuoteCurrency, Direction, TargetRate, Amount, Status) VALUES
    (@rafiq, 'USD', 'BDT', N'BuyBelow', 121.000000, 500.0000, N'Watching');
GO

/* Demo rate history: 7 prior days around the seeded rates (deterministic ±0.6% wiggle)
   so the 7-day trend chart has data before the first live fetch. Live fetches then
   upsert one real snapshot per currency per day. */
;WITH Days AS (SELECT d FROM (VALUES (1),(2),(3),(4),(5),(6),(7)) v(d))
INSERT INTO dbo.CurrencyRateHistory (CurrencyCode, RateDate, RateToBdt)
SELECT c.CurrencyCode,
       DATEADD(DAY, -Days.d, CAST(GETDATE() AS DATE)),
       CASE WHEN c.CurrencyCode = 'BDT' THEN 1
            ELSE CAST(c.LastApiRateToBdt * (1 + ((Days.d * 7 + ASCII(c.CurrencyCode)) % 13 - 6) / 1000.0) AS DECIMAL(18,6)) END
FROM dbo.Currencies c CROSS JOIN Days;

INSERT INTO dbo.CurrencyRateHistory (CurrencyCode, RateDate, RateToBdt)
SELECT CurrencyCode, CAST(GETDATE() AS DATE), LastApiRateToBdt FROM dbo.Currencies;
GO

/* ---------- Summary ---------- */
SELECT 'Currencies' AS TableName, COUNT(*) AS [Rows] FROM dbo.Currencies
UNION ALL SELECT 'Users',            COUNT(*) FROM dbo.Users
UNION ALL SELECT 'Wallets',          COUNT(*) FROM dbo.Wallets
UNION ALL SELECT 'MarketOrders',     COUNT(*) FROM dbo.MarketOrders
UNION ALL SELECT 'Trades',           COUNT(*) FROM dbo.Trades
UNION ALL SELECT 'DepositRequests',  COUNT(*) FROM dbo.DepositRequests
UNION ALL SELECT 'TargetWatchers',   COUNT(*) FROM dbo.TargetWatchers
UNION ALL SELECT 'PlatformSettings', COUNT(*) FROM dbo.PlatformSettings
UNION ALL SELECT 'CurrencyRateHistory', COUNT(*) FROM dbo.CurrencyRateHistory;
GO
