using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PetSalonApp
{
    public partial class MainForm : Form
    {
        // 新增建構函式
        public MainForm()
        {
            InitializeComponent(); // 確保這行存在，它負責初始化所有介面元件
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // 載入事件，目前可以留白
        }

        private void ClientPage_Click(object sender, EventArgs e)
        {
            ClientForm clientForm = new ClientForm();
            clientForm.Show();
        }

        private void PetPage_Click(object sender, EventArgs e)
        {
            PetForm petForm = new PetForm();
            petForm.Show();
        }

        private void AppointmentPage_Click(object sender, EventArgs e)
        {
            AppointmentForm appointmentForm = new AppointmentForm();
            appointmentForm.Show();
        }
    }
}
