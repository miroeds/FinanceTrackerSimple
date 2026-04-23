using System;

namespace FinanceTrackerSimple.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public override string ToString() => Name;
    }
}