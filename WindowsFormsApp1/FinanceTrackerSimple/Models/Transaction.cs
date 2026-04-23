using System;

namespace FinanceTrackerSimple.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Comment { get; set; }
        public Category Category { get; set; }
        public string AmountDisplay => Category?.Type == "Расход" ? $"-{Amount:C}" : $"+{Amount:C}";
    }
}