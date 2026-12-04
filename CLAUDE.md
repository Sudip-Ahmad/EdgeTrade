# CLAUDE.md — EdgeTrade (P2P Foreign Exchange Marketplace)

## 1. Environment & Technical Constraints
- **Project:** EdgeTrade — Peer-to-Peer (P2P) Foreign Exchange Marketplace
- **Target Framework:** .NET Framework 4.8 (Strictly C# 7.3 syntax: traditional block namespaces, NO file-scoped namespaces, NO nullable annotations `?`, NO `record` types).
- **Database:** SQL Server LocalDB (`(localdb)\MSSQLLocalDB`), Database: `EdgeTradeDB`, Data Access: Pure ADO.NET (`System.Data.SqlClient` + `System.Configuration`). Do NOT use Entity Framework or extra NuGet packages.
- **Built-in Libraries Only:** Use `System.Net.Http`, `System.Web.Extensions` (`JavaScriptSerializer`), and `System.Security.Cryptography`.

## 2. Architecture & Folder Structure
- `Models/` — `User` (`Trader`, `Admin` with polymorphic `CreateDashboard()`), `CurrencyWallet`, `MarketOrder` (`SellOfferOrder`, `BuyBidOrder`), custom exceptions (`InsufficientAvailableFundsException`, `PriceBandViolationException`, `SelfTradeException`)
- `Data/` — `DbHelper.cs`, `UserRepository.cs`, `WalletRepository.cs`, `MarketOrderRepository.cs`, `TradeRepository.cs`, `AdminRepository.cs`
- `Services/` — `IExchangeRateProvider`, `LiveApiRateService` (`https://open.er-api.com/v6/latest/USD`), `OfflineMockRateService`
- `Utils/` — `PasswordHasher.cs` (SHA-256), `Session.cs`, `CurrencyConverter.cs`, `Validator.cs`
- `Forms/` — `SplashForm`, `LoginForm`, `RegisterForm`, `TraderShellForm`, `AdminShellForm`, and modal dialogs (`BuyFromSellerModal`, `SellToBuyerModal`, `CreateSellModal`, `CreateBuyBidModal`, `DepositRequestModal`, `WithdrawModal`, `TargetOrderModal`, `ReceiptModal`, `AddCurrencyModal`)
- `UserControls/` — `MarketplaceView`, `WalletsView`, `MyOrdersView`, `AnalyticsView`, `LedgerView`, `UserSettingsView`, `AdminDashboardView`, `ApprovalsView`, `MarketConfigView`, `ModerationView`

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
- **Violet Theme** (use `Utils/Theme.cs`, don't hard-code new colors): base palette Violet `#C549FF`, Deep Purple `#380052`, Lavender `#EBBFFF`, Black `#000000`. Roles: Background `#000000`, Panel `#1C0029` (Deep Purple + Black), Input/Card `#380052`, Border `#5B127D` (Deep Purple + 25% Violet), Accent/CTA `#C549FF` (black text), Text `#EBBFFF`, Muted `#9260A9` (Lavender + Deep Purple). Semantic accents only: Ask Green `#0ECB81`, Bid Red `#F6465D`, Offline Amber `#F0B90B`.

## 5. Git Collaboration Rules
- Never commit directly to `main` during feature work; verify `git branch --show-current` is a `feature/*` branch first.
- Only create/modify files assigned to the current task; never touch the partner's `.Designer.cs` or `.resx` files.
- Insert `<Compile Include="..." />` entries alphabetically in `EdgeTrade.csproj` to minimize merge conflicts.