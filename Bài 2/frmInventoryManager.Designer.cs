using System.Drawing;
using System.Windows.Forms;

namespace InventoryManagerApp
{
    partial class frmInventoryManager
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuSystem;
        private ToolStripMenuItem mnuOpenFile;
        private ToolStripMenuItem mnuSaveReport;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuTools;
        private ToolStripMenuItem mnuImportCsv;
        private ToolStripMenuItem mnuExportCsv;

        private ToolStrip toolStrip1;
        private ToolStripButton tsbOpenFile;
        private ToolStripButton tsbSaveReport;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton tsbImportCsv;
        private ToolStripButton tsbExportCsv;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripButton tsbExit;

        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatusTotalQty;
        private ToolStripStatusLabel lblStatusTotalValue;
        private ToolStripStatusLabel lblStatusClock;
        private System.Windows.Forms.Timer tmrClock;
        private GroupBox grpInput;
        private Label lblProductId;
        private TextBox txtProductId;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblQuantity;
        private NumericUpDown numQuantity;

        private GroupBox grpImage;
        private PictureBox picProductImage;
        private Button btnSelectImage;

        private FlowLayoutPanel flpActions;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        private DataGridView dgvProducts;
        private ErrorProvider errorProvider1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new MenuStrip();
            this.mnuSystem = new ToolStripMenuItem();
            this.mnuOpenFile = new ToolStripMenuItem();
            this.mnuSaveReport = new ToolStripMenuItem();
            this.toolStripSeparator1 = new ToolStripSeparator();
            this.mnuExit = new ToolStripMenuItem();
            this.mnuTools = new ToolStripMenuItem();
            this.mnuImportCsv = new ToolStripMenuItem();
            this.mnuExportCsv = new ToolStripMenuItem();

            this.toolStrip1 = new ToolStrip();
            this.tsbOpenFile = new ToolStripButton();
            this.tsbSaveReport = new ToolStripButton();
            this.toolStripSeparator2 = new ToolStripSeparator();
            this.tsbImportCsv = new ToolStripButton();
            this.tsbExportCsv = new ToolStripButton();
            this.toolStripSeparator3 = new ToolStripSeparator();
            this.tsbExit = new ToolStripButton();

            this.statusStrip1 = new StatusStrip();
            this.lblStatusTotalQty = new ToolStripStatusLabel();
            this.lblStatusTotalValue = new ToolStripStatusLabel();
            this.lblStatusClock = new ToolStripStatusLabel();
            this.tmrClock = new System.Windows.Forms.Timer(this.components);

            this.grpInput = new GroupBox();
            this.numQuantity = new NumericUpDown();
            this.lblQuantity = new Label();
            this.txtPrice = new TextBox();
            this.lblPrice = new Label();
            this.cboCategory = new ComboBox();
            this.lblCategory = new Label();
            this.txtProductName = new TextBox();
            this.lblProductName = new Label();
            this.txtProductId = new TextBox();
            this.lblProductId = new Label();

            this.grpImage = new GroupBox();
            this.picProductImage = new PictureBox();
            this.btnSelectImage = new Button();

            this.flpActions = new FlowLayoutPanel();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnClear = new Button();

