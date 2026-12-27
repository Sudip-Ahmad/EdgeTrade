# EdgeTrade — Faculty Explaining Guide

> A plain-English guide to every part of EdgeTrade, written for a CSC 2210 (OOP2) student who
> knows console C# but has never built a Windows Forms, SQL/ADO.NET or REST API project.
>
> Everything below matches the source code in the `EdgeTrade` folder. Class names, method names and line
> numbers are exact, so you can open the file and point at the line during your viva.
>
> **Contents:** Section 1 big picture · Section 2 build guide · Section 3 built-in C# and .NET features ·
> Section 4 viva cheat sheet (setup, 5-minute demo, model answers) · **Section 5 button-by-button backend trace**:
> every click, the method it calls, the SQL it sends and the tables it changes · **Section 6 held-trade workflow**.

---

## Before you start: 11 facts to get right

Short, exact answers to the questions faculty ask most often.

| Question | Answer |
|---|---|
| How many tables and currencies? | **8 tables** (`Currencies`, `Users`, `Wallets`, `Orders`, `Trades`, `Transfers`, `RateHistory`, `Settings`) and **8 currencies** (BDT, USD, EUR, GBP, SAR, AED, INR, MYR). |
| How is the UI built? | **Every screen is a normal Windows Forms form or UserControl built in the designer.** Its layout is in `InitializeComponent()` in the `.Designer.cs` file, and every button is wired there with `btnX.Click += new EventHandler(btnX_Click)`. Double-click any button in the designer to reach its code. |
| How can a buyer pay? | **From the wallet** (the money is held in escrow) or **by bKash** (the buyer pays the seller directly and must enter the transaction ID to open the trade). bKash works only when buying from an ad priced in BDT whose seller saved a bKash number. See 6.7. |
| How often do rates refresh? | Rates load **once at start-up** (the splash screen) and again whenever someone clicks **Refresh rates** or **Refresh from API**. There is no timer. |
| Is there an audit log? | **No.** The admin sees platform totals and the 15 most recent trades instead. |
| What are the order table and classes called? | The table is **`Orders`** and the classes are **`Order`** (abstract) → **`SellOrder`** and **`BuyOrder`**. |
| When is the price band checked? | It is checked **when an ad is posted** (`OrderRepository.PostOrder`). Taking an ad does not check it again. |
| Does rejecting a trade put the quantity back on the ad? | **No.** `AdminRepository.RejectTrade` refunds the buyer and the seller to their Available balances, but the ad keeps its reduced quantity. |
| Is `MessageBox` used? | **Yes**, for confirmations ("Release trade T-4?") and short results. Errors inside a form are shown in a red `lblError` label. |
| Are passwords compared in constant time? | **No.** `PasswordHasher.Verify` re-hashes the typed password and compares the two strings normally. Fine for a course project. |
| What are the demo accounts? | **7 accounts**, all with password **`1234`**: `admin` plus the traders `rafiq`, `tanvir`, `nusrat`, `farhana`, `mehedi` and `arif`. |

---

# SECTION 1 — How EdgeTrade Works & Layered Architecture

## 1.1 What EdgeTrade is, in simple terms

EdgeTrade is a **peer-to-peer (P2P) currency exchange**. There is no bank in the middle: traders swap currencies
*with each other*, the way people do on Binance P2P.

* **Ads (orders).** A trader posts an ad:
  * a **Sell ad**: "I sell 350 USD at 125.01 BDT each";
  * a **Buy ad**: "I buy 300 USD at 124.10 BDT each".
* **Buy | Sell switch.** The Marketplace has one switch:
  * **Buy** shows people who *sell* (Sell ads), cheapest first;
  * **Sell** shows people who *buy* (Buy ads), highest price first.
* **Escrow.** When you post an ad, the money behind it is **locked** so you cannot spend it twice:
  * a Sell ad locks the currency you sell (350 USD);
  * a Buy ad locks the money you would pay (300 × 124.10 = 37,230 BDT).

  Every wallet has two balances: `Wallets.AvailableBalance` (spendable) and `Wallets.EscrowBalance` (locked).
* **Live rates.** The app downloads real exchange rates from `https://open.er-api.com/v6/latest/USD` and saves them in
  `Currencies.RateToBdt`.
* **±5% price band.** An ad's price must be within ±5% of the live rate, otherwise `PriceBandException` is thrown.
  This stops typos and scams such as "1 USD = 1250 BDT".
* **Held trades.** Taking an ad does **not** pay anyone. Both sides' money is **held by EdgeTrade** (in escrow; if the
  buyer pays by bKash, only the seller's side).
  The seller must confirm that the payment arrived, and then **only an admin** can release it (or reject it and
  refund both sides). Full details are in Section 6.
* **Two ways to pay.** A buyer pays from their **wallet**, or by **bKash** straight to the seller's number, typing the
  bKash transaction ID so the seller can check it. Full details are in 6.7.
* **0.50% fee.** The seller pays it. It is calculated when the trade opens and collected into
  `Settings.FeesEarnedBdt` when the admin releases the trade.
* **Pricing currency (`Users.BaseCurrency`).** Each trader chooses the currency the marketplace is priced in.
  `rafiq` sees prices in BDT; `nusrat` (pricing currency EUR) sees the EUR market. It is chosen at registration
  and can be changed in Settings.
* **Admin side.** The admin releases or rejects held trades, approves or rejects deposits, freezes traders, and sets
  the price band and the fee.

### The one formula you must know

Every rate is stored as **"how many BDT is 1 unit worth"** (`Currencies.RateToBdt`). The price of one currency in any
other currency is one division:

```
price of 1 CURRENCY in PRICE-CURRENCY  =  CurrencyRateToBdt / PriceCurrencyRateToBdt
```

Example from the seed data: `USD = 124.823133` BDT and `EUR = 135.070675` BDT, so 1 EUR in USD =
135.070675 / 124.823133 = **1.0821 USD**.

In the code this is `Rates.Price(currency, priceCurrency)` (`Services/Rates.cs:47`) for the screens, and
`CurrencyRepository.GetLiveRate` (`Data/CurrencyRepository.cs:51`) inside a transaction. Because there is one reference
currency, we store 8 rates instead of 8 × 7 pairs.

## 1.2 The layers

Each layer only talks to the one below it.

```mermaid
flowchart TD
    A["Forms/<br/>(what you see and click)<br/>LoginForm, TraderForm, MarketplacePage, PostAdForm..."] --> B
    B["Models/<br/>(OOP classes + custom exceptions)<br/>User/Trader/Admin, Order/SellOrder/BuyOrder,<br/>InsufficientFundsException..."]
    A --> C["Services/<br/>(live rates)<br/>IRateProvider, LiveRateService,<br/>OfflineRateService, Rates"]
    A --> D["Data/<br/>(ADO.NET repositories)<br/>Db, UserRepository, WalletRepository, OrderRepository,<br/>TradeRepository, AdminRepository, CurrencyRepository, RateHistoryRepository"]
    D --> B
    C --> D
    D --> E[("EdgeTradeDB<br/>SQL Server LocalDB<br/>8 tables")]
    C --> F(("open.er-api.com<br/>REST API"))
    G["Utils/ and Controls/ (used by every layer)<br/>PasswordHasher, Session, Validator, AppColors, StatusStyle,<br/>GradientPanel, MenuButton, ThemedGrid"] -.-> A
```

The same thing as a text block, if Mermaid does not render:

```
 ┌────────────────────────────────────────────┐
 │ Forms/   (designer forms: buttons, grids)   │   ← you click here
 └───────────────┬────────────────────────────┘
                 │ calls methods / reads objects
     ┌───────────┴───────────┐
     ▼                       ▼
 ┌──────────┐          ┌──────────────┐
 │ Models/  │          │ Services/    │──── HTTPS ───► open.er-api.com
 │ (OOP)    │          │ (live rates) │
 └────▲─────┘          └──────┬───────┘
      │ objects built from    │ saves rates
      │ database rows         ▼
 ┌────┴────────────────────────────────────┐
 │ Data/  (Db helper + repositories)        │
 └──────────────────────┬──────────────────┘
                        │ SqlConnection / SqlCommand / SqlTransaction
                        ▼
              ┌────────────────────┐
              │ EdgeTradeDB  │  (LocalDB, 8 tables)
              └────────────────────┘
 Utils/ and Controls/ are used by all layers.
```

**The rule that makes the code easy to follow:** every button has one `btn..._Click` method in its form's `.cs`
file. That method checks the input and calls **one repository method** in `Data/`, which runs the SQL.

## 1.3 One trade, end to end

Here is what happens when `rafiq` buys 100 USD from Mehedi's ad and pays from his **wallet** (for
bKash see 6.7). A trade takes **three clicks by three different people** before any money moves.

