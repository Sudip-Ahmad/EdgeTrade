# EdgeTrade — Complete Defense Guideline

> A plain-English guide to every part of EdgeTrade, written for a CSC 2210 (OOP2) student who knows console C#
> but has never built a WinForms, SQL/ADO.NET or REST API project.
>
> Everything below was checked against the actual source code in this repository. Class and method names are
> exact, so you can open the file and point at the line during your viva.
>
> **Contents:** Section 1 big picture · Section 2 build guide · Section 3 built-in .NET reference · Section 4 viva cheat
> sheet · **Section 5 button-by-button backend trace**: every click, the methods it calls, the exact SQL it sends, the
> tables it changes, and every error message it can show · **Section 6 held-trade workflow**: why a P2P trade is held by
> EdgeTrade until the seller confirms the payment and an admin approves the release.

---

## Before you start: 8 corrections to remember

Some things people *assume* about EdgeTrade are not what the code does. If a faculty member asks, answer with the
**right** column.

| Common assumption | What EdgeTrade actually does |
|---|---|
| "8 database tables" | **11 tables.** The 8 core ones (`Users`, `Currencies`, `Wallets`, `MarketOrders`, `Trades`, `DepositRequests`, `TargetWatchers`, `PlatformSettings`) plus `CurrencyRateHistory` (daily rate snapshots for charts), `Withdrawals` and `AuditLogs` (admin activity feed). |
| "Binance Dark palette `#0B0E11` / `#181A20` / `#FCD535`" | **Violet Dusk palette** in `Utils/Theme.cs`: background `#1B1030`, panels `#24163F`, brand violet `#C549FF`, buy mint `#34E0A1`, sell coral `#FF6B93`, escrow gold `#FFD54F`. Only the *layout* is Binance-style (one Buy/Sell switch). |
| "`LogoHelper` class" | There is no `LogoHelper`. The logo and icon are loaded by `Theme.Logo` and `Theme.AppIcon` from embedded resources, and drawn by `Theme.DrawLogoTile` and the `LogoBox` control. |
| "`MarketOrder.ExecuteMatch()` / `LockEscrow()` are polymorphic" | The polymorphic members on `MarketOrder` are `OrderSide`, `EscrowCurrency` and `CalculateEscrowAmount()`. `LockEscrow()` exists on `CurrencyWallet` (in-memory rule) and `WalletRepository` (SQL). Trades run in `MarketOrderRepository.ExecuteTrade()`. |
| "Uses `Parameters.AddWithValue`" | Uses `new SqlParameter(...)` through `DbHelper.Param()`, `AmountParam()` and `RateParam()`. This is *safer*, because the decimal precision is set explicitly. |
| "Uses `SqlDataReader` / `DataView`" | Uses `SqlDataAdapter.Fill(DataTable)` everywhere (`DbHelper.ExecuteDataTable`). There is no reader or `DataView`. |
| "Uses `ComboBox`, `MessageBox`, `Form.Show`" | Uses the custom `ThemedDropDown`, the `ConfirmModal` / `Toaster` popups, and `ShowDialog()` / `ModalBase.ShowModal()`. |
| "Demo accounts: admin, rafiq, tanvir, nusrat" | **9 accounts**, all with password **`1234`**: `admin` (Admin) plus the traders `rafiq`, `tanvir`, `nusrat`, `farhana`, `imran`, `sadia`, `mehedi` and `arif`. |

---

# SECTION 1 — How EdgeTrade Works & Layered Architecture

## 1.1 What EdgeTrade is, in simple terms

EdgeTrade is a **peer-to-peer (P2P) currency exchange**. There is no bank in the middle: traders swap currencies
*with each other*, the way people do on Binance P2P.

* **Ads (orders).** A trader posts an ad:
  * a **Sell ad** ("I sell 450 USD at 125.01 BDT each"), called an *ask* or *Seller Rate*;
  * a **Buy ad** ("I buy 300 USD at 124.07 BDT each"), called a *bid* or *Buyer Rate*.
* **Two-sided marketplace.** The Marketplace page has one **Buy | Sell switch**:
  * **Buy** shows sellers' ads, cheapest first;
  * **Sell** shows buyers' ads, highest price first.
* **Escrow.** When you post an ad, the money that backs it is **locked** in your wallet so you cannot spend it twice:
  * a Sell ad locks the currency you sell (e.g. 450 USD);
  * a Buy ad locks the money you would pay (e.g. 300 × 124.07 BDT).

  Locked money sits in `Wallets.EscrowLockedBalance`. Spendable money sits in `Wallets.AvailableBalance`.
* **Live interbank rates.** Every 30 seconds the app downloads real exchange rates from
  `https://open.er-api.com/v6/latest/USD` and stores them in the database.
* **±5% price band.** An ad's price must stay within ±5% of that live rate, otherwise it is rejected with a
  `PriceBandViolationException`. This stops scams and typos such as "1 USD = 1250 BDT".
* **Held trades (seller confirmation + admin approval).** Taking an ad does **not** move money straight away. The
  buyer's payment and the seller's currency are both **held by EdgeTrade** (in escrow). The seller must confirm the
  payment has arrived, and then **only an admin** can approve the release. An admin can also reject the trade, which
  refunds everyone. Full details are in Section 6.
* **0.50% platform fee.** On every trade the seller pays a 0.50% fee. It is calculated when the trade opens and
  collected into `PlatformSettings.TotalEarnedFeesBdt` when the admin approves the release.
* **Per-user pricing currency (`BaseCurrency`).** Each user chooses the currency the marketplace is *priced in*:
  * `rafiq` sees prices in **BDT** ("1 USD = 125.01 BDT");
  * `nusrat` (base EUR) sees the same market in **EUR** ("1 USD = 0.92 EUR").

  It is chosen at registration and can be changed in Settings.
* **Admin side.** The admin can:
  * approve or reject deposit requests;
  * change the band and the fee;
  * add or disable currencies;
  * freeze users and force-cancel ads.

  Every important action is written to an audit feed.

### The one formula you must know

All rates are stored as **"how many BDT is 1 unit worth"** (`Currencies.LastApiRateToBdt`). The price of one currency
in any other currency is a simple division:

```
price of 1 TARGET in BASE  =  TargetRateToBdt / BaseRateToBdt
```

Example from the seed data:

* `USD = 124.823133` BDT and `EUR = 135.070675` BDT;
* so 1 USD in EUR = 124.823133 / 135.070675 = **0.924132 EUR**.

This is `CurrencyConverter.CrossRate()`.

## 1.2 The layers

EdgeTrade is split into layers. Each layer only talks to the one below it.

```mermaid
flowchart TD
    A["Forms/ & UserControls/<br/>(what you see and click)<br/>LoginForm, MarketplaceView, PostAdModal..."] --> B
    B["Models/<br/>(OOP domain objects + custom exceptions)<br/>User/Trader/Admin, MarketOrder/SellOfferOrder/BuyBidOrder,<br/>CurrencyWallet, PriceBandViolationException..."]
    A --> C["Services/<br/>(live FX rates)<br/>LiveApiRateService, OfflineMockRateService,<br/>LiveRateStore, CurrencyCatalog"]
    A --> D["Data/<br/>(ADO.NET repositories)<br/>UserRepository, WalletRepository, MarketOrderRepository,<br/>TradeRepository, AdminRepository, AuditRepository, RateHistoryRepository"]
    D --> B
    C --> D
    D --> E[("EdgeTradeDB<br/>SQL Server LocalDB<br/>11 tables")]
    C --> F(("open.er-api.com<br/>REST API"))
    G["Utils/ (used by every layer)<br/>PasswordHasher, Session, Validator,<br/>CurrencyConverter, Theme"] -.-> A
    G -.-> D
```

The same thing as an arrow block, if Mermaid does not render:

```
 ┌───────────────────────────────────────────────┐
 │ Forms/ + UserControls/   (UI: buttons, grids)  │   ← you click here
 └───────────────┬───────────────────────────────┘
                 │ calls methods / reads objects
     ┌───────────┴───────────┐
     ▼                       ▼
 ┌──────────┐          ┌──────────────┐
 │ Models/  │          │ Services/    │──── HTTPS ───► open.er-api.com
 │ (OOP)    │          │ (live rates) │
 └────▲─────┘          └──────┬───────┘
      │ objects built from    │ saves rates
      │ database rows         ▼
 ┌────┴──────────────────────────────────────┐
 │ Data/  (ADO.NET repositories + DbHelper)   │
 └──────────────────────┬────────────────────┘
                        │ SqlConnection / SqlCommand / SqlTransaction
                        ▼
              ┌───────────────────┐
              │ EdgeTradeDB       │  (LocalDB, 11 tables)
              └───────────────────┘
 Utils/ (Session, Validator, PasswordHasher, CurrencyConverter, Theme) is used by all layers.
```

## 1.3 One button click, end to end

Here is what happens when trader `rafiq` clicks **Buy USD** on Mehedi's ad and then **Confirm purchase**. A trade now
takes **three clicks by three different people** before any money moves.

```
STEP 1 — rafiq (buyer) opens the trade
1. MarketplaceView.Grid_ButtonClick        (UserControls/MarketplaceView.cs)
      └─ opens BuyFromSellerModal (inherits TakeOrderModalBase)
2. "Confirm purchase" button → Confirm_Click → ConfirmTrade() → Execute()   (Forms/TakeOrderModalBase.cs)
      ├─ await LiveRateStore.RefreshIfStaleAsync(30s)    (Services: make sure the live rate is fresh)
      └─ await Task.Run(() => _orders.ExecuteTrade(orderId, takerId, qty))
3. MarketOrderRepository.ExecuteTrade      (Data/MarketOrderRepository.cs)
      └─ DbHelper.ExecuteInTransaction(...)  — ONE SqlTransaction:
           a. LoadOrderForUpdate   (SELECT ... WITH (UPDLOCK) — locks the order row)
           b. self-trade check      → throws SelfTradeException            (Models)
           c. order.ValidateFillQuantity(qty)  (Models: MarketOrder method)
           d. ValidatePriceBand    → throws PriceBandViolationException     (Models)
           e. WalletRepository.LockEscrow (buyer's BDT payment: Available → Escrow, HELD by EdgeTrade)
                                   → throws InsufficientAvailableFundsException (Models)
           f. Mehedi's USD stays in escrow, now reserved for this trade (order quantity −100)
           g. UPDATE MarketOrders, INSERT Trades (Status = 'AwaitingSeller'), INSERT AuditLogs
           h. Commit  — or Rollback on ANY exception
4. Toast "Trade T-00008 opened — funds are held by EdgeTrade…" and a ReceiptModal marked "P2P TRADE ON HOLD"

STEP 2 — mehedi (seller) confirms the payment arrived
5. My orders › Trades › "Confirm payment received" → MarketOrderRepository.ConfirmPaymentReceived
      └─ transaction: lock the trade row, check he is the seller, Status 'AwaitingSeller' → 'AwaitingAdmin'

STEP 3 — admin approves the release
6. Approvals › "P2P trades held by EdgeTrade" › Approve → AdminRepository.ApproveTrade
      └─ transaction (MarketOrderRepository.ApproveTradeCore):
           ConsumeEscrow ×2 (rafiq's held BDT, mehedi's held USD) → CreditAvailable ×2
           (rafiq +100 USD, mehedi +BDT minus fee) → fee into TotalEarnedFeesBdt
           → Status 'Completed' → audit line
7. NotifyDataChanged() → ShellFormBase.RefreshAllViews() → every page reloads its data
```

If step 3e fails (not enough BDT), **nothing** in steps a–g is saved, because the whole transaction rolls back. The
dialog's `catch (InsufficientAvailableFundsException ex)` shows the message in a red box. If the admin **rejects** the
trade instead of approving it, every held amount goes back to its owner (Section 6).

---

# SECTION 2 — Step-by-Step Build Guide (as a developer would build it)

The order below is the order a sensible developer follows: **database first, then helpers, then the OOP model,
then the live API, then the repositories, and the UI last.** Each layer can be tested before the next exists.

## Step 0 — Create the project

1. In Visual Studio: **New Project → Windows Forms App (.NET Framework)**, framework **4.8**, name `EdgeTrade`.
2. C# version: .NET Framework 4.8 defaults to **C# 7.3**. That rules out file-scoped namespaces, `record` types and
   nullable annotations such as `string?`. Every file uses the classic `namespace EdgeTrade.X { ... }` block.
3. Add references (right-click **References → Add Reference → Assemblies**):
   * `System.Configuration`, to read `App.config`;
   * `System.Net.Http`, for `HttpClient`;
   * `System.Web.Extensions`, for `JavaScriptSerializer`, the JSON parser.

   `System.Data` (ADO.NET) and `System.Security.Cryptography` (SHA-256) are already included. **No NuGet packages
   are used.**
4. Create the folders: `Models/`, `Data/`, `Services/`, `Utils/`, `Controls/`, `Forms/`, `UserControls/`, `Assets/`.
5. The default `Form1.cs` from the template is still in the project but is **never used**. `Program.cs` starts
   `SplashForm` and then `LoginForm`.

## Step 1 — Database design (`setup.sql` → `EdgeTradeDB`)

**How to run it:** `sqlcmd -S "(localdb)\MSSQLLocalDB" -f 65001 -i setup.sql`. The `-f 65001` switch means "read the
file as UTF-8", so symbols like ৳ and € survive.

**Warning:** the script **drops and recreates** every table, so all data is reset to the demo state. That is handy
before a demo.

### 1.1 The 11 tables

| Table | One row = | Key columns & why they exist |
|---|---|---|
| `Currencies` | one currency (60 seeded) | `CurrencyCode CHAR(3)` primary key (ISO code, e.g. `USD`). `LastApiRateToBdt DECIMAL(18,6)` is the latest live rate (BDT per 1 unit), with `CHECK (> 0)` because a zero rate would break the division. `IsActive` lets the admin disable a currency without deleting it, since old trades still reference it. |
| `Users` | one account | `Username` and `Email` are `UNIQUE`, so there are no duplicate logins. `PasswordHash NVARCHAR(64)` is a SHA-256 hex string; the password itself is **never** stored. `Role CHECK IN ('Admin','Trader')` and `Status CHECK IN ('Active','Pending','Suspended')` mean only legal values can be stored. `BaseCurrency CHAR(3) DEFAULT 'BDT'` is a **foreign key** to `Currencies`, so a user cannot price in a currency that does not exist. |
| `Wallets` | one user's balance in one currency | `AvailableBalance` (spendable) and `EscrowLockedBalance` (locked by open ads), both `DECIMAL(18,4)` with `CHECK (>= 0)`, so a bug can never make a balance negative. `UNIQUE (UserId, CurrencyCode)` gives one wallet per currency per user. |
| `MarketOrders` | one ad | `OrderSide CHECK IN ('SellOffer','BuyBid')`. `BaseCurrency` is what is bought or sold; `QuoteCurrency` is what it is priced in. `TotalQuantity`, `RemainingQuantity`, `MinOrderLimit`, `MaxOrderLimit`, `OfferedRate DECIMAL(18,6)`, `EscrowLockedAmount`, and `Status` (Open / PartiallyFilled / Filled / Cancelled). Table-level CHECKs: `BaseCurrency <> QuoteCurrency`, `0 <= Remaining <= Total`, `Max >= Min`. Index `IX_MarketOrders_Book (QuoteCurrency, OrderSide, Status)` makes the order-book query fast. |
| `Trades` | one trade (a fill), from opening to release | `OrderId` FK, `BuyerUserId`, `SellerUserId`, `TradedQuantity`, `AgreedRate`, `QuoteTotalAmount`, `PlatformFeeAmount`. **`Status CHECK IN ('AwaitingSeller','AwaitingAdmin','Completed','Rejected')`**: the held-trade workflow (seeded history defaults to `Completed`). `OrderEscrowUsed` records how much of the ad's escrow the trade reserved, so a rejection can put it back exactly. `SellerConfirmedAt`, `ReviewedByAdminId` (FK to Users), `ReviewedAt` and `AdminNote` record who did what and when. **`CHECK (BuyerUserId <> SellerUserId)`**: the self-trade rule is enforced by the database too, as a second line of defence. |
| `DepositRequests` | one "please credit my wallet" request | `Amount CHECK (> 0)`, `PaymentMethod`, `ReferenceNo`, `Status` (Pending / Approved / Rejected), `ReviewedByAdminId` (FK to Users, nullable until reviewed), `AdminNote`, `ReviewedAt`. |
| `TargetWatchers` | one price alert | `Direction CHECK IN ('BuyBelow','SellAbove')`, `TargetRate`, `Amount`, `Status` (Watching / Triggered / Cancelled). |
| `PlatformSettings` | the **single** settings row | `CHECK (SettingId = 1)` guarantees there is only one row. `MaxPriceBandPct DECIMAL(5,2)` (default 5.00, allowed 0–50), `PlatformFeePct` (0.50, allowed 0–10), `DailyLimitBdt`, `TotalEarnedFeesBdt` (the treasury). |
| `CurrencyRateHistory` | one currency's rate on one day | `UNIQUE (CurrencyCode, RateDate)` keeps one snapshot per day, used for the 7D/30D charts. |
| `Withdrawals` | one completed payout | `Amount`, `Destination`, `Status`. |
| `AuditLogs` | one activity-feed line | `Actor`, `Action`, `Level CHECK IN ('info','success','warning','error')`. Indexed by `CreatedAt DESC`, newest first. |

**Drop order matters.** The script drops tables in reverse dependency order, e.g. `Trades` before `MarketOrders`
before `Users`. A table cannot be dropped while a foreign key still points at it.

### 1.2 Why `DECIMAL(18,4)` and `DECIMAL(18,6)` and never `FLOAT`

* `FLOAT`/`REAL` (and C# `double`) store numbers in **binary**, so `0.1 + 0.2` becomes `0.30000000000000004`.
  For money that means balances that are off by tiny fractions, and checks like `balance >= amount` failing for no
  visible reason.
* `DECIMAL` stores **exact base-10 digits**, so `0.1 + 0.2 = 0.3` exactly. C#'s `decimal` type matches it.
* `(18,4)` means 18 digits in total, 4 after the point. It is used for **amounts**, because 4 decimals is enough
  for any currency.
* `(18,6)` is used for **rates**, which need more precision: 1 IDR = 0.006770 BDT would lose its value with 4 decimals.
* `DECIMAL(5,2)` is used for percentages (5.00, 0.50).

### 1.3 Seed data (what is in the database after `setup.sql`)

* **60 currencies.** Rates are a snapshot of open.er-api.com and are refreshed live when the app runs.
* **9 users**, all with password `1234`. The SQL stores the SHA-256 of `1234`:
  `03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4`.

  | Username | Role | Pricing (`BaseCurrency`) | Notable balances |
  |---|---|---|---|
  | `admin` | Admin | BDT | — |
  | `rafiq` | Trader | BDT | 285,000 BDT, 520 USD, 100 EUR, 50 GBP, 800 SAR |
  | `tanvir` | Trader | USD | 3,000 USD |
  | `nusrat` | Trader | EUR | 1,500 EUR, 500 USD |
  | `farhana`, `sadia`, `mehedi` | Trader | BDT | large BDT balances plus a few foreign currencies |
  | `imran` | Trader | AED | 18,000 AED, 2,500 SAR, 40 KWD |
  | `arif` | Trader | GBP | 2,400 GBP, 900 USD |

* **Wallets.** One per user per active currency, created with `CROSS JOIN` and starting at 0. Balances are then set
  with an `UPDATE ... FROM (VALUES ...)`.
* **46 ads** (43 open, 3 closed history), priced *relative to the live rate*. For example `PctVsApi = 0.15` means 0.15% above the rate, so every
  seeded ad is inside the ±5% band. Their escrow is calculated in SQL, so wallets and ads always agree.
* **7 historical trades**, 5 deposit requests (**2 Pending**, for the admin demo: rafiq 50,000 BDT via bKash and
  nusrat 1,000 EUR), 3 withdrawals and 3 target watchers.
* **31 days of rate history.** A smooth `SIN()`-based wiggle of about ±1.5% around each rate, so the charts have a
  shape on day one.
* **14 audit log lines.**

## Step 2 — Configuration & core helpers

### 2.1 `App.config`: where the connection string lives

```xml
<connectionStrings>
    <add name="EdgeTradeDB"
         connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=EdgeTradeDB;Integrated Security=True"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

* **Why not hard-code it in C#?** To move to a real SQL Server you would only edit this XML file, with no recompiling.
* `Integrated Security=True` means "log in as the current Windows user", so no password sits in the file.
* `(localdb)\MSSQLLocalDB` is the free developer edition of SQL Server that ships with Visual Studio.

### 2.2 `Data/DbHelper.cs`: running SQL safely

`DbHelper` is a `static class`: you never create it with `new`; you call `DbHelper.Something(...)`. It does six jobs.

1. **Read the connection string.** `ConfigurationManager.ConnectionStrings["EdgeTradeDB"]` throws a clear error if it
   is missing.
2. **Open connections.** `OpenConnection()` opens a `SqlConnection`. If opening fails, it disposes the connection
   before rethrowing.
3. **Build parameters (SQL-injection defence).** Values are never glued into the SQL text:
   ```csharp
   public static SqlParameter Param(string name, object value)
   {
       return new SqlParameter(name, value ?? DBNull.Value);   // C# null becomes SQL NULL
   }
   public static SqlParameter AmountParam(string name, decimal value) { return DecimalParam(name, value, 18, 4); }
   public static SqlParameter RateParam(string name, decimal value)   { return DecimalParam(name, value, 18, 6); }
   ```
4. **Execute commands**, each with two overloads (versions):
   * one that opens its own connection, for simple reads;
   * one that takes an existing `SqlConnection` and `SqlTransaction`, so several commands can share **one
     transaction**.

   The methods are `ExecuteNonQuery` (INSERT/UPDATE/DELETE; returns the number of rows changed), `ExecuteScalar`
   (one value, such as a new ID), `ExecuteDataTable` (a whole result table) and `ExecuteDataRow` (the first row
   or `null`).
5. **Run transactions.** `ExecuteInTransaction<T>(work)` opens a connection, begins a transaction, runs your code,
   **commits** if it finished, or **rolls back and rethrows** if anything threw. `RunInTransaction` is the same
   without a return value.
6. **Convert values safely.** `GetString`, `GetInt`, `GetDecimal`, `GetDateTime` and `GetBool` turn a database
   `NULL` (`DBNull.Value`) into `null`, `0`, `DateTime.MinValue` or `false` instead of crashing.

### 2.3 `Utils/PasswordHasher.cs`: SHA-256

```csharp
using (SHA256 sha = SHA256.Create())
{
    byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plainText)); // text → bytes → 32-byte hash
    StringBuilder builder = new StringBuilder(bytes.Length * 2);
    foreach (byte b in bytes)
    {
        builder.Append(b.ToString("x2"));   // each byte → 2 lowercase hex characters
    }
    return builder.ToString();              // 64-character string, e.g. "03ac6742..."
}
```

* **Hashing is one-way.** You can turn `1234` into the hash, but never the hash back into `1234`.
* **At login** the typed password is hashed and compared with the stored hash (`Verify`).
* `Verify` uses a **constant-time comparison** (`diff |= computed[i] ^ expected[i]`), which takes the same time
  whether the first or last character differs. That prevents "timing attacks".
* *Honest limitation to mention if asked:* plain SHA-256 without a salt is weaker than bcrypt or PBKDF2, because two
  users with the same password get the same hash. It was chosen because the course allows built-in libraries only,
  and it matches the seed data.

### 2.4 `Utils/Session.cs`: who is logged in

A `static class` with `public static User CurrentUser { get; private set; }`.

* `Session.Start(user)` is called once after login; `Session.Logout()` clears it.
* `Session.RequireUser()` returns the user or throws `InvalidOperationException` ("No user is signed in.").
* Because it is static, **any** class can ask who is logged in without the user being passed around.

### 2.5 `Utils/Validator.cs`: input rules shared by UI and repositories

It uses `Regex` patterns:

* username `^[A-Za-z0-9_.]{3,30}$`;
* email `^[^@\s]+@[^@\s]+\.[^@\s]+$`;
* phone `^\+?[0-9]{7,15}$`;
* currency code `^[A-Z]{3}$`.

Other helpers:

* `TryParsePositiveDecimal(text, out value)` tries the user's culture first, then the invariant culture. So both
  `1,234.5` and `1234.5` work.
* `NormalizeCurrencyCode("usd")` returns `"USD"`, or throws if the code is invalid.
* `MinPasswordLength = 4`.

The same validation runs **twice**: in the form, for a friendly message, and in the repository, as the real
guarantee. Never trust only the UI.

### 2.6 `Utils/CurrencyConverter.cs`: cross-rates in the user's `BaseCurrency`

* `CrossRate(targetRateToBdt, baseRateToBdt)` returns `target / base`, rounded to 6 decimals with
  `MidpointRounding.AwayFromZero` (normal "school" rounding: 2.5 → 3).
* `GetRateInUserBaseCurrency("USD", rates)` returns the price of 1 USD in `Session.CurrentUser.BaseCurrency`.
* `Convert(amount, from, to, rates)` returns `amount × fromRate / toRate`.
* `DeviationPercent(offered, benchmark)` returns `(offered − benchmark) / benchmark × 100`, the "vs. API %"
  shown on every ad.
* `FormatAmount` / `FormatRate` format numbers with `CultureInfo.InvariantCulture`, so the decimal point is always
  `.`, even on a PC set to a locale that uses `,`.

### 2.7 `Utils/Theme.cs`, `DpiAwareness.cs`, `DesignerPreview.cs` (UI helpers)

* **`Theme`** is the design system, so no form hard-codes colours:
  * the palette (`Theme.Violet`, `Theme.Buy`, …);
  * fonts: Segoe UI Variable for text, Cascadia Mono for numbers, Segoe Fluent Icons for icons;
  * `Theme.S(px)`, which scales pixel sizes for 125–150% screens;
  * icon glyphs, logo loading, and rounded-rectangle drawing.
* **`DpiAwareness.Enable()`** is the **first line of `Main`**. It tells Windows the app draws itself at the real screen
  scale, so text stays sharp instead of being stretched and blurry.
* **`DesignerPreview`** lets the Visual Studio designer show a static preview of each screen. At runtime it deletes
  the preview controls (all named `designer…`) before the real UI is built in code.

## Step 3 — OOP domain models & custom exceptions (`Models/`)

This is the heart of the OOP2 marks. Each class is listed with the concept it demonstrates.

### 3.1 `User` (abstract) → `Trader`, `Admin`

```csharp
public abstract class User
{
    private readonly int _userId;          // set once in the constructor, never changes
    private readonly string _username;
    private readonly DateTime _createdAt;

    public string FullName { get; private set; }      // readable everywhere, changeable only inside User
    public string BaseCurrency { get; private set; }  // the marketplace pricing currency

    public abstract string Role { get; }    // each subclass MUST answer "Admin" or "Trader"
    public abstract Form CreateDashboard(); // each subclass MUST say which window it opens
    ...
}
```

* **Encapsulation, two styles:**
  * `readonly` fields (`_userId`, `_username`, `_createdAt`) can never change after construction. An ID must never
    change.
  * `{ get; private set; }` properties (`FullName`, `Email`, `Phone`, `Status`, `BaseCurrency`) *can* change, but only
    through `User`'s own methods: `UpdatePreferences()`, `ChangeBaseCurrency()`, `ChangeStatus()`.
    `ChangeStatus` also validates the value. Outside code cannot write `user.Status = "hacker"`.
* **Abstraction:** `User` is `abstract`, so `new User(...)` is impossible; only a `Trader` or an `Admin` can exist.
* **Inheritance:** `public class Trader : User` and `public class Admin : User`. Both constructors call
  `: base(userId, fullName, ...)`, so the shared fields are set once, in `User`.
* **Polymorphism:**
  ```csharp
  // Trader.cs
  public override Form CreateDashboard() { return new TraderShellForm(this); }
  // Admin.cs
  public override Form CreateDashboard() { return new AdminShellForm(this); }
  // LoginForm.SignIn — the SAME line works for both:
  using (Form dashboard = user.CreateDashboard()) { result = dashboard.ShowDialog(); }
  ```
  `LoginForm` never asks "is this an admin?". The object itself knows which window to open.
* **Factory method:** `User.Create(..., role, ...)` is a `static` method that reads the database `Role` column and
  returns `new Admin(...)` or `new Trader(...)`. `UserRepository.MapUser()` uses it to turn a database row into the
  right object.

### 3.2 `MarketOrder` (abstract) → `SellOfferOrder`, `BuyBidOrder`

* **Immutable facts:** order id, creator, currencies, quantities, limits and rate are `readonly` fields with
  get-only properties.
* **Changing state:** `RemainingQuantity`, `EscrowLockedAmount` and `Status` are `{ get; private set; }`.
* **Constants** replace "magic strings": `SideSellOffer = "SellOffer"`, `StatusOpen = "Open"`, and so on.
* **Abstract members:**

  | Member | `SellOfferOrder` | `BuyBidOrder` |
  |---|---|---|
  | `OrderSide` | `"SellOffer"` | `"BuyBid"` |
  | `EscrowCurrency` | `BaseCurrency`: the seller locks the coins they sell | `QuoteCurrency`: the buyer locks the money they pay |
  | `CalculateEscrowAmount(qty)` | `qty` | `qty × OfferedRate` (via `CalculateQuoteTotal`) |

  `MarketOrderRepository.CreateOrder` uses these without an `if`:
  ```csharp
  MarketOrder draft = MarketOrder.Create(side, 0, userId, null, baseCode, quoteCode, qty, qty, min, max, rate, 0m, ...);
  decimal escrow = draft.CalculateEscrowAmount(qty);              // polymorphic call
  WalletRepository.LockEscrow(conn, tx, userId, draft.EscrowCurrency, escrow);
  ```
* **Shared, non-virtual behaviour:**
  * `CalculateQuoteTotal(qty)`;
  * `ValidateFillQuantity(qty)`, which throws if the order is closed, the quantity is ≤ 0, more than remains, or
    outside the min/max limits;
  * `EffectiveMinFill` / `EffectiveMaxFill`: if only 30 remain but the minimum is 50, you may take the last 30;
  * `PairSymbol` ("USD/BDT"), `FilledQuantity` and `IsActive`.
* **Factory:** `MarketOrder.Create(orderSide, ...)` returns the right subclass, just like `User.Create`.
* **`override ToString()`** gives a readable description for debugging.

### 3.3 `CurrencyWallet` (encapsulated balance object)

* `readonly` `_walletId`, `_userId` and `_currencyCode`.
* `AvailableBalance`, `EscrowLockedBalance` and `UpdatedAt` are `{ get; private set; }`. The only way to change money
  is through a method that checks the rules:
  * `Credit(amount)` adds to Available;
  * `Debit(amount)` throws `InsufficientAvailableFundsException` if Available < amount;
  * `LockEscrow(amount)` moves money from Available to Escrow (same check);
  * `ReleaseEscrow(amount)` moves it back from Escrow to Available (cancel an ad);
  * `ConsumeEscrow(amount)` removes it from Escrow (paid to the counterparty in a trade).
* The constructor rejects negative balances, and `TotalBalance = Available + Escrow` is a computed property.
* The **database is the source of truth.** `WalletRepository` enforces the same rules in SQL. This class keeps
  in-memory copies (shown on the Wallets page) consistent with the same rules.

### 3.4 Custom exceptions (all `: Exception`)

| Exception | Thrown when | Extra properties |
|---|---|---|
| `InsufficientAvailableFundsException` | a debit or escrow lock is larger than the Available balance | `CurrencyCode`, `RequiredAmount`, `AvailableAmount`, computed `Shortfall` |
| `PriceBandViolationException` | an ad's rate is more than ±band% from the live benchmark | `OfferedRate`, `BenchmarkRate`, `DeviationPct`, `MaxBandPct`, `LowerBound`, `UpperBound`. The message states the **exact allowed range**, e.g. "Allowed range (±5.00%): 118.582 – 131.0643 BDT". |
| `SelfTradeException` | you try to take your own ad | `OrderId`, `UserId` |

* **Constructor chaining.** Each one passes its message up with `: base(message)`. `PriceBandViolationException`
  also chains its own constructors with `: this(...)`: the 4-argument version calls the 6-argument one.
* **Static helpers.** `CalculateLowerBound` / `CalculateUpperBound` are `public static`, so the UI can show the band
  *before* the user submits (PostAdModal's "Band 118.582 – 131.0643" hint).
* **Why custom exceptions?** The UI can react differently to each one:
  ```csharp
  catch (PriceBandViolationException ex) { ShowError(ex.Message); _rate.Focus(); }        // focus the price box
  catch (InsufficientAvailableFundsException ex) { ShowError(ex.Message + " Deposit funds from the Wallets page first."); }
  ```

## Step 4 — Live FX REST API & offline fallback (`Services/`)

### 4.1 `IExchangeRateProvider` (interface)

```csharp
public interface IExchangeRateProvider
{
    Task<Dictionary<string, decimal>> FetchLatestRatesInBdtAsync();  // "USD" → 124.823133 ...
    bool IsLiveApiConnected { get; }
    DateTime LastUpdated { get; }
}
```

Two classes implement it: `LiveApiRateService` (internet) and `OfflineMockRateService` (database cache or
built-in defaults). `LiveRateStore` only knows the *interface*, so you can swap the source with
`LiveRateStore.UseProvider(new OfflineMockRateService())` without changing anything else. That is **programming
to an interface**.

### 4.2 `LiveApiRateService`: fetching `https://open.er-api.com/v6/latest/USD`

