using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VILORIA_IT_WM201_LABACT2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Button1_Click (object sender, EventArgs e)

        {
            
        
            double value1, value2, value3, value4, value5;

            double.TryParse(Textbox.Text, out value1);
            double.TryParse(Textbox2.Text, out value2);
            double.TryParse(Textbox3.Text, out value3);
            double.TryParse(Textbox4.Text, out value4);
            double.TryParse(Textbox5.Text, out value5);

            double abs1 = Math.Abs(value1);
            double abs2 = Math.Abs(value2);
            double abs3 = Math.Abs(value3);
            double abs4 = Math.Abs(value4);
            double abs5 = Math.Abs(value5);

            double sqrt = Math.Sqrt(value1);
            double sqrt2 = Math.Sqrt(value2);
            double sqrt3 = Math.Sqrt(value3);
            double sqrt4 = Math.Sqrt(value4);
            double sqrt5 = Math.Sqrt(value5);

            double floor1= Math.Floor(value1);
            double floor2= Math.Floor(value2);
            double floor3= Math.Floor(value3);
            double floor4= Math.Floor(value4);
            double floor5 = Math.Floor(value5);

            double max = Math.Max(Math.Max(Math.Max(Math.Max(value1,value2), value3), value4), value5);
            double min = Math.Min(Math.Min(Math.Min(Math.Min(value1, value2), value3), value4), value5);


            ResultLBL.Text = $"\nAbsolute Values {abs1}, {abs2}, {abs3}, {abs4}, {abs5}" +
                $"\n Square Roots: {abs1}" +
                $"\n Floor Values: {floor1}, {floor2}, {floor3} ,{floor4} ,{floor5}" +
                $"\n Maximum Values:   {max}" +
                $"\n Minimum Values: {min}";
        }
        private void Button2_Click(object sender, EventArgs e)
        {
            

            Textbox.Clear();
            Textbox2.Clear();
            Textbox3.Clear();
            Textbox4.Clear();
            Textbox5.Clear();
            ResultLBL.Text = "";
            Textbox.Focus();

            
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
