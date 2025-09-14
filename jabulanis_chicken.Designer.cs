namespace Jabulanis_Chicken_Pizzas
{
    partial class frmJabulanisChickenPizzas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.cmbSize = new System.Windows.Forms.ComboBox();
            this.grpToppings = new System.Windows.Forms.GroupBox();
            this.chkeCheese = new System.Windows.Forms.CheckBox();
            this.chkPeppers = new System.Windows.Forms.CheckBox();
            this.chkOlives = new System.Windows.Forms.CheckBox();
            this.grpDelivery = new System.Windows.Forms.GroupBox();
            this.radDelivery = new System.Windows.Forms.RadioButton();
            this.radCollect = new System.Windows.Forms.RadioButton();
            this.btnCalculateCost = new System.Windows.Forms.Button();
            this.grptillSlip = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblOutput = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            this.grpToppings.SuspendLayout();
            this.grpDelivery.SuspendLayout();
            this.grptillSlip.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "Enter Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 133);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(153, 27);
            this.label2.TabIndex = 1;
            this.label2.Text = "Enter Address:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(198, 241);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 27);
            this.label3.TabIndex = 2;
            this.label3.Text = "How many?";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(174, 82);
            this.txtName.Multiline = true;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(134, 30);
            this.txtName.TabIndex = 3;
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Comic Sans MS", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(174, 130);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(134, 43);
            this.txtAddress.TabIndex = 4;
            // 
            // nudQty
            // 
            this.nudQty.Location = new System.Drawing.Point(320, 234);
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new System.Drawing.Size(50, 34);
            this.nudQty.TabIndex = 5;
            this.nudQty.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // cmbSize
            // 
            this.cmbSize.FormattingEnabled = true;
            this.cmbSize.Items.AddRange(new object[] {
            "Large",
            "Medium",
            "Small"});
            this.cmbSize.Location = new System.Drawing.Point(17, 233);
            this.cmbSize.Name = "cmbSize";
            this.cmbSize.Size = new System.Drawing.Size(121, 35);
            this.cmbSize.TabIndex = 6;
            // 
            // grpToppings
            // 
            this.grpToppings.Controls.Add(this.chkeCheese);
            this.grpToppings.Controls.Add(this.chkPeppers);
            this.grpToppings.Controls.Add(this.chkOlives);
            this.grpToppings.Font = new System.Drawing.Font("Comic Sans MS", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpToppings.Location = new System.Drawing.Point(17, 298);
            this.grpToppings.Name = "grpToppings";
            this.grpToppings.Size = new System.Drawing.Size(190, 126);
            this.grpToppings.TabIndex = 7;
            this.grpToppings.TabStop = false;
            this.grpToppings.Text = "Toppings";
            // 
            // chkeCheese
            // 
            this.chkeCheese.AutoSize = true;
            this.chkeCheese.Location = new System.Drawing.Point(6, 86);
            this.chkeCheese.Name = "chkeCheese";
            this.chkeCheese.Size = new System.Drawing.Size(125, 25);
            this.chkeCheese.TabIndex = 11;
            this.chkeCheese.Text = "Extra Cheese";
            this.chkeCheese.UseVisualStyleBackColor = true;
            // 
            // chkPeppers
            // 
            this.chkPeppers.AutoSize = true;
            this.chkPeppers.Location = new System.Drawing.Point(6, 59);
            this.chkPeppers.Name = "chkPeppers";
            this.chkPeppers.Size = new System.Drawing.Size(83, 25);
            this.chkPeppers.TabIndex = 12;
            this.chkPeppers.Text = "peppers";
            this.chkPeppers.UseVisualStyleBackColor = true;
            // 
            // chkOlives
            // 
            this.chkOlives.AutoSize = true;
            this.chkOlives.Location = new System.Drawing.Point(6, 33);
            this.chkOlives.Name = "chkOlives";
            this.chkOlives.Size = new System.Drawing.Size(67, 25);
            this.chkOlives.TabIndex = 11;
            this.chkOlives.Text = "olives";
            this.chkOlives.UseVisualStyleBackColor = true;
            // 
            // grpDelivery
            // 
            this.grpDelivery.Controls.Add(this.radDelivery);
            this.grpDelivery.Controls.Add(this.radCollect);
            this.grpDelivery.Font = new System.Drawing.Font("Comic Sans MS", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDelivery.Location = new System.Drawing.Point(227, 287);
            this.grpDelivery.Name = "grpDelivery";
            this.grpDelivery.Size = new System.Drawing.Size(162, 118);
            this.grpDelivery.TabIndex = 8;
            this.grpDelivery.TabStop = false;
            this.grpDelivery.Text = "Delivery made";
            // 
            // radDelivery
            // 
            this.radDelivery.AutoSize = true;
            this.radDelivery.Location = new System.Drawing.Point(8, 69);
            this.radDelivery.Name = "radDelivery";
            this.radDelivery.Size = new System.Drawing.Size(83, 25);
            this.radDelivery.TabIndex = 12;
            this.radDelivery.TabStop = true;
            this.radDelivery.Text = "delivery";
            this.radDelivery.UseVisualStyleBackColor = true;
            // 
            // radCollect
            // 
            this.radCollect.AutoSize = true;
            this.radCollect.Location = new System.Drawing.Point(8, 33);
            this.radCollect.Name = "radCollect";
            this.radCollect.Size = new System.Drawing.Size(75, 25);
            this.radCollect.TabIndex = 11;
            this.radCollect.TabStop = true;
            this.radCollect.Text = "collect";
            this.radCollect.UseVisualStyleBackColor = true;
            // 
            // btnCalculateCost
            // 
            this.btnCalculateCost.Location = new System.Drawing.Point(227, 437);
            this.btnCalculateCost.Name = "btnCalculateCost";
            this.btnCalculateCost.Size = new System.Drawing.Size(106, 66);
            this.btnCalculateCost.TabIndex = 9;
            this.btnCalculateCost.Text = "Calculate Cost";
            this.btnCalculateCost.UseVisualStyleBackColor = true;
            this.btnCalculateCost.Click += new System.EventHandler(this.btnCalculateCost_Click);
            // 
            // grptillSlip
            // 
            this.grptillSlip.Controls.Add(this.panel1);
            this.grptillSlip.Location = new System.Drawing.Point(435, 119);
            this.grptillSlip.Name = "grptillSlip";
            this.grptillSlip.Size = new System.Drawing.Size(244, 373);
            this.grptillSlip.TabIndex = 10;
            this.grptillSlip.TabStop = false;
            this.grptillSlip.Text = "TILL slip";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblOutput);
            this.panel1.Location = new System.Drawing.Point(6, 33);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(232, 324);
            this.panel1.TabIndex = 0;
            // 
            // lblOutput
            // 
            this.lblOutput.AutoSize = true;
            this.lblOutput.Font = new System.Drawing.Font("Comic Sans MS", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOutput.Location = new System.Drawing.Point(3, 13);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(90, 21);
            this.lblOutput.TabIndex = 0;
            this.lblOutput.Text = "**********";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(174, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(237, 27);
            this.label4.TabIndex = 11;
            this.label4.Text = "Jabulanis Chicken Pizzas";
            // 
            // frmJabulanisChickenPizzas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 27F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(706, 517);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.grptillSlip);
            this.Controls.Add(this.btnCalculateCost);
            this.Controls.Add(this.grpDelivery);
            this.Controls.Add(this.grpToppings);
            this.Controls.Add(this.cmbSize);
            this.Controls.Add(this.nudQty);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "frmJabulanisChickenPizzas";
            this.Text = "Jabulanis_Chicken_Pizzas";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            this.grpToppings.ResumeLayout(false);
            this.grpToppings.PerformLayout();
            this.grpDelivery.ResumeLayout(false);
            this.grpDelivery.PerformLayout();
            this.grptillSlip.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.NumericUpDown nudQty;
        private System.Windows.Forms.ComboBox cmbSize;
        private System.Windows.Forms.GroupBox grpToppings;
        private System.Windows.Forms.GroupBox grpDelivery;
        private System.Windows.Forms.Button btnCalculateCost;
        private System.Windows.Forms.GroupBox grptillSlip;
        private System.Windows.Forms.CheckBox chkeCheese;
        private System.Windows.Forms.CheckBox chkPeppers;
        private System.Windows.Forms.CheckBox chkOlives;
        private System.Windows.Forms.RadioButton radDelivery;
        private System.Windows.Forms.RadioButton radCollect;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblOutput;
    }
}