```
STEP 1 — rafiq (buyer) opens the trade
1. Marketplace row button "Buy USD"  → MarketplacePage.dgvAds_CellContentClick   (Forms/MarketplacePage.cs:192)
      └─ opens TakeAdForm(orderId) with ShowDialog
2. "Buy USD" (btnConfirm) → TakeAdForm.btnConfirm_Click                         (Forms/TakeAdForm.cs:173)
      └─ Validator.TryReadAmount(text, 2 decimals)
      └─ OrderRepository.TakeOrder(orderId, rafiq, 100, null)                   (Data/OrderRepository.cs:113)
           Db.RunInTransaction — ONE SqlTransaction:
           a. SELECT the ad WITH (UPDLOCK)         (nobody else can take it until we finish)
           b. Order.FromRow → a SellOrder object    (Models: factory method)
           c. same person?  → throws SelfTradeException
           d. enough left?  → throws InvalidOperationException
           e. WalletRepository.Lock(rafiq, BDT, 12,501)   (Available → Escrow, HELD by EdgeTrade)
                              → throws InsufficientFundsException
           f. UPDATE Orders: RemainingQuantity −100, EscrowAmount −100 (Mehedi's 100 USD now belongs to the trade)
           g. INSERT Trades (Status = 'AwaitingSeller')
           h. Commit — or Rollback on ANY exception
3. MessageBox "Trade T-4 opened…", the list reloads, the sidebar total updates

STEP 2 — mehedi (seller) confirms the payment arrived
4. My orders & trades → select the trade → "Confirm payment received"
      └─ TradeRepository.ConfirmPayment(tradeId, mehedi)                          (Data/TradeRepository.cs:41)
           SELECT the trade WITH (UPDLOCK) WHERE SellerId = @SellerId AND Status = 'AwaitingSeller'
           UPDATE Trades SET Status = 'AwaitingAdmin'

STEP 3 — admin releases the trade
5. Approvals → select the trade → "Approve" → AdminRepository.ApproveTrade        (Data/AdminRepository.cs:63)
      transaction: PayFromEscrow ×2 (rafiq's held BDT, mehedi's held USD)
                   Credit ×2 (rafiq +100 USD, mehedi +12,501 − 62.505 fee = 12,438.495 BDT)
                   fee → Settings.FeesEarnedBdt
                   Status 'Completed'
```

If step 2e fails (not enough BDT), **nothing** from steps a–g is saved, because the whole transaction is rolled back.
`TakeAdForm` catches `InsufficientFundsException` and shows its message in red.

---

# SECTION 2 — Step-by-Step Build Guide (as a developer would build it)

This is the order you would build EdgeTrade in. Each step lists the files and what they do.

## Step 0 — Create the project

* Visual Studio → **Windows Forms App (.NET Framework)**, framework **4.8**, C# 7.3 (`<LangVersion>7.3</LangVersion>`
  in `EdgeTrade.csproj`).
* References used (all part of .NET Framework, **no NuGet packages**): `System.Data` (ADO.NET), `System.Configuration`
  (reading `App.config`), `System.Net.Http` (`HttpClient`), `System.Web.Extensions` (`JavaScriptSerializer`),
  `System.Windows.Forms.DataVisualization` (the Chart control), `System.Drawing`.
* `app.manifest` sets `<dpiAware>true</dpiAware>`, and every form uses `AutoScaleMode.Dpi`, so the app is sharp on
  125–150% screens.
* Folders: `Models/`, `Data/`, `Services/`, `Utils/`, `Controls/`, `Forms/`, `Properties/` (logo and icon resources),
  `Assets/`.

## Step 1 — Database design (`database/setup.sql` → `EdgeTradeDB`)

`database/setup.sql` deletes and recreates the database, creates the tables, and fills them with demo data. Run it again any
time to reset everything.

### 1.1 The 8 tables

| Table | What it stores | Important rules |
|---|---|---|
| `Currencies` | The 8 currencies and `RateToBdt` (BDT value of 1 unit). | `CHECK (RateToBdt > 0)` |
| `Users` | Every account, trader or admin. | `Username` and `Email` are `UNIQUE`; `Role IN ('Trader','Admin')`; `Status IN ('Active','Frozen')`; `BaseCurrency` → `Currencies`; `BkashNumber` is empty or 11 digits |
| `Wallets` | One row per user per currency: `AvailableBalance`, `EscrowBalance`. | Both `>= 0`; `UNIQUE (UserId, CurrencyCode)` |
| `Orders` | Ads: `Side` ('Sell'/'Buy'), `Currency`, `PriceCurrency`, `Quantity`, `RemainingQuantity`, `Price`, `EscrowAmount`, `Status`. | `Currency <> PriceCurrency`; `Status IN ('Open','Filled','Cancelled')` |
| `Trades` | Every trade: buyer, seller, quantity, price, `Total`, `Fee`, `Status`, `PaymentMethod`, `BkashTrxId`. | `BuyerId <> SellerId`; `PaymentMethod IN ('Wallet','bKash')`, bKash only with BDT and a `BkashTrxId`, which is unique; `Status IN ('AwaitingSeller','AwaitingAdmin','Completed','Rejected')` |
| `Transfers` | Deposits (wait for an admin) and withdrawals. | `Type IN ('Deposit','Withdraw')`; `Amount > 0` |
| `RateHistory` | One rate per currency per day, for the Analytics chart. | `PRIMARY KEY (CurrencyCode, RateDate)` |
| `Settings` | One row: `PriceBandPct`, `FeePct`, `FeesEarnedBdt`. | `CHECK (SettingId = 1)` keeps it to one row |

There are **14 foreign keys**, all many-to-one (one user has many wallets; every trade has one buyer and one seller).

### 1.2 Why `DECIMAL` and never `FLOAT`

* `FLOAT` is binary, so 0.1 cannot be stored exactly and money would slowly drift.
* `DECIMAL` is exact. Balances, escrow, totals and fees use `DECIMAL(18,6)`; prices use `DECIMAL(18,6)`; quantities use
  `DECIMAL(18,4)`.
* The screens only accept **2 decimals for amounts and 4 for prices** (`Validator.TryReadAmount`). 2 + 4 = 6 decimals,
  so `quantity × price` always fits exactly in `DECIMAL(18,6)`: escrow amounts always add up to the cent.

### 1.3 Seed data (what is in the database after `setup.sql`)

* 8 currencies with realistic rates (1 USD = 124.82 BDT).
* Settings: band **5%**, fee **0.50%**.
* 7 users, password `1234` (stored as its SHA-256 hash `03ac6742…46f4`): `admin`, `rafiq`, `tanvir`, `nusrat` (prices
  in EUR), `farhana`, `mehedi`, `arif` (prices in GBP).
* Starting balances, e.g. `rafiq`: 250,000 BDT, 1,200 USD, 300 EUR.
* 14 open ads, e.g. `mehedi` sells 350 USD at 125.01 BDT; `farhana` buys 500 USD at 124.40 BDT. Their escrow is
  already locked.
* 3 completed trades, 2 **pending deposits** (tanvir 500 USD, nusrat 300 EUR), 1 approved deposit, 1 withdrawal.
* 31 days of rate history for the chart.
* A made-up bKash number for every trader, e.g. `mehedi` has `01700000006`. Never send real money to these numbers.

## Step 2 — Configuration & core helpers

### 2.1 `App.config`: where the connection string lives

```xml
<add name="EdgeTradeDB"
     connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=EdgeTradeDB;Integrated Security=True" />
```

`Db.ConnectionString` reads it with `ConfigurationManager.ConnectionStrings["EdgeTradeDB"]`. To use another SQL
Server, only this line changes.

### 2.2 `Data/Db.cs`: the only class that talks to SQL Server

| Method | Line | What it does |
|---|---|---|
| `P(name, value)` | 23 | Makes a `SqlParameter`; `null` becomes `DBNull.Value`. |
| `Query(sql, params)` | 29 | Runs a SELECT and returns a `DataTable` (`SqlDataAdapter.Fill`). |
| `Execute(sql, params)` | 42 | Runs INSERT / UPDATE / DELETE and returns how many rows changed. |
| `Scalar(sql, params)` | 54 | Returns one value, e.g. `COUNT(*)` or a new id. |
| `RunInTransaction(work)` | 70 | Opens one connection and transaction, runs `work(conn, tx)`, then `Commit()`; on **any** exception `Rollback()` and re-throw. |
| `Query/Execute/Scalar(conn, tx, ...)` | 91–111 | The same three, but inside a transaction. |

Every method takes the SQL text and the values **separately**. Values are never pasted into the SQL text, so typing
`' OR 1=1 --` into a box cannot change a query: this is the **SQL-injection** defence.

### 2.3 `Utils/PasswordHasher.cs`: SHA-256

`Hash(password)` → `SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(password))` → 64 lowercase hex characters.
`Verify(password, storedHash)` hashes the typed password again and compares. The real password is never stored.

### 2.4 `Utils/Session.cs`: who is signed in

A static class with `CurrentUser { get; private set; }`, `Start(user)` and `End()`. Every form reads
`Session.CurrentUser` instead of passing the user around.

### 2.5 `Utils/Validator.cs`: input rules

`IsBlank`, `IsValidUsername` (regex `^[A-Za-z0-9_.]{3,30}$`), `IsValidEmail`, `IsValidPassword` (4+ characters),
`IsValidBkashNumber` (11 digits starting 013–019), `IsValidBkashTrxId` (exactly 10 capital letters and digits),
`TryReadAmount(text, maxDecimals, out value)` (positive, at most N decimals, invariant culture) and `Money(amount,
currency)` → "1,250.00 USD".

### 2.6 `Utils/AppColors.cs`, `StatusStyle.cs`, `Shapes.cs`, `DarkScrollBars.cs`

* `AppColors`: the Violet Dusk colours, used when code changes a colour at run time (the designer already holds the
  normal colours).
* `StatusStyle.Apply(e)`: called from a grid's `CellFormatting` event; shows "AwaitingSeller" as "Awaiting seller" in
  gold, Completed in mint, Rejected in coral.
* `Shapes`: `Rounded(rect, radius)`, `FillRounded(...)`, `Mix(colour, colour, amount)` for the few hand-drawn parts.
* `DarkScrollBars.Apply(control)`: one Windows API call (`SetWindowTheme(handle, "DarkMode_Explorer", null)`) that
  makes scroll bars dark.

