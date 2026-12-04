using System;

namespace EdgeTrade.Models
{
    /// <summary>Thrown when a wallet's available (non-escrowed) balance cannot cover a debit.</summary>
    public class InsufficientAvailableFundsException : Exception
    {
        public InsufficientAvailableFundsException(string currencyCode, decimal requiredAmount, decimal availableAmount)
            : base("Insufficient available " + currencyCode + " balance. Required " + requiredAmount.ToString("#,##0.00##")
                   + ", available " + availableAmount.ToString("#,##0.00##") + ".")
        {
            CurrencyCode = currencyCode;
            RequiredAmount = requiredAmount;
            AvailableAmount = availableAmount;
        }

        public string CurrencyCode { get; private set; }

        public decimal RequiredAmount { get; private set; }

        public decimal AvailableAmount { get; private set; }

        public decimal Shortfall
        {
            get { return RequiredAmount - AvailableAmount; }
        }
    }
}
