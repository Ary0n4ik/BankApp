using BankClient.Client;
using BankClient.HelpClass;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace App
{
    public partial class MainForm : Form
    {

        ServerClient _client = new ServerClient();
        private List<AccountItem> _comboItems = new List<AccountItem>();

        public MainForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            AcountBox.Items.Clear();
            string data = _client.GetAccounts();
            string[] lines = data.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                AcountBox.Items.Add(new AccountItem
                {
                    Number = int.Parse(parts[0]),
                    DisplayText = $"Счёт {parts[0]} ({parts[1]} {parts[2]})"
                });
            }
            if (AcountBox.Items.Count > 0) AcountBox.SelectedIndex = 0;

        }



        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (AcountBox.SelectedItem is AccountItem item)
            {
                using (var form = new AccountDetailsForm(item.Number, _client))
                {
                    form.ShowDialog();
                    LoadData(); // Обновляем баланс
                }
            }
        }
       private void btnCloseAccount_Click(object sender, EventArgs e)
        {
            string line = AcountBox.SelectedItem.ToString();
            var lineSplit = line.Split(' ');
            string number = lineSplit[1];
            if (AcountBox.SelectedItem != null && int.TryParse(number, out int fromAccId))
            {
                using (var form = new TransferForm(_client, fromAccId))
                {
                    form.ShowDialog();
                    LoadData();
                }
            }
        }
       

        private void CreateAcountButton_Click(object sender, EventArgs e)
        {
            using (var form = new CreateAcountForm(_client))
            {
                form.ShowDialog();
                LoadData(); 
            }

        }
    }
}