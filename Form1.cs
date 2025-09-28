using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Windows.Forms;

namespace Dz_curency_convertor_CSharp
{
    public partial class Form1 : Form
    {
        private ExchangeRate[] rates;
        private bool convertToUAH = true; // true = в UAH, false = з UAH

        public Form1()
        {
            InitializeComponent();
            LoadRatesAsync();
        }

        private void LoadRatesAsync()
        {
            ThreadPool.QueueUserWorkItem(async _ =>
            {
                try
                {
                    using (HttpClient client = new HttpClient())
                    {
                        string url = "https://api.privatbank.ua/p24api/pubinfo?exchange&coursid=5";
                        string json = await client.GetStringAsync(url);

                        rates = JsonSerializer.Deserialize<ExchangeRate[]>(json);

                        this.Invoke((Action)(() =>
                        {
                            comboBoxCurrency.Items.Clear();
                            foreach (var r in rates)
                                comboBoxCurrency.Items.Add(r.ccy);

                            if (comboBoxCurrency.Items.Count > 0)
                                comboBoxCurrency.SelectedIndex = 0;
                        }));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка: " + ex.Message);
                }
            });
        }

        private void buttonConvert_Click(object sender, EventArgs e)
        {
            if (rates == null) return;

            if (decimal.TryParse(textBoxAmount.Text, out decimal amount))
            {
                string selected = comboBoxCurrency.SelectedItem.ToString();
                var rate = Array.Find(rates, r => r.ccy == selected);

                if (rate != null)
                {
                    if (convertToUAH)
                    {
                        decimal result = amount * decimal.Parse(rate.sale.Replace('.', ','));
                        labelResult.Text = $"{amount} {selected} = {result:F2} UAH";
                    }
                    else
                    {
                        decimal result = amount / decimal.Parse(rate.buy.Replace('.', ','));
                        labelResult.Text = $"{amount} UAH = {result:F2} {selected}";
                    }
                }
            }
            else
            {
                MessageBox.Show("Введіть правильне число!");
            }
        }

        private void buttonSwitch_Click(object sender, EventArgs e)
        {
            convertToUAH = !convertToUAH;
            if (convertToUAH)
                labelMode.Text = "Конвертація: Валюта ? UAH";
            else
                labelMode.Text = "Конвертація: UAH ? Валюта";
        }
    }

    public class ExchangeRate
    {
        public string ccy { get; set; }
        public string base_ccy { get; set; }
        public string buy { get; set; }
        public string sale { get; set; }
    }
}
