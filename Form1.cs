using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace unit_converter
{
    public partial class Form1 : Form
    {
        double value, converted_value;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            value = double.Parse(textBox1.Text);//inputs value
            if (radioButton1.Checked & radioButton4.Checked)//fahrenheit -> fahrenheit
            {
                converted_value = value;//converts value
            }
            if (radioButton1.Checked & radioButton5.Checked)//fahrenheit -> celsius
            {
                converted_value = Math.Round((value - 32 * 5/9), 0);//converts value
            }
            if (radioButton1.Checked & radioButton6.Checked)//fahrenheit -> kelvin
            {
                converted_value = Math.Round(((value - 32 * 5/9) + 273.15), 0);//converts value
            }
            if (radioButton2.Checked & radioButton4.Checked)//celsius -> fahrenheit
            {
                converted_value = Math.Round(value * 1.8 + 32, 0);//converts value
            }
            if (radioButton2.Checked & radioButton5.Checked)//celsius -> celsius
            {
                converted_value = value;//converts value
            }
            if (radioButton2.Checked & radioButton6.Checked)//celsius -> kelvin
            {
                converted_value = Math.Round(value + 273.15, 0);//converts value
            }
            if (radioButton3.Checked & radioButton4.Checked)//kelvin -> fahrenheit
            {
               converted_value = Math.Round(((value - 273.15) * 9/5) + 32, 0);//converts value
            }
            if (radioButton3.Checked & radioButton5.Checked)//kelvin -> celsius
            {
                converted_value = Math.Round(value - 273.15, 0);//converts value
            }
            if (radioButton3.Checked & radioButton6.Checked)//kelvin -> kelvin
            {
                converted_value = value;//converts value
            }
            textBox2.Text = converted_value.ToString() + "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            value = double.Parse(textBox3.Text);//inputs value
            if (radioButton7.Checked & radioButton10.Checked)//dollars -> dollars
            {
                converted_value = value;//converts value
            }
            if (radioButton7.Checked & radioButton11.Checked)//dollars -> pounds
            {
                converted_value = Math.Round(value * 0.81, 2);//converts value
            }
            if (radioButton7.Checked & radioButton12.Checked)//dollars -> euros
            {
                converted_value = Math.Round(value * 0.93, 2);//converts value
            }
            if (radioButton8.Checked & radioButton10.Checked)//pounds -> dollars
            {
               converted_value = Math.Round(value * 1.24, 2);//converts value
            }
            if (radioButton8.Checked & radioButton11.Checked)//pounds -> pounds
            {
                converted_value = value;//converts value
            }
            if (radioButton8.Checked & radioButton12.Checked)//pounds -> euros
            {
                converted_value = Math.Round(value * 1.15, 2);//converts value
            }
            if (radioButton9.Checked & radioButton10.Checked)//euros -> dollars
            {
                converted_value = Math.Round(value * 1.07, 2);//converts value
            }
            if (radioButton9.Checked & radioButton11.Checked)//euros -> pounds
            {
                converted_value = Math.Round(value * 0.87, 2);//converts value
            }
            if (radioButton9.Checked & radioButton12.Checked)//euros -> euros
            {
                converted_value = value;//converts value
            }
            textBox4.Text = converted_value.ToString() + "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            value = double.Parse(textBox5.Text);//inputs value
            if (radioButton13.Checked & radioButton16.Checked)//cubic metres -> cubic metres
            {
                converted_value = value;//converts value
            }
            if (radioButton13.Checked & radioButton17.Checked)//cubic metres -> cubic centimetres
            {
                converted_value = Math.Round(value * 1000000, 0);//converts value
            }
            if (radioButton13.Checked & radioButton18.Checked)//cubic metres -> cubic millimetres
            {
                converted_value = Math.Round(value * 1000000000, 0);//converts value
            }
            if (radioButton14.Checked & radioButton16.Checked)//cubic centimetres -> cubic metres
            {
                converted_value = Math.Round(value / 1000000, 0);//converts value
            }
            if (radioButton14.Checked & radioButton17.Checked)//cubic centimetres -> cubic centimetres
            {
                converted_value = value;//converts value
            }
            if (radioButton14.Checked & radioButton18.Checked)//cubic centimetres -> cubic millimetres
            {
                converted_value = Math.Round(value * 1000, 0);//converts value
            }
            if (radioButton15.Checked & radioButton16.Checked)//cubic millimetres -> cubic metres
            {
                converted_value = Math.Round(value / 1000000000, 0);//converts value
            }
            if (radioButton15.Checked & radioButton17.Checked)//cubic millimetres -> cubic centimetres
            {
                converted_value = Math.Round(value / 1000, 0);//converts value
            }
            if (radioButton15.Checked & radioButton18.Checked)//cubic millimetres -> cubic millimetres
            {
                converted_value = value;//converts value
            }
            textBox6.Text = converted_value.ToString() + "";
        }


    }
}
