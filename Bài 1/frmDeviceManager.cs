using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace DeviceManagerApp
{
    public partial class frmDeviceManager : Form
    {
        private readonly BindingList<Device> _devices = new();
        private readonly BindingSource _bindingSource = new();
        private int _idCounter = 1;
        private bool _isSyncingFromGrid = false;

        public frmDeviceManager()
        {
            InitializeComponent();
            ConfigureControls();
            ConfigureDataGridView();
            InitializeDataBinding();
            SeedSampleData();
            ResetFormInput();
        }

        /// <summary>
        /// Cấu hình ban đầu cho các control nhập liệu và nút bấm
        /// </summary>
        private void ConfigureControls()
        {
            txtDeviceId.ReadOnly = true;
            txtDeviceId.TabStop = false;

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

            // Gắn sự kiện
            dgvDevices.SelectionChanged += DgvDevices_SelectionChanged;
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            // Xóa lỗi ngay khi người dùng thao tác lại
            txtDeviceName.TextChanged += (_, _) => errorProvider1.SetError(txtDeviceName, string.Empty);
            cboCategory.SelectedIndexChanged += (_, _) => errorProvider1.SetError(cboCategory, string.Empty);
            txtPrice.TextChanged += (_, _) => errorProvider1.SetError(txtPrice, string.Empty);
        }

        /// <summary>
        /// Cấu hình cột thủ công cho DataGridView hoàn toàn bằng code
        /// </summary>
        private void ConfigureDataGridView()
        {
            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.Columns.Clear();

            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.MultiSelect = false;
            dgvDevices.ReadOnly = true;
            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AllowUserToDeleteRows = false;
            dgvDevices.RowHeadersVisible = false;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var colId = new DataGridViewTextBoxColumn
            {
                Name = "colDeviceId",
                HeaderText = "Mã TB",
                DataPropertyName = nameof(Device.DeviceId),
                FillWeight = 15
            };

            var colName = new DataGridViewTextBoxColumn
            {
                Name = "colDeviceName",
                HeaderText = "Tên thiết bị",
                DataPropertyName = nameof(Device.DeviceName),
                FillWeight = 35
            };

            var colCategory = new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Loại thiết bị",
                DataPropertyName = nameof(Device.Category),
                FillWeight = 22
            };

            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = nameof(Device.Price),
                FillWeight = 16,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0", // Hoặc "C0" nếu muốn ký hiệu tiền tệ theo Culture
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            };

            var colQuantity = new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Số lượng tồn",
                DataPropertyName = nameof(Device.Quantity),
                FillWeight = 12,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            };

            dgvDevices.Columns.AddRange(colId, colName, colCategory, colPrice, colQuantity);
        }

        /// <summary>
        /// Ràng buộc danh sách qua BindingSource tới DataGridView
        /// </summary>
        private void InitializeDataBinding()
        {
            _bindingSource.DataSource = _devices;
            dgvDevices.DataSource = _bindingSource;
        }

        /// <summary>
        /// Dữ liệu mẫu ban đầu để dễ kiểm thử
        /// </summary>
        private void SeedSampleData()
        {
            _devices.Add(new Device
            {
                DeviceId = GenerateNextDeviceId(),
                DeviceName = "Laptop Dell Latitude 5440",
                Category = "Laptop & PC",
                Price = 21500000m,
                Quantity = 12
            });

            _devices.Add(new Device
            {
                DeviceId = GenerateNextDeviceId(),
                DeviceName = "Màn hình LG UltraSharp 27\"",
                Category = "Màn hình & Máy in",
                Price = 8900000m,
                Quantity = 25
            });
        }

        private string GenerateNextDeviceId()
        {
            return $"TB{_idCounter++:D4}";
        }

        /// <summary>
        /// Kiểm tra hợp lệ dữ liệu đầu vào bằng ErrorProvider
        /// </summary>
        private bool ValidateInput(out decimal price)
        {
            errorProvider1.Clear();
            bool isValid = true;
            price = 0m;

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider1.SetError(txtDeviceName, "Tên thiết bị không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex < 0 || cboCategory.SelectedItem is null)
            {
                errorProvider1.SetError(cboCategory, "Vui lòng chọn loại thiết bị.");
                isValid = false;
            }

            string rawPrice = txtPrice.Text.Trim();
            bool parsed = decimal.TryParse(
                rawPrice,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out price
            ) || decimal.TryParse(
                rawPrice.Replace(",", "").Replace(".", ""),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out price
            );

            if (string.IsNullOrWhiteSpace(rawPrice) || !parsed || price < 0)
            {
                errorProvider1.SetError(txtPrice, "Đơn giá phải là số hợp lệ và lớn hơn hoặc bằng 0.");
                isValid = false;
            }

            return isValid;
        }

        /// <summary>
        /// Khi chọn dòng trên DataGridView -> đổ dữ liệu ngược lên các Control nhập liệu
        /// </summary>
        private void DgvDevices_SelectionChanged(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not Device selectedDevice)
            {
                return;
            }

            _isSyncingFromGrid = true;
            try
            {
                errorProvider1.Clear();
                txtDeviceId.Text = selectedDevice.DeviceId;
                txtDeviceName.Text = selectedDevice.DeviceName;

                int catIndex = cboCategory.Items.IndexOf(selectedDevice.Category);
                cboCategory.SelectedIndex = catIndex;

                txtPrice.Text = selectedDevice.Price.ToString("0.##", CultureInfo.CurrentCulture);
                numQuantity.Value = Math.Clamp(selectedDevice.Quantity, numQuantity.Minimum, numQuantity.Maximum);
            }
            finally
            {
                _isSyncingFromGrid = false;
            }
        }

        /// <summary>
        /// Thêm mới thiết bị vào BindingList<T> -> tự động cập nhật DataGridView
        /// </summary>
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out decimal price))
            {
                return;
            }

            var newDevice = new Device
            {
                DeviceId = GenerateNextDeviceId(),
                DeviceName = txtDeviceName.Text.Trim(),
                Category = cboCategory.SelectedItem!.ToString()!,
                Price = price,
                Quantity = Convert.ToInt32(numQuantity.Value)
            };

            _devices.Add(newDevice);
            _bindingSource.Position = _devices.Count - 1;
        }

        /// <summary>
        /// Cập nhật thiết bị đang chọn -> đồng bộ xuống danh sách và Grid
        /// </summary>
        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not Device currentDevice)
            {
                MessageBox.Show(
                    "Vui lòng chọn một thiết bị trên danh sách để cập nhật.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            if (!ValidateInput(out decimal price))
            {
                return;
            }

            currentDevice.DeviceName = txtDeviceName.Text.Trim();
            currentDevice.Category = cboCategory.SelectedItem!.ToString()!;
            currentDevice.Price = price;
            currentDevice.Quantity = Convert.ToInt32(numQuantity.Value);

            // Đảm bảo BindingList thông báo cập nhật dòng nếu cần
            int index = _devices.IndexOf(currentDevice);
            if (index >= 0)
            {
                _devices.ResetItem(index);
            }

            MessageBox.Show(
                "Cập nhật thông tin thiết bị thành công.",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        /// <summary>
        /// Xóa thiết bị có xác nhận Yes/No
        /// </summary>
        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not Device currentDevice)
            {
                MessageBox.Show(
                    "Vui lòng chọn một thiết bị cần xóa.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa thiết bị \"{currentDevice.DeviceName}\" ({currentDevice.DeviceId}) không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                _devices.Remove(currentDevice);
                if (_devices.Count == 0)
                {
                    ResetFormInput();
                }
            }
        }

        /// <summary>
        /// Làm mới / Hủy thao tác nhập liệu
        /// </summary>
        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ResetFormInput();
        }

        private void ResetFormInput()
        {
            errorProvider1.Clear();
            txtDeviceId.Text = $"(Tự động: TB{_idCounter:D4})";
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            dgvDevices.ClearSelection();
            txtDeviceName.Focus();
        }
    }
}