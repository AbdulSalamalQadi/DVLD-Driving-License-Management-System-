namespace DVLD_UI
{
    partial class uct_ManageAppliactionType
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
            this.pnl_Container = new Guna.UI2.WinForms.Guna2Panel();
            this.pnl_dgv = new Guna.UI2.WinForms.Guna2Panel();
            this.butClose = new Guna.UI2.WinForms.Guna2GradientButton();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvApplicationtype = new Guna.UI2.WinForms.Guna2DataGridView();
            this.ctxmstMangePApplicationType = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.LbRowsCounts = new System.Windows.Forms.Label();
            this.lbRecordsCounts = new System.Windows.Forms.Label();
            this.imTitile = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbApplictionType = new System.Windows.Forms.Label();
            this.pnl_Container.SuspendLayout();
            this.pnl_dgv.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplicationtype)).BeginInit();
            this.ctxmstMangePApplicationType.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Container
            // 
            this.pnl_Container.BackColor = System.Drawing.Color.Transparent;
            this.pnl_Container.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnl_Container.BorderRadius = 10;
            this.pnl_Container.Controls.Add(this.pnl_dgv);
            this.pnl_Container.Controls.Add(this.imTitile);
            this.pnl_Container.Controls.Add(this.lbApplictionType);
            this.pnl_Container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Container.Location = new System.Drawing.Point(0, 0);
            this.pnl_Container.Name = "pnl_Container";
            this.pnl_Container.Padding = new System.Windows.Forms.Padding(20);
            this.pnl_Container.Size = new System.Drawing.Size(1606, 973);
            this.pnl_Container.TabIndex = 2;
            // 
            // pnl_dgv
            // 
            this.pnl_dgv.Controls.Add(this.butClose);
            this.pnl_dgv.Controls.Add(this.guna2Panel3);
            this.pnl_dgv.Controls.Add(this.LbRowsCounts);
            this.pnl_dgv.Controls.Add(this.lbRecordsCounts);
            this.pnl_dgv.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_dgv.Location = new System.Drawing.Point(20, 283);
            this.pnl_dgv.Name = "pnl_dgv";
            this.pnl_dgv.Size = new System.Drawing.Size(1566, 670);
            this.pnl_dgv.TabIndex = 34;
            // 
            // butClose
            // 
            this.butClose.AutoRoundedCorners = true;
            this.butClose.BorderColor = System.Drawing.Color.Yellow;
            this.butClose.BorderRadius = 18;
            this.butClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.butClose.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butClose.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butClose.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butClose.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butClose.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.butClose.FillColor2 = System.Drawing.Color.IndianRed;
            this.butClose.FocusedColor = System.Drawing.Color.MidnightBlue;
            this.butClose.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.butClose.ForeColor = System.Drawing.Color.White;
            this.butClose.Image = global::DVLD_UI.Properties.Resources.icons8_cancel_100;
            this.butClose.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.butClose.Location = new System.Drawing.Point(1372, 618);
            this.butClose.Name = "butClose";
            this.butClose.PressedColor = System.Drawing.Color.Yellow;
            this.butClose.Size = new System.Drawing.Size(176, 39);
            this.butClose.TabIndex = 64;
            this.butClose.Text = "Close";
            this.butClose.Click += new System.EventHandler(this.butClose_Click);
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.BorderColor = System.Drawing.Color.Silver;
            this.guna2Panel3.BorderRadius = 30;
            this.guna2Panel3.BorderThickness = 1;
            this.guna2Panel3.Controls.Add(this.dgvApplicationtype);
            this.guna2Panel3.FillColor = System.Drawing.Color.White;
            this.guna2Panel3.Location = new System.Drawing.Point(15, 10);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Padding = new System.Windows.Forms.Padding(20);
            this.guna2Panel3.Size = new System.Drawing.Size(1533, 588);
            this.guna2Panel3.TabIndex = 37;
            // 
            // dgvApplicationtype
            // 
            this.dgvApplicationtype.AllowUserToAddRows = false;
            this.dgvApplicationtype.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvApplicationtype.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvApplicationtype.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvApplicationtype.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvApplicationtype.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvApplicationtype.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvApplicationtype.ColumnHeadersHeight = 30;
            this.dgvApplicationtype.ContextMenuStrip = this.ctxmstMangePApplicationType;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.SkyBlue;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvApplicationtype.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvApplicationtype.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvApplicationtype.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvApplicationtype.Location = new System.Drawing.Point(20, 20);
            this.dgvApplicationtype.Name = "dgvApplicationtype";
            this.dgvApplicationtype.ReadOnly = true;
            this.dgvApplicationtype.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvApplicationtype.RowHeadersVisible = false;
            this.dgvApplicationtype.RowHeadersWidth = 62;
            this.dgvApplicationtype.RowTemplate.Height = 29;
            this.dgvApplicationtype.Size = new System.Drawing.Size(1493, 548);
            this.dgvApplicationtype.TabIndex = 0;
            this.dgvApplicationtype.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvApplicationtype.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvApplicationtype.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Tahoma", 8F);
            this.dgvApplicationtype.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvApplicationtype.ThemeStyle.HeaderStyle.Height = 30;
            this.dgvApplicationtype.ThemeStyle.ReadOnly = true;
            this.dgvApplicationtype.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvApplicationtype.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Tahoma", 8F);
            this.dgvApplicationtype.ThemeStyle.RowsStyle.Height = 29;
            this.dgvApplicationtype.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.SkyBlue;
            this.dgvApplicationtype.DoubleClick += new System.EventHandler(this.dgvApplicationtype_DoubleClick);
            // 
            // ctxmstMangePApplicationType
            // 
            this.ctxmstMangePApplicationType.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.ctxmstMangePApplicationType.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.editToolStripMenuItem,
            this.toolStripMenuItem2});
            this.ctxmstMangePApplicationType.Name = "ctxmstMangePeople";
            this.ctxmstMangePApplicationType.RenderStyle.ArrowColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.ctxmstMangePApplicationType.RenderStyle.BorderColor = System.Drawing.Color.Gainsboro;
            this.ctxmstMangePApplicationType.RenderStyle.ColorTable = null;
            this.ctxmstMangePApplicationType.RenderStyle.RoundedEdges = true;
            this.ctxmstMangePApplicationType.RenderStyle.SelectionArrowColor = System.Drawing.Color.White;
            this.ctxmstMangePApplicationType.RenderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.ctxmstMangePApplicationType.RenderStyle.SelectionForeColor = System.Drawing.Color.White;
            this.ctxmstMangePApplicationType.RenderStyle.SeparatorColor = System.Drawing.Color.Gainsboro;
            this.ctxmstMangePApplicationType.RenderStyle.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.ctxmstMangePApplicationType.Size = new System.Drawing.Size(133, 48);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(129, 6);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Image = global::DVLD_UI.Properties.Resources.icons8_synchronize_50;
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(132, 32);
            this.editToolStripMenuItem.Text = "  Edit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(129, 6);
            // 
            // LbRowsCounts
            // 
            this.LbRowsCounts.AutoSize = true;
            this.LbRowsCounts.BackColor = System.Drawing.Color.Transparent;
            this.LbRowsCounts.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.LbRowsCounts.ForeColor = System.Drawing.Color.Red;
            this.LbRowsCounts.Location = new System.Drawing.Point(184, 618);
            this.LbRowsCounts.Name = "LbRowsCounts";
            this.LbRowsCounts.Size = new System.Drawing.Size(27, 26);
            this.LbRowsCounts.TabIndex = 36;
            this.LbRowsCounts.Text = "0";
            // 
            // lbRecordsCounts
            // 
            this.lbRecordsCounts.AutoSize = true;
            this.lbRecordsCounts.BackColor = System.Drawing.Color.Transparent;
            this.lbRecordsCounts.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbRecordsCounts.ForeColor = System.Drawing.Color.Red;
            this.lbRecordsCounts.Location = new System.Drawing.Point(10, 616);
            this.lbRecordsCounts.Name = "lbRecordsCounts";
            this.lbRecordsCounts.Size = new System.Drawing.Size(158, 26);
            this.lbRecordsCounts.TabIndex = 35;
            this.lbRecordsCounts.Text = "# Records  : ";
            // 
            // imTitile
            // 
            this.imTitile.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.imTitile.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.imTitile.Image = global::DVLD_UI.Properties.Resources.icons8_requirements_48;
            this.imTitile.ImageOffset = new System.Drawing.Point(0, 0);
            this.imTitile.ImageRotate = 0F;
            this.imTitile.ImageSize = new System.Drawing.Size(90, 90);
            this.imTitile.Location = new System.Drawing.Point(719, 35);
            this.imTitile.Name = "imTitile";
            this.imTitile.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.imTitile.Size = new System.Drawing.Size(125, 130);
            this.imTitile.TabIndex = 33;
            // 
            // lbApplictionType
            // 
            this.lbApplictionType.AutoSize = true;
            this.lbApplictionType.BackColor = System.Drawing.Color.Transparent;
            this.lbApplictionType.Font = new System.Drawing.Font("MV Boli", 25F, System.Drawing.FontStyle.Bold);
            this.lbApplictionType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbApplictionType.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbApplictionType.Location = new System.Drawing.Point(447, 165);
            this.lbApplictionType.Name = "lbApplictionType";
            this.lbApplictionType.Size = new System.Drawing.Size(658, 65);
            this.lbApplictionType.TabIndex = 7;
            this.lbApplictionType.Text = "Manage Application Types";
            // 
            // uct_ManageAppliactionType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.pnl_Container);
            this.Name = "uct_ManageAppliactionType";
            this.Size = new System.Drawing.Size(1606, 973);
            this.Load += new System.EventHandler(this.uct_ManageAppliactionType_Load);
            this.pnl_Container.ResumeLayout(false);
            this.pnl_Container.PerformLayout();
            this.pnl_dgv.ResumeLayout(false);
            this.pnl_dgv.PerformLayout();
            this.guna2Panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplicationtype)).EndInit();
            this.ctxmstMangePApplicationType.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnl_Container;
        private Guna.UI2.WinForms.Guna2ImageButton imTitile;
        private System.Windows.Forms.Label lbApplictionType;
        private Guna.UI2.WinForms.Guna2Panel pnl_dgv;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private Guna.UI2.WinForms.Guna2DataGridView dgvApplicationtype;
        private System.Windows.Forms.Label LbRowsCounts;
        private System.Windows.Forms.Label lbRecordsCounts;
        private Guna.UI2.WinForms.Guna2GradientButton butClose;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip ctxmstMangePApplicationType;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
    }
}
