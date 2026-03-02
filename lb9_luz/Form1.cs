using System;
using System.Drawing;
using System.Windows.Forms;

namespace lb9_luz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 1. проверка длины
        private bool CheckPasswordLength(string password)
        {
            return password.Length >= 8;
        }

        // 2. проверка наличия цифр
        private bool CheckPasswordDigits(string password)
        {
            foreach (char c in password)
            {
                if (char.IsDigit(c)) return true;
            }
            return false;
        }

        // 3. главный метод оценки
        private string ShowPasswordStrength(string password)
        {
            bool isLongEnough = CheckPasswordLength(password);
            bool hasDigits = CheckPasswordDigits(password);

            if (isLongEnough && hasDigits)
            {
                lblStatus.ForeColor = Color.Green;
                return "Надёжный";
            }
            if (isLongEnough && !hasDigits)
            {
                lblStatus.ForeColor = Color.Orange;
                return "Средний (длинный, но без цифр)";
            }
            if (!isLongEnough && hasDigits)
            {
                lblStatus.ForeColor = Color.Orange;
                int missing = 8 - password.Length;
                return $"Средний (короткий, но с цифрой." +
                    $"\n Нужно еще {missing} симв.)";
            }

            lblStatus.ForeColor = Color.Red;
            return "Слабый (слишком короткий" +
                "\n и нет цифр)";
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string pass = txtPassword.Text;

            if (string.IsNullOrEmpty(pass))
            {
                lblStatus.Text = "Введите пароль!";
                lblStatus.ForeColor = Color.Black;
                return;
            }

            // получение результата и его вывод
            string result = ShowPasswordStrength(pass);
            lblStatus.Text = "Оценка: " + result;
        }
    }
}