## Step 3 — OOP models & custom exceptions (`Models/`)

### 3.1 `User` (abstract) → `Trader`, `Admin`

```csharp
public abstract class User
{
    public int UserId { get; private set; }          // encapsulation: readable, not settable from outside
    public string BaseCurrency { get; private set; }
    ...
    public abstract string Role { get; }             // each child answers "Trader" or "Admin"
    public abstract Form CreateDashboard();          // each child opens its own main window
    public void ChangeBaseCurrency(string currency) { BaseCurrency = currency; }
    public static User FromRow(DataRow row) { ... }  // factory: builds a Trader or an Admin
}
```

* `Trader.CreateDashboard()` returns `new TraderForm()`; `Admin.CreateDashboard()` returns `new AdminForm()`.
* `LoginForm` calls `user.CreateDashboard()` without any `if (role == ...)`: that is **polymorphism**.
* Constructors chain with `: base(...)`, so `User` sets the shared fields once.

### 3.2 `Order` (abstract) → `SellOrder`, `BuyOrder`

`Order` holds the shared data (`OrderId`, `Currency`, `PriceCurrency`, `Quantity`, `RemainingQuantity`, `Price`, all
`private set`) and `TotalFor(quantity) = quantity × Price`. Four members are **abstract**, and each child answers
differently:

| Member | `SellOrder` ("I sell USD") | `BuyOrder` ("I buy USD") |
|---|---|---|
| `Side` | "Sell" | "Buy" |
| `EscrowCurrency` (what the ad owner locks) | the currency (USD) | the price currency (BDT) |
| `EscrowFor(q)` | `q` | `q × Price` |
| `TakerCurrency` (what the person taking it locks) | the price currency (BDT) | the currency (USD) |
| `TakerPays(q)` | `q × Price` | `q` |

`OrderRepository.PostOrder` and `TakeOrder` just call `order.EscrowFor(...)` and `order.TakerPays(...)`. They never ask
"is this a sell ad?", so the right money is always locked. `Order.FromRow(row)` is the factory that picks the class.

### 3.3 Custom exceptions (`Models/Exceptions.cs`, all `: Exception`)

| Exception | Thrown by | Message example |
|---|---|---|
| `InsufficientFundsException` | `WalletRepository.Lock` / `Debit` | "Not enough BDT. You need 12,501.00 but only 9,000.00 is available." |
| `PriceBandException` | `OrderRepository.PostOrder` | "The price 140.0000 is more than 5% away from the live rate (124.8231). Allowed range: 118.5820 to 131.0643." |
| `SelfTradeException` | `OrderRepository.TakeOrder` | "You cannot trade with your own ad." |

Each form catches them **by type** and shows the message in its red error label. Thrown inside a transaction, they
also cause a rollback.

## Step 4 — Live rates (`Services/`)

### 4.1 `IRateProvider` (interface)

```csharp
public interface IRateProvider
{
    string SourceName { get; }
    Task<Dictionary<string, decimal>> GetRatesToBdtAsync();
}
```

### 4.2 `LiveRateService` (`Services/LiveRateService.cs:26`)

1. `ServicePointManager.SecurityProtocol = Tls12` (needed for HTTPS on .NET Framework 4.8).
2. `await Http.GetStringAsync("https://open.er-api.com/v6/latest/USD")`. `Http` is one shared static `HttpClient` with a
   6-second timeout.
3. `JavaScriptSerializer` turns the JSON into a `Dictionary<string, object>`; it checks `result == "success"`.
4. The API gives "units per 1 USD". For each of our currencies: `RateToBdt = usdToBdt / unitsPerUsd`, rounded to 6
   decimals.
5. `CurrencyRepository.SaveRates` saves them into `Currencies` **and** today's row in `RateHistory`.

### 4.3 `OfflineRateService`

Returns the rates last saved in `Currencies` (`CurrencyRepository.GetSavedRates`). Used when there is no internet.

### 4.4 `Rates` (static cache, `Services/Rates.cs`)

`RefreshAsync()` (line 19) tries `LiveRateService`; on **any** exception it uses `OfflineRateService` instead and sets
`IsLive = false`. The screens then read `Rates.ToBdt(code)`, `Rates.Price(a, b)` and `Rates.StatusText`
("LIVE · 14:05:22" or "OFFLINE · saved rates"). The app never crashes because the internet is down.

## Step 5 — ADO.NET repositories (`Data/`)

| Repository | Methods |
|---|---|
| `UserRepository` | `Login`, `UsernameExists`, `EmailExists`, `Register` (transaction: user + 8 wallets), `ChangeBaseCurrency`, `ChangePassword`, `GetBkashNumber`, `ChangeBkashNumber` |
| `CurrencyRepository` | `GetCurrencies`, `GetSavedRates`, `SaveRates`, `GetLiveRate` (in a transaction) |
| `WalletRepository` | `GetWallets`, `GetAvailable`, `RequestDeposit`, `Withdraw` (transaction), `GetHistory`; and the money moves used inside transactions: `Lock`, `Release`, `PayFromEscrow`, `Credit`, `Debit` |
| `OrderRepository` | `GetOrderBook`, `GetMyOrders`, `GetOrder`, `PostOrder`, `CancelOrder`, `TakeOrder` (all three in transactions) |
| `TradeRepository` | `GetMyTrades`, `CountWaitingForMe`, `ConfirmPayment` (transaction) |
| `AdminRepository` | `GetStats`, `GetRecentTrades`, `GetHeldTrades`, `ApproveTrade`, `RejectTrade`, `GetPendingDeposits`, `ApproveDeposit`, `RejectDeposit`, `GetUsers`, `SetUserStatus`, `GetSettings`, `SaveSettings` |
| `RateHistoryRepository` | `GetHistory(currency, priceCurrency, days)` for the chart |

**The guarded update (the most important trick).** `WalletRepository.Lock` (line 95):

```sql
UPDATE dbo.Wallets SET AvailableBalance = AvailableBalance - @Amount, EscrowBalance = EscrowBalance + @Amount
WHERE UserId = @UserId AND CurrencyCode = @Code AND AvailableBalance >= @Amount
```

The balance check and the change are **one statement**. If two clicks arrive at the same moment, only one can succeed;
the other changes 0 rows, and the code throws `InsufficientFundsException`. Money can never be spent twice.

## Step 6 — The user interface (`Program.cs`, `Forms/`, `Controls/`)

### 6.0 How the UI is built (read this first)

* Every window (`Form`) and page (`UserControl`) is designed in the Visual Studio designer. Its layout is in the
  `.Designer.cs` file (`InitializeComponent()`), and its code is in the `.cs` file.
* Lists are standard `DataGridView` controls (as `ThemedGrid`, see below). Columns are designed with a
  `DataPropertyName`, and the code sets `AutoGenerateColumns = false` and `DataSource = someDataTable`.
* Main windows (`TraderForm`, `AdminForm`) have a menu on the left and an empty `pnlContent`. Each menu button creates
  a page (`new MarketplacePage()`) and puts it in `pnlContent` (`ShowPage`, `Forms/TraderForm.cs:85`).
* Pop-up windows (`PostAdForm`, `TakeAdForm`, `DepositForm`, ...) are opened with `ShowDialog()` and report back by
  setting `DialogResult = DialogResult.OK`.

### 6.1 Three small custom controls (`Controls/`, all in the Toolbox)

| Control | Inherits | What it adds |
|---|---|---|
| `GradientPanel` | `Panel` | Overrides `OnPaintBackground` to draw a `LinearGradientBrush` (plus optional soft glows). Properties `StartColor`, `EndColor`, `Angle`, `ShowGlow`. Used for page headers and the sign-in panel. |
| `MenuButton` | `Button` | A `Selected` property. Overrides `OnPaint`: when selected it draws the violet "gradient tab"; otherwise it calls `base.OnPaint` and looks like a normal button. |
| `ThemedGrid` | `DataGridView` | Overrides `ScaleControl` so row height, header height and padding grow on 150% screens; dark scroll bars in `OnHandleCreated`. |

### 6.2 `Program.cs` and `SplashForm`

`Main` shows `SplashForm` with `ShowDialog()`, then `Application.Run(new LoginForm())`.

`SplashForm` (animated opening screen):
* `SplashForm_Shown` starts `LoadAsync()` (which awaits `Rates.RefreshAsync()`) and starts `tmrAnimation`, a Toolbox
  `Timer` with `Interval = 16` (about 60 frames a second).
* Each `tmrAnimation_Tick` turns the coin, moves the progress bar, sets the status text, and calls `Invalidate()`,
  which raises the `Paint` event.
* `SplashForm_Paint` draws the frame with GDI+: gradient background, the logo squashed by `|cos(angle)|` so it looks
  like a spinning coin, and a magenta-to-lavender progress bar.
* When loading has finished and at least 2.4 s have passed, it sets `DialogResult = OK`, which closes it.

### 6.3 Pages at a glance

