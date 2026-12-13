using System;
using System.IO;
using System.Text;

public class TAccount
{
    protected int _accountNumber;
    protected double _balance;
    protected string _pathTxt;

    protected virtual string HistoryPath
    {
        get { return _pathTxt; }
    }

    public int accountNumber { get { return _accountNumber; } }
    public double balance { get { return _balance; } }

    public TAccount(int accountNumber, double initialBalance) : this(accountNumber)
    {
        if (IsHistoryEmpty())
            _balance = initialBalance;
    }

    public TAccount(int accountNumber)
    {
        _accountNumber = accountNumber;
        _pathTxt = $"C:\\Users\\artyo\\Desktop\\save\\{accountNumber}.txt";
        if (!File.Exists(_pathTxt))
        {
            using (StreamWriter sw = new StreamWriter(_pathTxt)) { }
        }
        else
            ReBalance();
    }

    protected bool IsHistoryEmpty()
    {
        if (!File.Exists(_pathTxt)) return true;
        using (StreamReader sr = new StreamReader(_pathTxt))
            return sr.ReadLine() == null;
    }

    public virtual bool Deposit(double sum)
    {
        if (sum <= 0)
        {
            Console.WriteLine("Сумма должна быть положительной");
            return false;
        }
        double before = _balance;
        _balance += sum;
        AddHistoryOperation("Пополнение", before);
        return true;
    }

    public virtual bool Withdraw(double sum)
    {
        if (sum > _balance || sum < 0) { Console.WriteLine("Нельзя совершить такую операцию"); return false; }
        double before = _balance;
        _balance -= sum;
        AddHistoryOperation("Снятие", before);
        return true;
    }

    protected virtual void AddHistoryOperation(string operationName, double beforeBallance)
    {
        Operation op = new Operation(DateTime.Now, beforeBallance, _balance, operationName);
        using (StreamWriter sw = new StreamWriter(_pathTxt, true))
            sw.WriteLine(op.ToString());
    }

    protected void ReBalance()
    {
        using (StreamReader sr = new StreamReader(_pathTxt))
        {
            string currentLine;
            string lastLine = null;
            while ((currentLine = sr.ReadLine()) != null)
                if (currentLine != null)
                    lastLine = currentLine;
            if (lastLine == null) return;
            Operation op = Operation.Parse(lastLine);
            _balance = op.afterTheOperation;
        }
    }

    public virtual string GetStatementText30Days()
    {

        StringBuilder sb = new StringBuilder();

        DateTime now = DateTime.Now;
        DateTime amonthago = now.AddDays(-30);

        sb.AppendLine("=== Выписка за последние 30 дней ===");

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

                        sb.AppendLine($"{op.data};{op.beforeTheOperation};{op.afterTheOperation};{op.operationName};{op.currency}");
                    }
                }
            }
        }
        sb.AppendLine($"Текущий остаток: {_balance:F2} RUB");

        return sb.ToString();
    }
}