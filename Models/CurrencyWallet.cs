using System;

namespace EdgeTrade.Models
{
    /// <summary>
    /// One user's balance in one currency. Funds are split between what can be
    /// spent (Available) and what is locked behind open orders (EscrowLocked).
    /// The database is the source of truth; these methods keep an in-memory copy
    /// consistent with the same rules.
    /// </summary>
    public class CurrencyWallet
    {
        private readonly int _walletId;
        private readonly int _userId;
        private readonly string _currencyCode;

        public CurrencyWallet(int walletId, int userId, string currencyCode,
                              decimal availableBalance, decimal escrowLockedBalance, DateTime updatedAt)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
            {
                throw new ArgumentException("Currency code is required.", "currencyCode");
            }
            if (availableBalance < 0m)
            {
                throw new ArgumentOutOfRangeException("availableBalance", "Balance cannot be negative.");
            }
            if (escrowLockedBalance < 0m)
            {
                throw new ArgumentOutOfRangeException("escrowLockedBalance", "Escrow cannot be negative.");
            }

            _walletId = walletId;
            _userId = userId;
            _currencyCode = currencyCode.Trim().ToUpperInvariant();
            AvailableBalance = availableBalance;
            EscrowLockedBalance = escrowLockedBalance;
            UpdatedAt = updatedAt;
        }

        public int WalletId
        {
            get { return _walletId; }
        }

        public int UserId
        {
            get { return _userId; }
        }

        public string CurrencyCode
        {
            get { return _currencyCode; }
        }

        public decimal AvailableBalance { get; private set; }

        public decimal EscrowLockedBalance { get; private set; }

        public DateTime UpdatedAt { get; private set; }

        public decimal TotalBalance
        {
            get { return AvailableBalance + EscrowLockedBalance; }
        }

        public bool CanSpend(decimal amount)
        {
            return amount > 0m && AvailableBalance >= amount;
        }

        public void Credit(decimal amount)
        {
            RequirePositive(amount);
            AvailableBalance += amount;
            Touch();
        }

        public void Debit(decimal amount)
        {
            RequirePositive(amount);
            if (AvailableBalance < amount)
            {
                throw new InsufficientAvailableFundsException(_currencyCode, amount, AvailableBalance);
            }
            AvailableBalance -= amount;
            Touch();
        }

        public void LockEscrow(decimal amount)
        {
            RequirePositive(amount);
            if (AvailableBalance < amount)
            {
                throw new InsufficientAvailableFundsException(_currencyCode, amount, AvailableBalance);
            }
            AvailableBalance -= amount;
            EscrowLockedBalance += amount;
            Touch();
        }

        public void ReleaseEscrow(decimal amount)
        {
            RequirePositive(amount);
            RequireEscrow(amount);
            EscrowLockedBalance -= amount;
            AvailableBalance += amount;
            Touch();
        }

        /// <summary>Removes escrowed funds that were paid out to a counterparty.</summary>
        public void ConsumeEscrow(decimal amount)
        {
            RequirePositive(amount);
            RequireEscrow(amount);
            EscrowLockedBalance -= amount;
            Touch();
        }

        private void RequireEscrow(decimal amount)
        {
            if (EscrowLockedBalance < amount)
            {
                throw new InvalidOperationException(
                    "Escrow for " + _currencyCode + " is " + EscrowLockedBalance + ", cannot release " + amount + ".");
            }
        }

        private static void RequirePositive(decimal amount)
        {
            if (amount <= 0m)
            {
                throw new ArgumentOutOfRangeException("amount", "Amount must be greater than zero.");
            }
        }

        private void Touch()
        {
            UpdatedAt = DateTime.Now;
        }
    }
}
