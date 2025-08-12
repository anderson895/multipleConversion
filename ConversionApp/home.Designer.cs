namespace ConversionApp
{
    partial class home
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
            btnTemperature = new Button();
            btnCurrency = new Button();
            btnCalculator = new Button();
            btnEncryptDecrypt = new Button();
            btnUsers = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // btnTemperature
            // 
            btnTemperature.Location = new Point(436, 150);
            btnTemperature.Name = "btnTemperature";
            btnTemperature.Size = new Size(108, 67);
            btnTemperature.TabIndex = 0;
            btnTemperature.Text = "Temperature Conversion";
            btnTemperature.UseVisualStyleBackColor = true;
            btnTemperature.Click += btnTemperature_Click;
            // 
            // btnCurrency
            // 
            btnCurrency.Location = new Point(436, 27);
            btnCurrency.Name = "btnCurrency";
            btnCurrency.Size = new Size(108, 70);
            btnCurrency.TabIndex = 1;
            btnCurrency.Text = "Currency";
            btnCurrency.UseVisualStyleBackColor = true;
            btnCurrency.Click += btnCurrency_Click;
            // 
            // btnCalculator
            // 
            btnCalculator.Location = new Point(22, 27);
            btnCalculator.Name = "btnCalculator";
            btnCalculator.Size = new Size(106, 64);
            btnCalculator.TabIndex = 2;
            btnCalculator.Text = "Calculator";
            btnCalculator.UseVisualStyleBackColor = true;
            btnCalculator.Click += btnCalculator_Click;
            // 
            // btnEncryptDecrypt
            // 
            btnEncryptDecrypt.Location = new Point(22, 150);
            btnEncryptDecrypt.Name = "btnEncryptDecrypt";
            btnEncryptDecrypt.Size = new Size(106, 58);
            btnEncryptDecrypt.TabIndex = 3;
            btnEncryptDecrypt.Text = "Encryption \r\nand \r\nDecryption";
            btnEncryptDecrypt.UseVisualStyleBackColor = true;
            btnEncryptDecrypt.Click += btnEncryptDecrypt_Click;
            // 
            // btnUsers
            // 
            btnUsers.Location = new Point(212, 30);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(129, 65);
            btnUsers.TabIndex = 4;
            btnUsers.Text = "Users";
            btnUsers.UseVisualStyleBackColor = true;
            btnUsers.Click += btnUsers_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(212, 150);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(136, 58);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(625, 277);
            Controls.Add(btnLogout);
            Controls.Add(btnUsers);
            Controls.Add(btnEncryptDecrypt);
            Controls.Add(btnCalculator);
            Controls.Add(btnCurrency);
            Controls.Add(btnTemperature);
            Name = "home";
            Text = "home";
            ResumeLayout(false);
        }

        #endregion

        private Button btnTemperature;
        private Button btnCurrency;
        private Button btnCalculator;
        private Button btnEncryptDecrypt;
        private Button btnUsers;
        private Button btnLogout;
    }
}