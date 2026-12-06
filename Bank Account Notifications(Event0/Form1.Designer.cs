namespace Bank_Account_Notifications
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtbAmount = new TextBox();
            btnCheckBalance = new Button();
            btnDeposit = new Button();
            btnLogout = new Button();
            btnWithdraw = new Button();
            lblBalance = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.Location = new Point(124, 96);
            label1.Name = "label1";
            label1.Size = new Size(215, 37);
            label1.TabIndex = 0;
            label1.Text = "Your balance is:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label2.Location = new Point(124, 152);
            label2.Name = "label2";
            label2.Size = new Size(202, 37);
            label2.TabIndex = 1;
            label2.Text = "Enter Amount:";
            // 
            // txtbAmount
            // 
            txtbAmount.Font = new Font("Segoe UI", 12F);
            txtbAmount.Location = new Point(374, 166);
            txtbAmount.Name = "txtbAmount";
            txtbAmount.Size = new Size(200, 34);
            txtbAmount.TabIndex = 2;
            // 
            // btnCheckBalance
            // 
            btnCheckBalance.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCheckBalance.Location = new Point(142, 241);
            btnCheckBalance.Name = "btnCheckBalance";
            btnCheckBalance.Size = new Size(192, 37);
            btnCheckBalance.TabIndex = 3;
            btnCheckBalance.Text = "Check Balance";
            btnCheckBalance.UseVisualStyleBackColor = true;
            btnCheckBalance.Click += btnCheckBalance_Click;
            // 
            // btnDeposit
            // 
            btnDeposit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDeposit.Location = new Point(382, 241);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(192, 37);
            btnDeposit.TabIndex = 4;
            btnDeposit.Text = "Deposit";
            btnDeposit.UseVisualStyleBackColor = true;
            btnDeposit.Click += btnDeposit_Click;
            // 
            // btnLogout
            // 
            btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLogout.Location = new Point(382, 309);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(192, 37);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnWithdraw
            // 
            btnWithdraw.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnWithdraw.Location = new Point(142, 309);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(192, 37);
            btnWithdraw.TabIndex = 6;
            btnWithdraw.Text = "Withdraw";
            btnWithdraw.UseVisualStyleBackColor = true;
            btnWithdraw.Click += btnWithdraw_Click;
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold);
            lblBalance.Location = new Point(398, 101);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(65, 32);
            lblBalance.TabIndex = 7;
            lblBalance.Text = "???";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold);
            label3.Location = new Point(371, 101);
            label3.Name = "label3";
            label3.Size = new Size(31, 32);
            label3.TabIndex = 8;
            label3.Text = "$";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(745, 536);
            Controls.Add(label3);
            Controls.Add(lblBalance);
            Controls.Add(btnWithdraw);
            Controls.Add(btnLogout);
            Controls.Add(btnDeposit);
            Controls.Add(btnCheckBalance);
            Controls.Add(txtbAmount);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            Text = "ATM Interface";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtbAmount;
        private Button btnCheckBalance;
        private Button btnDeposit;
        private Button btnLogout;
        private Button btnWithdraw;
        private Label lblBalance;
        private Label label3;
    }
}
