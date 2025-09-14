using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Jabulanis_Chicken_Pizzas
{
    public partial class frmJabulanisChickenPizzas : Form
    {
        public frmJabulanisChickenPizzas()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnCalculateCost_Click(object sender, EventArgs e)
        {
            //declaring variables
            string name, sizeName, address, deliveryname, decision;
            int qty;
            double Extras = 0, basicCost, Cost, deliveryCharge, vat, total;


            //input
            name = txtName.Text;
            address = txtAddress.Text;
            qty = int.Parse(nudQty.Value.ToString());
            sizeName = cmbSize.SelectedItem.ToString();

            //processing
            if (chkOlives.Checked)
            {
                Extras += (10 * (qty * 1));
            }
            if (chkPeppers.Checked)
            {
                Extras +=( 5 * (qty * 1));
            }
            if (chkeCheese.Checked)
            {
                Extras += (20 * (qty * 1));
            }

            if (radCollect.Checked)
            {
                deliveryname = "collect";
            }
            else
            {
                deliveryname = "delivery";
            }
            jabulani jbl = new jabulani(name, address, sizeName, qty, Extras, deliveryname);
            basicCost = jbl.basicCost();
            deliveryCharge = jbl.deliveryCharge();
            Cost = jbl.Cost();
            vat = jbl.Vat();
            total = jbl.totalDue();
            decision = jbl.deliveryDecision();
            lblOutput.Text = decision + "\n\n Basic Cost " + basicCost.ToString("C") + "\nCost " + Cost.ToString("C") + "\nExtras " + Extras.ToString("C") + "\nDelivery Charge " + deliveryCharge.ToString("C") + "\nVat " + vat.ToString("C") + "\nTotal due " + total.ToString("C");










        }
    }
}    

                                