1. **TLS 1.2.** `EnsureTls12()` sets `ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12`. .NET 4.8 can
   default to old TLS versions that the API refuses. `Program.Main` also sets it on startup.
2. **Download asynchronously, with a 6-second timeout.**
   ```csharp
   using (CancellationTokenSource cts = new CancellationTokenSource(RequestTimeout))
   using (HttpResponseMessage response = await Http.GetAsync(url, cts.Token).ConfigureAwait(false))
   {
       response.EnsureSuccessStatusCode();                       // throws on HTTP 404/500
       return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
   }
   ```
   `Http` is **one shared `static readonly HttpClient`**. Creating a new `HttpClient` per request can exhaust network
   sockets; this is a well-known .NET trap.
3. **Parse the JSON** with `JavaScriptSerializer`. The response looks like
   `{ "result":"success", "rates": { "USD":1, "BDT":124.82, "EUR":0.924, ... } }`.
   `ParseUsdRates` checks that `result == "success"` and reads the `rates` dictionary.
4. **Convert from "per USD" to "BDT per unit"** in `BuildRatesToBdt`:
   * `BDT = 1`;
   * `USD = usdToBdt`;
   * any other currency `C = usdToBdt / unitsPerUsd[C]`.

   Example: EUR = 124.82 / 0.924 ≈ 135.07 BDT.
5. **Save to the database** in `PersistRates`, inside one transaction:
   * `UPDATE Currencies SET LastApiRateToBdt = ...` for every active currency;
   * upsert today's row in `CurrencyRateHistory` (`RateHistoryRepository.UpsertTodaySnapshot`).

   This is why the **price-band check in SQL always uses the latest live rate.**
6. **Fall back if anything fails.** On any exception (no internet, timeout, bad JSON), the `catch` block sets
   `IsLiveApiConnected = false` and returns `_fallback.FetchLatestRatesInBdtAsync()`. The app keeps working; the
   ribbon simply shows **OFFLINE CACHE** in amber instead of **LIVE API** in green.
7. `LastAllRatesToBdt` keeps *every* currency the API quoted (about 160), even ones EdgeTrade does not trade yet. The
   admin's **Add currency** dialog lists those.

### 4.3 `OfflineMockRateService`

* Reads the last saved `LastApiRateToBdt` values from the database.
* If the database is also down, it returns 5 built-in demo rates (BDT, USD, EUR, GBP, SAR), so the UI can still
  draw something.
* `IsLiveApiConnected` always returns `false`.

### 4.4 `LiveRateStore`: the app-wide rate cache

* A `static class` holding the latest `Dictionary<string, decimal>` of rates, with `lock (Sync)` around every read
  and write. Rates arrive on a background thread while the UI reads them, and the lock stops the two from
  colliding.
* `RefreshAsync()` **shares one in-flight request**: if the timer and the Refresh button fire at the same moment, only
  one HTTP call is made.
* `RefreshIfStaleAsync(maxAge)` only downloads if the rates are older than `maxAge`. It is used before posting an ad
  or taking a trade.
* **`public static event EventHandler RatesUpdated;`** is raised after every refresh. Each window **subscribes** with
  `LiveRateStore.RatesUpdated += Rates_Updated;` and redraws its prices. This is the **observer pattern**.
* `GetCrossRate(target, base)` and `GetRateInUserBase(target)` apply the 1.1 formula to the cached rates.
* **Who calls it:**
  * the splash screen preloads it;
  * `ShellFormBase` refreshes it every 30 seconds (a `Timer` with `Interval = 30000`);
  * the ribbon's **Refresh** button forces a refresh.

### 4.5 `CurrencyCatalog`

* A cached copy of the `Currencies` table (names, symbols, active flag), so dropdowns do not query the database every
  time.
* `ActiveCodes` lists BDT first, then the `Popular` ones (USD, EUR, GBP, SAR, AED, INR, MYR, SGD, CAD, AUD), then the
  rest alphabetically.
* `Reload()` is called after the admin adds or disables a currency.

## Step 5 — ADO.NET repositories & atomic escrow transactions (`Data/`)

A **repository** is a class whose only job is talking to the database for one area. Forms never contain SQL; they
call repository methods.

### 5.1 `UserRepository`

| Method | What it does |
|---|---|
| `Login(username, password)` | `SELECT ... WHERE Username = @Username`, then `PasswordHasher.Verify`. Returns the `User` (any status) or `null`. The caller checks `IsActive`, so a frozen user gets a specific message. |
| `Register(...)` | Validates every field, then **one transaction**: checks the username and email are unique and the currency is active; `INSERT Users ... SELECT CAST(SCOPE_IDENTITY() AS INT)` to get the new id; `INSERT Wallets SELECT @UserId, CurrencyCode FROM Currencies WHERE IsActive = 1` (a zero wallet in every currency); writes an audit line. If any step fails, the user is **not** half-created. |
| `UpdateUserPreferences(...)` | Updates name, email, phone and **BaseCurrency** in a transaction, calls `WalletRepository.EnsureWallet` for the new pricing currency, then updates `Session.CurrentUser` so the UI switches currency immediately. |
| `UpdateBaseCurrency`, `ChangePassword`, `GetById`, `UsernameExists`, `EmailExists`, `MapUser` | Helpers. `ChangePassword` throws `UnauthorizedAccessException` if the current password is wrong. |

### 5.2 `WalletRepository`

* **Queries:** `GetWallets` (your pricing currency first), `GetWallet`, `GetWalletSummary`, `GetActiveCurrencies`,
  `GetActiveCurrencyCodes`, `GetCachedRatesToBdt`, `GetWalletRequests` (deposits and withdrawals combined with
  `UNION ALL`) and `GetDepositRequests`.
* **`SubmitDepositRequest`** inserts a **Pending** request. Money is **not** credited yet; that only happens when an
  admin approves it.
* **`Withdraw(userId, code, amount, destination)`** runs a transaction that debits Available, inserts into
  `Withdrawals`, writes an audit line and returns the new balance. Escrowed money cannot be withdrawn.
* **Transactional building blocks** are `internal static` and take `conn, tx`, so other repositories reuse them
  inside *their* transaction:
  * `EnsureWallet` uses `IF NOT EXISTS (... WITH (UPDLOCK, HOLDLOCK)) INSERT`, which creates a wallet without
    race conditions.
  * `DebitAvailable` is the most important pattern in the project:
    ```sql
    UPDATE dbo.Wallets SET AvailableBalance = AvailableBalance - @Amount
    WHERE UserId = @UserId AND CurrencyCode = @Code AND AvailableBalance >= @Amount;
    ```
    If 0 rows changed, the balance was too low, so it throws `InsufficientAvailableFundsException`. The **check and the
    subtraction happen in one SQL statement**, so two simultaneous trades can never both spend the same money.
  * `LockEscrow`, `ReleaseEscrow`, `ConsumeEscrow` and `CreditAvailable` follow the same guarded-UPDATE pattern.

### 5.3 `MarketOrderRepository`: order book, escrow, band, settlement

**Order book (`BaseCurrency` filtering).**

