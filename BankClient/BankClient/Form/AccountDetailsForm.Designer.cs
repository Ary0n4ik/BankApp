namespace App
{
    partial class AccountDetailsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ShowBalance = new System.Windows.Forms.Label();
            this.WindrowButton = new System.Windows.Forms.Button();
            this.DepositButton = new System.Windows.Forms.Button();
            this.InputMonneyBox = new System.Windows.Forms.TextBox();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.HistoryBox = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // ShowBalance
            // 
            this.ShowBalance.AutoSize = true;
            this.ShowBalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ShowBalance.Location = new System.Drawing.Point(35, 36);
            this.ShowBalance.Name = "ShowBalance";
            this.ShowBalance.Size = new System.Drawing.Size(159, 20);
            this.ShowBalance.TabIndex = 0;
            this.ShowBalance.Text = "Баланс: 0.00 RUB";
            // 
            // WindrowButton
            // 
            this.WindrowButton.Location = new System.Drawing.Point(145, 100);
            this.WindrowButton.Name = "WindrowButton";
            this.WindrowButton.Size = new System.Drawing.Size(100, 30);
            this.WindrowButton.TabIndex = 1;
            this.WindrowButton.Text = "Снять";
            this.WindrowButton.UseVisualStyleBackColor = true;
            this.WindrowButton.Click += new System.EventHandler(this.Windraw_Click);
            // 
            // DepositButton
            // 
            this.DepositButton.Location = new System.Drawing.Point(39, 100);
            this.DepositButton.Name = "DepositButton";
            this.DepositButton.Size = new System.Drawing.Size(100, 30);
            this.DepositButton.TabIndex = 2;
            this.DepositButton.Text = "Пополнить";
            this.DepositButton.UseVisualStyleBackColor = true;
            this.DepositButton.Click += new System.EventHandler(this.Deposit_Click);
            // 
            // InputMonneyBox
            // 
            this.InputMonneyBox.Location = new System.Drawing.Point(39, 69);
            this.InputMonneyBox.Name = "InputMonneyBox";
            this.InputMonneyBox.Size = new System.Drawing.Size(206, 20);
            this.InputMonneyBox.TabIndex = 3;
            // 
            // cmbCurrency
            // 
            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurrency.FormattingEnabled = true;
            this.cmbCurrency.Location = new System.Drawing.Point(251, 68);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.Size = new System.Drawing.Size(80, 21);
            this.cmbCurrency.TabIndex = 4;
            // 
            // HistoryBox
            // 
            this.HistoryBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.HistoryBox.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HistoryBox.Location = new System.Drawing.Point(39, 150);
            this.HistoryBox.Name = "HistoryBox";
            this.HistoryBox.ReadOnly = true;
            this.HistoryBox.Size = new System.Drawing.Size(740, 250);
            this.HistoryBox.TabIndex = 5;
            this.HistoryBox.Text = "";
            // 
            // AccountDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.HistoryBox);
            this.Controls.Add(this.cmbCurrency);
            this.Controls.Add(this.InputMonneyBox);
            this.Controls.Add(this.DepositButton);
            this.Controls.Add(this.WindrowButton);
            this.Controls.Add(this.ShowBalance);
            this.Name = "AccountDetailsForm";
            this.Text = "Детали счёта";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ShowBalance;
        private System.Windows.Forms.Button WindrowButton;
        private System.Windows.Forms.Button DepositButton;
        private System.Windows.Forms.TextBox InputMonneyBox;
        private System.Windows.Forms.ComboBox cmbCurrency;
        private System.Windows.Forms.RichTextBox HistoryBox;
    }
}