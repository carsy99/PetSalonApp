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
    public partial class ClientForm : Form
    {

        public ClientForm()
        {
            InitializeComponent();

        }

        private void MainFrom_Load(object sender, EventArgs e)
        {
            // TODO: 這行程式碼會將資料載入 'petSalonDBDataSet.Clients' 資料表。您可以視需要進行移動或移除。
            this.clientsTableAdapter.Fill(this.petSalonDBDataSet.Clients);
            // 確保資料表適配器正確填充資料
            this.clientsTableAdapter.Fill(this.petSalonDBDataSet.Clients);
        }

        private void Add_Click(object sender, EventArgs e)
        {

        }

        private void Save_Click(object sender, EventArgs e)
        {
            // 確保資料表適配器正確更新資料
            this.clientsTableAdapter.Update(this.petSalonDBDataSet.Clients);
            MessageBox.Show("資料已成功儲存！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Delete_Click(object sender, EventArgs e)
        {

        }

        private void ClientForm_Load(object sender, EventArgs e)
        {
            // TODO: 這行程式碼會將資料載入 'petSalonDBDataSet.Clients' 資料表。您可以視需要進行移動或移除。
            this.clientsTableAdapter.Fill(this.petSalonDBDataSet.Clients);

        }
    }
}
