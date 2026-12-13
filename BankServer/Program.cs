using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;

namespace BankServer
{
    internal class Program
    {
        static Wallet _wallet;
        static string _accountsPath = "accounts.txt";
        static string _templatePath = "bank template.html";
        static string[] codes;
        static double[] rates;



    
       

        static void Main(string[] args)
        {
            
            if (!File.Exists(_templatePath))
            {
                File.WriteAllText(_templatePath, "<html><body><h1>Сайт работает!</h1><p>Шаблон не загружен.</p></body></html>");
            }

            
            if (!File.Exists(_accountsPath))
            {
                File.WriteAllText(_accountsPath, "1001\n5000,00\n\n"); 
            }


            HttpListener server = new HttpListener();
            server.Prefixes.Add($"http://*:{Environment.GetEnvironmentVariable("PORT") ?? "8080"}/");
            server.Start();
            

            TCurrencyAccount.LoadRatesFromCBR(out codes, out rates);
            _wallet = new Wallet(codes, rates);
            if (File.Exists(_accountsPath)) _wallet.LoadFromFile(_accountsPath);

            while (true)
            {
                var context = server.GetContext();
                var request = context.Request;
                var response = context.Response;
                string answer = "";
                string path = request.Url.AbsolutePath;

                // Автоматически выбираем тип контента: HTML для сайта, текст для WinForms
                if (path.StartsWith("/web"))
                {
                    response.ContentType = "text/html; charset=utf-8";
                }
                else
                {
                    response.ContentType = "text/plain; charset=utf-8";
                }

                try
                {
                    // Winform
                    if (request.HttpMethod == "GET" && path == "/accounts")
                    {
                        foreach (var acc in _wallet.GetAll())
                        {
                            string cur = (acc is TCurrencyAccount ca) ? ca.mainCurrency : "RUB";
                            answer += $"{acc.accountNumber}|{acc.balance:F2}|{cur}\n";
                        }
                    }
                    else if (request.HttpMethod == "GET" && path == "/balance")
                    {
                        int number = int.Parse(request.QueryString["number"]);
                        var acc = _wallet.Find(number);
                        if (acc != null)
                        {
                            string cur = (acc is TCurrencyAccount ca) ? ca.mainCurrency : "RUB";
                            answer = $"{acc.balance:F2} {cur}";
                        }
                        else answer = "ERROR|Счет не найден";
                    }
                    else if (request.HttpMethod == "GET" && path == "/cur")
                    {
                        foreach (var item in codes) answer += $"{item}\n";
                    }
                    else if (request.HttpMethod == "GET" && path == "/history")
                    {
                        int number = int.Parse(request.QueryString["number"]);
                        var acc = _wallet.Find(number);
                        answer = acc != null ? acc.GetStatementText30Days() : "Счет не найден";
                    }
                    else if (request.HttpMethod == "POST" && path == "/deposit")
                    {
                        var reader = new StreamReader(request.InputStream, request.ContentEncoding);
                        string[] parts = reader.ReadToEnd().Split('|');
                        int number = int.Parse(parts[0]);
                        double sum = double.Parse(parts[1].Replace(',', '.'));
                        string currency = parts[2];

                        var acc = _wallet.Find(number);
                        if (acc is TCurrencyAccount ca) ca.Deposit(sum, currency);
                        else acc.Deposit(sum);

                        _wallet.SaveToFile(_accountsPath);
                        answer = "OK";
                    }
                    else if (request.HttpMethod == "POST" && path == "/withdraw")
                    {
                        var reader = new StreamReader(request.InputStream, request.ContentEncoding);
                        string[] parts = reader.ReadToEnd().Split('|');
                        int number = int.Parse(parts[0]);
                        double sum = double.Parse(parts[1].Replace(',', '.'));
                        string currency = parts[2];

                        var acc = _wallet.Find(number);
                        if (acc is TCurrencyAccount ca) ca.Withdraw(sum, currency);
                        else acc.Withdraw(sum);

                        _wallet.SaveToFile(_accountsPath);
                        answer = "OK";
                    }
                    else if (request.HttpMethod == "POST" && path == "/create")
                    {
                        var reader = new StreamReader(request.InputStream, request.ContentEncoding);
                        string[] parts = reader.ReadToEnd().Split('|');
                        int number = int.Parse(parts[0]);
                        string currency = parts[1];

                        if (_wallet.Find(number) != null) answer = "ERROR|Счет уже существует";
                        else
                        {
                            if (currency == "RUB") _wallet.Add(new TAccount(number, 0));
                            else _wallet.Add(new TCurrencyAccount(number, codes, rates, currency, 0));
                            _wallet.SaveToFile(_accountsPath);
                            answer = "OK";
                        }
                    }
                    else if (request.HttpMethod == "POST" && path == "/close")
                    {
                        var reader = new StreamReader(request.InputStream, request.ContentEncoding);
                        string[] parts = reader.ReadToEnd().Split('|');
                        int from = int.Parse(parts[0]);
                        int to = int.Parse(parts[1]);
                        _wallet.CloseAccount(from, to, out answer);
                        _wallet.SaveToFile(_accountsPath);
                    }

                    
                    //  Сайт
                    else if (request.HttpMethod == "GET" && path == "/")
                    {
                        response.Redirect("/web");
                        answer = "";
                    }
                    else if (request.HttpMethod == "GET" && path == "/web")
                    {
                        string msg = request.QueryString["msg"] ?? "";
                        answer = MakePage(msg, "");
                    }
                    else if (request.HttpMethod == "GET" && path == "/web/history")
                    {
                        int number = int.Parse(request.QueryString["number"]);
                        var acc = _wallet.Find(number);
                        answer = MakePage("", acc != null ? acc.GetStatementText30Days() : "Счет не найден");
                    }

                    
                    else if (request.HttpMethod == "POST" && path.StartsWith("/web/"))
                    {
                        var reader = new StreamReader(request.InputStream, request.ContentEncoding);
                        var form = HttpUtility.ParseQueryString(reader.ReadToEnd());
                        string result = "";

                        if (path == "/web/create")
                        {
                            int number = int.Parse(form["number"]);
                            string currency = form["currency"];
                            if (_wallet.Find(number) != null) result = "ERROR|Счет уже существует";
                            else
                            {
                                if (currency == "RUB") _wallet.Add(new TAccount(number, 0));
                                else _wallet.Add(new TCurrencyAccount(number, codes, rates, currency, 0));
                                _wallet.SaveToFile(_accountsPath);
                                result = "OK";
                            }
                        }
                        else if (path == "/web/deposit" || path == "/web/withdraw")
                        {
                            int number = int.Parse(form["number"]);
                            double sum = double.Parse(form["sum"].Replace(',', '.'));
                            string currency = form["currency"];
                            var acc = _wallet.Find(number);

                            if (path == "/web/deposit")
                            {
                                if (acc is TCurrencyAccount ca) ca.Deposit(sum, currency);
                                else acc.Deposit(sum);
                            }
                            else
                            {
                                if (acc is TCurrencyAccount ca) ca.Withdraw(sum, currency);
                                else acc.Withdraw(sum);
                            }
                            _wallet.SaveToFile(_accountsPath);
                            result = "OK";
                        }
                        else if (path == "/web/close")
                        {
                            int from = int.Parse(form["from"]);
                            int to = int.Parse(form["to"]);
                            _wallet.CloseAccount(from, to, out result);
                            _wallet.SaveToFile(_accountsPath);
                        }

                        // Перенаправляем обратно на главную с сообщением (успех/ошибка)
                        response.StatusCode = 303;
                        response.RedirectLocation = "/web?msg=" + Uri.EscapeDataString(result);
                        answer = "";
                    }
                }
                catch (Exception ex)
                {
                    answer = "ERROR|" + ex.Message;
                }

                Console.WriteLine($"{request.HttpMethod} {path}");
                if (answer != "")
                {
                    byte[] buffer = Encoding.UTF8.GetBytes(answer);
                    response.ContentLength64 = buffer.Length;
                    response.OutputStream.Write(buffer, 0, buffer.Length);
                }
                response.Close();
            }
        }

