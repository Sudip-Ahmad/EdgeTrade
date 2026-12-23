# EdgeTrade

A P2P foreign exchange marketplace in plain Windows Forms (.NET Framework 4.8, C# 7.3, ADO.NET, SQL Server LocalDB).
Every screen is a normal Windows Forms designer form, so double-clicking any button in Visual Studio leads straight to the code it runs.

## Run it

1. Open `setup.sql` in Visual Studio (or SSMS), connect to `(localdb)\MSSQLLocalDB` and run it.
   It creates the database `EdgeTradeDB` with demo data. Run it again any time to reset.
2. Open `EdgeTrade.sln` and press **F5**.
3. Sign in. Every demo account has the password `1234`:
   - `admin` (admin)
   - `rafiq`, `tanvir`, `nusrat`, `farhana`, `mehedi`, `arif` (traders)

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
