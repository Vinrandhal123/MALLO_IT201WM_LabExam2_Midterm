namespace MALLO_IT201WM_LabExam2_Midterm
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        Price_Item_Value price_item_value = new Price_Item_Value();
        Variables variables = new Variables();

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            Calculate();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddItem();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal A", "90.50");
            GetPriceItemValue();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal B", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal C", "88.50");
            GetPriceItemValue();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal D", "100.50");
            GetPriceItemValue();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal 1", "95.00");
            GetPriceItemValue();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal 2", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal 3", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal 4", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Combo A", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Budget A", "110.00");
            GetPriceItemValue();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Solo A", "190.50");
            GetPriceItemValue();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal A", "220.50");
            GetPriceItemValue();
        }
        private void GetPriceItemValue()
        {
            txtItemName.Text = (price_item_value.GetItemName());
            txtPrice.Text = (price_item_value.GetPrice());
        }


        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearAllTextboxes(this);
            variables.ClearVariables();
            lstItems.Items.Clear();
        }

        private void radSeniorCitizen_CheckedChanged(object sender, EventArgs e)
        {
            variables.discount_amt = 0.30;
            radWithDiscCard.Checked = false;
            radEmployeeDisc.Checked = false;
            radNoDiscount.Checked = false;
        }

        private void radWithDiscCard_CheckedChanged(object sender, EventArgs e)
        {
            variables.discount_amt = 0.10;
            radSeniorCitizen.Checked = false;
            radEmployeeDisc.Checked = false;
            radNoDiscount.Checked = false;
        }

        private void radEmployeeDisc_CheckedChanged(object sender, EventArgs e)
        {
            variables.discount_amt = 0.15;
            radSeniorCitizen.Checked = false;
            radWithDiscCard.Checked = false;
            radNoDiscount.Checked = false;
        }

        private void radNoDiscount_CheckedChanged(object sender, EventArgs e)
        {
            variables.discount_amt = 0;
            radSeniorCitizen.Checked = false;
            radEmployeeDisc.Checked = false;
            radWithDiscCard.Checked = false;
        }

        private void Calculate()
        {
            try
            {
                variables.amount_paid = Convert.ToDouble(txtCashGiven.Text);
                variables.discounted_amt = variables.total_price * variables.discount_amt;
                variables.total_bill = variables.total_price - variables.discounted_amt;
                if (variables.amount_paid >= variables.total_bill)
                {
                    variables.change = variables.amount_paid - variables.total_bill;
                    txtChange.Text = variables.change.ToString("C");
                    txtTotalBills.Text = variables.total_bill.ToString("C");
                    txtDiscountAmount.Text = variables.discounted_amt.ToString("C");
                }
                else
                {
                    MessageBox.Show("Insufficient Funds.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An unexpected error occurred: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        void ClearAllTextboxes(Control container)
        {
            foreach (Control c in container.Controls)
            {
                if (c is TextBox textBox)
                {
                    textBox.Clear();
                }
                if (c.HasChildren)
                {
                    ClearAllTextboxes(c);
                }
            }
        }

        private void AddItem()
        {
            try
            {
                var item_name = txtItemName.Text.Trim();
                var price = Convert.ToDouble(txtPrice.Text);
                var qty = Convert.ToDouble(txtQuantity.Text);
                var total = price * qty;

                variables.total_price += total;
                string entry = string.Format("{0} {1} - ₱ {2}", qty, item_name, total);

                lstItems.Items.Insert(0, entry);
                txtItemName.Clear();
                txtPrice.Clear();
                txtQuantity.Clear();
                txtTotalPrice.Text = variables.total_price.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "An unexpected error occurred: " + ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        private void lstItems_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
