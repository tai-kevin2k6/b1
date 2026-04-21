using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace b1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void btnSubmit_click(object sender, EventArgs e) 
        {
            try
            {
                int soa = int.Parse(a.Text);
                int sob = int.Parse(b.Text);

                if (sob == 0)
                {
                    throw new Exception("Số chia phải khác 0");
                }

                loi.Text = "";
                tong.Text += $" {soa + sob}";
                hieu.Text += $" {soa - sob}";
                tich.Text += $" {soa * sob}";
                thuong.Text += $" {soa / sob}";
            }
            catch (FormatException)
            {
                loi.Text = "Nhập chưa đúng đúng định dạng số nguyên";
            }
            catch (Exception ex) {
                loi.Text = ex.Message;
            }
        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
