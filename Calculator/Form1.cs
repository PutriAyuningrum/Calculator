using System;
using System.Globalization;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        decimal bil1;
        decimal bil2;
        int opr;
        bool opr_selesai = false;


        private readonly CultureInfo indoCulture = new CultureInfo("id-ID");

        public Form1()
        {
            InitializeComponent();
            txtDisplay.Text = "0";
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Trim() != "")
            {

                bil1 = Convert.ToDecimal(txtDisplay.Text, indoCulture);
            }
            txtDisplay2.Text = "x";
            txtDisplay.Text = "0";
            opr = 1;
            opr_selesai = true;
        }


        private void btn1_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || opr_selesai)
            {
                txtDisplay.Text = "1";
                opr_selesai = false;
            }
            else
            {
                txtDisplay.Text += "1";
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || opr_selesai)
            {
                txtDisplay.Text = "2";
                opr_selesai = false;
            }
            else
            {
                txtDisplay.Text += "2";
            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || opr_selesai)
            {
                txtDisplay.Text = "3";
                opr_selesai = false;
            }
            else
            {
                txtDisplay.Text += "3";
            }
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || opr_selesai)
            {
                txtDisplay.Text = "4";
                opr_selesai = false;
            }
            else
            {
                txtDisplay.Text += "4";
            }
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || opr_selesai)
            {
                txtDisplay.Text = "5";
                opr_selesai = false;
            }
            else
            {
                txtDisplay.Text += "5";
            }
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || opr_selesai)
            {
                txtDisplay.Text = "6";
                opr_selesai = false;
            }
            else
            {
                txtDisplay.Text += "6";
            }
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || opr_selesai)
            {
                txtDisplay.Text = "7";
                opr_selesai = false;
            }
            else
            {
                txtDisplay.Text += "7";
            }
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || opr_selesai)
            {
                txtDisplay.Text = "8";
                opr_selesai = false;
            }
            else
            {
                txtDisplay.Text += "8";
            }
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || opr_selesai)
            {
                txtDisplay.Text = "9";
                opr_selesai = false;
            }
            else
            {
                txtDisplay.Text += "9";
            }
        }


        private void btn0_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || opr_selesai)
            {
                txtDisplay.Text = "0";
            }
            else
            {
                txtDisplay.Text += "0";
            }
            opr_selesai = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            bil1 = 0;
            bil2 = 0;
            opr = 0;
            txtDisplay2.Text = " ";
            opr_selesai = false;
        }


        private void btnBagi_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Trim() != "")
            {
                bil1 = Convert.ToDecimal(txtDisplay.Text, indoCulture);
            }
            txtDisplay2.Text = "/";
            txtDisplay.Text = "0";
            opr = 2;
            opr_selesai = true;
        }

        private void btnKurang_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Trim() != "")
            {
                bil1 = Convert.ToDecimal(txtDisplay.Text, indoCulture);
            }
            txtDisplay2.Text = "-";
            txtDisplay.Text = "0";
            opr = 3;
            opr_selesai = true;
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Trim() != "")
            {
                bil1 = Convert.ToDecimal(txtDisplay.Text, indoCulture);
            }
            txtDisplay2.Text = "+";
            txtDisplay.Text = "0";
            opr = 4;
         }

        private void btnHasil_Click(object sender, EventArgs e)
        {
            if (opr != 0 && !opr_selesai)
            {
                bil2 = Convert.ToDecimal(txtDisplay.Text, indoCulture);
            }
            else if (opr == 0)
            {
                return;
            }


            string resultString = "";
            decimal result = 0;

            switch (opr)
            {
                case 1:
                    result = bil1 * bil2;
                    break;
                case 2:
                    if (bil2 != 0)
                    {
                        result = bil1 / bil2;
                    }
                    else
                    {
                        txtDisplay.Text = "Error: Dibagi Nol";
                        opr_selesai = true;
                        txtDisplay2.Text = ""; 
                        return; 
                    }
                    break;
                case 3:
                    result = bil1 - bil2;
                    break;
                case 4:
                    result = bil1 + bil2;
                    break;
            }

            resultString = result.ToString(indoCulture);

            txtDisplay.Text = resultString;

            opr_selesai = true;
            txtDisplay2.Text = "="; 

            if (decimal.TryParse(txtDisplay.Text, NumberStyles.Number, indoCulture, out decimal newBil1))
            {
                bil1 = newBil1;
            }
            else
            {
                bil1 = 0;
            }
            opr = 0;
        }


        private void btnKoma_Click(object sender, EventArgs e)
        {
            if (!txtDisplay.Text.Contains(","))
            {
                txtDisplay.Text += ",";


            }

        }


        private void btnTitik_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text != "0")
            {
                if (decimal.TryParse(txtDisplay.Text, NumberStyles.Number, indoCulture, out decimal currentValue))
                {
                    decimal result = currentValue / 100;
                    txtDisplay.Text = result.ToString(indoCulture);
                }
            }
        }

        private void btn00_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || opr_selesai)
            {
                txtDisplay.Text = "00";
            }
            else
            {
                txtDisplay.Text += "00";
            }
            opr_selesai = false;
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
        }
    }
}