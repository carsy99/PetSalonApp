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
    public partial class AppointmentForm : Form
    {
        public AppointmentForm()
        {
            InitializeComponent();
        }

        private void AppointmentForm_Load(object sender, EventArgs e)
        {
            // TODO: 這行程式碼會將資料載入 'petSalonDBDataSet.Pets' 資料表。您可以視需要進行移動或移除。
            this.petsTableAdapter.Fill(this.petSalonDBDataSet.Pets);
            // TODO: 這行程式碼會將資料載入 'petSalonDBDataSet.Appointments' 資料表。您可以視需要進行移動或移除。
            this.appointmentsTableAdapter.Fill(this.petSalonDBDataSet.Appointments);

        }

        private void Add_Click(object sender, EventArgs e)
        {
            // 取得 ComboBox 所選寵物的 PetID
            int selectedPetId = (int)comboBox1.SelectedValue;

            // 新增一列新資料到 Appointments 資料表
            this.petSalonDBDataSet.Appointments.AddAppointmentsRow(
                petSalonDBDataSet.Pets.FindByPetID(selectedPetId), // 這行會自動連結 PetsRow
                textBox1.Text,
                dateTimePicker1.Value,
                "" // 如果有備註欄位，可以自行添加
            );
        }

        private void Save_Click(object sender, EventArgs e)
        {
            this.appointmentsTableAdapter.Update(this.petSalonDBDataSet.Appointments);
            MessageBox.Show("預約資料已成功儲存！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("請選擇要刪除的預約紀錄。", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