            this.dgvProducts = new DataGridView();
            this.errorProvider1 = new ErrorProvider(this.components);

            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.grpImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProductImage)).BeginInit();
            this.flpActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();

            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new ToolStripItem[] { this.mnuSystem, this.mnuTools });
            this.menuStrip1.Location = new Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new Size(980, 25);
            this.menuStrip1.TabIndex = 0;

            this.mnuSystem.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuOpenFile,
                this.mnuSaveReport,
                this.toolStripSeparator1,
                this.mnuExit
            });
            this.mnuSystem.Name = "mnuSystem";
            this.mnuSystem.Text = "System";

            this.mnuOpenFile.Name = "mnuOpenFile";
            this.mnuOpenFile.Text = "Open File";

            this.mnuSaveReport.Name = "mnuSaveReport";
            this.mnuSaveReport.Text = "Save Report";

            this.toolStripSeparator1.Name = "toolStripSeparator1";

            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Text = "Exit";

            this.mnuTools.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.mnuImportCsv,
                this.mnuExportCsv
            });
            this.mnuTools.Name = "mnuTools";
            this.mnuTools.Text = "Tools";

            this.mnuImportCsv.Name = "mnuImportCsv";
            this.mnuImportCsv.Text = "Import CSV";

            this.mnuExportCsv.Name = "mnuExportCsv";
            this.mnuExportCsv.Text = "Export CSV";

            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new Size(20, 20);
            this.toolStrip1.Items.AddRange(new ToolStripItem[]
            {
                this.tsbOpenFile,
                this.tsbSaveReport,
                this.toolStripSeparator2,
                this.tsbImportCsv,
                this.tsbExportCsv,
                this.toolStripSeparator3,
                this.tsbExit
            });
            this.toolStrip1.Location = new Point(0, 25);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new Size(980, 29);
            this.toolStrip1.TabIndex = 1;

            this.tsbOpenFile.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            this.tsbOpenFile.Image = SystemIcons.Information.ToBitmap();
            this.tsbOpenFile.Name = "tsbOpenFile";
            this.tsbOpenFile.Text = "Open File";

            this.tsbSaveReport.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            this.tsbSaveReport.Image = SystemIcons.Shield.ToBitmap();
            this.tsbSaveReport.Name = "tsbSaveReport";
            this.tsbSaveReport.Text = "Save Report";

            this.toolStripSeparator2.Name = "toolStripSeparator2";

            this.tsbImportCsv.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            this.tsbImportCsv.Image = SystemIcons.Application.ToBitmap();
            this.tsbImportCsv.Name = "tsbImportCsv";
            this.tsbImportCsv.Text = "Import CSV";

            this.tsbExportCsv.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            this.tsbExportCsv.Image = SystemIcons.WinLogo.ToBitmap();
            this.tsbExportCsv.Name = "tsbExportCsv";
            this.tsbExportCsv.Text = "Export CSV";

            this.toolStripSeparator3.Name = "toolStripSeparator3";

            this.tsbExit.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            this.tsbExit.Image = SystemIcons.Error.ToBitmap();
            this.tsbExit.Name = "tsbExit";
            this.tsbExit.Text = "Exit";

            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new ToolStripItem[]
            {
                this.lblStatusTotalQty,
                this.lblStatusTotalValue,
                this.lblStatusClock
            });
            this.statusStrip1.Location = new Point(0, 616);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new Size(980, 24);
            this.statusStrip1.TabIndex = 2;

            this.lblStatusTotalQty.Name = "lblStatusTotalQty";
            this.lblStatusTotalQty.Size = new Size(180, 19);
            this.lblStatusTotalQty.Spring = false;
            this.lblStatusTotalQty.Text = "Tổng số lượng: 0";

            this.lblStatusTotalValue.Name = "lblStatusTotalValue";
            this.lblStatusTotalValue.Size = new Size(240, 19);
            this.lblStatusTotalValue.Spring = true;
            this.lblStatusTotalValue.Text = "Tổng giá trị kho: 0 VNĐ";
            this.lblStatusTotalValue.TextAlign = ContentAlignment.MiddleLeft;

            this.lblStatusClock.Name = "lblStatusClock";
            this.lblStatusClock.Size = new Size(160, 19);
            this.lblStatusClock.Text = "00:00:00 - 01/01/2026";

            // 
            // tmrClock
            // 
            this.tmrClock.Interval = 1000;

            // 
            // grpInput
            // 
            this.grpInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpInput.Controls.AddRange(new Control[]
            {
                this.numQuantity,
                this.lblQuantity,
                this.txtPrice,
                this.lblPrice,
                this.cboCategory,
                this.lblCategory,
                this.txtProductName,
                this.lblProductName,
                this.txtProductId,
                this.lblProductId
            });
            this.grpInput.Font = new Font("Segoe UI", 9.5F);
            this.grpInput.Location = new Point(16, 64);
            this.grpInput.Name = "grpInput";
            this.grpInput.Size = new Size(710, 152);
            this.grpInput.TabIndex = 3;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Thông tin sản phẩm kho";

            this.lblProductId.AutoSize = true;
            this.lblProductId.Location = new Point(18, 34);
            this.lblProductId.Name = "lblProductId";
            this.lblProductId.Text = "Mã SP:";

            this.txtProductId.BackColor = SystemColors.Control;
            this.txtProductId.Location = new Point(112, 31);
            this.txtProductId.Name = "txtProductId";
            this.txtProductId.ReadOnly = true;
            this.txtProductId.Size = new Size(165, 24);

            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new Point(300, 34);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Text = "Tên SP:";

            this.txtProductName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtProductName.Location = new Point(375, 31);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new Size(310, 24);

            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new Point(18, 76);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Text = "Loại SP:";

            this.cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.Location = new Point(112, 73);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new Size(165, 25);

            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new Point(300, 76);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Text = "Đơn giá:";

            this.txtPrice.Location = new Point(375, 73);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new Size(135, 24);

            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new Point(18, 118);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Text = "Số lượng tồn:";

            this.numQuantity.Location = new Point(112, 115);
            this.numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new Size(120, 24);
            this.numQuantity.TextAlign = HorizontalAlignment.Right;

            // 
            // grpImage
            // 
            this.grpImage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.grpImage.Controls.Add(this.picProductImage);
            this.grpImage.Controls.Add(this.btnSelectImage);
            this.grpImage.Font = new Font("Segoe UI", 9.5F);
            this.grpImage.Location = new Point(736, 64);
            this.grpImage.Name = "grpImage";
            this.grpImage.Size = new Size(228, 152);
            this.grpImage.TabIndex = 4;
            this.grpImage.TabStop = false;
            this.grpImage.Text = "Ảnh đại diện";

            this.picProductImage.BorderStyle = BorderStyle.FixedSingle;
            this.picProductImage.Location = new Point(14, 24);
            this.picProductImage.Name = "picProductImage";
            this.picProductImage.Size = new Size(200, 86);
            this.picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            this.picProductImage.TabStop = false;

            this.btnSelectImage.Location = new Point(14, 115);
            this.btnSelectImage.Name = "btnSelectImage";
            this.btnSelectImage.Size = new Size(200, 28);
            this.btnSelectImage.Text = "Chọn ảnh";
            this.btnSelectImage.UseVisualStyleBackColor = true;

            // 
            // flpActions
            // 
            this.flpActions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.flpActions.Controls.AddRange(new Control[]
            {
                this.btnAdd,
                this.btnUpdate,
                this.btnDelete,
                this.btnClear
            });
            this.flpActions.Location = new Point(16, 224);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new Size(948, 40);
            this.flpActions.TabIndex = 5;

            this.btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnAdd.Margin = new Padding(0, 3, 10, 3);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new Size(115, 32);
            this.btnAdd.Text = "Thêm mới";

            this.btnUpdate.Font = new Font("Segoe UI", 9.5F);
            this.btnUpdate.Margin = new Padding(0, 3, 10, 3);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new Size(115, 32);
            this.btnUpdate.Text = "Cập nhật";

            this.btnDelete.Font = new Font("Segoe UI", 9.5F);
            this.btnDelete.Margin = new Padding(0, 3, 10, 3);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new Size(115, 32);
            this.btnDelete.Text = "Xóa";

            this.btnClear.Font = new Font("Segoe UI", 9.5F);
            this.btnClear.Margin = new Padding(0, 3, 10, 3);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new Size(125, 32);
            this.btnClear.Text = "Làm mới / Hủy";

            // 
            // dgvProducts
            // 
            this.dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Font = new Font("Segoe UI", 9.5F);
            this.dgvProducts.Location = new Point(16, 272);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.RowTemplate.Height = 26;
            this.dgvProducts.Size = new Size(948, 334);
            this.dgvProducts.TabIndex = 6;

            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;

            // 
            // frmInventoryManager
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(980, 640);
            this.Controls.AddRange(new Control[]
            {
                this.dgvProducts,
                this.flpActions,
                this.grpImage,
                this.grpInput,
                this.statusStrip1,
                this.toolStrip1,
                this.menuStrip1
            });
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new Size(940, 580);
            this.Name = "frmInventoryManager";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Kho & Xuất Báo Cáo Tổng Hợp";

            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.grpImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picProductImage)).EndInit();
            this.flpActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}