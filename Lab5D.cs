using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            label7.Visible = false;
            textBox4.Visible = false;
        }

        // === Функції ===

        // Ліва частина рівняння
        double f(double x, ref int k1)
        {
            switch (k1)
            {
                case 0: return x * x - 4; // x² - 4 = 0
                case 1: return 3 * x - 4 * Math.Log(x) - 5; // 3x - 4ln(x) - 5 = 0
                case 2: return x * x * x - 2 * x - 5; // нове рівняння
            }
            return 0;
        }

        // Перша похідна
        double fp(double x, double d, ref int k1)
        {
            return (f(x + d, ref k1) - f(x, ref k1)) / d;
        }

        // Друга похідна
        double f2p(double x, double d, ref int k1)
        {
            return (f(x + d, ref k1) + f(x - d, ref k1) - 2 * f(x, ref k1)) / (d * d);
        }

        // === Метод ділення навпіл (void) ===
        void MDP(double a, double b, double Eps, ref int k1, ref int L, ref double root)
        {
            double c = 0, Fc;
            while (b - a > Eps)
            {
                c = 0.5 * (b - a) + a;
                L++;
                Fc = f(c, ref k1);
                if (Math.Abs(Fc) < Eps)
                {
                    root = c;
                    return;
                }
                if (f(a, ref k1) * Fc > 0) a = c;
                else b = c;
            }
            root = c;
        }

        // === Метод Ньютона (void) ===
        void MN(double a, double b, double Eps, ref int k1, int Kmax, ref int L, ref double root)
        {
            double x, Dx, D;
            int i;
            Dx = 0.0;
            D = Eps / 100.0;
            x = b;
            if (f(x, ref k1) * f2p(x, D, ref k1) < 0)
                x = a;

            if (f(x, ref k1) * f2p(x, D, ref k1) < 0)
                MessageBox.Show("Для цього рівняння збіжність ітерацій не гарантована");

            for (i = 1; i <= Kmax; i++)
            {
                Dx = f(x, ref k1) / fp(x, D, ref k1);
                x = x - Dx;
                if (Math.Abs(Dx) < Eps)
                {
                    L = i;
                    root = x;
                    return;
                }
            }

            MessageBox.Show("За задану кількість ітерацій кореня не знайдено");
            root = -1000.0;
        }

        // === Обробка вибору методу (радіокнопки) ===
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            // МДН — сховати Kmax
            if (radioButton1.Checked)
            {
                label7.Visible = false;
                textBox4.Visible = false;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            // МН — показати Kmax
            if (radioButton2.Checked)
            {
                label7.Visible = true;
                textBox4.Visible = true;
            }
        }

        // === Кнопка "Розв’язати" ===
        private void button1_Click(object sender, EventArgs e)
        {
            int L = 0, k = -1, Kmax = 0, m = -1;
            double a, b, Eps = 0, D, root = 0;

            // Вибір методу
            if (radioButton1.Checked) m = 0;
            if (radioButton2.Checked) m = 1;

            // Вибір рівняння
            if (radioButton3.Checked) k = 0;
            if (radioButton4.Checked) k = 1;
            if (radioButton5.Checked) k = 2;

            if (m == -1)
            {
                MessageBox.Show("Оберіть метод!");
                return;
            }

            if (k == -1)
            {
                MessageBox.Show("Оберіть рівняння!");
                return;
            }

            // Зчитуємо дані
            if (textBox1.Text == "")
            {
                MessageBox.Show("Введіть a");
                return;
            }
            if (textBox2.Text == "")
            {
                MessageBox.Show("Введіть b");
                return;
            }
            if (textBox3.Text == "")
            {
                MessageBox.Show("Введіть Eps");
                return;
            }

            a = Convert.ToDouble(textBox1.Text);
            b = Convert.ToDouble(textBox2.Text);
            Eps = Convert.ToDouble(textBox3.Text);

            if (Eps > 1e-1 || Eps <= 0)
            {
                Eps = 1e-4;
                textBox3.Text = Eps.ToString();
            }

            if (a > b)
            {
                D = a; a = b; b = D;
                textBox1.Text = a.ToString();
                textBox2.Text = b.ToString();
            }

            if (m == 0 && (f(a, ref k) * f(b, ref k) > 0))
            {
                MessageBox.Show("Інтервал [a, b] не містить кореня!");
                return;
            }

            if (m == 1)
            {
                if (textBox4.Text == "")
                {
                    MessageBox.Show("Введіть Kmax");
                    return;
                }
                Kmax = Convert.ToInt32(textBox4.Text);
            }

            // === Виклик обраного методу ===
            switch (m)
            {
                case 0:
                    MDP(a, b, Eps, ref k, ref L, ref root);
                    textBox5.Text = root.ToString();
                    textBox6.Text = L.ToString();
                    label10.Text = "К-ть поділів =";
                    break;

                case 1:
                    MN(a, b, Eps, ref k, Kmax, ref L, ref root);
                    textBox5.Text = root.ToString();
                    textBox6.Text = L.ToString();
                    label10.Text = "К-ть ітерац. =";
                    break;
            }
        }

        // === Кнопка "Очистити" ===
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
        }

        // === Кнопка "Вихід" ===
        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                label7.Visible = false;
                textBox4.Visible = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}