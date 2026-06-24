using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp5
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, double> fuels;
        private readonly Dictionary<CheckBox, (TextBox price, TextBox qty, double cost)> cafeItems;
        private double totalRevenue;

        public Form1()
        {
            InitializeComponent();
            ApplyStyles();

            fuels = new Dictionary<string, double>
            {
                { "A-92", 52.50 },
                { "A-95", 56.80 },
                { "A-98", 61.20 },
                { "Дизель", 55.00 }
            };

            cafeItems = new Dictionary<CheckBox, (TextBox, TextBox, double)>
            {
                { cbHotDog, (txtHotDogPrice, txtHotDogQty, 85) },
                { cbBurger, (txtBurgerPrice, txtBurgerQty, 120) },
                { cbFries, (txtFriesPrice, txtFriesQty, 65) },
                { cbCola, (txtColaPrice, txtColaQty, 45) }
            };

            cmbFuel.Items.AddRange(fuels.Keys.ToArray());
            cmbFuel.SelectedIndex = 0;

            foreach (var (_, (priceBox, qtyBox, cost)) in cafeItems)
            {
                priceBox.Text = cost.ToString("F0");
                priceBox.ReadOnly = true;
                qtyBox.Enabled = false;
            }

            txtFuelPrice.ReadOnly = true;
            rbLiters.Checked = true;
            UpdateFuelPaymentMode();

            timer1.Interval = 10000;
            UpdateDailyRevenueDisplay();
        }

        private void ApplyStyles()
        {
            BackColor = Color.FromArgb(245, 248, 252);
            Font = new Font("Segoe UI", 9F);

            Text = "BestOil — Автозаправка";

            foreach (Control control in Controls)
            {
                if (control is GroupBox groupBox)
                {
                    groupBox.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
                    groupBox.ForeColor = Color.FromArgb(30, 60, 100);
                }
            }

            btnCalculate.BackColor = Color.FromArgb(0, 120, 215);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnCalculate.Cursor = Cursors.Hand;

            lblFuelTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCafeTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblGrandTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblGrandTotal.ForeColor = Color.FromArgb(0, 100, 0);
            lblDailyRevenue.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblDailyRevenue.ForeColor = Color.FromArgb(180, 90, 0);
        }

        private void cmbFuel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFuel.SelectedItem is string fuel)
                txtFuelPrice.Text = fuels[fuel].ToString("F2");
        }

        private void rbLiters_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbLiters.Checked)
                return;

            txtLiters.Enabled = true;
            txtMoney.Enabled = false;
            txtMoney.Clear();
            UpdateFuelPaymentMode();
        }

        private void rbMoney_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbMoney.Checked)
                return;

            txtMoney.Enabled = true;
            txtLiters.Enabled = false;
            txtLiters.Clear();
            UpdateFuelPaymentMode();
        }

        private void UpdateFuelPaymentMode()
        {
            if (rbMoney.Checked)
            {
                groupBoxFuelPay.Text = "К выдаче";
                lblFuelUnit.Text = "л";
            }
            else
            {
                groupBoxFuelPay.Text = "К оплате";
                lblFuelUnit.Text = "грн";
            }

            lblFuelTotal.Text = "0.00";
        }

        private void CafeItem_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is not CheckBox checkBox || !cafeItems.TryGetValue(checkBox, out var item))
                return;

            item.qty.Enabled = checkBox.Checked;
            if (!checkBox.Checked)
                item.qty.Clear();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtFuelPrice.Text, out double fuelPrice))
            {
                MessageBox.Show("Не удалось определить цену топлива.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double fuelTotal = 0;

            if (rbLiters.Checked)
            {
                if (!double.TryParse(txtLiters.Text, out double liters) || liters <= 0)
                {
                    MessageBox.Show("Введите количество литров.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                fuelTotal = liters * fuelPrice;
                lblFuelTotal.Text = fuelTotal.ToString("F2");
            }
            else
            {
                if (!double.TryParse(txtMoney.Text, out double money) || money <= 0)
                {
                    MessageBox.Show("Введите сумму для заправки.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double liters = money / fuelPrice;
                fuelTotal = money;
                lblFuelTotal.Text = liters.ToString("F2");
            }

            double cafeTotal = 0;

            foreach (var (checkBox, (_, qtyBox, cost)) in cafeItems)
            {
                if (!checkBox.Checked)
                    continue;

                if (!int.TryParse(qtyBox.Text, out int qty) || qty <= 0)
                {
                    MessageBox.Show("Укажите количество для выбранных товаров кафе.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                cafeTotal += qty * cost;
            }

            double grandTotal = fuelTotal + cafeTotal;

            lblCafeTotal.Text = cafeTotal.ToString("F2");
            lblGrandTotal.Text = grandTotal.ToString("F2");

            totalRevenue += grandTotal;
            UpdateDailyRevenueDisplay();

            timer1.Start();
        }

        private void UpdateDailyRevenueDisplay()
        {
            lblDailyRevenue.Text = $"Выручка за день: {totalRevenue:F2} грн";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            DialogResult result = MessageBox.Show(
                "Очистить форму для следующего клиента?",
                "Новый клиент",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                ClearForm();
            else
                timer1.Start();
        }

        private void ClearForm()
        {
            cmbFuel.SelectedIndex = 0;

            txtLiters.Clear();
            txtMoney.Clear();

            foreach (var (checkBox, (_, qtyBox, _)) in cafeItems)
            {
                checkBox.Checked = false;
                qtyBox.Clear();
                qtyBox.Enabled = false;
            }

            lblFuelTotal.Text = "0.00";
            lblCafeTotal.Text = "0.00";
            lblGrandTotal.Text = "0.00";

            rbLiters.Checked = true;
            UpdateFuelPaymentMode();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            MessageBox.Show(
                $"Выручка за день: {totalRevenue:F2} грн",
                "Конец рабочего дня",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
