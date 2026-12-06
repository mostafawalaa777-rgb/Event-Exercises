using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Account_Notifications
{
    internal class BanckAccount :EventArgs
    {
        public decimal OldBalance { get; }
        public decimal NewBalance { get; }
        public decimal Difference { get; }

        public BanckAccount(decimal OldBalance, decimal NewBalance)
        {
            this.OldBalance = OldBalance;
            this.NewBalance = NewBalance;
            this.Difference = NewBalance - OldBalance;
        }
    }
}
