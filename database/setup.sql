/* =====================================================================
   EdgeTrade - database setup
   Creates EdgeTradeDB from scratch with 9 tables and demo data.
   Run it in SSMS or Visual Studio (SQL Server Object Explorer) against
   (localdb)\MSSQLLocalDB. Every demo account uses the password: 1234
   ===================================================================== */

SET QUOTED_IDENTIFIER ON; /* needed by the unique index on Trades.BkashTrxId */
GO

USE master;
GO

IF DB_ID('EdgeTradeDB') IS NOT NULL
BEGIN
    ALTER DATABASE EdgeTradeDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE EdgeTradeDB;
END
GO

CREATE DATABASE EdgeTradeDB;
GO

USE EdgeTradeDB;
GO

/* 1. Currencies: the live rate is stored as "BDT value of 1 unit". */
CREATE TABLE dbo.Currencies
(
    CurrencyCode  CHAR(3)        NOT NULL PRIMARY KEY,
    CurrencyName  NVARCHAR(50)   NOT NULL,
    RateToBdt     DECIMAL(18,6)  NOT NULL CHECK (RateToBdt > 0),
    UpdatedAt     DATETIME       NOT NULL DEFAULT GETDATE()
);

/* 2. Users: traders and admins. BaseCurrency is the currency the marketplace is priced in. */
CREATE TABLE dbo.Users
(
    UserId        INT IDENTITY(1,1) PRIMARY KEY,
    FullName      NVARCHAR(100)  NOT NULL,
    Username      NVARCHAR(30)   NOT NULL UNIQUE,
    Email         NVARCHAR(100)  NOT NULL UNIQUE,
    PasswordHash  CHAR(64)       NOT NULL,
    Role          NVARCHAR(10)   NOT NULL DEFAULT 'Trader' CHECK (Role IN ('Trader', 'Admin')),
    Status        NVARCHAR(10)   NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active', 'Frozen')),
    BaseCurrency  CHAR(3)        NOT NULL DEFAULT 'BDT' REFERENCES dbo.Currencies(CurrencyCode),
    BkashNumber   NVARCHAR(11)   NULL     /* where buyers send bKash payments; empty = cannot be paid by bKash */
                  CHECK (BkashNumber LIKE '01[3-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    CreatedAt     DATETIME       NOT NULL DEFAULT GETDATE()
);

/* 3. Wallets: one per user per currency. Escrow is money that is locked and cannot be spent. */
CREATE TABLE dbo.Wallets
(
    WalletId          INT IDENTITY(1,1) PRIMARY KEY,
    UserId            INT            NOT NULL REFERENCES dbo.Users(UserId),
    CurrencyCode      CHAR(3)        NOT NULL REFERENCES dbo.Currencies(CurrencyCode),
    AvailableBalance  DECIMAL(18,6)  NOT NULL DEFAULT 0 CHECK (AvailableBalance >= 0),
    EscrowBalance     DECIMAL(18,6)  NOT NULL DEFAULT 0 CHECK (EscrowBalance >= 0),
    CONSTRAINT UQ_Wallets_User_Currency UNIQUE (UserId, CurrencyCode)
);

/* 4. Orders (ads): 'Sell' = I sell the Currency, 'Buy' = I buy the Currency.
      Prices are in PriceCurrency. EscrowAmount is what this ad still has locked. */
CREATE TABLE dbo.Orders
(
    OrderId            INT IDENTITY(1,1) PRIMARY KEY,
    UserId             INT            NOT NULL REFERENCES dbo.Users(UserId),
    Side               NVARCHAR(4)    NOT NULL CHECK (Side IN ('Sell', 'Buy')),
    Currency           CHAR(3)        NOT NULL REFERENCES dbo.Currencies(CurrencyCode),
    PriceCurrency      CHAR(3)        NOT NULL REFERENCES dbo.Currencies(CurrencyCode),
    Quantity           DECIMAL(18,4)  NOT NULL CHECK (Quantity > 0),
    RemainingQuantity  DECIMAL(18,4)  NOT NULL CHECK (RemainingQuantity >= 0),
    Price              DECIMAL(18,6)  NOT NULL CHECK (Price > 0),
    EscrowAmount       DECIMAL(18,6)  NOT NULL DEFAULT 0 CHECK (EscrowAmount >= 0),
    Status             NVARCHAR(10)   NOT NULL DEFAULT 'Open' CHECK (Status IN ('Open', 'Filled', 'Cancelled')),
    CreatedAt          DATETIME       NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_Orders_TwoCurrencies CHECK (Currency <> PriceCurrency)
);

/* 5. Trades: created when someone takes an ad. Money is held by EdgeTrade until
      the seller confirms the payment and an admin approves it.
      AwaitingSeller -> AwaitingAdmin -> Completed   (or Rejected = everyone refunded)
      If the buyer pays by bKash, the money goes to the seller outside EdgeTrade,
      so only the seller's side is held and the transaction ID is saved here. */
CREATE TABLE dbo.Trades
(
    TradeId        INT IDENTITY(1,1) PRIMARY KEY,
    OrderId        INT            NOT NULL REFERENCES dbo.Orders(OrderId),
    BuyerId        INT            NOT NULL REFERENCES dbo.Users(UserId),
    SellerId       INT            NOT NULL REFERENCES dbo.Users(UserId),
    Currency       CHAR(3)        NOT NULL REFERENCES dbo.Currencies(CurrencyCode),
    PriceCurrency  CHAR(3)        NOT NULL REFERENCES dbo.Currencies(CurrencyCode),
    Quantity       DECIMAL(18,4)  NOT NULL CHECK (Quantity > 0),
    Price          DECIMAL(18,6)  NOT NULL CHECK (Price > 0),
    Total          DECIMAL(18,6)  NOT NULL CHECK (Total > 0),
    Fee            DECIMAL(18,6)  NOT NULL DEFAULT 0 CHECK (Fee >= 0),
    Status         NVARCHAR(16)   NOT NULL DEFAULT 'AwaitingSeller'
                   CHECK (Status IN ('AwaitingSeller', 'AwaitingAdmin', 'Completed', 'Rejected')),
    CreatedAt      DATETIME       NOT NULL DEFAULT GETDATE(),
    ReviewedAt     DATETIME       NULL,
    PaymentMethod  NVARCHAR(10)   NOT NULL DEFAULT 'Wallet' CHECK (PaymentMethod IN ('Wallet', 'bKash')),
    BkashTrxId     NVARCHAR(10)   NULL,   /* bKash trades only */
    CONSTRAINT CK_Trades_Bkash CHECK (PaymentMethod = 'Wallet' OR (PriceCurrency = 'BDT' AND BkashTrxId IS NOT NULL)),
    CONSTRAINT CK_Trades_NoSelfTrade CHECK (BuyerId <> SellerId)
);

/* The same bKash payment can never be used for two trades. */
CREATE UNIQUE INDEX UX_Trades_BkashTrxId ON dbo.Trades (BkashTrxId) WHERE BkashTrxId IS NOT NULL;

/* 6. Deposits wait for an admin before the money reaches the wallet. Withdrawals are instant. */
CREATE TABLE dbo.Transfers
(
    TransferId    INT IDENTITY(1,1) PRIMARY KEY,
    UserId        INT            NOT NULL REFERENCES dbo.Users(UserId),
    Type          NVARCHAR(10)   NOT NULL CHECK (Type IN ('Deposit', 'Withdraw')),
    CurrencyCode  CHAR(3)        NOT NULL REFERENCES dbo.Currencies(CurrencyCode),
    Amount        DECIMAL(18,4)  NOT NULL CHECK (Amount > 0),
    Method        NVARCHAR(30)   NOT NULL,
    Reference     NVARCHAR(60)   NOT NULL,
    Status        NVARCHAR(10)   NOT NULL DEFAULT 'Pending' CHECK (Status IN ('Pending', 'Approved', 'Rejected', 'Completed')),
    CreatedAt     DATETIME       NOT NULL DEFAULT GETDATE()
);

/* 7. One rate snapshot per currency per day, for the Analytics chart.
      Every time live rates are loaded, today's row is updated. */
CREATE TABLE dbo.RateHistory
(
    CurrencyCode  CHAR(3)        NOT NULL REFERENCES dbo.Currencies(CurrencyCode),
    RateDate      DATE           NOT NULL,
    RateToBdt     DECIMAL(18,6)  NOT NULL CHECK (RateToBdt > 0),
    CONSTRAINT PK_RateHistory PRIMARY KEY (CurrencyCode, RateDate)
);

/* 8. Platform settings: always exactly one row. */
CREATE TABLE dbo.Settings
(
    SettingId       INT            NOT NULL PRIMARY KEY CHECK (SettingId = 1),
    PriceBandPct    DECIMAL(5,2)   NOT NULL CHECK (PriceBandPct > 0 AND PriceBandPct <= 50),
    FeePct          DECIMAL(5,2)   NOT NULL CHECK (FeePct >= 0 AND FeePct <= 10),
    FeesEarnedBdt   DECIMAL(18,6)  NOT NULL DEFAULT 0
);

/* 9. Ratings: after a completed trade, the buyer and the seller can rate each other once (1 to 5). */
CREATE TABLE dbo.Ratings
(
    TradeId      INT  NOT NULL REFERENCES dbo.Trades(TradeId),
    RaterId      INT  NOT NULL REFERENCES dbo.Users(UserId),
    RatedUserId  INT  NOT NULL REFERENCES dbo.Users(UserId),
    Stars        INT  NOT NULL CHECK (Stars BETWEEN 1 AND 5),
    CONSTRAINT PK_Ratings PRIMARY KEY (TradeId, RaterId)
);
GO

/* ---------------------------------------------------------------------
   Demo data
   --------------------------------------------------------------------- */
INSERT INTO dbo.Currencies (CurrencyCode, CurrencyName, RateToBdt) VALUES
    ('BDT', N'Bangladeshi Taka',    1.000000),
    ('USD', N'US Dollar',         124.823133),
    ('EUR', N'Euro',              135.070675),
    ('GBP', N'British Pound',     161.919129),
    ('SAR', N'Saudi Riyal',        33.286169),
    ('AED', N'UAE Dirham',         33.988600),
    ('INR', N'Indian Rupee',        1.340925),
    ('MYR', N'Malaysian Ringgit',  29.948673);

INSERT INTO dbo.Settings (SettingId, PriceBandPct, FeePct, FeesEarnedBdt) VALUES (1, 5.00, 0.50, 0);

/* 31 days of demo rate history: each currency drifts gently around today's rate. */
WITH Days AS (SELECT 0 AS d UNION ALL SELECT d + 1 FROM Days WHERE d < 30)
INSERT INTO dbo.RateHistory (CurrencyCode, RateDate, RateToBdt)
SELECT c.CurrencyCode,
       DATEADD(DAY, -Days.d, CAST(GETDATE() AS DATE)),
       CASE WHEN c.CurrencyCode = 'BDT' THEN 1
            ELSE CAST(c.RateToBdt * (1
                     + 0.0080 * SIN((Days.d + ASCII(c.CurrencyCode)) * 0.55)
                     + 0.0045 * SIN(Days.d * 1.7 + ASCII(SUBSTRING(c.CurrencyCode, 2, 1)))
                     - 0.0004 * Days.d) AS DECIMAL(18,6)) END
FROM dbo.Currencies c CROSS JOIN Days;

/* SHA-256 of '1234' */
DECLARE @pwd CHAR(64) = '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4';

INSERT INTO dbo.Users (FullName, Username, Email, PasswordHash, Role, BaseCurrency) VALUES
    (N'Platform Administrator', N'admin',   N'admin@edgetrade.local',   @pwd, 'Admin',  'BDT'),
    (N'Rafiqul Islam',          N'rafiq',   N'rafiq@edgetrade.local',   @pwd, 'Trader', 'BDT'),
    (N'Tanvir Ahmed',           N'tanvir',  N'tanvir@edgetrade.local',  @pwd, 'Trader', 'BDT'),
    (N'Nusrat Jahan',           N'nusrat',  N'nusrat@edgetrade.local',  @pwd, 'Trader', 'EUR'),
    (N'Farhana Kabir',          N'farhana', N'farhana@edgetrade.local', @pwd, 'Trader', 'BDT'),
    (N'Mehedi Hasan',           N'mehedi',  N'mehedi@edgetrade.local',  @pwd, 'Trader', 'BDT'),
    (N'Arif Hossain',           N'arif',    N'arif@edgetrade.local',    @pwd, 'Trader', 'GBP');

/* Made-up bKash numbers for the demo traders: 01700000002, 01700000003 ... */
UPDATE dbo.Users SET BkashNumber = CONCAT('0170000000', UserId) WHERE Role = 'Trader';

/* Every user gets a wallet in every currency. */
INSERT INTO dbo.Wallets (UserId, CurrencyCode)
SELECT u.UserId, c.CurrencyCode FROM dbo.Users u CROSS JOIN dbo.Currencies c;

/* Starting balances for the traders. */
UPDATE w SET AvailableBalance = v.Amount
FROM dbo.Wallets w
JOIN dbo.Users u ON u.UserId = w.UserId
JOIN (VALUES
    ('rafiq',   'BDT', 250000), ('rafiq',   'USD', 1200), ('rafiq',   'EUR', 300),
    ('tanvir',  'BDT', 180000), ('tanvir',  'USD', 2500), ('tanvir',  'SAR', 900),
    ('nusrat',  'BDT',  90000), ('nusrat',  'EUR', 1800), ('nusrat',  'USD', 400),
    ('farhana', 'BDT', 320000), ('farhana', 'USD', 3000), ('farhana', 'GBP', 500),
    ('mehedi',  'BDT', 150000), ('mehedi',  'USD', 1500), ('mehedi',  'AED', 2000),
    ('arif',    'BDT',  60000), ('arif',    'GBP', 1400), ('arif',    'MYR', 1500), ('arif', 'USD', 600)
) v (Username, Code, Amount) ON v.Username = u.Username AND v.Code = w.CurrencyCode;
GO

/* Open ads, priced in BDT. A sell ad locks the currency being sold;
   a buy ad locks Quantity x Price of the price currency. */
CREATE TABLE #Ads (Username NVARCHAR(30), Side NVARCHAR(4), Currency CHAR(3), PriceCurrency CHAR(3), Quantity DECIMAL(18,4), Price DECIMAL(18,6));
INSERT INTO #Ads VALUES
    ('mehedi',  'Sell', 'USD', 'BDT',  350, 125.01),
    ('tanvir',  'Sell', 'USD', 'BDT',  800, 125.26),
    ('farhana', 'Sell', 'USD', 'BDT', 1000, 125.57),
    ('nusrat',  'Sell', 'EUR', 'BDT',  600, 135.40),
    ('arif',    'Sell', 'GBP', 'BDT',  400, 162.30),
    ('tanvir',  'Sell', 'SAR', 'BDT',  500,  33.40),
    ('mehedi',  'Sell', 'AED', 'BDT',  900,  34.05),
    ('arif',    'Sell', 'MYR', 'BDT',  700,  30.10),
    ('farhana', 'Buy',  'USD', 'BDT',  500, 124.40),
    ('rafiq',   'Buy',  'USD', 'BDT',  300, 124.10),
    ('mehedi',  'Buy',  'EUR', 'BDT',  250, 134.60),
    ('farhana', 'Buy',  'GBP', 'BDT',  200, 161.20),
    ('nusrat',  'Sell', 'USD', 'EUR',  200,   0.93),
    ('arif',    'Sell', 'USD', 'GBP',  300,   0.78);

INSERT INTO dbo.Orders (UserId, Side, Currency, PriceCurrency, Quantity, RemainingQuantity, Price, EscrowAmount)
SELECT u.UserId, a.Side, a.Currency, a.PriceCurrency, a.Quantity, a.Quantity, a.Price,
       CASE WHEN a.Side = 'Sell' THEN a.Quantity ELSE a.Quantity * a.Price END
FROM #Ads a JOIN dbo.Users u ON u.Username = a.Username;

/* Move each ad's escrow from Available to Escrow in the owner's wallet. */
UPDATE w SET AvailableBalance = w.AvailableBalance - x.Amount,
             EscrowBalance    = w.EscrowBalance + x.Amount
FROM dbo.Wallets w
JOIN (SELECT UserId,
             CASE WHEN Side = 'Sell' THEN Currency ELSE PriceCurrency END AS Code,
             SUM(EscrowAmount) AS Amount
      FROM dbo.Orders GROUP BY UserId, CASE WHEN Side = 'Sell' THEN Currency ELSE PriceCurrency END) x
  ON x.UserId = w.UserId AND x.Code = w.CurrencyCode;
DROP TABLE #Ads;
GO

/* A few completed trades for the history and dashboard (money already settled). */
INSERT INTO dbo.Trades (OrderId, BuyerId, SellerId, Currency, PriceCurrency, Quantity, Price, Total, Fee, Status, CreatedAt, ReviewedAt)
SELECT o.OrderId, b.UserId, o.UserId, o.Currency, o.PriceCurrency, t.Qty, o.Price, t.Qty * o.Price,
       ROUND(t.Qty * o.Price * 0.005, 6), 'Completed', DATEADD(DAY, -t.DaysAgo, GETDATE()), DATEADD(DAY, -t.DaysAgo, GETDATE())
FROM (VALUES ('mehedi', 'USD', 'rafiq', 100, 6), ('tanvir', 'SAR', 'rafiq', 200, 4), ('nusrat', 'EUR', 'farhana', 150, 2)) t (Seller, Code, Buyer, Qty, DaysAgo)
JOIN dbo.Users s ON s.Username = t.Seller
JOIN dbo.Users b ON b.Username = t.Buyer
JOIN dbo.Orders o ON o.UserId = s.UserId AND o.Currency = t.Code AND o.Side = 'Sell' AND o.PriceCurrency = 'BDT';

UPDATE dbo.Settings SET FeesEarnedBdt = (SELECT SUM(Fee) FROM dbo.Trades); /* all seed trades are priced in BDT */

/* Deposits and withdrawals. */
INSERT INTO dbo.Transfers (UserId, Type, CurrencyCode, Amount, Method, Reference, Status, CreatedAt)
SELECT u.UserId, t.Type, t.Code, t.Amount, t.Method, t.Ref, t.Status, DATEADD(DAY, -t.DaysAgo, GETDATE())
FROM (VALUES
    ('rafiq',   'Deposit',  'BDT', 50000, 'bKash',         'BK8XQ2M41', 'Approved', 9),
    ('tanvir',  'Deposit',  'USD',   500, 'Bank transfer', 'DBBL-77120', 'Pending', 1),
    ('nusrat',  'Deposit',  'EUR',   300, 'Bank transfer', 'SEPA-4410', 'Pending',  0),
    ('farhana', 'Withdraw', 'BDT', 20000, 'Bank transfer', 'City Bank 0123', 'Completed', 3)
) t (Username, Type, Code, Amount, Method, Ref, Status, DaysAgo)
JOIN dbo.Users u ON u.Username = t.Username;
GO

PRINT 'EdgeTradeDB is ready. Sign in as admin / rafiq / tanvir ... with password 1234.';
GO
