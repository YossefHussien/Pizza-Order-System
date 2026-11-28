namespace PizzaProject
{
    partial class frmPizzaOrder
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlCustomize = new System.Windows.Forms.Panel();
            this.gbWhereToEat = new System.Windows.Forms.GroupBox();
            this.rdTakeAway = new System.Windows.Forms.RadioButton();
            this.rdEatIn = new System.Windows.Forms.RadioButton();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnPlaceOrder = new System.Windows.Forms.Button();
            this.gbCrust = new System.Windows.Forms.GroupBox();
            this.rbStuffedCrust = new System.Windows.Forms.RadioButton();
            this.rbThickCrust = new System.Windows.Forms.RadioButton();
            this.rbThinCrust = new System.Windows.Forms.RadioButton();
            this.gbTopping = new System.Windows.Forms.GroupBox();
            this.chkPepperoni = new System.Windows.Forms.CheckBox();
            this.chkOlives = new System.Windows.Forms.CheckBox();
            this.chkMushrooms = new System.Windows.Forms.CheckBox();
            this.chkExtraCheese = new System.Windows.Forms.CheckBox();
            this.gbPizzaSize = new System.Windows.Forms.GroupBox();
            this.rbLarge = new System.Windows.Forms.RadioButton();
            this.rbMedium = new System.Windows.Forms.RadioButton();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.lblCustomizeTitle = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.lblWhereToEatSummary = new System.Windows.Forms.Label();
            this.lblTotalNote = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblSummaryToppings = new System.Windows.Forms.Label();
            this.lblSummaryCrust = new System.Windows.Forms.Label();
            this.lblSummarySize = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.pnlCustomize.SuspendLayout();
            this.gbWhereToEat.SuspendLayout();
            this.gbCrust.SuspendLayout();
            this.gbTopping.SuspendLayout();
            this.gbPizzaSize.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.panel1.Controls.Add(this.lblSubtitle);
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1179, 110);
            this.panel1.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.White;
            this.lblSubtitle.Location = new System.Drawing.Point(663, 68);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(148, 20);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Build Your Own Pizza";
            this.lblSubtitle.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(638, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(204, 40);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "PIZZA HOUSE";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // pnlCustomize
            // 
            this.pnlCustomize.BackColor = System.Drawing.Color.White;
            this.pnlCustomize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCustomize.Controls.Add(this.gbWhereToEat);
            this.pnlCustomize.Controls.Add(this.btnClear);
            this.pnlCustomize.Controls.Add(this.btnPlaceOrder);
            this.pnlCustomize.Controls.Add(this.gbCrust);
            this.pnlCustomize.Controls.Add(this.gbTopping);
            this.pnlCustomize.Controls.Add(this.gbPizzaSize);
            this.pnlCustomize.Controls.Add(this.lblCustomizeTitle);
            this.pnlCustomize.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlCustomize.Location = new System.Drawing.Point(20, 15);
            this.pnlCustomize.Name = "pnlCustomize";
            this.pnlCustomize.Size = new System.Drawing.Size(543, 741);
            this.pnlCustomize.TabIndex = 0;
            // 
            // gbWhereToEat
            // 
            this.gbWhereToEat.Controls.Add(this.rdTakeAway);
            this.gbWhereToEat.Controls.Add(this.rdEatIn);
            this.gbWhereToEat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbWhereToEat.Location = new System.Drawing.Point(24, 514);
            this.gbWhereToEat.Name = "gbWhereToEat";
            this.gbWhereToEat.Size = new System.Drawing.Size(485, 58);
            this.gbWhereToEat.TabIndex = 6;
            this.gbWhereToEat.TabStop = false;
            this.gbWhereToEat.Text = "Where to eat";
            // 
            // rdTakeAway
            // 
            this.rdTakeAway.AutoSize = true;
            this.rdTakeAway.Location = new System.Drawing.Point(289, 21);
            this.rdTakeAway.Name = "rdTakeAway";
            this.rdTakeAway.Size = new System.Drawing.Size(93, 20);
            this.rdTakeAway.TabIndex = 1;
            this.rdTakeAway.TabStop = true;
            this.rdTakeAway.Text = "Take Away";
            this.rdTakeAway.UseVisualStyleBackColor = true;
            // 
            // rdEatIn
            // 
            this.rdEatIn.AutoSize = true;
            this.rdEatIn.Location = new System.Drawing.Point(65, 21);
            this.rdEatIn.Name = "rdEatIn";
            this.rdEatIn.Size = new System.Drawing.Size(84, 20);
            this.rdEatIn.TabIndex = 0;
            this.rdEatIn.TabStop = true;
            this.rdEatIn.Text = "Eat Inside";
            this.rdEatIn.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(227)))), ((int)(((byte)(218)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.btnClear.Location = new System.Drawing.Point(298, 651);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(220, 45);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnPlaceOrder
            // 
            this.btnPlaceOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnPlaceOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlaceOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlaceOrder.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlaceOrder.ForeColor = System.Drawing.Color.White;
            this.btnPlaceOrder.Location = new System.Drawing.Point(22, 651);
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Size = new System.Drawing.Size(220, 45);
            this.btnPlaceOrder.TabIndex = 4;
            this.btnPlaceOrder.Text = "Place Order";
            this.btnPlaceOrder.UseVisualStyleBackColor = false;
            this.btnPlaceOrder.Click += new System.EventHandler(this.btnPlaceOrder_Click);
            // 
            // gbCrust
            // 
            this.gbCrust.Controls.Add(this.rbStuffedCrust);
            this.gbCrust.Controls.Add(this.rbThickCrust);
            this.gbCrust.Controls.Add(this.rbThinCrust);
            this.gbCrust.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbCrust.Location = new System.Drawing.Point(24, 376);
            this.gbCrust.Name = "gbCrust";
            this.gbCrust.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.gbCrust.Size = new System.Drawing.Size(494, 111);
            this.gbCrust.TabIndex = 3;
            this.gbCrust.TabStop = false;
            this.gbCrust.Text = "Crust Type";
            // 
            // rbStuffedCrust
            // 
            this.rbStuffedCrust.AutoSize = true;
            this.rbStuffedCrust.Location = new System.Drawing.Point(333, 45);
            this.rbStuffedCrust.Name = "rbStuffedCrust";
            this.rbStuffedCrust.Size = new System.Drawing.Size(155, 20);
            this.rbStuffedCrust.TabIndex = 2;
            this.rbStuffedCrust.TabStop = true;
            this.rbStuffedCrust.Tag = "30";
            this.rbStuffedCrust.Text = "Stuffed Crust (30 EGP)";
            this.rbStuffedCrust.UseVisualStyleBackColor = true;
            this.rbStuffedCrust.CheckedChanged += new System.EventHandler(this.rbStuffedCrust_CheckedChanged);
            // 
            // rbThickCrust
            // 
            this.rbThickCrust.AutoSize = true;
            this.rbThickCrust.Location = new System.Drawing.Point(183, 45);
            this.rbThickCrust.Name = "rbThickCrust";
            this.rbThickCrust.Size = new System.Drawing.Size(91, 20);
            this.rbThickCrust.TabIndex = 1;
            this.rbThickCrust.TabStop = true;
            this.rbThickCrust.Tag = "0";
            this.rbThickCrust.Text = "Thick Crust";
            this.rbThickCrust.UseVisualStyleBackColor = true;
            this.rbThickCrust.CheckedChanged += new System.EventHandler(this.rbThickCrust_CheckedChanged);
            // 
            // rbThinCrust
            // 
            this.rbThinCrust.AutoSize = true;
            this.rbThinCrust.Checked = true;
            this.rbThinCrust.Location = new System.Drawing.Point(20, 45);
            this.rbThinCrust.Name = "rbThinCrust";
            this.rbThinCrust.Size = new System.Drawing.Size(84, 20);
            this.rbThinCrust.TabIndex = 0;
            this.rbThinCrust.TabStop = true;
            this.rbThinCrust.Tag = "0";
            this.rbThinCrust.Text = "Thin Crust";
            this.rbThinCrust.UseVisualStyleBackColor = true;
            this.rbThinCrust.CheckedChanged += new System.EventHandler(this.rbThinCrust_CheckedChanged);
            // 
            // gbTopping
            // 
            this.gbTopping.Controls.Add(this.chkPepperoni);
            this.gbTopping.Controls.Add(this.chkOlives);
            this.gbTopping.Controls.Add(this.chkMushrooms);
            this.gbTopping.Controls.Add(this.chkExtraCheese);
            this.gbTopping.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbTopping.Location = new System.Drawing.Point(25, 210);
            this.gbTopping.Name = "gbTopping";
            this.gbTopping.Size = new System.Drawing.Size(493, 139);
            this.gbTopping.TabIndex = 2;
            this.gbTopping.TabStop = false;
            this.gbTopping.Text = "Toppings";
            // 
            // chkPepperoni
            // 
            this.chkPepperoni.AutoSize = true;
            this.chkPepperoni.Location = new System.Drawing.Point(19, 104);
            this.chkPepperoni.Name = "chkPepperoni";
            this.chkPepperoni.Size = new System.Drawing.Size(145, 20);
            this.chkPepperoni.TabIndex = 3;
            this.chkPepperoni.Tag = "40";
            this.chkPepperoni.Text = "Pepperoni (40 EGP)";
            this.chkPepperoni.UseVisualStyleBackColor = true;
            this.chkPepperoni.CheckedChanged += new System.EventHandler(this.checkBox4_CheckedChanged);
            // 
            // chkOlives
            // 
            this.chkOlives.AutoSize = true;
            this.chkOlives.Location = new System.Drawing.Point(19, 81);
            this.chkOlives.Name = "chkOlives";
            this.chkOlives.Size = new System.Drawing.Size(120, 20);
            this.chkOlives.TabIndex = 2;
            this.chkOlives.Tag = "10";
            this.chkOlives.Text = "Olives (10 EGP)";
            this.chkOlives.UseVisualStyleBackColor = true;
            this.chkOlives.CheckedChanged += new System.EventHandler(this.chkOlives_CheckedChanged);
            // 
            // chkMushrooms
            // 
            this.chkMushrooms.AutoSize = true;
            this.chkMushrooms.Location = new System.Drawing.Point(19, 58);
            this.chkMushrooms.Name = "chkMushrooms";
            this.chkMushrooms.Size = new System.Drawing.Size(152, 20);
            this.chkMushrooms.TabIndex = 1;
            this.chkMushrooms.Tag = "30";
            this.chkMushrooms.Text = "Mushrooms (30 EGP)";
            this.chkMushrooms.UseVisualStyleBackColor = true;
            this.chkMushrooms.CheckedChanged += new System.EventHandler(this.chkMushrooms_CheckedChanged);
            // 
            // chkExtraCheese
            // 
            this.chkExtraCheese.AutoSize = true;
            this.chkExtraCheese.Location = new System.Drawing.Point(19, 35);
            this.chkExtraCheese.Name = "chkExtraCheese";
            this.chkExtraCheese.Size = new System.Drawing.Size(162, 20);
            this.chkExtraCheese.TabIndex = 0;
            this.chkExtraCheese.Tag = "20";
            this.chkExtraCheese.Text = "Extra Cheese (20 EGP)";
            this.chkExtraCheese.UseVisualStyleBackColor = true;
            this.chkExtraCheese.CheckedChanged += new System.EventHandler(this.chkExtraCheese_CheckedChanged);
            // 
            // gbPizzaSize
            // 
            this.gbPizzaSize.Controls.Add(this.rbLarge);
            this.gbPizzaSize.Controls.Add(this.rbMedium);
            this.gbPizzaSize.Controls.Add(this.rbSmall);
            this.gbPizzaSize.Font = new System.Drawing.Font("Segoe UI Symbol", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbPizzaSize.Location = new System.Drawing.Point(25, 69);
            this.gbPizzaSize.Name = "gbPizzaSize";
            this.gbPizzaSize.Size = new System.Drawing.Size(493, 122);
            this.gbPizzaSize.TabIndex = 1;
            this.gbPizzaSize.TabStop = false;
            this.gbPizzaSize.Text = "Pizza Size";
            this.gbPizzaSize.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // rbLarge
            // 
            this.rbLarge.AutoSize = true;
            this.rbLarge.Location = new System.Drawing.Point(19, 78);
            this.rbLarge.Name = "rbLarge";
            this.rbLarge.Size = new System.Drawing.Size(119, 21);
            this.rbLarge.TabIndex = 2;
            this.rbLarge.TabStop = true;
            this.rbLarge.Tag = "200";
            this.rbLarge.Text = "Large (200 EGP)";
            this.rbLarge.UseVisualStyleBackColor = true;
            this.rbLarge.CheckedChanged += new System.EventHandler(this.rbLarge_CheckedChanged);
            // 
            // rbMedium
            // 
            this.rbMedium.AutoSize = true;
            this.rbMedium.Location = new System.Drawing.Point(19, 51);
            this.rbMedium.Name = "rbMedium";
            this.rbMedium.Size = new System.Drawing.Size(134, 21);
            this.rbMedium.TabIndex = 1;
            this.rbMedium.TabStop = true;
            this.rbMedium.Tag = "150";
            this.rbMedium.Text = "Medium (150 EGP)";
            this.rbMedium.UseVisualStyleBackColor = true;
            this.rbMedium.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // rbSmall
            // 
            this.rbSmall.AutoSize = true;
            this.rbSmall.Location = new System.Drawing.Point(19, 24);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(117, 21);
            this.rbSmall.TabIndex = 0;
            this.rbSmall.TabStop = true;
            this.rbSmall.Tag = "100";
            this.rbSmall.Text = "Small (100 EGP)";
            this.rbSmall.UseVisualStyleBackColor = true;
            this.rbSmall.CheckedChanged += new System.EventHandler(this.rbSmall_CheckedChanged);
            // 
            // lblCustomizeTitle
            // 
            this.lblCustomizeTitle.AutoSize = true;
            this.lblCustomizeTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomizeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.lblCustomizeTitle.Location = new System.Drawing.Point(20, 22);
            this.lblCustomizeTitle.Name = "lblCustomizeTitle";
            this.lblCustomizeTitle.Size = new System.Drawing.Size(222, 30);
            this.lblCustomizeTitle.TabIndex = 0;
            this.lblCustomizeTitle.Text = "Customize Your Pizza";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlSummary);
            this.pnlMain.Controls.Add(this.pnlCustomize);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 110);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.pnlMain.Size = new System.Drawing.Size(1179, 771);
            this.pnlMain.TabIndex = 1;
            // 
            // pnlSummary
            // 
            this.pnlSummary.BackColor = System.Drawing.Color.White;
            this.pnlSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSummary.Controls.Add(this.lblWhereToEatSummary);
            this.pnlSummary.Controls.Add(this.lblTotalNote);
            this.pnlSummary.Controls.Add(this.lblTotalPrice);
            this.pnlSummary.Controls.Add(this.label1);
            this.pnlSummary.Controls.Add(this.lblSummaryToppings);
            this.pnlSummary.Controls.Add(this.lblSummaryCrust);
            this.pnlSummary.Controls.Add(this.lblSummarySize);
            this.pnlSummary.Controls.Add(this.lblSummary);
            this.pnlSummary.Location = new System.Drawing.Point(600, 15);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Padding = new System.Windows.Forms.Padding(20);
            this.pnlSummary.Size = new System.Drawing.Size(456, 379);
            this.pnlSummary.TabIndex = 1;
            // 
            // lblWhereToEatSummary
            // 
            this.lblWhereToEatSummary.AutoSize = true;
            this.lblWhereToEatSummary.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWhereToEatSummary.Location = new System.Drawing.Point(23, 184);
            this.lblWhereToEatSummary.Name = "lblWhereToEatSummary";
            this.lblWhereToEatSummary.Size = new System.Drawing.Size(173, 20);
            this.lblWhereToEatSummary.TabIndex = 8;
            this.lblWhereToEatSummary.Text = "Where To Eat: Take Away";
            // 
            // lblTotalNote
            // 
            this.lblTotalNote.AutoSize = true;
            this.lblTotalNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(119)))), ((int)(((byte)(119)))));
            this.lblTotalNote.Location = new System.Drawing.Point(124, 334);
            this.lblTotalNote.Name = "lblTotalNote";
            this.lblTotalNote.Size = new System.Drawing.Size(199, 15);
            this.lblTotalNote.TabIndex = 7;
            this.lblTotalNote.Text = "Includes selected toppings and crust";
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblTotalPrice.Location = new System.Drawing.Point(138, 279);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(150, 32);
            this.lblTotalPrice.TabIndex = 6;
            this.lblTotalPrice.Text = "Total: 0 EGP";
            this.lblTotalPrice.Click += new System.EventHandler(this.lblTotalPrice_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(207)))), ((int)(((byte)(196)))));
            this.label1.Location = new System.Drawing.Point(98, 234);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(270, 2);
            this.label1.TabIndex = 5;
            // 
            // lblSummaryToppings
            // 
            this.lblSummaryToppings.AutoSize = true;
            this.lblSummaryToppings.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummaryToppings.Location = new System.Drawing.Point(24, 147);
            this.lblSummaryToppings.Name = "lblSummaryToppings";
            this.lblSummaryToppings.Size = new System.Drawing.Size(113, 20);
            this.lblSummaryToppings.TabIndex = 4;
            this.lblSummaryToppings.Text = "Toppings: None";
            // 
            // lblSummaryCrust
            // 
            this.lblSummaryCrust.AutoSize = true;
            this.lblSummaryCrust.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummaryCrust.Location = new System.Drawing.Point(23, 107);
            this.lblSummaryCrust.Name = "lblSummaryCrust";
            this.lblSummaryCrust.Size = new System.Drawing.Size(114, 20);
            this.lblSummaryCrust.TabIndex = 3;
            this.lblSummaryCrust.Text = "Crust: Thin Crust";
            this.lblSummaryCrust.Click += new System.EventHandler(this.lblSummaryCrust_Click);
            // 
            // lblSummarySize
            // 
            this.lblSummarySize.AutoSize = true;
            this.lblSummarySize.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummarySize.Location = new System.Drawing.Point(22, 69);
            this.lblSummarySize.Name = "lblSummarySize";
            this.lblSummarySize.Size = new System.Drawing.Size(136, 20);
            this.lblSummarySize.TabIndex = 2;
            this.lblSummarySize.Text = "Pizza Size: Medium";
            this.lblSummarySize.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.lblSummary.Location = new System.Drawing.Point(127, 20);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(196, 32);
            this.lblSummary.TabIndex = 1;
            this.lblSummary.Text = "Order Summary";
            this.lblSummary.Click += new System.EventHandler(this.lblSummary_Click);
            // 
            // frmPizzaOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.ClientSize = new System.Drawing.Size(1179, 881);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.panel1);
            this.MinimumSize = new System.Drawing.Size(700, 898);
            this.Name = "frmPizzaOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pizza House - Order System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlCustomize.ResumeLayout(false);
            this.pnlCustomize.PerformLayout();
            this.gbWhereToEat.ResumeLayout(false);
            this.gbWhereToEat.PerformLayout();
            this.gbCrust.ResumeLayout(false);
            this.gbCrust.PerformLayout();
            this.gbTopping.ResumeLayout(false);
            this.gbTopping.PerformLayout();
            this.gbPizzaSize.ResumeLayout(false);
            this.gbPizzaSize.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlCustomize;
        private System.Windows.Forms.GroupBox gbCrust;
        private System.Windows.Forms.RadioButton rbStuffedCrust;
        private System.Windows.Forms.RadioButton rbThickCrust;
        private System.Windows.Forms.RadioButton rbThinCrust;
        private System.Windows.Forms.GroupBox gbTopping;
        private System.Windows.Forms.CheckBox chkPepperoni;
        private System.Windows.Forms.CheckBox chkOlives;
        private System.Windows.Forms.CheckBox chkMushrooms;
        private System.Windows.Forms.CheckBox chkExtraCheese;
        private System.Windows.Forms.GroupBox gbPizzaSize;
        private System.Windows.Forms.RadioButton rbLarge;
        private System.Windows.Forms.RadioButton rbMedium;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.Label lblCustomizeTitle;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Button btnPlaceOrder;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblSummarySize;
        private System.Windows.Forms.Label lblSummaryToppings;
        private System.Windows.Forms.Label lblSummaryCrust;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalNote;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.GroupBox gbWhereToEat;
        private System.Windows.Forms.RadioButton rdTakeAway;
        private System.Windows.Forms.RadioButton rdEatIn;
        private System.Windows.Forms.Label lblWhereToEatSummary;
    }
}

