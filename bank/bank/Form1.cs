using System;
using System.Windows.Forms;

namespace bank
{
    public partial class Form1 : Form
    {
        private BankAccount myAccount;

        public Form1()
        {
            InitializeComponent();
            btnDeposit.Enabled = false;
            btnWithdraw.Enabled = false;
        }

        private void UpdateBalanceUI()
        {
            if (myAccount != null)
            {
                lblBalance.Text = myAccount.balance.ToString("C"); 
            }
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccountNumber.Text))
            {
                MessageBox.Show("Введите номер счета!");
                return;
            }

            myAccount = new BankAccount();
            myAccount.accountNumber = txtAccountNumber.Text;

            UpdateBalanceUI();

            btnDeposit.Enabled = true;
            btnWithdraw.Enabled = true;

            MessageBox.Show($"Счет {myAccount.accountNumber} успешно создан!");
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtAmount.Text, out double amount))
            {
                string message = myAccount.Deposit(amount);
                UpdateBalanceUI();
                MessageBox.Show(message, "Пополнение");
                txtAmount.Clear();
            }
            else
            {
                MessageBox.Show("Введите корректную сумму!");
            }
        }
        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtAmount.Text, out double amount))
            {
                string message = myAccount.Withdraw(amount);
                UpdateBalanceUI();
                MessageBox.Show(message, "Снятие средств");
                txtAmount.Clear();
            }
            else
            {
                MessageBox.Show("Введите корректную сумму!");
            }
        }

        private void btnCreateAccount_Click_1(object sender, EventArgs e)
        {

        }

        private void btnDeposit_Click_1(object sender, EventArgs e)
        {

        }

        private void btnWithdraw_Click_1(object sender, EventArgs e)
        {

        }
    }
    public class BankAccount
    {
        public string accountNumber;
        public double balance = 0;

        public string Deposit(double amount)
        {
            balance += amount;
            return $"Внесено {amount}. Текущий баланс: {balance}";
        }

        public string Withdraw(double amount)
        {
            if (amount > balance)
            {
                return "Недостаточно средств";
            }
            else
            {
                balance -= amount;
                return $"Снято {amount}. Текущий баланс: {balance}";
            }
        }
    }
}