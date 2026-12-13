using System;
using System.IO;
using System.Text;

public class Operation
{
    private DateTime _data;
    private double _beforeTheOperation;
    private double _afterTheOperation;
    private string _currency;
    private double _amountInOperationCurrency;
    private double _baseCurrency;
    private string _operationName;

    public DateTime data { get { return _data; } }
    public double beforeTheOperation { get { return _beforeTheOperation; } }
    public double afterTheOperation { get { return _afterTheOperation; } }
    public string currency { get { return _currency; } }
    public double amountInOperationCurrency { get { return _amountInOperationCurrency; } }
    public double baseCurrency { get { return _baseCurrency; } }
    public string operationName { get { return _operationName; } }

    public Operation(DateTime data, double beforeTheOperation, double afterTheOperation, string operationName)
    {
        _data = data;
        _beforeTheOperation = beforeTheOperation;
        _afterTheOperation = afterTheOperation;
        _operationName = operationName;
        _currency = "RUB";
        _amountInOperationCurrency = afterTheOperation - beforeTheOperation;
        _baseCurrency = afterTheOperation - beforeTheOperation;
    }

    public Operation(DateTime data, double beforeTheOperation, double afterTheOperation, string operationName, string currency, double amountInOperationCurrency, double amountInAccountCurrency) : this(data, beforeTheOperation, afterTheOperation, operationName)
    {
        _currency = currency;
        _amountInOperationCurrency = amountInOperationCurrency;
        _baseCurrency = amountInAccountCurrency;
    }

    public override string ToString()
    {
        return $"{_data};{_beforeTheOperation};{_afterTheOperation};{_operationName};" +
               $"{_currency};{_amountInOperationCurrency};{_baseCurrency}";
    }

    public static Operation Parse(string line)
    {
        string[] s = line.Split(';');
        DateTime date = DateTime.Parse(s[0]);
        double before = double.Parse(s[1]);
        double after = double.Parse(s[2]);
        string opName = s[3];

        if (s.Length < 6)
            return new Operation(date, before, after, opName);

        string currency = s[4];
        double amountInOperation = double.Parse(s[5]);
        double amountInAccount2 = double.Parse(s[6]);
        return new Operation(date, before, after, opName, currency, amountInOperation, amountInAccount2);
    }
}