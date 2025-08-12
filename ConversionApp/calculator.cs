using System;
using System.Data;  // For DataTable.Compute to evaluate expressions
using System.Windows.Forms;

namespace ConversionApp
{
    public partial class calculator : Form
    {
        public calculator()
        {
            InitializeComponent();
            InitializeCalculatorUI();
        }

        private TextBox display;
        private Button[] digitButtons;
        private Button btnAdd, btnSub, btnMul, btnDiv, btnClear, btnEqual;

        private void InitializeCalculatorUI()
        {
            // Set form properties
            this.Text = "Calculator";
            this.Size = new System.Drawing.Size(320, 400);

            // Create display textbox
            display = new TextBox();
            display.Font = new System.Drawing.Font("Segoe UI", 18F);
            display.Location = new System.Drawing.Point(10, 10);
            display.Width = 280;
            display.Height = 40;
            display.ReadOnly = true;
            display.TextAlign = HorizontalAlignment.Right;
            this.Controls.Add(display);

            // Create digit buttons (0-9)
            digitButtons = new Button[10];
            for (int i = 0; i <= 9; i++)
            {
                digitButtons[i] = new Button();
                digitButtons[i].Text = i.ToString();
                digitButtons[i].Width = 60;
                digitButtons[i].Height = 40;
                digitButtons[i].Font = new System.Drawing.Font("Segoe UI", 14F);
                digitButtons[i].Click += DigitButton_Click;
                this.Controls.Add(digitButtons[i]);
            }

            // Place digit buttons on form (3x3 grid + 0 button)
            int startX = 10, startY = 60;
            int spacing = 70;

            // Digits 1 to 9 in 3x3 grid
            int digit = 1;
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    digitButtons[digit].Location = new System.Drawing.Point(startX + col * spacing, startY + row * spacing);
                    digit++;
                }
            }

            // Digit 0 button centered below
            digitButtons[0].Location = new System.Drawing.Point(startX + spacing, startY + 3 * spacing);

            // Create operator buttons
            btnAdd = CreateOperatorButton("+", startX + 3 * spacing, startY);
            btnSub = CreateOperatorButton("-", startX + 3 * spacing, startY + spacing);
            btnMul = CreateOperatorButton("*", startX + 3 * spacing, startY + 2 * spacing);
            btnDiv = CreateOperatorButton("/", startX + 3 * spacing, startY + 3 * spacing);

            btnClear = new Button();
            btnClear.Text = "C";
            btnClear.Width = 60;
            btnClear.Height = 40;
            btnClear.Font = new System.Drawing.Font("Segoe UI", 14F);
            btnClear.Location = new System.Drawing.Point(startX, startY + 3 * spacing);
            btnClear.Click += BtnClear_Click;
            this.Controls.Add(btnClear);

            btnEqual = new Button();
            btnEqual.Text = "=";
            btnEqual.Width = 60;
            btnEqual.Height = 40;
            btnEqual.Font = new System.Drawing.Font("Segoe UI", 14F);
            btnEqual.Location = new System.Drawing.Point(startX + 2 * spacing, startY + 3 * spacing);
            btnEqual.Click += BtnEqual_Click;
            this.Controls.Add(btnEqual);
        }

        private Button CreateOperatorButton(string opText, int x, int y)
        {
            Button btn = new Button();
            btn.Text = opText;
            btn.Width = 60;
            btn.Height = 40;
            btn.Font = new System.Drawing.Font("Segoe UI", 14F);
            btn.Location = new System.Drawing.Point(x, y);
            btn.Click += OperatorButton_Click;
            this.Controls.Add(btn);
            return btn;
        }

        private void DigitButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            display.Text += btn.Text;
        }

        private void OperatorButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (display.Text.Length == 0)
                return;

            char lastChar = display.Text[display.Text.Length - 1];
            // Prevent adding two operators in a row
            if ("+-*/".Contains(lastChar))
            {
                display.Text = display.Text.Remove(display.Text.Length - 1) + btn.Text;
            }
            else
            {
                display.Text += btn.Text;
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            display.Text = "";
        }

        private void BtnEqual_Click(object sender, EventArgs e)
        {
            try
            {
                // Evaluate the expression using DataTable.Compute
                var result = new DataTable().Compute(display.Text, null);
                display.Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Invalid expression!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
