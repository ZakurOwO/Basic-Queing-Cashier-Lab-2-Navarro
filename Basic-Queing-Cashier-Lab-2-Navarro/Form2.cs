using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Basic_Queing_Cashier_Lab_2_Navarro.Form1;



namespace Basic_Queing_Cashier_Lab_2_Navarro
{
    public partial class Form2 : Form
    {
        public Form2()
        {

            InitializeComponent();
        }


        public void DisplayCashierQueue(IEnumerable CashierList)
        {
            listCashierQueue.Items.Clear();
            foreach (Object obj in CashierList)
            {
                listCashierQueue.Items.Add(obj.ToString());
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DisplayCashierQueue(CashierClass.CashierQueue);
        }


        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {

            DisplayCashierQueue(CashierClass.CashierQueue);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (CashierClass.CashierQueue.Count > 0)
            {
                String serveredNumber = CashierClass.CashierQueue.Dequeue();




                DisplayCashierQueue(CashierClass.CashierQueue);
                listCashierQueue.Items.Insert(0, serveredNumber);
                CashierClass.CashierQueue.Dequeue();


            }
            else { 
            
            MessageBox.Show("No more student in queue");
            }


          
        }

        private void listCashierQueue_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

