using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PetSalonApp
{
    public partial class PetForm : Form
    {
        public PetForm()
        {
            InitializeComponent();
        }

        private void PetForm_Load(object sender, EventArgs e)
        {
            // 填充 Clients 資料表到 ComboBox
            this.clientsTableAdapter.Fill(this.petSalonDBDataSet.Clients);
            // 填充 Pets 資料表到 DataGridView
            this.petsTableAdapter.Fill(this.petSalonDBDataSet.Pets);
            // TODO: 這行程式碼會將資料載入 'petSalonDBDataSet.Clients' 資料表。您可以視需要進行移動或移除。
            this.clientsTableAdapter.Fill(this.petSalonDBDataSet.Clients);
            // TODO: 這行程式碼會將資料載入 'petSalonDBDataSet.Appointments' 資料表。您可以視需要進行移動或移除。
            this.petsTableAdapter.Fill(this.petSalonDBDataSet.Pets);

        }

        private void fKAppointmentsPetsBindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void Add_Click(object sender, EventArgs e)
        {
            int selectedClientId = (int)comboBox1.SelectedValue;

            // 新增一列新資料到 Pets 資料表
            this.petSalonDBDataSet.Pets.AddPetsRow(
                petSalonDBDataSet.Clients.FindByClientID(selectedClientId), // 這行會自動連結 ClientsRow
                textBoxPetName.Text,
                textBoxBreed.Text,
                DateTime.Parse(textBoxBirthDate.Text)
            );
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
                MessageBox.Show("請點擊『儲存』以確認刪除。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("請選擇要刪除的寵物。", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            this.petsTableAdapter.Update(this.petSalonDBDataSet.Pets);
            MessageBox.Show("寵物資料已成功儲存！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
