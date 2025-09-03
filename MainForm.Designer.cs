namespace PetSalonApp
{
    partial class MainForm
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.ClientPage = new System.Windows.Forms.Button();
            this.PetPage = new System.Windows.Forms.Button();
            this.AppointmentPage = new System.Windows.Forms.Button();
            this.TEXT = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // ClientPage
            // 
            this.ClientPage.Location = new System.Drawing.Point(35, 248);
            this.ClientPage.Name = "ClientPage";
            this.ClientPage.Size = new System.Drawing.Size(145, 54);
            this.ClientPage.TabIndex = 0;
            this.ClientPage.Text = "客戶資料";
            this.ClientPage.UseVisualStyleBackColor = true;
            this.ClientPage.Click += new System.EventHandler(this.ClientPage_Click);
            // 
            // PetPage
            // 
            this.PetPage.Location = new System.Drawing.Point(38, 327);
            this.PetPage.Name = "PetPage";
            this.PetPage.Size = new System.Drawing.Size(142, 55);
            this.PetPage.TabIndex = 1;
            this.PetPage.Text = "寵物資料";
            this.PetPage.UseVisualStyleBackColor = true;
            this.PetPage.Click += new System.EventHandler(this.PetPage_Click);
            // 
            // AppointmentPage
            // 
            this.AppointmentPage.Location = new System.Drawing.Point(38, 108);
            this.AppointmentPage.Name = "AppointmentPage";
            this.AppointmentPage.Size = new System.Drawing.Size(142, 55);
            this.AppointmentPage.TabIndex = 2;
            this.AppointmentPage.Text = "預約資料";
            this.AppointmentPage.UseVisualStyleBackColor = true;
            this.AppointmentPage.Click += new System.EventHandler(this.AppointmentPage_Click);
            // 
            // TEXT
            // 
            this.TEXT.AutoSize = true;
            this.TEXT.Font = new System.Drawing.Font("標楷體", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.TEXT.Location = new System.Drawing.Point(33, 32);
            this.TEXT.Name = "TEXT";
            this.TEXT.Size = new System.Drawing.Size(302, 28);
            this.TEXT.TabIndex = 3;
            this.TEXT.Text = "寵物美容預約管理系統";
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(662, 431);
            this.Controls.Add(this.TEXT);
            this.Controls.Add(this.AppointmentPage);
            this.Controls.Add(this.PetPage);
            this.Controls.Add(this.ClientPage);
            this.Name = "MainForm";
            this.Text = "Main";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label ClientName;
        private System.Windows.Forms.Label Phone;
        private System.Windows.Forms.Label Email;
        private System.Windows.Forms.TextBox textBoxClientName;
        private System.Windows.Forms.TextBox textBoxPhone;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.Button Add;
        private System.Windows.Forms.Button Fix;
        private System.Windows.Forms.Button Delete;
        private System.Windows.Forms.Button Save;
        private System.Windows.Forms.BindingSource petSalonDBDataSetBindingSource;
        private PetSalonDBDataSet petSalonDBDataSet;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.BindingSource clientsBindingSource;
        private PetSalonDBDataSetTableAdapters.ClientsTableAdapter clientsTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn clientIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn clientNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn phoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn notesDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource clientsBindingSource1;
        private System.Windows.Forms.Label Note;
        private System.Windows.Forms.TextBox textBoxNotes;
        private System.Windows.Forms.Button ClientPage;
        private System.Windows.Forms.Button PetPage;
        private System.Windows.Forms.Button AppointmentPage;
        private System.Windows.Forms.Label TEXT;
    }
}

