using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Account_Notifications
{
    internal class BankTransactionEventArgs
    {
        public event EventHandler<BanckAccount> DepositCompleted;

        public event EventHandler<BanckAccount> WithdrawCompleted;

        public event EventHandler<BanckAccount> InsufficientBalance;

        private decimal OldBalance;
        public decimal CurrentBalance { get; private set; }
        public void ResetBalance()
        {
            CurrentBalance = 0;
        }
        public void SetWithdrowTransaction(decimal WithdrawalAmount)
        {
            if(WithdrawalAmount > 0)
            {
                if (CurrentBalance >= WithdrawalAmount)
                {
                    OldBalance = CurrentBalance;
                    CurrentBalance = CurrentBalance - WithdrawalAmount;
                    OnTransactionCompleted(WithdrawCompleted,OldBalance, CurrentBalance);
                }
                else
                    OnTransactionCompleted(InsufficientBalance, OldBalance, CurrentBalance);

            }
        }
        public void SetDepositTransaction(decimal NewBalance)
        {
            OldBalance = CurrentBalance;
            CurrentBalance = CurrentBalance + NewBalance;
            OnTransactionCompleted(DepositCompleted, OldBalance, CurrentBalance);
        }
        
        protected virtual void OnTransactionCompleted(EventHandler<BanckAccount> handler ,decimal OldBalance, decimal CurrentBalance)
        {
            RaiseTransactionEvent(handler,new BanckAccount(OldBalance, CurrentBalance));
        }
        private void RaiseTransactionEvent(EventHandler<BanckAccount> handler, BanckAccount e)
        {
            handler?.Invoke(this, e);
        }
    } 

}
