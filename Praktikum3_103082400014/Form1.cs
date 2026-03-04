using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Praktikum3_103082400014
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double angka1, angka2, hasil;
        string operasi;

        private void button9_Click(object sender, EventArgs e)
        {
            textbox.Text = textbox.Text + "9";
        }

        private void button0_Click(object sender, EventArgs e)
        {
            textbox.Text = textbox.Text + "0";
        }

        private void textbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            textbox.Text = textbox.Text + "1";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textbox.Text = textbox.Text + "8";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textbox.Text = textbox.Text + "7";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textbox.Text = textbox.Text + "6";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textbox.Text = textbox.Text + "2";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textbox.Text = textbox.Text + "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textbox.Text = textbox.Text + "5";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textbox.Text = textbox.Text + "3";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            operasi = "+";

            angka1 = double.Parse(textbox.Text);

            textbox.Clear();
        }

        private void buttonBagi_Click(object sender, EventArgs e)
        {
            operasi = ":";

            angka1 = double.Parse(textbox.Text);

            textbox.Clear();
        }

        private void samaDengan_Click(object sender, EventArgs e)
        {
           angka2 = double.Parse(textbox.Text);
            switch(operasi)
            {
                case "+":
                    hasil = angka1 + angka2;
                    textbox.Text= hasil.ToString();
                    break;

                case "-":
                    hasil = angka1 - angka2;
                    textbox.Text = hasil.ToString();
                    break;

                case "x":
                    hasil = angka1 * angka2;
                    textbox.Text = hasil.ToString();
                    break;

                case ":":
                    hasil = angka1 / angka2;
                    textbox.Text = hasil.ToString();
                    break;
            }
        }


        private void button11_Click(object sender, EventArgs e)
        {
            operasi = "-";

            angka1 = double.Parse(textbox.Text);

            textbox.Clear();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            operasi = "x";

            angka1 = double.Parse(textbox.Text);

            textbox.Clear();
        }
    }
}
