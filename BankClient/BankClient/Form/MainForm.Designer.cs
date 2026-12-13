namespace App
{
    partial class MainForm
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
            ShowAcount = new Label();
            AcountBox = new ComboBox();
            OpenAcount = new Button();
            CloseAcounrButton = new Button();
            CreateAcountButton = new Button();
            SuspendLayout();
            // 
            // ShowAcount
            // 
            ShowAcount.AutoSize = true;
            ShowAcount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ShowAcount.Location = new Point(288, 123);
            ShowAcount.Margin = new Padding(4, 0, 4, 0);
            ShowAcount.Name = "ShowAcount";
            ShowAcount.Size = new Size(138, 20);
            ShowAcount.TabIndex = 0;
            ShowAcount.Text = "Список счетов:";
            // 
            // AcountBox
            // 
            AcountBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AcountBox.FormattingEnabled = true;
            AcountBox.Location = new Point(161, 150);
            AcountBox.Margin = new Padding(4, 3, 4, 3);
            AcountBox.Name = "AcountBox";
            AcountBox.Size = new Size(440, 23);
            AcountBox.TabIndex = 1;
            // 
            // OpenAcount
            // 
            OpenAcount.Location = new Point(314, 181);
            OpenAcount.Margin = new Padding(4, 3, 4, 3);
            OpenAcount.Name = "OpenAcount";
            OpenAcount.Size = new Size(120, 37);
            OpenAcount.TabIndex = 2;
            OpenAcount.Text = "Открытть";
            OpenAcount.UseVisualStyleBackColor = true;
            OpenAcount.Click += btnOpen_Click;
            // 
            // CloseAcounrButton
            // 
            CloseAcounrButton.Location = new Point(314, 225);
            CloseAcounrButton.Margin = new Padding(4, 3, 4, 3);
            CloseAcounrButton.Name = "CloseAcounrButton";
            CloseAcounrButton.Size = new Size(120, 33);
            CloseAcounrButton.TabIndex = 3;
            CloseAcounrButton.Text = "Закрыть";
            CloseAcounrButton.UseVisualStyleBackColor = true;
            CloseAcounrButton.Click += btnCloseAccount_Click;
            // 
            // CreateAcountButton
            // 
            CreateAcountButton.Location = new Point(314, 265);
            CreateAcountButton.Margin = new Padding(4, 3, 4, 3);
            CreateAcountButton.Name = "CreateAcountButton";
            CreateAcountButton.Size = new Size(120, 31);
            CreateAcountButton.TabIndex = 4;
            CreateAcountButton.Text = "Создать счёт";
            CreateAcountButton.UseVisualStyleBackColor = true;
            CreateAcountButton.Click += CreateAcountButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 519);
            Controls.Add(CreateAcountButton);
            Controls.Add(CloseAcounrButton);
            Controls.Add(OpenAcount);
            Controls.Add(AcountBox);
            Controls.Add(ShowAcount);
            Margin = new Padding(4, 3, 4, 3);
            Name = "MainForm";
            Text = "MainForm";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ShowAcount;
        private System.Windows.Forms.ComboBox AcountBox;
        private System.Windows.Forms.Button OpenAcount;
        private System.Windows.Forms.Button CloseAcounrButton;
        private System.Windows.Forms.Button CreateAcountButton;
    }
}