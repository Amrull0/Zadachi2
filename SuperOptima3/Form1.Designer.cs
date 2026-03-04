namespace SuperOptima3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();

            // Вкладка 1: Калькулятор скидок
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnDiscount = new System.Windows.Forms.Button();
            this.lblDiscountResult = new System.Windows.Forms.Label();

            // Вкладка 2: Проверка пароля
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lblPasswordLabel = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnCheckPassword = new System.Windows.Forms.Button();
            this.lblPasswordResult = new System.Windows.Forms.Label();

            // Вкладка 3: Конвертер температуры
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.lblCelsius = new System.Windows.Forms.Label();
            this.txtCelsius = new System.Windows.Forms.TextBox();
            this.btnToFahrenheit = new System.Windows.Forms.Button();
            this.lblFahrenheit = new System.Windows.Forms.Label();
            this.txtFahrenheit = new System.Windows.Forms.TextBox();
            this.btnToCelsius = new System.Windows.Forms.Button();
            this.lblTempResult = new System.Windows.Forms.Label();

            // Настройки формы
            this.SuspendLayout();

            // tabControl
            this.tabControl.Controls.Add(this.tabPage1);
            this.tabControl.Controls.Add(this.tabPage2);
            this.tabControl.Controls.Add(this.tabPage3);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);

            // Вкладка 1
            this.tabPage1.Text = "Скидки";
            this.tabPage1.Controls.Add(this.lblAmount);
            this.tabPage1.Controls.Add(this.txtAmount);
            this.tabPage1.Controls.Add(this.btnDiscount);
            this.tabPage1.Controls.Add(this.lblDiscountResult);

            this.lblAmount.Text = "Сумма покупки (руб):";
            this.lblAmount.Location = new System.Drawing.Point(20, 30);
            this.lblAmount.Size = new System.Drawing.Size(150, 20);

            this.txtAmount.Location = new System.Drawing.Point(170, 27);
            this.txtAmount.Size = new System.Drawing.Size(150, 23);

            this.btnDiscount.Text = "Рассчитать скидку";
            this.btnDiscount.Location = new System.Drawing.Point(20, 70);
            this.btnDiscount.Size = new System.Drawing.Size(150, 30);
            this.btnDiscount.Click += new System.EventHandler(this.btnDiscount_Click);

            this.lblDiscountResult.Location = new System.Drawing.Point(20, 120);
            this.lblDiscountResult.Size = new System.Drawing.Size(300, 30);
            this.lblDiscountResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);

            // Вкладка 2
            this.tabPage2.Text = "Пароль";
            this.tabPage2.Controls.Add(this.lblPasswordLabel);
            this.tabPage2.Controls.Add(this.txtPassword);
            this.tabPage2.Controls.Add(this.btnCheckPassword);
            this.tabPage2.Controls.Add(this.lblPasswordResult);

            this.lblPasswordLabel.Text = "Введите пароль:";
            this.lblPasswordLabel.Location = new System.Drawing.Point(20, 30);
            this.lblPasswordLabel.Size = new System.Drawing.Size(120, 20);

            this.txtPassword.Location = new System.Drawing.Point(140, 27);
            this.txtPassword.Size = new System.Drawing.Size(150, 23);
            this.txtPassword.UseSystemPasswordChar = true;

            this.btnCheckPassword.Text = "Проверить";
            this.btnCheckPassword.Location = new System.Drawing.Point(20, 70);
            this.btnCheckPassword.Size = new System.Drawing.Size(120, 30);
            this.btnCheckPassword.Click += new System.EventHandler(this.btnCheckPassword_Click);

            this.lblPasswordResult.Location = new System.Drawing.Point(20, 120);
            this.lblPasswordResult.Size = new System.Drawing.Size(300, 30);
            this.lblPasswordResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);

            // Вкладка 3
            this.tabPage3.Text = "Температура";
            this.tabPage3.Controls.Add(this.lblCelsius);
            this.tabPage3.Controls.Add(this.txtCelsius);
            this.tabPage3.Controls.Add(this.btnToFahrenheit);
            this.tabPage3.Controls.Add(this.lblFahrenheit);
            this.tabPage3.Controls.Add(this.txtFahrenheit);
            this.tabPage3.Controls.Add(this.btnToCelsius);
            this.tabPage3.Controls.Add(this.lblTempResult);

            this.lblCelsius.Text = "°C:";
            this.lblCelsius.Location = new System.Drawing.Point(20, 30);
            this.lblCelsius.Size = new System.Drawing.Size(30, 20);

            this.txtCelsius.Location = new System.Drawing.Point(50, 27);
            this.txtCelsius.Size = new System.Drawing.Size(80, 23);

            this.btnToFahrenheit.Text = "→ °F";
            this.btnToFahrenheit.Location = new System.Drawing.Point(140, 26);
            this.btnToFahrenheit.Size = new System.Drawing.Size(50, 25);
            this.btnToFahrenheit.Click += new System.EventHandler(this.btnToFahrenheit_Click);

            this.lblFahrenheit.Text = "°F:";
            this.lblFahrenheit.Location = new System.Drawing.Point(210, 30);
            this.lblFahrenheit.Size = new System.Drawing.Size(30, 20);

            this.txtFahrenheit.Location = new System.Drawing.Point(240, 27);
            this.txtFahrenheit.Size = new System.Drawing.Size(80, 23);

            this.btnToCelsius.Text = "→ °C";
            this.btnToCelsius.Location = new System.Drawing.Point(330, 26);
            this.btnToCelsius.Size = new System.Drawing.Size(50, 25);
            this.btnToCelsius.Click += new System.EventHandler(this.btnToCelsius_Click);

            this.lblTempResult.Location = new System.Drawing.Point(20, 80);
            this.lblTempResult.Size = new System.Drawing.Size(360, 30);
            this.lblTempResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 250);
            this.Controls.Add(this.tabControl);
            this.Name = "Form1";
            this.Text = "Задачи";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;

        // Контролы для задачи 1
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Button btnDiscount;
        private System.Windows.Forms.Label lblDiscountResult;

        // Контролы для задачи 2
        private System.Windows.Forms.Label lblPasswordLabel;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnCheckPassword;
        private System.Windows.Forms.Label lblPasswordResult;
        
        // Контролы для задачи 3
        private System.Windows.Forms.Label lblCelsius;
        private System.Windows.Forms.TextBox txtCelsius;
        private System.Windows.Forms.Button btnToFahrenheit;
        private System.Windows.Forms.Label lblFahrenheit;
        private System.Windows.Forms.TextBox txtFahrenheit;
        private System.Windows.Forms.Button btnToCelsius;
        private System.Windows.Forms.Label lblTempResult;
    }
}