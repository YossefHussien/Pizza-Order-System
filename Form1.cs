using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class frmPizzaOrder : Form
    {
        private int Total;
        private int CurrentPrice = 0;
        public frmPizzaOrder()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to place this order?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
            {
                MessageBox.Show("Order Placed Successfully.", "Ordered", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);
                btnPlaceOrder.Enabled = false;
                gbPizzaSize.Enabled = false;
                gbTopping.Enabled = false;
                gbCrust.Enabled = false;
                gbWhereToEat.Enabled = false;
            }
            else 
            {
            
            }
        }

        private void lblSummary_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblSummaryCrust_Click(object sender, EventArgs e)
        {

        }
        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();

        }


        //_________________________________________________________________
        // Logic area

        int GetSelectedCrustPrice()
        {
            if(rbThickCrust.Checked)
            {
                return Convert.ToInt32(rbThickCrust.Tag);
            }
            else if (rbThinCrust.Checked)
            {
                return Convert.ToInt32(rbThinCrust.Tag);
            }
           else 
            {
                return Convert.ToInt32(rbStuffedCrust.Tag);
            }


        }
        int CalculateToppingsPrice()
        {
            int price = 0;

            if(chkExtraCheese.Checked)
            {
               price += Convert.ToInt32(chkExtraCheese.Tag);
            }

            if(chkMushrooms.Checked)
            {
                price += Convert.ToInt32(chkMushrooms.Tag);
            }

            if (chkOlives.Checked)
            {
                price+= Convert.ToInt32(chkOlives.Tag);
            }

            if (chkPepperoni.Checked)
            {
                price += Convert.ToInt32(chkPepperoni.Tag);
            }

            return price;
        }

        int GetSelectedSizePrice()
        {
            if (rbSmall.Checked)
            {
                return Convert.ToInt32(rbSmall.Tag);
            }
            else if (rbMedium.Checked)
            {
               return Convert.ToInt32(rbMedium.Tag);
            }
            else
            {
              return Convert.ToInt32(rbLarge.Tag);
            }

         
        }

        int CalculateTotal()
        {
            return GetSelectedSizePrice() + CalculateToppingsPrice() + GetSelectedCrustPrice();
        }

        void UpdateTotalPrice()
        {
 

            lblTotalPrice.Text = "Total : " + CalculateTotal().ToString() + " EGP";
        }

            void UpdateCrust()
        {
            UpdateTotalPrice();
            string Title = "Crust Type : ";
            if (rbThinCrust.Checked)
            {
                lblSummaryCrust.Text = Title + "Thin Crust";
                return;
            }
            else if (rbThickCrust.Checked)
            {
                lblSummaryCrust.Text = Title + "Thick Crust";
                return;
            }
            else
            {
                lblSummaryCrust.Text = Title + "Stuffed Crust";
                return;
            }
        }

        void UpdateSize()
        {
            UpdateTotalPrice();
            string Title = "Pizza Size : ";

            if (rbSmall.Checked)
            {
                lblSummarySize.Text = Title + "Small";
                return;
            }
            else if (rbMedium.Checked)
            {
                lblSummarySize.Text = Title + "Medium";
                return;
            }
            else
            {
                lblSummarySize.Text = Title + "Large";
                return;
            }
        }

        void UpdateToppings()
        {
            UpdateTotalPrice();

            string sToppings = "";

            if (chkExtraCheese.Checked)
                sToppings += "Extra Cheese, ";

            if (chkMushrooms.Checked)
                sToppings += "Mushrooms, ";

            if (chkOlives.Checked)
                sToppings += "Olives, ";

            if (chkPepperoni.Checked)
                sToppings += "Pepperoni, ";

            if (sToppings == "")
                sToppings = "No Toppings";
            else
                sToppings = sToppings.Substring(0, sToppings.Length - 2);

            lblSummaryToppings.Text = "Toppings: " + sToppings;
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbStuffedCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void chkExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }


       void ResetForm()
        {
            gbPizzaSize.Enabled = true;
            
            gbCrust.Enabled = true;
            gbWhereToEat.Enabled = true;
            rbMedium.Checked = true;
            rbThickCrust.Checked = true;
            rdEatIn.Checked = true;
            btnPlaceOrder.Enabled = true;

            gbTopping.Enabled = true;
            chkExtraCheese.Checked = false;
            chkMushrooms.Checked = false;
            chkOlives.Checked = false;
            chkPepperoni.Checked = false;

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void lblTotalPrice_Click(object sender, EventArgs e)
        {

        }
    }
}