* `GetSellOffers(viewer, base)` and `GetBuyBids(viewer, base)` call `GetOrderBook(side, viewer.BaseCurrency, base)`.
* The SQL filters on `QuoteCurrency = @Quote` (the viewer's pricing currency), open or partially-filled status, and
  **active** makers only. Frozen users' ads disappear.
* Sorting is `ORDER BY OfferedRate ASC` for sell ads (cheapest first) and `DESC` for buy ads (highest first).
* So **rafiq (BDT)** sees `USD/BDT` ads, while **nusrat (EUR)** sees `USD/EUR` ads.

**Price band.**

* `GetBenchmarkRate(base, quote)` computes `CrossRate(rate[base], rate[quote])` from the `Currencies` table.
* `ValidatePriceBand(offered, benchmark, band, base, quote)` throws if `Math.Abs(deviation) > band`.

**`CreateSellOffer` / `CreateBuyBid` → `CreateOrder`**, which runs one transaction:

1. The user and both currencies must be active.
2. Load the band and fee.
3. Validate the price band against the **live** benchmark.
4. `EnsureWallet` and `LockEscrow`: polymorphic amount and currency, see 3.2.
5. `INSERT MarketOrders`.
6. Write an audit line.

**`CancelOrder(orderId, userId)`** runs a transaction:

1. Lock the row (`WITH (UPDLOCK, ROWLOCK)`).
2. Only the owner may cancel; otherwise it throws `UnauthorizedAccessException`.
3. `ReleaseEscrow` (escrow goes back to Available).
4. Set `Status = 'Cancelled', EscrowLockedAmount = 0`.
5. Write an audit line.

`CancelOrderInternal` is the same without the owner check; the admin's force-cancel uses it.

**The held-trade workflow** (full explanation in Section 6). Three methods, each one atomic transaction:

| Method | Who | What it does |
|---|---|---|
| `ExecuteTrade(orderId, takerId, qty)` | the taker (Buy/Sell button) | Checks self-trade, limits and the price band, then **holds** both sides' funds in escrow and inserts the trade with `Status = 'AwaitingSeller'`. No money changes hands. |
| `ConfirmPaymentReceived(tradeId, sellerId)` | the seller | Only the trade's seller, only while `AwaitingSeller`. Sets `AwaitingAdmin` and `SellerConfirmedAt`. Still no money moves. |
| `ApproveTradeCore(...)` (via `AdminRepository.ApproveTrade`) | admin | Only while `AwaitingAdmin`. Consumes both held amounts, pays each side, collects the fee, sets `Completed`. |
| `RejectTradeCore(...)` (via `AdminRepository.RejectTrade`) | admin | While `AwaitingSeller` or `AwaitingAdmin`. Refunds the taker; puts the maker's part back on the ad (or back to Available if the ad was cancelled meanwhile); sets `Rejected`. |

Worked numbers (Mehedi's sell ad USD/BDT @ 125.01, rafiq takes 100 USD):

```
OPEN (rafiq clicks Confirm purchase)
quoteTotal     = 100 × 125.01            = 12,501.0000 BDT   rafiq: Available −12,501 → Escrow +12,501 (HELD)
fee (0.50%)    = 12,501 × 0.5 / 100      =     62.5050 BDT   stored on the trade, not collected yet
mehedi's USD                             = 100 USD           stays in his Escrow, reserved for this trade
order                                    → RemainingQuantity −100; Status = PartiallyFilled (or Filled at 0)
trade                                    → Status = AwaitingSeller, OrderEscrowUsed = 100

CONFIRM (mehedi clicks Confirm payment received)   → Status = AwaitingAdmin

APPROVE (admin clicks Approve)
rafiq          → Escrow BDT −12,501 (consumed), Available USD +100
mehedi         → Escrow USD −100 (consumed),   Available BDT +12,438.4950 (12,501 − 62.505)
fee in BDT     → added to PlatformSettings.TotalEarnedFeesBdt
trade          → Status = Completed
```

* **Buy-ad trades work in reverse.** The taker (seller) holds the base currency in escrow; the maker's (buyer's)
  already-escrowed quote currency is reserved for the trade. If rounding across several partial fills leaves the
  escrow short by a fraction, the buyer holds the difference too. When an order is fully reserved, any surplus escrow
  is released back to its creator.

**Other methods.**

* `GetBestPrices(quote)`: the best ask and bid per currency, for Analytics.
* `GetAdvertiserStats()`: trade count and completion % shown next to each advertiser.
* Target watchers: `CreateTargetWatcher`, `GetTargetWatchers`, `CancelTargetWatcher`, and `CheckTargetWatchers`
  (SQL version and in-memory live-rate version). The checker marks hits as `Triggered` and returns them for an alert
  toast.

### 5.4 `TradeRepository` (read-only reports)

* `GetTradesByUser` and `GetLedger`. The ledger merges trades, deposits and withdrawals with `UNION ALL`, giving
  every row a reference such as `T-00012`, `D-00001` or `W-00003`.
* `GetTradeReceipt` (used by `ReceiptModal`), `GetRecentTrades` and `GetDailyPriceHistory`
  (`GROUP BY CAST(ExecutedAt AS DATE)`).
* `GetUserTradeSummary` and `GetAllTrades`.

### 5.5 `AdminRepository`

* **Dashboard.** `GetDashboardStats()` is one SQL statement with 12 sub-queries: traders, frozen users, open orders,
  completed trades, trades today, held trades awaiting admin, held trades awaiting the seller, pending deposits, total
  volume in BDT, escrow value in BDT, and earned fees. Volume, trade counts and corridors count **only `Completed`
  trades**, because held or rejected trades have not moved any money. `GetTopCorridors(top)` returns the busiest pairs.
* **Held-trade approval.**
  * `GetTradeApprovals(pendingOnly)` lists held trades (AwaitingAdmin first, then AwaitingSeller), or with
    `pendingOnly = false` also every trade an admin has reviewed.
  * `ApproveTrade(tradeId, adminId, note)` and `RejectTrade(...)` each run one transaction around
    `MarketOrderRepository.ApproveTradeCore` / `RejectTradeCore` (see Section 6).
* **Deposit approval.** `ApproveDepositRequest(requestId, adminId, note)` runs one transaction:
  1. `LoadPendingRequest` locks the row with `WITH (UPDLOCK, ROWLOCK)` and throws if it is not Pending. This
     prevents approving the same request twice.
  2. `MarkReviewed` sets the status to Approved.
  3. `WalletRepository.CreditAvailable` credits the trader.
  4. An audit line is written.

  `RejectDepositRequest` is the same without the credit.
* **Market configuration.**
  * `GetPlatformSettings` and `UpdatePlatformSettings`: band 0–50, fee 0–10.
  * `GetAllCurrencies`.
  * `AddCurrency` (transaction: insert the currency, give every user a wallet, add today's history row, write an
    audit line).
  * `SetCurrencyActive`: refuses to disable BDT, or any currency still used as a pricing currency or by open orders.
  * `UpdateCurrencyRate`.
* **Moderation.**
  * `GetAllUsers`, with portfolio value, trade count and open-ad count computed in SQL.
  * `SetUserStatus`: freeze or unfreeze, and an admin cannot freeze themselves.
  * `GetAllActiveOrders`, and `ForceCancelOrder`, which reuses `MarketOrderRepository.CancelOrderInternal` inside a
    transaction.

### 5.6 `AuditRepository` and `RateHistoryRepository`

* **`AuditRepository.Log(conn, tx, action, level)`** writes inside the caller's transaction. If the trade rolls back,
  its log line rolls back too, so the feed never lies.
* **`AuditRepository.Log(action, level)`** is a stand-alone version that swallows its own errors, because the feed is
  informational and must never break a real operation.
* **`RateHistoryRepository`**:
  * `UpsertTodaySnapshot`: `UPDATE ...; IF @@ROWCOUNT = 0 INSERT ...`;
  * `GetRateHistoryToBdt(days)` returns `Dictionary<string, SortedDictionary<DateTime, decimal>>`;
  * `BuildCrossSeries(history, target, base)` turns two BDT histories into a chart line in the user's pricing
    currency.

### 5.7 Why `SqlTransaction` matters, in one sentence

A trade touches **5–7 rows in 4 tables**. Without a transaction, a crash halfway could take the buyer's money without
giving them the coins. With `DbHelper.ExecuteInTransaction`, it is **all or nothing** (the "A" in ACID: Atomicity).

## Step 6 — UI design & event wiring (`Program.cs`, `Forms/`, `UserControls/`)

### 6.0 How the UI is built (read this first)

* **The real UI is built in C# code**, in each form's constructor, not by dragging controls in the designer. Every
  size goes through `Theme.S()` so the layout scales cleanly on 150% screens.
* **The `.Designer.cs` files** contain a **static preview** made of standard `Panel`/`Label`/`Button` controls named
  `designer1…N`, plus a few named buttons such as `btnSignIn`. The preview exists only so the Visual Studio designer
  shows the screen. The constructor runs `InitializeComponent(); if (DesignerPreview.Begin(this)) return;`:
  * inside the designer, `Begin` returns `true`, so the preview stays;
  * at runtime, it deletes every `designer…` control and returns `false`, and the real UI is built.
* **Button wiring.** Every real button is created with
  `Ui.Button("Text", variant, icon, btnSomething_Click)`, and `Ui.Button` does `button.Click += onClick`.

  The matching preview button in the `.Designer.cs` has `this.btnSomething.Click += new System.EventHandler(this.btnSomething_Click);`.
  So double-clicking a preview button in the designer jumps to the same handler.
* **Custom controls (`Controls/`).** They are drawn by hand with GDI+ for the violet look. All inherit from
  `PaintedControl : Control`, which turns on double-buffering to prevent flicker.

  | Group | Controls |
  |---|---|
  | Layout panels | `StackPanel` (vertical), `RowPanel` (horizontal, weighted), `WrapGrid` (tile grid), `ScrollPage` |
  | Text and surfaces | `TextBlock`, `RoundedPanel` |
  | Buttons and inputs | `FlatButton` (implements `IButtonControl`, so `AcceptButton`/Enter works), `ThemedTextBox` (wraps a real `TextBox`), `ThemedDropDown` (searchable list in a `ToolStripDropDown` popup; replaces `ComboBox`), `SegmentedSwitch` (Buy/Sell tabs), `ToggleSwitch`, `ThemedSlider` |
  | Grid | `ThemedGrid`, which **inherits `DataGridView`** |
  | Visuals | `TickerStrip` (scrolling rates), `LineChart`, `StatusPill`, `BadgeLabel`, `NavButton`, `LogoBox`, `AvatarBox`, `ChipStrip` |
  | Popups | `Toaster` (corner notifications) |
  | Helper factory | `Ui` (`Ui.Card`, `Ui.Field`, `Ui.HeaderCard`, `Ui.Kpi`, `Ui.Money`, `Ui.Rate`, …) |

* **Palette (Violet Dusk, `Theme.cs`).**

  | Role | Colours |
  |---|---|
  | Background, chrome, panels | background `#1B1030`, chrome (title, ribbon, status bar) `#150C27`, panels `#24163F`, inputs `#1D1236` |
  | Text | `#F8F3FF`, muted `#B3A3D6` |
  | Brand | violet `#C549FF`, lavender `#EBBFFF`, magenta `#E2449F` |
  | Meaning | **buy/positive mint `#34E0A1`**, **sell/negative coral `#FF6B93`**, **escrow/fees gold `#FFD54F`**, offline amber `#FFB547` |

### 6.1 `Program.cs`

```csharp
[STAThread] static void Main()
{
    DpiAwareness.Enable();                                    // 1. crisp text at 150%
    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; // 2. HTTPS to the API
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);
    using (SplashForm splash = new SplashForm()) { splash.ShowDialog(); } // 3. loading screen
    Application.Run(new LoginForm());                        // 4. main message loop
}
```

### 6.2 `SplashForm` (loading screen)

* **Layout.** A borderless 560×460 window with a drop shadow (`CreateParams` adds `CS_DROPSHADOW`). Everything is
  painted in `OnPaint` with GDI+:
  * a violet gradient (`LinearGradientBrush`) and a radial glow (`PathGradientBrush`);
  * a **spinning 3D coin** with the logo (`DrawCoin`, which squeezes an ellipse with `Math.Cos(_angle)`);
  * the badge "P2P FOREIGN EXCHANGE · LIVE RATES · ESCROW", the "Edge**Trade**" word mark;
  * a progress bar with a status line.
* **Events.**
  * `OnShown` starts two background jobs: `LiveRateStore.RefreshAsync()` (download rates) and a `Task.Run` that
    reloads `CurrencyCatalog` and calls `DbHelper.TestConnection`.
  * A 16 ms `Timer` (about 60 fps) runs `Animation_Tick`. It rotates the coin, moves the progress bar towards its
    target, and updates the status text: "Live rates loaded · 1 USD = 124.8231 BDT" (mint), "Live API unreachable —
    using cached rates" (amber), or "Database offline — check LocalDB" (coral).
  * The splash closes when both jobs are done and at least 2.4 s have passed, or after 14 s at most.
* **No buttons.**

### 6.3 `LoginForm`

* **Layout.**
  * **Left panel (`BrandPanel`):** a gradient with glows, the logo and word mark, the headline "Trade global currencies
    directly, *with escrow protection.*", a description, and a **Live reference rates (BDT)** card. The card holds 8
    painted `RateTile`s (USD, EUR, GBP, SAR, AED, INR, MYR, SGD) with today's % change versus yesterday, plus a
    status pill ("open.er-api.com · LIVE" or "OFFLINE CACHE").
  * **Right panel:** a centred rounded card titled "Welcome back", with Username and Password boxes, a red error box
    (hidden), **Sign in**, and "New to EdgeTrade? **Create an account**".
* **Events.**

  | Control | Handler | Effect |
  |---|---|---|
  | Password box's **Show/Hide** text | `SuffixClick` (anonymous delegate) | toggles `UseSystemPasswordChar` |
  | **Sign in** (also the Enter key, via `AcceptButton`) | `btnSignIn_Click` → `SignIn()` | see below |
  | **Create an account** | `lnkCreateAccount_Click` → `OpenRegister()` | opens `RegisterForm`; on success fills in the username and shows a green toast "Account created — sign in as @name." |
  | (form load) | `OnLoad` | subscribes to `LiveRateStore.RatesUpdated`, loads yesterday's rates, draws the tiles |

  **What `SignIn()` does:**
  1. Validates that both fields are filled.
  2. Disables the button and shows "Signing in…".
  3. Runs `await Task.Run(() => _users.Login(...))` in the background, so the window does not freeze.
  4. Shows an error if the login is wrong ("Invalid username or password."), the account is frozen ("This account
     has been frozen…") or the database is unreachable.
  5. Otherwise: `Session.Start(user)`, `Hide()` the login window, `user.CreateDashboard().ShowDialog()`.
  6. When the dashboard closes with `LogoutResult` (= `DialogResult.Retry`, which is what Sign out sets), the login
     window reappears with the password cleared. If the dashboard was closed with the X, the app exits.

### 6.4 `ShellFormBase` → `TraderShellForm`, `AdminShellForm` (main windows)

* **Layout (built once in the base class).**
  * **Top ribbon (54 px, chrome colour):** API status pill (LIVE API mint / OFFLINE CACHE amber), the scrolling
    **TickerStrip** (every active currency priced in *your* `BaseCurrency`, with ▲/▼ arrows when a rate moved;
    hovering pauses it), "Updated HH:mm:ss", and a **Refresh** button.
  * **Left sidebar (272 px):**
    * the logo, then "P2P FX exchange" or "Admin console";
    * a **profile card** (avatar with initials, full name, "@username · Verified trader" or "· Super admin", and
      **Est. portfolio** in your pricing currency, in gold);
    * the **MENU** of `NavButton`s, with badges (gold for open ads + watchers, coral for pending deposits);
    * **Sign out** at the bottom.
  * **Bottom status bar:** "● Connected to EdgeTradeDB · Signed in as @rafiq (Trader) · Pricing in BDT" on the left,
    "Rates: open.er-api.com (live) · EdgeTrade 1.0" on the right.
  * **Content area:** the current page (`ViewBase`).
* **Navigation.**
  * `AddNav(key, glyph, text, factory)` registers a page. `TraderShellForm` registers Marketplace, Wallets, My orders,
    Analytics, Ledger and Settings; `AdminShellForm` registers Dashboard, Approvals, Market config and Moderation.
  * `Navigate(key)` creates the page **the first time only**, then just toggles `Visible` and `BringToFront()`.
    Pages are cached, so switching is instant and keeps your scroll position and filters.
  * Each page reloads its data lazily when it is marked stale (`MarkStale` / `Activate`).
* **Events.**

  | Control | Handler | Effect |
  |---|---|---|
  | **Refresh** (ribbon) | `Refresh_Click` → `RefreshRates()` → `RefreshNow(true)` | forces a live API download, redraws the ticker, recomputes the portfolio and refreshes the nav badges |
  | 30-second `Timer` | `_refreshTimer.Tick` → `RefreshNow(true)` | the same, automatically. In the **trader** shell every refresh (timer or button) also runs `CheckTargetWatchers`; when a watcher hits, a warning toast "Target reached: 1 USD = …" appears and a system sound plays. |
  | **Sign out** | `SignOut_Click` → `SignOut()` | `DialogResult = LoginForm.LogoutResult; Close();` |
  | any **nav button** | `button.Click += delegate { Navigate(key); }` | switches page |
  | `LiveRateStore.RatesUpdated` | `Rates_Updated` | uses `BeginInvoke` to jump to the UI thread (the event may fire on a background thread), then redraws the ribbon, portfolio and every page's prices |

### 6.5 Dialogs: `ModalBase` and its children

**`ModalBase`** (base for every dialog):

* **Layout.** Borderless, with a drop shadow and a 1 px border:
  * a 56 px **header** with an icon, a title, and an ✕ close button; dragging the header moves the window, using
    `ReleaseCapture` / `SendMessage(0xA1)` (P/Invoke);
  * a **Body** `StackPanel` for the content;
  * a **footer** `FlowLayoutPanel` with buttons, right-aligned.

  The dialog resizes itself to fit its content (`FitToContent`).
* **`ShowModal(owner)`** first shows a **55%-black backdrop** over the owner window, then calls `ShowDialog`, which
  dims the app behind the dialog.
* **Events.**
  * ✕ → `Close_Click` → `CancelDialog()`;
  * the **Esc** key (`OnKeyDown`) cancels;
  * `ShowError(msg)` shows a red callout inside the dialog.
* **Helpers for children:** `SetTitle(text, glyph, colour)`, `AddFooterButton(text, variant, handler)`, `ErrorBox`,
  `ShowError`, `ClearError`.

**`RegisterForm`** (opened from Login):

* **Layout:**
  * logo + "Trade 60 currencies peer-to-peer";
  * Full name; Username | Email; Phone | **Pricing currency** (`cmbBaseCurrency`, a searchable `ThemedDropDown` of
    60 currencies, default BDT);
  * a live hint ("…shown in BDT — e.g. 1 USD = 124.8231 BDT");
  * Password | Confirm password (with Show);
  * error box.
* **Buttons:**
  * **Create account** → `btnCreateAccount_Click` → `Submit()`. It validates every field with `Validator` (the first
    error is shown and focused), then calls `_users.Register(...)`. On success it sets `RegisteredUsername` and
    `DialogResult = OK`. If the username or email is taken, the error box shows the `InvalidOperationException`
    message.
  * **Back to sign in** → `btnBackToSignIn_Click` → `Close()`.
  * **Show** → `TogglePasswords()`.
  * Changing the currency → `UpdateHint()`.

**`PostAdModal`** (Post ad):

* **Layout:**
  * a **SegmentedSwitch** with "I want to buy" (mint) | "I want to sell" (coral). This one switch replaces separate
    post-buy and post-sell dialogs.
  * **Currency** dropdown (your pricing currency excluded) | **Available X** (your spendable balance of the escrow
    currency);
  * **Your price (BDT per unit)** with a gold "Band 118.582 – 131.0643" hint and a **Use API rate** suffix, plus a
    live line "+0.15% vs. live API · within the ±5.0% band" (mint) or "· outside the allowed band" (coral, red
    border);
  * **Quantity** with **Max**, Min per trade | Max per trade;
  * a summary box: **Live benchmark**, **Locked in escrow** (gold), **Payout after fee** / **You will receive**.
* **Events:**
  * switching side → `OnSideChanged()` changes the button to "Post sell ad" (coral) or "Post buy ad" (mint) and
    recomputes everything;
  * changing the currency → `UseApiRate()` + `UpdateAvailable()` + `UpdatePreview()`;
  * typing → `UpdatePreview()`;
  * **Use API rate** → fills in the live benchmark;
  * **Max** → `FillMax()` (sell: all available; buy: available ÷ price);
  * `RatesUpdated` → refreshes the preview live;
  * **Post sell ad / Post buy ad** → `btnPostAd_Click` → `Submit()`. It validates, refreshes stale rates, and runs
    `Task.Run(() => _orders.CreateSellOffer(...) / CreateBuyBid(...))`. On success it sets `PostedOrderId` and `OK`.
    Errors appear inside the dialog: `PriceBandViolationException` (exact allowed range) and
    `InsufficientAvailableFundsException`.
  * **Cancel** → `btnCancel_Click`.

**`TakeOrderModalBase` → `BuyFromSellerModal` / `SellToBuyerModal`** (taking someone's ad):

* **Layout:**
  * title "Buy USD from Mehedi Hasan" (mint) or "Sell USD to …" (coral);
  * an **ad card** with avatar, name, "@mehedi · 3 trades · 100% completion", a SELLER AD / BUYER AD badge, and the
    Price, Available, Limits per trade and vs. live API rows;
  * **Quantity** with **Max** and "Balance 285,000.00 BDT";
  * a calculation box: Subtotal, **Fee (seller pays)** in gold, **Total you pay** / **Net you receive**, and **You
    receive** / **You deliver**;
  * a gold callout explaining the hold: "Your payment is held by EdgeTrade, not sent yet. Mehedi Hasan confirms the
    money has arrived, then an admin approves and the USD is released to you."
* **Events:**
  * typing a quantity → `Recalculate()` (red border if outside the limits or above your balance);
  * **Max** → `FillMax()` (the smaller of the ad's max and what you can afford);
  * **Confirm purchase / Confirm sale** → `Confirm_Click` → `ConfirmTrade()` → `Execute()`, which runs
    `await Task.Run(() => _orders.ExecuteTrade(...))`. That **opens a held trade**; no money moves yet. On success it
    sets `TradeId` and `OK`. It catches
    `SelfTradeException`, `InsufficientAvailableFundsException` ("… Deposit funds from the Wallets page first.") and
    `PriceBandViolationException` ("This ad is no longer within the live price band…").
  * **Cancel**.
  * The two child classes only choose the direction: `: base(order, maker, true)` for buy, `false` for sell. This is
    **inheritance used to avoid copy-pasting** an almost identical dialog.

**`DepositRequestModal`:**

* **Layout:** Currency | Amount; Payment channel (bKash, Nagad, Rocket, Bank Transfer, Debit / Credit Card, SWIFT
  Wire) | Reference; and a gold callout explaining that an admin will verify the payment.
* **Buttons:**
  * **Submit request** (gold) → `Submit()` → `WalletRepository.SubmitDepositRequest`, then `OK`. The wallet is not
    credited yet.
  * **Cancel**.

**`WithdrawModal`:**

* **Layout:** Currency | **Available (unlocked)**; Amount with **Max**; Destination account; and a violet callout:
  "Only your Available balance can be withdrawn — funds locked in escrow… stay locked".
* **Events:**
  * changing the currency → `LoadAvailable()`;
  * typing → red border if above Available;
  * **Max** fills in the full Available balance;
  * **Confirm withdrawal** → `Submit()` → `WalletRepository.Withdraw` (transaction), then `OK`;
  * **Cancel**.

**`TargetOrderModal`** (price alert):

* **Layout:** a switch with "Buy when rate falls to" | "Sell when rate rises to"; Currency (with "Live 1 USD =
  124.8231 BDT"); Target rate | Quantity; and a gold callout explaining the rule in a sentence.
* **Events:**
  * switch or currency change → `SuggestRate()` (live −1% for buy, +1% for sell) + `UpdateExplain()`;
  * **Activate watcher** → `Submit()` → `MarketOrderRepository.CreateTargetWatcher` + audit, then `OK`;
  * **Cancel**.

**`ReceiptModal`:**

* **Layout:** logo, a heading ("P2P PURCHASE RECEIPT"), the reference `T-00012`, a big coloured headline
  ("+100.00 USD"), and a summary box of lines.
* **Static factories:**
  * `ForTrade(tradeId, viewerId)` builds lines from `TradeRepository.GetTradeReceipt`: executed time, pair,
    operation, buyer, seller, agreed rate, quantity, gross value, platform fee (paid by seller), you paid / you
    received.
  * `ForLedgerRow(row, viewerId)` builds a receipt for trades, deposits and withdrawals.
* **Buttons:**
  * **Done** → `Close()`;
  * **Copy receipt** → `CopyToClipboard()`, which builds the text with a `StringBuilder`, calls
    `Clipboard.SetText` and shows a toast.

**`AddCurrencyModal`** (admin):

* **Layout:**
  * a dropdown of currencies the **live API knows but EdgeTrade does not trade yet** (from
    `LiveApiRateService.LastAllRatesToBdt`);
  * Currency name | Symbol, pre-filled from .NET's `RegionInfo` data, e.g. "Turkish Lira", "₺";
  * Starting reference rate (BDT), pre-filled from the API.
* **Buttons:**
  * **Add corridor** → `Submit()` → `AdminRepository.AddCurrency` + `CurrencyCatalog.Reload()`;
  * **Cancel**.

**`ConfirmModal`** (replaces `MessageBox`):

* Title, icon, a message, a confirm button in the colour you pass (coral for Danger), and **Cancel**.
* `ConfirmModal.Ask(owner, title, message, confirmText, variant)` returns `true` if confirmed. Used for cancelling
  ads, approve/reject, freeze and force-cancel.

### 6.6 Trader pages (`UserControls/`, all inherit `ViewBase`)

**`ViewBase`** (base for all pages):

* Gives every page a scrollable `Page` (`StackPanel` inside a `ScrollPage`).
* `LoadData()` is `protected virtual`; each page overrides it.
* `OnRatesUpdated()` is `public virtual`.
* `Reload()` / `MarkStale()` / `Activate()` control lazy reloading.
* `NotifyDataChanged()` tells the shell to refresh **all** pages after a change, e.g. a trade.
* `Toast(...)` shows a notification.
* `SafeReload()` catches a `SqlException` and shows an error toast instead of crashing.

**`MarketplaceView`** (P2P Marketplace):

* **Layout:**
  1. **Header card:** "P2P Marketplace" with a gold badge "±5.0% API band · 0.50% fee" (read from `PlatformSettings`),
     and the **My ads** and **+ Post ad** buttons.
  2. **Filter card:**
     * row 1: the **Buy | Sell** `SegmentedSwitch`, a `ChipStrip` of popular currencies (USD, EUR, GBP, SAR, AED,
       INR, MYR…), and an "All currencies" searchable dropdown;
     * row 2: a "Filter by amount" box, the line "API benchmark 1 USD = 124.8231 BDT · band 118.58 – 131.06", and
       **Refresh**.
  3. **Order book card** (`ThemedGrid`, a `DataGridView`), titled "Sellers offering USD · priced in BDT, cheapest
     first" with a "4 ads" badge. Columns:
     * **Advertiser:** avatar, name, "3 trades · 100% completion", and a "YOU" tag on your own ads;
     * **Price:** mint on Buy, coral on Sell;
     * **vs. API:** a % badge; mint means a good deal, gold so-so, coral bad;
     * **Available / limits**;
     * **Trade:** a button.
* **Events:**

  | Control | Effect |
  |---|---|
  | Buy/Sell switch | `RenderBook(); ReloadBook();` (Buy loads `GetSellOffers`, Sell loads `GetBuyBids`) |
  | currency chip or dropdown | `SelectCurrency(code)` → reload the book for that currency |
  | amount filter | hides ads whose limits do not include that amount |
  | **Refresh** | `btnRefresh_Click` → `Reload()` |
  | **My ads** | `btnMyAds_Click` → `Shell.Navigate("orders")` |
  | **+ Post ad** | `btnPostAd_Click` → `PostAd()` opens `PostAdModal` (preset to Sell when you are on the Sell tab, and to the selected currency); success toast "Ad #48 is live and its funds are locked in escrow." |
  | **Buy USD / Sell USD** in a row | `Grid_ButtonClick` (command `"trade"`) opens `BuyFromSellerModal` or `SellToBuyerModal`; on success: toast "Trade T-00008 opened — funds are held by EdgeTrade until the seller confirms the payment and an admin approves. Track it in My orders › Trades.", then a `ReceiptModal` marked "P2P TRADE ON HOLD", then `NotifyDataChanged()` |
  | **Cancel** on your own row | `CancelOwn(order)`: `ConfirmModal`, then `_orders.CancelOrder`, then toast "… released" |
  | live rate update | `OnRatesUpdated()` → `RenderBook()`; the vs. API % and band update live |

**`WalletsView`:**

* **Layout:**
  * header with **Withdraw** and **Deposit** (gold);
  * 4 **KPI cards**: Total portfolio (gold), Available to trade (mint), Locked in escrow (lavender), Currencies held
    ("5 of 60"). Totals are converted into your pricing currency at live rates.
  * a search box and a **Hide zero balances** `ToggleSwitch` (on by default);
  * a `WrapGrid` of **WalletCard**s, painted by hand: symbol tile, code, name, total, "≈ value in BDT", a split bar
    (mint Available / gold Escrow), legend, **+ Deposit** and **Withdraw**;
  * a **Deposit & withdrawal history** grid (Reference, Type, Amount, Channel, Status, Date).
* **Events:**
  * header **Deposit** → `btnDeposit_Click` → `Deposit(BaseCurrency)`;
  * header **Withdraw** → `btnWithdraw_Click` → `Withdraw("BDT")`;
  * a card's **+ Deposit** / **Withdraw** → `DepositClicked` / `WithdrawClicked` events (custom `event EventHandler`
    on the card) → the same methods, preset to that currency;
  * search and toggle → `RenderCards()`;
  * each dialog's success → toast + `NotifyDataChanged()`.

**`MyOrdersView`** (My orders & watchers):

* **Layout:**
  * header with **Target watcher** (gold) and **+ Post ad**;
  * a 5-tab `SegmentedSwitch`: "Sell ads (3)", "Buy ads (4)", **"Trades (n)"** (n = your held trades), "Watchers (1)",
    "History (1)";
  * cards in a `WrapGrid`:
    * **OrderCard:** a SELL AD / BUY AD pill, pair, "#38 · 23h ago", gold price, "Filled 0.00 of 300.00 EUR" with a
      progress bar, "Escrow locked 300.00 EUR", and a coral **Cancel ad & release escrow** action;
    * **TradeCard** (Trades tab): a BUYING / SELLING pill, pair, "T-00008 · 2m ago", a status pill (Awaiting seller /
      Awaiting admin gold, Completed mint, Rejected coral), "You pay … · you receive …", the counterparty, a line saying
      who holds the money and what happens next, and an action: **Confirm payment received** (mint) when *you are the
      seller* and it is *awaiting you*, otherwise **Details** (opens the receipt). Held trades are listed first, then
      the 12 most recent finished ones;
    * **WatcherCard:** a BUY BELOW / SELL ABOVE pill, status, Target vs. Live now, "% from live · quantity", and
      **Remove**;
  * a **Closed ads** grid on the History tab.
* **Events:**
  * tab change → `Render()`;
  * **Cancel ad & release escrow** → `ActionClicked` → `CancelOrder()`: confirm, then `_orders.CancelOrder`, then a
    toast;
  * **Remove** → `RemoveWatcher()` → `CancelTargetWatcher`;
  * **Confirm payment received** → `ActionClicked` → `OnTradeAction()` → `ConfirmPayment()`: a `ConfirmModal` ("Confirm
    that Rafiqul Islam has paid you 12,501.00 BDT? Only confirm once the money is really in your account…"), then
    `_orders.ConfirmPaymentReceived(tradeId, userId)`, a toast, and `NotifyDataChanged()`;
  * **Details** → `ReceiptModal.ForTrade(...)`;
  * **Target watcher** → `NewWatcher()` (`TargetOrderModal`, then switches to the Watchers tab);
  * **+ Post ad** → `PostAd()` (then switches to the matching tab).
* `CardBase` is an **`abstract` nested class** shared by `OrderCard` and `WatcherCard`: inheritance again, inside a
  page.

**`AnalyticsView`** (Market analytics):

* **Layout:**
  * header with **Set target rate** (gold);
  * a **chart card**: "USD / BDT · US Dollar — 7-day trend", a currency dropdown, stats "Now / High / Low / 7d
    +0.81%", a **7D | 30D** switch, and a `LineChart` (GDI+ line with gradient fill and a hover tooltip);
  * a **Currency converter** (Amount, From, ⇄ swap, To, a big result, and "1 USD = … (live)") next to a **Cross-rate
    matrix** (USD, EUR, GBP, SAR, AED, INR × the same, live);
  * an **All currencies** grid with search: currency, "1 unit = ? BDT", "1 BDT = ? unit", 7d and 30d % badges, best
    P2P ask and bid with % vs. the API.
* **Events:**
  * the dropdown and range switch → `RenderChart()`;
  * converter inputs → `RenderConverter()`;
  * **⇄** → `btnSwap_Click` (swaps From/To);
  * search → `RenderTable()`;
  * **Set target rate** → `NewWatcher()`, preset to the charted currency;
  * live rates → `RenderAll()`.
* **Data sources:** `RateHistoryRepository.GetRateHistoryToBdt(31)` and `BuildCrossSeries` for the chart, today's live
  rate added as the last point, and `MarketOrderRepository.GetBestPrices` for best ask/bid.

**`LedgerView`** (Trade ledger):

* **Layout:**
  * header with a search box ("Search ID, pair, counterparty…") and a type filter (All, P2P buys, P2P sells, Deposits,
    Withdrawals);
  * a "Records" grid: ID, Date & time, Pair, Type badge, Rate, Amount (+ mint / − coral with "paid / received …"),
    Fee (gold), Status, and a **Receipt** button;
  * a summary "12 records · 7 trades".
* **Events:**
  * search and filter → `Render()` (filtering in memory over the `DataTable`);
  * **Receipt** → `Grid_ButtonClick` → `ReceiptModal.ForLedgerRow(row, userId).ShowModal(...)`.

**`UserSettingsView`** (Settings):

* **Layout:** four cards:
  * **Profile:** Full name, Email, Phone, and **Save profile**;
  * **Pricing currency:** an explanation, a "Price everything in" dropdown, the hint "Example at today's live rate: 1
    USD = 124.8231 BDT.", and **Use this currency**;
  * **Password:** Current, New, Confirm, and **Change password**;
  * **Account** (read-only, monospace): Username, Role, Status, Member since, Pricing.
* **Buttons:**
  * **Save profile** → `SaveProfile()` → `UpdateUserPreferences` (keeps the current currency), then a toast.
  * **Use this currency** → `SaveCurrency()` → `UpdateUserPreferences(..., code)`, an audit log, the toast
    "Everything is now priced in USD.", `NotifyDataChanged()` and `LiveRateStore.RefreshAsync()`. The ribbon ticker,
    portfolio, marketplace, wallets and analytics **all switch to the new currency**. This is the `BaseCurrency`
    demo moment.
  * **Change password** → `ChangePassword()`: compares New and Confirm, then `_users.ChangePassword`. A wrong current
    password throws `UnauthorizedAccessException`, shown as an error toast.

### 6.7 Admin pages

**`AdminDashboardView`** (Platform overview):

* **Layout:**
  * header with a mint "Escrow engine healthy" pill and **Refresh**;
  * **8 KPI cards**:

    | KPI | Shows |
    |---|---|
    | Settled P2P volume | ৳ total + "7 trades settled" |
    | Escrow pool (locked) | ৳ + "Backing 43 open ads" |
    | Earned platform fees | ৳ + "Current fee 0.50%" |
    | Pending approvals | "3 requests" = pending deposits + held trades the seller has confirmed, with "2 deposits · 1 trade to release · 1 awaiting seller"; **clicking it opens Approvals** |
    | Active traders | "8 / 8" + "0 frozen" |
    | Live ads | count |
    | Trades today | count |
    | Currencies live | "60" |

  * **Top corridors** grid: pair, trades, volume in BDT, "last 14h ago";
  * **Live system audit feed** grid: time ago, @actor, event text, and a level badge (SUCCESS mint, WARNING gold,
    ERROR coral, INFO violet).
* **Events:**
  * **Refresh** → `btnRefresh_Click` → `Reload()`;
  * the Pending approvals KPI → `kpi.Click += go` → `Shell.Navigate("approvals")`.

**`ApprovalsView`** (Approvals: held P2P trades + deposits):

* **Layout:** header with a **Pending | All requests** switch, then two grids:
  * **P2P trades held by EdgeTrade:** Trade `T-00008`, Buyer and Seller (avatar + name + @username), Quantity / payment
    (gold, with "seller confirmed 2m ago" or "opened 5m ago"), Status badge, and Decision:
    * *Awaiting admin* (seller confirmed) → **Approve** (mint) + **Reject** (coral);
    * *Awaiting seller* → **Reject** only, because approval needs the seller's confirmation first;
    * reviewed trades (All requests) → "by @admin".
  * **Deposit requests:** Request `D-00001`, Trader (avatar + name + @username), Amount (gold) + "requested 5h ago",
    Channel / reference, Status badge, and Decision (**Approve** mint + **Reject** coral, or "by @admin · note" once
    reviewed).
* **Events:**
  * the switch → `Reload()` (both grids);
  * trade **Approve** → `Trades_ButtonClick` (command `"approve"`): `ConfirmModal` "Mehedi Hasan confirmed receiving the
    payment. Release 100.00 USD to Rafiqul Islam and 12,438.50 BDT to Mehedi Hasan (platform fee 62.51 BDT)?", then
    `_admin.ApproveTrade(...)`, a toast, and `NotifyDataChanged()`;
  * trade **Reject** → confirm "…every held amount goes back to its owner…" → `_admin.RejectTrade(...)`;
  * **Approve** → `Grid_ButtonClick` (command `"approve"`): `ConfirmModal` "Credit 50,000.00 BDT to Rafiqul Islam's
    Available balance?", then `_admin.ApproveDepositRequest(...)` (transaction: mark reviewed + credit + audit), a
    toast, and `NotifyDataChanged()`, which also lowers the nav badge;
  * **Reject** → confirm → `RejectDepositRequest`.

**`MarketConfigView`** (Market parameters & corridors):

* **Layout:**
  * header with **+ Add currency**;
  * two slider cards: **Price-band tolerance** (`ThemedSlider` 1–15%, step 0.5, gold) and **Platform fee** (0–2.5%,
    step 0.05, mint), each with a big value label;
  * a **Supported currency corridors** grid with search: currency, live rate (BDT), allowed P2P band (lower – upper),
    Enabled/Disabled badge, and **Disable** / **Enable** (none for BDT, "settlement currency").
* **Events:**
  * dragging a slider → `ValueChanged` updates the label;
  * releasing it → `ValueCommitted` → `Save()` → `AdminRepository.UpdatePlatformSettings` + a toast. The new band and
    fee apply to every new ad and trade **immediately**.
  * **Disable / Enable** → `Grid_ButtonClick` → `SetCurrencyActive`. It refuses if the currency is in use, then
    `CurrencyCatalog.Reload()` and a rate refresh.
  * **+ Add currency** → `AddCurrency()` (`AddCurrencyModal`).

**`ModerationView`** (Users & ad moderation):

* **Layout:**
  * header with a search box;
  * a **Registered traders** grid: person + "@user · joined …", Pricing, Portfolio (BDT, gold), "7 trades / 2 open
    ads", Active/Frozen badge, and **Freeze account** or **Unfreeze**;
  * an **All live marketplace ads** grid: #id, SELL/BUY badge, maker, pair, price, vs. API % (gold if > 2.5%),
    escrow locked, and **Force-cancel & refund**.
* **Events:**
  * search → `Reload()`;
  * **Freeze account** → `Users_ButtonClick`: confirm ("…cannot log in, post or take ads…"), then
    `_admin.SetUserStatus(id, "Suspended", adminId)`. The user's ads vanish from the marketplace, because the order
    book filters `u.Status = 'Active'`, and their next login is refused.
  * **Unfreeze** → `SetUserStatus(..., "Active")`.
  * **Force-cancel & refund** → `Ads_ButtonClick`: confirm, then `_admin.ForceCancelOrder(id)` (escrow refunded in a
    transaction, with a WARNING-level audit line).

### 6.8 What every page has in common

* Every grid is a `ThemedGrid` (a `DataGridView` subclass), configured in its constructor:
  * read-only, no row headers, no user resizing, full-row select, columns that fill the width;
  * the dark violet cell styles;
  * custom cell painting (`OnCellPainting`) for badges, avatars, two-line cells and buttons.

  Buttons inside cells raise `ButtonClick` with a `GridButtonEventArgs` (`Command` + the row's `Tag` object). That is
  how every "Approve", "Buy USD" or "Receipt" button knows which row was clicked.
* Every page that shows prices (Marketplace, Wallets, My orders' watchers, Analytics, Market config) overrides `OnRatesUpdated()`, so prices change **without** clicking anything. The others keep the empty `virtual` version from `ViewBase`.
* Every success shows a **toast** (bottom-left, auto-hides after 4 s, or 6 s for errors), and every risky action asks
  through `ConfirmModal` first.

---

# SECTION 3 — Every Built-In C# & .NET Feature Explained (Academic C# → Real-World C#)

Each entry has three parts:

* **(a)** the exact code from EdgeTrade;
* **(b)** what it does, in plain words;
* **(c)** the trap if you did it the naive "console C#" way.

Entries marked **"Not used in EdgeTrade"** are things people *expect* to see. For those, the entry explains what
EdgeTrade uses instead, and why.

## 3.1 Language & syntax nuances

### `using (...) { }`: automatic clean-up

(a) `Utils/PasswordHasher.cs` and `Data/DbHelper.cs`:

```csharp
using (SHA256 sha = SHA256.Create()) { ... }
using (SqlConnection connection = OpenConnection())
{
    return ExecuteNonQuery(connection, null, sql, parameters);
}
```

(b) Some objects hold operating-system resources, such as a database connection, a file or a crypto engine. A
`using` block calls `.Dispose()` **automatically at the closing brace, even if an exception is thrown**. This
`using` is a *statement*; the `using System;` at the top of a file is a different thing.

(c) **Trap:** if you write `SqlConnection c = new SqlConnection(...); c.Open();` and forget `c.Close()` (or an
exception skips it), connections leak. After about 100 leaks the connection pool is full and the app hangs with
"Timeout expired".

### `async` / `await` / `Task`: not freezing the window

(a) `Forms/LoginForm.cs`:

```csharp
private async void SignIn()
{
    ...
    _signIn.Text = "Signing in…";
    user = await Task.Run(() => _users.Login(username, password));   // runs on a background thread
    ...                                                               // continues here on the UI thread
}
```

and `Services/LiveApiRateService.cs`:

```csharp
public async Task<Dictionary<string, decimal>> FetchLatestRatesInBdtAsync()
{
    string json = await DownloadJsonAsync(_apiUrl).ConfigureAwait(false);
    ...
}
```

(b) A WinForms window has **one UI thread**, which draws the window and handles clicks.
* `Task.Run(...)` moves slow work (a database query, an HTTP call) onto a background thread.
* `await` means "pause this method here *without blocking the window*, and continue when the task finishes".
* `Task<T>` is "a `T` that will arrive later".
* `ConfigureAwait(false)` (used inside services) means "I don't need to come back to the UI thread". It is slightly
  faster and avoids deadlocks in library code.

(c) **Trap:** calling `_users.Login(...)` directly in a click handler freezes the whole window (title bar shows "Not
Responding") until the database answers. A second trap is `.Result` or `.Wait()` on a task from the UI thread, which
can **deadlock** forever. `async void` is only acceptable for event-handler-like methods such as `SignIn()`;
everything else returns `Task`.

### `event EventHandler`, raising it, and `?.Invoke`

(a) `Services/LiveRateStore.cs`:

```csharp
public static event EventHandler RatesUpdated;      // declare
...
EventHandler handler = RatesUpdated;                // copy
if (handler != null)
{
    handler(null, EventArgs.Empty);                 // raise
}
```

Subscribing, in `Forms/ShellFormBase.cs`:

```csharp
LiveRateStore.RatesUpdated += Rates_Updated;    // subscribe in OnLoad
LiveRateStore.RatesUpdated -= Rates_Updated;    // unsubscribe in OnFormClosed
```

There is also a generic event in `Controls/ThemedGrid.cs`:
`public event EventHandler<GridButtonEventArgs> ButtonClick;`

(b) An **event** is a list of methods to call when something happens: the publish/subscribe (observer) pattern.
* `+=` adds your method to the list and `-=` removes it.
* The signature is always `(object sender, EventArgs e)`, which is exactly the shape of `btnSignIn_Click(object
  sender, EventArgs e)`.
* `EventHandler<T>` lets you pass custom data. `GridButtonEventArgs` carries the clicked row's `Command` and `RowTag`.

(c) **Trap 1:** calling `RatesUpdated(...)` directly throws `NullReferenceException` when nobody has subscribed.
Copying it to a local and checking for `null` avoids that, and also a race where another thread unsubscribes between
the check and the call. The modern one-liner `RatesUpdated?.Invoke(null, EventArgs.Empty)` does the same thing.
**EdgeTrade does not use `?.Invoke`**; it uses the equivalent long form above.

**Trap 2:** forgetting `-=` keeps a closed form alive in memory, because the static event still references it.

### `decimal` (`m` suffix) vs `double`

(a) Everywhere money appears:

```csharp
private decimal _feePct = 0.5m;
decimal fee = Math.Round(quoteTotal * feePct / 100m, 4, MidpointRounding.AwayFromZero);   // Data/MarketOrderRepository.cs
```

(b) `decimal` is a 128-bit **base-10** number with about 28 exact digits, designed for money. The `m` suffix marks
a literal as `decimal`: `0.5m`, `100m`. It matches SQL `DECIMAL(18,4)` exactly.

(c) **Trap:** `double fee = total * 0.005;` uses binary floating point, so `0.1 + 0.2 != 0.3`. Balances drift by
fractions and `balance >= amount` checks fail randomly. Without the `m`, `0.5` is a `double` and
`decimal x = 0.5;` **does not compile**.

### `decimal.TryParse(..., out ...)`: reading numbers from text boxes

(a) `Utils/Validator.cs`:

```csharp
bool parsed = decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
              || decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
return parsed && value > 0m;
```

(b) It tries to convert text to a number and returns `true` or `false` instead of crashing. The result comes back
through the `out` parameter. Two cultures are tried, so both `1,234.50` and `1234.50` work.

(c) **Trap:** `Convert.ToDecimal(textBox.Text)` or `decimal.Parse` **throws `FormatException`** the moment a user
types "abc" or leaves the box empty, and an unhandled exception closes the app.

### `string.IsNullOrWhiteSpace`

(a) `Utils/Validator.cs`: `public static bool IsRequired(string value) { return !string.IsNullOrWhiteSpace(value); }`

(b) A single check for `null`, `""` and `"   "` (only spaces or tabs).

(c) **Trap:** `if (name == "")` misses `null` (which then crashes on `.Trim()`) and misses a name of only spaces.

### `$"..."` string interpolation: *not used in EdgeTrade*

* `$"1 {code} = {rate}"` is legal in C# 7.3, but EdgeTrade builds strings with `+` and **explicit formatting**:
  ```csharp
  "Rate " + offeredRate.ToString("0.######", inv) + quote        // Models/PriceBandViolationException.cs
  ```
* **Why:** `{rate}` inside `$""` formats using the PC's language settings. On a German or French Windows,
  `124.82` becomes `124,82`. Passing `CultureInfo.InvariantCulture` guarantees a `.` decimal point.
* **Trap:** interpolating numbers without a culture gives different output on different PCs.

### `??`, the null-coalescing operator

(a)

```csharp
return new SqlParameter(name, value ?? DBNull.Value);                     // Data/DbHelper.cs
string code = cmbBaseCurrency.SelectedValue as string ?? User.DefaultBaseCurrency;  // Forms/RegisterForm.cs
```

(b) `a ?? b` means "use `a`, unless it is `null`, then use `b`".

(c) **Trap:** the long form `x != null ? x : y` is easy to get backwards. And passing C# `null` straight into a
`SqlParameter` sends **no value at all**, which makes the query fail. SQL needs `DBNull.Value`.

### `{ get; private set; }` vs `readonly`

(a) `Models/User.cs`:

```csharp
private readonly int _userId;                       // fixed forever after the constructor
public string BaseCurrency { get; private set; }    // anyone can read; only User's own methods can change it
public void ChangeBaseCurrency(string baseCurrency) { BaseCurrency = NormalizeCurrency(baseCurrency); }
```

(b) Both protect data, at two levels:

| | `readonly` field | `{ get; private set; }` property |
|---|---|---|
| Can change after the constructor? | **No, never** | Yes, but only by code inside the class |
| Used for | identity: `_userId`, `_username`, `_orderId`, `_offeredRate` | state that legitimately changes: `Status`, `BaseCurrency`, `RemainingQuantity`, balances |
| Enforced by | the compiler, everywhere, including inside the class | the access modifier: `private` |

(c) **Trap:** `public string Status;` (a public field) lets *any* form write `user.Status = "Banana"`. A public
`{ get; set; }` has the same problem. With `private set` the only way in is `ChangeStatus()`, which validates the
value.

### Other syntax you will see everywhere

| Feature | Example in EdgeTrade | Meaning / trap |
|---|---|---|
| Anonymous method `delegate { }` | `_tabs.SelectedIndexChanged += delegate { Render(); };` (`MyOrdersView`) | An inline mini-method with no name, used for one-line event handlers. It *captures* outer variables. The code copies loop variables first (`MarketOrder captured = order;`) so each card cancels the right order. |
| Lambda `() =>` | `AddNav("market", Theme.Glyph.Swap, "Marketplace", () => new MarketplaceView());` | A shorter anonymous function. Here it is a *factory*: the page is created only when first opened. |
| `as` cast | `Session.CurrentUser as Trader`; `e.RowTag as MarketOrder` | Returns `null` instead of throwing when the type does not match. Always check for `null` afterwards. |
| `is` check | `if (order is SellOfferOrder)` (`ExecuteTrade`) | A type test, here deciding the settlement direction. |
| `out` | `_rates.TryGetValue(code, out rate)`; `LoadSettings(conn, tx, out band, out fee)` | Returns extra values from a method. |
| `params` | `ExecuteDataTable(string sql, params SqlParameter[] parameters)` | Lets callers pass any number of parameters without building an array. |
| `ref` | `DwmSetWindowAttribute(handle, 20, ref dark, 4)` (`Theme.cs`) | Passes a variable by reference into a Windows API call. |
| `lock (obj)` | `lock (Sync) { return new Dictionary<...>(_rates, ...); }` (`LiveRateStore`) | Only one thread at a time may enter. Rates are written by a background download and read by the UI. |
| `static class` | `DbHelper`, `Session`, `Theme`, `LiveRateStore`, `Validator`, `Ui`, `Toaster` | Cannot be instantiated; holds shared helpers or app-wide state. |
| `const` | `MarketOrder.SideSellOffer = "SellOffer"` | A compile-time constant. Prevents typos in magic strings. |
| `protected virtual` / `override` | `ViewBase.LoadData()` → `MarketplaceView.LoadData()`; `ShellFormBase.RefreshChrome()` → `TraderShellForm.RefreshChrome()` (calls `base.RefreshChrome()` first) | Template-method pattern: the base class decides *when*, the subclass decides *what*. |
| Nested / `sealed` classes | `WalletsView.WalletCard`, `MyOrdersView.CardBase` (abstract), `OrderCard` (sealed) | Helper classes used by only one page; `sealed` means they cannot be inherited further. |
| `[STAThread]` | `Program.Main` | WinForms (clipboard, dialogs) needs a single-threaded-apartment main thread. |
| `[DllImport]` (P/Invoke) | `SetProcessDpiAwareness`, `DwmSetWindowAttribute`, `SendMessage` | Calls native Windows functions that .NET does not wrap: DPI, dark title bar, window dragging. |
| `Math.Round(x, n, MidpointRounding.AwayFromZero)` | `CurrencyConverter.CrossRate` | .NET's default is "banker's rounding" (2.5 → 2). Money should round 2.5 → 3. |
| `CultureInfo.InvariantCulture` | `rate.ToString("#,##0.00####", CultureInfo.InvariantCulture)` | Formatting that is identical on every PC. |
| `Regex` | `new Regex(@"^[A-Za-z0-9_.]{3,30}$", RegexOptions.Compiled)` (`Validator`) | Pattern matching for input validation. `@"..."` is a verbatim string, so `\s` needs no double backslash. |

## 3.2 Generics & collections

### `List<T>`

(a) `Data/MarketOrderRepository.cs`:

```csharp
List<MarketOrder> orders = new List<MarketOrder>(table.Rows.Count);
foreach (DataRow row in table.Rows) { orders.Add(MapOrder(row)); }
```

(b) A growable array that only holds `T` objects. The `(table.Rows.Count)` argument sets the starting capacity, so
the list never has to resize.

(c) **Trap:** an `ArrayList` (from older courses) stores `object`. You must cast on the way out (`(MarketOrder)list[0]`),
a wrong cast crashes at runtime, and value types get *boxed*, which is slower. `List<T>` catches type errors **at
compile time**. EdgeTrade never uses `ArrayList`.

### `Dictionary<TKey, TValue>` (and `SortedDictionary`, `HashSet`, `KeyValuePair`)

(a) `Services/LiveRateStore.cs`:

```csharp
private static Dictionary<string, decimal> _rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
...
decimal rate;
if (_rates.TryGetValue(currency, out rate)) { return rate; }
```

(b) A key → value lookup table: "USD" → 124.823133, found instantly without looping through a list.
* `StringComparer.OrdinalIgnoreCase` makes `"usd"` and `"USD"` the same key.
* `TryGetValue` looks the key up and returns `false` if it is missing.
* `SortedDictionary<DateTime, decimal>` keeps rate history sorted by date, for the charts
  (`RateHistoryRepository`).
* `HashSet<string>` is a fast "is it in the set?" check (installed font names in `Theme`).
* `KeyValuePair` is one key/value pair (receipt lines, chart points).

(c) **Trap:** `_rates["XYZ"]` **throws `KeyNotFoundException`** for an unknown key. `TryGetValue` never throws. And a
`Dictionary` is **not thread-safe**, which is why `LiveRateStore` wraps it in `lock` and hands out *copies*.

## 3.3 ADO.NET & SQL Server (`System.Data.SqlClient`)

### `ConfigurationManager.ConnectionStrings`

(a) `Data/DbHelper.cs`:

```csharp
ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionName];   // "EdgeTradeDB"
if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
{
    throw new ConfigurationErrorsException("Connection string '" + ConnectionName + "' is missing from App.config.");
}
return settings.ConnectionString;
```

(b) Reads the `<connectionStrings>` section of `App.config`. At build time `App.config` is copied as
`EdgeTrade.exe.config` next to the program.

(c) **Trap:** hard-coding the string means recompiling to change servers. Also, if you forget the
`System.Configuration` *reference*, `ConfigurationManager` does not exist and the project will not compile.

### `SqlConnection`

(a) `DbHelper.OpenConnection()`:

```csharp
SqlConnection connection = new SqlConnection(ConnectionString);
try { connection.Open(); return connection; }
catch { connection.Dispose(); throw; }
```

(b) A live connection to SQL Server. .NET keeps a **pool** of connections, so opening and closing is cheap;
`Dispose()` returns the connection to the pool.

(c) **Trap:** keeping one global connection open for the whole app breaks when the server restarts, and it is not
safe across threads. EdgeTrade opens a connection per operation, inside `using`.

### `SqlCommand` and parameters (SQL-injection defence)

(a) `DbHelper.CreateCommand`, `DbHelper.Param` and `DbHelper.DecimalParam`:

```csharp
SqlCommand command = new SqlCommand(sql, connection, transaction);
command.CommandType = CommandType.Text;
foreach (SqlParameter parameter in parameters) { command.Parameters.Add(parameter); }

SqlParameter parameter = new SqlParameter(name, SqlDbType.Decimal);
parameter.Precision = precision;   // 18
parameter.Scale = scale;           // 4 for amounts, 6 for rates
parameter.Value = value;
```

Used like this (`UserRepository.Login`):

```csharp
DbHelper.ExecuteDataRow("SELECT ... FROM dbo.Users WHERE Username = @Username;",
                        DbHelper.Param("@Username", username.Trim()));
```

(b) The SQL text contains a **placeholder** `@Username`; the value travels **separately**. SQL Server never treats
the value as code.

(c) **Trap (SQL injection):** `"... WHERE Username = '" + txtUser.Text + "'"`. A user typing
`' OR 1=1 --` logs in as the first account, and `'; DROP TABLE Users; --` deletes the table.

**About `Parameters.AddWithValue`: not used in EdgeTrade.** `AddWithValue("@Amount", 12.5m)` makes SQL *guess*
the type from the C# value. For decimals it can guess the wrong precision or scale and silently round the money.
EdgeTrade's `AmountParam` and `RateParam` set `Precision`/`Scale` explicitly to match `DECIMAL(18,4)` and
`DECIMAL(18,6)`.

### `ExecuteNonQuery`

(a) `WalletRepository.DebitAvailable`:

```csharp
int rows = DbHelper.ExecuteNonQuery(conn, tx,
    "UPDATE dbo.Wallets SET AvailableBalance = AvailableBalance - @Amount ... WHERE ... AND AvailableBalance >= @Amount;", ...);
if (rows == 0) { throw new InsufficientAvailableFundsException(...); }
```

(b) Runs INSERT, UPDATE or DELETE and returns **how many rows changed**. EdgeTrade uses that number as a success
check: 0 rows means "the balance was too low".

(c) **Trap:** ignoring the return value. Checking `SELECT balance` first and then running `UPDATE` separately lets
two clicks at the same moment both pass the check: a "race condition" double-spend.

### `ExecuteScalar`

(a) `MarketOrderRepository.CreateOrder`:

```csharp
int orderId = Convert.ToInt32(DbHelper.ExecuteScalar(conn, tx,
    "INSERT INTO dbo.MarketOrders (...) VALUES (...); SELECT CAST(SCOPE_IDENTITY() AS INT);", ...));
```

(b) Returns the **first column of the first row** as an `object`. `SCOPE_IDENTITY()` returns the auto-number
(`IDENTITY`) just created **in this scope**, i.e. the new `OrderId`.

(c) **Trap:** using `@@IDENTITY` (or `SELECT MAX(OrderId)`) can return *someone else's* id when two users insert at
once. Also, `ExecuteScalar` returns `DBNull.Value` for a SQL NULL, so `DbHelper.ExecuteScalar` converts that to C#
`null` before you `Convert` it.

### `ExecuteReader` + `SqlDataReader`: *not used in EdgeTrade*

* A `SqlDataReader` streams rows one at a time while the connection stays open:
  `while (reader.Read()) { ... reader["Col"] ... }`. It is the fastest option for huge result sets.
* EdgeTrade's result sets are small (dozens of rows), so it uses `SqlDataAdapter` to copy them into a `DataTable`
  (next item). The connection closes immediately, and the table can be filtered, re-rendered and passed between
  methods.
* **Trap with readers:** forgetting to close the reader blocks the connection ("There is already an open DataReader
  associated with this Command").

### `SqlDataAdapter` + `DataTable` (and `DataRow`)

(a) `DbHelper.ExecuteDataTable`:

```csharp
using (SqlCommand command = CreateCommand(connection, transaction, sql, parameters))
using (SqlDataAdapter adapter = new SqlDataAdapter(command))
{
    DataTable table = new DataTable();
    adapter.Fill(table);      // runs the query and copies every row into memory
    return table;
}
```

Reading a row (`DbHelper`):

```csharp
public static decimal GetDecimal(DataRow row, string column)
{
    object value = row[column];
    return value == DBNull.Value ? 0m : Convert.ToDecimal(value);
}
```

(b) A `DataTable` is an in-memory spreadsheet (`Rows`, `Columns`) and a `DataRow` is one row of it. Repositories
either return the table directly to the UI (Ledger, Approvals, Moderation) or convert each row into a model object
(`MapOrder`, `MapUser`, `MapWallet`).

(c) **Trap:** `(decimal)row["Amount"]` crashes with `InvalidCastException` when the column is NULL. That is why every
read goes through `DbHelper.GetX`.

**About `DataView`: not used in EdgeTrade.** A `DataView` is a sortable, filterable *window* on a `DataTable`.
EdgeTrade filters in C# while rendering the grid instead (`LedgerView.Render()` skips rows that don't match the
search box), because each row needs custom formatting anyway.

### `SqlTransaction` (`BeginTransaction`, `Commit`, `Rollback`)

(a) `DbHelper.ExecuteInTransaction`:

```csharp
using (SqlConnection connection = OpenConnection())
using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted))
{
    try
    {
        T result = work(connection, transaction);   // the repository's code runs here
        transaction.Commit();                        // save everything
        return result;
    }
    catch
    {
        SafeRollback(transaction);                   // undo everything
        throw;                                       // let the UI show the original error
    }
}
```

Used by `ExecuteTrade`, `CreateOrder`, `CancelOrder`, `Register`, `Withdraw`, `ApproveDepositRequest`, `AddCurrency`,
`SetCurrencyActive` and `PersistRates`.

(b) Groups several SQL statements into **one all-or-nothing unit**.
* Every `SqlCommand` inside must be given the same `transaction` object, which is why `DbHelper` has the
  `(conn, tx, ...)` overloads.
* SQL row locks such as `WITH (UPDLOCK, ROWLOCK)` in `LoadOrderForUpdate` stop two users from filling the same order
  at the same moment.

(c) **Trap 1:** running the five UPDATEs of a trade separately means a crash halfway loses money.

**Trap 2:** creating a `SqlCommand` on the connection but forgetting to pass the transaction throws "ExecuteNonQuery
requires the command to have a transaction…".

**Trap 3:** `throw ex;` instead of `throw;` erases the original stack trace.

### `DBNull.Value`

(a) `DbHelper.Param` uses `value ?? DBNull.Value`. `MarketOrderRepository.GetOrderBook` passes "no filter" like this:

```csharp
new SqlParameter("@Base", SqlDbType.Char, 3)
{
    Value = string.IsNullOrWhiteSpace(baseCurrencyFilter) ? (object)DBNull.Value : Validator.NormalizeCurrencyCode(baseCurrencyFilter)
}
```

The SQL then says `AND (@Base IS NULL OR o.BaseCurrency = @Base)`.

(b) `DBNull.Value` is .NET's object for **SQL NULL**. C# `null` means "no object"; `DBNull.Value` means "a database
value that is empty". They are different.

(c) **Trap:** comparing `row["Phone"] == null` is always false (it is `DBNull.Value`), and `(string)row["Phone"]`
throws `InvalidCastException`.

## 3.4 Security, HTTP & JSON

### `SHA256.Create()`, `Encoding.UTF8.GetBytes`, `ComputeHash`, `b.ToString("x2")`

(a) `Utils/PasswordHasher.Hash`, shown in Step 2.3.

(b) Line by line:
* `SHA256.Create()` makes a hashing engine.
* `Encoding.UTF8.GetBytes(text)` turns characters into bytes (hashes work on bytes).
* `ComputeHash` produces 32 bytes.
* `b.ToString("x2")` writes each byte as 2 **lowercase hex** digits, e.g. `03`, `ac`.
* `StringBuilder.Append` collects the 64 characters efficiently.

(c) **Trap 1:** `"X2"` (uppercase) would not match the lowercase hashes in `setup.sql`, so nobody could log in.

**Trap 2:** building the string with `hash += ...` in a loop creates 32 throw-away strings; `StringBuilder` avoids
that.

**Trap 3:** comparing hashes with `==` returns faster when the first characters differ (a timing leak).
`Verify` uses constant-time XOR.

### `ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12`

(a) `Program.Main` and `LiveApiRateService.EnsureTls12()`.

(b) Tells .NET which encryption protocol to use for HTTPS. open.er-api.com only accepts TLS 1.2 or newer.

(c) **Trap:** on some Windows/.NET 4.x setups the default is TLS 1.0, and every request fails with "The request was
aborted: Could not create SSL/TLS secure channel". That looks like "no internet" when the internet is fine.

### `HttpClient` (`GetAsync` + `ReadAsStringAsync`; `GetStringAsync` is not used)

(a) `Services/LiveApiRateService.cs`:

```csharp
private static readonly HttpClient Http = CreateClient();   // ONE shared client, Timeout = 6 s
...
using (CancellationTokenSource cts = new CancellationTokenSource(RequestTimeout))
using (HttpResponseMessage response = await Http.GetAsync(url, cts.Token).ConfigureAwait(false))
{
    response.EnsureSuccessStatusCode();
    return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
}
```

(b) Downloads the JSON text from the REST API without freezing the UI.
* `GetAsync` returns the full response.
* `EnsureSuccessStatusCode()` throws for HTTP errors such as 404 or 500.
* The `CancellationTokenSource` aborts the request after 6 seconds.

`Http.GetStringAsync(url)` would be a one-line shortcut, but it cannot take a cancellation token in .NET 4.8 and
hides the status code. EdgeTrade uses the longer form for control.

(c) **Trap 1:** `new HttpClient()` inside a `using` for every request. Closed sockets linger for minutes, and a
30-second refresh timer would eventually exhaust them ("socket exhaustion"). EdgeTrade creates one `static readonly`
client.

**Trap 2:** no timeout. The default is 100 seconds of frozen "Connecting…".

### `JavaScriptSerializer` (JSON parsing)

(a) `LiveApiRateService.ParseUsdRates`:

```csharp
JavaScriptSerializer serializer = new JavaScriptSerializer();
Dictionary<string, object> root = serializer.Deserialize<Dictionary<string, object>>(json);
object ratesObject;
Dictionary<string, object> rawRates = root.TryGetValue("rates", out ratesObject) ? ratesObject as Dictionary<string, object> : null;
...
value = Convert.ToDecimal(pair.Value, CultureInfo.InvariantCulture);
```

(b) Turns JSON text into C# dictionaries. JSON objects `{...}` become `Dictionary<string, object>`; numbers come back
as `int`, `decimal` or `double` depending on their shape, hence `Convert.ToDecimal`. It lives in
`System.Web.Extensions`, a built-in assembly, so no NuGet package such as Newtonsoft.Json is needed.

(c) **Trap:** parsing JSON with `string.Split` or `IndexOf` breaks the moment the API adds a field or changes the
order. Not checking `"result" == "success"` would treat an error response as rates.

### `Math.Abs`

(a) `MarketOrderRepository.ValidatePriceBand`:

```csharp
decimal deviation = CurrencyConverter.DeviationPercent(offeredRate, benchmarkRate);   // e.g. -6.2 or +6.2
if (Math.Abs(deviation) > maxBandPct)
{
    throw new PriceBandViolationException(offeredRate, benchmarkRate, deviation, maxBandPct, baseCurrency, quoteCurrency);
}
```

(b) Absolute value: −6.2 becomes 6.2. One comparison then covers both "too cheap" and "too expensive".

(c) **Trap:** `if (deviation > 5)` alone lets a 50%-too-cheap ad through.

### `DateTime.Now`

(a) `Session.Start` (`LoginTime = DateTime.Now`), `LiveApiRateService` (`LastUpdated = DateTime.Now`) and
`CurrencyWallet.Touch()`. The ribbon shows `LastUpdated.ToString("HH:mm:ss", CultureInfo.InvariantCulture)`.

(b) The current local date and time. `DateTime.Today` is today at midnight; Analytics uses it to cut chart ranges.

(c) **Trap:** mixing C# `DateTime.Now` with SQL `GETDATE()` is fine on one PC, but they can differ across servers.
That is why trade timestamps come from the database (`DEFAULT (GETDATE())`), the single source of truth. Also, `"HH"`
is 24-hour and `"hh"` is 12-hour, a common format typo.

## 3.5 WinForms & GDI+ graphics

### `Application.Run`

(a) `Program.Main`: `Application.Run(new LoginForm());`

(b) Starts the **message loop**: the endless loop that receives mouse, keyboard and paint messages from Windows and
dispatches them to your controls' events. When that form closes, the loop ends and the app exits.

(c) **Trap:** if you `Close()` the form passed to `Application.Run` (the login form) while the dashboard is open, the
whole app quits. EdgeTrade **hides** the login form during the session (`Hide()`) and shows it again after sign-out.

### `Form.Show` vs `Form.ShowDialog`

(a) `LoginForm.SignIn`:

```csharp
Session.Start(user);
Hide();
using (Form dashboard = user.CreateDashboard())
{
    result = dashboard.ShowDialog();   // blocks HERE until the dashboard closes
}
Session.Logout();
if (result == LogoutResult) { ... Show(); ... }
```

Dialogs use `ModalBase.ShowModal(owner)`, which calls `ShowDialog(backdrop)`.

(b) The two differ like this:
* `ShowDialog()` is **modal**: the code waits on that line, the other windows are disabled, and it returns a
  `DialogResult` (`OK`, `Cancel`, `Retry`).
* `Show()` is **modeless**: it returns immediately and both windows stay usable.

EdgeTrade uses modal dialogs everywhere, so the calling code can simply do
`if (modal.ShowModal(this) == DialogResult.OK) { ... }`. The only `Show()` calls are the login window reappearing
and the dimmed backdrop.

(c) **Trap:** with `Show()` you cannot "wait for the user's answer". You would need callbacks, and the user could
open the same dialog five times. Forgetting `using` around a `ShowDialog` form leaks it, because a closed modal form
is hidden, not disposed.

### `UserControl` view swapping

(a) `Forms/ShellFormBase.Navigate`:

```csharp
if (!_views.TryGetValue(key, out view))
{
    view = factory();                 // create once
    view.Shell = this;
    view.Dock = DockStyle.Fill;
    _views[key] = view;
    _content.Controls.Add(view);
}
foreach (KeyValuePair<string, ViewBase> pair in _views) { pair.Value.Visible = pair.Key == key; }
view.BringToFront();
view.Activate();                      // reloads data if it was marked stale
```

(b) Each page is a `UserControl`, a reusable mini-form. Instead of opening a new window per page, the shell keeps
**one** content panel and shows one page at a time.

(c) The classic academic way is `_content.Controls.Clear(); _content.Controls.Add(new MarketplaceView());`. That
works, but:
* **`Controls.Clear()` does not dispose the removed controls**, so memory and window handles leak on every click;
* the page loses its state (selected currency, scroll position);
* the page must rebuild from scratch every time.

EdgeTrade caches the pages and toggles `Visible`. Where it *does* rebuild child controls (`WalletsView.RenderCards`,
`MyOrdersView.Render`), it calls `c.Dispose()` on each one **before** `Controls.Clear()`.

### `DataGridView` events & properties (as `ThemedGrid`)

(a) `Controls/ThemedGrid.cs` (`public class ThemedGrid : DataGridView`):

```csharp
ReadOnly = true;  AllowUserToAddRows = false;  RowHeadersVisible = false;
SelectionMode = DataGridViewSelectionMode.FullRowSelect;
AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
EnableHeadersVisualStyles = false;          // allows custom header colours
DefaultCellStyle.BackColor = Theme.Card;
...
public int AddRow(object tag, params object[] values)
{
    int index = Rows.Add(values);
    Rows[index].Tag = tag;                   // remember the MarketOrder / DataRow behind this row
    return index;
}
protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e) { ... draw badges/buttons/avatars ... }
protected override void OnMouseClick(MouseEventArgs e) { ... HitTest → raise ButtonClick(Command, Rows[i].Tag) ... }
```

(b) `DataGridView` is WinForms' table control. EdgeTrade **inherits** from it, configures it once, and overrides
painting so cells can show coloured badges, avatars and buttons. Each row's `Tag` stores the object behind it, so a
click handler gets the actual `MarketOrder` instead of re-parsing cell text.

(c) **Trap 1:** the default grid lets users type into cells, add blank rows and resize everything. **Trap 2:**
binding a raw `DataTable` with `DataSource` shows database column names and unformatted decimals such as
`124.823133`. **Trap 3:** finding the clicked record with `Rows[i].Cells[0].Value.ToString()` breaks when the column
order changes.

### `ComboBox` (`DataSource` / `DisplayMember` / `ValueMember`): *not used*; `ThemedDropDown` replaces it

(a) `Forms/RegisterForm.cs`:

```csharp
cmbBaseCurrency = new ThemedDropDown();
cmbBaseCurrency.ShowSubText = true;
cmbBaseCurrency.SetItems(Ui.CurrencyItems(CurrencyCatalog.ActiveCodes, CurrencyCatalog.Names, null), User.DefaultBaseCurrency);
...
string baseCurrency = cmbBaseCurrency.SelectedValue as string;
```

`DropItem` (`Controls/Inputs.cs`) holds `Value` (`"USD"`), `Text` (`"USD"`) and `SubText` (`"US Dollar"`).

(b) It does the same job as `ComboBox.DataSource = list; DisplayMember = "Text"; ValueMember = "Value";`: show
friendly text, return the code. In addition, the popup (a `ToolStripDropDown`) has a **search box**, which is
essential with 60 currencies, and it matches the dark theme. A standard `ComboBox` cannot be fully dark-styled.

(c) **Trap with a real `ComboBox`:**
* setting `DataSource` *before* `DisplayMember`/`ValueMember` fires `SelectedIndexChanged` with a half-configured
  control;
* reading `SelectedItem` gives the whole object instead of the code;
* typing into a `DropDown`-style box lets users enter currencies that do not exist (use `DropDownList`).

### `MessageBox.Show`: *not used*; `ConfirmModal` and `Toaster` replace it

(a)

```csharp
// Questions (UserControls/ApprovalsView.cs):
if (!ConfirmModal.Ask(FindForm(), "Approve deposit D-" + id.ToString("00000"), "Credit " + amount + " to " + who + "'s Available balance? ...",
                      "Approve & credit", ButtonVariant.Buy)) { return; }
// Notifications (UserControls/ViewBase.cs → Controls/Toaster.cs):
Toast("Approved — " + amount + " credited to " + who + ".", ToastKind.Success);
// Errors inside dialogs (Forms/ModalBase.cs):
ShowError(ex.Message);
```

(b) Three replacements, each matching what `MessageBox` would have done:
* `ConfirmModal.Ask` is a themed Yes/No that returns a `bool`, i.e. `MessageBox` with `MessageBoxButtons.OKCancel`.
* Toasts are small coloured cards at the bottom-left that disappear after 4–6 seconds (a `Timer`). They do not
  block the user.
* `ShowError` puts a red callout *inside* the dialog, next to the fields.

(c) **Trap:** `MessageBox` is a grey Windows dialog that ignores the theme, blocks every window and needs a click for
every "Saved!". Users learn to click OK without reading.

### `Timer` (`System.Windows.Forms.Timer`)

(a) There are four timers:

| Where | Interval | Job |
|---|---|---|
| `Forms/ShellFormBase.cs` | 30,000 ms | live-rate refresh + target-watcher check |
| `Forms/SplashForm.cs` | 16 ms (about 60 fps) | spinning-coin animation |
| `Controls/TickerStrip` | 16 ms | scrolling ticker |
| `Controls/Toaster.cs` | 4,000 / 6,000 ms, one-shot | auto-hide a toast |

The shell's timer, for example:

```csharp
_refreshTimer.Interval = 30000;
_refreshTimer.Tick += delegate { RefreshNow(true); };
_refreshTimer.Start();          // in OnLoad
_refreshTimer.Stop();           // in OnFormClosed
```

(b) Raises `Tick` every `Interval` milliseconds **on the UI thread**, so the handler may touch controls directly.

(c) **Trap 1:** `System.Timers.Timer` or `System.Threading.Timer` fire on background threads, and touching a control
there throws "Cross-thread operation not valid". **Trap 2:** `Thread.Sleep` in a loop freezes the window. **Trap 3:**
forgetting `Stop()`/`Dispose()` lets the timer keep firing after the form closes.

### `OnPaint` / `PaintEventArgs` / `Graphics` (GDI+ custom drawing)

(a) `Forms/SplashForm.cs`:

```csharp
protected override void OnPaint(PaintEventArgs e)
{
    Graphics g = e.Graphics;
    Theme.PrepareGraphics(g);                       // anti-aliasing + ClearType text
    using (LinearGradientBrush bg = new LinearGradientBrush(client, Theme.Blend(Theme.Background, Theme.Violet, 0.12), Theme.Chrome, 90f))
    {
        g.FillRectangle(bg, client);
    }
    DrawCoin(g, client.Width / 2f, Theme.S(118f), Theme.S(150f));   // the spinning logo coin
    ...
}
```

The animation (`Animation_Tick`) changes `_angle` and calls `Invalidate()`. That asks Windows to repaint, which
calls `OnPaint` again.

(b) Every control draws itself in `OnPaint`. `e.Graphics` is the drawing surface: `FillRectangle`, `FillEllipse`,
`DrawLines` (the chart line), `FillPath` with a rounded `GraphicsPath` (all the rounded cards), `DrawImage` (the
logo). Brushes and pens are wrapped in `using` because they hold GDI handles.

Text is drawn with `TextRenderer.DrawText` (`Theme.DrawText`) for crisp ClearType text. `SetStyle(... OptimizedDoubleBuffer ...)`
in `PaintedControl` draws off-screen first, which prevents flicker.

(c) **Trap 1:** `this.CreateGraphics()` from a button click draws once, and the drawing disappears the moment the
window is covered or resized. Always draw in `OnPaint` and call `Invalidate()`. **Trap 2:** not disposing brushes or
pens leaks GDI handles (Windows allows 10,000 per process). **Trap 3:** without double buffering, animations flicker.

### `Bitmap` and `Icon` (`Icon.FromHandle` is *not used*)

(a) `Utils/Theme.cs`:

```csharp
using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("EdgeTrade.Assets.Logo.png"))
{
    _logo = stream == null ? new Bitmap(1, 1) : (Image)new Bitmap(stream);
}
...
using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("EdgeTrade.Assets.EdgeTrade.ico"))
{
    _appIcon = stream == null ? SystemIcons.Application : new Icon(stream);
}
```

`Theme.ApplyWindowChrome(form)` sets `form.Icon = AppIcon` on every window.

(b) The logo and icon are **embedded resources**, compiled *inside* `EdgeTrade.exe`
(`<EmbeddedResource Include="Assets\Logo.png" />` in the csproj), so the app has no loose image files to lose.
`new Bitmap(stream)` decodes the PNG and `new Icon(stream)` loads the multi-size `.ico`. Both are loaded once and
cached in static fields.

`Icon.FromHandle(bitmap.GetHicon())` converts a `Bitmap` into an icon at runtime, but it leaks a native handle unless
you call `DestroyIcon`. Loading a real `.ico` avoids that entirely.

(c) **Trap:** `new Bitmap(@"C:\Users\me\Desktop\logo.png")` works on your PC and crashes on the examiner's.
`Icon.FromHandle` without `DestroyIcon` leaks a handle on every call.

### Extra WinForms nuances worth knowing

| Feature | Where | Why |
|---|---|---|
| `Control.BeginInvoke(...)` | `ShellFormBase.Rates_Updated`, `LoginForm.Rates_Updated`, `PostAdModal.Rates_Updated` | `RatesUpdated` can fire on a background thread. `BeginInvoke` queues the redraw onto the UI thread. Touching controls from a worker thread throws `InvalidOperationException`. |
| `AcceptButton = _submit;` | every dialog, `LoginForm` | Pressing **Enter** clicks that button. `FlatButton` implements `IButtonControl` so this works with a custom button. |
| `KeyPreview` + `OnKeyDown` (Esc) | `ModalBase` | The form sees keys before its controls, so **Esc** closes any dialog. |
| `Dock = DockStyle.Top/Left/Fill` | shell ribbon, sidebar, content | Panels stick to edges and resize with the window. The order of `Controls.Add` decides which docks first. |
| `CreateParams` override | `ModalBase`, `SplashForm` | Adds the Windows `CS_DROPSHADOW` class style: a native shadow under borderless windows. |
| `Clipboard.SetText` | `ReceiptModal.CopyToClipboard` | Needs `[STAThread]` on `Main`. |
| `LicenseManager.UsageMode` | `Utils/DesignerPreview.cs` | Tells "running in the Visual Studio designer" apart from "running for real". |

## 3.6 File-by-file built-in audit table

| File | Built-in .NET features used |
|---|---|
| `Program.cs` | `[STAThread]`, `Application.EnableVisualStyles`, `SetCompatibleTextRenderingDefault`, `Application.Run`, `ServicePointManager.SecurityProtocol`, `using` + `ShowDialog` |
| `Properties/AssemblyInfo.cs` | assembly attributes (`AssemblyTitle`, `Guid`, `AssemblyVersion`). Generated by Visual Studio. |
| `Form1.cs` | template `Form` + `InitializeComponent`. Unused leftover from the project template. |
| **Utils/** | |
| `Utils/PasswordHasher.cs` | `SHA256.Create`, `ComputeHash`, `Encoding.UTF8.GetBytes`, `StringBuilder`, `byte.ToString("x2")`, `ToLowerInvariant`, `ArgumentNullException`, bitwise `^` / `\|=` |
| `Utils/Session.cs` | static auto-properties `{ get; private set; }`, `DateTime.Now` / `MinValue`, `as` casts, `InvalidOperationException` |
| `Utils/Validator.cs` | `Regex` (`RegexOptions.Compiled \| CultureInvariant`), `string.IsNullOrWhiteSpace`, `decimal.TryParse` + `NumberStyles` + `CultureInfo`, `out`, `const`, `ToUpperInvariant` |
| `Utils/CurrencyConverter.cs` | `decimal`, `Math.Round` + `MidpointRounding.AwayFromZero`, `IDictionary<string, decimal>`, `TryGetValue`, `KeyNotFoundException`, `ArgumentOutOfRangeException`, `ToString("#,##0.00##", InvariantCulture)`, `StringComparison.OrdinalIgnoreCase` |
| `Utils/Theme.cs` | `Color`, `ColorTranslator.FromHtml`, `Font` + `GraphicsUnit`, `InstalledFontCollection`, `HashSet`, `Dictionary` cache, `Assembly.GetManifestResourceStream`, `Bitmap`, `Icon`, `SystemIcons`, `GraphicsPath.AddArc`, `SolidBrush`, `Pen`, `TextRenderer.DrawText` / `MeasureText`, `SmoothingMode`, `TextRenderingHint`, `[DllImport]` (`dwmapi`, `uxtheme`), `ref`, nested `static class Glyph` |
| `Utils/DpiAwareness.cs` | `[DllImport]` (`shcore.dll`, `user32.dll`), nested `try/catch` fallbacks |
| `Utils/DesignerPreview.cs` | `LicenseManager.UsageMode`, `Control.Controls.RemoveAt`, `Dispose`, `Screen.PrimaryScreen.WorkingArea`, `ContainerControl.AutoScaleMode` |
| **Models/** | |
| `Models/User.cs` | `abstract class`, `abstract` property and method, `readonly` fields, `{ get; private set; }`, `const`, `protected` constructor, `override ToString`, static factory, `StringComparison.OrdinalIgnoreCase`, `ArgumentException` |
| `Models/Trader.cs`, `Models/Admin.cs` | `: base(...)` constructor chaining, `override` property and method, returns `Form` (`System.Windows.Forms`) |
| `Models/MarketOrder.cs` | `abstract` members, `readonly`, `const`, `Math.Min`, `Math.Round`, static factory, `ArgumentOutOfRangeException`, `InvalidOperationException` |
| `Models/SellOfferOrder.cs`, `Models/BuyBidOrder.cs` | `: base(...)`, `override` abstract members |
| `Models/TradeStatus.cs` | `static class` of `const string` statuses, `switch` on a string in `Label`, a `static bool IsPending` helper |
| `Models/CurrencyWallet.cs` | `readonly`, `private set`, guard methods, `DateTime.Now`, custom exception throw |
| `Models/InsufficientAvailableFundsException.cs`, `Models/SelfTradeException.cs` | `: Exception`, `: base(message)`, `decimal.ToString(format)`, computed property |
| `Models/PriceBandViolationException.cs` | `: base(...)` and `: this(...)` constructor chaining, `public static` helpers, `CultureInfo.InvariantCulture`, `Math.Round` |
| **Services/** | |
| `Services/IExchangeRateProvider.cs` | `interface`, `Task<Dictionary<string, decimal>>` |
| `Services/LiveApiRateService.cs` | `HttpClient` (static shared), `GetAsync`, `HttpResponseMessage.EnsureSuccessStatusCode`, `ReadAsStringAsync`, `CancellationTokenSource`, `async`/`await`, `ConfigureAwait(false)`, `TaskCanceledException`, `JavaScriptSerializer.Deserialize`, `Convert.ToDecimal` / `ToString` with `CultureInfo`, `ServicePointManager`, `TimeSpan`, constructor chaining `: this(...)`, `DbHelper.ExecuteInTransaction` with an anonymous `delegate` |
| `Services/OfflineMockRateService.cs` | collection initializer `{ { "BDT", 1m }, ... }`, `Task.Run`, `DataTable` / `DataRow` |
| `Services/LiveRateStore.cs` | `static event EventHandler`, `lock`, `Task`, `Task.FromResult`, `IsCompleted`, `Dictionary` copy constructor, `DateTime.Now - LastUpdated < maxAge` (`TimeSpan` comparison) |
| `Services/CurrencyCatalog.cs` | `lock`, `List<string>`, `Dictionary` with `StringComparer.OrdinalIgnoreCase`, `static readonly string[]` |
| **Data/** | |
| `Data/DbHelper.cs` | `ConfigurationManager.ConnectionStrings`, `ConfigurationErrorsException`, `SqlConnection`, `SqlCommand`, `CommandType.Text`, `SqlParameter` + `SqlDbType.Decimal` + `Precision`/`Scale`, `ExecuteNonQuery`, `ExecuteScalar`, `SqlDataAdapter.Fill`, `DataTable`, `DataRow`, `SqlTransaction` + `BeginTransaction(IsolationLevel.ReadCommitted)` + `Commit` + `Rollback`, `DBNull.Value`, generics `ExecuteInTransaction<T>(Func<...>)`, `Action<...>`, `params`, `throw;` |
| `Data/UserRepository.cs` | `SCOPE_IDENTITY()`, transactions via anonymous `delegate`, `Convert.ToInt32`, `UnauthorizedAccessException`, `InvalidOperationException` |
| `Data/WalletRepository.cs` | guarded `UPDATE … WHERE balance >= @Amount`, `WITH (UPDLOCK, HOLDLOCK)`, `UNION ALL`, `List<CurrencyWallet>`, `Math.Round`, `internal static` building blocks, SQL `THROW` |
| `Data/MarketOrderRepository.cs` | `WITH (UPDLOCK, ROWLOCK)`, `SqlParameter` object initializer `{ Value = ... }`, `is` type test, `Math.Abs`, `Math.Min`, `MidpointRounding`, `List<MarketOrder>`, `Dictionary<int, AdvertiserStats>`, nested public class, `DataTable.Columns.Add` / `Rows.Add`, `UPDATE … OUTPUT inserted.*`, `KeyNotFoundException` |
| `Data/TradeRepository.cs` | `UNION ALL`, `CASE WHEN`, `GROUP BY CAST(… AS DATE)`, `TOP (@Top)`, `NULLIF`, `Math.Max` |
| `Data/AdminRepository.cs` | scalar sub-queries, `LEFT JOIN`, `WITH (UPDLOCK, ROWLOCK)`, `DecimalParam`, `RunInTransaction`, `ArgumentOutOfRangeException` |
| `Data/AuditRepository.cs` | `internal static` + `public static` overloads, swallowed `try/catch`, `Substring` truncation |
| `Data/RateHistoryRepository.cs` | `@@ROWCOUNT` upsert, `SortedDictionary<DateTime, decimal>`, nested generic `Dictionary<string, SortedDictionary<…>>`, `List<KeyValuePair<DateTime, decimal>>`, `IEnumerable<DateTime>` |
| **Controls/** | |
| `Controls/Layout.cs` | `interface IAutoHeight`, `Panel`, `Control`, `SetStyle(ControlStyles…)`, `OnLayout`, `OnControlAdded`, `AutoScroll`, `TextRenderer`, `internal static class` |
| `Controls/RoundedPanel.cs` | `OnPaintBackground`, `GraphicsPath`, `Region`, `Padding` |
| `Controls/FlatButton.cs` | `IButtonControl` (`DialogResult`, `NotifyDefault`, `PerformClick`), `OnClick`, mouse/key/focus overrides, `Cursors.Hand` |
| `Controls/Inputs.cs` | wraps `TextBox` (`UseSystemPasswordChar`, `MaxLength`), `SendMessage(EM_SETCUEBANNER 0x1501)` for placeholders, `ToolStripDropDown`, `ToolStripControlHost`, `ToolStripRenderer`, `Timer` animation, `event EventHandler` (`SuffixClick`, `SelectionChanged`, `SelectedIndexChanged`, `CheckedChanged`, `ValueChanged`, `ValueCommitted`), `CultureInfo`, `Math.Round` |
| `Controls/ThemedGrid.cs` | **inherits `DataGridView`**, `DataGridViewTextBoxColumn`, `FillWeight`, `DataGridViewCellStyle`, `OnCellPainting`, `HitTest`, `GetCellDisplayRectangle`, `InvalidateRow`, `EventHandler<GridButtonEventArgs>`, `Rows[i].Tag` |
| `Controls/Visuals.cs` | `Timer` (ticker scroll, status pill pulse), `LinearGradientBrush`, `Graphics.DrawLines`, `FillPath`, `DrawImage`, `List<TickerItem>`, mouse hover tooltip in `LineChart` |
| `Controls/ChipStrip.cs` | `OnMouseMove` / `OnMouseClick` hit-testing, `List<KeyValuePair<string, string>>`, `event EventHandler` |
| `Controls/Toaster.cs` | static `Dictionary<Form, List<Toast>>`, one-shot `Timer`, `Form.Controls.Add` / `Remove`, `FindForm()`, `BringToFront`, `Dispose` |
| `Controls/Ui.cs` | `static` factory methods, `params Control[]`, `out` parameters, `ToString` format strings, `DateTime.Now - when` (`TimeSpan`) |
| **Forms/** | |
| `Forms/SplashForm.cs` | `Stopwatch`, `Timer` (16 ms), `Task.Run`, `Task<bool>.Result`, `OnShown`, `OnPaint`, `LinearGradientBrush`, `PathGradientBrush`, `GraphicsState` `Save`/`Restore`, `SetClip`, `TranslateTransform`, `ScaleTransform`, `Math.Cos`, `CreateParams` |
| `Forms/LoginForm.cs` | `async void` + `await Task.Run`, `catch (SqlException)`, `Hide` / `Show` / `ShowDialog`, `DialogResult.Retry`, `AcceptButton`, `BeginInvoke(new Action(...))`, event `+=` / `-=`, nested `sealed class` (`BrandPanel`, `RateTile`), `PathGradientBrush` |
| `Forms/ShellFormBase.cs` | `Dictionary<string, Func<ViewBase>>` (page factories), `Timer` (30 s), `async void`, `protected virtual Task`, `public virtual void`, `Dock`, `Screen.PrimaryScreen.WorkingArea`, `BeginInvoke`, `Paint +=` lambda |
| `Forms/TraderShellForm.cs` | `: base(trader)`, lambdas `() => new MarketplaceView()`, `override async Task`, `Task.Run`, `DataTable`, `System.Media.SystemSounds.Asterisk.Play()`, `(string)row["..."]` casts |
| `Forms/AdminShellForm.cs` | `: base(admin)`, `override RefreshChrome`, `Convert.ToInt32(ExecuteScalar(...))` |
| `Forms/ModalBase.cs` | `FormBorderStyle.None`, `FlowLayoutPanel` (`RightToLeft`), `KeyPreview`, `OnKeyDown` (Esc), `CreateParams`, `ShowDialog(owner)`, `Form.Opacity` backdrop, `[DllImport]` `ReleaseCapture` / `SendMessage`, `Screen.FromControl` |
| `Forms/RegisterForm.cs` | `ThemedDropDown` as `ComboBox` replacement, multiple `catch` blocks by exception type, `Cursors.WaitCursor`, `string.Split` |
| `Forms/PostAdModal.cs` | `async void` + `await Task.Run`, ternary-chosen repository call, typed `catch` (`PriceBandViolationException`, `InsufficientAvailableFundsException`, …), `Math.Floor`, event `+=` / `-=`, `BeginInvoke` |
| `Forms/TakeOrderModalBase.cs` | `protected` constructor, `async void`, `catch (SelfTradeException)`, `Math.Floor`, `Math.Min` / `Max` |
| `Forms/BuyFromSellerModal.cs`, `Forms/SellToBuyerModal.cs` | `: base(order, maker, true/false)`, inheritance only |
| `Forms/DepositRequestModal.cs` | `List<DropItem>`, `catch (ArgumentException)` / `(SqlException)`, `: this("BDT")` |
| `Forms/WithdrawModal.cs` | anonymous `delegate` with local `decimal`, `catch (InsufficientAvailableFundsException)` |
| `Forms/TargetOrderModal.cs` | `decimal` multipliers `0.99m` / `1.01m`, `SegmentedSwitch` |
| `Forms/ReceiptModal.cs` | `StringBuilder.AppendLine`, `Clipboard.SetText`, `List<KeyValuePair<string, string>>`, `Controls["lines"]` lookup by name, `DateTime.ToString("dd MMM yyyy, HH:mm:ss")`, static factories |
| `Forms/AddCurrencyModal.cs` | `CultureInfo.GetCultures(CultureTypes.SpecificCultures)`, `RegionInfo` (`ISOCurrencySymbol`, `CurrencyEnglishName`, `CurrencySymbol`), `List.Sort(StringComparer.Ordinal)`, lazy static cache |
| `Forms/ConfirmModal.cs` | `public static bool Ask(...)` helper returning `ShowModal(...) == DialogResult.OK`, `IWin32Window` |
| **UserControls/** | |
| `UserControls/ViewBase.cs` | `UserControl`, `protected virtual void LoadData()`, `public virtual void OnRatesUpdated()`, `SuspendLayout` / `ResumeLayout`, `catch (SqlException)`, `Cursors.WaitCursor` |
| `UserControls/MarketplaceView.cs` | `ThemedGrid` (`DataGridView`), `List<MarketOrder>`, `Dictionary<int, AdvertiserStats>`, `as` cast of `RowTag`, `using` + `ShowModal`, ternary object creation, `CultureInfo.InvariantCulture` |
| `UserControls/WalletsView.cs` | nested `PaintedControl` with custom `event EventHandler`, `Dispose` before `Controls.Clear()`, `string.IndexOf(..., StringComparison.OrdinalIgnoreCase)`, `SetClip` / `ResetClip` |
| `UserControls/MyOrdersView.cs` | nested `abstract class CardBase` → `sealed` subclasses, closure-capture fix (`MarketOrder captured = order;`), `DataTable` iteration |
| `UserControls/AnalyticsView.cs` | `SortedDictionary`, `Array.Exists(arr, c => c == x)` (lambda predicate), `decimal.MinValue` / `MaxValue`, `DBNull.Value` checks, `Columns.Clear` |
| `UserControls/LedgerView.cs` | in-memory filtering over a `DataTable`, collection initializer for `List<DropItem>`, `??` |
| `UserControls/UserSettingsView.cs` | `catch (UnauthorizedAccessException)`, chained assignment `a.Text = b.Text = c.Text = string.Empty`, `"\r\n"` multi-line text |
| `UserControls/AdminDashboardView.cs` | arrays of `TextBlock`, `string[]`, `Color[]`, a reused `EventHandler` variable attached to several controls' `Click` |
| `UserControls/ApprovalsView.cs` | `(object)` cast inside a ternary (two different types), `ToString("00000")` |
| `UserControls/MarketConfigView.cs` | `ThemedSlider` `ValueChanged` vs `ValueCommitted` events, `_loading` re-entrancy guard |
| `UserControls/ModerationView.cs` | `params string[]` search helper, two grids with separate `ButtonClick` handlers |
| **All 31 `.Designer.cs` files** | 28 under `Forms/` and `UserControls/`, plus `Form1.Designer.cs`, `Properties/Resources.Designer.cs` and `Properties/Settings.Designer.cs`. The 28 contain the static designer preview: `System.Windows.Forms.Panel` / `Label` / `Button`, `System.Drawing.Color.FromArgb`, `Font`, `Point`, `Size`, `ContentAlignment`, `FlatStyle`, `AutoScaleDimensions` + `AutoScaleMode.Dpi`, `SuspendLayout` / `ResumeLayout`, and `Click += new System.EventHandler(this.btnX_Click)` for the named buttons. The `Properties` ones are Visual Studio-generated resource and settings accessors. |

---

# SECTION 4 — CSC 2210 (OOP2) Faculty Defense & Viva Cheat Sheet

## 4.0 Setup checklist (do this 10 minutes before the demo)

1. Reset the demo data: `sqlcmd -S "(localdb)\MSSQLLocalDB" -f 65001 -i setup.sql`. This gives you 2 pending deposits
   and fresh balances.
2. Make sure the laptop is online. If it is not, the app still works, but the pill says **OFFLINE CACHE**; say that
   this is the fallback working as designed.
3. Build in Visual Studio (**Ctrl+Shift+B**), then start with **F5**.
4. Keep `Models/User.cs`, `Data/MarketOrderRepository.cs` (`ExecuteTrade`) and `Data/DbHelper.cs`
   (`ExecuteInTransaction`) open in tabs, so you can point at code instantly.

## 4.1 Five-minute live demo script

| Time | Click / action | What to say / point out |
|---|---|---|
| **0:00** | Press **F5**. The **SplashForm** appears. | "The splash runs two background tasks with `async`/`Task.Run`: it downloads live rates from open.er-api.com through `LiveApiRateService` and tests the database. The coin is drawn in `OnPaint` with GDI+ and animated by a 16 ms `Timer`. The status line confirms 'Live rates loaded · 1 USD = 124.82 BDT'." |
| **0:20** | **LoginForm** appears. Point at the left rate tiles and the green **LIVE** pill. | "These tiles listen to the `LiveRateStore.RatesUpdated` event, the observer pattern." Type `rafiq` / `1234`, then **Sign in**. "The password is SHA-256 hashed and compared in constant time; the SQL uses parameters, so it is injection-safe." |
| **0:40** | **TraderShellForm** opens on the Marketplace. | "Login called `user.CreateDashboard()`. `Trader` overrides it to open this window, and `Admin` overrides it to open the admin console: **polymorphism**. Top: the live ticker priced in my currency; left: my portfolio; bottom: the database status." |
| **0:55** | Sidebar → **Settings** → "Price everything in" → choose **USD** → **Use this currency**. | "`BaseCurrency` lives in `Users.BaseCurrency` and is changed only through `User.UpdatePreferences`, a `private set` property: encapsulation." Watch the ticker and portfolio switch to USD. Then switch back to **BDT**. |
| **1:20** | **Marketplace**, **Buy** tab, chip **USD**. Point at the row "Mehedi Hasan 125.01 BDT +0.15%". | "The order book is filtered by `QuoteCurrency = my BaseCurrency`, cheapest first. The '+0.15%' is the deviation from the live API benchmark; the band line shows the allowed ±5%: 118.58 – 131.06." |
| **1:35** | Click **Buy USD** on Mehedi's row, type **100**, look at the calculation and the gold note, then **Confirm purchase**. | "`BuyFromSellerModal` inherits `TakeOrderModalBase`. Confirm runs `MarketOrderRepository.ExecuteTrade` in **one `SqlTransaction`**: self-trade check, price-band re-check, then my 12,501 BDT is **held by EdgeTrade** (moved from Available to escrow) and Mehedi's USD stays held too. **No money changes hands yet.** The trade is saved with status *AwaitingSeller*." |
| **2:00** | The **ReceiptModal** appears, marked **P2P TRADE ON HOLD**. Point at *Status: Awaiting seller* and *Held from you*, then **Done**. Open **My orders › Trades** to show the gold "Held by EdgeTrade" card. | "The receipt is built by a static factory, `ReceiptModal.ForTrade`, and changes its lines with the trade status." |
| **2:20** | **Wallets** → **Deposit** → Amount **20000**, channel bKash, reference `BKS-DEMO1` → **Submit request**. | "The deposit is *Pending*. The balance is not credited until an admin approves it." Point at **Locked in escrow**: the held 12,501 BDT is in there. |
| **2:35** | **Sign out**. Log in as `mehedi` / `1234`. A warning toast says a buyer opened a trade; the **My orders** badge is coral. Open **My orders › Trades** → **Confirm payment received** → confirm. | "Only the seller can confirm, and only once: `ConfirmPaymentReceived` checks `SellerUserId` and the status inside a transaction and moves the trade to *AwaitingAdmin*. Still no money has moved." |
| **3:00** | **Sign out**. Log in as `admin` / `1234`. | "Same login, a different subclass, a different dashboard. The Approvals badge counts deposits plus trades ready for release." |
| **3:10** | **Approvals** → in **P2P trades held by EdgeTrade**, **Approve** on T-00008 → confirm. Then **Approve** rafiq's deposit. | "Only now does money move: `ApproveTradeCore` consumes both held amounts, pays rafiq 100 USD and Mehedi 12,438.50 BDT, and puts the 62.51 BDT fee in the treasury, all in one transaction. A trade still awaiting the seller has no Approve button, only Reject (which refunds everyone)." |
| **3:35** | **Dashboard**: point at **Earned platform fees** and the **Live system audit feed** (opened, confirmed, approved lines). | "The fee from this trade is here, and every step of the trade is in the audit feed." *(Optional: Market config slider, or Moderation → Freeze.)* |
| **3:50** | Sign out → log in as `rafiq` → **My orders › Trades** (now *Completed*) → **Analytics**. | "The chart is 30 days of `CurrencyRateHistory` plus today's live rate, priced in my currency. The cross-rate matrix uses one formula: TargetRateToBdt ÷ BaseRateToBdt." |
| **4:20** | **Ledger** → **Receipt** on the trade row. | "Trades, deposits and withdrawals are merged with `UNION ALL`; the trade now shows *Settled*. That is the complete flow." **Done.** |

## 4.2 Fifteen likely viva questions, with model answers

**1. Where is encapsulation in your project?**

In every model.
* `User` has `private readonly int _userId` and `FullName`, `Email`, `Status`, `BaseCurrency` as
  `{ get; private set; }`. Outside code can read them but can change them only through methods such as
  `UpdatePreferences()` and `ChangeStatus()`; `ChangeStatus` rejects invalid statuses.
* `CurrencyWallet` exposes `AvailableBalance` read-only. Money moves only through `Credit`, `Debit`, `LockEscrow`,
  `ReleaseEscrow` and `ConsumeEscrow`, and each one checks the rules.

**2. Explain your inheritance hierarchies.**

* `User` (abstract) → `Trader`, `Admin`.
* `MarketOrder` (abstract) → `SellOfferOrder`, `BuyBidOrder`.
* UI: `ShellFormBase` → `TraderShellForm` / `AdminShellForm`; `ModalBase` → 9 direct subclasses (10 concrete dialogs); `TakeOrderModalBase` →
  `BuyFromSellerModal` / `SellToBuyerModal`; `ViewBase` → 10 pages; `PaintedControl` → every custom control;
  `ThemedGrid` → `DataGridView`.

Constructors chain with `: base(...)`. For example, `Trader(...) : base(userId, fullName, ...)` lets `User` set the
shared fields once.

**3. Where is polymorphism, and why does it matter?**

* `User.CreateDashboard()` is `abstract`: `Trader` returns `TraderShellForm`, `Admin` returns `AdminShellForm`.
  `LoginForm` calls `user.CreateDashboard().ShowDialog()` without any `if (role == ...)`. Adding a third role would
  not change `LoginForm`.
* `MarketOrder.CalculateEscrowAmount()` and `EscrowCurrency`: a sell ad locks the quantity in the base currency, a buy
  ad locks quantity × rate in the quote currency. `CreateOrder` calls `draft.CalculateEscrowAmount(qty)` without
  knowing which kind it has.
* `ViewBase.LoadData()` is overridden by each page.

**4. What is the difference between an abstract class and an interface here?**

* `IExchangeRateProvider` is an **interface**: a pure contract (`FetchLatestRatesInBdtAsync`, `IsLiveApiConnected`,
  `LastUpdated`) with no shared code. `LiveApiRateService` and `OfflineMockRateService` implement it and are swapped
  through `LiveRateStore.UseProvider(...)`.
* `User` and `MarketOrder` are **abstract classes**: they *share* fields, constructors and logic (`ValidateFillQuantity`,
  `IsActive`) and leave only some members abstract.

Rule of thumb: an interface describes *what it can do*; an abstract class describes *what it is, plus shared code*.

**5. Why did you write custom exceptions instead of using `Exception`?**

* They carry meaning and data. `PriceBandViolationException` holds `OfferedRate`, `BenchmarkRate`, `MaxBandPct`
  and the calculated `LowerBound`/`UpperBound`, and its message states the exact allowed range.
  `InsufficientAvailableFundsException` has `RequiredAmount`, `AvailableAmount` and `Shortfall`.
* The UI can `catch` each type separately: `PostAdModal` focuses the price box for a band violation and suggests a
  deposit for insufficient funds.
* They also cross layers cleanly: thrown inside a `SqlTransaction`, they cause a rollback, then reach the form.

**6. `readonly` versus `{ get; private set; }`: when do you use which?**

* `readonly` means "never changes after construction, not even inside the class". It is used for identity:
  `_userId`, `_orderId`, `_offeredRate`, `_currencyCode`.
* `private set` means "changes over time, but only through the class's own methods". It is used for state:
  `Status`, `BaseCurrency`, `RemainingQuantity`, `AvailableBalance`.

The compiler enforces `readonly`; the access modifier enforces `private set`.

**7. What does `SqlTransaction` protect, and how?**

* Each step of a trade touches several rows. Opening it holds the buyer's payment in escrow, reserves the seller's
  escrow, updates the order and inserts the trade. The admin's approval consumes both held amounts, credits both
  traders, updates the fee total and the trade status, and writes an audit line.
* `DbHelper.ExecuteInTransaction` runs them on one connection and transaction: `Commit()` if everything succeeds,
  `Rollback()` plus `throw;` if anything fails. It is all or nothing, so money is never half-moved.
* `LoadOrderForUpdate` uses `WITH (UPDLOCK, ROWLOCK)` so two people cannot fill the same order simultaneously, and
  `LoadTradeForUpdate` does the same for a trade, so two admins cannot approve (or approve and reject) it at once.
* The same pattern protects ad posting (escrow lock), cancellation (escrow release), registration (user + 60
  wallets), deposit approval, seller confirmation, and trade approval or rejection.

**8. How do you store passwords, and how do you prevent SQL injection?**

* **Passwords:** never stored as text. `PasswordHasher.Hash` computes SHA-256 (`SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(...))`)
  and stores 64 lowercase hex characters. `Verify` re-hashes the typed password and compares in constant time.
* **SQL injection:** every query uses parameters such as `WHERE Username = @Username` with
  `new SqlParameter("@Username", value)`, so user input is never concatenated into SQL text. Decimal parameters
  also set precision and scale explicitly.
* *Honest limitation:* unsalted SHA-256 is fine for a course project; production would use PBKDF2 or bcrypt with a
  salt.

**9. Why `async`/`await`? Show me one.**

In `LoginForm.SignIn`: `user = await Task.Run(() => _users.Login(username, password));`.
* The database call runs on a background thread while the UI thread keeps the window responsive (button shows
  "Signing in…").
* After `await`, execution continues on the UI thread, so the code can update controls safely.
* The live API download is the same: `await Http.GetAsync(...)`, with a 6-second timeout.

**10. Walk me through the `BaseCurrency` cross-rate math.**

* All rates are stored as BDT per 1 unit. The price of 1 TARGET in BASE is `TargetRateToBdt / BaseRateToBdt`
  (`CurrencyConverter.CrossRate`).
* Example: for nusrat (base EUR), 1 USD = 124.823133 / 135.070675 = **0.924132 EUR**.
* The marketplace filters `MarketOrders.QuoteCurrency = Session.CurrentUser.BaseCurrency`, and the benchmark and band
  are computed the same way (`GetBenchmarkRate`).
* Because there is one reference currency, we store 60 rates instead of 60 × 59 pairs.

**11. How is the ±5% price band enforced?**

* `DeviationPercent = (offered − benchmark) / benchmark × 100`.
* `ValidatePriceBand` throws `PriceBandViolationException` if `Math.Abs(deviation) > MaxBandPct` (read from
  `PlatformSettings`, adjustable by the admin).
* It runs **twice on the server**: when posting (`CreateOrder`) and again when trading (`ExecuteTrade`), because the
  live rate may have moved since the ad was posted.
* The UI also previews it live in `PostAdModal`, but the server check is the real one.

**12. How does escrow work for a sell ad versus a buy ad?**

* **Posting:**
  * a sell ad of 450 USD locks 450 USD (`EscrowCurrency = BaseCurrency`);
  * a buy ad of 300 USD at 124.07 locks 37,221 BDT (`EscrowCurrency = QuoteCurrency`).

  `WalletRepository.LockEscrow` moves the money from Available to EscrowLocked with a guarded `UPDATE … WHERE
  AvailableBalance >= @Amount`.
* **Trading:** the escrow is *consumed* and paid to the counterparty.
* **Cancelling:** `ReleaseEscrow` returns it to Available.

You can never spend escrowed money, and withdrawals only use Available.

**13. How does the app get live rates, and what if there is no internet?**

* `LiveApiRateService` uses `HttpClient` to GET `https://open.er-api.com/v6/latest/USD` over TLS 1.2, parses it
  with `JavaScriptSerializer`, converts "per USD" into "BDT per unit", and saves the result to
  `Currencies.LastApiRateToBdt` plus a daily history row, in a transaction.
* `LiveRateStore` caches it app-wide and raises `RatesUpdated` every 30 seconds.
* On any failure, the `catch` returns `OfflineMockRateService` (last saved database rates, or built-in defaults), and
  the UI shows **OFFLINE CACHE**. The app never crashes because the network is down.

**14. Why `DECIMAL`/`decimal` instead of `FLOAT`/`double`?**

* Binary floating point cannot represent 0.1 exactly, so money would drift and balance checks would fail randomly.
* `decimal` is exact base-10. We use `DECIMAL(18,4)` for amounts and `(18,6)` for rates, with `m` literals in C#
  (`0.5m`), and parameters with matching precision and scale.
* Rounding uses `MidpointRounding.AwayFromZero`, because .NET's default banker's rounding would round 2.5 to 2.

**15. How does the UI call the backend, given that the designer does not show it?**

* The real UI is built in code. Each button is created with `Ui.Button(text, variant, icon, btnX_Click)`, which does
  `button.Click += btnX_Click`.
* The handler (e.g. `btnSignIn_Click` → `SignIn()`) validates input and calls a repository method (e.g.
  `UserRepository.Login`), which runs parameterised SQL through `DbHelper`.
* The `.Designer.cs` files hold a static preview whose named buttons are wired to the *same* handlers, so
  double-clicking a button in the designer opens its code.
* At runtime `DesignerPreview.Begin(this)` deletes the preview and the real controls take over.

**16. Why does a P2P trade wait for the seller and an admin? How is the money kept safe meanwhile?**

* In real P2P trading the buyer pays first and the seller must check the money actually arrived. So EdgeTrade never
  releases a trade on the buyer's click alone. Taking an ad (`ExecuteTrade`) only **holds** both sides' funds in
  escrow, with `Status = 'AwaitingSeller'`. The seller confirms receipt (`ConfirmPaymentReceived` → `AwaitingAdmin`),
  and **only an admin** can release it (`AdminRepository.ApproveTrade` → `Completed`).
* While it waits, the money cannot be spent or withdrawn: it sits in `Wallets.EscrowLockedBalance`, and withdrawals and
  new ads only use `AvailableBalance`.
* Every rule is checked **on the server, inside a transaction, with a row lock**: only the trade's seller can confirm,
  only once; the admin cannot approve before the seller confirms; nobody can approve or reject twice.
* If something is wrong, the admin rejects it (`RejectTrade`): the taker is refunded and the maker's part goes back on
  the ad, or back to Available if the ad was cancelled meanwhile. The `OrderEscrowUsed` column makes the reversal exact.
* `TradeStatus` (a static class of constants plus `IsPending` and `Label`) keeps the four status strings in one place,
  and the database `CHECK` constraint rejects any other value.

## 4.3 One-line answers for quick-fire questions

| Question | Answer |
|---|---|
| Which design patterns did you use? | Repository (`Data/`), Factory method (`User.Create`, `MarketOrder.Create`, `ReceiptModal.ForTrade`), Observer (`RatesUpdated`), Template method (`ViewBase.LoadData`), Strategy via interface (`IExchangeRateProvider`), Singleton-style static state (`Session`, `LiveRateStore`). |
| Why `static` for `Session`? | One signed-in user per running app; every class can read it without passing it around. |
| What stops self-trading? | `ExecuteTrade` throws `SelfTradeException` if the maker is the taker, **and** the database has `CHECK (BuyerUserId <> SellerUserId)`. |
| Who pays the fee? | The seller, in the quote currency. It is deducted from the seller's proceeds and added, converted to BDT, to `PlatformSettings.TotalEarnedFeesBdt`. |
| What happens to a frozen user's ads? | They vanish from the order book (`u.Status = 'Active'` filter), the user cannot log in (`LoginForm` checks `IsActive`), and `RequireActiveUser` blocks trading even through old screens. |
| Why is there `.Designer.cs` code if the UI is built in code? | Only so the Visual Studio designer shows a preview. `DesignerPreview.Begin` removes it at runtime. |
| How do you avoid freezing the UI? | `async`/`await` + `Task.Run` for database and HTTP work; a `Timer` instead of loops; `BeginInvoke` to update controls from background events. |
| Where is DPI handling? | `DpiAwareness.Enable()` first in `Main`; every size goes through `Theme.S()`; native text boxes get pixel-sized fonts through `Theme.Native()`. |

---

# SECTION 5 — Button-by-Button Backend Trace (every click, end to end)

This section answers one question for **every clickable thing in EdgeTrade**: *when I click this, exactly which code
runs, which SQL is sent, which tables change, and what do I see afterwards?*

Each entry uses the same layout:

* **Where:** the screen and the button's position.
* **Wiring:** how the click reaches C# code (file and line).
* **Steps:** the methods called, in order.
* **SQL:** every statement sent to `EdgeTradeDB`, in order. **R** = read, **W** = write.
* **Transaction:** whether the statements run inside one `SqlTransaction` (all-or-nothing).
* **Errors:** every message the user can see, and which code produces it.
* **After:** what the screen does when it succeeds.

Controls marked **UI only** never touch the database or the internet.

## 5.0 Shared machinery (read once, referenced everywhere)

### [CLICK] How a click becomes a C# method call

1. Windows sends a mouse message to the control under the cursor.
2. WinForms turns it into a call to the control's `OnClick` / `OnMouseDown` / `OnMouseClick` method.
3. That method raises a C# **event**, and the event calls every method attached to it with `+=`.

EdgeTrade has six kinds of clickable things:

| Kind | Control | How the click reaches your code |
|---|---|---|
| Normal button | `FlatButton` (`Controls/FlatButton.cs`) | `OnClick` → (ignored if `!Enabled`) → `base.OnClick(e)` raises **`Click`** → the handler passed to `Ui.Button(text, variant, icon, handler)`, which did `button.Click += handler` |
| Button inside a grid row | `GridButton` drawn by `ThemedGrid` (`Controls/ThemedGrid.cs`) | `OnMouseClick` → `HitTest(x, y)` finds the row and cell → `HitButton` checks the click is inside a drawn button → raises **`ButtonClick`** with `GridButtonEventArgs(rowIndex, Command, Rows[row].Tag)`. `Command` is a string such as `"trade"` or `"approve"`; `RowTag` is the object stored when the row was added (a `MarketOrder`, `DataRow` or currency code). |
| Button painted on a card | `WalletCard`, `OrderCard`, `WatcherCard` | `OnMouseClick` → checks whether the click point is inside the remembered button rectangle (`_depositRect`, `ActionRect`) → raises a custom event (`DepositClicked`, `WithdrawClicked`, `ActionClicked`) |
| Clickable text inside a text box | `ThemedTextBox` suffix ("Show", "Max", "Use API rate") | `OnMouseDown` → if the click is inside `_suffixRect`, raise **`SuffixClick`** |
| Switches, chips, toggles, sliders | `SegmentedSwitch`, `ChipStrip`, `ToggleSwitch`, `ThemedSlider` | `OnMouseDown` / `OnClick` changes the value → raises `SelectedIndexChanged` / `SelectedChanged` / `CheckedChanged`. The slider raises `ValueChanged` while dragging and **`ValueCommitted` on mouse-up**. |
| Dropdown | `ThemedDropDown` | `OnClick` → `ShowPopup()` opens a `ToolStripDropDown` with a search box and a list. Choosing an item calls `Select(item, true)`, which raises **`SelectionChanged`**. |

Pressing **Enter** clicks the dialog's `AcceptButton`, and **Esc** cancels any dialog (`ModalBase.OnKeyDown`).

### [MODAL] How every dialog opens and returns

Every dialog is opened the same way, with `using (X modal = new X(...)) { if (modal.ShowModal(FindForm()) == DialogResult.OK) { ... } }`:

1. `ModalBase.ShowModal(owner)` creates a borderless black `Form` with `Opacity = 0.55`, sized over the owner window
   (the dimmed backdrop), and shows it.
2. It calls `ShowDialog(backdrop)`. The calling code **stops on this line** until the dialog closes.
3. Inside the dialog, a successful action sets `DialogResult = DialogResult.OK; Close();`.
   **Cancel**, the **✕** button and **Esc** set `DialogResult.Cancel`.
4. The backdrop closes and the owner window is re-activated.
5. Back in the caller, `== DialogResult.OK` decides whether to show a success toast and refresh.
   The `using` block then disposes the dialog.

### [TXN] How a transaction runs

`DbHelper.ExecuteInTransaction` (or `RunInTransaction`) does this:

1. Opens a `SqlConnection` (taken from the connection pool).
2. `BeginTransaction(IsolationLevel.ReadCommitted)`.
3. Runs the repository's code. Every command receives the same `conn` and `tx`.
4. **`Commit()`** if no exception happened.
5. Otherwise **`Rollback()`** and re-throw the *original* exception up to the form, whose `catch` shows the message.

**Nothing is half-saved.** The audit-log line written inside the transaction is rolled back too.

### [REFRESH] What "refresh everything" means

Most successful actions end with `NotifyDataChanged()` (`UserControls/ViewBase.cs`), which calls
`ShellFormBase.RefreshAllViews()`:

1. Every page that has been opened so far is marked **stale** (`MarkStale()`). It reloads the next time you open it.
2. The **visible** page reloads immediately: `Activate()` → `SafeReload()` → that page's `LoadData()` (queries in
   the table below).
3. `RefreshChrome()` updates the sidebar and status bar:
   * `DbHelper.TestConnection` opens a connection, which sets "● Connected to EdgeTradeDB" or "Database offline";
   * `RefreshPortfolio` runs `WalletRepository.GetWallets` — **R** `SELECT … FROM dbo.Wallets w INNER JOIN dbo.Users u … WHERE w.UserId = @UserId`,
     then values every wallet at the live rate and divides by your pricing currency's rate (the gold "Est.
     portfolio" figure);
   * **trader** nav badge: **R** `SELECT (SELECT COUNT(*) FROM dbo.MarketOrders WHERE CreatorUserId = @U AND Status IN ('Open','PartiallyFilled')) + (SELECT COUNT(*) FROM dbo.TargetWatchers WHERE UserId = @U AND Status = 'Watching')`
     plus **R** `SELECT COUNT(*) FROM dbo.Trades WHERE SellerUserId = @U AND Status = 'AwaitingSeller'` gives the
     number on **My orders**. It is coral when trades are waiting for *your* payment confirmation, and a warning toast
     appears whenever that count goes up ("A buyer opened a trade on your ad…");
   * **admin** nav badge: **R** `SELECT (SELECT COUNT(*) FROM dbo.DepositRequests WHERE Status = 'Pending') + (SELECT COUNT(*) FROM dbo.Trades WHERE Status = 'AwaitingAdmin')`
     gives the coral number on **Approvals**.

If the page's query throws a `SqlException`, `SafeReload` catches it and shows the error toast "Could not load data: …"
instead of crashing.

### [LOAD] What each page reads when it (re)loads

| Page | `LoadData()` runs | SQL (all **R**, no transaction) |
|---|---|---|
| Marketplace | `AdminRepository.GetPlatformSettings`, then `ReloadBook` | `SELECT … FROM dbo.PlatformSettings WHERE SettingId = 1`; `GetAdvertiserStats`: `SELECT u.UserId, u.FullName, u.Username, (SELECT COUNT(*) FROM dbo.Trades …) AS TradeCount, (SELECT COUNT(*) FROM dbo.MarketOrders …) AS AdCount, (… Status <> 'Cancelled') AS KeptCount FROM dbo.Users u`; order book: `SELECT o.…, u.Username FROM dbo.MarketOrders o INNER JOIN dbo.Users u … WHERE o.OrderSide = @Side AND o.QuoteCurrency = @Quote AND o.Status IN ('Open','PartiallyFilled') AND o.RemainingQuantity > 0 AND u.Status = 'Active' AND (@Base IS NULL OR o.BaseCurrency = @Base) ORDER BY o.OfferedRate ASC/DESC, o.CreatedAt ASC` |
| Wallets | `GetWallets`, `GetWalletRequests` | the wallets query above; `SELECT 'D-'+… FROM dbo.DepositRequests WHERE UserId = @UserId UNION ALL SELECT 'W-'+… FROM dbo.Withdrawals WHERE UserId = @UserId ORDER BY CreatedAt DESC` |
| My orders | `GetOrdersByUser(userId, true)`, `GetTargetWatchers` | `SELECT o.… FROM dbo.MarketOrders o INNER JOIN dbo.Users u … WHERE o.CreatorUserId = @UserId ORDER BY o.CreatedAt DESC`; `SELECT t.…, CAST(b.LastApiRateToBdt / q.LastApiRateToBdt AS DECIMAL(18,6)) AS CurrentRate FROM dbo.TargetWatchers t JOIN dbo.Currencies b … JOIN dbo.Currencies q … WHERE t.UserId = @UserId` |
| Analytics | `GetRateHistoryToBdt(31)`, `GetBestPrices(pricing)` | `SELECT CurrencyCode, RateDate, RateToBdt FROM dbo.CurrencyRateHistory WHERE RateDate >= DATEADD(DAY, -@Days, CAST(GETDATE() AS DATE))`; `SELECT o.BaseCurrency, MIN(CASE WHEN o.OrderSide = 'SellOffer' …) AS BestAsk, MAX(CASE WHEN o.OrderSide = 'BuyBid' …) AS BestBid … GROUP BY o.BaseCurrency` |
| Ledger | `TradeRepository.GetLedger` | Trades (`'T-'`) `UNION ALL` DepositRequests (`'D-'`) `UNION ALL` Withdrawals (`'W-'`) for the user, `ORDER BY At DESC` |
| Settings | (nothing from SQL) | fills the boxes from `Session.CurrentUser` in memory |
| Admin dashboard | `GetDashboardStats`, `GetAllUsers`, `GetPlatformSettings`, `GetTopCorridors(6)`, `AuditRepository.GetRecent(40)` | one `SELECT` with 10 scalar sub-queries (traders, active, suspended, open orders, trades, trades today, pending deposits, volume BDT, escrow BDT, fees); users with portfolio, open ads and trade count; settings; `SELECT TOP (@Top) … GROUP BY t.BaseCurrency, t.QuoteCurrency ORDER BY VolumeBdt DESC`; `SELECT TOP (@Top) … FROM dbo.AuditLogs ORDER BY CreatedAt DESC, LogId DESC` |
| Approvals | `GetPendingDepositRequests` or `GetDepositRequests(null)` | `SELECT d.…, u.Username, u.FullName, a.Username AS ReviewedBy FROM dbo.DepositRequests d INNER JOIN dbo.Users u … LEFT JOIN dbo.Users a … WHERE (@Status IS NULL OR d.Status = @Status) ORDER BY d.RequestedAt ASC` |
| Market config | `GetPlatformSettings`, `GetAllCurrencies` | settings; `SELECT CurrencyCode, CurrencyName, Symbol, LastApiRateToBdt, IsActive, UpdatedAt FROM dbo.Currencies ORDER BY CurrencyCode` |
| Moderation | `GetAllUsers`, `GetAllActiveOrders` | users with sub-queries; `SELECT o.…, CAST(b.LastApiRateToBdt / q.LastApiRateToBdt AS DECIMAL(18,6)) AS BenchmarkRate … WHERE o.Status IN ('Open','PartiallyFilled')` |

### [RATES] What a live-rate refresh does (used by the Refresh button, the 30-second timer, PostAd and trades)

`LiveRateStore.RefreshAsync()`:

1. If a download is already running, return that same task. Two simultaneous clicks produce **one** HTTP call.
2. `LiveApiRateService.FetchLatestRatesInBdtAsync()`:
   * **HTTP** `GET https://open.er-api.com/v6/latest/USD` (TLS 1.2, 6-second timeout);
   * parse the JSON with `JavaScriptSerializer` and check `"result": "success"`;
   * **R** `SELECT CurrencyCode, LastApiRateToBdt FROM dbo.Currencies WHERE IsActive = 1`;
   * convert "units per USD" into "BDT per unit" for every active currency;
   * **Transaction** `PersistRates`, for each currency:
     * **W** `UPDATE dbo.Currencies SET LastApiRateToBdt = @Rate, UpdatedAt = GETDATE() WHERE CurrencyCode = @Code`;
     * **W** `UPDATE dbo.CurrencyRateHistory SET RateToBdt = @Rate … WHERE CurrencyCode = @Code AND RateDate = today; IF @@ROWCOUNT = 0 INSERT INTO dbo.CurrencyRateHistory …`.

     A failed database write is ignored: the live rates still work for this session.
   * **If anything fails** (no internet, timeout, bad JSON): `OfflineMockRateService` **R** `SELECT CurrencyCode, LastApiRateToBdt, UpdatedAt FROM dbo.Currencies WHERE IsActive = 1`.
     If the database is also down, it uses 5 built-in rates. `IsLiveApiConnected = false`.
3. Store the dictionary under `lock`, then raise **`LiveRateStore.RatesUpdated`**.
4. Every open window's `Rates_Updated` handler calls `BeginInvoke(...)` to get back onto the UI thread, then:
   * redraws the ribbon: pill **LIVE API** (mint) or **OFFLINE CACHE** (amber), ticker, "Updated HH:mm:ss";
   * recomputes the portfolio;
   * calls `OnRatesUpdated()` on every cached page, which recolours the vs. API %, re-centres the band, and redraws
     KPIs, the chart and the matrix.

`RefreshIfStaleAsync(30 s)` is the same, but does nothing if the rates are live and younger than 30 seconds.

---

## 5.1 Splash screen (`Forms/SplashForm.cs`)

The splash has **no buttons**. It runs by itself:

* `OnShown`:
  * `_ratesTask = LiveRateStore.RefreshAsync()` (see [RATES]);
  * `_dbTask = Task.Run(...)`, which runs `CurrencyCatalog.Reload()` (**R** `SELECT CurrencyCode, CurrencyName, Symbol, IsActive FROM dbo.Currencies ORDER BY CurrencyCode`)
    and then `DbHelper.TestConnection` (opens and closes a connection).
* `Animation_Tick` runs every 16 ms. It turns the coin, moves the progress bar, sets the status text, and **closes the
  splash** (`DialogResult = OK; Close();`) once both tasks are done and at least 2.4 s have passed, or after 14 s.
* Control then returns to `Program.Main`, which runs `Application.Run(new LoginForm())`.

## 5.2 Login screen (`Forms/LoginForm.cs`)

#### Sign in (also the **Enter** key)

* **Wiring:** `_signIn = Ui.Button("Sign in", ButtonVariant.Primary, null, btnSignIn_Click)` + `AcceptButton = _signIn`
  → `btnSignIn_Click` (line 431) → `SignIn()` (line 280).
* **Steps:**
  1. `ShowError(null)` hides the old error.
  2. `Validator.IsRequired(username)` and a non-empty password check. If either fails: **"Enter your username and
     password."**, and stop.
  3. The button is disabled and its text set to "Signing in…".
  4. `await Task.Run(() => _users.Login(username, password))` runs on a background thread.
  5. `UserRepository.Login`:
     * **R** `SELECT UserId, FullName, Username, Email, Phone, Role, Status, BaseCurrency, CreatedAt, PasswordHash FROM dbo.Users WHERE Username = @Username;`
     * `PasswordHasher.Verify(typed, PasswordHash)` (SHA-256 and constant-time compare, in C#, no SQL);
     * `UserRepository.MapUser(row)` → `User.Create(role, …)` → `new Trader(...)` or `new Admin(...)`.
  6. The button is re-enabled (in `finally`).
  7. If the result is `null`: **"Invalid username or password."**; the password is selected and focused.
  8. If `!user.IsActive`: **"This account has been frozen by an administrator. Contact support."** (Suspended) or
     **"Your account is pending. Contact an administrator."**
  9. `Session.Start(user)` stores the user in the static `Session.CurrentUser` and sets `LoginTime = DateTime.Now`.
  10. `Hide()` hides the login window.
  11. `using (Form dashboard = user.CreateDashboard()) { result = dashboard.ShowDialog(); }`. This is the
      **polymorphic** call: `Trader` builds `TraderShellForm`, `Admin` builds `AdminShellForm`. The login code
      **waits here** for the whole session.
  12. When the dashboard closes, `Session.Logout()` runs.
  13. If `result == LoginForm.LogoutResult` (`DialogResult.Retry`, set by **Sign out**): the password is cleared, the
      rate tiles redrawn, and the login window shown again. Otherwise (window closed with ✕) `Close()` ends
      `Application.Run` and the program exits.
* **SQL:** 1 read. **Transaction:** none (read only).
* **Errors:** a `SqlException` shows **"Cannot reach the database. Make sure LocalDB is running and setup.sql has
  been run. (…)"**

#### "Show" / "Hide" in the password box (**UI only**)

* `_password.SuffixClick += delegate { … }` (line 144). It flips `UseSystemPasswordChar` (dots on or off) and
  changes the text to "Hide" or "Show".

#### Create an account

* **Wiring:** `Ui.Button("Create an account", ButtonVariant.Link, null, lnkCreateAccount_Click)` → line 436 →
  `OpenRegister()` (line 265).
* **Steps:** `ShowError(null)` → `new RegisterForm()` → [MODAL]. If it returns `OK`:
  * the username box is filled with `register.RegisteredUsername`;
  * the password box is cleared and focused;
  * a green toast: **"Account created — sign in as @name."**
* All database work happens inside RegisterForm (5.4).

#### Automatic (no click)

* `OnLoad` subscribes to `LiveRateStore.RatesUpdated` and calls `LoadYesterday()`:
  **R** `SELECT CurrencyCode, RateDate, RateToBdt FROM dbo.CurrencyRateHistory WHERE RateDate >= DATEADD(DAY, -2, …)`.
  The tiles show today's change against yesterday.
* Every rate refresh redraws the 8 tiles and the LIVE / OFFLINE pill.

## 5.3 Main window frame (`Forms/ShellFormBase.cs`, `TraderShellForm.cs`, `AdminShellForm.cs`)

#### Refresh (top-right of the ribbon)

* **Wiring:** `_refresh = Ui.Button("Refresh", ButtonVariant.Secondary, Theme.Glyph.Refresh, Refresh_Click)`
  → `Refresh_Click` (line 508) → `RefreshRates()` → `RefreshNow(true)` (line 355).
* **Steps:**
  1. If a refresh is already running (`_refreshing`), stop. Otherwise disable the button.
  2. `await LiveRateStore.RefreshAsync()` (see [RATES]).
  3. `RenderRibbon()`.
  4. `await OnPeriodicRefreshAsync()`, a **virtual** method:
     * the base version calls `RefreshChrome()` (the database-status line, portfolio and badges; see [REFRESH]);
     * the **trader** override (`TraderShellForm.OnPeriodicRefreshAsync`) also checks price alerts:
       `await Task.Run(() => _orders.CheckTargetWatchers(userId, LiveRateStore.Rates))`:
       * **R** `SELECT WatcherId, BaseCurrency, QuoteCurrency, Direction, TargetRate, Amount FROM dbo.TargetWatchers WHERE UserId = @UserId AND Status = 'Watching'`;
       * for each one, C# computes the live cross rate. If it is at or below a BuyBelow target, or at or above a
         SellAbove target: **W** `UPDATE dbo.TargetWatchers SET Status = 'Triggered' WHERE WatcherId = @WatcherId AND Status = 'Watching'`;
       * for each triggered watcher: an amber toast **"Target reached: 1 USD = … BDT (at or below …). Time to buy
         500.00 USD."** and **W** `INSERT INTO dbo.AuditLogs …` (stand-alone `AuditRepository.Log`);
       * if any triggered: a system sound plays and `RefreshAllViews()` runs.
  5. In `finally`, the button is re-enabled.
* **Errors:** any exception switches the pill to OFFLINE CACHE and shows the toast **"Rate refresh failed: …"**.

#### The 30-second timer (no click)

* `_refreshTimer.Interval = 30000; _refreshTimer.Tick += delegate { RefreshNow(true); };`, started in `OnLoad`.
* It does **exactly the same as the Refresh button**, every 30 seconds. It is stopped in `OnFormClosed`.

#### Sign out

* **Wiring:** `Ui.Button("Sign out", ButtonVariant.Danger, Theme.Glyph.SignOut, SignOut_Click)` → line 520 →
  `SignOut()`, which does `DialogResult = LoginForm.LogoutResult; Close();`.
* **Steps:** the shell's `ShowDialog()` inside `LoginForm.SignIn` returns `Retry`:
  * `OnFormClosed` stops the timer and unsubscribes from `RatesUpdated`;
  * `Session.Logout()`;
  * the login window reappears.
* **SQL:** none.

#### Sidebar menu buttons

| Trader menu | Admin menu |
|---|---|
| Marketplace, Wallets, My orders, Analytics, Ledger, Settings | Dashboard, Approvals, Market config, Moderation |

* **Wiring:** `AddNav(key, glyph, text, factory)` → `button.Click += delegate { Navigate(key); };` (line 238).
* **`Navigate(key)`:**
  * the first time, it calls the factory lambda (e.g. `() => new MarketplaceView()`), sets `view.Shell = this`,
    docks the page, and adds it to `_content`;
  * every time, it hides the other pages (`Visible = false`), shows this one, highlights its nav button, sets the
    window title, and calls `view.Activate()`. That runs `LoadData()` **only if** the page is stale (see [LOAD]).
* **SQL:** whatever that page's `LoadData` reads, the first time or after a change; otherwise none.

#### Pending deposits KPI card (admin dashboard)

* `kpi.Click += go` (and the same handler on every child control of the card), where
  `go = delegate { Shell.Navigate("approvals"); }`. It jumps to the Approvals page; **UI only**.

## 5.4 Register dialog (`Forms/RegisterForm.cs`, opened from Login)

#### Create account (also the **Enter** key)

* **Wiring:** `AddFooterButton("Create account", ButtonVariant.Primary, btnCreateAccount_Click)` → line 147 →
  `Submit()` (line 114).
* **Steps.** It checks each field in turn and stops at the first error, focusing that box:
  1. `Validator.IsValidFullName` → **"Enter your full name."**
  2. `IsValidUsername` (regex `^[A-Za-z0-9_.]{3,30}$`) → **"Username must be 3–30 letters, digits, '_' or '.'."**
  3. `IsValidEmail` → **"Enter a valid email address."**
  4. `IsValidPhone` (optional; `^\+?[0-9]{7,15}$`) → **"Phone must be 7–15 digits with an optional leading +."**
  5. `IsValidPassword` (≥ 4 characters) → **"Password must be at least 4 characters."**
  6. Password ≠ Confirm → **"Passwords do not match."**
  7. No pricing currency chosen → **"Choose your pricing currency."**

  Then `Cursor = WaitCursor` and `_users.Register(fullName, username, password, email, phone, baseCurrency)`.
* **`UserRepository.Register`** validates again on the server side, then runs a **transaction**:
  1. **R** `SELECT 1 FROM dbo.Users WHERE Username = @Username;` → if found: **"Username 'x' is already taken."**
  2. **R** `SELECT 1 FROM dbo.Users WHERE Email = @Email AND UserId <> 0;` → if found: **"Email 'x' is already registered."**
  3. **R** `SELECT 1 FROM dbo.Currencies WHERE CurrencyCode = @Code AND IsActive = 1;` → if missing: **"Currency X is not available on EdgeTrade."**
  4. **W** `INSERT INTO dbo.Users (FullName, Username, PasswordHash, Email, Phone, Role, Status, BaseCurrency) VALUES (…, 'Trader', 'Active', @BaseCurrency); SELECT CAST(SCOPE_IDENTITY() AS INT);`.
     The password is stored as `PasswordHasher.Hash(password)`; `SCOPE_IDENTITY` returns the new `UserId`.
  5. **W** `INSERT INTO dbo.Wallets (UserId, CurrencyCode, AvailableBalance, EscrowLockedBalance) SELECT @UserId, CurrencyCode, 0, 0 FROM dbo.Currencies WHERE IsActive = 1;`.
     This creates one zero wallet per active currency (60 rows).
  6. **W** `INSERT INTO dbo.AuditLogs (Actor, Action, Level) VALUES ('system', 'New trader registered: @x (pricing in BDT)', 'success');`.
     The actor is "system" because nobody is signed in yet.
  7. Commit.
* **After:** `RegisteredUsername` is set and `DialogResult = OK`. Back on the Login screen: the username is filled in
  and a toast appears.
* **Errors:** `InvalidOperationException` (taken username or email) shows its message; `ArgumentException` shows the
  first line of its message; `SqlException` shows **"Database error: …"**.

#### Back to sign in / ✕ / Esc

* `btnBackToSignIn_Click` → `Close()`; the ✕ and Esc → `CancelDialog()`. No database call.

#### Show (**UI only**) and the Pricing currency dropdown (**UI only**)

* **Show** → `TogglePasswords()` shows or hides both password boxes.
* Changing the dropdown → `UpdateHint()`. It reads `LiveRateStore.GetCrossRate(example, code)` **from memory** and
  writes "…shown in BDT — e.g. 1 USD = 124.8231 BDT".

## 5.5 Marketplace page (`UserControls/MarketplaceView.cs`)

#### Buy | Sell switch (**reads the database**)

* **Wiring:** `_side.SelectedIndexChanged += delegate { RenderBook(); ReloadBook(); };` (line 61).
* **Steps:** `ReloadBook()`:
  1. `_orders.GetAdvertiserStats()` (**R**, see [LOAD]);
  2. on the **Buy** tab, `_orders.GetSellOffers(CurrentUser, _currency)`: **R** the order-book query with
     `@Side = 'SellOffer'`, `@Quote = your BaseCurrency`, `@Base = the selected currency`, `ORDER BY OfferedRate ASC`
     (cheapest seller first);
  3. on the **Sell** tab, `_orders.GetBuyBids(...)`: the same with `@Side = 'BuyBid'` and `ORDER BY OfferedRate DESC`
     (highest buyer first);
  4. `RenderBook()` rebuilds the grid rows. Each row's `Tag` is the `MarketOrder` object built by
     `MarketOrder.Create(...)`, a `SellOfferOrder` or `BuyBidOrder`. The benchmark, band and vs. API % come from
     `LiveRateStore` in memory.
* **Errors:** the toast **"Could not load the order book: …"**.

#### Currency chips (USD, EUR, GBP…) and the "All currencies" dropdown

* **Wiring:** `_chips.SelectedChanged += delegate { SelectCurrency(_chips.Selected); };` (line 64) and
  `_more.SelectionChanged += delegate { SelectCurrency(_more.SelectedValue as string); };` (line 70).
* **Steps:** `SelectCurrency(code)` (line 178) → sets `_currency` → syncs the dropdown and chips → `ReloadBook()`, with
  the same SQL as above for the new currency.

#### "Filter by amount" box (**UI only**)

* `_amountFilter.TextChanged += delegate { RenderBook(); };` re-draws the rows **already in memory**, skipping ads
  whose `EffectiveMinFill`–`EffectiveMaxFill` range does not include the typed amount. No SQL.

#### Refresh (in the filter card)

* **Wiring:** `Ui.Button("Refresh", …, btnRefresh_Click)` → line 374 → `Reload()` → `LoadData()`.
* **SQL:** settings + advertiser stats + order book (see [LOAD]). It does **not** download new API rates; the ribbon's
  Refresh does that.

#### My ads

* **Wiring:** `btnMyAds_Click` (line 361) → `if (Shell != null) { Shell.Navigate("orders"); }`. It opens My orders;
  **UI only** (plus that page's load).

#### + Post ad

* **Wiring:** `btnPostAd_Click` (line 369) → `PostAd()` (line 345) → `new PostAdModal(!BuyTab, _currency)`. On the
  **Sell** tab the dialog starts on "I want to sell", and with the selected currency. Then [MODAL].
* **After `OK`:** the toast **"Ad #48 is live and its funds are locked in escrow."** and [REFRESH].
* All database work: see 5.10.

#### Buy USD / Sell USD (button in each ad row)

* **Wiring:** `_grid.ButtonClick += Grid_ButtonClick;` (line 112). The button was created with
  `new GridButton("Buy USD", ButtonVariant.Buy, "trade")`.
* **Steps** (`Grid_ButtonClick`, line 289):
  1. `MarketOrder order = e.RowTag as MarketOrder;`. The row remembers its order object, so there is no lookup by
     text.
  2. Since `Command == "trade"`, it looks up the advertiser's stats.
  3. It creates `new BuyFromSellerModal(order, stats)` on the Buy tab or `new SellToBuyerModal(order, stats)` on the
     Sell tab. Both are stored in a `TakeOrderModalBase` variable (**polymorphism**). Then [MODAL] (see 5.11).
  4. If `OK`:
     * the toast **"Trade T-00008 opened — funds are held by EdgeTrade until the seller confirms the payment and an
       admin approves. Track it in My orders › Trades."**;
     * `ReceiptModal.ForTrade(modal.TradeId, userId)` (see 5.18), shown with `ShowModal`;
     * [REFRESH].

#### Cancel (button on **your own** ad row, shown instead of Buy/Sell)

* **Wiring:** the same `Grid_ButtonClick`, with `Command == "cancel"` → `CancelOwn(order)` (line 322).
* **Steps:**
  1. `ConfirmModal.Ask(…, "Cancel ad #38", "Cancel your EUR/BDT ad? 300.00 EUR will be released from escrow back to
     your Available balance.", "Cancel ad", Danger)`. If you answer No, stop.
  2. `_orders.CancelOrder(order.OrderId, userId)` runs a **transaction**:
     * **R** `SELECT o.… FROM dbo.MarketOrders o WITH (UPDLOCK, ROWLOCK) WHERE o.OrderId = @OrderId;`. This locks the
       row so nobody can fill it while it is being cancelled. If it is missing: **"Order #x was not found."**
     * if the creator is not you: **"You can only cancel your own orders."** (`UnauthorizedAccessException`);
     * if it is no longer active: **"Order #x is already Filled/Cancelled."**;
     * **W** `UPDATE dbo.Wallets SET EscrowLockedBalance = EscrowLockedBalance - @Amount, AvailableBalance = AvailableBalance + @Amount, UpdatedAt = GETDATE() WHERE UserId = @UserId AND CurrencyCode = @Code AND EscrowLockedBalance >= @Amount;`.
       This is `ReleaseEscrow`. If 0 rows change: **"Escrow balance for X is lower than the amount to release."**
     * **W** `UPDATE dbo.MarketOrders SET Status = 'Cancelled', EscrowLockedAmount = 0 WHERE OrderId = @OrderId;`
     * **W** `INSERT INTO dbo.AuditLogs … 'Cancelled ad #38 (EUR/BDT) and released 300.00 EUR from escrow', 'info'`;
     * Commit.
  3. The toast **"Ad #38 cancelled — 300.00 EUR released."** and [REFRESH].
* **Errors:** any exception shows its message in a red toast.

## 5.6 Wallets page (`UserControls/WalletsView.cs`)

#### Deposit (header, gold)

* **Wiring:** `btnDeposit_Click` (line 371) → `Deposit(CurrentUser.BaseCurrency)` (line 202) →
  `new DepositRequestModal(code)` → [MODAL] (see 5.13).
* **After `OK`:** the toast **"Deposit request submitted: 20,000.00 BDT via bKash. It will be credited after admin
  review."** and [REFRESH].

#### Withdraw (header)

* **Wiring:** `btnWithdraw_Click` (line 366) → `Withdraw("BDT")` (line 214) → `new WithdrawModal("BDT")` → [MODAL]
  (see 5.14).
* **Note:** the header button always opens with **BDT** pre-selected, whatever your pricing currency. You can change
  it inside the dialog, and each card's own Withdraw button pre-selects that card's currency.
* **After `OK`:** the toast **"Withdrawal sent: 5,000.00 BDT to bKash 017….."** and [REFRESH].

#### + Deposit / Withdraw on each wallet card

* **Wiring:** `card.DepositClicked += delegate { Deposit(wallet.CurrencyCode); };` and
  `card.WithdrawClicked += delegate { Withdraw(wallet.CurrencyCode); };` (lines 189–190).
* The card's `OnMouseClick` checks which painted rectangle was hit and raises the matching event. The methods are the
  same as the header buttons, but pre-select **that card's currency**.

#### "Search currencies" box and the "Hide zero balances" toggle (**UI only**)

* `_search.TextChanged` and `_hideEmpty.CheckedChanged` → `RenderCards()`. It filters the wallets **already loaded**:
  disposes the old cards, then adds new `WalletCard`s. No SQL.

## 5.7 My orders page (`UserControls/MyOrdersView.cs`)

#### Tabs: Sell ads / Buy ads / Trades / Watchers / History (**UI only**)

* `_tabs.SelectedIndexChanged += delegate { Render(); };`. It re-draws from the `_all` and `_watchers` data already
  loaded. No SQL.

#### Cancel ad & release escrow (on each OrderCard)

* **Wiring:** `card.ActionClicked += delegate { CancelOrder(captured); };` (line 142) → `CancelOrder(order)`
  (line 198).
* **Steps:** identical to the Marketplace's own-ad **Cancel** (5.5): a `ConfirmModal`, then the
  `MarketOrderRepository.CancelOrder` transaction (lock row, `ReleaseEscrow`, set `Cancelled`, audit), then the toast
  "Ad #38 cancelled — 300.00 EUR released." and [REFRESH].

#### Remove (on each Watching WatcherCard)

* **Wiring:** `card.ActionClicked += delegate { RemoveWatcher(id); };` (line 161) → `RemoveWatcher` (line 219).
* **SQL** (no transaction; one statement):
  **W** `UPDATE dbo.TargetWatchers SET Status = 'Cancelled' WHERE WatcherId = @WatcherId AND UserId = @UserId AND Status = 'Watching';`.
  If 0 rows change: **"Watcher #x is not active or does not belong to you."**
* **After:** the toast **"Watcher removed."** and `Reload()` of this page only.

#### Target watcher (header, gold)

* **Wiring:** `btnTargetWatcher_Click` (line 452) → `NewWatcher()` (line 246) → `new TargetOrderModal(null)` →
  [MODAL] (see 5.15).
* **After `OK`:** the toast **"Watcher active: Buy USD at 123.5749 BDT."**, a switch to the **Watchers** tab, and
  `Reload()`.

#### + Post ad (header)

* **Wiring:** `btnPostAd_Click` (line 457) → `PostAd()` (line 233) → `new PostAdModal(tab != BuyTab, null)` →
  [MODAL] (see 5.10).
* **After `OK`:** a toast, a switch to the **Sell ads** or **Buy ads** tab to match what you posted, and [REFRESH].

#### Confirm payment received (on a Trades-tab card, **seller only**, while *Awaiting seller*)

* **Wiring:** `card.ActionClicked += delegate { OnTradeAction(captured); };` → `OnTradeAction(row)`. If you are the
  trade's seller and its status is `AwaitingSeller`, it calls `ConfirmPayment(row, tradeId)`; otherwise it opens the
  receipt (the **Details** action).
* **Steps:**
  1. `ConfirmModal.Ask(…, "Confirm payment for T-00008", "Confirm that Rafiqul Islam has paid you 12,501.00 BDT? Only
     confirm once the money is really in your account. An admin then approves the trade and your 100.00 USD is released
     to the buyer.", "Payment received", Buy)`. If you answer No, stop.
  2. `_orders.ConfirmPaymentReceived(tradeId, userId)` runs a **transaction**:
     * **R** `SELECT t.TradeId, …, t.Status, t.OrderEscrowUsed, b.Username AS BuyerUsername, s.Username AS SellerUsername FROM dbo.Trades t WITH (UPDLOCK, ROWLOCK) INNER JOIN dbo.Users b … INNER JOIN dbo.Users s … WHERE t.TradeId = @TradeId;`
       (`LoadTradeForUpdate`). Missing: **"Trade #x was not found."**
     * not the seller → **`UnauthorizedAccessException`: "Only the seller can confirm that the payment was received."**
     * not `AwaitingSeller` → **"Trade #x is awaiting admin and cannot be confirmed again."**
     * **W** `UPDATE dbo.Trades SET Status = 'AwaitingAdmin', SellerConfirmedAt = GETDATE() WHERE TradeId = @TradeId;`
     * **W** `INSERT INTO dbo.AuditLogs … 'Confirmed payment of 12,501.00 BDT received from rafiq for trade #8 — awaiting admin approval', 'info'`
     * Commit.
  3. The toast **"Payment confirmed for T-00008 — waiting for admin approval to release the funds."** and [REFRESH].
* **Money moved:** none. Both amounts are still held.

#### Details (on any other Trades-tab card)

* `OnTradeAction` → `ReceiptModal.ForTrade(tradeId, userId)` → **R** the receipt query (see 5.18) → `ShowModal`.

## 5.8 Analytics page (`UserControls/AnalyticsView.cs`)

#### Set target rate (header, gold)

* **Wiring:** `btnSetTargetRate_Click` (line 369) → `NewWatcher()` (line 353) →
  `new TargetOrderModal(the charted currency)` → [MODAL] (see 5.15).
* **After `OK`:** the toast **"Watcher active: … Find it under My orders."** and [REFRESH].

#### ⇄ swap button in the converter (**UI only**)

* `btnSwap_Click` (line 374) swaps `_convFrom.SelectedValue` and `_convTo.SelectedValue`, then calls
  `RenderConverter()`. The result is `amount × LiveRateStore.GetCrossRate(from, to)`, all from memory.

#### Currency dropdown, 7D | 30D switch, converter inputs and the "Search 60 currencies" box (**UI only**)

* These call `RenderChart()`, `RenderConverter()` and `RenderTable()`. Everything is computed from the history
  dictionary loaded in `LoadData`, plus `LiveRateStore` for today's point. No SQL until the page reloads.

## 5.9 Ledger page (`UserControls/LedgerView.cs`)

#### Search box and type filter (**UI only**)

* `Render()` filters the `DataTable` already loaded by `GetLedger` (type, then ID / pair / counterparty text).

#### Receipt (button in each row)

* **Wiring:** `_grid.ButtonClick += Grid_ButtonClick;` (line 72); the handler is at line 146.
* **Steps:** `DataRow row = e.RowTag as DataRow;` → `ReceiptModal.ForLedgerRow(row, userId)`:
  * **trade rows** (`Kind = "Trade"`): `ForTrade(RefId, userId)` → **R** the receipt query (see 5.18);
  * **deposit / withdrawal rows**: the receipt is built **from the row in memory**, with no extra SQL.

  Then `ShowModal`.

## 5.10 Post ad dialog (`Forms/PostAdModal.cs`)

#### "I want to buy | I want to sell" switch (**UI + one wallet read**)

* `_side.SelectedIndexChanged += delegate { OnSideChanged(); };` (line 66). It changes the button to
  "Post sell ad" (coral) or "Post buy ad" (mint) and changes the payout label.
* Then `UpdateAvailable()` → `_wallets.GetWallet(userId, escrowCurrency)`:
  **R** `SELECT w.WalletId, w.UserId, w.CurrencyCode, w.AvailableBalance, w.EscrowLockedBalance, w.UpdatedAt FROM dbo.Wallets w WHERE w.UserId = @UserId AND w.CurrencyCode = @Code;`.
  For a sell ad that is the currency you sell; for a buy ad, your pricing currency.
* Then `UpdatePreview()`, which is **UI only**.

#### Currency dropdown

* `SelectionChanged += delegate { UseApiRate(); UpdateAvailable(); UpdatePreview(); };` (line 72). It fills the
  price with the live benchmark (memory) and reads the wallet as above.

#### Use API rate (suffix in the price box) and Max (suffix in the quantity box) (**UI only**)

* **Use API rate** → `UseApiRate()` (line 214). It writes `LiveRateStore.GetCrossRate(target, yourCurrency)` into the
  price box, with 2 decimals if ≥ 10, 4 if ≥ 1, otherwise 6.
* **Max** → `FillMax()` (line 223):
  * sell: all your Available balance of that currency;
  * buy: Available ÷ price.

  Both round down to 2 decimals.

#### Typing in Price or Quantity (**UI only**)

* `UpdatePreview()`. It recomputes:
  * the band text `PriceBandViolationException.CalculateLowerBound/UpperBound(bench, _bandPct)`;
  * `CurrencyConverter.DeviationPercent`, shown as "+0.15% vs. live API · within the ±5.0% band" (mint) or
    "· outside the allowed band" (coral, with a red border on the price box);
  * the escrow and payout lines;
  * a red border on Quantity when it needs more than your Available balance.

#### Post sell ad / Post buy ad

* **Wiring:** `AddFooterButton("Post ad", ButtonVariant.Primary, btnPostAd_Click)` → line 358 → `Submit()`
  (line 291, `async void`).
* **UI checks:**
  * **"Choose a currency."**
  * **"Enter a price greater than zero."**
  * **"Enter a quantity greater than zero."**
  * **"Max per trade must be a positive number."** An empty Max means the full quantity.
  * **"Min per trade must be a positive number."** An empty Min means 10% of the quantity (at least 0.01).
* **Steps:**
  1. `SetBusy(true)` changes the button to "Posting…" and disables it.
  2. `await LiveRateStore.RefreshIfStaleAsync(30 s)` (see [RATES]), so the server checks against a fresh rate.
  3. `await Task.Run(() => sell ? _orders.CreateSellOffer(...) : _orders.CreateBuyBid(...))`.
  4. `MarketOrderRepository.CreateOrder`, first in C# (no SQL yet):
     * normalise the codes and round: quantity, min and max to 4 decimals; rate to 6;
     * base = quote → **"Base and quote currency must differ."**
     * quantity ≤ 0, rate ≤ 0, `Min ≤ 0` or `Max < Min` → **"Order limits must satisfy 0 < Min ≤ Max."**
     * `Min > Quantity` → **"Minimum order limit cannot exceed the total quantity."** If `Max > Quantity`, Max is
       lowered to the quantity.
     * `MarketOrder draft = MarketOrder.Create(side, …)`, then **polymorphic** `draft.CalculateEscrowAmount(qty)` and
       `draft.EscrowCurrency`:
       * sell → *qty* of the target currency;
       * buy → *qty × rate* (rounded to 4 decimals) of your pricing currency.
  5. **Transaction:**
     1. **R** `SELECT Status FROM dbo.Users WHERE UserId = @UserId;` → not Active: **"Your account is not active and
        cannot trade."**
     2. **R** `SELECT 1 FROM dbo.Currencies WHERE CurrencyCode = @Code AND IsActive = 1;`, twice (base and quote) →
        **"Currency X is not available for trading."**
     3. **R** `SELECT MaxPriceBandPct, PlatformFeePct FROM dbo.PlatformSettings WHERE SettingId = 1;`
     4. **R** `SELECT LastApiRateToBdt FROM dbo.Currencies WHERE CurrencyCode = @Code;`, twice. The C# benchmark is
        `baseRate / quoteRate`, and `ValidatePriceBand` throws **`PriceBandViolationException`** if
        `|deviation| > band`: **"Rate 200 BDT is +60.23% away from the live API benchmark (1 USD = 124.823133 BDT).
        Allowed range (±5.00%): 118.582 – 131.0643 BDT."**
     5. **W** `IF NOT EXISTS (SELECT 1 FROM dbo.Wallets WITH (UPDLOCK, HOLDLOCK) WHERE UserId = @UserId AND CurrencyCode = @Code) INSERT INTO dbo.Wallets … VALUES (@UserId, @Code, 0, 0);`
        (`EnsureWallet`).
     6. **W** `UPDATE dbo.Wallets SET AvailableBalance = AvailableBalance - @Amount, EscrowLockedBalance = EscrowLockedBalance + @Amount, UpdatedAt = GETDATE() WHERE UserId = @UserId AND CurrencyCode = @Code AND AvailableBalance >= @Amount;`
        (`LockEscrow`). If 0 rows change, **`InsufficientAvailableFundsException`**: **"Insufficient available USD
        balance. Required 600.00, available 520.00."**
     7. **W** `INSERT INTO dbo.MarketOrders (CreatorUserId, OrderSide, BaseCurrency, QuoteCurrency, TotalQuantity, RemainingQuantity, MinOrderLimit, MaxOrderLimit, OfferedRate, EscrowLockedAmount, Status) VALUES (…, 'Open'); SELECT CAST(SCOPE_IDENTITY() AS INT);`
     8. **W** `INSERT INTO dbo.AuditLogs … 'Posted a sell ad #48: 100.00 USD @ 125.01 BDT (escrow 100.00 USD)', 'info'`
     9. Commit, and return the new `OrderId`.
  6. `PostedOrderId = orderId; DialogResult = OK; Close();`
* **Errors** (shown in the dialog's red box; the dialog stays open):
  * `PriceBandViolationException` shows its message and focuses the price box;
  * `InsufficientAvailableFundsException`, `InvalidOperationException` and `UnauthorizedAccessException` show their
    messages;
  * `ArgumentException` shows the first line of its message;
  * `SqlException` shows **"Database error: …"**.

  In every case `SetBusy(false)` re-enables the button.
* **Tables changed:** `Wallets` (Available ↓, Escrow ↑), `MarketOrders` (+1 row), `AuditLogs` (+1 row).

#### Cancel / ✕ / Esc

* `btnCancel_Click` → `CancelDialog()`. No database call.

## 5.11 Buy-from-seller / Sell-to-buyer dialogs (`Forms/TakeOrderModalBase.cs`)

#### When the dialog opens (`OnLoad`, no click)

* **R** `SELECT … FROM dbo.PlatformSettings WHERE SettingId = 1;` reads the fee %.
* **R** `GetWallet(userId, payCurrency)` reads your Available balance of the currency you will **pay**: the pricing
  currency when buying, the coin when selling. It shows "Balance 285,000.00 BDT".

#### Max (suffix) and typing a quantity (**UI only**)

* **Max** → `FillMax()`. It uses the smaller of the ad's `EffectiveMaxFill` and what you can afford (`balance ÷ price`
  when buying, your balance when selling).
* Typing → `Recalculate()`:
  * subtotal = `order.CalculateQuoteTotal(qty)`;
  * fee = subtotal × fee% (rounded to 4 decimals);
  * total and receive lines;
  * a red border if the quantity is outside the limits or above your balance.

#### Confirm purchase / Confirm sale

* **Wiring:** `AddFooterButton("Confirm purchase", ButtonVariant.Buy, Confirm_Click)` → line 251 →
  `ConfirmTrade()` → `Execute()` (line 202, `async void`).
* **UI check:** **"Enter a quantity between 20.00 and 450.00 USD."**
* **Steps:**
  1. Disable Confirm and show the wait cursor.
  2. `await LiveRateStore.RefreshIfStaleAsync(30 s)` (see [RATES]).
  3. `TradeId = await Task.Run(() => _orders.ExecuteTrade(orderId, takerId, qty))`.
* **`MarketOrderRepository.ExecuteTrade`** runs one **transaction**. Example: rafiq buys 100 USD from Mehedi's sell
  ad at 125.01.
  1. **R** `SELECT o.… FROM dbo.MarketOrders o WITH (UPDLOCK, ROWLOCK) WHERE o.OrderId = @OrderId;` locks the ad.
  2. C#: creator = taker → **`SelfTradeException`**: **"You cannot trade against your own order (#38)."**
  3. **R** `SELECT Status FROM dbo.Users WHERE UserId = @UserId;` → **"Your account is not active and cannot trade."**
  4. C#: `order.ValidateFillQuantity(qty)` checks:
     * the ad is still Open or PartiallyFilled — **"Order #x is Filled and can no longer be traded."**;
     * the quantity is > 0 and ≤ remaining — **"Only 450 USD remain on this order."**;
     * the quantity is within the limits — **"Quantity must be between 20 and 450 USD."**
  5. **R** `SELECT MaxPriceBandPct, PlatformFeePct FROM dbo.PlatformSettings …`
  6. **R** `SELECT LastApiRateToBdt …`, twice. `ValidatePriceBand` **runs again**, because the live rate may have moved
     since the ad was posted: **"This ad is no longer within the live price band. Rate …"**
  7. C#: `quoteTotal = 100 × 125.01 = 12,501.0000`; `fee = 12,501 × 0.50 / 100 = 62.5050`. The fee is stored on the
     trade and collected only when the admin approves.
  8. **If it is a `SellOfferOrder`** (you are buying):
     * **W** `LockEscrow` — your payment is **held by EdgeTrade**:
       `UPDATE dbo.Wallets SET AvailableBalance = AvailableBalance - 12501.0000, EscrowLockedBalance = EscrowLockedBalance + 12501.0000 … WHERE UserId = rafiq AND CurrencyCode = 'BDT' AND AvailableBalance >= 12501.0000;`.
       If 0 rows change: **"Insufficient available BDT balance. Required 12,501.00, available …"**, plus "Deposit funds
       from the Wallets page first."
     * Mehedi's 100 USD **stays in his escrow**; it is now reserved for this trade (`orderEscrowUsed = 100`).

     **If it is a `BuyBidOrder`** (you are selling):
     * **W** `LockEscrow` holds *your* USD (Available → Escrow);
     * the bidder's escrowed BDT is reserved for the trade (capped at what the ad has locked);
     * if rounding left the ad's escrow short, **W** `LockEscrow` holds the rest from the bidder's Available BDT.
  9. C#: `newRemaining = 450 − 100 = 350` and the status becomes `PartiallyFilled` (or `Filled` at 0). If the order
     is now fully reserved and escrow is left over from rounding, **W** `ReleaseEscrow` returns it to the creator.
  10. **W** `UPDATE dbo.MarketOrders SET RemainingQuantity = @Remaining, EscrowLockedAmount = @Escrow, Status = @Status WHERE OrderId = @OrderId;`
  11. **W** `INSERT INTO dbo.Trades (OrderId, BuyerUserId, SellerUserId, BaseCurrency, QuoteCurrency, TradedQuantity, AgreedRate, QuoteTotalAmount, PlatformFeeAmount, Status, OrderEscrowUsed) VALUES (…, 'AwaitingSeller', 100); SELECT CAST(SCOPE_IDENTITY() AS INT);`.
      The database's `CHECK (BuyerUserId <> SellerUserId)` is a second guard against self-trading.
  12. **R** `SELECT Username FROM dbo.Users …` twice (buyer and seller names), then
      **W** `INSERT INTO dbo.AuditLogs … 'Opened trade #8: rafiq buys 100.00 USD from mehedi on USD/BDT @ 125.01 — funds held by EdgeTrade until mehedi confirms the payment', 'info'`.
  13. Commit, and return `TradeId`.
* **Tables changed:** `Wallets` (1–2 rows: escrow holds), `MarketOrders` (1), `Trades` (+1, `AwaitingSeller`),
  `AuditLogs` (+1). **Nobody has been paid yet** and `PlatformSettings` is untouched. **If any step throws, none of
  these change.**
* **After:** `DialogResult = OK`. The Marketplace then shows the toast "Trade T-00008 opened — funds are held by
  EdgeTrade…", the receipt marked **P2P TRADE ON HOLD** (see 5.18) and [REFRESH]. What happens next is traced in
  Section 6.
* **Errors** (red box; the dialog stays open): `SelfTradeException`, `InsufficientAvailableFundsException`,
  `PriceBandViolationException`, `ArgumentException`, `InvalidOperationException`, `UnauthorizedAccessException`,
  and `SqlException` (**"Database error: …"**).

#### Cancel / ✕ / Esc

* `Cancel_Click` → `CancelDialog()`. No database call.

## 5.12 Confirm dialog (`Forms/ConfirmModal.cs`)

* The confirm button (e.g. **Cancel ad**, **Approve & credit**, **Freeze account**) → `btnConfirm_Click` →
  `DialogResult = OK; Close();`.
* **Cancel** / ✕ / Esc → `CancelDialog()`.
* `ConfirmModal.Ask(...)` returns `true` only for OK. **It never touches the database itself**; the caller does the
  work after a `true`.

## 5.13 Deposit dialog (`Forms/DepositRequestModal.cs`)

#### Submit request (gold)

* **Wiring:** `AddFooterButton("Submit request", ButtonVariant.Gold, btnSubmitRequest_Click)` → line 102 → `Submit()`
  (line 77).
* **UI checks:** **"Choose a currency."**, **"Enter an amount greater than zero."**, **"Enter the payment reference so
  the admin can verify it."**
* **`WalletRepository.SubmitDepositRequest`** first checks amount > 0, method and reference present, and a valid
  code, rounding the amount to 4 decimals. Then a **transaction**:
  1. **R/W** one command:
     `IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE CurrencyCode = @Code AND IsActive = 1) THROW 50001, 'Currency is not active.', 1; INSERT INTO dbo.DepositRequests (UserId, CurrencyCode, Amount, PaymentMethod, ReferenceNo, Status) VALUES (…, 'Pending'); SELECT CAST(SCOPE_IDENTITY() AS INT);`
  2. **W** `INSERT INTO dbo.AuditLogs … 'Requested a deposit of 20,000.00 BDT via bKash', 'warning'`
  3. Commit.
* **Important:** **no wallet is changed.** The money is credited only when an admin approves (see 5.20).
* **After:** `SubmittedSummary = "20,000.00 BDT via bKash"; DialogResult = OK`. The Wallets page shows a toast and
  [REFRESH]; the request appears as **Pending** in the history grid.
* **Errors:** `ArgumentException` (first line) and `SqlException` (**"Could not submit the request: …"**).

## 5.14 Withdraw dialog (`Forms/WithdrawModal.cs`)

#### When it opens, and changing the currency

* `LoadAvailable()` → **R** `GetWallet(userId, code)` shows "Available (unlocked)".

#### Max (suffix) and typing (**UI only**)

* **Max** fills in the full Available amount. Typing more than Available turns the border red.

#### Confirm withdrawal

* **Wiring:** `btnConfirmWithdrawal_Click` (line 124) → `Submit()` (line 98).
* **UI checks:** **"Choose a currency."**, **"Enter an amount greater than zero."**, **"You only have 285,000.00 BDT
  available."**, **"Enter the destination account."**
* **`WalletRepository.Withdraw(userId, code, amount, destination)`** runs a **transaction**:
  1. **W** `DebitAvailable`: `UPDATE dbo.Wallets SET AvailableBalance = AvailableBalance - @Amount … WHERE … AND AvailableBalance >= @Amount;`.
     If 0 rows change: `InsufficientAvailableFundsException`. **Escrowed money can never be withdrawn.**
  2. **W** `INSERT INTO dbo.Withdrawals (UserId, CurrencyCode, Amount, Destination, Status) VALUES (…, 'Completed');`
  3. **W** `INSERT INTO dbo.AuditLogs … 'Withdrew 5,000.00 BDT to bKash 017…', 'info'`
  4. **R** `SELECT AvailableBalance FROM dbo.Wallets WHERE …` returns the new balance.
  5. Commit.
* **After:** `OK`, then a toast and [REFRESH].
* **Errors:** `InsufficientAvailableFundsException`, `ArgumentException`, and `SqlException` (**"Could not complete
  the withdrawal: …"**).

## 5.15 Target watcher dialog (`Forms/TargetOrderModal.cs`)

#### Direction switch and currency dropdown (**UI only**)

* `SuggestRate()` fills in the live rate −1% ("Buy when rate falls to") or +1% ("Sell when rate rises to"), and
  `UpdateExplain()` writes the sentence in the gold box. Both use memory only.

#### Activate watcher (gold)

* **Wiring:** `btnActivateWatcher_Click` (line 142) → `Submit()` (line 112).
* **UI checks:** **"Choose a currency."**, **"Enter a target rate greater than zero."**, **"Enter a quantity greater
  than zero."**
* **SQL** (two separate statements, **no transaction**):
  1. `MarketOrderRepository.CreateTargetWatcher` (server checks: different currencies, a valid direction, positive
     values): **W** `INSERT INTO dbo.TargetWatchers (UserId, BaseCurrency, QuoteCurrency, Direction, TargetRate, Amount, Status) VALUES (…, 'Watching'); SELECT CAST(SCOPE_IDENTITY() AS INT);`
  2. `AuditRepository.Log(…)`: **W** `INSERT INTO dbo.AuditLogs … 'Created a target watcher: buy 500.00 USD at 123.5749 BDT', 'info'`.
     This one never throws to the user.
* **After:** `OK`. The page that opened it shows a toast and refreshes.
* **What happens later:** every 30 seconds the trader shell checks it (see 5.3, Refresh, step 4).

## 5.16 Settings page (`UserControls/UserSettingsView.cs`)

#### Save profile

* **Wiring:** `btnSaveProfile_Click` (line 189) → `SaveProfile()` (line 128) →
  `_users.UpdateUserPreferences(userId, name, email, phone, user.BaseCurrency)` (the **current** currency is kept).
* **Server checks:** **"Full name is required (max 100 characters)."**, **"Email address is not valid."**,
  **"Phone number is not valid."**
* **Transaction:**
  1. **R** `SELECT 1 FROM dbo.Users WHERE Email = @Email AND UserId <> @ExcludeUserId;` → if found: **"Email 'x' is
     already used by another account."**
  2. **R** `SELECT 1 FROM dbo.Currencies WHERE CurrencyCode = @Code AND IsActive = 1;`
  3. **W** `UPDATE dbo.Users SET FullName = @FullName, Email = @Email, Phone = @Phone, BaseCurrency = @BaseCurrency WHERE UserId = @UserId;`
  4. **W** `EnsureWallet` for the pricing currency (`IF NOT EXISTS … INSERT`).
  5. Commit.
* **Then, in memory:** `Session.CurrentUser.UpdatePreferences(...)`. This goes through the `private set` properties,
  via the **only** method allowed to change them.
* **After:** the toast **"Profile saved."** and [REFRESH]; the sidebar name updates.

#### Use this currency (the `BaseCurrency` switch)

* **Wiring:** `btnUseThisCurrency_Click` (line 194) → `SaveCurrency()` (line 142).
* **Steps:**
  1. If you picked the same currency: the toast **"You are already pricing in BDT."** and stop.
  2. `_users.UpdateUserPreferences(userId, name, email, phone, newCode)`: the **same transaction** as Save profile,
     but `BaseCurrency` changes. `EnsureWallet` guarantees you have a wallet to receive trade proceeds in the new
     currency.
  3. `Session.CurrentUser.UpdatePreferences(...)` makes `Session.CurrentUser.BaseCurrency` the new code immediately.
  4. **W** `AuditRepository.Log("Changed pricing currency to USD", "info")`.
  5. The toast **"Everything is now priced in USD."**
  6. [REFRESH].
  7. `LiveRateStore.RefreshAsync()` (see [RATES]).
* **What changes on screen:** every screen reads `Session.CurrentUser.BaseCurrency` when it draws, so:
  * the ribbon ticker now shows "EUR 1.0820 USD …";
  * the portfolio shows "$ …";
  * the status bar says "Pricing in USD";
  * the Marketplace order book filters `QuoteCurrency = 'USD'`, showing **different ads** (the USD-priced ones);
  * Wallets, Analytics and the matrix all convert into USD.
* **Errors:** `InvalidOperationException` and `SqlException` toasts.

#### Change password

* **Wiring:** `btnChangePassword_Click` (line 199) → `ChangePassword()` (line 166).
* **Steps:**
  1. New ≠ Confirm → the toast **"The new passwords do not match."**
  2. `_users.ChangePassword(userId, current, new)`:
     * new password shorter than 4 → **"Password must be at least 4 characters."**
     * **R** `SELECT PasswordHash FROM dbo.Users WHERE UserId = @UserId;` → `PasswordHasher.Verify(current, hash)` →
       if wrong: **`UnauthorizedAccessException`: "Current password is incorrect."**
     * **W** `UPDATE dbo.Users SET PasswordHash = @Hash WHERE UserId = @UserId;`, where `@Hash` is the SHA-256 of the
       new password.
  3. The three boxes are cleared.
  4. **W** `AuditRepository.Log("Changed account password")`.
  5. The toast **"Password changed."**
* **Transaction:** none. It is one UPDATE, which is atomic by itself.

#### Pricing dropdown (**UI only**)

* `UpdateHint()` shows the example rate from memory.

## 5.17 Dialog close button ✕, Esc, and Done (all dialogs)

* ✕ → `ModalBase.Close_Click` → `CancelDialog()` (`DialogResult.Cancel`).
* Esc → `ModalBase.OnKeyDown` does the same.
* Neither touches the database. The caller sees "not OK" and does nothing.

## 5.18 Receipt dialog (`Forms/ReceiptModal.cs`)

#### How a trade receipt is filled (`ReceiptModal.ForTrade`)

* **R** `SELECT t.TradeId, t.OrderId, o.OrderSide, t.ExecutedAt, t.BaseCurrency, t.QuoteCurrency, … b.Username AS BuyerUsername, b.FullName AS BuyerFullName, … s.Username AS SellerUsername, s.FullName AS SellerFullName FROM dbo.Trades t INNER JOIN dbo.MarketOrders o … INNER JOIN dbo.Users b … INNER JOIN dbo.Users s … WHERE t.TradeId = @TradeId;`
* C# decides "purchase" or "sale" by comparing `BuyerUserId` with your id, then adds the lines one by one with
  `AddLine(...)`.

#### Done

* `btnDone_Click` → `Close()`.

#### Copy receipt (**UI only**)

* `btnCopyReceipt_Click` → `CopyToClipboard()` (line 77). It builds the text with a `StringBuilder` ("EDGETRADE — P2P
  PURCHASE RECEIPT", "Reference: T-00008", every line), then calls `Clipboard.SetText`. Toast: **"Receipt copied to
  the clipboard."**, or **"Could not access the clipboard."**

## 5.19 Admin dashboard (`UserControls/AdminDashboardView.cs`)

* **Refresh** → `btnRefresh_Click` (line 149) → `Reload()` → `LoadData()` (the 5 queries in [LOAD]).
* **Pending deposits card** → `Navigate("approvals")` (see 5.3).

## 5.20 Approvals (`UserControls/ApprovalsView.cs`)

#### Pending | All requests switch

* `_filter.SelectedIndexChanged += delegate { Reload(); };` (line 32). This **does query**:
  `GetDepositRequests('Pending')` or `GetDepositRequests(NULL)` (see [LOAD]).

#### Approve (mint, in a Pending row)

* **Wiring:** `_grid.ButtonClick += Grid_ButtonClick;` (line 48), `Command == "approve"`, `RowTag` = the request's
  `DataRow`. The handler is at line 78.
* **Steps:**
  1. `ConfirmModal.Ask(…, "Approve deposit D-00006", "Credit 20,000.00 BDT to Rafiqul Islam's Available balance? Make sure reference BKS-DEMO1 has been received.", "Approve & credit", Buy)`.
     If you answer No, stop.
  2. `_admin.ApproveDepositRequest(requestId, adminId, "Verified by admin")` runs a **transaction**:
     1. **R** `SELECT d.RequestId, d.UserId, d.CurrencyCode, d.Amount, d.Status, d.ReferenceNo, u.Username FROM dbo.DepositRequests d WITH (UPDLOCK, ROWLOCK) INNER JOIN dbo.Users u … WHERE d.RequestId = @RequestId;`.
        This locks the request. If it is missing: **"Deposit request #x was not found."** If it is not Pending:
        **"Deposit request #x has already been reviewed."** That stops double approval, even with two admins
        clicking at once.
     2. **W** `UPDATE dbo.DepositRequests SET Status = 'Approved', ReviewedByAdminId = @AdminId, AdminNote = 'Verified by admin', ReviewedAt = GETDATE() WHERE RequestId = @RequestId;`
     3. **W** `CreditAvailable`: `EnsureWallet`, then `UPDATE dbo.Wallets SET AvailableBalance = AvailableBalance + @Amount, UpdatedAt = GETDATE() WHERE UserId = @UserId AND CurrencyCode = @Code;`
     4. **W** `INSERT INTO dbo.AuditLogs … 'Approved deposit BKS-DEMO1: credited 20,000.00 BDT to rafiq', 'success'`
     5. Commit.
  3. The toast **"Approved — 20,000.00 BDT credited to Rafiqul Islam."** and [REFRESH]. The row disappears from
     Pending, and the coral Approvals badge goes down by one.
* **Tables changed:** `DepositRequests`, `Wallets`, `AuditLogs`.

#### Reject (coral)

* The same handler with `Command == "reject"`:
  1. `ConfirmModal`: "Reject Rafiqul Islam's deposit of 20,000.00 BDT? Nothing will be credited."
  2. `_admin.RejectDepositRequest(id, adminId, "Payment could not be verified")` runs a **transaction**: the same
     locked SELECT, then **W** `UPDATE … SET Status = 'Rejected', …`, then **W** an audit line with level `error`.
     **No wallet change.**
  3. The toast **"Rejected the deposit of … from …"** and [REFRESH].

#### "by @admin · note" label (reviewed rows)

* It is drawn with command `"none"`, so `Grid_ButtonClick` ignores it.

#### Approve (mint, on a held trade that is *Awaiting admin*)

* **Wiring:** `_trades.ButtonClick += Trades_ButtonClick;`, `Command == "approve"`, `RowTag` = the trade's `DataRow`
  from `GetTradeApprovals`.
* **Steps:**
  1. `ConfirmModal.Ask(…, "Approve trade T-00008", "Mehedi Hasan confirmed receiving the payment. Release 100.00 USD to
     Rafiqul Islam and 12,438.50 BDT to Mehedi Hasan (platform fee 62.51 BDT)?", "Approve & release", Buy)`.
  2. `_admin.ApproveTrade(tradeId, adminId, "Released by admin")` → a **transaction** running
     `MarketOrderRepository.ApproveTradeCore`:
     1. **R** `LoadTradeForUpdate` (locks the trade row). `AwaitingSeller` → **"Trade #x cannot be approved until the
        seller confirms the payment was received."** Already reviewed → **"Trade #x has already been completed."**
     2. **W** `ConsumeEscrow` the buyer's held payment:
        `UPDATE dbo.Wallets SET EscrowLockedBalance = EscrowLockedBalance - 12501 … WHERE UserId = rafiq AND CurrencyCode = 'BDT' AND EscrowLockedBalance >= 12501;`
     3. **W** `ConsumeEscrow` the seller's held USD: the same for Mehedi, `USD`, 100.
     4. **W** `CreditAvailable` +100 USD to rafiq (`EnsureWallet` + `UPDATE … AvailableBalance + 100`).
     5. **W** `CreditAvailable` +12,438.4950 BDT to Mehedi (payment minus fee).
     6. If fee > 0: **R** the quote currency's rate, then **W** `UPDATE dbo.PlatformSettings SET TotalEarnedFeesBdt = TotalEarnedFeesBdt + @FeeBdt …`.
     7. **W** `UPDATE dbo.Trades SET Status = 'Completed', ReviewedByAdminId = @AdminId, ReviewedAt = GETDATE(), AdminNote = @Note WHERE TradeId = @TradeId;`
     8. **W** `INSERT INTO dbo.AuditLogs … 'Approved trade #8: released 100.00 USD to rafiq and 12,438.50 BDT to mehedi (fee 62.51 BDT)', 'success'`
     9. Commit.
  3. The toast **"Trade T-00008 approved — funds released to both traders."** and [REFRESH].
* **Tables changed:** `Wallets` (4 rows), `PlatformSettings`, `Trades`, `AuditLogs`. This is the moment money actually
  changes hands.

#### Reject (coral, on any held trade)

* The same handler with `Command == "reject"`:
  1. `ConfirmModal` "Reject the trade between Rafiqul Islam and Mehedi Hasan? Nothing is released: every held amount
     goes back to its owner and the quantity returns to the ad."
  2. `_admin.RejectTrade(tradeId, adminId, "Rejected by admin")` → a **transaction** running `RejectTradeCore`:
     1. **R** `LoadTradeForUpdate`; not `AwaitingSeller`/`AwaitingAdmin` → **"Trade #x has already been …"**
     2. **R** `LoadOrderForUpdate(orderId)` (locks the ad).
     3. **W** `ReleaseEscrow` the taker's held funds back to their Available balance (the buyer's payment for a sell ad,
        the seller's coins for a buy ad).
     4. If the ad is **not cancelled**: **W** `UPDATE dbo.MarketOrders SET RemainingQuantity = @Remaining, EscrowLockedAmount = EscrowLockedAmount + @OrderEscrowUsed, Status = 'Open'/'PartiallyFilled' …`
        puts the quantity back on the ad; any rounding top-up the maker held is released to them.
        If the ad **was cancelled** meanwhile: **W** `ReleaseEscrow` returns the maker's held part to their Available
        balance instead.
     5. **W** `UPDATE dbo.Trades SET Status = 'Rejected', ReviewedByAdminId, ReviewedAt, AdminNote …`
     6. **W** an audit line with level `error`: "Rejected trade #8 (…): all held funds refunded".
     7. Commit.
  3. The toast **"Trade T-00008 rejected — all held funds refunded."** and [REFRESH].

## 5.21 Market config (`UserControls/MarketConfigView.cs`)

#### Price-band and Platform-fee sliders

* **While dragging** (`ValueChanged`): only the big label changes (**UI only**).
* **On mouse release or an arrow key** (`ValueCommitted`, lines 50 and 59) → `Save()` (line 157):
  1. `_admin.UpdatePlatformSettings(band, fee, dailyLimit)`. Server checks: band 0–50 and fee 0–10, otherwise
     **"Price band must be between 0 and 50%."** / **"Platform fee must be between 0 and 10%."**
  2. **W** `UPDATE dbo.PlatformSettings SET MaxPriceBandPct = @Band, PlatformFeePct = @Fee, DailyLimitBdt = @Limit, UpdatedAt = GETDATE() WHERE SettingId = 1;`.
     The decimal parameters are `(5,2)`, `(5,2)` and `(18,2)`.
  3. **W** `AuditRepository.Log("Updated market config: price band ±6.0%, platform fee 0.50%", "warning")`.
  4. The toast **"Market config saved: band ±6.0%, fee 0.50%."** and the corridor table is redrawn with the new
     bands.
* **Transaction:** none. It is a single UPDATE.
* **Effect:** the **very next** `CreateOrder` / `ExecuteTrade` reads the new values from `PlatformSettings`. The
  `_loading` flag stops `Save()` from firing while the page itself sets the slider values in `LoadData`.

#### Disable / Enable (in each currency row; no button on BDT)

* **Wiring:** `_grid.ButtonClick += Grid_ButtonClick;` (line 81) → line 175. `RowTag` is the currency code.
* **`_admin.SetCurrencyActive(code, enable)`:**
  * disabling BDT → **"BDT is the settlement currency and cannot be deactivated."**
  * **Transaction:**
    1. if disabling: **R** `SELECT TOP 1 1 FROM dbo.Users WHERE BaseCurrency = @Code UNION ALL SELECT TOP 1 1 FROM dbo.MarketOrders WHERE (BaseCurrency = @Code OR QuoteCurrency = @Code) AND Status IN ('Open','PartiallyFilled');`.
       If anything is found: **"X is used as a pricing currency or by open orders and cannot be deactivated."**
    2. **W** `UPDATE dbo.Currencies SET IsActive = @Active, UpdatedAt = GETDATE() WHERE CurrencyCode = @Code;`
    3. if enabling: **W** `INSERT INTO dbo.Wallets … SELECT u.UserId, @Code, 0, 0 FROM dbo.Users u WHERE NOT EXISTS (…)`,
       which creates wallets for users who registered while it was off;
    4. **W** an audit line;
    5. Commit.
* **After:**
  * `CurrencyCatalog.Reload()` (**R** the currency list), so every dropdown, chip and ticker updates;
  * the toast **"X disabled — it no longer appears in the marketplace."** or "X enabled for trading.";
  * `LiveRateStore.RefreshAsync()` (see [RATES]);
  * `Reload()`.

#### + Add currency

* **Wiring:** `btnAddCurrency_Click` (line 214) → `AddCurrency()` (line 197) → `new AddCurrencyModal()` → [MODAL]
  (see 5.22).
* **After `OK`:** the toast **"TRY added — every trader now has a TRY wallet."**, `LiveRateStore.RefreshAsync()` and
  `Reload()`.

#### Search box (**UI only**)

* `Render()` filters the currency table already loaded.

## 5.22 Add currency dialog (`Forms/AddCurrencyModal.cs`)

#### Currency dropdown (**UI only**)

* The list comes from `LiveApiRateService.LastAllRatesToBdt`, every currency the live API returned on its last fetch,
  minus the ones EdgeTrade already has.
* Picking one → `Prefill()` fills Name and Symbol from .NET's `RegionInfo` culture data and the rate from the API
  dictionary.

#### Add corridor

* **Wiring:** `btnAddCorridor_Click` (line 169) → `Submit()` (line 111).
* **UI checks:** **"Choose a currency to add."**, **"Enter a reference rate greater than zero."**
* **`AdminRepository.AddCurrency`** (server checks: a valid code, name and symbol required, rate > 0) runs a
  **transaction**:
  1. **R** `SELECT 1 FROM dbo.Currencies WHERE CurrencyCode = @Code;` → if found: **"Currency X already exists."**
  2. **W** `INSERT INTO dbo.Currencies (CurrencyCode, CurrencyName, Symbol, LastApiRateToBdt, IsActive) VALUES (…, 1);`
  3. **W** `INSERT INTO dbo.Wallets … SELECT u.UserId, @Code, 0, 0 FROM dbo.Users u WHERE NOT EXISTS (…);` gives
     every user a zero wallet.
  4. **W** `INSERT INTO dbo.CurrencyRateHistory (CurrencyCode, RateDate, RateToBdt) VALUES (@Code, today, @Rate);`
  5. **W** `INSERT INTO dbo.AuditLogs … 'Added currency corridor TRY (Turkish Lira) @ 2.448839 BDT', 'success'`
  6. Commit.
* **Then** `CurrencyCatalog.Reload()`, `AddedCode = code` and `OK`.
* **Errors:** `ArgumentException`, `InvalidOperationException`, and `SqlException` (**"Could not add the currency:
  …"**).

## 5.23 Moderation (`UserControls/ModerationView.cs`)

#### Search box (**reads the database**)

* `_search.TextChanged += delegate { Reload(); };` (line 36). Every keystroke reloads both grids (`GetAllUsers` +
  `GetAllActiveOrders`) and filters them in C# by name, username, email, pair or `#id`.

#### Freeze account / Unfreeze (in each trader row)

* **Wiring:** `_users.ButtonClick += Users_ButtonClick;` (line 50) → line 139. The command is `"freeze"` or
  `"unfreeze"`.
* **Steps:**
  1. Freezing asks first: `ConfirmModal` "…will be signed out of trading: they cannot log in, post or take ads until
     you unfreeze the account…". Unfreezing does not ask.
  2. `_admin.SetUserStatus(userId, "Suspended" or "Active", adminId)`:
     * changing your own account → **"You cannot change your own account status."**
     * **W** `UPDATE dbo.Users SET Status = @Status WHERE UserId = @UserId AND Role = 'Trader';`. If 0 rows change:
       **"Trader #x was not found."** Admins can never be frozen, because of the `Role = 'Trader'` condition.
     * **R** `SELECT Username FROM dbo.Users WHERE UserId = @UserId;`
     * **W** `AuditRepository.Log("Froze account @x", "error")` or "Reactivated account @x".
  3. The toast **"Name is now frozen."** / **"Name is active again."** and [REFRESH].
* **Transaction:** none. It is one UPDATE plus a best-effort log.
* **What the freeze actually does** (no extra code needed):
  * the order book query has `AND u.Status = 'Active'`, so their ads disappear for everyone;
  * `LoginForm.SignIn` checks `IsActive`, so their next login is refused;
  * `RequireActiveUser` in `CreateOrder` / `ExecuteTrade` blocks them even from screens that are still open.

#### Force-cancel & refund (in each ad row)

* **Wiring:** `_ads.ButtonClick += Ads_ButtonClick;` (line 64) → line 166.
* **Steps:**
  1. `ConfirmModal` "Cancel @mehedi's USD/BDT ad and refund 350.00 USD to their Available balance?"
  2. `_admin.ForceCancelOrder(orderId)` → a **transaction** running `MarketOrderRepository.CancelOrderInternal`. That
     is the same as the owner's cancel (row lock, `ReleaseEscrow` to the **ad owner**, `Status = 'Cancelled'`), but
     **without** the owner check. Because the signed-in user is not the owner, the audit line says **"Force-cancelled
     ad #x …"** with level `warning`.
  3. The toast **"Ad #x cancelled and 350.00 USD refunded."** and [REFRESH].

---

## 5.24 Quick map: every button → backend method → tables written

| Screen | Button / control | Backend method | Tables **written** | Transaction? |
|---|---|---|---|---|
| Login | Sign in | `UserRepository.Login` | — (read Users) | no |
| Login | Create an account → Create account | `UserRepository.Register` | Users, Wallets (×60), AuditLogs | **yes** |
| Shell | Refresh / 30 s timer | `LiveRateStore.RefreshAsync` → `LiveApiRateService.PersistRates`; trader: `CheckTargetWatchers` | Currencies, CurrencyRateHistory; TargetWatchers, AuditLogs when an alert fires | **yes** (rates) / no (watchers) |
| Shell | Sign out | — | — | — |
| Shell | Menu buttons | page `LoadData()` | — | no |
| Marketplace | Buy/Sell switch, currency chips/dropdown, Refresh | `GetSellOffers` / `GetBuyBids` / `GetAdvertiserStats` | — | no |
| Marketplace | + Post ad → Post sell/buy ad | `MarketOrderRepository.CreateSellOffer` / `CreateBuyBid` | Wallets (lock escrow), MarketOrders, AuditLogs | **yes** |
| Marketplace | Buy USD / Sell USD → Confirm | `MarketOrderRepository.ExecuteTrade` (opens a **held** trade) | Wallets (escrow hold), MarketOrders, Trades, AuditLogs | **yes** |
| My orders › Trades | Confirm payment received (seller) | `MarketOrderRepository.ConfirmPaymentReceived` | Trades, AuditLogs | **yes** |
| My orders › Trades | Details | `TradeRepository.GetTradeReceipt` | — | no |
| Approvals | Approve (held trade) | `AdminRepository.ApproveTrade` → `ApproveTradeCore` | Wallets, PlatformSettings, Trades, AuditLogs | **yes** |
| Approvals | Reject (held trade) | `AdminRepository.RejectTrade` → `RejectTradeCore` | Wallets, MarketOrders, Trades, AuditLogs | **yes** |
| Marketplace / My orders | Cancel / Cancel ad & release escrow | `MarketOrderRepository.CancelOrder` | Wallets (release escrow), MarketOrders, AuditLogs | **yes** |
| Wallets | Deposit → Submit request | `WalletRepository.SubmitDepositRequest` | DepositRequests, AuditLogs | **yes** |
| Wallets | Withdraw → Confirm withdrawal | `WalletRepository.Withdraw` | Wallets, Withdrawals, AuditLogs | **yes** |
| My orders / Analytics | Target watcher / Set target rate → Activate watcher | `MarketOrderRepository.CreateTargetWatcher` + `AuditRepository.Log` | TargetWatchers, AuditLogs | no |
| My orders | Remove (watcher) | `MarketOrderRepository.CancelTargetWatcher` | TargetWatchers | no |
| Ledger / Marketplace | Receipt | `TradeRepository.GetTradeReceipt` | — | no |
| Settings | Save profile / Use this currency | `UserRepository.UpdateUserPreferences` (+ audit for the currency change) | Users, Wallets (EnsureWallet), AuditLogs | **yes** |
| Settings | Change password | `UserRepository.ChangePassword` + `AuditRepository.Log` | Users, AuditLogs | no (single UPDATE) |
| Admin dashboard | Refresh | `GetDashboardStats` and others | — | no |
| Approvals | Approve | `AdminRepository.ApproveDepositRequest` | DepositRequests, Wallets, AuditLogs | **yes** |
| Approvals | Reject | `AdminRepository.RejectDepositRequest` | DepositRequests, AuditLogs | **yes** |
| Market config | Sliders (on release) | `AdminRepository.UpdatePlatformSettings` + audit | PlatformSettings, AuditLogs | no (single UPDATE) |
| Market config | Disable / Enable | `AdminRepository.SetCurrencyActive` | Currencies, Wallets (enable), AuditLogs | **yes** |
| Market config | + Add currency → Add corridor | `AdminRepository.AddCurrency` | Currencies, Wallets, CurrencyRateHistory, AuditLogs | **yes** |
| Moderation | Freeze / Unfreeze | `AdminRepository.SetUserStatus` + audit | Users, AuditLogs | no (single UPDATE) |
| Moderation | Force-cancel & refund | `AdminRepository.ForceCancelOrder` → `CancelOrderInternal` | Wallets, MarketOrders, AuditLogs | **yes** |
| Any dialog | Cancel / ✕ / Esc / Done / Copy receipt / Show / Max / Use API rate / ⇄ / filters / tabs | — | — | — (**UI only**) |

---

# SECTION 6 — Held-Trade Workflow (seller confirmation + admin approval)

## 6.1 The rule in one sentence

**Taking an ad never moves money.** The buyer's payment and the seller's currency are **held by EdgeTrade** (in
escrow) until the **seller confirms** the payment arrived, and then **only an admin** can approve the release. An admin
can also reject the trade, which refunds everyone.

## 6.2 The four statuses (`Models/TradeStatus.cs`, `Trades.Status`)

```mermaid
stateDiagram-v2
    [*] --> AwaitingSeller: buyer/taker clicks Confirm<br/>ExecuteTrade — funds HELD
    AwaitingSeller --> AwaitingAdmin: seller clicks Confirm payment received<br/>ConfirmPaymentReceived
    AwaitingAdmin --> Completed: admin clicks Approve<br/>ApproveTrade — funds RELEASED, fee collected
    AwaitingSeller --> Rejected: admin clicks Reject<br/>RejectTrade — everything refunded
    AwaitingAdmin --> Rejected: admin clicks Reject
    Completed --> [*]
    Rejected --> [*]
```

| Status | Who acts next | Money |
|---|---|---|
| `AwaitingSeller` | the **seller** confirms the payment arrived (or an admin rejects) | held: buyer's payment + seller's currency are in escrow |
| `AwaitingAdmin` | an **admin** approves or rejects | still held |
| `Completed` | — | released: buyer got the currency, seller got the payment minus the 0.50% fee, fee in the treasury |
| `Rejected` | — | refunded: every held amount back with its owner (or back on the ad) |

`TradeStatus` is a `static class` with the four `const string` values plus two helpers: `IsPending(status)` (true for
the two Awaiting states) and `Label(status)` ("Awaiting seller", …). The database enforces the same four values with
`CHECK (Status IN ('AwaitingSeller','AwaitingAdmin','Completed','Rejected'))`.

## 6.3 Who holds what, at each step

Example: rafiq buys 100 USD from Mehedi's sell ad at 125.01 BDT (total 12,501 BDT, fee 62.505 BDT).

| Step | rafiq (buyer) | mehedi (seller) | Ad | Treasury |
|---|---|---|---|---|
| Before | Available 285,000 BDT | 450 USD in escrow (backing the ad) | 450 left | — |
| **Open** (`ExecuteTrade`) | Available −12,501 → **Escrow +12,501 BDT (held)** | 100 of his escrowed USD now **reserved for the trade** | 350 left | — |
| **Seller confirms** | unchanged | unchanged | unchanged | — |
| **Admin approves** | Escrow −12,501 BDT; **Available +100 USD** | Escrow −100 USD; **Available +12,438.495 BDT** | unchanged | **+62.505 BDT** |
| *or* **Admin rejects** | Escrow −12,501 → **Available +12,501 BDT** (refund) | his 100 USD goes **back onto the ad** | 450 left again | — |

For a **buy ad** (someone sells *into* a buyer's bid) the roles flip: the taker is the seller, whose currency goes into
escrow at opening, and the maker's already-escrowed payment is reserved for the trade.

**Accounting rule (tested):** at every moment, each wallet's `EscrowLockedBalance` equals the escrow of its owner's
open ads **plus** the funds held by its owner's pending trades. The test harness checked this after every step of
every scenario.

## 6.4 The code, method by method

| Step | UI (who clicks what) | Backend method | Guards (all inside one `SqlTransaction`, row locked with `UPDLOCK`) |
|---|---|---|---|
| Open | Marketplace → **Buy/Sell** → **Confirm purchase/sale** (`TakeOrderModalBase.Execute`) | `MarketOrderRepository.ExecuteTrade` | no self-trade (`SelfTradeException`); account active; quantity within limits; price inside the ±5% band; enough Available balance to hold (`InsufficientAvailableFundsException`) |
| Confirm | Seller: **My orders › Trades › Confirm payment received** (`MyOrdersView.ConfirmPayment`) | `MarketOrderRepository.ConfirmPaymentReceived` | caller must be the trade's seller (`UnauthorizedAccessException`); status must be `AwaitingSeller` |
| Approve | Admin: **Approvals › P2P trades held by EdgeTrade › Approve** (`ApprovalsView.Trades_ButtonClick`) | `AdminRepository.ApproveTrade` → `MarketOrderRepository.ApproveTradeCore` | status must be `AwaitingAdmin`, i.e. the seller has confirmed. An `AwaitingSeller` trade shows **no Approve button**, and the server refuses anyway. |
| Reject | Admin: **Approvals › … › Reject** | `AdminRepository.RejectTrade` → `MarketOrderRepository.RejectTradeCore` | status must be `AwaitingSeller` or `AwaitingAdmin` |

Supporting pieces:

* `LoadTradeForUpdate` (`SELECT … FROM dbo.Trades WITH (UPDLOCK, ROWLOCK) …`) locks the trade row, so two admins
  cannot approve and reject the same trade at the same time.
* `MarkTradeReviewed` stamps `Status`, `ReviewedByAdminId`, `ReviewedAt` and `AdminNote`.
* `Trades.OrderEscrowUsed` records exactly how much of the ad's escrow the trade reserved, so a rejection can put back
  the same amount.
* If the ad was **cancelled** while a trade on it was held, cancelling releases only the ad's *unreserved* escrow; a
  later rejection returns the reserved part straight to the maker's Available balance.

## 6.5 What changed on screen

| Screen | Change |
|---|---|
| Buy/Sell dialog | gold note: "Your payment is held by EdgeTrade, not sent yet…" |
| Marketplace | toast after taking an ad: "Trade T-00008 opened — funds are held by EdgeTrade…"; receipt marked **P2P TRADE ON HOLD** |
| My orders | new **Trades (n)** tab with a card per trade; the seller gets **Confirm payment received** |
| Sidebar | the **My orders** badge includes trades waiting for your confirmation (coral), plus a warning toast when a new one arrives |
| Approvals (admin) | new **P2P trades held by EdgeTrade** grid above the deposits, with Approve (only after seller confirmation) and Reject |
| Admin sidebar / dashboard | the Approvals badge and the **Pending approvals** KPI count deposits plus trades ready for release |
| Ledger / receipts | trade status shown: *Awaiting seller*, *Awaiting admin*, *Settled*, *Rejected* |
| Statistics | volume, trade counts, corridors and advertiser trade counts count **only completed** trades |

## 6.6 Viva-ready explanation

> "In real P2P trading the buyer pays first and the seller has to check the money actually arrived. So in EdgeTrade,
> taking an ad only *holds* both sides' funds in escrow; the trade starts as *AwaitingSeller*. The seller confirms
> receipt, which moves it to *AwaitingAdmin*, and only an admin can release it. Each step is one SQL transaction with a
> row lock, and the server checks who is allowed to do what, so nobody can skip a step or do it twice. If anything is
> wrong, the admin rejects the trade and every held amount goes back to its owner."
