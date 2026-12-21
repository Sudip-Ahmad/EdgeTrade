using System;

namespace EdgeTrade.Models
{
    /// <summary>Thrown when a wallet does not have enough Available money.</summary>
    public class InsufficientFundsException : Exception
    {
        public InsufficientFundsException(string currency, decimal needed, decimal available)
            : base("Not enough " + currency + ". You need " + needed.ToString("N2") +
                   " but only " + available.ToString("N2") + " is available.")
        {
        }
    }

    /// <summary>Thrown when an ad's price is too far from the live market rate.</summary>
    public class PriceBandException : Exception
    {
        public PriceBandException(decimal price, decimal liveRate, decimal bandPct)
            : base("The price " + price.ToString("N4") + " is more than " + bandPct.ToString("0.##") +
                   "% away from the live rate (" + liveRate.ToString("N4") + "). Allowed range: " +
                   (liveRate * (1 - bandPct / 100)).ToString("N4") + " to " +
                   (liveRate * (1 + bandPct / 100)).ToString("N4") + ".")
        {
        }
    }

    /// <summary>Thrown when someone tries to take their own ad.</summary>
    public class SelfTradeException : Exception
    {
        public SelfTradeException()
            : base("You cannot trade with your own ad.")
        {
        }
    }
}
