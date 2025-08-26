# 🛍️ Student Management ASP.NET Core MVC

## 📋 Mô tả Project

Đây là một ứng dụng web ASP.NET Core MVC được phát triển để quản lý sinh viên, sản phẩm và danh mục sản phẩm. Project sử dụng Entity Framework Code First để quản lý cơ sở dữ liệu.

## 🚀 Công nghệ sử dụng

- **ASP.NET Core 8.0 MVC**
- **Entity Framework Core** (Code First)
- **Bootstrap 5** cho UI/UX
- **In-Memory Database** (có thể chuyển sang SQL Server)
- **Razor Views** với Layout và Partial Views

## 📦 Tính năng chính

### 👨‍🎓 Quản lý Sinh viên
- ✅ Xem danh sách sinh viên
- ✅ Thêm sinh viên mới
- ✅ Chỉnh sửa thông tin sinh viên
- ✅ Xóa sinh viên

### 🛒 Quản lý Sản phẩm
- ✅ Xem danh sách sản phẩm với thông tin danh mục
- ✅ Thêm sản phẩm mới với validation
- ✅ Chỉnh sửa thông tin sản phẩm
- ✅ Xóa sản phẩm
- ✅ Xem chi tiết sản phẩm
- ✅ Lọc sản phẩm theo danh mục

### 📂 Quản lý Danh mục
- ✅ Xem danh sách danh mục
- ✅ Thêm danh mục mới
- ✅ Chỉnh sửa danh mục
- ✅ Xóa danh mục (kiểm tra ràng buộc)

## 🏗️ Cấu trúc Project

```
StudentManagementAsp/
├── Controllers/
│   ├── HomeController.cs
│   ├── StudentsController.cs
│   ├── ProductsController.cs
│   └── CategoriesController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Models/
│   ├── Student.cs
│   ├── Product.cs
│   ├── Category.cs
│   └── ErrorViewModel.cs
├── Views/
│   ├── Shared/
│   ├── Home/
│   ├── Students/
│   ├── Products/
│   └── Categories/
└── wwwroot/
    ├── css/
    ├── js/
    └── lib/
```

## 🗃️ Database Schema

### Students
- Id (int, PK)
- Name (string, required)
- Age (int)
- Major (string)
- CreatedAt (DateTime)

### Categories
- CategoryId (int, PK)
- Name (string, required, max 100 chars)

### Products
- ProductId (int, PK)
- Name (string, required, max 200 chars)
- Price (decimal, 0-1,000,000)
- Description (string, optional, max 500 chars)
- CategoryId (int, FK)

## 🔧 Cài đặt và Chạy

### Yêu cầu hệ thống
- .NET 8.0 SDK
- Visual Studio 2022 hoặc VS Code
- Git

### Các bước cài đặt

1. **Clone repository:**
```bash
git clone https://github.com/YOUR_USERNAME/ctk46-lab02-asp-mvc.git
cd ctk46-lab02-asp-mvc
```

2. **Restore packages:**
```bash
dotnet restore
```

3. **Build project:**
```bash
dotnet build
```

4. **Chạy ứng dụng:**
```bash
dotnet run
```

5. **Truy cập ứng dụng:**
```
http://localhost:5151
```

## 📝 Seed Data

Ứng dụng tự động tạo dữ liệu mẫu khi khởi động:

### Categories:
- Điện tử
- Sách  
- Quần áo
- Thực phẩm

### Products:
- Laptop Dell XPS 13 (25,000,000 VNĐ)
- iPhone 15 Pro Max (35,000,000 VNĐ)
- Lập trình C# từ cơ bản đến nâng cao (250,000 VNĐ)
- Áo thun nam (150,000 VNĐ)

### Students:
- Nguyễn Văn An (20 tuổi, Công nghệ thông tin)
- Trần Thị Bình (21 tuổi, Khoa học máy tính)
- Lê Văn Cường (19 tuổi, Hệ thống thông tin)

## 🎯 Các Routes chính

| Route | Mô tả |
|-------|-------|
| `/` | Trang chủ |
| `/Students` | Quản lý sinh viên |
| `/Products` | Quản lý sản phẩm |
| `/Categories` | Quản lý danh mục |
| `/Products/GetByCategory/{id}` | Lọc sản phẩm theo danh mục |

## 🔍 Validation Rules

### Product:
- **Name**: Bắt buộc, tối đa 200 ký tự
- **Price**: Bắt buộc, từ 0 đến 1,000,000
- **Description**: Tùy chọn, tối đa 500 ký tự
- **CategoryId**: Bắt buộc

### Category:
- **Name**: Bắt buộc, tối đa 100 ký tự

## 🎨 UI/UX Features

- ✅ Responsive Bootstrap design
- ✅ Success/Error notifications
- ✅ Form validation với client-side và server-side
- ✅ Confirmation dialogs cho việc xóa
- ✅ Breadcrumb navigation
- ✅ Loading states
- ✅ Icon-based actions

## 🚀 Tính năng nâng cao

- ✅ Entity Framework Code First Migration
- ✅ Repository Pattern ready
- ✅ Dependency Injection
- ✅ Model Validation với Data Annotations
- ✅ Error Handling
- ✅ Clean Code Structure

## 👥 Tác giả

- **Sinh viên**: [Tên của bạn]
- **MSSV**: 2212402
- **Email**: 2212402@dlu.edu.vn
- **Lớp**: CTK46

## 📄 License

MIT License - Xem file [LICENSE](LICENSE) để biết thêm chi tiết.

---

⭐ **Nếu project này hữu ích cho bạn, hãy cho một star nhé!** ⭐
