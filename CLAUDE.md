# CLAUDE.md — EdgeTrade (P2P Foreign Exchange Marketplace)

## 1. Environment & Technical Constraints
- **Project:** EdgeTrade — Peer-to-Peer (P2P) Foreign Exchange Marketplace, a Windows Forms desktop app.
- **Target Framework:** .NET Framework 4.8 (strictly C# 7.3 syntax: traditional block namespaces, NO file-scoped namespaces, NO nullable annotations `?`, NO `record` types).
- **Database:** SQL Server LocalDB (`(localdb)\MSSQLLocalDB`), database `EdgeTradeDB`, created and reset by `database/setup.sql`. Connection string name `EdgeTradeDB` in `App.config`.
- **Data access:** pure ADO.NET (`System.Data.SqlClient` + `System.Configuration`). Do NOT use Entity Framework or any NuGet package.
- **Built-in libraries only:** `System.Net.Http`, `System.Web.Extensions` (`JavaScriptSerializer`), `System.Security.Cryptography`, `System.Windows.Forms.DataVisualization` (Chart control).

## 2. Architecture & Folder Structure
Namespace root `EdgeTrade`; one sub-namespace per folder.
- `Models/` — `User` (abstract) → `Trader` / `Admin` with polymorphic `CreateDashboard()`; `Order` (abstract) → `SellOrder` / `BuyOrder` (`Side`, `EscrowCurrency`, `EscrowFor()`, `TakerCurrency`, `TakerPays()`, `TotalFor()`, factory `FromRow()`); `Exceptions.cs` (`InsufficientFundsException`, `PriceBandException`, `SelfTradeException`).
- `Data/` — `Db.cs` (the only class that opens connections: `P`, `Query`, `Execute`, `Scalar`, `RunInTransaction`) and one repository per area: `UserRepository`, `CurrencyRepository`, `WalletRepository`, `OrderRepository`, `TradeRepository`, `AdminRepository`, `RateHistoryRepository`.
- `Services/` — `IRateProvider`, `LiveRateService` (`https://open.er-api.com/v6/latest/USD`), `OfflineRateService` (rates saved in the database), `Rates` (static cache with `RefreshAsync`, `ToBdt`, `Price`).
- `Utils/` — `AppColors`, `PasswordHasher` (SHA-256), `Session`, `Validator`, `StatusStyle`, `Shapes`, `DarkScrollBars`.
- `Controls/` — Toolbox controls: `GradientPanel : Panel`, `MenuButton : Button` (gradient tab when `Selected`), `ThemedGrid : DataGridView` (DPI-scaled rows, dark scroll bars).
- `Forms/` — every window and page is a designer form (`.cs` + `.Designer.cs` + `.resx`):
  - windows: `SplashForm` (animated coin, loads rates), `LoginForm`, `RegisterForm`, `TraderForm`, `AdminForm`;
  - trader pages (`UserControl`): `MarketplacePage`, `WalletsPage`, `MyOrdersPage`, `AnalyticsPage`, `HistoryPage`, `SettingsPage`;
  - admin pages (`UserControl`): `DashboardPage`, `ApprovalsPage`, `UsersPage`, `MarketSettingsPage`;
  - dialogs (`ShowDialog` + `DialogResult`): `PostAdForm`, `TakeAdForm`, `DepositForm`, `WithdrawForm`.
- `Assets/` and `Properties/Resources.resx` — `Logo.png` and `EdgeTrade.ico`, embedded resources.
- `database/setup.sql` — creates the database, tables and demo data.
- `docs/` — `Project_Report.docx/.pdf`, `EdgeTrade_Defense_Guideline.md`, `diagrams/` (`Schema_Diagram.png`, `UI_Navigation_Diagram.png`), `screenshots/` (used by `README.md`, which stays at the root).

## 3. UI Rules
- Build every screen in the Visual Studio designer. Layout lives in `InitializeComponent()`; each button is wired there (`btnX.Click += new System.EventHandler(this.btnX_Click)`) to one `btnX_Click` handler in the `.cs` file.
- A handler checks the input, calls ONE repository method, and shows errors in the form's red `lblError` label (or a `MessageBox` for confirmations).
- Main windows swap pages into `pnlContent` with `ShowPage(page, menuButton)`.
- Grids use `AutoGenerateColumns = false` with designed columns bound by `DataPropertyName`; status colours come from `StatusStyle.Apply` in `CellFormatting`.
- DPI: `app.manifest` declares `dpiAware`; every form uses `AutoScaleMode.Dpi` with `AutoScaleDimensions (96, 96)`. Do not set a form's `Font` before its controls are added in the designer file.
- In label/button text, write `&` as `&&` (or set `UseMnemonic = false`).

## 4. Core Domain Rules
1. **Rates:** every rate is stored as BDT per 1 unit (`Currencies.RateToBdt`). Price of A in B = `RateToBdt(A) / RateToBdt(B)` (`Rates.Price`, `CurrencyRepository.GetLiveRate`). Rates refresh at start-up (splash) and on **Refresh rates / Refresh from API**; each live refresh also upserts today's `RateHistory` row.
2. **Per-user pricing currency (`Users.BaseCurrency`):** chosen at registration, changeable in Settings. The marketplace shows only ads with `PriceCurrency = BaseCurrency`; wallet values and charts are converted into it.
3. **Escrow:** a Sell ad locks the currency it sells; a Buy ad locks `Quantity × Price` of the price currency (`WalletRepository.Lock`, a guarded `UPDATE … WHERE AvailableBalance >= @Amount`). Cancelling releases it.
4. **Held trades:** taking an ad locks the taker's side and opens a trade as `AwaitingSeller` → the seller confirms (`AwaitingAdmin`) → an admin approves (`Completed`: both sides paid from escrow, fee collected) or rejects (`Rejected`: both refunded; the ad's quantity is not restored).
   - **bKash trades** (`Trades.PaymentMethod = 'bKash'`, only when taking a Sell ad priced in BDT whose seller saved a `Users.BkashNumber` in Settings): the buyer's wallet is not touched. `TakeAdForm` shows the seller's number. `TakeAdForm` requires `BkashTrxId` (10 characters, unique) before the trade can open. The statuses are the same as above; when the seller confirms, `ConfirmPayment` locks only the fee from their BDT wallet; approve pays the buyer the currency and collects the fee; reject returns the seller's currency and fee.
