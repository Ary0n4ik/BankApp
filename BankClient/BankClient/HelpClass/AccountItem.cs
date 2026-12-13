using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankClient.HelpClass
{
    internal class AccountItem
    {
        public int Number { get; set; }
        public string DisplayText { get; set; }
        public override string ToString()
        {
            return DisplayText;
        }

    }
}