| Window / page | Purpose |
|---|---|
| `LoginForm` | Sign in; live rates table; link to `RegisterForm`. |
| `TraderForm` | Trader window: menu, sidebar (name, portfolio value, rates), status bar. |
| `MarketplacePage` | Buy/Sell switch, search box, currency chips, three drop-down filters, min-amount filter, ads table with avatars and a Buy/Sell button per row. |
| `WalletsPage` | Total / Available / In escrow cards; one row per currency; Deposit, Withdraw. |
| `MyOrdersPage` | My ads (Cancel selected ad) and my trades (Confirm payment received). |
| `AnalyticsPage` | Rate chart (7D/30D), converter, cross-rate matrix. Scrolls. |
| `HistoryPage` | Every trade, deposit and withdrawal. |
| `SettingsPage` | Profile, pricing currency, bKash number, change password. |
| `AdminForm` | Admin window. |
| `DashboardPage` | 8 totals and recent trades. |
| `ApprovalsPage` | Held trades (Approve/Reject) and deposits (Approve/Reject). |
| `UsersPage` | Freeze / Unfreeze traders. |
| `MarketSettingsPage` | Price band, fee, live rates. |
| Pop-ups | `RegisterForm`, `PostAdForm`, `TakeAdForm`, `DepositForm`, `WithdrawForm`. |

---

# SECTION 3 — Built-In C# & .NET Features Used (Academic C# → Real-World C#)

Each entry says what the feature is, where it is used, and why.

## 3.1 Language

| Feature | Where | Why |
|---|---|---|
| `using (var x = ...) { }` | `Db.Query`: `using (SqlConnection conn = ...)`; every `ShowDialog`: `using (PostAdForm postAd = new PostAdForm())` | Closes the connection / frees the window even if an exception happens. |
| `async` / `await` / `Task` | `Rates.RefreshAsync`, `LiveRateService.GetRatesToBdtAsync`, `LoginForm_Load`, `TraderForm.btnRefreshRates_Click`, `SplashForm.LoadAsync` | The download runs without freezing the window. After `await`, the code continues on the UI thread, so it may update controls. |
| `Task.Run(...)` | `OfflineRateService.GetRatesToBdtAsync` | Runs a database read on a background thread and returns a `Task`, so both providers have the same `async` shape. |
| Lambdas `(conn, tx) => { ... }` | Every `Db.RunInTransaction(...)` call | Passes "the work to do" into the method that owns the transaction. |
| `Action<SqlConnection, SqlTransaction>` | `Db.RunInTransaction(Action<...> work)` | The type of that lambda. |
| `decimal` and the `m` suffix | All money: `0.35m`, `TotalFor` | Exact base-10 arithmetic (see Step 1.2). |
| `decimal.TryParse(text, ..., out value)` | `Validator.TryReadAmount` | Reads a number from a text box without throwing. |
| `Math.Round`, `Math.Abs`, `Math.Max`, `Math.Ceiling` | Fee rounding, band check, chart axes | |
| `{ get; private set; }` | Every model property | Encapsulation: readable everywhere, changed only by the class. |
| `readonly` fields | `private readonly OrderRepository _orders = new ...;` in each page | The field is set once and never replaced. |
| `abstract` / `override` | `User`, `Order`, `OnPaint`, `ScaleControl` | Inheritance and polymorphism. |
| `is` | `order is SellOrder` in `TakeOrder`, `child is ScrollBar` | Checks an object's type at run time. |
| `?:` and `??` | `currency ?? "currencies"` in `LoadAds` | Short conditionals. |
| `Regex.IsMatch` | `Validator.IsValidUsername`, `IsValidEmail` | Pattern checks. |
| `static` classes | `Db`, `Session`, `Rates`, `Validator`, `AppColors` | One shared copy for the whole app. |
| `params SqlParameter[]` | `Db.Query(sql, params ...)` | Lets callers pass any number of parameters. |
| `[DllImport]` (P/Invoke) | `DarkScrollBars.SetWindowTheme` | Calls a Windows API function from C#. |

## 3.2 Collections

* `Dictionary<string, decimal>`: the rates (`code → BDT value`) in `Rates`, `LiveRateService`, `CurrencyRepository`.
* `List<string>`: the currency codes in `AnalyticsPage`.
* `DataTable` / `DataRow` / `DataRowView`: every query result. A grid row's data is `(DataRowView)row.DataBoundItem`.
* `DataView.RowFilter`: the Marketplace trader, price and "Min. amount" filters (e.g. `"RemainingQuantity >= 100"`), done in memory.

## 3.3 ADO.NET & SQL Server (`System.Data.SqlClient`)

| Class / member | Where | What it does |
|---|---|---|
| `ConfigurationManager.ConnectionStrings` | `Db.ConnectionString` | Reads `App.config`. |
| `SqlConnection` | `Db` | One connection to SQL Server, closed by `using`. |
| `SqlCommand` + `Parameters.AddRange` | `Db` | The SQL text plus its typed parameters. |
| `ExecuteNonQuery` | `Db.Execute` | Returns rows changed. The guarded updates check this (0 = refused). |
| `ExecuteScalar` | `Db.Scalar` | One value: counts, `SCOPE_IDENTITY()`. |
| `SqlDataAdapter.Fill(DataTable)` | `Db.Query` | Reads a whole result into memory. |
| `SqlTransaction` (`BeginTransaction`, `Commit`, `Rollback`) | `Db.RunInTransaction` | All-or-nothing. |
| `WITH (UPDLOCK)` | `TakeOrder`, `CancelOrder`, `ConfirmPayment`, `LoadTrade`, `ApproveDeposit` | Locks the row so two users cannot change it at once. |
| `SCOPE_IDENTITY()` | `Register`, `PostOrder`, `TakeOrder` | Gets the id of the row just inserted. |
| Filtered unique index (`WHERE BkashTrxId IS NOT NULL`) | `setup.sql`, `UX_Trades_BkashTrxId` | One bKash ID can never be on two trades; wallet trades have none. |
| `DBNull.Value` | `Db.P` | How SQL NULL is written from C#. |
| `UNION ALL` | `WalletRepository.GetHistory` | Combines trades and transfers into one list. |
| `IF @@ROWCOUNT = 0 INSERT ...` | `CurrencyRepository.SaveRates` | "Update today's snapshot, or add it if missing". |

## 3.4 Security, HTTP & JSON

* `SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(...))` and `b.ToString("x2")` → `PasswordHasher`.
* `ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12` → `LiveRateService` (old .NET needs it for HTTPS).
* `HttpClient.GetStringAsync(url)` with `Timeout = 6 s` → `LiveRateService`. One static `HttpClient` is reused.
* `JavaScriptSerializer.Deserialize<Dictionary<string, object>>(json)` → `LiveRateService` (no NuGet JSON library).

## 3.5 Windows Forms

| Feature | Where | Notes |
|---|---|---|
| `Application.Run` | `Program.Main` | Starts the message loop with `LoginForm`. |
| `ShowDialog()` + `DialogResult` | Every pop-up, the splash, and the main windows from `LoginForm` | The caller waits until the window closes, then checks `DialogResult.OK`. |
| Hide / Show | `LoginForm.btnSignIn_Click` | The sign-in window hides while the main window is open, and comes back on Sign out. |
| `UserControl` page swapping | `TraderForm.ShowPage`, `AdminForm.ShowPage` | Old page removed and `Dispose()`d; new one `Dock = Fill`. |
| `DataGridView` | Every list | `AutoGenerateColumns = false`, `DataSource`, `CurrentRow`, `CellFormatting`, `CellContentClick` (Marketplace row buttons), `CellPainting` (Marketplace avatars and pills). |
| `ComboBox` with `DataSource` / `DisplayMember` / `ValueMember` | `RegisterForm`, `SettingsPage`, `DepositForm`, `WithdrawForm` | Shows currency codes, returns `SelectedValue`. |
| `MessageBox.Show(..., YesNo)` | Confirmations | Returns `DialogResult.Yes` / `No`. |
| `Timer` | `SplashForm.tmrAnimation` | Ticks on the UI thread, every 16 ms. |
| `Paint` event, `OnPaint` / `OnPaintBackground` overrides, `Graphics`, `LinearGradientBrush`, `PathGradientBrush`, `GraphicsPath`, `TextRenderer` | `SplashForm`, `GradientPanel`, `MenuButton`, Marketplace `CellPainting` | GDI+ drawing. |
| `Chart` (`DataVisualization.Charting`) | `AnalyticsPage.chartRates` | Two series: "Area" (gradient fill) and "Line" (markers). `Points.AddXY(date, rate)`. |
| `AutoScroll` | `AnalyticsPage` | The page scrolls because it is taller than the window. |
| `AutoScaleMode.Dpi` + `app.manifest` | Every form | DPI scaling. |
| `Properties.Resources.Logo` / `AppIcon` | Picture boxes, form icons | Images embedded in the .exe. |

---

# SECTION 4 — CSC 2210 (OOP2) Viva Cheat Sheet

## 4.0 Setup checklist (10 minutes before the demo)

1. Reset the demo data: open `database/setup.sql` in Visual Studio (SQL Server Object Explorer) or SSMS and run it against
   `(localdb)\MSSQLLocalDB`. You then have 2 pending deposits and fresh balances.
   **The server must be the one in `App.config`:** if `Data Source` there is `localhost`, run `setup.sql` on `localhost`.
2. Make sure the laptop is online. If it is not, the app still works, but shows **OFFLINE**; say that this is the
   fallback working as designed.
3. **Ctrl+Shift+B** to build, **F5** to start.
4. Keep these open in tabs: `Models/User.cs`, `Models/Order.cs`, `Data/Db.cs` (`RunInTransaction`),
   `Data/OrderRepository.cs` (`TakeOrder`), `Data/AdminRepository.cs` (`ApproveTrade`).

## 4.1 Five-minute live demo script

