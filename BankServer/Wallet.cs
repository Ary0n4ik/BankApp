using System;
using System.Collections.Generic;
using System.IO;

public class Wallet
{

    private List<TAccount> _accounts = new List<TAccount>();
    private string[] _codes;
    private double[] _rates;

    public int Count => _accounts.Count;
    public List<TAccount> GetAll() => _accounts;

    public Wallet(string[] codes, double[] rates)
    {
        _codes = codes;
        _rates = rates;
    }

    public TAccount GetAt(int index)
    {
        if (index < 0 || index >= _accounts.Count) return null;
        return _accounts[index];
    }
    public void Add(TAccount acount)
    {
        _accounts.Add(acount);
    }

    public TAccount Find(int number)
    {
        for (int i = 0; i < _accounts.Count; i++)
        {
            if (_accounts[i] is TAccount ac)
                if (ac.accountNumber == number)
                    return ac;
        }
        return null;
    }

    public void SaveToFile(string path)
    {
        // Перезаписываем файл заново
        using (StreamWriter sw = new StreamWriter(path, false))
        {
            for (int i = 0; i < _accounts.Count; i++)
            {
                TAccount a = _accounts[i];

                if (a is TCurrencyAccount ca)
                {
                    sw.WriteLine(a.accountNumber);
                    sw.WriteLine(ca.mainCurrency);
                    sw.WriteLine(a.balance.ToString().Replace(".", ","));
                }
                else
                {
                    sw.WriteLine(a.accountNumber);
                    sw.WriteLine(a.balance.ToString().Replace(".", ",")); ;
                }
                sw.WriteLine();
            }
        }
    }

    public void LoadFromFile(string path)
    {
        using (StreamReader sr = new StreamReader(path))
        {
            string[] block = new string[3];
            int size = 0;
            string line;

            while ((line = sr.ReadLine()) != null)
            {

                if (line.Length > 0)
                {
                    block[size++] = line;
                    continue;
                }

                if (size > 0) AddAccountFromBlock(block, size);
                size = 0;
            }
        }
    }
    private void AddAccountFromBlock(string[] block, int size)
    {
        int number = int.Parse(block[0]);

        if (size == 2)
        {
            TAccount acc = new TAccount(number, double.Parse(block[1]));
            _accounts.Add(acc);
            return;
        }

        TCurrencyAccount cur =
            new TCurrencyAccount(number, _codes, _rates, block[1].ToUpper(), double.Parse(block[2]));
        _accounts.Add(cur);
    }


    public bool CloseAccount(int fromNumber, int toNumber, out string message)
    {
        if (fromNumber == toNumber)
        {
            message = "Нельзя перевести остаток на тот же счёт.";
            return false;
        }

        TAccount from = Find(fromNumber);
        TAccount to = Find(toNumber);

        if (from == null)
        {
            message = $"Счёт {fromNumber} не найден.";
            return false;
        }

        if (to == null)
        {
            message = $"Счёт {toNumber} не найден.";
            return false;
        }

        string fromCurrency = (from is TCurrencyAccount fc) ? fc.mainCurrency : "RUB";


        double remainder = from.balance;


        double rublesEquivalent = (from is TCurrencyAccount fca) ? fca.Balance() : from.balance;


        if (remainder > 0)
        {
            if (from is TCurrencyAccount fromCur)
                fromCur.Withdraw(remainder, fromCurrency);
            else
                from.Withdraw(remainder);
        }


        if (remainder > 0)
        {
            if (to is TCurrencyAccount toCur)
            {

                toCur.Deposit(remainder, fromCurrency);
            }
            else
            {

                to.Deposit(rublesEquivalent);
            }
        }


        _accounts.Remove(from);

        message = $"Счёт {fromNumber} закрыт. Остаток {remainder:F2} {fromCurrency} переведён на счёт {toNumber}.";
        return true;
    }
}