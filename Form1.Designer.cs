namespace WinFormsApp5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            components = new System.ComponentModel.Container();
            cmbFuel = new ComboBox();
            groupBox1 = new GroupBox();
            lblFuelUnit = new Label();
            lblLitersUnit = new Label();
            lblMoneyUnit = new Label();
            lblPriceUnit = new Label();
            groupBoxFuelPay = new GroupBox();
            lblFuelTotal = new Label();
            txtMoney = new TextBox();
            txtLiters = new TextBox();
            groupBox2 = new GroupBox();
            rbMoney = new RadioButton();
            rbLiters = new RadioButton();
            txtFuelPrice = new TextBox();
            lblFuelLabel = new Label();
            groupBox4 = new GroupBox();
            groupBoxCafePay = new GroupBox();
            lblCafeUnit = new Label();
            lblCafeTotal = new Label();
            txtColaQty = new TextBox();
            txtFriesQty = new TextBox();
            txtBurgerQty = new TextBox();
            txtHotDogQty = new TextBox();
            txtColaPrice = new TextBox();
            txtFriesPrice = new TextBox();
            txtBurgerPrice = new TextBox();
            txtHotDogPrice = new TextBox();
            label7 = new Label();
            label6 = new Label();
            cbCola = new CheckBox();
            cbFries = new CheckBox();
            cbBurger = new CheckBox();
            cbHotDog = new CheckBox();
            groupBox6 = new GroupBox();
            lblDailyRevenue = new Label();
            lblGrandTotal = new Label();
            lblGrandUnit = new Label();
            btnCalculate = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            groupBox1.SuspendLayout();
            groupBoxFuelPay.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBoxCafePay.SuspendLayout();
            groupBox6.SuspendLayout();
            SuspendLayout();
            // 
            // cmbFuel
            // 
            cmbFuel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFuel.FormattingEnabled = true;
            cmbFuel.Location = new Point(159, 43);
            cmbFuel.Name = "cmbFuel";
            cmbFuel.Size = new Size(109, 23);
            cmbFuel.TabIndex = 0;
            cmbFuel.SelectedIndexChanged += cmbFuel_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblLitersUnit);
            groupBox1.Controls.Add(lblMoneyUnit);
            groupBox1.Controls.Add(lblPriceUnit);
            groupBox1.Controls.Add(groupBoxFuelPay);
            groupBox1.Controls.Add(txtMoney);
            groupBox1.Controls.Add(txtLiters);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(txtFuelPrice);
            groupBox1.Controls.Add(lblFuelLabel);
            groupBox1.Controls.Add(cmbFuel);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(313, 373);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Автозаправка";
            // 
            // lblLitersUnit
            // 
            lblLitersUnit.AutoSize = true;
            lblLitersUnit.Location = new Point(274, 170);
            lblLitersUnit.Name = "lblLitersUnit";
            lblLitersUnit.Size = new Size(17, 15);
            lblLitersUnit.TabIndex = 9;
            lblLitersUnit.Text = "л.";
            // 
            // lblMoneyUnit
            // 
            lblMoneyUnit.AutoSize = true;
            lblMoneyUnit.Location = new Point(274, 199);
            lblMoneyUnit.Name = "lblMoneyUnit";
            lblMoneyUnit.Size = new Size(26, 15);
            lblMoneyUnit.TabIndex = 10;
            lblMoneyUnit.Text = "грн";
            // 
            // lblPriceUnit
            // 
            lblPriceUnit.AutoSize = true;
            lblPriceUnit.Location = new Point(274, 99);
            lblPriceUnit.Name = "lblPriceUnit";
            lblPriceUnit.Size = new Size(26, 15);
            lblPriceUnit.TabIndex = 8;
            lblPriceUnit.Text = "грн";
            // 
            // groupBoxFuelPay
            // 
            groupBoxFuelPay.Controls.Add(lblFuelUnit);
            groupBoxFuelPay.Controls.Add(lblFuelTotal);
            groupBoxFuelPay.Location = new Point(6, 242);
            groupBoxFuelPay.Name = "groupBoxFuelPay";
            groupBoxFuelPay.Size = new Size(262, 111);
            groupBoxFuelPay.TabIndex = 7;
            groupBoxFuelPay.TabStop = false;
            groupBoxFuelPay.Text = "К оплате";
            // 
            // lblFuelTotal
            // 
            lblFuelTotal.AutoSize = true;
            lblFuelTotal.Location = new Point(80, 49);
            lblFuelTotal.Name = "lblFuelTotal";
            lblFuelTotal.Size = new Size(28, 15);
            lblFuelTotal.TabIndex = 0;
            lblFuelTotal.Text = "0.00";
            // 
            // lblFuelUnit
            // 
            lblFuelUnit.AutoSize = true;
            lblFuelUnit.Location = new Point(160, 49);
            lblFuelUnit.Name = "lblFuelUnit";
            lblFuelUnit.Size = new Size(26, 15);
            lblFuelUnit.TabIndex = 1;
            lblFuelUnit.Text = "грн";
            // 
            // txtMoney
            // 
            txtMoney.Location = new Point(159, 191);
            txtMoney.Name = "txtMoney";
            txtMoney.Size = new Size(109, 23);
            txtMoney.TabIndex = 6;
            // 
            // txtLiters
            // 
            txtLiters.Location = new Point(159, 162);
            txtLiters.Name = "txtLiters";
            txtLiters.Size = new Size(109, 23);
            txtLiters.TabIndex = 5;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rbMoney);
            groupBox2.Controls.Add(rbLiters);
            groupBox2.Location = new Point(6, 144);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(124, 77);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Расчёт";
            // 
            // rbMoney
            // 
            rbMoney.AutoSize = true;
            rbMoney.Location = new Point(17, 47);
            rbMoney.Name = "rbMoney";
            rbMoney.Size = new Size(63, 19);
            rbMoney.TabIndex = 1;
            rbMoney.TabStop = true;
            rbMoney.Text = "Сумма";
            rbMoney.UseVisualStyleBackColor = true;
            rbMoney.CheckedChanged += rbMoney_CheckedChanged;
            // 
            // rbLiters
            // 
            rbLiters.AutoSize = true;
            rbLiters.Location = new Point(17, 22);
            rbLiters.Name = "rbLiters";
            rbLiters.Size = new Size(90, 19);
            rbLiters.TabIndex = 0;
            rbLiters.TabStop = true;
            rbLiters.Text = "Количество";
            rbLiters.UseVisualStyleBackColor = true;
            rbLiters.CheckedChanged += rbLiters_CheckedChanged;
            // 
            // txtFuelPrice
            // 
            txtFuelPrice.Location = new Point(159, 96);
            txtFuelPrice.Name = "txtFuelPrice";
            txtFuelPrice.ReadOnly = true;
            txtFuelPrice.Size = new Size(109, 23);
            txtFuelPrice.TabIndex = 2;
            // 
            // lblFuelLabel
            // 
            lblFuelLabel.AutoSize = true;
            lblFuelLabel.Location = new Point(6, 46);
            lblFuelLabel.Name = "lblFuelLabel";
            lblFuelLabel.Size = new Size(52, 15);
            lblFuelLabel.TabIndex = 1;
            lblFuelLabel.Text = "Бензин:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(groupBoxCafePay);
            groupBox4.Controls.Add(txtColaQty);
            groupBox4.Controls.Add(txtFriesQty);
            groupBox4.Controls.Add(txtBurgerQty);
            groupBox4.Controls.Add(txtHotDogQty);
            groupBox4.Controls.Add(txtColaPrice);
            groupBox4.Controls.Add(txtFriesPrice);
            groupBox4.Controls.Add(txtBurgerPrice);
            groupBox4.Controls.Add(txtHotDogPrice);
            groupBox4.Controls.Add(label7);
            groupBox4.Controls.Add(label6);
            groupBox4.Controls.Add(cbCola);
            groupBox4.Controls.Add(cbFries);
            groupBox4.Controls.Add(cbBurger);
            groupBox4.Controls.Add(cbHotDog);
            groupBox4.Location = new Point(353, 12);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(314, 373);
            groupBox4.TabIndex = 2;
            groupBox4.TabStop = false;
            groupBox4.Text = "Мини-кафе";
            // 
            // groupBoxCafePay
            // 
            groupBoxCafePay.Controls.Add(lblCafeUnit);
            groupBoxCafePay.Controls.Add(lblCafeTotal);
            groupBoxCafePay.Location = new Point(15, 253);
            groupBoxCafePay.Name = "groupBoxCafePay";
            groupBoxCafePay.Size = new Size(276, 100);
            groupBoxCafePay.TabIndex = 14;
            groupBoxCafePay.TabStop = false;
            groupBoxCafePay.Text = "К оплате";
            // 
            // lblCafeUnit
            // 
            lblCafeUnit.AutoSize = true;
            lblCafeUnit.Location = new Point(233, 71);
            lblCafeUnit.Name = "lblCafeUnit";
            lblCafeUnit.Size = new Size(26, 15);
            lblCafeUnit.TabIndex = 1;
            lblCafeUnit.Text = "грн";
            // 
            // lblCafeTotal
            // 
            lblCafeTotal.AutoSize = true;
            lblCafeTotal.Location = new Point(120, 38);
            lblCafeTotal.Name = "lblCafeTotal";
            lblCafeTotal.Size = new Size(28, 15);
            lblCafeTotal.TabIndex = 0;
            lblCafeTotal.Text = "0.00";
            // 
            // txtColaQty
            // 
            txtColaQty.Location = new Point(219, 158);
            txtColaQty.Name = "txtColaQty";
            txtColaQty.Size = new Size(72, 23);
            txtColaQty.TabIndex = 13;
            // 
            // txtFriesQty
            // 
            txtFriesQty.Location = new Point(219, 118);
            txtFriesQty.Name = "txtFriesQty";
            txtFriesQty.Size = new Size(72, 23);
            txtFriesQty.TabIndex = 12;
            // 
            // txtBurgerQty
            // 
            txtBurgerQty.Location = new Point(219, 82);
            txtBurgerQty.Name = "txtBurgerQty";
            txtBurgerQty.Size = new Size(72, 23);
            txtBurgerQty.TabIndex = 11;
            // 
            // txtHotDogQty
            // 
            txtHotDogQty.Location = new Point(219, 39);
            txtHotDogQty.Name = "txtHotDogQty";
            txtHotDogQty.Size = new Size(72, 23);
            txtHotDogQty.TabIndex = 10;
            // 
            // txtColaPrice
            // 
            txtColaPrice.Location = new Point(146, 158);
            txtColaPrice.Name = "txtColaPrice";
            txtColaPrice.ReadOnly = true;
            txtColaPrice.Size = new Size(46, 23);
            txtColaPrice.TabIndex = 9;
            // 
            // txtFriesPrice
            // 
            txtFriesPrice.Location = new Point(146, 118);
            txtFriesPrice.Name = "txtFriesPrice";
            txtFriesPrice.ReadOnly = true;
            txtFriesPrice.Size = new Size(46, 23);
            txtFriesPrice.TabIndex = 8;
            // 
            // txtBurgerPrice
            // 
            txtBurgerPrice.Location = new Point(146, 80);
            txtBurgerPrice.Name = "txtBurgerPrice";
            txtBurgerPrice.ReadOnly = true;
            txtBurgerPrice.Size = new Size(46, 23);
            txtBurgerPrice.TabIndex = 7;
            // 
            // txtHotDogPrice
            // 
            txtHotDogPrice.Location = new Point(146, 39);
            txtHotDogPrice.Name = "txtHotDogPrice";
            txtHotDogPrice.ReadOnly = true;
            txtHotDogPrice.Size = new Size(46, 23);
            txtHotDogPrice.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(219, 19);
            label7.Name = "label7";
            label7.Size = new Size(72, 15);
            label7.TabIndex = 5;
            label7.Text = "Количество";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(146, 19);
            label6.Name = "label6";
            label6.Size = new Size(35, 15);
            label6.TabIndex = 4;
            label6.Text = "Цена";
            // 
            // cbCola
            // 
            cbCola.AutoSize = true;
            cbCola.Location = new Point(15, 162);
            cbCola.Name = "cbCola";
            cbCola.Size = new Size(83, 19);
            cbCola.TabIndex = 3;
            cbCola.Text = "Кока-кола";
            cbCola.UseVisualStyleBackColor = true;
            cbCola.CheckedChanged += CafeItem_CheckedChanged;
            // 
            // cbFries
            // 
            cbFries.AutoSize = true;
            cbFries.Location = new Point(15, 122);
            cbFries.Name = "cbFries";
            cbFries.Size = new Size(109, 19);
            cbFries.TabIndex = 2;
            cbFries.Text = "Картошка-фри";
            cbFries.UseVisualStyleBackColor = true;
            cbFries.CheckedChanged += CafeItem_CheckedChanged;
            // 
            // cbBurger
            // 
            cbBurger.AutoSize = true;
            cbBurger.Location = new Point(15, 82);
            cbBurger.Name = "cbBurger";
            cbBurger.Size = new Size(85, 19);
            cbBurger.TabIndex = 1;
            cbBurger.Text = "Гамбургер";
            cbBurger.UseVisualStyleBackColor = true;
            cbBurger.CheckedChanged += CafeItem_CheckedChanged;
            // 
            // cbHotDog
            // 
            cbHotDog.AutoSize = true;
            cbHotDog.Location = new Point(15, 43);
            cbHotDog.Name = "cbHotDog";
            cbHotDog.Size = new Size(68, 19);
            cbHotDog.TabIndex = 0;
            cbHotDog.Text = "Хот-дог";
            cbHotDog.UseVisualStyleBackColor = true;
            cbHotDog.CheckedChanged += CafeItem_CheckedChanged;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(lblDailyRevenue);
            groupBox6.Controls.Add(lblGrandTotal);
            groupBox6.Controls.Add(lblGrandUnit);
            groupBox6.Controls.Add(btnCalculate);
            groupBox6.Location = new Point(18, 404);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(649, 132);
            groupBox6.TabIndex = 3;
            groupBox6.TabStop = false;
            groupBox6.Text = "К оплате";
            // 
            // lblDailyRevenue
            // 
            lblDailyRevenue.AutoSize = true;
            lblDailyRevenue.Location = new Point(280, 22);
            lblDailyRevenue.Name = "lblDailyRevenue";
            lblDailyRevenue.Size = new Size(130, 15);
            lblDailyRevenue.TabIndex = 4;
            lblDailyRevenue.Text = "Выручка за день: 0.00 грн";
            // 
            // lblGrandTotal
            // 
            lblGrandTotal.AutoSize = true;
            lblGrandTotal.Location = new Point(380, 62);
            lblGrandTotal.Name = "lblGrandTotal";
            lblGrandTotal.Size = new Size(35, 15);
            lblGrandTotal.TabIndex = 3;
            lblGrandTotal.Text = "0.00";
            // 
            // lblGrandUnit
            // 
            lblGrandUnit.AutoSize = true;
            lblGrandUnit.Location = new Point(500, 65);
            lblGrandUnit.Name = "lblGrandUnit";
            lblGrandUnit.Size = new Size(26, 15);
            lblGrandUnit.TabIndex = 2;
            lblGrandUnit.Text = "грн";
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(17, 22);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(209, 94);
            btnCalculate.TabIndex = 0;
            btnCalculate.Text = "Рассчитать";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(680, 548);
            Controls.Add(groupBox6);
            Controls.Add(groupBox4);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BestOil";
            FormClosing += Form1_FormClosing;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBoxFuelPay.ResumeLayout(false);
            groupBoxFuelPay.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBoxCafePay.ResumeLayout(false);
            groupBoxCafePay.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbFuel;
        private GroupBox groupBox1;
        private Label lblFuelLabel;
        private GroupBox groupBoxFuelPay;
        private Label lblFuelTotal;
        private TextBox txtMoney;
        private TextBox txtLiters;
        private GroupBox groupBox2;
        private TextBox txtFuelPrice;
        private Label lblMoneyUnit;
        private Label lblLitersUnit;
        private Label lblPriceUnit;
        private Label lblFuelUnit;
        private RadioButton rbMoney;
        private RadioButton rbLiters;
        private GroupBox groupBox4;
        private TextBox txtColaQty;
        private TextBox txtFriesQty;
        private TextBox txtBurgerQty;
        private TextBox txtHotDogQty;
        private TextBox txtColaPrice;
        private TextBox txtFriesPrice;
        private TextBox txtBurgerPrice;
        private TextBox txtHotDogPrice;
        private Label label7;
        private Label label6;
        private CheckBox cbCola;
        private CheckBox cbFries;
        private CheckBox cbBurger;
        private CheckBox cbHotDog;
        private GroupBox groupBoxCafePay;
        private Label lblCafeUnit;
        private Label lblCafeTotal;
        private GroupBox groupBox6;
        private Button btnCalculate;
        private Label lblGrandUnit;
        private Label lblGrandTotal;
        private System.Windows.Forms.Timer timer1;
        private Label lblDailyRevenue;
    }
}
