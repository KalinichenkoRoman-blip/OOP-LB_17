using System;
using System.Windows.Forms;

namespace OOP_LB_17
{
    // АБСТРАКТНИЙ БАЗОВИЙ КЛАС 
    abstract class Pair
    {
        public abstract Pair Add(Pair other);
        public abstract Pair Subtract(Pair other);
        public abstract Pair Multiply(Pair other);
        public abstract Pair Divide(Pair other);
        public abstract string GetString();
    }

    //  КЛАС COMPLEX (комплексні числа) 
    class Complex : Pair
    {
        public double Real { get; set; }
        public double Imaginary { get; set; }

        public Complex(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public override Pair Add(Pair other)
        {
            Complex c = (Complex)other;
            return new Complex(Real + c.Real, Imaginary + c.Imaginary);
        }

        public override Pair Subtract(Pair other)
        {
            Complex c = (Complex)other;
            return new Complex(Real - c.Real, Imaginary - c.Imaginary);
        }

        public override Pair Multiply(Pair other)
        {
            Complex c = (Complex)other;
            double realPart = Real * c.Real - Imaginary * c.Imaginary;
            double imagPart = Real * c.Imaginary + Imaginary * c.Real;
            return new Complex(realPart, imagPart);
        }

        public override Pair Divide(Pair other)
        {
            Complex c = (Complex)other;
            double denominator = c.Real * c.Real + c.Imaginary * c.Imaginary;

            if (denominator == 0)
                throw new DivideByZeroException("Ділення на нуль");

            double realPart = (Real * c.Real + Imaginary * c.Imaginary) / denominator;
            double imagPart = (Imaginary * c.Real - Real * c.Imaginary) / denominator;
            return new Complex(realPart, imagPart);
        }

        public override string GetString()
        {
            if (Imaginary >= 0)
                return $"{Real} + {Imaginary}i";
            else
                return $"{Real} - {Math.Abs(Imaginary)}i";
        }
    }

    //  КЛАС RATIONAL (раціональні дроби) 
    class Rational : Pair
    {
        public int Numerator { get; set; }   // чисельник
        public int Denominator { get; set; } // знаменник

        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменник не може бути 0");

            Numerator = numerator;
            Denominator = denominator;
            Simplify();
        }

        // Скорочення дробу
        private void Simplify()
        {
            int gcd = GCD(Math.Abs(Numerator), Math.Abs(Denominator));
            Numerator /= gcd;
            Denominator /= gcd;

            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }
        }

        // Найбільший спільний дільник
        private int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        public override Pair Add(Pair other)
        {
            Rational r = (Rational)other;
            int newNumerator = Numerator * r.Denominator + r.Numerator * Denominator;
            int newDenominator = Denominator * r.Denominator;
            return new Rational(newNumerator, newDenominator);
        }

        public override Pair Subtract(Pair other)
        {
            Rational r = (Rational)other;
            int newNumerator = Numerator * r.Denominator - r.Numerator * Denominator;
            int newDenominator = Denominator * r.Denominator;
            return new Rational(newNumerator, newDenominator);
        }

        public override Pair Multiply(Pair other)
        {
            Rational r = (Rational)other;
            int newNumerator = Numerator * r.Numerator;
            int newDenominator = Denominator * r.Denominator;
            return new Rational(newNumerator, newDenominator);
        }

        public override Pair Divide(Pair other)
        {
            Rational r = (Rational)other;
            if (r.Numerator == 0)
                throw new DivideByZeroException("Ділення на нуль");

            int newNumerator = Numerator * r.Denominator;
            int newDenominator = Denominator * r.Numerator;
            return new Rational(newNumerator, newDenominator);
        }

