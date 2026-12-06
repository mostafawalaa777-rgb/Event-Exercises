namespace Events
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
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            lblOldTemprature = new Label();
            lblNewTemprature = new Label();
            lblDifference = new Label();
            lblChangedDate = new Label();
            btnSet = new Button();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label1.Location = new Point(314, 11);
            label1.Name = "label1";
            label1.Size = new Size(205, 35);
            label1.TabIndex = 0;
            label1.Text = "Set Temprature:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(277, 348);
            label2.Name = "label2";
            label2.Size = new Size(178, 35);
            label2.TabIndex = 1;
            label2.Text = "Changed Date:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F);
            label3.Location = new Point(321, 296);
            label3.Name = "label3";
            label3.Size = new Size(134, 35);
            label3.TabIndex = 2;
            label3.Text = "Difference:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15F);
            label4.Location = new Point(251, 244);
            label4.Name = "label4";
            label4.Size = new Size(204, 35);
            label4.TabIndex = 3;
            label4.Text = "New Temprature:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15F);
            label5.Location = new Point(261, 192);
            label5.Name = "label5";
            label5.Size = new Size(194, 35);
            label5.TabIndex = 4;
            label5.Text = "Old Temprature:";
            // 
            // lblOldTemprature
            // 
            lblOldTemprature.AutoSize = true;
            lblOldTemprature.Font = new Font("Segoe UI", 15F);
            lblOldTemprature.ForeColor = Color.FromArgb(192, 0, 0);
            lblOldTemprature.Location = new Point(485, 187);
            lblOldTemprature.Name = "lblOldTemprature";
            lblOldTemprature.Size = new Size(48, 35);
            lblOldTemprature.TabIndex = 8;
            lblOldTemprature.Text = "???";
            // 
            // lblNewTemprature
            // 
            lblNewTemprature.AutoSize = true;
            lblNewTemprature.Font = new Font("Segoe UI", 15F);
            lblNewTemprature.ForeColor = Color.FromArgb(192, 0, 0);
            lblNewTemprature.Location = new Point(485, 241);
            lblNewTemprature.Name = "lblNewTemprature";
            lblNewTemprature.Size = new Size(48, 35);
            lblNewTemprature.TabIndex = 7;
            lblNewTemprature.Text = "???";
            // 
            // lblDifference
            // 
            lblDifference.AutoSize = true;
            lblDifference.Font = new Font("Segoe UI", 15F);
            lblDifference.ForeColor = Color.FromArgb(192, 0, 0);
            lblDifference.Location = new Point(485, 295);
            lblDifference.Name = "lblDifference";
            lblDifference.Size = new Size(48, 35);
            lblDifference.TabIndex = 6;
            lblDifference.Text = "???";
            // 
            // lblChangedDate
            // 
            lblChangedDate.AutoSize = true;
            lblChangedDate.Font = new Font("Segoe UI", 15F);
            lblChangedDate.ForeColor = Color.FromArgb(192, 0, 0);
            lblChangedDate.Location = new Point(485, 349);
            lblChangedDate.Name = "lblChangedDate";
            lblChangedDate.Size = new Size(48, 35);
            lblChangedDate.TabIndex = 5;
            lblChangedDate.Text = "???";
            // 
            // btnSet
            // 
            btnSet.BackColor = Color.FromArgb(192, 64, 0);
            btnSet.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnSet.Location = new Point(358, 114);
            btnSet.Name = "btnSet";
            btnSet.Size = new Size(107, 45);
            btnSet.TabIndex = 9;
            btnSet.Text = "Set";
            btnSet.UseVisualStyleBackColor = false;
            btnSet.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(261, 62);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(287, 36);
            textBox1.TabIndex = 10;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // Form1
            // 
            AcceptButton = btnSet;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(textBox1);
            Controls.Add(btnSet);
            Controls.Add(lblOldTemprature);
            Controls.Add(lblNewTemprature);
            Controls.Add(lblDifference);
            Controls.Add(lblChangedDate);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lblOldTemprature;
        private Label lblNewTemprature;
        private Label lblDifference;
        private Label lblChangedDate;
        private Button btnSet;
        private TextBox textBox1;
    }
}
