# CLAUDE.md — EdgeTrade (P2P Foreign Exchange Marketplace)

## 1. Environment & Technical Constraints
- **Project:** EdgeTrade — Peer-to-Peer (P2P) Foreign Exchange Marketplace
- **Target Framework:** .NET Framework 4.8 (Strictly C# 7.3 syntax: traditional block namespaces, NO file-scoped namespaces, NO nullable annotations `?`, NO `record` types).
- **Database:** SQL Server LocalDB (`(localdb)\MSSQLLocalDB`), Database: `EdgeTradeDB`, Data Access: Pure ADO.NET (`System.Data.SqlClient` + `System.Configuration`). Do NOT use Entity Framework or extra NuGet packages.
- **Built-in Libraries Only:** Use `System.Net.Http`, `System.Web.Extensions` (`JavaScriptSerializer`), and `System.Security.Cryptography`.

## 2. Architecture & Folder Structure
- `Models/` — `User` (`Trader`, `Admin` with polymorphic `CreateDashboard()`), `CurrencyWallet`, `MarketOrder` (`SellOfferOrder`, `BuyBidOrder`), custom exceptions (`InsufficientAvailableFundsException`, `PriceBandViolationException`, `SelfTradeException`)
- `Data/` — `DbHelper.cs`, `UserRepository.cs`, `WalletRepository.cs`, `MarketOrderRepository.cs`, `TradeRepository.cs`, `AdminRepository.cs`, `AuditRepository.cs` (admin activity feed), `RateHistoryRepository.cs` (daily rate snapshots)
- `Services/` — `IExchangeRateProvider`, `LiveApiRateService` (`https://open.er-api.com/v6/latest/USD`), `OfflineMockRateService`, `LiveRateStore` (app-wide rate cache + `RatesUpdated`), `CurrencyCatalog` (cached names/symbols of the 60 active currencies)
- `Utils/` — `PasswordHasher.cs` (SHA-256), `Session.cs`, `CurrencyConverter.cs`, `Validator.cs`, `Theme.cs` (palette, fonts, DPI scaling, icons), `DpiAwareness.cs`
- `Controls/` — reusable themed, DPI-scaled controls built in code: layout (`StackPanel`, `RowPanel`, `WrapGrid`, `ScrollPage`, `TextBlock`), `RoundedPanel`, `FlatButton`, inputs (`ThemedTextBox`, searchable `ThemedDropDown`, `SegmentedSwitch`, `ToggleSwitch`, `ThemedSlider`), `ThemedGrid`, visuals (`TickerStrip`, `LineChart`, `StatusPill`, `SplitBar`, `NavButton`, `LogoBox`), `Toaster`, `Ui` factory
- `Assets/` — `Logo.png` (cropped EdgeTrade logo) and `EdgeTrade.ico`, embedded resources
- `Forms/` — `SplashForm`, `LoginForm`, `ShellFormBase` → `TraderShellForm` / `AdminShellForm`, and dialogs on `ModalBase` (`RegisterForm`, `PostAdModal` — one Binance-style Buy/Sell switch replaces separate post-sell/post-buy dialogs, `TakeOrderModalBase` → `BuyFromSellerModal` / `SellToBuyerModal`, `DepositRequestModal`, `WithdrawModal`, `TargetOrderModal`, `ReceiptModal`, `AddCurrencyModal`, `ConfirmModal`)
- `UserControls/` — pages on `ViewBase`: `MarketplaceView` (Binance-style Buy | Sell switch only), `WalletsView`, `MyOrdersView`, `AnalyticsView`, `LedgerView`, `UserSettingsView`, `AdminDashboardView`, `ApprovalsView`, `MarketConfigView`, `ModerationView`
- UI is built in code (the `.Designer.cs` files are minimal stubs) so every size goes through `Theme.S(px)` and fonts through `Theme` (Segoe UI Variable for text, Cascadia Mono for numbers, Segoe Fluent Icons for icons).

## 3. Core Domain Rules
1. **Per-User `BaseCurrency` (Marketplace Pricing Currency):**
   - Chosen during `RegisterForm` (`cmbBaseCurrency`) and editable anytime in `UserSettingsView`.
   - Stored in `dbo.Users.BaseCurrency` (FK -> `dbo.Currencies.CurrencyCode`, default `'BDT'`).
   - Acts as the **pricing (quote) currency** in `MarketplaceView`: Seller Rates (Asks) and Buyer Rates (Bids) are filtered by `QuoteCurrency = Session.CurrentUser.BaseCurrency`, and live benchmark rates calculate as `TargetRateToBdt / BaseRateToBdt`.
2. **Escrow & Atomic Settlement:**
   - `SellOffer` locks `BaseCurrency` quantity in `Wallets.EscrowLockedBalance`; `BuyBid` locks `QuoteCurrency` (`Quantity * OfferedRate`).
   - Trades run inside an atomic `SqlTransaction`, enforcing `BuyerUserId != SellerUserId`, `±5.00%` live API price-band validation, and a `0.50%` platform fee credited to `PlatformSettings.TotalEarnedFeesBdt`.

## 4. OOP2 Conventions & UI Palette
- Use `{ get; private set; }` on encapsulated domain properties and `readonly` on constructor-assigned immutable fields.
- **Violet Dusk Theme** (use `Utils/Theme.cs`, never hard-code colors): deep violet surfaces instead of black — Background `#1B1030`, Chrome (ribbon/status/title) `#150C27`, Panel/Card `#24163F`, Elevated `#30205A`, Input `#1D1236`, Border `#3F2C68`; text Near-white `#F8F3FF`, Muted `#B3A3D6`; brand Violet `#C549FF` (CTA, dark text `#1A0B2E`), Lavender `#EBBFFF`, Deep Purple `#380052`, Magenta `#E2449F`; light semantic accents Buy mint `#34E0A1`, Sell coral `#FF6B93`, Escrow gold `#FFD54F`, Offline amber `#FFB547`. The logo sits on a light lavender tile `#F6EEFF`.
- **DPI:** `DpiAwareness.Enable()` must be the first line of `Main` (before anything touches GDI+ or `Theme`); size pixels with `Theme.S()` and give native TextBoxes `Theme.Native(font)`.

## 5. Git Collaboration Rules
- Never commit directly to `main` during feature work; verify `git branch --show-current` is a `feature/*` branch first.
- Only create/modify files assigned to the current task; never touch the partner's `.Designer.cs` or `.resx` files.
- Insert `<Compile Include="..." />` entries alphabetically in `EdgeTrade.csproj` to minimize merge conflicts.