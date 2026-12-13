using System.Net.Http;
using System.Text;

namespace BankClient.Client
{
    public class ServerClient
    {
        private HttpClient _http = new HttpClient();
        private string _url = "https://bankserver-aryon4ik.msk1.amvera.tech"; 

        public string GetAccounts()
        {
            return _http.GetStringAsync(_url + "/accounts").Result;
        }
        public string GetCur()
        {
            return _http.GetStringAsync(_url + "/cur").Result;
        }
        public string GetBalance(int accountNumber)
        {
            return _http.GetStringAsync($"{_url}/balance?number={accountNumber}").Result;
        }

        public bool Deposit(int number, double sum, string currency)
        {
            string text = number + "|" + sum + "|" + currency;
            var content = new StringContent(text, Encoding.UTF8, "text/plain");
            var response = _http.PostAsync(_url + "/deposit", content).Result;
            return response.IsSuccessStatusCode;
        }

        public bool Withdraw(int number, double sum, string currency)
        {
            string text = number + "|" + sum + "|" + currency;
            var content = new StringContent(text, Encoding.UTF8, "text/plain");
            var response = _http.PostAsync(_url + "/withdraw", content).Result;
            return response.IsSuccessStatusCode;
        }
        public bool CloseAccount(int fromNumber,int toNumber)
        {
            string text = fromNumber + "|" + toNumber;
            var content = new StringContent(text, Encoding.UTF8, "text/plain");
            var response = _http.PostAsync(_url + "/close", content).Result;
            return response.IsSuccessStatusCode;
        }

        public string GetHistory(int number)
        {
            return _http.GetStringAsync(_url + "/history?number=" + number).Result;
        }

        public string CreateAccount(int number, string currency)
        {
            string text = number + "|" + currency;
            var content = new StringContent(text, Encoding.UTF8, "text/plain");
            var response = _http.PostAsync(_url + "/create", content).Result;
            return response.Content.ReadAsStringAsync().Result;
        }
    }
}