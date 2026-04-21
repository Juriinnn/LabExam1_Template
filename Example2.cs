using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Timajo_IT202NS_LabExam1_Midterm
{
    public partial class Example2 : Form
    {
        private double amount_paid, price, cash_given, change;
        private int quantity;

        public Example2()
        {
            InitializeComponent();
        }

        private void CalculateBtn_Click(object sender, EventArgs e)
        {
            if (qtytxtbox.Text.Length == 0 || !int.TryParse(qtytxtbox.Text, out quantity))
            {
                MessageBox.Show("Please indicate the quantity for item chosen.");
                qtytxtbox.Focus();
            }
            else
            {
                double.TryParse(cash_giventxtbox.Text, out cash_given);

                if (cash_giventxtbox.Text.Length == 0 || cash_given < amount_paid)
                {
                    MessageBox.Show("Please verify amount provided.");
                    cash_giventxtbox.Focus();
                }
                else
                {
                    change = cash_given - amount_paid;
                    changetxtbox.Text = change.ToString("n");
                }
            }
        }

        private void qtytxtbox_TextChanged(object sender, EventArgs e)
        {
            double.TryParse(pricetxtbox.Text, out price);
            int.TryParse(qtytxtbox.Text, out quantity);

            amount_paid = price * quantity;
            amt_paidtxtbox.Text = amount_paid.ToString("n");
        }

        private void NewBtn_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                    c.Text = "";
            }

        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Combo Meal A";
            pricetxtbox.Text = "89.50";

            qtytxtbox.Focus();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Friend Meal A";
            pricetxtbox.Text = "391.90";

            qtytxtbox.Focus();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Double Value Meal A";
            pricetxtbox.Text = "191.00";

            qtytxtbox.Focus();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Family Combo Meal A";
            pricetxtbox.Text = "799.30";

            qtytxtbox.Focus();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Combo Meal B";
            pricetxtbox.Text = "120.50";

            qtytxtbox.Focus();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Breakfast Meal A";
            pricetxtbox.Text = "91.30";

            qtytxtbox.Focus();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Pasta Meal 101";
            pricetxtbox.Text = "98.00";

            qtytxtbox.Focus();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Family Combo Meal B";
            pricetxtbox.Text = "999.90";

            qtytxtbox.Focus();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Chicken Meal A";
            pricetxtbox.Text = "177.30";

            qtytxtbox.Focus();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Lunch Value Meal 1";
            pricetxtbox.Text = "199.10";

            qtytxtbox.Focus();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Double Palabok Meal";
            pricetxtbox.Text = "120.50";

            qtytxtbox.Focus();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Chicken Meal 2";
            pricetxtbox.Text = "191.30";

            qtytxtbox.Focus();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Pancake Value Meal A";
            pricetxtbox.Text = "97.30";

            qtytxtbox.Focus();
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Breakfast Meal B";
            pricetxtbox.Text = "133.30";

            qtytxtbox.Focus();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = "Lunch Value Meal B";
            pricetxtbox.Text = "191.30";

            qtytxtbox.Focus();
        }

    }
}
