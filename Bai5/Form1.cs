using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai5
{
    public partial class Form1 : Form
    {
        private Color clActive = Color.FromArgb(192, 255, 192);
        private Color clInActive = Color.FromArgb(255, 128, 128);
        private DateTime[] startTimes = new DateTime[21];
        public Form1()
        {
            InitializeComponent();  
        }
        private void button_click (object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string text = btn.Text;
            string s = text.Substring(4);
            int cnt = Convert.ToInt32(s);

            if (btn.BackColor == clActive)
            {
                btn.BackColor = clInActive;
                startTimes[cnt] = DateTime.Now;
                MessageBox.Show($"Bắt đầu tính giờ cho máy {cnt}");
            }
            else
            {
                btn.BackColor = clActive;
                DateTime endTime = DateTime.Now;
                TimeSpan useTimes = endTime - startTimes[cnt];
                double totalHours = Math.Ceiling(useTimes.TotalHours);
                double amount = totalHours * 5000;

                MessageBox.Show($"Máy {cnt} đã dùng {totalHours} giờ. Tổng tiền: {amount}đ");
            }
        }
    }
}
