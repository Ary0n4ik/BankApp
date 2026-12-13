using BankClient.Client;
using System;
using System.Windows.Forms;

namespace App 
{
    internal static class Program
    {
        public static MainForm Programcs
        {
            get => default;
            set
            {
            }
        }

        static void Main()
        {
            ServerClient client = new ServerClient();
            try
            {
                client.GetAccounts();
            }
            catch (Exception)
            {
                MessageBox.Show( "Не удалось подключиться к серверу!");
                return;
            }
            Application.Run(new MainForm());
        }
    }
}
