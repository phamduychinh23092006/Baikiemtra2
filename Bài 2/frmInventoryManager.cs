using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InventoryManagerApp
{
    public partial class frmInventoryManager : Form
    {
        private readonly BindingList<Product> _products = new();
        private readonly BindingSource _bindingSource = new();
        private int _idCounter = 1;
        private string _selectedImagePath = string.Empty;
        private bool _isExitingConfirmed = false;

        public frmInventoryManager()
        {
            InitializeComponent();
            ConfigureControls();
            ConfigureDataGridView();
            InitializeDataBinding();
            WireEvents();
            SeedSampleData();
            UpdateStatusBar();
            UpdateClock();
            ResetFormInput();
        }

        private void ConfigureControls()
        {
            txtProductId.ReadOnly = true;
            txtProductId.TabStop = false;

            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Items.AddRange(new object[]
            {
                "Laptop & PC",
                "Điện thoại & Tablet",
                "Màn hình & Máy in",
                "Thiết bị mạng",
                "Linh kiện & Phụ kiện"
            });
            cboCategory.SelectedIndex = -1;

            numQuantity.Minimum = 0;
            numQuantity.Maximum = 1_000_000;
            numQuantity.Value = 0;

            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            tmrClock.Enabled = true;
        }

        private void ConfigureDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();

            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var colId = new DataGridViewTextBoxColumn
            {
                Name = "colProductId",
                HeaderText = "Mã SP",
                DataPropertyName = nameof(Product.ProductId),
                FillWeight = 12
            };

            var colName = new DataGridViewTextBoxColumn
            {
                Name = "colProductName",
                HeaderText = "Tên sản phẩm",
                DataPropertyName = nameof(Product.ProductName),
                FillWeight = 28
            };

            var colCategory = new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Loại sản phẩm",
                DataPropertyName = nameof(Product.Category),
                FillWeight = 18
            };

            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = nameof(Product.Price),
                FillWeight = 14,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            };

            var colQuantity = new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Số lượng",
                DataPropertyName = nameof(Product.Quantity),
                FillWeight = 10,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            };

            // Chỉ hiển thị đường dẫn file ảnh, không nạp bitmap trực tiếp vào từng dòng
            var colImagePath = new DataGridViewTextBoxColumn
            {
                Name = "colImagePath",
                HeaderText = "Đường dẫn ảnh",
                DataPropertyName = nameof(Product.ImagePath),
                FillWeight = 18
            };

            dgvProducts.Columns.AddRange(colId, colName, colCategory, colPrice, colQuantity, colImagePath);
        }

        private void InitializeDataBinding()
        {
            _bindingSource.DataSource = _products;
            dgvProducts.DataSource = _bindingSource;
        }

        private void WireEvents()
        {
            // Danh sách thay đổi -> tự động cập nhật StatusStrip
            _products.ListChanged += (_, _) => UpdateStatusBar();

            // Đồng hồ thời gian thực
            tmrClock.Tick += (_, _) => UpdateClock();

            // CRUD & Ảnh
            dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;
            btnSelectImage.Click += BtnSelectImage_Click;
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            // MenuStrip & ToolStrip
            mnuOpenFile.Click += (_, _) => OpenCsvFile("Mở file dữ liệu kho");
            tsbOpenFile.Click += (_, _) => OpenCsvFile("Mở file dữ liệu kho");

            mnuSaveReport.Click += (_, _) => SaveInventoryReport();
            tsbSaveReport.Click += (_, _) => SaveInventoryReport();

            mnuImportCsv.Click += (_, _) => OpenCsvFile("Import dữ liệu CSV");
            tsbImportCsv.Click += (_, _) => OpenCsvFile("Import dữ liệu CSV");

            mnuExportCsv.Click += (_, _) => ExportProductsToCsv("Export danh sách sản phẩm CSV");
            tsbExportCsv.Click += (_, _) => ExportProductsToCsv("Export danh sách sản phẩm CSV");

            mnuExit.Click += (_, _) => RequestExit();
            tsbExit.Click += (_, _) => RequestExit();

            // Xác nhận khi đóng Form
            this.FormClosing += FrmInventoryManager_FormClosing;

            // Xóa lỗi khi người dùng nhập lại
            txtProductName.TextChanged += (_, _) => errorProvider1.SetError(txtProductName, string.Empty);
            cboCategory.SelectedIndexChanged += (_, _) => errorProvider1.SetError(cboCategory, string.Empty);
            txtPrice.TextChanged += (_, _) => errorProvider1.SetError(txtPrice, string.Empty);
        }

        private void SeedSampleData()
        {
            _products.Add(new Product
            {
                ProductId = GenerateNextProductId(),
                ProductName = "Laptop ThinkPad X1 Carbon",
                Category = "Laptop & PC",
                Price = 34500000m,
                Quantity = 8,
                ImagePath = string.Empty
            });

            _products.Add(new Product
            {
                ProductId = GenerateNextProductId(),
                ProductName = "Switch Cisco Catalyst 24-Port",
                Category = "Thiết bị mạng",
                Price = 12800000m,
                Quantity = 15,
                ImagePath = string.Empty
            });
        }

        private string GenerateNextProductId() => $"SP{_idCounter++:D4}";

        private void UpdateStatusBar()
        {
            long totalQuantity = _products.Sum(p => (long)p.Quantity);
            decimal totalValue = _products.Sum(p => p.Price * p.Quantity);

            lblStatusTotalQty.Text = $"Tổng số lượng: {totalQuantity:N0}";
            lblStatusTotalValue.Text = $"Tổng giá trị kho: {totalValue:N0} VNĐ";
        }

        private void UpdateClock()
        {
            lblStatusClock.Text = DateTime.Now.ToString("HH:mm:ss - dd/MM/yyyy");
        }

        private void LoadImageSafely(string imagePath)
        {
            if (picProductImage.Image != null)
            {
                var oldImg = picProductImage.Image;
                picProductImage.Image = null;
                oldImg.Dispose();
            }

            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
            {
                return;
            }

            try
            {
                using var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read);
                using var ms = new MemoryStream();
                fs.CopyTo(ms);
                ms.Position = 0;
                picProductImage.Image = Image.FromStream(ms);
            }
            catch
            {
                picProductImage.Image = null;
            }
        }

        private void BtnSelectImage_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Chọn ảnh đại diện sản phẩm",
                Filter = "File ảnh (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp|JPEG (*.jpg)|*.jpg|PNG (*.png)|*.png|Bitmap (*.bmp)|*.bmp",
                FilterIndex = 1,
                Multiselect = false
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _selectedImagePath = ofd.FileName;
                LoadImageSafely(_selectedImagePath);
            }
        }

        private bool ValidateInput(out decimal price)
        {
            errorProvider1.Clear();
            bool isValid = true;
            price = 0m;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider1.SetError(txtProductName, "Tên sản phẩm không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex < 0 || cboCategory.SelectedItem is null)
            {
                errorProvider1.SetError(cboCategory, "Vui lòng chọn loại sản phẩm.");
                isValid = false;
            }

            string rawPrice = txtPrice.Text.Trim();
            bool parsed = decimal.TryParse(rawPrice, NumberStyles.Number, CultureInfo.CurrentCulture, out price)
                || decimal.TryParse(rawPrice.Replace(",", "").Replace(".", ""), NumberStyles.Number, CultureInfo.InvariantCulture, out price);

            if (string.IsNullOrWhiteSpace(rawPrice) || !parsed || price < 0)
            {
                errorProvider1.SetError(txtPrice, "Đơn giá phải là số hợp lệ và lớn hơn hoặc bằng 0.");
                isValid = false;
            }

            return isValid;
        }

        private void DgvProducts_SelectionChanged(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not Product selected)
            {
                return;
            }

            errorProvider1.Clear();
            txtProductId.Text = selected.ProductId;
            txtProductName.Text = selected.ProductName;
            cboCategory.SelectedIndex = cboCategory.Items.IndexOf(selected.Category);
            txtPrice.Text = selected.Price.ToString("0.##", CultureInfo.CurrentCulture);
            numQuantity.Value = Math.Clamp(selected.Quantity, numQuantity.Minimum, numQuantity.Maximum);

            _selectedImagePath = selected.ImagePath;
            LoadImageSafely(_selectedImagePath);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out decimal price))
            {
                return;
            }

            var item = new Product
            {
                ProductId = GenerateNextProductId(),
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem!.ToString()!,
                Price = price,
                Quantity = Convert.ToInt32(numQuantity.Value),
                ImagePath = _selectedImagePath
            };

            _products.Add(item);
            _bindingSource.Position = _products.Count - 1;
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not Product current)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput(out decimal price))
            {
                return;
            }

            current.ProductName = txtProductName.Text.Trim();
            current.Category = cboCategory.SelectedItem!.ToString()!;
            current.Price = price;
            current.Quantity = Convert.ToInt32(numQuantity.Value);
            current.ImagePath = _selectedImagePath;

            int idx = _products.IndexOf(current);
            if (idx >= 0)
            {
                _products.ResetItem(idx);
            }

            MessageBox.Show("Cập nhật sản phẩm thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not Product current)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var res = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sản phẩm \"{current.ProductName}\" ({current.ProductId}) không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (res == DialogResult.Yes)
            {
                _products.Remove(current);
                if (_products.Count == 0)
                {
                    ResetFormInput();
                }
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e) => ResetFormInput();

        private void ResetFormInput()
        {
            errorProvider1.Clear();
            txtProductId.Text = $"(Tự động: SP{_idCounter:D4})";
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            _selectedImagePath = string.Empty;
            LoadImageSafely(string.Empty);
            dgvProducts.ClearSelection();
            txtProductName.Focus();
        }

        /// <summary>
        /// Đọc file CSV và nạp vào BindingList<Product>
        /// </summary>
        private void OpenCsvFile(string dialogTitle)
        {
            using var ofd = new OpenFileDialog
            {
                Title = dialogTitle,
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                FilterIndex = 1
            };

            if (ofd.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                var imported = new List<Product>();

                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    // Bỏ qua dòng tiêu đề nếu có
                    if (i == 0 && (line.StartsWith("ProductId,", StringComparison.OrdinalIgnoreCase)
                        || line.StartsWith("Mã SP,", StringComparison.OrdinalIgnoreCase)))
                    {
                        continue;
                    }

                    char delimiter = line.Contains(';') && !line.Contains(',') ? ';' : ',';
                    string[] fields = ParseCsvLine(line, delimiter);
                    if (fields.Length < 5)
                    {
                        continue;
                    }

                    string id = string.IsNullOrWhiteSpace(fields[0]) ? $"SP{imported.Count + 1:D4}" : fields[0].Trim();
                    string name = fields[1].Trim();
                    string category = fields[2].Trim();

                    decimal.TryParse(fields[3].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price);
                    if (price == 0 && !decimal.TryParse(fields[3].Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out price))
                    {
                        price = 0m;
                    }

                    int.TryParse(fields[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int qty);
                    string imgPath = fields.Length >= 6 ? fields[5].Trim() : string.Empty;

                    imported.Add(new Product
                    {
                        ProductId = id,
                        ProductName = name,
                        Category = category,
                        Price = Math.Max(0m, price),
                        Quantity = Math.Max(0, qty),
                        ImagePath = imgPath
                    });
                }

                _products.RaiseListChangedEvents = false;
                _products.Clear();
                foreach (var p in imported)
                {
                    _products.Add(p);
                }
                _products.RaiseListChangedEvents = true;
                _products.ResetBindings();

                // Cập nhật bộ đếm mã tiếp theo để tránh trùng
                int maxNum = _products
                    .Select(p => int.TryParse(new string(p.ProductId.Where(char.IsDigit).ToArray()), out int n) ? n : 0)
                    .DefaultIfEmpty(0)
                    .Max();
                _idCounter = maxNum + 1;

                UpdateStatusBar();
                MessageBox.Show($"Đã nạp thành công {_products.Count} sản phẩm từ file CSV.", "Import CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đọc file CSV:\n{ex.Message}", "Lỗi Import", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Xuất danh sách sản phẩm ra file CSV chuẩn
        /// </summary>
        private void ExportProductsToCsv(string dialogTitle)
        {
            using var sfd = new SaveFileDialog
            {
                Title = dialogTitle,
                Filter = "CSV files (*.csv)|*.csv",
                DefaultExt = "csv",
                AddExtension = true,
                FileName = $"DanhSachKho_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("ProductId,ProductName,Category,Price,Quantity,ImagePath");

                foreach (var p in _products)
                {
                    sb.AppendLine(string.Join(",",
                        EscapeCsvField(p.ProductId),
                        EscapeCsvField(p.ProductName),
                        EscapeCsvField(p.Category),
                        p.Price.ToString(CultureInfo.InvariantCulture),
                        p.Quantity.ToString(CultureInfo.InvariantCulture),
                        EscapeCsvField(p.ImagePath)
                    ));
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
                MessageBox.Show("Xuất file CSV thành công.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất file CSV:\n{ex.Message}", "Lỗi Export", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Lưu báo cáo tổng hợp kho (kèm dòng tổng kết số lượng & giá trị kho)
        /// </summary>
        private void SaveInventoryReport()
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Lưu báo cáo tổng hợp kho",
                Filter = "CSV report (*.csv)|*.csv|Text file (*.txt)|*.txt",
                DefaultExt = "csv",
                AddExtension = true,
                FileName = $"BaoCaoTongHopKho_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                long totalQty = _products.Sum(p => (long)p.Quantity);
                decimal totalValue = _products.Sum(p => p.Price * p.Quantity);

                var sb = new StringBuilder();
                sb.AppendLine("BÁO CÁO TỔNG HỢP KHO HÀNG");
                sb.AppendLine($"Thời gian xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                sb.AppendLine();
                sb.AppendLine("Mã SP,Tên sản phẩm,Loại sản phẩm,Đơn giá,Số lượng,Thành tiền,Đường dẫn ảnh");

                foreach (var p in _products)
                {
                    decimal lineTotal = p.Price * p.Quantity;
                    sb.AppendLine(string.Join(",",
                        EscapeCsvField(p.ProductId),
                        EscapeCsvField(p.ProductName),
                        EscapeCsvField(p.Category),
                        p.Price.ToString("0.##", CultureInfo.InvariantCulture),
                        p.Quantity.ToString(CultureInfo.InvariantCulture),
                        lineTotal.ToString("0.##", CultureInfo.InvariantCulture),
                        EscapeCsvField(p.ImagePath)
                    ));
                }

                sb.AppendLine();
                sb.AppendLine($"Tổng số lượng tồn:,{totalQty}");
                sb.AppendLine($"Tổng giá trị kho:,{totalValue.ToString("0.##", CultureInfo.InvariantCulture)}");

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
                MessageBox.Show("Đã lưu báo cáo tổng hợp thành công.", "Save Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu báo cáo:\n{ex.Message}", "Lỗi Save Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string EscapeCsvField(string? value)
        {
            string s = value ?? string.Empty;
            if (s.Contains('"'))
            {
                s = s.Replace("\"", "\"\"");
            }
            if (s.Contains(',') || s.Contains(';') || s.Contains('"') || s.Contains('\n') || s.Contains('\r'))
            {
                return $"\"{s}\"";
            }
            return s;
        }

        private static string[] ParseCsvLine(string line, char delimiter)
        {
            var result = new List<string>();
            var current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == delimiter && !inQuotes)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            result.Add(current.ToString());
            return result.ToArray();
        }

        private void RequestExit()
        {
            this.Close();
        }

        private void FrmInventoryManager_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_isExitingConfirmed)
            {
                return;
            }

            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát khỏi ứng dụng quản lý kho không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                _isExitingConfirmed = true;
            }
        }
    }
}