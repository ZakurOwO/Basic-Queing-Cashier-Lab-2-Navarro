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
        Form3 form3 = new Form3();
        public Form2()
        {

            InitializeComponent();
            form3.Show();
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
            Timer timer = new Timer();
            timer.Interval = (1 * 1000);
            timer.Tick += new EventHandler(timer1_Tick);
            timer.Start(); ;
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
            
                String serveredNumber = CashierClass.CashierQueue.Peek();

                form3.label1.Text = serveredNumber;




                DisplayCashierQueue(CashierClass.CashierQueue);
                CashierClass.CashierQueue.Dequeue();


            


          
        }

        private void listCashierQueue_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