        //          Генерация HTML
        static string MakePage(string msg, string history)
        {
            string html = File.ReadAllText(_templatePath);

            //Строки для таблицы
            string rows = "";
            foreach (var acc in _wallet.GetAll())
            {
                string cur = (acc is TCurrencyAccount ca) ? ca.mainCurrency : "RUB";
                double rub = (acc is TCurrencyAccount ca2) ? ca2.Balance() : acc.balance;
                rows += $"<tr><td>{acc.accountNumber}</td><td>{cur}</td><td>{acc.balance:F2}</td><td>{rub:F2}</td></tr>";
            }

            //Выпадающий список счетов
            string accountOptions = "";
            foreach (var acc in _wallet.GetAll())
            {
                string cur = (acc is TCurrencyAccount ca) ? ca.mainCurrency : "RUB";
                accountOptions += $"<option value='{acc.accountNumber}'>{acc.accountNumber} ({cur})</option>";
            }

            //Выпадающий список валют
            string currencyOptions = "";
            foreach (var c in codes) currencyOptions += $"<option value='{c}'>{c}</option>";

            //Обработка сообщения об успехе/ошибке
            string msgClass = msg.StartsWith("ERROR|") ? "err" : "ok";
            string msgText = msg.StartsWith("ERROR|") ? msg.Substring(6) : msg;

            //Подстановка в шаблон
            html = html.Replace("{{accounts_rows}}", rows);
            html = html.Replace("{{accounts_empty}}", rows == "" ? "Счетов пока нет." : "");
            html = html.Replace("{{account_options}}", accountOptions);
            html = html.Replace("{{currency_options}}", currencyOptions);
            html = html.Replace("{{message_class}}", msgClass);
            html = html.Replace("{{message}}", msgText);
            html = html.Replace("{{history}}", history);

            return html;
        }
    }
}