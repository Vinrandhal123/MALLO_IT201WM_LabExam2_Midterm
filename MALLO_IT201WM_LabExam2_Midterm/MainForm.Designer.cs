namespace MALLO_IT201WM_LabExam2_Midterm
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            pictureBox1 = new PictureBox();
            grpInput = new GroupBox();
            txtTotalPrice = new TextBox();
            label5 = new Label();
            label1 = new Label();
            radNoDiscount = new RadioButton();
            radEmployeeDisc = new RadioButton();
            radWithDiscCard = new RadioButton();
            radSeniorCitizen = new RadioButton();
            btnNew = new Button();
            txtItemName = new TextBox();
            btnAdd = new Button();
            label10 = new Label();
            btnCalculate = new Button();
            txtChange = new TextBox();
            label7 = new Label();
            txtCashGiven = new TextBox();
            label6 = new Label();
            txtTotalBills = new TextBox();
            label4 = new Label();
            txtDiscountAmount = new TextBox();
            label3 = new Label();
            txtQuantity = new TextBox();
            lblQuantity = new Label();
            txtPrice = new TextBox();
            lblPrice = new Label();
            label2 = new Label();
            lstItems = new ListBox();
            lblHeader = new Label();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox7 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox9 = new PictureBox();
            pictureBox10 = new PictureBox();
            pictureBox11 = new PictureBox();
            pictureBox12 = new PictureBox();
            label8 = new Label();
            label9 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            label17 = new Label();
            label18 = new Label();
            label19 = new Label();
            label20 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.None;
            pictureBox1.Cursor = Cursors.Hand;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(8, 63);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(143, 137);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // grpInput
            // 
            grpInput.Controls.Add(txtTotalPrice);
            grpInput.Controls.Add(label5);
            grpInput.Controls.Add(label1);
            grpInput.Controls.Add(radNoDiscount);
            grpInput.Controls.Add(radEmployeeDisc);
            grpInput.Controls.Add(radWithDiscCard);
            grpInput.Controls.Add(radSeniorCitizen);
            grpInput.Controls.Add(btnNew);
            grpInput.Controls.Add(txtItemName);
            grpInput.Controls.Add(btnAdd);
            grpInput.Controls.Add(label10);
            grpInput.Controls.Add(btnCalculate);
            grpInput.Controls.Add(txtChange);
            grpInput.Controls.Add(label7);
            grpInput.Controls.Add(txtCashGiven);
            grpInput.Controls.Add(label6);
            grpInput.Controls.Add(txtTotalBills);
            grpInput.Controls.Add(label4);
            grpInput.Controls.Add(txtDiscountAmount);
            grpInput.Controls.Add(label3);
            grpInput.Controls.Add(txtQuantity);
            grpInput.Controls.Add(lblQuantity);
            grpInput.Controls.Add(txtPrice);
            grpInput.Controls.Add(lblPrice);
            grpInput.Controls.Add(label2);
            grpInput.Controls.Add(lstItems);
            grpInput.Location = new Point(604, 57);
            grpInput.Name = "grpInput";
            grpInput.Size = new Size(522, 525);
            grpInput.TabIndex = 3;
            grpInput.TabStop = false;
            // 
            // txtTotalPrice
            // 
            txtTotalPrice.Location = new Point(84, 138);
            txtTotalPrice.Name = "txtTotalPrice";
            txtTotalPrice.ReadOnly = true;
            txtTotalPrice.Size = new Size(175, 23);
            txtTotalPrice.TabIndex = 39;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(9, 141);
            label5.Name = "label5";
            label5.Size = new Size(36, 15);
            label5.TabIndex = 38;
            label5.Text = "Total:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(9, 179);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 37;
            label1.Text = "Summary:";
            // 
            // radNoDiscount
            // 
            radNoDiscount.AutoSize = true;
            radNoDiscount.Location = new Point(277, 153);
            radNoDiscount.Name = "radNoDiscount";
            radNoDiscount.Size = new Size(91, 19);
            radNoDiscount.TabIndex = 36;
            radNoDiscount.TabStop = true;
            radNoDiscount.Text = "No Discount";
            radNoDiscount.UseVisualStyleBackColor = true;
            radNoDiscount.CheckedChanged += radNoDiscount_CheckedChanged;
            // 
            // radEmployeeDisc
            // 
            radEmployeeDisc.AutoSize = true;
            radEmployeeDisc.Location = new Point(277, 128);
            radEmployeeDisc.Name = "radEmployeeDisc";
            radEmployeeDisc.Size = new Size(105, 19);
            radEmployeeDisc.TabIndex = 35;
            radEmployeeDisc.TabStop = true;
            radEmployeeDisc.Text = "Employee Disc.";
            radEmployeeDisc.UseVisualStyleBackColor = true;
            radEmployeeDisc.CheckedChanged += radEmployeeDisc_CheckedChanged;
            // 
            // radWithDiscCard
            // 
            radWithDiscCard.AutoSize = true;
            radWithDiscCard.Location = new Point(277, 104);
            radWithDiscCard.Name = "radWithDiscCard";
            radWithDiscCard.Size = new Size(106, 19);
            radWithDiscCard.TabIndex = 34;
            radWithDiscCard.TabStop = true;
            radWithDiscCard.Text = "With Disc. Card";
            radWithDiscCard.UseVisualStyleBackColor = true;
            radWithDiscCard.CheckedChanged += radWithDiscCard_CheckedChanged;
            // 
            // radSeniorCitizen
            // 
            radSeniorCitizen.AutoSize = true;
            radSeniorCitizen.Location = new Point(277, 79);
            radSeniorCitizen.Name = "radSeniorCitizen";
            radSeniorCitizen.Size = new Size(97, 19);
            radSeniorCitizen.TabIndex = 33;
            radSeniorCitizen.TabStop = true;
            radSeniorCitizen.Text = "Senior Citizen";
            radSeniorCitizen.UseVisualStyleBackColor = true;
            radSeniorCitizen.CheckedChanged += radSeniorCitizen_CheckedChanged;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(390, 123);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(126, 33);
            btnNew.TabIndex = 29;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // txtItemName
            // 
            txtItemName.Location = new Point(84, 51);
            txtItemName.Name = "txtItemName";
            txtItemName.ReadOnly = true;
            txtItemName.Size = new Size(300, 23);
            txtItemName.TabIndex = 32;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(390, 45);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(126, 33);
            btnAdd.TabIndex = 28;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(9, 54);
            label10.Name = "label10";
            label10.Size = new Size(42, 15);
            label10.TabIndex = 31;
            label10.Text = "Name:";
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(390, 84);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(126, 33);
            btnCalculate.TabIndex = 27;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // txtChange
            // 
            txtChange.Location = new Point(84, 303);
            txtChange.Name = "txtChange";
            txtChange.ReadOnly = true;
            txtChange.Size = new Size(175, 23);
            txtChange.TabIndex = 18;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(9, 306);
            label7.Name = "label7";
            label7.Size = new Size(51, 15);
            label7.TabIndex = 17;
            label7.Text = "Change:";
            // 
            // txtCashGiven
            // 
            txtCashGiven.Location = new Point(92, 216);
            txtCashGiven.Name = "txtCashGiven";
            txtCashGiven.Size = new Size(175, 23);
            txtCashGiven.TabIndex = 16;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(9, 219);
            label6.Name = "label6";
            label6.Size = new Size(77, 15);
            label6.TabIndex = 15;
            label6.Text = "Cash Given *:";
            // 
            // txtTotalBills
            // 
            txtTotalBills.Location = new Point(84, 274);
            txtTotalBills.Name = "txtTotalBills";
            txtTotalBills.ReadOnly = true;
            txtTotalBills.Size = new Size(175, 23);
            txtTotalBills.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(9, 277);
            label4.Name = "label4";
            label4.Size = new Size(60, 15);
            label4.TabIndex = 11;
            label4.Text = "Total Bills:";
            // 
            // txtDiscountAmount
            // 
            txtDiscountAmount.Location = new Point(84, 245);
            txtDiscountAmount.Name = "txtDiscountAmount";
            txtDiscountAmount.ReadOnly = true;
            txtDiscountAmount.Size = new Size(175, 23);
            txtDiscountAmount.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 248);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 9;
            label3.Text = "Discount:";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(84, 80);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(175, 23);
            txtQuantity.TabIndex = 8;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(9, 83);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(64, 15);
            lblQuantity.TabIndex = 7;
            lblQuantity.Text = "Quantity *:";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(84, 109);
            txtPrice.Name = "txtPrice";
            txtPrice.ReadOnly = true;
            txtPrice.Size = new Size(175, 23);
            txtPrice.TabIndex = 6;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(9, 112);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(36, 15);
            lblPrice.TabIndex = 5;
            lblPrice.Text = "Price:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 19);
            label2.Name = "label2";
            label2.Size = new Size(78, 15);
            label2.TabIndex = 4;
            label2.Text = "Order Details:";
            // 
            // lstItems
            // 
            lstItems.FormattingEnabled = true;
            lstItems.Location = new Point(6, 350);
            lstItems.Name = "lstItems";
            lstItems.Size = new Size(510, 169);
            lstItems.TabIndex = 1;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeader.Location = new Point(306, 9);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(561, 45);
            lblHeader.TabIndex = 4;
            lblHeader.Text = "Kenlibee Food Ordering Application";
            // 
            // pictureBox2
            // 
            pictureBox2.Cursor = Cursors.Hand;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(157, 63);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(143, 137);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Cursor = Cursors.Hand;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(455, 63);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(143, 137);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 9;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Cursor = Cursors.Hand;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(306, 63);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(143, 137);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 7;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.Cursor = Cursors.Hand;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(455, 237);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(143, 137);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 17;
            pictureBox5.TabStop = false;
            pictureBox5.Click += pictureBox5_Click;
            // 
            // pictureBox6
            // 
            pictureBox6.Cursor = Cursors.Hand;
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(306, 237);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(143, 137);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 15;
            pictureBox6.TabStop = false;
            pictureBox6.Click += pictureBox6_Click;
            // 
            // pictureBox7
            // 
            pictureBox7.Cursor = Cursors.Hand;
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(157, 237);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(143, 137);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 13;
            pictureBox7.TabStop = false;
            pictureBox7.Click += pictureBox7_Click;
            // 
            // pictureBox8
            // 
            pictureBox8.Cursor = Cursors.Hand;
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(8, 237);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(143, 137);
            pictureBox8.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox8.TabIndex = 11;
            pictureBox8.TabStop = false;
            pictureBox8.Click += pictureBox8_Click;
            // 
            // pictureBox9
            // 
            pictureBox9.Cursor = Cursors.Hand;
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(455, 405);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(143, 137);
            pictureBox9.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox9.TabIndex = 25;
            pictureBox9.TabStop = false;
            pictureBox9.Click += pictureBox9_Click;
            // 
            // pictureBox10
            // 
            pictureBox10.Cursor = Cursors.Hand;
            pictureBox10.Image = (Image)resources.GetObject("pictureBox10.Image");
            pictureBox10.Location = new Point(306, 405);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(143, 137);
            pictureBox10.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox10.TabIndex = 23;
            pictureBox10.TabStop = false;
            pictureBox10.Click += pictureBox10_Click;
            // 
            // pictureBox11
            // 
            pictureBox11.Cursor = Cursors.Hand;
            pictureBox11.Image = (Image)resources.GetObject("pictureBox11.Image");
            pictureBox11.Location = new Point(157, 405);
            pictureBox11.Name = "pictureBox11";
            pictureBox11.Size = new Size(143, 137);
            pictureBox11.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox11.TabIndex = 21;
            pictureBox11.TabStop = false;
            pictureBox11.Click += pictureBox11_Click;
            // 
            // pictureBox12
            // 
            pictureBox12.Cursor = Cursors.Hand;
            pictureBox12.Image = (Image)resources.GetObject("pictureBox12.Image");
            pictureBox12.Location = new Point(8, 405);
            pictureBox12.Name = "pictureBox12";
            pictureBox12.Size = new Size(143, 137);
            pictureBox12.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox12.TabIndex = 19;
            pictureBox12.TabStop = false;
            pictureBox12.Click += pictureBox12_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(8, 203);
            label8.Name = "label8";
            label8.Size = new Size(44, 15);
            label8.TabIndex = 26;
            label8.Text = "Meal A";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(157, 203);
            label9.Name = "label9";
            label9.Size = new Size(43, 15);
            label9.TabIndex = 27;
            label9.Text = "Meal B";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(306, 203);
            label11.Name = "label11";
            label11.Size = new Size(44, 15);
            label11.TabIndex = 28;
            label11.Text = "Meal C";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(455, 203);
            label12.Name = "label12";
            label12.Size = new Size(44, 15);
            label12.TabIndex = 29;
            label12.Text = "Meal D";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(455, 377);
            label13.Name = "label13";
            label13.Size = new Size(42, 15);
            label13.TabIndex = 33;
            label13.Text = "Meal 4";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(306, 377);
            label14.Name = "label14";
            label14.Size = new Size(42, 15);
            label14.TabIndex = 32;
            label14.Text = "Meal 3";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(157, 377);
            label15.Name = "label15";
            label15.Size = new Size(42, 15);
            label15.TabIndex = 31;
            label15.Text = "Meal 2";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(8, 377);
            label16.Name = "label16";
            label16.Size = new Size(42, 15);
            label16.TabIndex = 30;
            label16.Text = "Meal 1";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(455, 545);
            label17.Name = "label17";
            label17.Size = new Size(85, 15);
            label17.TabIndex = 37;
            label17.Text = "Meal Double A";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(306, 545);
            label18.Name = "label18";
            label18.Size = new Size(70, 15);
            label18.TabIndex = 36;
            label18.Text = "Meal Solo A";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(157, 545);
            label19.Name = "label19";
            label19.Size = new Size(85, 15);
            label19.TabIndex = 35;
            label19.Text = "Meal Budget A";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(8, 545);
            label20.Name = "label20";
            label20.Size = new Size(87, 15);
            label20.TabIndex = 34;
            label20.Text = "Meal Combo A";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1136, 592);
            Controls.Add(label17);
            Controls.Add(label18);
            Controls.Add(label19);
            Controls.Add(label20);
            Controls.Add(label13);
            Controls.Add(label14);
            Controls.Add(label15);
            Controls.Add(label16);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(pictureBox9);
            Controls.Add(pictureBox10);
            Controls.Add(pictureBox11);
            Controls.Add(pictureBox12);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox7);
            Controls.Add(pictureBox8);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox2);
            Controls.Add(lblHeader);
            Controls.Add(grpInput);
            Controls.Add(pictureBox1);
            Name = "MainForm";
            Text = "Kenlibee Store";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private GroupBox grpInput;
        private Label lblHeader;
        private ListBox lstItems;
        private Label lblPrice;
        private TextBox txtQuantity;
        private Label lblQuantity;
        private TextBox txtPrice;
        private TextBox txtChange;
        private Label label7;
        private TextBox txtCashGiven;
        private Label label6;
        private TextBox txtTotalBills;
        private Label label4;
        private TextBox txtDiscountAmount;
        private Label label3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private PictureBox pictureBox8;
        private PictureBox pictureBox9;
        private PictureBox pictureBox10;
        private PictureBox pictureBox11;
        private PictureBox pictureBox12;
        private TextBox txtItemName;
        private Label label10;
        private Button btnCalculate;
        private Label label2;
        private Button btnAdd;
        private Button btnNew;
        private RadioButton radSeniorCitizen;
        private RadioButton radNoDiscount;
        private RadioButton radEmployeeDisc;
        private RadioButton radWithDiscCard;
        private Label label1;
        private TextBox txtTotalPrice;
        private Label label5;
        private Label label8;
        private Label label9;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label18;
        private Label label19;
        private Label label20;
    }
}
