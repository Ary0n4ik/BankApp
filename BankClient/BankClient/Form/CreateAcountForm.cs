using BankClient.Client;
using System;
using System.Windows.Forms;

namespace App
{
    public partial class CreateAcountForm : Form
    {
        private ServerClient _client;

        public CreateAcountForm(ServerClient client)
        {
            InitializeComponent();
            _client = client;
            LoadCur();
            CurBox.SelectedItem = "RUB";
        }
        public void LoadCur()
        {
            string data = _client.GetCur();
            string[] lines = data.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            CurBox.Items.AddRange(lines);
        }

        private void CreateAcount_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(InputNumberBox.Text, out int number))
            {
                MessageBox.Show("Неверный номер");
                return;
            }

            string result = _client.CreateAccount(number, CurBox.SelectedItem.ToString());
            if (result == "OK")
            {
                MessageBox.Show("Счёт создан!");
                Close();
            }
            else MessageBox.Show(result.Replace("ERROR|", ""));
        }
    }
}