5. **Market settings (`Settings`, one row):** price band (default ±5%, checked when an ad is posted) and fee (default 0.50%, paid by the seller, added to `FeesEarnedBdt` in BDT on approval).
6. Every multi-row money change runs inside `Db.RunInTransaction`; rows that two users could change at once are read `WITH (UPDLOCK)`; `BuyerId <> SellerId` is enforced in code (`SelfTradeException`) and by a `CHECK`.
7. Money is `decimal` / `DECIMAL(18,6)` (quantities `DECIMAL(18,4)`); input allows at most 2 decimals for amounts and 4 for prices (`Validator.TryReadAmount`).

## 5. OOP2 Conventions & Palette
- Use `{ get; private set; }` on domain properties and `readonly` on fields assigned once.
- Every query uses `@parameters` via `Db.P(...)`; never concatenate user input into SQL.
- **Violet Dusk theme** (`Utils/AppColors.cs` for colours set in code; the designer holds the rest): Background `#1B1030`, Chrome `#150C27`, Card `#24163F`, Elevated `#30205A`, Input `#1D1236`, Border `#3F2C68`; text `#F8F3FF`, muted `#B3A3D6`; Violet `#C549FF` (CTA, dark text `#1A0B2E`), Lavender `#EBBFFF`; Buy mint `#34E0A1`, Sell coral `#FF6B93`, Escrow gold `#FFD54F`, Offline amber `#FFB547`. The logo sits on a light lavender tile `#F6EEFF`.

## 6. Git Collaboration Rules
- Never commit directly to `main` during feature work; verify `git branch --show-current` is a `feature/*` branch first.
- Only create/modify files assigned to the current task; change a form's layout through the designer rather than hand-editing a partner's `.Designer.cs` or `.resx`.
- Insert `<Compile Include="..." />` entries alphabetically in `EdgeTrade.csproj` to minimize merge conflicts.