        public override string GetString()
        {
            if (Denominator == 1)
                return Numerator.ToString();
            else
                return $"{Numerator}/{Denominator}";
        }
    }

    //  ГОЛОВНА ФОРМА 
    public partial class Form1 : Form
    {
        // Прості поля
        private TextBox txtReal1, txtImag1, txtReal2, txtImag2;
        private TextBox txtNum1, txtDen1, txtNum2, txtDen2;
        private ListBox lstResult;

        public Form1()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Лабораторна робота №17 (Варіант 9)";
            this.Size = new System.Drawing.Size(800, 600);

            // Комплексні числа
            Label lblTitle1 = new Label();
            lblTitle1.Text = "КОМПЛЕКСНІ ЧИСЛА";
            lblTitle1.Location = new System.Drawing.Point(20, 20);
            lblTitle1.Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold);
            lblTitle1.Size = new System.Drawing.Size(200, 25);
            this.Controls.Add(lblTitle1);

            // Число 1
            Label lblR1 = new Label();
            lblR1.Text = "Дійсна 1:";
            lblR1.Location = new System.Drawing.Point(20, 60);
            lblR1.Size = new System.Drawing.Size(60, 20);
            this.Controls.Add(lblR1);

            txtReal1 = new TextBox();
            txtReal1.Location = new System.Drawing.Point(80, 57);
            txtReal1.Size = new System.Drawing.Size(60, 20);
            txtReal1.Text = "3";
            this.Controls.Add(txtReal1);

            Label lblI1 = new Label();
            lblI1.Text = "Уявна 1:";
            lblI1.Location = new System.Drawing.Point(150, 60);
            lblI1.Size = new System.Drawing.Size(60, 20);
            this.Controls.Add(lblI1);

            txtImag1 = new TextBox();
            txtImag1.Location = new System.Drawing.Point(210, 57);
            txtImag1.Size = new System.Drawing.Size(60, 20);
            txtImag1.Text = "2";
            this.Controls.Add(txtImag1);

            // Число 2
            Label lblR2 = new Label();
            lblR2.Text = "Дійсна 2:";
            lblR2.Location = new System.Drawing.Point(20, 90);
            lblR2.Size = new System.Drawing.Size(60, 20);
            this.Controls.Add(lblR2);

            txtReal2 = new TextBox();
            txtReal2.Location = new System.Drawing.Point(80, 87);
            txtReal2.Size = new System.Drawing.Size(60, 20);
            txtReal2.Text = "1";
            this.Controls.Add(txtReal2);

            Label lblI2 = new Label();
            lblI2.Text = "Уявна 2:";
            lblI2.Location = new System.Drawing.Point(150, 90);
            lblI2.Size = new System.Drawing.Size(60, 20);
            this.Controls.Add(lblI2);

            txtImag2 = new TextBox();
            txtImag2.Location = new System.Drawing.Point(210, 87);
            txtImag2.Size = new System.Drawing.Size(60, 20);
            txtImag2.Text = "4";
            this.Controls.Add(txtImag2);

            // Кнопки для комплексних чисел
            Button btnAdd = new Button();
            btnAdd.Text = "Додати";
            btnAdd.Location = new System.Drawing.Point(20, 120);
            btnAdd.Size = new System.Drawing.Size(70, 30);
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);

            Button btnSub = new Button();
            btnSub.Text = "Відняти";
            btnSub.Location = new System.Drawing.Point(100, 120);
            btnSub.Size = new System.Drawing.Size(70, 30);
            btnSub.Click += BtnSub_Click;
            this.Controls.Add(btnSub);

            Button btnMul = new Button();
            btnMul.Text = "Помножити";
            btnMul.Location = new System.Drawing.Point(180, 120);
            btnMul.Size = new System.Drawing.Size(80, 30);
            btnMul.Click += BtnMul_Click;
            this.Controls.Add(btnMul);

            Button btnDiv = new Button();
            btnDiv.Text = "Поділити";
            btnDiv.Location = new System.Drawing.Point(270, 120);
            btnDiv.Size = new System.Drawing.Size(70, 30);
            btnDiv.Click += BtnDiv_Click;
            this.Controls.Add(btnDiv);

            // Раціональні дроби
            Label lblTitle2 = new Label();
            lblTitle2.Text = "РАЦІОНАЛЬНІ ДРОБИ";
            lblTitle2.Location = new System.Drawing.Point(20, 170);
            lblTitle2.Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold);
            lblTitle2.Size = new System.Drawing.Size(200, 25);
            this.Controls.Add(lblTitle2);

            // Дріб 1
            Label lblNum1 = new Label();
            lblNum1.Text = "Чисельник 1:";
            lblNum1.Location = new System.Drawing.Point(20, 210);
            lblNum1.Size = new System.Drawing.Size(80, 20);
            this.Controls.Add(lblNum1);

            txtNum1 = new TextBox();
            txtNum1.Location = new System.Drawing.Point(100, 207);
            txtNum1.Size = new System.Drawing.Size(60, 20);
            txtNum1.Text = "1";
            this.Controls.Add(txtNum1);

            Label lblDen1 = new Label();
            lblDen1.Text = "Знаменник 1:";
            lblDen1.Location = new System.Drawing.Point(170, 210);
            lblDen1.Size = new System.Drawing.Size(80, 20);
            this.Controls.Add(lblDen1);

            txtDen1 = new TextBox();
            txtDen1.Location = new System.Drawing.Point(250, 207);
            txtDen1.Size = new System.Drawing.Size(60, 20);
            txtDen1.Text = "2";
            this.Controls.Add(txtDen1);

            // Дріб 2
            Label lblNum2 = new Label();
            lblNum2.Text = "Чисельник 2:";
            lblNum2.Location = new System.Drawing.Point(20, 240);
            lblNum2.Size = new System.Drawing.Size(80, 20);
            this.Controls.Add(lblNum2);

            txtNum2 = new TextBox();
            txtNum2.Location = new System.Drawing.Point(100, 237);
            txtNum2.Size = new System.Drawing.Size(60, 20);
            txtNum2.Text = "3";
            this.Controls.Add(txtNum2);

            Label lblDen2 = new Label();
            lblDen2.Text = "Знаменник 2:";
            lblDen2.Location = new System.Drawing.Point(170, 240);
            lblDen2.Size = new System.Drawing.Size(80, 20);
            this.Controls.Add(lblDen2);

            txtDen2 = new TextBox();
            txtDen2.Location = new System.Drawing.Point(250, 237);
            txtDen2.Size = new System.Drawing.Size(60, 20);
            txtDen2.Text = "4";
            this.Controls.Add(txtDen2);

            // Кнопки для дробів
            Button btnRAdd = new Button();
            btnRAdd.Text = "Додати";
            btnRAdd.Location = new System.Drawing.Point(20, 270);
            btnRAdd.Size = new System.Drawing.Size(70, 30);
            btnRAdd.Click += BtnRAdd_Click;
            this.Controls.Add(btnRAdd);

            Button btnRSub = new Button();
            btnRSub.Text = "Відняти";
            btnRSub.Location = new System.Drawing.Point(100, 270);
            btnRSub.Size = new System.Drawing.Size(70, 30);
            btnRSub.Click += BtnRSub_Click;
            this.Controls.Add(btnRSub);

            Button btnRMul = new Button();
            btnRMul.Text = "Помножити";
            btnRMul.Location = new System.Drawing.Point(180, 270);
            btnRMul.Size = new System.Drawing.Size(80, 30);
            btnRMul.Click += BtnRMul_Click;
            this.Controls.Add(btnRMul);

            Button btnRDiv = new Button();
            btnRDiv.Text = "Поділити";
            btnRDiv.Location = new System.Drawing.Point(270, 270);
            btnRDiv.Size = new System.Drawing.Size(70, 30);
            btnRDiv.Click += BtnRDiv_Click;
            this.Controls.Add(btnRDiv);

            // Список результатів
            Label lblResult = new Label();
            lblResult.Text = "РЕЗУЛЬТАТИ:";
            lblResult.Location = new System.Drawing.Point(20, 320);
            lblResult.Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold);
            lblResult.Size = new System.Drawing.Size(200, 25);
            this.Controls.Add(lblResult);

            lstResult = new ListBox();
            lstResult.Location = new System.Drawing.Point(20, 350);
            lstResult.Size = new System.Drawing.Size(740, 180);
            lstResult.Font = new System.Drawing.Font("Consolas", 10);
            this.Controls.Add(lstResult);
        }

        // Прості обробники подій
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                double r1 = Convert.ToDouble(txtReal1.Text);
                double i1 = Convert.ToDouble(txtImag1.Text);
                double r2 = Convert.ToDouble(txtReal2.Text);
                double i2 = Convert.ToDouble(txtImag2.Text);

                Complex c1 = new Complex(r1, i1);
                Complex c2 = new Complex(r2, i2);

                Complex result = (Complex)c1.Add(c2);

                lstResult.Items.Add(c1.GetString() + " + " + c2.GetString() + " = " + result.GetString());
            }
            catch
            {
                MessageBox.Show("Помилка! Введіть числа правильно.");
            }
        }

        private void BtnSub_Click(object sender, EventArgs e)
        {
            try
            {
                double r1 = Convert.ToDouble(txtReal1.Text);
                double i1 = Convert.ToDouble(txtImag1.Text);
                double r2 = Convert.ToDouble(txtReal2.Text);
                double i2 = Convert.ToDouble(txtImag2.Text);

                Complex c1 = new Complex(r1, i1);
                Complex c2 = new Complex(r2, i2);

                Complex result = (Complex)c1.Subtract(c2);

                lstResult.Items.Add(c1.GetString() + " - " + c2.GetString() + " = " + result.GetString());
            }
            catch
            {
                MessageBox.Show("Помилка! Введіть числа правильно.");
            }
        }

        private void BtnMul_Click(object sender, EventArgs e)
        {
            try
            {
                double r1 = Convert.ToDouble(txtReal1.Text);
                double i1 = Convert.ToDouble(txtImag1.Text);
                double r2 = Convert.ToDouble(txtReal2.Text);
                double i2 = Convert.ToDouble(txtImag2.Text);

                Complex c1 = new Complex(r1, i1);
                Complex c2 = new Complex(r2, i2);

                Complex result = (Complex)c1.Multiply(c2);

                lstResult.Items.Add(c1.GetString() + " * " + c2.GetString() + " = " + result.GetString());
            }
            catch
            {
                MessageBox.Show("Помилка! Введіть числа правильно.");
            }
        }

        private void BtnDiv_Click(object sender, EventArgs e)
        {
            try
            {
                double r1 = Convert.ToDouble(txtReal1.Text);
                double i1 = Convert.ToDouble(txtImag1.Text);
                double r2 = Convert.ToDouble(txtReal2.Text);
                double i2 = Convert.ToDouble(txtImag2.Text);

                Complex c1 = new Complex(r1, i1);
                Complex c2 = new Complex(r2, i2);

                Complex result = (Complex)c1.Divide(c2);

                lstResult.Items.Add(c1.GetString() + " / " + c2.GetString() + " = " + result.GetString());
            }
            catch
            {
                MessageBox.Show("Помилка! Введіть числа правильно.");
            }
        }

        private void BtnRAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int n1 = Convert.ToInt32(txtNum1.Text);
                int d1 = Convert.ToInt32(txtDen1.Text);
                int n2 = Convert.ToInt32(txtNum2.Text);
                int d2 = Convert.ToInt32(txtDen2.Text);

                Rational r1 = new Rational(n1, d1);
                Rational r2 = new Rational(n2, d2);

                Rational result = (Rational)r1.Add(r2);

                lstResult.Items.Add(r1.GetString() + " + " + r2.GetString() + " = " + result.GetString());
            }
            catch
            {
                MessageBox.Show("Помилка! Введіть цілі числа правильно.");
            }
        }

        private void BtnRSub_Click(object sender, EventArgs e)
        {
            try
            {
                int n1 = Convert.ToInt32(txtNum1.Text);
                int d1 = Convert.ToInt32(txtDen1.Text);
                int n2 = Convert.ToInt32(txtNum2.Text);
                int d2 = Convert.ToInt32(txtDen2.Text);

                Rational r1 = new Rational(n1, d1);
                Rational r2 = new Rational(n2, d2);

                Rational result = (Rational)r1.Subtract(r2);

                lstResult.Items.Add(r1.GetString() + " - " + r2.GetString() + " = " + result.GetString());
            }
            catch
            {
                MessageBox.Show("Помилка! Введіть цілі числа правильно.");
            }
        }

        private void BtnRMul_Click(object sender, EventArgs e)
        {
            try
            {
                int n1 = Convert.ToInt32(txtNum1.Text);
                int d1 = Convert.ToInt32(txtDen1.Text);
                int n2 = Convert.ToInt32(txtNum2.Text);
                int d2 = Convert.ToInt32(txtDen2.Text);

                Rational r1 = new Rational(n1, d1);
                Rational r2 = new Rational(n2, d2);

                Rational result = (Rational)r1.Multiply(r2);

                lstResult.Items.Add(r1.GetString() + " * " + r2.GetString() + " = " + result.GetString());
            }
            catch
            {
                MessageBox.Show("Помилка! Введіть цілі числа правильно.");
            }
        }

        private void BtnRDiv_Click(object sender, EventArgs e)
        {
            try
            {
                int n1 = Convert.ToInt32(txtNum1.Text);
                int d1 = Convert.ToInt32(txtDen1.Text);
                int n2 = Convert.ToInt32(txtNum2.Text);
                int d2 = Convert.ToInt32(txtDen2.Text);

                Rational r1 = new Rational(n1, d1);
                Rational r2 = new Rational(n2, d2);

                Rational result = (Rational)r1.Divide(r2);

                lstResult.Items.Add(r1.GetString() + " / " + r2.GetString() + " = " + result.GetString());
            }
            catch
            {
                MessageBox.Show("Помилка! Введіть цілі числа правильно.");
            }
        }
    }
}