namespace ConversionApp
{
    partial class temperature
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelInput;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.ComboBox cmbInputUnit;
        private System.Windows.Forms.ComboBox cmbOutputUnit;
        private System.Windows.Forms.Label labelOutputUnit;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Label lblResult;

        // Added these two labels for "From" and "To"
        private System.Windows.Forms.Label labelFrom;
        private System.Windows.Forms.Label labelTo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            labelInput = new System.Windows.Forms.Label();
            txtInput = new System.Windows.Forms.TextBox();
            cmbInputUnit = new System.Windows.Forms.ComboBox();
            cmbOutputUnit = new System.Windows.Forms.ComboBox();
            labelOutputUnit = new System.Windows.Forms.Label();
            btnConvert = new System.Windows.Forms.Button();
            lblResult = new System.Windows.Forms.Label();
            labelFrom = new System.Windows.Forms.Label();
            labelTo = new System.Windows.Forms.Label();

            SuspendLayout();

            // 
            // labelInput
            // 
            labelInput.AutoSize = true;
            labelInput.Location = new System.Drawing.Point(44, 38);
            labelInput.Name = "labelInput";
            labelInput.Size = new System.Drawing.Size(107, 15);
            labelInput.TabIndex = 0;
            labelInput.Text = "Enter Temperature:";
            // 
            // txtInput
            // 
            txtInput.Location = new System.Drawing.Point(166, 35);
            txtInput.Name = "txtInput";
            txtInput.Size = new System.Drawing.Size(106, 23);
            txtInput.TabIndex = 1;
            // 
            // labelFrom
            // 
            labelFrom.AutoSize = true;
            labelFrom.Location = new System.Drawing.Point(289, 15);
            labelFrom.Name = "labelFrom";
            labelFrom.Size = new System.Drawing.Size(36, 15);
            labelFrom.TabIndex = 7;
            labelFrom.Text = "From:";
            // 
            // cmbInputUnit
            // 
            cmbInputUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbInputUnit.FormattingEnabled = true;
            cmbInputUnit.Items.AddRange(new object[] { "Celsius", "Fahrenheit", "Kelvin" });
            cmbInputUnit.Location = new System.Drawing.Point(289, 34);
            cmbInputUnit.Name = "cmbInputUnit";
            cmbInputUnit.Size = new System.Drawing.Size(106, 23);
            cmbInputUnit.TabIndex = 2;
            // 
            // labelTo
            // 
            labelTo.AutoSize = true;
            labelTo.Location = new System.Drawing.Point(289, 56);
            labelTo.Name = "labelTo";
            labelTo.Size = new System.Drawing.Size(23, 15);
            labelTo.TabIndex = 8;
            labelTo.Text = "To:";
            // 
            // cmbOutputUnit
            // 
            cmbOutputUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbOutputUnit.FormattingEnabled = true;
            cmbOutputUnit.Items.AddRange(new object[] { "Celsius", "Fahrenheit", "Kelvin" });
            cmbOutputUnit.Location = new System.Drawing.Point(289, 72);
            cmbOutputUnit.Name = "cmbOutputUnit";
            cmbOutputUnit.Size = new System.Drawing.Size(106, 23);
            cmbOutputUnit.TabIndex = 4;
            // 
            // labelOutputUnit
            // 
            labelOutputUnit.AutoSize = true;
            labelOutputUnit.Location = new System.Drawing.Point(44, 75);
            labelOutputUnit.Name = "labelOutputUnit";
            labelOutputUnit.Size = new System.Drawing.Size(135, 15);
            labelOutputUnit.TabIndex = 3;
            labelOutputUnit.Text = "Convert To (Select Unit):";
            // 
            // btnConvert
            // 
            btnConvert.Location = new System.Drawing.Point(166, 112);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new System.Drawing.Size(105, 33);
            btnConvert.TabIndex = 5;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            lblResult.Location = new System.Drawing.Point(44, 169);
            lblResult.Name = "lblResult";
            lblResult.Size = new System.Drawing.Size(59, 17);
            lblResult.TabIndex = 6;
            lblResult.Text = "Result:";
            // 
            // temperature (Form)
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(438, 234);
            Controls.Add(labelFrom);
            Controls.Add(labelTo);
            Controls.Add(lblResult);
            Controls.Add(btnConvert);
            Controls.Add(cmbOutputUnit);
            Controls.Add(labelOutputUnit);
            Controls.Add(cmbInputUnit);
            Controls.Add(txtInput);
            Controls.Add(labelInput);
            Name = "temperature";
            Text = "Temperature Converter";

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
