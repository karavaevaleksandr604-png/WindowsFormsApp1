using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, result;

            // пытаем преобразовать строку из textBox1.Text в число с плавающей точкой
            bool rez1 = double.TryParse(textBox1.Text, out x);
            if (rez1 == false) // если возникла ошибка преобразования
            {
                MessageBox.Show("Неверный формат числа " + textBox1.Text + "!");
                return; // заканчиваем работу метода
            }

            // пытаем преобразовать строку из textBox2.Text в число с плавающей точкой
            bool rez2 = double.TryParse(textBox2.Text, out y);
            if (rez2 == false) // если возникла ошибка преобразования
            {
                MessageBox.Show("Неверный формат числа " + textBox2.Text + "!");
                return; // заканчиваем работу метода
            }

            // вычисляем выражение (3 * x + 6 * Cos(y)) / 2
            result = (3 * x + 6 * Math.Cos(y)) / 2;

            // преобразуем результат в строку и выводим в label
            string resultStr = result.ToString("F4"); // F4 - формат с 4 знаками после запятой
            label2.Text = resultStr;

            return; // заканчиваем работу метода
        }

    }
}
