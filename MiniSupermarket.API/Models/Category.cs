namespace MiniSupermarket.API.Models
{
    // Thực thể Nhóm hàng
    public class Category
    {
        public int CategoryId { get; set; }                       // Khóa chính
        public string CategoryName { get; set; } = string.Empty;  // Bắt buộc
        public string? Description { get; set; }                  // Có thể trống
    }
}