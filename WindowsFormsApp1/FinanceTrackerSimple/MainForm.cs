using FinanceTrackerSimple.Forms;
using FinanceTrackerSimple.Models;
using FinanceTrackerSimple.Services;
using System;
using System.Windows.Forms;

namespace FinanceTrackerSimple
{
    public partial class MainForm : Form
    {
        private FinanceManager _manager = new FinanceManager();

        public MainForm()
        {
            InitializeComponent();
            ConfigureGrid();
            RefreshData();

            btnAddIncome.Click += (s, e) => OpenAddForm("Доход");
            btnAddExpense.Click += (s, e) => OpenAddForm("Расход");
            btnDelete.Click += BtnDelete_Click;
        }

        private void ConfigureGrid()
        {
            dgvTransactions.AutoGenerateColumns = false;
            dgvTransactions.Columns.Clear();

            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn { Name = "DateColumn", DataPropertyName = "Date", HeaderText = "Дата", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" } });
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn { Name = "AmountColumn", DataPropertyName = "AmountDisplay", HeaderText = "Сумма", Width = 100 });
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn { Name = "CategoryColumn", DataPropertyName = "Category", HeaderText = "Категория", Width = 120 });
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn { Name = "CommentColumn", DataPropertyName = "Comment", HeaderText = "Комментарий", Width = 200 });
        }

        private void RefreshData()
        {
            dgvTransactions.DataSource = null;
            dgvTransactions.DataSource = _manager.GetAllTransactions();
            lblBalance.Text = $"Баланс: {_manager.GetBalance():C}";
            lblIncome.Text = $"Доходы: {_manager.GetIncomeTotal():C}";
            lblExpense.Text = $"Расходы: {_manager.GetExpenseTotal():C}";
        }

        private void OpenAddForm(string type)
        {
            using (var form = new AddTransactionForm(_manager, type))
                if (form.ShowDialog() == DialogResult.OK) RefreshData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.CurrentRow?.DataBoundItem is Transaction t)
                if (MessageBox.Show($"Удалить {t.Amount:C}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                { _manager.DeleteTransaction(t.Id); RefreshData(); }
        }

        private void lblIncome_Click(object sender, EventArgs e)
        {

        }

        private void lblBalance_Click(object sender, EventArgs e)
        {

        }
    }
}