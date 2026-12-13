namespace App
{
    partial class TransferForm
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
            this.TargetAcount = new System.Windows.Forms.ComboBox();
            this.ChoiseAcount = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TargetAcount
            // 
            this.TargetAcount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TargetAcount.FormattingEnabled = true;
            this.TargetAcount.Location = new System.Drawing.Point(233, 150);
            this.TargetAcount.Name = "TargetAcount";
            this.TargetAcount.Size = new System.Drawing.Size(208, 21);
            this.TargetAcount.TabIndex = 0;
            // 
            // ChoiseAcount
            // 
            this.ChoiseAcount.Location = new System.Drawing.Point(270, 177);
            this.ChoiseAcount.Name = "ChoiseAcount";
            this.ChoiseAcount.Size = new System.Drawing.Size(129, 36);
            this.ChoiseAcount.TabIndex = 1;
            this.ChoiseAcount.Text = "Перевести";
            this.ChoiseAcount.UseVisualStyleBackColor = true;
            this.ChoiseAcount.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // TransferForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ChoiseAcount);
            this.Controls.Add(this.TargetAcount);
            this.Name = "TransferForm";
            this.Text = "TransferForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox TargetAcount;
        private System.Windows.Forms.Button ChoiseAcount;
    }
}