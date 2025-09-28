namespace Dz_curency_convertor_CSharp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox comboBoxCurrency;
        private System.Windows.Forms.TextBox textBoxAmount;
        private System.Windows.Forms.Button buttonConvert;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonSwitch;
        private System.Windows.Forms.Label labelMode;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            comboBoxCurrency = new ComboBox();
            textBoxAmount = new TextBox();
            buttonConvert = new Button();
            labelResult = new Label();
            label1 = new Label();
            label2 = new Label();
            buttonSwitch = new Button();
            labelMode = new Label();
            SuspendLayout();
            // 
            // comboBoxCurrency
            // 
            comboBoxCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCurrency.FormattingEnabled = true;
            comboBoxCurrency.Location = new Point(120, 20);
            comboBoxCurrency.Name = "comboBoxCurrency";
            comboBoxCurrency.Size = new Size(150, 28);
            comboBoxCurrency.TabIndex = 0;
            // 
            // textBoxAmount
            // 
            textBoxAmount.Location = new Point(120, 60);
            textBoxAmount.Name = "textBoxAmount";
            textBoxAmount.Size = new Size(150, 27);
            textBoxAmount.TabIndex = 1;
            // 
            // buttonConvert
            // 
            buttonConvert.Location = new Point(120, 100);
            buttonConvert.Name = "buttonConvert";
            buttonConvert.Size = new Size(150, 30);
            buttonConvert.TabIndex = 2;
            buttonConvert.Text = "Конвертувати";
            buttonConvert.UseVisualStyleBackColor = true;
            buttonConvert.Click += buttonConvert_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelResult.Location = new Point(73, 227);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(0, 23);
            labelResult.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 20);
            label1.Name = "label1";
            label1.Size = new Size(63, 20);
            label1.TabIndex = 4;
            label1.Text = "Валюта:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 60);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 5;
            label2.Text = "Сума:";
            // 
            // buttonSwitch
            // 
            buttonSwitch.Location = new Point(120, 140);
            buttonSwitch.Name = "buttonSwitch";
            buttonSwitch.Size = new Size(150, 30);
            buttonSwitch.TabIndex = 6;
            buttonSwitch.Text = "Змінити напрямок";
            buttonSwitch.UseVisualStyleBackColor = true;
            buttonSwitch.Click += buttonSwitch_Click;
            // 
            // labelMode
            // 
            labelMode.AutoSize = true;
            labelMode.Location = new Point(64, 300);
            labelMode.Name = "labelMode";
            labelMode.Size = new Size(206, 20);
            labelMode.TabIndex = 7;
            labelMode.Text = "Конвертація: Валюта → UAH";
            // 
            // Form1
            // 
            ClientSize = new Size(350, 346);
            Controls.Add(labelMode);
            Controls.Add(buttonSwitch);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(labelResult);
            Controls.Add(buttonConvert);
            Controls.Add(textBoxAmount);
            Controls.Add(comboBoxCurrency);
            Name = "Form1";
            Text = "Конвертер валют";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
