using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Basic_Queing_Cashier_Lab_2_Navarro
{
    public partial class Form1 : Form
    {

        private CashierClass cashierClass = new CashierClass();

        private CashierClass cashier;
        public Form1()
        {
            InitializeComponent();
            cashierClass = new CashierClass();
            Form2 form2 = new Form2();
            form2.Show();


        }



        public class CashierClass
        {


            private int x;
            public static string getNumberInQueue = "";
            public static Queue<string> CashierQueue;


            public CashierClass()
            {
                x = 10000;
                CashierQueue = new Queue<string>();
            }
            public string CashierGeneratedNumber(string CashierNumber)
            {
                x++;
                CashierNumber = CashierNumber + x.ToString();
                return CashierNumber;




            }






            private void Form1_Load(object sender, EventArgs e)
            {

            }
        }

        private void btnCashier_Click(object sender, EventArgs e)
        {

            lblQueue.Text = cashierClass.CashierGeneratedNumber("P - ");
            CashierClass.getNumberInQueue = lblQueue.Text;
            CashierClass.CashierQueue.Enqueue(CashierClass.getNumberInQueue);



        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

    }










