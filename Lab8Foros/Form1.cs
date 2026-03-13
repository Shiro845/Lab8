using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab8Foros
{
    public partial class Form1 : Form
    {
        Stopwatch stopwatch = new Stopwatch();
        public Form1()
        {
            InitializeComponent();
        }

        Random random = new Random();
        int number;
        int numberDiapason = 0;
        int attempts = 0;

        private void hideDifficultySelect()
        {
            groupBox1.Hide();
        }
        private void buttoncheck_Click(object sender, EventArgs e)
        {
            attempts++;
            Button button = (Button)sender;
            TextBox solveTextBox = this.Controls["solveTextBox"] as TextBox;
            int slvTextBox = 0;

            if (solveTextBox.Text == Convert.ToString(number))
            {
                stopwatch.Stop();

                Label WinLabel = new Label();
                WinLabel.Location = new Point(350, 180);
                WinLabel.Size = new Size(200, 13);
                WinLabel.Text = "Ви Вгадали Число!";

                Label time = new Label();
                time.Size = new Size(100, 26);
                time.Location = new Point(350, 400);
                time.Text = "Витрачено часу:\n" + string.Format("{0:hh\\:mm\\:ss\\:ff}", stopwatch.Elapsed);

                Label attempt = new Label();
                attempt.Size = new Size(100, 26);
                attempt.Location = new Point(350, 350);
                attempt.Text = $"Кількість спроб: \n {attempts}";

                button.Hide();
                this.Controls.Add(WinLabel);
                this.Controls.Add(time);
                this.Controls.Add(attempt);
            }
            else
            {
                try
                {
                    slvTextBox = Convert.ToInt32(solveTextBox.Text);
                }
                catch (FormatException)
                {
                    button.Text = "Некоректний ввід!";
                    return;
                }

                if (slvTextBox > number)
                {
                    button.Text = "Число менше введеного";
                }
                if (slvTextBox < number)
                {
                    button.Text = "Число більше введеного";
                }
            }
        }
        private void createGameElements()
        {
            number = random.Next(1, numberDiapason);

            TextBox solveTextBox = new TextBox();
            solveTextBox.Location = new Point(350, 240);
            solveTextBox.Name = "solveTextBox";

            Label diapason = new Label();
            diapason.Size = new Size(200, 13);
            diapason.Text = $"Діапазон від 1 до {numberDiapason}";
            diapason.Location = new Point(350, 210);

            Button buttoncheck = new Button();
            buttoncheck.Name = "button";
            buttoncheck.Size = new Size(150, 50);
            buttoncheck.Location = new Point(325, 270);
            buttoncheck.Text = "Перевірити";
            buttoncheck.Click += buttoncheck_Click;

            stopwatch.Start();

            this.Controls.Add(solveTextBox);
            this.Controls.Add(diapason);
            this.Controls.Add(buttoncheck);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            hideDifficultySelect();
            numberDiapason = 50;
            createGameElements();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            hideDifficultySelect();
            numberDiapason = 100;
            createGameElements();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            hideDifficultySelect();
            numberDiapason = 1000;
            createGameElements();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