| Time | Click / action | What to say |
|---|---|---|
| **0:00** | **F5**. The splash screen appears. | "The splash runs `Rates.RefreshAsync()` with `async/await` while a 16 ms `Timer` animates the coin; each tick calls `Invalidate()`, which raises the `Paint` event. The status line says 'Live rates loaded · 1 USD = …'." |
| **0:20** | The sign-in screen. Point at the live rates table. | Type `rafiq` / `1234` → **Sign in**. "The query is `WHERE Username = @Username` with a parameter, so it is injection-safe; the password is checked as a SHA-256 hash." *(Optional: type `' OR 1=1 --` first to show it is refused.)* |
| **0:40** | The trader window opens. | "`LoginForm` called `user.CreateDashboard()`. `Trader` overrides it to open `TraderForm`, `Admin` to open `AdminForm`: **polymorphism**." |
| **0:55** | **Marketplace**, **Buy**, chip **USD**. Point at Mehedi's row: 125.01 BDT, "+0.15%". | "Ads are filtered by my pricing currency, cheapest first. The pill is the difference from the live rate; the benchmark line shows the allowed ±5% band." |
| **1:10** | **Buy USD** on Mehedi's row → type **100** → leave **Pay with** on *Wallet balance* → point at the gold note → **Buy USD**. | "`TakeAdForm` calls `OrderRepository.TakeOrder` in **one transaction**: row lock, self-trade check, then my 12,501 BDT moves from Available to Escrow. **Nobody is paid yet**; the trade is *AwaitingSeller*." |
| **1:35** | **Wallets**. | "In escrow now includes the 12,501 BDT held for that trade." **Deposit** → 20000, bKash, reference `BKS-DEMO1` → **Submit request**. "It is *Pending* until an admin approves it." |
| **2:00** | **Sign out** → `mehedi` / `1234` → **My orders & trades** (the menu shows "(1)"). Select the trade → **Confirm payment received** → Yes. | "`TradeRepository.ConfirmPayment` only works for the seller and only once: the locked `SELECT` checks `SellerId` and `Status = 'AwaitingSeller'`. Still no money has moved." |
| **2:25** | **Sign out** → `admin` / `1234`. | "Same sign-in, different subclass, different window." |
| **2:35** | **Approvals** → select the trade → **Approve** → Yes. Then select rafiq's deposit → **Approve** → Yes. | "Only now does money move: `ApproveTrade` takes both held amounts out of escrow, pays rafiq 100 USD and Mehedi 12,438.495 BDT, and adds the 62.505 BDT fee (0.50% of 12,501) to the platform, all in one transaction." |
| **3:05** | **Dashboard**. | Point at **Fees earned** and the trade in **Recent trades** (Completed). |
| **3:20** | **Users** → select a trader → **Freeze**. | "A frozen trader cannot sign in and their ads disappear from the marketplace." **Unfreeze** again. |
| **3:40** | Sign out → `rafiq` → **Analytics**. | "The chart is the Toolbox Chart control, fed from `RateHistory`; every refresh saves today's rate. The matrix uses one formula: rate ÷ rate." Switch **30D**. |
| **4:10** | **History**. | "Trades and transfers are combined with `UNION ALL`; the trade now shows *Completed*." **Done.** |

### Optional: the bKash payment (about one more minute)

Needs a fresh `setup.sql`, or a bKash number saved in Mehedi's **Settings**.

| Click / action | What to say |
|---|---|
| `rafiq` → **Marketplace** → **Buy USD** on Mehedi's row → type **50** → **bKash**. | "The seller's bKash number appears, and a box for the transaction ID. I send 6,250.50 BDT in the bKash app." |
| Click **Buy USD** with the box empty. | "The ID is required. No trade opens without a valid one." |
| Type `CLN4K7QX2M` → **Buy USD** → open **Wallets**. | "The trade is open but my BDT has not changed, because I paid outside the app. Only Mehedi's 50 USD is held." |
| Sign in as `mehedi` → **My orders & trades** → point at **Payment** → **Confirm payment received** → Yes. | "The seller sees the ID and checks it in the bKash app. Confirming holds only the 0.50% fee from the seller's BDT wallet." |
| Sign in as `admin` → **Approvals** → **Approve** → Yes. | "`ApproveTrade` gives rafiq the 50 USD and collects the fee. It does not pay Mehedi again: the money arrived by bKash." |

## 4.2 Likely viva questions, with model answers

**1. Where is encapsulation in your project?**

In the models. `User` and `Order` expose their data as `{ get; private set; }`: other classes can read
`Session.CurrentUser.BaseCurrency` but cannot assign it. The only way to change it is the method
`User.ChangeBaseCurrency(...)`. The pages keep their repositories in `private readonly` fields.

**2. Explain your inheritance.**

* `User` (abstract) → `Trader`, `Admin`.
* `Order` (abstract) → `SellOrder`, `BuyOrder`.
* Every exception: `InsufficientFundsException : Exception`, and so on.
* Controls: `GradientPanel : Panel`, `MenuButton : Button`, `ThemedGrid : DataGridView`.
* Every form inherits `Form`, every page `UserControl`.

Constructors chain with `: base(...)`.

**3. Where is polymorphism, and why does it matter?**

* `User.CreateDashboard()`: `LoginForm` calls it without checking the role. Adding a third kind of user would not
  change `LoginForm`.
* `Order.EscrowFor()`, `EscrowCurrency`, `TakerPays()`, `TakerCurrency`: a sell ad locks the currency, a buy ad locks
  the money. `PostOrder` and `TakeOrder` call them without knowing which kind they have.
* `MenuButton.OnPaint` and `GradientPanel.OnPaintBackground` override how a standard control draws itself.

**4. Abstract class versus interface, in your code?**

* `IRateProvider` is an **interface**: only a contract (`SourceName`, `GetRatesToBdtAsync`). `LiveRateService` and
  `OfflineRateService` share no code, so an interface fits.
* `User` and `Order` are **abstract classes**: they share fields, constructors and methods (`TotalFor`, `FromRow`) and
  leave only some members abstract.

An interface says *what it can do*; an abstract class says *what it is, plus shared code*.

**5. Why custom exceptions?**

They carry meaning. `PriceBandException` builds a message with the exact allowed range, so the user knows what to type.
The form catches each type separately. Thrown inside `Db.RunInTransaction`, any of them also rolls back the
transaction before it reaches the form.

**6. What does `SqlTransaction` protect? Show me.**

Open `Data/Db.cs:70`. One trade step changes several rows: taking an ad locks the taker's money, reduces the ad and
inserts the trade; approval changes four wallets, the fee total and the trade status. `RunInTransaction` commits only
if every statement succeeds, and rolls back if any fails, so money is never half-moved. `WITH (UPDLOCK)` stops two
people taking the same ad, or two admins approving the same trade, at the same moment.

**7. How do you store passwords and prevent SQL injection?**

* Passwords: only the SHA-256 hash (64 hex characters) is stored; `Verify` hashes the typed password and compares.
* Injection: every query uses `@parameters` passed as `SqlParameter` objects through `Db.P(...)`. User input is never
  concatenated into SQL. Typing `' OR 1=1 --` as a username simply finds no user.
* Honest limitation: production systems would add a salt and use PBKDF2 or bcrypt.

**8. How does escrow work for a sell ad versus a buy ad?**

Posting: a sell ad of 350 USD locks 350 USD; a buy ad of 300 USD at 124.10 locks 37,230 BDT
(`WalletRepository.Lock`, Available → Escrow). Cancelling: `Release` gives it back. Trading: the held amounts are paid
out by `PayFromEscrow` + `Credit` when the admin approves. Withdrawals and new ads can only use Available money.

**9. How is the ±5% band enforced?**

In `OrderRepository.PostOrder` (line 45), inside the transaction: `Math.Abs(price − liveRate) / liveRate × 100 >
bandPct` → `PriceBandException`. `liveRate` comes from `CurrencyRepository.GetLiveRate`, and `bandPct` from the
`Settings` table, so the admin can change it. `PostAdForm` also shows the allowed range while you type, but the server
check is the real one.

**10. How do live rates work without internet?**

`Rates.RefreshAsync` tries `LiveRateService`. On any exception (no network, timeout, bad JSON) it switches to
`OfflineRateService`, which returns the rates saved in the database, and the screens show **OFFLINE**. Both classes
implement `IRateProvider`, so the rest of the app does not care which one answered.

**11. Why `decimal`, not `double`?**

`double` is binary and cannot store 0.1 exactly, so balances would drift and `AvailableBalance >= @Amount` checks
could fail by a fraction. `decimal` is exact. We also limit input to 2 decimals for amounts and 4 for prices, so every
total fits exactly in `DECIMAL(18,6)`.

**12. How does a button reach the database? Show me one.**

Double-click **Sign in** in the designer: it opens `btnSignIn_Click` (`Forms/LoginForm.cs:41`), because
`LoginForm.Designer.cs` contains `this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);`. The handler
checks the boxes and calls `_users.Login(username, password)` (`Data/UserRepository.cs:14`), which calls `Db.Query`
with `WHERE Username = @Username`.

**13. Why does a trade wait for the seller and an admin?**

In real P2P trading the buyer pays outside the app, so the seller must check the money arrived. EdgeTrade never pays
on the buyer's click alone: taking an ad only **holds** the money (`AwaitingSeller`); the seller confirms
(`AwaitingAdmin`); only an admin releases it (`Completed`) or rejects it (`Rejected`, everyone refunded). See Section 6.

**14. What stops self-trading?**

`TakeOrder` throws `SelfTradeException` if the ad's owner is the person taking it, and the database also has
`CHECK (BuyerId <> SellerId)`.

