using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restaurant
{
    public partial class Form1 : Form
    {
        double friesup = 50, burgerup = 80, saladup = 100, sandwichup = 75, cheeseup = 80, chickenup = 100;
        double waterup = 15, teaup = 15, colaup = 20, chocolateup = 25, pancakesup = 30, orangeup = 25;

        double friestp, burgertp, saladtp, sandwichtp, cheesetp, chickentp;
        double watertp, teatp, colatp, chocolatetp, pancakestp, orangetp;
        double subtotal = 0;
        private double tax;
        private double grdtotal;

        public Form1()
        {
            InitializeComponent();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Datelbl.Text = DateTime.Now.ToLongTimeString();
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Datelbl.Text = DateTime.Now.ToLongTimeString();
        }

        private void Datelbl_Click(object sender, EventArgs e)
        {

        }

        private void Subtotallbl_Click(object sender, EventArgs e)
        {

        }

        private void FriesCb_CheckedChanged(object sender, EventArgs e)
        {
            if (FriesCb.Checked == true)
            {
                FriesTB.Enabled = true;
            }
            if (FriesCb.Checked == false)
            {
                FriesTB.Enabled = false;
                FriesTB.Text = "0";
            }
        }

        private void BurgerCb_CheckedChanged(object sender, EventArgs e)
        {
            if (BurgerCb.Checked == true)
            {
                BurgerTb.Enabled = true;
            }
            if (BurgerCb.Checked == false)
            {
                BurgerTb.Enabled = false;
                BurgerTb.Text = "0";
            }
        }

        private void SaladCb_CheckedChanged(object sender, EventArgs e)
        {
            if (SaladCb.Checked == true)
            {
                SaladTb.Enabled = true;
            }
            if (SaladCb.Checked == false)
            {
                SaladTb.Enabled = false;
                SaladTb.Text = "0";
            }
        }

        private void SandwichCb_CheckedChanged(object sender, EventArgs e)
        {
            if (SandwichCb.Checked == true)
            {
                SandwichTb.Enabled = true;
            }
            if (SandwichCb.Checked == false)
            {
                SandwichTb.Enabled = false;
                SandwichTb.Text = "0";
            }
        }

        private void ChickenCb_CheckedChanged(object sender, EventArgs e)
        {
            if (ChickenCb.Checked == true)
            {
                ChickenTb.Enabled = true;
            }
            if (ChickenCb.Checked == false)
            {
                ChickenTb.Enabled = false;
                ChickenTb.Text = "0";
            }
        }

        private void cheeseCb_CheckedChanged(object sender, EventArgs e)
        {
            if (cheeseCb.Checked == true)
            {
                CheeseTb.Enabled = true;
            }
            if (cheeseCb.Checked == false)
            {
                CheeseTb.Enabled = false;
                CheeseTb.Text = "0";
            }
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FriesCb.Checked = false;
            BurgerCb.Checked = false;
            SaladCb.Checked = false;
            SandwichCb.Checked = false;
            ChickenCb.Checked = false;
            cheeseCb.Checked = false;
            TeaCb.Checked = false;
            ColaCb.Checked = false;
            WaterCb.Checked = false;
            ChocolateCb.Checked = false;
            PancakesCb.Checked = false;
            OrangeCb.Checked = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            friestp = friesup * Convert.ToDouble(FriesTB.Text);
            burgertp = burgerup * Convert.ToDouble(BurgerTb.Text);
            saladtp = saladup * Convert.ToDouble(SaladTb.Text);
            sandwichtp = sandwichup * Convert.ToDouble(SandwichTb.Text);
            chickentp = chickenup * Convert.ToDouble(ChickenTb.Text);
            cheesetp = cheeseup * Convert.ToDouble(CheeseTb.Text);
            teatp = teaup * Convert.ToDouble(TeaTb.Text);
            colatp = colaup * Convert.ToDouble(ColaTb.Text);
            watertp = waterup * Convert.ToDouble(WaterTb.Text);
            chocolatetp = chocolateup * Convert.ToDouble(ChocolateTb.Text);
            pancakestp = pancakesup * Convert.ToDouble(PancakesTb.Text);
            orangetp = orangeup * Convert.ToDouble(OrangeTb.Text);

            ReceiptTb.Clear();
            subtotal = 0;
            tax = 0;
            grdtotal = 0;
            ReceiptTb.AppendText(Environment.NewLine);
            ReceiptTb.AppendText("\tManpreet's Restaurant\t" + Datelbl.Text + Environment.NewLine);
            ReceiptTb.AppendText("\t************************" + Environment.NewLine);

            if (FriesCb.Checked == true)
            {
                ReceiptTb.AppendText("\tFries: \t" + friestp + "Rs" + Environment.NewLine);
                subtotal += friestp;
                Subtotallbl.Text = subtotal.ToString();
            }

            if (BurgerCb.Checked == true)
            {
                ReceiptTb.AppendText("\tBurger: \t" + burgertp + "Rs" + Environment.NewLine);
                subtotal += burgertp;
                Subtotallbl.Text = subtotal.ToString();
            }

            if (SaladCb.Checked == true)
            {
                ReceiptTb.AppendText("\tSalad: \t" + saladtp + "Rs" + Environment.NewLine);
                subtotal += saladtp;
                Subtotallbl.Text = subtotal.ToString();
            }

            if (SandwichCb.Checked == true)
            {
                ReceiptTb.AppendText("\tSandwich: \t" + sandwichtp + "Rs" + Environment.NewLine);
                subtotal += sandwichtp;
                Subtotallbl.Text = subtotal.ToString();
            }

            if (ChickenCb.Checked == true)
            {
                ReceiptTb.AppendText("\tChicken: \t" + chickentp + "Rs" + Environment.NewLine);
                subtotal += chickentp;
                Subtotallbl.Text = subtotal.ToString();
            }

            if (cheeseCb.Checked == true)
            {
                ReceiptTb.AppendText("\tCheese: \t" + cheesetp + "Rs" + Environment.NewLine);
                subtotal += cheesetp;
                Subtotallbl.Text = subtotal.ToString();
            }

            if (TeaCb.Checked == true)
            {
                ReceiptTb.AppendText("\tTea: \t" + teatp + "Rs" + Environment.NewLine);
                subtotal += teatp;
                Subtotallbl.Text = subtotal.ToString();
            }

            if (ColaCb.Checked == true)
            {
                ReceiptTb.AppendText("\tCola: \t" + colatp + "Rs" + Environment.NewLine);
                subtotal += colatp;
                Subtotallbl.Text = subtotal.ToString();
            }

            if (WaterCb.Checked == true)
            {
                ReceiptTb.AppendText("\tWater: \t" + watertp + "Rs" + Environment.NewLine);
                subtotal += watertp;
                Subtotallbl.Text = subtotal.ToString();
            }

            if (ChocolateCb.Checked == true)
            {
                ReceiptTb.AppendText("\tChocolate: \t" + chocolatetp + "Rs" + Environment.NewLine);
                subtotal += chocolatetp;
                Subtotallbl.Text = subtotal.ToString();
            }

            if (PancakesCb.Checked == true)
            {
                ReceiptTb.AppendText("\tPancakes: \t" + pancakestp + "Rs" + Environment.NewLine);
                subtotal += pancakestp;
                Subtotallbl.Text = subtotal.ToString();
            }

            if (OrangeCb.Checked == true)
            {
                ReceiptTb.AppendText("\tOrange: \t" + orangetp + "Rs" + Environment.NewLine);
                subtotal += orangetp;
                Subtotallbl.Text = subtotal.ToString();
            }

            tax = subtotal * 0.16;
            grdtotal = subtotal + tax;
            taxlbl.Text = "Rs " + tax;
            grdtotallbl.Text = "Rs " + grdtotal;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void TeaCb_CheckedChanged(object sender, EventArgs e)
        {
            if (TeaCb.Checked == true)
            {
                TeaTb.Enabled = true;
            }
            if (TeaCb.Checked == false)
            {
                TeaTb.Enabled = false;
                TeaTb.Text = "0";
            }
        }

        private void ColaCb_CheckedChanged(object sender, EventArgs e)
        {
            if (ColaCb.Checked == true)
            {
                ColaTb.Enabled = true;
            }
            if (ColaCb.Checked == false)
            {
                ColaTb.Enabled = false;
                ColaTb.Text = "0";
            }
        }

        private void WaterCb_CheckedChanged(object sender, EventArgs e)
        {
            if (WaterCb.Checked == true)
            {
                WaterTb.Enabled = true;
            }
            if (WaterCb.Checked == false)
            {
                WaterTb.Enabled = false;
                WaterTb.Text = "0";
            }
        }

        private void ChocolateCb_CheckedChanged(object sender, EventArgs e)
        {
            if (ChocolateCb.Checked == true)
            {
                ChocolateTb.Enabled = true;
            }
            if (ChocolateCb.Checked == false)
            {
                ChocolateTb.Enabled = false;
                ChocolateTb.Text = "0";
            }
        }

        private void PancakesCb_CheckedChanged(object sender, EventArgs e)
        {
            if (PancakesCb.Checked == true)
            {
                PancakesTb.Enabled = true;
            }
            if (PancakesCb.Checked == false)
            {
                PancakesTb.Enabled = false;
                PancakesTb.Text = "0";
            }
        }

        private void OrangeCb_CheckedChanged(object sender, EventArgs e)
        {
            if (OrangeCb.Checked == true)
            {
                OrangeTb.Enabled = true;
            }
            if (OrangeCb.Checked == false)
            {
                OrangeTb.Enabled = false;
                OrangeTb.Text = "0";
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString(ReceiptTb.Text + "\tSubTotal " + Subtotallbl.Text + "\tTax: " + taxlbl.Text + "\tGrand Total" + grdtotallbl.Text, new Font("Century Gothic", 12, FontStyle.Regular), Brushes.Blue, new Point(130));
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void SaladTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void ReceiptTb_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
