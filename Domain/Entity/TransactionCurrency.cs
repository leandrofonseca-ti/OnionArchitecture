using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class TransactionCurrency
    {
        public TransactionCurrency(decimal amount, CoinType coinOrigin, CoinType coinDestiny)
        {
            if (coinOrigin == coinDestiny)
                throw new ArgumentException("Input currency equals output currency!");

            if (amount <= 0)
                throw new ArgumentException("Incorrect input amount!");


            Id = Guid.NewGuid();
            Amount = amount;
            TypeOrigin = coinOrigin;
            TypeDestiny = coinDestiny;
        }
        public Guid Id { get; private set; }
        public decimal Amount { get; private set; }
        public decimal AmountOut { get; private set; }
        public CoinType TypeOrigin { get; private set; }
        public CoinType TypeDestiny { get; set; }
        public void ToConvert(decimal cotationDollar, decimal cotationOut)
        {
            var amountWithoutFee = Amount - CalculateFee(Amount);

            var totalInDollar = amountWithoutFee * cotationDollar;

            if(totalInDollar < 10)
                throw new ArgumentException("The converted amount must be at least $10!");

            AmountOut = amountWithoutFee * cotationOut;
        }

        public static decimal CalculateFee(decimal amount)
        {
            return amount * 0.1M;
        }
    }
}