**15. Which design patterns did you use?**

Repository (`Data/`), factory method (`User.FromRow`, `Order.FromRow`), strategy through an interface
(`IRateProvider`), template-style overriding (`OnPaint`), and static shared state (`Session`, `Rates`).

**16. How does paying by bKash work?**

The buyer chooses **bKash** in `TakeAdForm`, sends the money to the seller's number and types the transaction ID.
`TakeOrder` receives the ID in `bkashTrxId` (`null` means wallet) and skips locking the buyer's wallet. The seller checks
the ID and confirms, and an admin releases the currency. The statuses are the same as for a wallet trade. See 6.7.

**17. How do you stop one bKash payment being used for two trades?**

Two layers. `TakeOrder` looks for the ID inside the transaction and shows "This bKash transaction ID was already used for
another trade." Behind it, the unique index `UX_Trades_BkashTrxId` makes the database refuse a duplicate. It is a *filtered*
index (`WHERE BkashTrxId IS NOT NULL`), so many wallet trades can have no ID.

**18. Does EdgeTrade check the payment with bKash?**

No, and we say so openly. That needs a bKash merchant account and its API. EdgeTrade checks only the format of the ID and
that it is new; the seller checks the real payment, and an admin approves. If a paid trade is rejected, the seller must
return the BDT outside the app.

## 4.3 One-line answers

| Question | Answer |
|---|---|
| Who pays the fee? | The seller. It is taken from the seller's payment at approval (bKash: from their BDT wallet, held when they confirm) and added, in BDT, to `Settings.FeesEarnedBdt`. |
| Why can some ads not be paid by bKash? | The ad is not priced in BDT, or the seller has not saved a bKash number in Settings. |
| What if the seller has no BDT for the fee? | `Lock` throws `InsufficientFundsException`; the trade stays *AwaitingSeller* until they deposit some. |
| What happens to a frozen trader? | Cannot sign in (`LoginForm` checks `Status`), and their ads disappear (`u.Status = 'Active'` in `GetOrderBook`). |
| Can an admin be frozen? | No: `SetUserStatus` has `WHERE Role = 'Trader'`, and `UsersPage` refuses admins. |
| Why `static` `Session`? | One signed-in user per running app; every form can read it. |
| How do you avoid freezing the UI? | `async/await` for the rate download; database calls are short. |
| How many tests? | A test program runs 78 checks against a real database (sign-in, injection attempts, the full trade workflow, refunds, deposits, withdrawals, rate history), and after every step checks that each wallet's escrow equals its open ads plus held trades. |
| Where is DPI handling? | `app.manifest` (`dpiAware`), `AutoScaleMode.Dpi` on every form, and `ThemedGrid.ScaleControl`. |

---

# SECTION 5 — Button-by-Button Backend Trace

For every clickable thing: **Code** (file and line) → **Steps** → **SQL** (R = read, W = write) → **Transaction**
(all-or-nothing or not) → **Errors** shown → **After** (what the screen does).

**How a click reaches the code:** the designer file wires the event, e.g.
`this.btnDeposit.Click += new System.EventHandler(this.btnDeposit_Click);`. When you click, WinForms raises `Click`, and
the method runs. Controls marked **UI only** never touch the database.

## 5.1 Splash screen (`Forms/SplashForm.cs`)

No buttons. `SplashForm_Shown` (53) → `LoadAsync` (62) → `Rates.RefreshAsync()`:
* **Online:** HTTPS GET to open.er-api.com → **W** `UPDATE Currencies SET RateToBdt…` and `UPDATE/INSERT RateHistory`
  for each currency.
* **Offline:** **R** `SELECT … FROM Currencies`.
* **No database:** status "Database not found - run setup.sql" in red.

`tmrAnimation_Tick` (78) closes it with `DialogResult = OK`.

## 5.2 Sign-in screen (`Forms/LoginForm.cs`)

#### Sign in (also the Enter key, because `AcceptButton = btnSignIn`)
* **Code:** `btnSignIn_Click` (41).
* **Steps:** `Validator.IsBlank` → `UserRepository.Login` → hash check → Frozen check → `Session.Start(user)` → `Hide()`
  → `user.CreateDashboard().ShowDialog()` → on close `Session.End()` and `Show()`.
* **SQL:** **R** `SELECT … FROM dbo.Users WHERE Username = @Username`.
* **Errors:** "Enter your username and password." · "Wrong username or password." (same for both cases, so nobody can
  guess usernames) · "This account has been frozen by an admin." · "Cannot reach the database. Run setup.sql first."
* **After:** `TraderForm` or `AdminForm` opens.

#### Show password (**UI only**)
`chkShowPassword_CheckedChanged` (92) toggles `UseSystemPasswordChar`.

#### Create an account
`lnkCreateAccount_LinkClicked` (97) opens `RegisterForm` with `ShowDialog`. On OK it fills in the new username.

#### On opening (no click)
`LoginForm_Load` (21) refreshes rates only if the splash did not, then **R** `SELECT … FROM Currencies` into the rates
table.

## 5.3 Register (`Forms/RegisterForm.cs`)

#### Create account
* **Code:** `btnCreateAccount_Click` (28).
* **Steps:** checks in order: name, username format, email format, password length, passwords match, username free
  (`UsernameExists`), email free (`EmailExists`) → `UserRepository.Register`.
* **SQL:** **R** two `SELECT COUNT(*)`; then **W** `INSERT INTO dbo.Users … SELECT SCOPE_IDENTITY()` and **W**
  `INSERT INTO dbo.Wallets (UserId, CurrencyCode) SELECT @UserId, CurrencyCode FROM dbo.Currencies` (8 wallets).
* **Transaction:** yes, the user and the wallets together.
* **Errors:** one message at a time in `lblError`, and the cursor moves to the field.
* **After:** `DialogResult = OK`; the sign-in screen shows "Account created".

#### Back to sign in (also Esc)
`btnBackToSignIn_Click` (49): `DialogResult = Cancel`.

## 5.4 Trader window frame (`Forms/TraderForm.cs`)

| Button | Code | What happens |
|---|---|---|
| Marketplace, Wallets, My orders & trades, Analytics, History, Settings | lines 35–60 | `ShowPage(new XPage(), button)`: the old page is disposed, the new one fills `pnlContent`, the button gets the gradient tab, and `RefreshSidebar()` runs. |
| Refresh rates | `btnRefreshRates_Click` (65) | `await Rates.RefreshAsync()` (Section 5.1), then reopens the current page. |
| Sign out | `btnSignOut_Click` (75) | `Close()`: the sign-in screen comes back. |

`RefreshSidebar()` (114): **R** `GetWallets` (portfolio = `SUM(ValueInBase)`) and **R** `CountWaitingForMe` (the
"(1)" on My orders & trades).

## 5.5 Marketplace (`Forms/MarketplacePage.cs`)

#### Buy | Sell switch (**reads the database**)
`btnBuyTab_Click` (129) / `btnSellTab_Click` (144) set `_adSide` ("Sell" ads or "Buy" ads), recolour the switch
(mint / coral), then `LoadAds()` (72).

**SQL** (`OrderRepository.GetOrderBook`): **R** `SELECT … FROM dbo.Orders o JOIN Users u JOIN Currencies c JOIN
Currencies p WHERE o.Side = @Side AND o.PriceCurrency = @PriceCurrency AND o.Status = 'Open' AND u.Status = 'Active'
AND (@Currency IS NULL OR o.Currency = @Currency) AND (u.FullName LIKE '%' + @Search + '%' OR …) ORDER BY …`. It also calculates `VsLive` and each advertiser's
completed/rejected trade counts.

#### Currency chips and the currency drop-down
`chip_Click` (165) sets `cboCurrency.SelectedItem` to the chip's `Tag`; `cboCurrency_SelectedIndexChanged` (159) calls
`LoadAds()`. The chip for your own pricing currency is hidden.

#### Search box (**reads the database**)
`txtSearch_TextChanged` (175) → `LoadAds()`. The text goes to `GetOrderBook` as `@Search`, and the SQL looks for it with
`LIKE` in the trader's name and username and in the currency code and name. It is a parameter, so SQL injection does nothing.

#### Min. amount box, trader and price drop-downs (**filter in memory**)
`txtMinAmount_TextChanged` (170) and `cboFilter_SelectionChangeCommitted` (181, shared by `cboTrader` and `cboPrice`) call
`LoadAds()`. `BuildRowFilter()` (103) joins the conditions into one `DataView.RowFilter`, e.g.
`"CompletedTrades >= 1 AND VsLive >= -1 AND VsLive <= 1 AND RemainingQuantity >= 100"`.

#### Refresh
`btnRefresh_Click` (186) → `LoadAds()`.

#### My ads
`btnMyAds_Click` (225) → `((TraderForm)ParentForm).ShowMyOrders()`.

#### + Post ad
`btnPostAd_Click` (213) opens `PostAdForm` (5.6). On OK: `LoadAds()` and refresh the sidebar.

#### Buy USD / Sell USD (button in each row)
`dgvAds_CellContentClick` (192) checks the click was on `colAction`, reads the hidden `OrderId`, and opens
`TakeAdForm(orderId)` (5.7). On OK: MessageBox "Trade T-n opened…", `LoadAds()`, refresh the sidebar.

#### How the rows look (no click)
`dgvAds_CellFormatting` (251) turns the price into "125.01 BDT" and the button text into "Buy USD".
`dgvAds_CellPainting` (279) draws the avatar, the "vs. live" pill, the two-line availability and the rounded button.

