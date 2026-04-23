using System;
using System.Linq;
using System.Windows.Forms;
using FinanceTrackerSimple.Models;
using FinanceTrackerSimple.Services;

namespace FinanceTrackerSimple.Forms
{
    public partial class AddTransactionForm : Form
    {
        private FinanceManager _manager;
        private string _type;

        public AddTransactionForm(FinanceManager manager, string type)
        {
            InitializeComponent();
            _manager = manager;
            _type = type;
            Text = $"Добавить {type}";
            dtpDate.Value = DateTime.Now;
            LoadCategories();
            btnSave.Click += BtnSave_Click;
        }

        private void LoadCategories()
        {
            cmbCategory.DataSource = _manager.GetCategoriesByType(_type);
            cmbCategory.DisplayMember = "Name";
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            { MessageBox.Show("Введите сумму"); return; }
            if (cmbCategory.SelectedItem == null)
            { MessageBox.Show("Выберите категорию"); return; }

            _manager.AddTransaction(new Transaction
            {
                Amount = amount,
                Date = dtpDate.Value,
                Comment = txtComment.Text,
                Category = cmbCategory.SelectedItem as Category
            });
            DialogResult = DialogResult.OK;
            Close();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}