# EdgeTrade

A P2P foreign exchange marketplace in plain Windows Forms (.NET Framework 4.8, C# 7.3, ADO.NET, SQL Server LocalDB).
Every screen is a normal Windows Forms designer form, so double-clicking any button in Visual Studio leads straight to the code it runs.

## Team

| Name | ID | Main work | Contribution |
|---|---|---|---|
| Sudip Ahmad | 25-63617-3 | Core app, escrow, live rates, analytics, admin pages | __% |
| Maruf Ahmed | 25-63699-3 | bKash payment: screens, checks and database rules | __% |

## Features

### Sign in and register

The splash screen loads the live exchange rates, then the login window opens. A new trader picks their own pricing currency when registering.

<img src="docs/screenshots/02-login.png" alt="Login window with live rates" width="720">

<img src="docs/screenshots/01-splash.png" alt="Splash screen" width="340"> <img src="docs/screenshots/03-register.png" alt="Register window" width="300">

### P2P marketplace

Traders browse Buy and Sell ads and see how far each price is from the live rate. They can search by trader or currency, and filter by currency, trader experience, distance from the live rate and minimum amount. They can post their own ad within the allowed price band.

<img src="docs/screenshots/04-marketplace-buy.png" alt="Marketplace, buying" width="720">

<img src="docs/screenshots/21-marketplace-filters.png" alt="Search and filters in use" width="720">

<img src="docs/screenshots/05-marketplace-sell.png" alt="Marketplace, selling" width="720">

### Post an ad, or take one (wallet or bKash)

<img src="docs/screenshots/06-post-ad.png" alt="Post an ad" width="270"> <img src="docs/screenshots/07-take-ad-wallet.png" alt="Take an ad, paying from the wallet" width="270"> <img src="docs/screenshots/08-take-ad-bkash.png" alt="Take an ad, paying by bKash" width="230">

### Wallets with escrow

One wallet per currency. Money locked by ads and open trades is shown separately as escrow. Deposits need an admin's approval.

<img src="docs/screenshots/09-wallets.png" alt="Wallets page" width="720">

<img src="docs/screenshots/10-deposit.png" alt="Deposit request" width="300"> <img src="docs/screenshots/11-withdraw.png" alt="Withdraw" width="300">

### My orders and trades

Traders cancel their ads here, and sellers confirm that a payment arrived.

<img src="docs/screenshots/12-my-orders-and-trades.png" alt="My orders and trades page" width="720">

### Analytics

A 7- or 30-day rate chart, a currency converter and a cross-rate matrix.

<img src="docs/screenshots/13-analytics-chart.png" alt="Rate chart" width="720">

<img src="docs/screenshots/14-analytics-converter-matrix.png" alt="Currency converter and cross-rate matrix" width="720">

### History and settings

<img src="docs/screenshots/15-history.png" alt="History page" width="720">

<img src="docs/screenshots/16-trader-settings.png" alt="Trader settings page" width="720">

### Admin side

Admins see the platform totals, approve or reject trades and deposits, freeze or unfreeze users, and set the price band and the fee.

<img src="docs/screenshots/17-admin-dashboard.png" alt="Admin dashboard" width="720">

<img src="docs/screenshots/18-admin-approvals.png" alt="Approvals page" width="720">

<img src="docs/screenshots/19-admin-users.png" alt="Users page" width="720">

<img src="docs/screenshots/20-admin-market-settings.png" alt="Market settings page" width="720">

## Diagrams

**UI navigation**

<img src="docs/diagrams/ui-navigation-diagram.png" alt="UI navigation diagram" width="720">

**SQL schema**

<img src="docs/diagrams/schema-diagram.png" alt="SQL schema diagram" width="720">

## Run it

1. Open `database/setup.sql` in Visual Studio (or SSMS), connect to `(localdb)\MSSQLLocalDB` and run it.
   It creates the database `EdgeTradeDB` with demo data. Run it again any time to reset.
2. Open `EdgeTrade.sln` and press **F5**.
3. Sign in. Every demo account has the password `1234`:
   - `admin` (admin)
   - `rafiq`, `tanvir`, `nusrat`, `farhana`, `mehedi`, `arif` (traders)

## Documents

| File | What it is |
|---|---|
| [`docs/Project_Report.pdf`](docs/Project_Report.pdf) | The project report ([Word version](docs/Project_Report.docx)) |
| [`docs/diagrams/ui-navigation-diagram.png`](docs/diagrams/ui-navigation-diagram.png) | UI navigation diagram |
| [`docs/diagrams/schema-diagram.png`](docs/diagrams/schema-diagram.png) | SQL schema diagram |
| [`docs/screenshots/`](docs/screenshots) | A picture of every screen |
| [`docs/EdgeTrade_Defense_Guideline.md`](docs/EdgeTrade_Defense_Guideline.md) | How the code works, step by step |
| [`database/setup.sql`](database/setup.sql) | Creates the database, all tables and the demo data |

## Where things are

| Folder | What it holds |
|---|---|
| `Controls/` | Three Toolbox controls: `GradientPanel` (gradient background with optional glow), `MenuButton` (sidebar button with the gradient tab when `Selected`) and `ThemedGrid` (a `DataGridView` whose rows scale with the screen DPI). |
| `Forms/` | Every window and page. Double-click a file to open the designer; double-click a button to reach its `btn..._Click` code. |
| `Data/` | All SQL. `Db.cs` runs queries; one repository per area (users, wallets, orders, trades, admin, currencies, rate history). |
| `Models/` | `User` → `Trader` / `Admin`, `Order` → `SellOrder` / `BuyOrder`, and the three custom exceptions. |
| `Services/` | Live exchange rates: `IRateProvider`, `LiveRateService` (internet), `OfflineRateService` (saved rates), `Rates`. |
| `Utils/` | Password hashing, the signed-in user (`Session`), input checks (`Validator`), colours. |

**Main windows** (`TraderForm`, `AdminForm`) have a menu on the left. Each menu button shows a page (a `UserControl`) in the content area:

- Trader: `MarketplacePage`, `WalletsPage`, `MyOrdersPage`, `AnalyticsPage`, `HistoryPage`, `SettingsPage`
- Admin: `DashboardPage`, `ApprovalsPage`, `UsersPage`, `MarketSettingsPage`

**Analytics:** `AnalyticsPage` uses the Toolbox **Chart** control (`System.Windows.Forms.DataVisualization`, part of .NET Framework) to draw a 7- or 30-day rate chart from `dbo.RateHistory`, with a currency converter and a cross-rate matrix. Every live rate refresh saves today's rate into `RateHistory`, so the chart keeps growing.

**Splash screen:** `SplashForm` opens first. A Toolbox `Timer` ticks about 60 times a second; each tick turns the coin logo, moves the progress bar and calls `Invalidate()`, and the form's `Paint` event draws the frame. It closes by itself once the live rates are loaded.

**Pop-up windows:** `RegisterForm`, `PostAdForm`, `TakeAdForm`, `DepositForm`, `WithdrawForm`.

## How a trade works

1. **Post an ad.** The price must be within the band (default ±5%) of the live rate. The ad's money is locked in escrow.
2. **Someone takes it.** Both sides' money is held by EdgeTrade. Status: *Awaiting seller*.
3. **The seller confirms** the payment arrived (My orders & trades → Confirm payment received). Status: *Awaiting admin*.
4. **An admin approves** (Approvals). The buyer gets the currency and the seller gets the money minus the 0.50% fee. Status: *Completed*.
   The admin can also **reject** it; everyone gets their money back. Status: *Rejected*.

**Paying by bKash instead of the wallet.** When buying from an ad priced in BDT, the buyer can choose **Pay with: bKash**.
The window shows the bKash number the seller saved in **Settings**; sellers without a number can only be paid from the wallet.
They pay the seller first and must enter the 10-character transaction ID in the same window, or the trade cannot be opened.
Nothing is taken from their wallet; only the seller's currency is held. The seller sees the ID, checks it and confirms, and
the admin approves as usual. The seller's 0.50% fee is held from their BDT wallet when they confirm, because the payment itself never passes through EdgeTrade.

## Security

- Passwords are stored only as SHA-256 hashes.
- Every query uses `@parameters` (see `Data/Db.cs`), so typing `' OR 1=1 --` at sign-in does nothing.
- Every money movement runs in one SQL transaction: it either fully happens or is fully undone.
