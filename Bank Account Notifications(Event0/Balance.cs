using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Account_Notifications
{
    internal class Balance
    {
        public event EventHandler<BanckAccount> BalanceChanged;

        private  decimal OldBalance;
        private  decimal CurrentBalance;

        public void SetBalanceChanged(decimal NewBalance)
        {
            OldBalance = CurrentBalance;
            CurrentBalance = NewBalance;

            OnBalanceChanged  (OldBalance, CurrentBalance);
        }

        protected virtual  void OnBalanceChanged (decimal OldBalance, decimal CurrentBalance)
        {
            OnBalanceChanged(new BanckAccount(OldBalance, CurrentBalance)); 
        }
        private void OnBalanceChanged ( BanckAccount e)
        {
            BalanceChanged?.Invoke(this, e);
        }
    }
}
