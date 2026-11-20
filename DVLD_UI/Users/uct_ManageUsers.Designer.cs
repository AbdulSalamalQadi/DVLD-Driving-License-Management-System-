namespace DVLD_UI
{
    partial class uct_ManageUsers
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.CmbFilterMode = new System.Windows.Forms.ComboBox();
            this.LbRowsCounts = new System.Windows.Forms.Label();
            this.lbFilter = new System.Windows.Forms.Label();
            this.lbRecordsCounts = new System.Windows.Forms.Label();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvUsersInfo = new Guna.UI2.WinForms.Guna2DataGridView();
            this.ImgBtnAddNewUser = new Guna.UI2.WinForms.Guna2ImageButton();
            this.txbFilter = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbManageUsers = new System.Windows.Forms.Label();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsersInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.guna2Panel1.BorderRadius = 10;
            this.guna2Panel1.Controls.Add(this.CmbFilterMode);
            this.guna2Panel1.Controls.Add(this.LbRowsCounts);
            this.guna2Panel1.Controls.Add(this.ImgBtnAddNewUser);
            this.guna2Panel1.Controls.Add(this.txbFilter);
            this.guna2Panel1.Controls.Add(this.lbFilter);
            this.guna2Panel1.Controls.Add(this.lbManageUsers);
            this.guna2Panel1.Controls.Add(this.lbRecordsCounts);
            this.guna2Panel1.Controls.Add(this.guna2Panel2);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Padding = new System.Windows.Forms.Padding(20);
            this.guna2Panel1.Size = new System.Drawing.Size(1600, 983);
            this.guna2Panel1.TabIndex = 1;
            // 
            // CmbFilterMode
            // 
            this.CmbFilterMode.FormattingEnabled = true;
            this.CmbFilterMode.Items.AddRange(new object[] {
            "Noun",
            "User ID",
            "User Name"});
            this.CmbFilterMode.Location = new System.Drawing.Point(163, 272);
            this.CmbFilterMode.Name = "CmbFilterMode";
            this.CmbFilterMode.Size = new System.Drawing.Size(217, 27);
            this.CmbFilterMode.TabIndex = 32;
            // 
            // LbRowsCounts
            // 
            this.LbRowsCounts.AutoSize = true;
            this.LbRowsCounts.BackColor = System.Drawing.Color.Transparent;
            this.LbRowsCounts.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.LbRowsCounts.ForeColor = System.Drawing.Color.Red;
            this.LbRowsCounts.Location = new System.Drawing.Point(179, 943);
            this.LbRowsCounts.Name = "LbRowsCounts";
            this.LbRowsCounts.Size = new System.Drawing.Size(27, 26);
            this.LbRowsCounts.TabIndex = 31;
            this.LbRowsCounts.Text = "0";
            // 
            // lbFilter
            // 
            this.lbFilter.AutoSize = true;
            this.lbFilter.BackColor = System.Drawing.Color.Transparent;
            this.lbFilter.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbFilter.ForeColor = System.Drawing.Color.Black;
            this.lbFilter.Location = new System.Drawing.Point(35, 270);
            this.lbFilter.Name = "lbFilter";
            this.lbFilter.Size = new System.Drawing.Size(105, 26);
            this.lbFilter.TabIndex = 27;
            this.lbFilter.Text = "Filter By";
            // 
            // lbRecordsCounts
            // 
            this.lbRecordsCounts.AutoSize = true;
            this.lbRecordsCounts.BackColor = System.Drawing.Color.Transparent;
            this.lbRecordsCounts.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbRecordsCounts.ForeColor = System.Drawing.Color.Red;
            this.lbRecordsCounts.Location = new System.Drawing.Point(23, 943);
            this.lbRecordsCounts.Name = "lbRecordsCounts";
            this.lbRecordsCounts.Size = new System.Drawing.Size(158, 26);
            this.lbRecordsCounts.TabIndex = 26;
            this.lbRecordsCounts.Text = "# Records  : ";
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BorderColor = System.Drawing.Color.Silver;
            this.guna2Panel2.BorderRadius = 30;
            this.guna2Panel2.BorderThickness = 1;
            this.guna2Panel2.Controls.Add(this.dgvUsersInfo);
            this.guna2Panel2.FillColor = System.Drawing.Color.White;
            this.guna2Panel2.Location = new System.Drawing.Point(20, 327);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Padding = new System.Windows.Forms.Padding(20);
            this.guna2Panel2.Size = new System.Drawing.Size(1567, 588);
            this.guna2Panel2.TabIndex = 0;
            // 
            // dgvUsersInfo
            // 
            this.dgvUsersInfo.AllowUserToAddRows = false;
            this.dgvUsersInfo.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvUsersInfo.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvUsersInfo.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvUsersInfo.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvUsersInfo.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            this.dgvUsersInfo.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvUsersInfo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvUsersInfo.ColumnHeadersHeight = 30;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.LightBlue;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvUsersInfo.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvUsersInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsersInfo.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvUsersInfo.Location = new System.Drawing.Point(20, 20);
            this.dgvUsersInfo.Name = "dgvUsersInfo";
            this.dgvUsersInfo.ReadOnly = true;
            this.dgvUsersInfo.RowHeadersVisible = false;
            this.dgvUsersInfo.RowHeadersWidth = 62;
            this.dgvUsersInfo.RowTemplate.Height = 29;
            this.dgvUsersInfo.Size = new System.Drawing.Size(1527, 548);
            this.dgvUsersInfo.TabIndex = 0;
            this.dgvUsersInfo.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvUsersInfo.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvUsersInfo.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Tahoma", 8F);
            this.dgvUsersInfo.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUsersInfo.ThemeStyle.HeaderStyle.Height = 30;
            this.dgvUsersInfo.ThemeStyle.ReadOnly = true;
            this.dgvUsersInfo.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvUsersInfo.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Tahoma", 8F);
            this.dgvUsersInfo.ThemeStyle.RowsStyle.Height = 29;
            this.dgvUsersInfo.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.LightBlue;
            // 
            // ImgBtnAddNewUser
            // 
            this.ImgBtnAddNewUser.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.ImgBtnAddNewUser.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.ImgBtnAddNewUser.Image = global::DVLD_UI.Properties.Resources.icons8_add_user_male_50;
            this.ImgBtnAddNewUser.ImageOffset = new System.Drawing.Point(0, 0);
            this.ImgBtnAddNewUser.ImageRotate = 0F;
            this.ImgBtnAddNewUser.ImageSize = new System.Drawing.Size(50, 50);
            this.ImgBtnAddNewUser.Location = new System.Drawing.Point(1471, 212);
            this.ImgBtnAddNewUser.Name = "ImgBtnAddNewUser";
            this.ImgBtnAddNewUser.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.ImgBtnAddNewUser.Size = new System.Drawing.Size(96, 94);
            this.ImgBtnAddNewUser.TabIndex = 30;
            // 
            // txbFilter
            // 
            this.txbFilter.AutoRoundedCorners = true;
            this.txbFilter.BorderColor = System.Drawing.Color.SteelBlue;
            this.txbFilter.BorderRadius = 14;
            this.txbFilter.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbFilter.DefaultText = "";
            this.txbFilter.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbFilter.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbFilter.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbFilter.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbFilter.FocusedState.BorderColor = System.Drawing.Color.Red;
            this.txbFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbFilter.ForeColor = System.Drawing.Color.Black;
            this.txbFilter.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txbFilter.IconRight = global::DVLD_UI.Properties.Resources.icons8_search_50;
            this.txbFilter.Location = new System.Drawing.Point(432, 276);
            this.txbFilter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txbFilter.Name = "txbFilter";
            this.txbFilter.PlaceholderText = "";
            this.txbFilter.SelectedText = "";
            this.txbFilter.Size = new System.Drawing.Size(255, 30);
            this.txbFilter.TabIndex = 29;
            this.txbFilter.Visible = false;
            // 
            // lbManageUsers
            // 
            this.lbManageUsers.AutoSize = true;
            this.lbManageUsers.BackColor = System.Drawing.Color.Transparent;
            this.lbManageUsers.Font = new System.Drawing.Font("MV Boli", 30F, System.Drawing.FontStyle.Bold);
            this.lbManageUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbManageUsers.Image = global::DVLD_UI.Properties.Resources.icons8_administrator_male_501;
            this.lbManageUsers.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbManageUsers.Location = new System.Drawing.Point(540, 53);
            this.lbManageUsers.Name = "lbManageUsers";
            this.lbManageUsers.Size = new System.Drawing.Size(422, 158);
            this.lbManageUsers.TabIndex = 7;
            this.lbManageUsers.Text = "\r\nManage Users";
            // 
            // uct_ManageUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.guna2Panel1);
            this.Name = "uct_ManageUsers";
            this.Size = new System.Drawing.Size(1600, 983);
            this.Load += new System.EventHandler(this.uct_ManageUsers_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.guna2Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsersInfo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.ComboBox CmbFilterMode;
        private System.Windows.Forms.Label LbRowsCounts;
        private Guna.UI2.WinForms.Guna2ImageButton ImgBtnAddNewUser;
        private Guna.UI2.WinForms.Guna2TextBox txbFilter;
        private System.Windows.Forms.Label lbFilter;
        private System.Windows.Forms.Label lbManageUsers;
        private System.Windows.Forms.Label lbRecordsCounts;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2DataGridView dgvUsersInfo;
    }
}
