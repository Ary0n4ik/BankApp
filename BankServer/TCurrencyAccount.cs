using System;
using System.IO;
using System.Net;
using System.Text;
using System.Xml.Linq;

public class TCurrencyAccount : TAccount
{
    private string _mainCurrency;
    private string[] _codes;
    private double[] _rates;

    protected override string HistoryPath
    {
        get { return $@"C:\Users\artyo\Desktop\save{_accountNumber}_{_mainCurrency}.txt"; }
    }

    public string mainCurrency { get { return _mainCurrency; } }

    public TCurrencyAccount(int number, string[] codes, double[] rates, string mainCurrency, double initialBalance) : this(number, codes, rates, mainCurrency)
    {
        if (IsHistoryEmpty())
            _balance = initialBalance;
        else
            ReBalance();
    }

    public TCurrencyAccount(int accountNumber, string[] codes, double[] rates, string mainCurrency) : base(accountNumber)
    {
        _codes = codes;
        _rates = rates;
        _mainCurrency = mainCurrency;

        _pathTxt = HistoryPath;
    }

    public TCurrencyAccount(int accountNumber, string[] codes, double[] rates)
        : base(accountNumber)
    {
        _mainCurrency = mainCurrency;
        _codes = codes;
        _rates = rates;



        string foundPath = null;
        string foundCurrency = null;

        for (int k = 0; k < codes.Length; k++)
        {

            string candidate = HistoryPath;
            if (File.Exists(candidate))
            {
                foundPath = candidate;
                foundCurrency = codes[k];
                break;
            }
        }

        if (foundPath != null)
        {

            _mainCurrency = foundCurrency;
            Console.WriteLine($"Найден счёт {accountNumber}, валюта: {_mainCurrency}");

            _pathTxt = foundPath;
            ReBalance();
        }
        else
        {

            Console.Write("Введите основную валюту счёта (RUB, USD, EUR ...): ");
            _mainCurrency = Console.ReadLine().ToUpper();


            string newPath = HistoryPath;


            if (File.Exists(_pathTxt))
            {
                using (StreamReader sr = new StreamReader(_pathTxt))
                using (StreamWriter sw = new StreamWriter(newPath))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                        sw.WriteLine(line);
                }
                File.Delete(_pathTxt);
            }

            _pathTxt = newPath;
        }

        string oldPath = _pathTxt;
        if (File.Exists(oldPath) && oldPath != _pathTxt)
            File.Delete(oldPath);


    }

    public double Balance()
    {
        return _balance * GetRate(_mainCurrency);
    }


    public static void LoadRatesFromCBR(out string[] codes, out double[] rates)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        WebClient client = new WebClient();
        client.Encoding = Encoding.GetEncoding(1251);
        string xml = client.DownloadString("http://www.cbr.ru/scripts/XML_daily.asp");

        XDocument doc = XDocument.Parse(xml);

        int count = 0;
        foreach (var v in doc.Descendants("Valute"))
            count++;

        codes = new string[count + 1];
        rates = new double[count + 1];

        int i = 0;
        foreach (var v in doc.Descendants("Valute"))
        {
            string charCode = v.Element("CharCode").Value;

            string nominalRaw = v.Element("Nominal").Value
                .Replace(" ", "").Replace("\u00A0", "");
            int nominal = int.Parse(nominalRaw, System.Globalization.CultureInfo.InvariantCulture);

            string valueRaw = v.Element("Value").Value
                .Replace(",", ".").Replace(" ", "").Replace("\u00A0", "");
            double value = double.Parse(valueRaw, System.Globalization.CultureInfo.InvariantCulture);

            codes[i] = charCode;
            rates[i] = value / nominal;
            i++;
        }

        codes[i] = "RUB";
        rates[i] = 1.0;
    }

    private double GetRate(string currency)
    {
        for (int k = 0; k < _codes.Length; k++)
            if (_codes[k] == currency)
                return _rates[k];
        return 1.0;
    }

    private double ConvertToMain(double amount, string fromCurrency)
    {
        if (fromCurrency == _mainCurrency) return amount;
        double fromRate = GetRate(fromCurrency);
        double mainRate = GetRate(_mainCurrency);
        return amount * (fromRate / mainRate);
    }

    public bool Deposit(double sum, string currency)
    {
        if (sum <= 0) { Console.WriteLine("Сумма должна быть положительной"); return false; }
        double inMain = ConvertToMain(sum, currency);
        double before = _balance;
        _balance += inMain;
        AddHistoryOperation("Пополнение", before, currency, sum, inMain);
        return true;
    }

    public bool Withdraw(double sum, string currency)
    {
        if (sum <= 0) { Console.WriteLine("Сумма должна быть положительной"); return false; }
        double inMain = ConvertToMain(sum, currency);
        if (inMain > _balance) { Console.WriteLine("Недостаточно средств"); return false; }
        double before = _balance;
        _balance -= inMain;
        AddHistoryOperation("Снятие", before, currency, sum, inMain);
        return true;
    }

    protected override void AddHistoryOperation(string operationName, double beforeBallance)
    {
        double inMain = _balance - beforeBallance;
        AddHistoryOperation(operationName, beforeBallance, _mainCurrency, inMain, inMain);
    }

    private void AddHistoryOperation(string operationName, double beforeBalance, string currency, double amountInOperation, double amountInMain)
    {
        Operation op = new Operation(DateTime.Now, beforeBalance, _balance,
                                     operationName, currency, amountInOperation, amountInMain);
        using (StreamWriter sw = new StreamWriter(_pathTxt, true))
            sw.WriteLine(op.ToString());
    }

    public override string GetStatementText30Days()
    {
        StringBuilder sb = new StringBuilder();
        DateTime now = DateTime.Now;
        DateTime amonthago = now.AddDays(-30);

        sb.AppendLine($"=== Выписка по валютному счёту ({_mainCurrency}) за последние 30 дней ===");
        sb.AppendLine($"{"Дата"} | {"Операция"} | {"Валюта"} | {"Сумма"} | {"В осн. валюте"} | {"Было"} | {"Стало"}");
        sb.AppendLine(new string('-', 100));

        if (File.Exists(_pathTxt))
        {
            using (StreamReader sr = new StreamReader(_pathTxt))
            {
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    if (line == null) continue;

                    Operation op = Operation.Parse(line);

                    if (op.data >= amonthago && op.data <= now)
                    {

                        sb.AppendLine($"{op.data} | {op.operationName} | {op.currency} | {op.amountInOperationCurrency:F2} | {op.baseCurrency:F2} | {op.beforeTheOperation:F2} | {op.afterTheOperation:F2}");
                    }
                }
            }
        }


        sb.AppendLine(new string('-', 100));
        sb.AppendLine($"Текущий остаток: {_balance:F2} {_mainCurrency}");

        return sb.ToString();
    }

}