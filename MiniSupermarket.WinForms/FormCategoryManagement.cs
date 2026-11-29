using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        // Khởi tạo HttpClient tĩnh kết nối đến Web API (sửa lại port cho khớp launchSettings.json)
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7123/api/")
        };

        private readonly List<string> _missingControls = new();

        public FormCategoryManagement()
        {
            InitializeComponent();

            // ID do database tự tăng (IDENTITY) nên không cho nhập tay
            txtId.ReadOnly = true;
            txtId.TabStop = false;

            // Cấu hình bảng: chọn nguyên dòng, không cho sửa trực tiếp, không có dòng trống cuối bảng
            dgvCategories.AutoGenerateColumns = true;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.MultiSelect = false;
            dgvCategories.ReadOnly = true;
            dgvCategories.AllowUserToAddRows = false;

            WireEvents();
        }

        // Tự gắn sự kiện (gỡ trước rồi gắn lại để không bị gọi 2 lần nếu Designer đã gắn sẵn)
        private void WireEvents()
        {
            Load -= FormCategoryManagement_Load;
            Load += FormCategoryManagement_Load;

            dgvCategories.CellClick -= dgvCategories_CellClick;
            dgvCategories.CellClick += dgvCategories_CellClick;
            dgvCategories.SelectionChanged -= dgvCategories_SelectionChanged;
            dgvCategories.SelectionChanged += dgvCategories_SelectionChanged;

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

        // Sự kiện Form vừa mở: Tự động tải danh sách nhóm hàng lên bảng
        private async void FormCategoryManagement_Load(object? sender, EventArgs e)
        {
            if (_missingControls.Count > 0)
            {
                MessageBox.Show(
                    "Không tìm thấy các nút có tên: " + string.Join(", ", _missingControls) +
                    "\nHãy mở Designer, chọn từng nút, đổi dòng (Name) trong Properties cho đúng tên trên.",
                    "Thiếu control", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            await LoadDataAsync();
        }

        // Hàm gọi API GET lấy danh sách và đổ lên DataGridView
        private async Task LoadDataAsync()
        {
            try
            {
                var categories = await _client.GetFromJsonAsync<List<CategoryDto>>("categories");
                dgvCategories.DataSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút Tải lại dữ liệu
        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Đổ dữ liệu của đối tượng được chọn lên các ô nhập
        private void FillInputs(CategoryDto cat)
        {
            txtId.Text = cat.CategoryId.ToString();
            txtKeyword.Text = cat.CategoryName;                       // ô tên nhóm hàng
            txtCategoryName.Text = cat.Description ?? string.Empty;   // ô mô tả
        }

        // Click vào 1 dòng trên bảng
        private void dgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvCategories.Rows[e.RowIndex].DataBoundItem is CategoryDto cat)
            {
                FillInputs(cat);
            }
        }

        // Dùng phím mũi tên lên/xuống trên bảng cũng tự cập nhật các ô nhập
        private void dgvCategories_SelectionChanged(object? sender, EventArgs e)
        {
            if (!dgvCategories.Focused) return; // bỏ qua khi chương trình tự chọn dòng
            if (dgvCategories.CurrentRow?.DataBoundItem is CategoryDto cat)
            {
                FillInputs(cat);
            }
        }

        // Nút THÊM MỚI (POST)
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKeyword.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // KHÔNG gửi CategoryId: database tự sinh (IDENTITY)
            var newCat = new
            {
                CategoryName = txtKeyword.Text.Trim(),
                Description = txtCategoryName.Text.Trim()
            };

            try
            {
                var response = await _client.PostAsJsonAsync("categories", newCat);
                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response, "Thêm mới thất bại");
                    return;
                }

                int newId = 0;
                try
                {
                    var created = await response.Content.ReadFromJsonAsync<CategoryDto>();
                    if (created != null) newId = created.CategoryId;
                }
                catch
                {
                    // API không trả về đối tượng vừa tạo thì bỏ qua
                }

                await LoadDataAsync();
                ClearInputs();
                if (newId > 0) SelectRowById(newId);

                MessageBox.Show(
                    newId > 0 ? $"Thêm mới thành công! Mã nhóm hàng mới: {newId}" : "Thêm mới thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút CẬP NHẬT (PUT)
        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần sửa (click vào 1 dòng trong bảng)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtKeyword.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var updateCat = new
            {
                CategoryId = id,
                CategoryName = txtKeyword.Text.Trim(),
                Description = txtCategoryName.Text.Trim()
            };

            try
            {
                var response = await _client.PutAsJsonAsync($"categories/{id}", updateCat);
                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response, "Cập nhật thất bại");
                    return;
                }

                await LoadDataAsync();
                ClearInputs();
                SelectRowById(id);
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút XÓA (DELETE)
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần xóa (click vào 1 dòng trong bảng)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa nhóm hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var response = await _client.DeleteAsync($"categories/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response, "Xóa thất bại");
                    return;
                }

                await LoadDataAsync();
                ClearInputs();
                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút TÌM KIẾM (GET theo keyword)
        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtDescription.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadDataAsync();
                return;
            }

            try
            {
                var result = await _client.GetFromJsonAsync<List<CategoryDto>>($"categories/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCategories.DataSource = result;
            }
            catch (Exception)
            {
                MessageBox.Show("Không tìm thấy kết quả phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Hiện mã lỗi và nội dung lỗi do server trả về
        private static async Task ShowApiErrorAsync(HttpResponseMessage response, string title)
        {
            string body = await response.Content.ReadAsStringAsync();
            if (body.Length > 500) body = body.Substring(0, 500) + "...";
            MessageBox.Show(
                $"{title}\nMã lỗi: {(int)response.StatusCode} {response.ReasonPhrase}\n{body}",
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Chọn (bôi sáng) dòng có CategoryId tương ứng trong bảng
        private void SelectRowById(int id)
        {
            foreach (DataGridViewRow row in dgvCategories.Rows)
            {
                if (row.DataBoundItem is CategoryDto cat && cat.CategoryId == id)
                {
                    dgvCategories.ClearSelection();
                    row.Selected = true;
                    dgvCategories.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        // Xóa trắng ô nhập liệu
        private void ClearInputs()
        {
            txtId.Text = string.Empty;
            txtKeyword.Text = string.Empty;
            txtCategoryName.Text = string.Empty;
        }

        private void txtKeyword_TextChanged(object? sender, EventArgs e)
        {

        }
    }

    // Lớp DTO hứng dữ liệu JSON từ API
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}