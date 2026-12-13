using BankClient.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App
{
    public partial class AccountDetailsForm : Form
    {
        private int _accountNumber;
        private ServerClient _client;

        public AccountDetailsForm(int accountNumber, ServerClient client)
        {
            InitializeComponent();
            _accountNumber = accountNumber;
            _client = client;

            LoadCur();
            string data = client.GetBalance(_accountNumber);
            var account = data.Split(" ");

            if (account[1] == "RUB")
                cmbCurrency.Visible = false;
            else
                cmbCurrency.SelectedItem = account[1];

            UpdateHistory();
            UpdateBalance();
        }

        public void UpdateBalance()
        {
            ShowBalance.Text = _client.GetBalance(_accountNumber);
        }
        public void LoadCur()
        {
            string data = _client.GetCur();
            string[] lines = data.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            cmbCurrency.Items.AddRange(lines);
        }

        private void Deposit_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(InputMonneyBox.Text, out double sum)) return;

            string currency = cmbCurrency.SelectedItem?.ToString() ?? "RUB";
            if (_client.Deposit(_accountNumber, sum, currency))
            {
                MessageBox.Show("Успешно!");
                UpdateHistory();
                UpdateBalance();
            }
            else MessageBox.Show("Ошибка сервера");
        }

        private void Windraw_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(InputMonneyBox.Text, out double sum)) return;

            string currency = cmbCurrency.SelectedItem?.ToString() ?? "RUB";
            if (_client.Withdraw(_accountNumber, sum, currency))
            {
                MessageBox.Show("Успешно!");
                UpdateHistory();
                UpdateBalance();
            }
            else MessageBox.Show("Ошибка сервера");
        }

        private void UpdateHistory()
        {
            try { HistoryBox.Text = _client.GetHistory(_accountNumber); }
            catch { HistoryBox.Text = "Нет связи с сервером"; }
        }
    }
}