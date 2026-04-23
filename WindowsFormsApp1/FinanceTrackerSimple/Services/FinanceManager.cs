using System;
using System.Collections.Generic;
using System.Linq;
using FinanceTrackerSimple.Models;

namespace FinanceTrackerSimple.Services
{
    public class FinanceManager
    {
        private List<Category> _categories = new List<Category>();
        private List<Transaction> _transactions = new List<Transaction>();
        private int _nextId = 1;

        public FinanceManager()
        {
            _categories.Add(new Category { Id = 1, Name = "Зарплата", Type = "Доход" });
            _categories.Add(new Category { Id = 2, Name = "Фриланс", Type = "Доход" });
            _categories.Add(new Category { Id = 3, Name = "Продукты", Type = "Расход" });
            _categories.Add(new Category { Id = 4, Name = "Транспорт", Type = "Расход" });
            _categories.Add(new Category { Id = 5, Name = "Развлечения", Type = "Расход" });

            _transactions.Add(new Transaction { Id = _nextId++, Amount = 50000, Date = DateTime.Now.AddDays(-3), Comment = "Зарплата", Category = _categories[0] });
            _transactions.Add(new Transaction { Id = _nextId++, Amount = 3500, Date = DateTime.Now.AddDays(-2), Comment = "Продукты", Category = _categories[2] });
            _transactions.Add(new Transaction { Id = _nextId++, Amount = 1000, Date = DateTime.Now.AddDays(-1), Comment = "Кофе", Category = _categories[4] });
        }

        public List<Category> GetCategoriesByType(string type) => _categories.Where(c => c.Type == type).ToList();
        public List<Transaction> GetAllTransactions() => _transactions.OrderByDescending(t => t.Date).ToList();

        public void AddTransaction(Transaction t)
        {
            t.Id = _nextId++;
            _transactions.Add(t);
        }

        public void DeleteTransaction(int id)
        {
            var t = _transactions.FirstOrDefault(x => x.Id == id);
            if (t != null) _transactions.Remove(t);
        }

        public decimal GetBalance()
        {
            decimal sum = 0;
            foreach (var t in _transactions)
                if (t.Category.Type == "Доход") sum += t.Amount;
                else sum -= t.Amount;
            return sum;
        }

        public decimal GetIncomeTotal() => _transactions.Where(t => t.Category.Type == "Доход").Sum(t => t.Amount);
        public decimal GetExpenseTotal() => _transactions.Where(t => t.Category.Type == "Расход").Sum(t => t.Amount);
    }
}