## 5.6 Post ad (`Forms/PostAdForm.cs`)

#### I want to buy / I want to sell (**UI only**)
`btnSideBuy_Click` (50) / `btnSideSell_Click` (60) set `_side` and refresh the summary.

#### Currency drop-down, Quantity, Price (**UI only**)
`cboCurrency_SelectedIndexChanged` (70) fills in the live rate as the suggested price; `UpdateSummary` (90) shows the
allowed range and "This ad will lock …", calculated with a temporary `SellOrder` or `BuyOrder` (polymorphism).

#### Post ad
* **Code:** `btnPostAd_Click` (118).
* **Steps:** `TryReadAmount` (2 decimals for quantity, 4 for price) → `OrderRepository.PostOrder` (48).
* **SQL:** **R** `SELECT PriceBandPct, FeePct FROM Settings`; **R** two `SELECT RateToBdt FROM Currencies`; band
  check; **W** guarded `UPDATE Wallets` (Lock); **W** `INSERT INTO dbo.Orders … SELECT SCOPE_IDENTITY()`.
* **Transaction:** yes.
* **Errors:** quantity / price format · `PriceBandException` (with the allowed range) · `InsufficientFundsException`.
* **After:** `DialogResult = OK`.

## 5.7 Take an ad (`Forms/TakeAdForm.cs`)

#### On opening
`TakeAdForm_Load` (37): **R** `GetOrder`; title "Buy USD from @mehedi" or "Sell USD to @farhana"; the button turns coral
for selling.

#### Max (**UI only**)
`btnMax_Click` (137) fills in everything that is left.

#### Pay with: Wallet balance / bKash (**UI only**)
`btnPayWallet_Click` (92) / `btnPayBkash_Click` (107) switch `_payByBkash` and show or hide the transaction ID box
(`ShowSection`), with the seller's bKash number above it. If the seller has not saved a number, choosing bKash shows an
error instead. The choice is hidden when selling, or when the ad is not priced in BDT. See 6.7.

#### Typing the quantity (**UI only**)
`txtQuantity_TextChanged` (142) shows what you pay or give, and what you receive after approval (minus the fee if you
are the seller).

