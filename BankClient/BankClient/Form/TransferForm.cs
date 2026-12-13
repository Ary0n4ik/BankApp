using BankClient.Client;
using BankClient.HelpClass;
using System;
using System.Windows.Forms;

namespace App
{
    public partial class TransferForm : Form
    {
        
        public int SelectedAccountNumber { get; private set; }

        private ServerClient _client;

        public TransferForm(ServerClient client, int accountToClose)
        {
            SelectedAccountNumber = accountToClose;
            InitializeComponent();
            _client = client;
            LoadData();
        }
        private void LoadData()
        {
            TargetAcount.Items.Clear();
            string data = _client.GetAccounts();
            string[] lines = data.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (int.Parse(parts[0]) == SelectedAccountNumber)
                    continue; 
                TargetAcount.Items.Add(new AccountItem
                {
                    Number = int.Parse(parts[0]),
                    DisplayText = $"Счёт {parts[0]} ({parts[1]} {parts[2]})"
                });
            }
            if (TargetAcount.Items.Count > 0) TargetAcount.SelectedIndex = 0;

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string line = TargetAcount.SelectedItem.ToString();
            var lineSplit = line.Split(' ');
            string number = lineSplit[1];
            if (TargetAcount.SelectedItem != null && int.TryParse(number, out int targetAccountId))
            {
                if (_client.CloseAccount(SelectedAccountNumber, targetAccountId))
                    MessageBox.Show("Счёт закрыт");
            }
            Close();
            
        }
    }
}