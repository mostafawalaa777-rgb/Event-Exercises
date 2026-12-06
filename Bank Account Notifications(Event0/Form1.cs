using System.Diagnostics.Eventing.Reader;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Bank_Account_Notifications
{
    public partial class Form1 : Form
    {
        BankTransactionEventArgs BankTransaction = new BankTransactionEventArgs();
        public Form1()
        {
            InitializeComponent();
            SubscribeDepositTransaction(BankTransaction);
            SubscribeWithdrawTransaction(BankTransaction);
            SubscribeInsufficientBalance(BankTransaction);
        }
        private void SubscribeDepositTransaction(BankTransactionEventArgs bank)
        {
            bank.DepositCompleted += HandelDepositTransaction;
        }
        private void HandelDepositTransaction(object sender, BanckAccount e)
        {
            int Amount = 0;
            if (int.TryParse(txtbAmount.Text, out Amount))
            {
                lblBalance.Text = e.NewBalance.ToString();
            }
            else
            {
                MessageBox.Show
                 (
                    "Please enter a valid number",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void SubscribeWithdrawTransaction(BankTransactionEventArgs bank)
        {
            bank.WithdrawCompleted += HandelWithdrawCTransaction; 
        }
        private void HandelWithdrawCTransaction(object sender, BanckAccount e)
        {
            int Amount = 0;
            if (int.TryParse(txtbAmount.Text, out Amount))
            {
                lblBalance.Text = e.NewBalance.ToString();
            }
            else
            {
                MessageBox.Show
                 (
                    "Please enter a valid number",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                 );
            }

        }

        private void SubscribeInsufficientBalance(BankTransactionEventArgs bank)
        {
             bank.InsufficientBalance += HandelInsufficientBalance;
        }
        private void HandelInsufficientBalance(object sender, BanckAccount e)
        {
            MessageBox.Show("Insufficient Balance!", "Insufficient Balance!",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            lblBalance.Text = BankTransaction.CurrentBalance.ToString();
        }

        private void btnCheckBalance_Click(object sender, EventArgs e)
        {
            lblBalance.Text = BankTransaction.CurrentBalance.ToString();
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            int Amount = 0;
        
            if(int.TryParse(txtbAmount.Text, out  Amount))
            {
                BankTransaction.SetDepositTransaction(Amount);
                txtbAmount.Text = "";
            }
            else
            {
                MessageBox.Show("Please enter a valid number");

            }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            int Amount = 0;

            if (int.TryParse(txtbAmount.Text, out Amount))
            {
                BankTransaction.SetWithdrowTransaction(Amount);
                txtbAmount.Text = "";
            }
            else
            {
                MessageBox.Show("Please enter a valid number");
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            txtbAmount.Text = "";
            BankTransaction.ResetBalance();
            lblBalance.Text = BankTransaction.CurrentBalance.ToString();
        }
    }
}