#### Buy USD / Sell USD (btnConfirm)
* **Code:** `btnConfirm_Click` (173) → `OrderRepository.TakeOrder` (113).
* **SQL, in order:** **R** `SELECT * FROM Orders WITH (UPDLOCK)`; **R** settings; **W** guarded `UPDATE Wallets`
  (taker's money → Escrow; skipped for bKash); **W** `UPDATE Orders SET RemainingQuantity = @Left, EscrowAmount = EscrowAmount - @Used,
  Status = CASE WHEN @Left = 0 THEN 'Filled' ELSE 'Open' END`; **W** `INSERT INTO dbo.Trades (… 'AwaitingSeller')` with `PaymentMethod` and `BkashTrxId`.
* **Transaction:** yes.
* **Errors:** "Enter the 10-character transaction ID…" (bKash without a valid ID) · "This bKash transaction ID was already
  used for another trade." · "This ad is no longer available." · `SelfTradeException` · "Only N USD is left on this ad." ·
  `InsufficientFundsException`.
* **After:** `TradeId` is set and `DialogResult = OK`.

## 5.8 Wallets (`Forms/WalletsPage.cs`)

On opening, `LoadWallets` (25): **R** `GetWallets` (each wallet's value in your pricing currency) and adds up the three
cards. Total = sum of values; Available and In escrow are split in proportion.

| Button | Code | Opens |
|---|---|---|
| + Deposit | `btnDeposit_Click` (62) | `DepositForm` for the selected row's currency |
| Withdraw | `btnWithdraw_Click` (74) | `WithdrawForm`; on OK reloads the wallets and the sidebar |

## 5.9 Deposit (`Forms/DepositForm.cs`)

#### Submit request
* **Code:** `btnSubmitRequest_Click` (30) → `WalletRepository.RequestDeposit` (40).
* **SQL:** **W** `INSERT INTO dbo.Transfers (… 'Deposit', … 'Pending')`.
* **Transaction:** single statement.
* **Errors:** amount format · "Enter the payment reference…".
* **After:** MessageBox "Deposit request sent…". **The wallet is not credited yet**: an admin must approve it (5.15).

## 5.10 Withdraw (`Forms/WithdrawForm.cs`)

#### Changing the currency
`cboCurrency_SelectedIndexChanged` (37): **R** `GetAvailable` → "Available: 1,050.00 USD".

#### Withdraw
* **Code:** `btnWithdraw_Click` (46) → `WalletRepository.Withdraw` (50).
* **SQL:** **W** guarded `UPDATE Wallets SET AvailableBalance = AvailableBalance - @Amount WHERE … AND AvailableBalance
  >= @Amount`; **W** `INSERT INTO dbo.Transfers (… 'Withdraw', … 'Completed')`.
* **Transaction:** yes.
* **Errors:** amount format · empty destination · `InsufficientFundsException`. Escrowed money can never be withdrawn.

## 5.11 My orders & trades (`Forms/MyOrdersPage.cs`)

On opening, `LoadData` (28): **R** `GetMyOrders` and **R** `GetMyTrades`.

#### Cancel selected ad
* **Code:** `btnCancelAd_Click` (35): select a row, check it is Open, Yes/No confirmation →
  `OrderRepository.CancelOrder` (84).
* **SQL:** **R** `SELECT * FROM Orders WITH (UPDLOCK) WHERE OrderId = @OrderId AND UserId = @UserId AND Status =
  'Open'`; **W** `UPDATE Wallets` (Release: Escrow → Available); **W** `UPDATE Orders SET Status = 'Cancelled',
  EscrowAmount = 0`.
* **Transaction:** yes. The `UserId` check means you can only cancel your own ad.
* **Errors:** "Select an ad…" · "Only open ads can be cancelled." · "This ad is no longer open."

#### Confirm payment received (seller only)
* **Code:** `btnConfirmPayment_Click` (68): the selected trade must have "I am = Seller" and status *AwaitingSeller*;
  Yes/No confirmation showing the amount → `TradeRepository.ConfirmPayment` (41).
* **SQL (one transaction):** **R** the trade `WITH (UPDLOCK) WHERE TradeId = @TradeId AND SellerId = @SellerId AND Status =
  'AwaitingSeller'` (no row → `InvalidOperationException`); bKash only: **W** `Lock` the fee from the seller's wallet; **W**
  `UPDATE dbo.Trades SET Status = 'AwaitingAdmin'`.
* **After:** the trade shows *Awaiting admin*.

#### + Post ad
Same as the Marketplace (5.5).

## 5.12 Analytics (`Forms/AnalyticsPage.cs`)

| Control | Code | What happens |
|---|---|---|
| Currency drop-down | `cboChartCurrency_SelectedIndexChanged` (119) | `DrawChart` (69): **R** `RateHistoryRepository.GetHistory` (each day's rate ÷ the pricing currency's rate), fills the two chart series, sets Now / High / Low / change. |
| 7D / 30D | `btn7Days_Click` (124) / `btn30Days_Click` (131) | Changes `_days` and redraws. |
| Amount, From, To | lines 171–181 | **UI only**: `UpdateConverter` uses `Rates.Price`. |
| ⇄ | `btnSwap_Click` (186) | **UI only**: swaps From and To. |
| Matrix | `FillMatrix` (201) | **UI only**: builds a `DataTable` of `Rates.Price(row, column)` for all 8 × 8 pairs. |

## 5.13 History (`Forms/HistoryPage.cs`)

On opening: **R** `WalletRepository.GetHistory`, i.e. trades `UNION ALL` transfers, newest first. No buttons.

## 5.14 Settings (`Forms/SettingsPage.cs`)

#### Use this currency
`btnUseThisCurrency_Click` (34) → **W** `UPDATE dbo.Users SET BaseCurrency = @Base WHERE UserId = @UserId`, then
`Session.CurrentUser.ChangeBaseCurrency(...)` and the sidebar refreshes. Every page now prices in that currency.

#### Save bKash number
`btnSaveBkashNumber_Click` (44): spaces and dashes are removed, then `Validator.IsValidBkashNumber` checks for 11 digits
starting 013–019 → `UserRepository.ChangeBkashNumber` (96): **W** `UPDATE dbo.Users SET BkashNumber = NULLIF(@Number, '')`.
An empty box removes the number, so buyers can then pay only from their wallet.

#### Change password
`btnChangePassword_Click` (62): new password 4+ characters and both boxes equal → `UserRepository.ChangePassword` (74):
**R** `SELECT PasswordHash`, verify the current password, then **W** `UPDATE Users SET PasswordHash = @Hash`. A wrong
current password shows "Your current password is wrong."

## 5.15 Admin pages

#### Admin window frame (`Forms/AdminForm.cs`)
Menu buttons (lines 31–46) work like the trader's. `RefreshSidebar` (93) shows the fees earned and puts the number of
items waiting on **Approvals (n)**: **R** `GetStats`.

#### Dashboard (`Forms/DashboardPage.cs`)
`LoadData` (25): **R** `AdminRepository.GetStats` (one query with 10 sub-queries: traders, frozen, open ads, completed
trades, volume in BDT, escrow in BDT, fees, trades to approve, trades waiting for the seller, deposits to approve) and
**R** `GetRecentTrades` (TOP 15). **Refresh** (40) reloads both.

#### Approvals (`Forms/ApprovalsPage.cs`)

| Button | Code | Backend | SQL |
|---|---|---|---|
| Approve (trade) | `btnApproveTrade_Click` (42) | `AdminRepository.ApproveTrade` (63) | **R** `SELECT * FROM Trades WITH (UPDLOCK)`; must be *AwaitingAdmin*; **W** ×2 `PayFromEscrow`; **W** ×2 `Credit` (bKash: the seller is not credited, only their held fee is taken); **W** `UPDATE Settings SET FeesEarnedBdt = FeesEarnedBdt + @Fee × rate`; **W** `UPDATE Trades SET Status = 'Completed', ReviewedAt = GETDATE()`. One transaction. |
| Reject (trade) | `btnRejectTrade_Click` (70) | `AdminRepository.RejectTrade` (101) | Locked read; must be *AwaitingSeller* or *AwaitingAdmin*; **W** ×2 `Release` (both refunded; bKash: only the seller's currency and held fee); **W** Status 'Rejected'. One transaction. |
| Approve (deposit) | `btnApproveDeposit_Click` (102) | `AdminRepository.ApproveDeposit` (156) | **R** `SELECT * FROM Transfers WITH (UPDLOCK) WHERE TransferId = @Id AND Status = 'Pending'`; **W** `Credit`; **W** Status 'Approved'. One transaction. |
| Reject (deposit) | `btnRejectDeposit_Click` (129) | `AdminRepository.RejectDeposit` (174) | **W** `UPDATE Transfers SET Status = 'Rejected' WHERE … AND Status = 'Pending'`. |

Each asks Yes/No first, and shows "Only trades the seller has confirmed can be approved." or "This deposit was already
reviewed." when the rule says no.

#### Users (`Forms/UsersPage.cs`)
**Freeze** (24) / **Unfreeze** (29) → `ChangeStatus` (34): refuses admins → `AdminRepository.SetUserStatus` (198): **W**
`UPDATE dbo.Users SET Status = @Status WHERE UserId = @UserId AND Role = 'Trader'`.

#### Market settings (`Forms/MarketSettingsPage.cs`)
* **Save settings** (36): band 0.01–50 with at most 2 decimals, fee 0–10 → `SaveSettings`: **W** `UPDATE dbo.Settings
  SET PriceBandPct = @Band, FeePct = @Fee`. New ads and trades use the new values straight away.
* **Refresh from API** (55): `Rates.RefreshAsync()` (Section 5.1), then reloads the rates table.

## 5.16 Quick map: every button → backend method → tables written

| Button | Backend method | Tables written |
|---|---|---|
| Sign in | `UserRepository.Login` | — |
| Create account | `UserRepository.Register` | Users, Wallets |
| Post ad | `OrderRepository.PostOrder` | Wallets, Orders |
| Buy / Sell (take an ad) | `OrderRepository.TakeOrder` | Wallets, Orders, Trades |
| Cancel selected ad | `OrderRepository.CancelOrder` | Wallets, Orders |
| Confirm payment received | `TradeRepository.ConfirmPayment` | Trades (bKash: also Wallets) |
| Submit request (deposit) | `WalletRepository.RequestDeposit` | Transfers |
| Withdraw | `WalletRepository.Withdraw` | Wallets, Transfers |
| Use this currency | `UserRepository.ChangeBaseCurrency` | Users |
| Change password | `UserRepository.ChangePassword` | Users |
| Refresh rates / Refresh from API | `Rates.RefreshAsync` → `CurrencyRepository.SaveRates` | Currencies, RateHistory |
| Approve trade | `AdminRepository.ApproveTrade` | Wallets, Settings, Trades |
| Reject trade | `AdminRepository.RejectTrade` | Wallets, Trades |
| Approve deposit | `AdminRepository.ApproveDeposit` | Wallets, Transfers |
| Reject deposit | `AdminRepository.RejectDeposit` | Transfers |
| Freeze / Unfreeze | `AdminRepository.SetUserStatus` | Users |
| Save settings | `AdminRepository.SaveSettings` | Settings |

---

# SECTION 6 — Held-Trade Workflow (seller confirmation + admin approval)

## 6.1 The rule in one sentence

Taking an ad never pays anyone: EdgeTrade holds both sides' money until the **seller** confirms the payment arrived
and an **admin** releases it. (If the buyer pays by bKash, only the seller's side is held: 6.7.)

## 6.2 The four statuses (`Trades.Status`)

```
AwaitingSeller ──(seller: Confirm payment received)──► AwaitingAdmin ──(admin: Approve)──► Completed
      │                                                     │
      └──────────────(admin: Reject)─────────────────────────┴──────────────────────────────► Rejected
```

The database `CHECK` constraint only allows these four values. Wallet and bKash trades use the same statuses.

## 6.3 Who holds what, at each step

Example: rafiq buys 100 USD from Mehedi's sell ad at 125.01 BDT (total 12,501 BDT, fee 62.505 BDT), paying from his
wallet. The bKash version is in 6.7.

| Step | rafiq's BDT | rafiq's USD | Mehedi's USD | Mehedi's BDT |
|---|---|---|---|---|
| Before | Available (enough for 12,501) | — | Escrow 350 (his ad) | — |
| Take (AwaitingSeller) | Available −12,501 → **Escrow +12,501** | — | **100 of his escrow now belongs to the trade** (ad left 250) | — |
| Confirm (AwaitingAdmin) | unchanged | — | unchanged | — |
| **Approve (Completed)** | Escrow −12,501 | **Available +100** | Escrow −100 | **Available +12,438.495** |
| *or* Reject (Rejected) | Escrow −12,501 → Available +12,501 | — | Escrow −100 → Available +100 | — |

The 62.505 BDT fee goes to `Settings.FeesEarnedBdt`. At every moment, each wallet's escrow equals the escrow of its
open ads plus the money in its held trades. The test program checks this after every step.

## 6.4 The code, method by method

| Step | Method | File:line |
|---|---|---|
| Take an ad | `OrderRepository.TakeOrder` | `Data/OrderRepository.cs:113` |
| Confirm | `TradeRepository.ConfirmPayment` | `Data/TradeRepository.cs:41` |
| Approve | `AdminRepository.ApproveTrade` | `Data/AdminRepository.cs:63` |
| Reject | `AdminRepository.RejectTrade` | `Data/AdminRepository.cs:101` |
| Lock / release / pay / credit | `WalletRepository.Lock`, `Release`, `PayFromEscrow`, `Credit` | `Data/WalletRepository.cs:95–127` |

## 6.5 The safety rules (all checked on the server)

* Only the trade's **seller** can confirm, and only while it is *AwaitingSeller* (the `WHERE` clause).
* The admin can **approve only after** the seller confirmed (`Status != 'AwaitingAdmin'` → error).
* Nothing can be approved or rejected twice: `LoadTrade` locks the row (`UPDLOCK`), then checks the status.
* A bKash trade needs a transaction ID that was never used before (`TakeOrder` and a unique index), and works only on Sell
  ads priced in BDT.
* While held, the money is in `EscrowBalance`, which withdrawals and new ads cannot use.

## 6.6 Viva-ready explanation

"In P2P trading the buyer pays outside the app, so the seller has to check the money really arrived. That is why
EdgeTrade does not pay anyone when an ad is taken: `TakeOrder` only moves the buyer's money into escrow and reserves
the seller's part of the ad, in one transaction, with status *AwaitingSeller*. The seller confirms with
`ConfirmPayment`, which can only change their own trade, and only once. Then only an admin can release it with
`ApproveTrade`, which pays both sides and collects the fee in one transaction, or reject it with `RejectTrade`, which
refunds both. Every rule is checked in the database layer, so it cannot be bypassed from the screen."

## 6.7 Paying by bKash instead of the wallet

When buying from an ad priced in BDT, the buyer can choose **Pay with: bKash**. The buyer pays the seller first and must
type the transaction ID in the same window; without a valid ID, `TakeAdForm` does not call `TakeOrder` and no trade opens.
The BDT goes straight to the seller, so EdgeTrade holds only the seller's currency. The statuses are the same as in 6.2.

| Step | rafiq (buyer) | mehedi (seller) |
|---|---|---|
| Take, with the ID (AwaitingSeller) | wallet unchanged; has paid 12,501 BDT by bKash | 100 USD of the ad's escrow belongs to the trade; sees the ID under **Payment** |
| Confirm (AwaitingAdmin) | — | 62.505 BDT fee: Available → Escrow |
| **Approve (Completed)** | **+100 USD** | Escrow −100 USD, Escrow −62.505 BDT (fee) |
| *or* Reject (Rejected) | wallet unchanged | 100 USD and any held fee go back to Available |

* **How does the buyer know where to pay?** The seller saves a bKash number in Settings (`Users.BkashNumber`), and
  `TakeAdForm` shows it above the transaction ID box.
* **Why is the buyer's wallet not locked?** They already paid by bKash; locking it too would charge them twice.
* **Why is the fee held from the seller's wallet?** The BDT never passes through EdgeTrade, so there is nothing to deduct it from.
* **What stops a reused ID?** `TakeOrder` checks it inside the transaction, and the unique index `UX_Trades_BkashTrxId` is the
  final guard. EdgeTrade cannot ask bKash whether an ID is real; that is why the seller must check it.
* **What if someone else takes the ad while the buyer is paying?** The trade is refused ("This ad is no longer available."),
  and the seller must return the bKash payment outside EdgeTrade.
* **If a bKash trade is rejected,** the seller must also return the BDT outside EdgeTrade. The admin sees this warning first.
