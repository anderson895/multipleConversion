using System;
using System.Text;
using System.Windows.Forms;

namespace ConversionApp
{
    public partial class encryptAndDecrypt : Form
    {
        private string key = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public encryptAndDecrypt()
        {
            InitializeComponent();
            SetupUI();
        }

        private TextBox txtInput, txtOutput;
        private Button btnEncrypt, btnDecrypt;
        private Label lblInput, lblOutput;

        private void SetupUI()
        {
            this.Text = "Vigenère Cipher - No Key Mode";
            this.Size = new System.Drawing.Size(500, 300);

            lblInput = new Label() { Text = "Input Text:", Top = 20, Left = 20, Width = 100 };
            txtInput = new TextBox() { Top = 40, Left = 20, Width = 400 };

            lblOutput = new Label() { Text = "Output Text:", Top = 80, Left = 20, Width = 100 };
            txtOutput = new TextBox() { Top = 100, Left = 20, Width = 400 };

            btnEncrypt = new Button() { Text = "Encrypt", Top = 150, Left = 20, Width = 100 };
            btnDecrypt = new Button() { Text = "Decrypt", Top = 150, Left = 140, Width = 100 };

            btnEncrypt.Click += BtnEncrypt_Click;
            btnDecrypt.Click += BtnDecrypt_Click;

            this.Controls.Add(lblInput);
            this.Controls.Add(txtInput);
            this.Controls.Add(lblOutput);
            this.Controls.Add(txtOutput);
            this.Controls.Add(btnEncrypt);
            this.Controls.Add(btnDecrypt);
        }

        private void BtnEncrypt_Click(object sender, EventArgs e)
        {
            txtOutput.Text = VigenereEncrypt(txtInput.Text.ToUpper(), key);
        }

        private void BtnDecrypt_Click(object sender, EventArgs e)
        {
            txtOutput.Text = VigenereDecrypt(txtInput.Text.ToUpper(), key);
        }

        private string VigenereEncrypt(string text, string key)
        {
            StringBuilder result = new StringBuilder();
            int keyIndex = 0;

            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    char baseChar = char.IsUpper(c) ? 'A' : 'a';
                    int encryptedChar = ((c - baseChar) + (key[keyIndex % key.Length] - 'A')) % 26;
                    result.Append((char)(encryptedChar + baseChar));
                    keyIndex++;
                }
                else
                {
                    result.Append(c);
                }
            }
            return result.ToString();
        }

        private string VigenereDecrypt(string text, string key)
        {
            StringBuilder result = new StringBuilder();
            int keyIndex = 0;

            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    char baseChar = char.IsUpper(c) ? 'A' : 'a';
                    int decryptedChar = ((c - baseChar) - (key[keyIndex % key.Length] - 'A') + 26) % 26;
                    result.Append((char)(decryptedChar + baseChar));
                    keyIndex++;
                }
                else
                {
                    result.Append(c);
                }
            }
            return result.ToString();
        }
    }
}
