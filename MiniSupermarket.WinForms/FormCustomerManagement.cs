using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        // Kết nối đến API /api/customers (Đảm bảo Port khớp với Backend của bạn)
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7123/api/")
        };

        private readonly List<string> _missingControls = new();

        public FormCustomerManagement()
        {
            InitializeComponent();

            // Mã khách hàng do server tự sinh, không cho nhập tay
            txtCustomerId.ReadOnly = true;
            txtCustomerId.TabStop = false;
            txtRewardPoints.Text = "0";

            // ComboBox hạng thẻ
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cboMembershipRank.Items.Count == 0)
            {
                cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            }
            cboMembershipRank.SelectedIndex = 0;

            // Cấu hình bảng
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.MultiSelect = false;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            WireEvents();
        }

        // Tự gắn sự kiện (gỡ trước rồi gắn lại để không bị gọi 2 lần nếu Designer đã gắn sẵn)
        private void WireEvents()
        {
            Load -= FormCustomerManagement_Load;
            Load += FormCustomerManagement_Load;

            dgvCustomers.CellClick -= dgvCustomers_CellClick;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            dgvCustomers.SelectionChanged -= dgvCustomers_SelectionChanged;
            dgvCustomers.SelectionChanged += dgvCustomers_SelectionChanged;

            HookClick("btnLoad", btnLoad_Click);
            HookClick("btnAdd", btnAdd_Click);
            HookClick("btnUpdate", btnUpdate_Click);
            HookClick("btnDelete", btnDelete_Click);
            HookClick("btnSearch", btnSearch_Click);
        }

        private void HookClick(string controlName, EventHandler handler)
        {
            Control[] found = Controls.Find(controlName, true);
            if (found.Length == 0)
            {
                _missingControls.Add(controlName);
                return;
            }
            found[0].Click -= handler;
            found[0].Click += handler;
        }

        // Tự động tải danh sách khách hàng khi mở Form
        private async void FormCustomerManagement_Load(object? sender, EventArgs e)
        {
            if (_missingControls.Count > 0)
            {
                MessageBox.Show(
                    "Không tìm thấy các nút có tên: " + string.Join(", ", _missingControls) +
                    "\nHãy mở Designer, chọn từng nút, đổi dòng (Name) trong Properties cho đúng tên trên.",
                    "Thiếu control", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            await LoadCustomersAsync();
        }

        // Gọi API GET lấy danh sách khách hàng đổ lên DataGridView
        private async Task LoadCustomersAsync()
        {
            try
            {
                var customers = await _client.GetFromJsonAsync<List<CustomerDto>>("customers");
                dgvCustomers.DataSource = customers;
                ApplyGridHeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Đặt tiêu đề cột tiếng Việt
        private void ApplyGridHeaders()
        {
            SetHeader("CustomerId", "Mã KH");
            SetHeader("CustomerName", "Họ và tên");
            SetHeader("PhoneNumber", "Số điện thoại");
            SetHeader("Address", "Địa chỉ");
            SetHeader("RewardPoints", "Điểm tích lũy");
            SetHeader("MembershipRank", "Hạng thẻ");
        }

        private void SetHeader(string column, string text)
        {
            var col = dgvCustomers.Columns[column];
            if (col != null) col.HeaderText = text;
        }

        // Nút Tải lại danh sách
        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // Đổ dữ liệu khách hàng được chọn lên các ô nhập
        private void FillInputs(CustomerDto c)
        {
            txtCustomerId.Text = c.CustomerId.ToString();
            txtCustomerName.Text = c.CustomerName;
            txtPhoneNumber.Text = c.PhoneNumber;
            txtAddress.Text = c.Address ?? string.Empty;
            txtRewardPoints.Text = c.RewardPoints.ToString();
            int idx = cboMembershipRank.FindStringExact(c.MembershipRank);
            cboMembershipRank.SelectedIndex = idx >= 0 ? idx : 0;
        }

        // Click vào một dòng trên bảng
        private void dgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvCustomers.Rows[e.RowIndex].DataBoundItem is CustomerDto c)
            {
                FillInputs(c);
            }
        }

        // Dùng phím mũi tên lên/xuống trên bảng cũng tự cập nhật các ô nhập
        private void dgvCustomers_SelectionChanged(object? sender, EventArgs e)
        {
            if (!dgvCustomers.Focused) return; // bỏ qua khi chương trình tự chọn dòng
            if (dgvCustomers.CurrentRow?.DataBoundItem is CustomerDto c)
            {
                FillInputs(c);
            }
        }

        // Đọc và kiểm tra dữ liệu từ các ô nhập
        private bool TryReadInputs(out CustomerDto customer)
        {
            customer = new CustomerDto();
            string name = txtCustomerName.Text.Trim();
            string phone = txtPhoneNumber.Text.Trim();

            if (name.Length == 0 || phone.Length == 0)
            {
                MessageBox.Show("Tên khách hàng và số điện thoại không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtRewardPoints.Text.Trim(), out int points) || points < 0)
            {
                MessageBox.Show("Điểm tích lũy phải là số nguyên không âm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            customer.CustomerName = name;
            customer.PhoneNumber = phone;
            customer.Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim();
            customer.RewardPoints = points;
            customer.MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn";
            return true;
        }

        // Nút THÊM MỚI (CREATE)
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!TryReadInputs(out CustomerDto newCustomer)) return;

            try
            {
                var response = await _client.PostAsJsonAsync("customers", newCustomer);
                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response, "Thêm mới thất bại");
                    return;
                }

                int newId = 0;
                try
                {
                    var created = await response.Content.ReadFromJsonAsync<CustomerDto>();
                    if (created != null) newId = created.CustomerId;
                }
                catch
                {
                    // Bỏ qua nếu API không trả về đối tượng vừa tạo
                }

                await LoadCustomersAsync();
                ClearInputs();
                if (newId > 0) SelectRowById(newId);

                MessageBox.Show(
                    newId > 0 ? $"Thêm khách hàng mới thành công! Mã khách hàng: {newId}" : "Thêm khách hàng mới thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút CẬP NHẬT (UPDATE)
        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa (click vào 1 dòng trong bảng)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryReadInputs(out CustomerDto updateCustomer)) return;
            updateCustomer.CustomerId = id;

            try
            {
                var response = await _client.PutAsJsonAsync($"customers/{id}", updateCustomer);
                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response, "Cập nhật thất bại");
                    return;
                }

                await LoadCustomersAsync();
                ClearInputs();
                SelectRowById(id);
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút XÓA (DELETE)
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa (click vào 1 dòng trong bảng)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var response = await _client.DeleteAsync($"customers/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response, "Xóa thất bại");
                    return;
                }

                await LoadCustomersAsync();
                ClearInputs();
                MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút TÌM KIẾM (theo Tên hoặc Số điện thoại)
        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                var result = await _client.GetFromJsonAsync<List<CustomerDto>>(
                    $"customers/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCustomers.DataSource = result;
                ApplyGridHeaders();

                if (result == null || result.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy khách hàng phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hiện mã lỗi và thông báo do server trả về (ví dụ 409 trùng số điện thoại)
        private static async Task ShowApiErrorAsync(HttpResponseMessage response, string title)
        {
            string message = await ReadMessageAsync(response);
            MessageBox.Show(
                $"{title}\n{message}\n(Mã lỗi: {(int)response.StatusCode} {response.ReasonPhrase})",
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static async Task<string> ReadMessageAsync(HttpResponseMessage response)
        {
            string body = await response.Content.ReadAsStringAsync();
            try
            {
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                    doc.RootElement.TryGetProperty("message", out var m))
                {
                    return m.GetString() ?? body;
                }
            }
            catch
            {
                // Nội dung không phải JSON thì dùng nguyên văn bên dưới
            }
            if (body.Length > 300) body = body.Substring(0, 300) + "...";
            return string.IsNullOrWhiteSpace(body) ? (response.ReasonPhrase ?? "Lỗi không xác định") : body;
        }

        // Chọn (bôi sáng) dòng có CustomerId tương ứng
        private void SelectRowById(int id)
        {
            foreach (DataGridViewRow row in dgvCustomers.Rows)
            {
                if (row.DataBoundItem is CustomerDto c && c.CustomerId == id)
                {
                    dgvCustomers.ClearSelection();
                    row.Selected = true;
                    dgvCustomers.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        // Xóa trắng các ô nhập liệu
        private void ClearInputs()
        {
            txtCustomerId.Text = string.Empty;
            txtCustomerName.Text = string.Empty;
            txtPhoneNumber.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
        }
    }

    // Lớp DTO trung gian tại Client hứng dữ liệu JSON trả về từ Server
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}