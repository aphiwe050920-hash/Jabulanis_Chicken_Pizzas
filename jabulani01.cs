using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jabulanis_Chicken_Pizzas
{
    public class jabulani
    {
        //private attributes or instance variables or fields
        private string Name;
        private string Address;
        private string sizeName;
        private int Qty;
        private double Extras;
        private string deliveryName;

        //property structures
        public string propName
        {
            get { return Name; }
            set { Name = value; }
        }
        public string propAddress
        {
            get { return Address; }
            set { Address = value; }    
        }
        public string propsizeName
        {
            get { return sizeName; }
            set
            {
                sizeName = value;
            }
        }
         public int propQty
        {
            get { return Qty; }
            set
            {
                Qty = value;
            }
        }
        public double propExtras
        {
            get { return Extras; }
            set
            {
                Extras = value;
            }
        }
        public string propdeliveryName
        {
            get { return deliveryName; }
            set
            {
                deliveryName = value;
            }
        }




        //default constructor
        public jabulani()
        {
            propName = "";
            propAddress = "";
            propsizeName = "";
            propQty = 0;
            propExtras = 0;
            propdeliveryName = "";

        }
        
        //parameterised construcor
        public jabulani(string name, string address, string sizeName, int qty, double extras, string deliveryName)
        {
            propName = name;
            propAddress = address;
            propsizeName = sizeName;
            propQty = qty;
            propExtras = extras;
            propdeliveryName = deliveryName;
           
        }

        //methods[actions]
        public double basicCost()
        {
            //declaring variables
            double basiccost = 0;
            if (propsizeName == "Large")
            {
                basiccost = 75;
            }
            else if (propsizeName == "Medium")
            {
                basiccost = 60;
            }
            else if(propsizeName == "Small")
            {
                basiccost = 45;
            }
            return basiccost;
        }


       public double Cost()
        {
            //declaring variables
            double Cost=0;

            if (propsizeName == "Large")
            {
                Cost = 75*propQty;
            }
            else if (propsizeName == "Medium")
            {
              Cost = 60*propQty;
            }
            else if (propsizeName == "Small")
            {
               Cost = 45*propQty;
            }
            return Cost;
        }

        public double deliveryCharge()
        {
            //declaring variables
            double charge = 0.0d;
        

            if(propdeliveryName=="delivery")
            {
                charge = 20;
            }
            else
            {
                charge = 0;
            }
            return charge;  
        }

        public string deliveryDecision()
        {
            string decision;


            if (propdeliveryName == "delivery")
            {
                decision = " Delivery Order for " + propName+"\ndelivered to "+propAddress;
            }
            else
            {
                decision = "Pick Up Order for " + propName;
            }
            return decision;
        }
        public double Vat()
        {
            double vat,total;
            total = Cost() + deliveryCharge() + propExtras;

            vat = (15 / 100.0) * total;
            return vat;
        }

        public double totalDue()
        {
            double total,totalDue;
            total= Cost() + deliveryCharge() + propExtras;
            totalDue = total + Vat();
            return totalDue;
        }



















    }
}
