ToDoList Backend

Backend API cho ứng dụng **ToDoList** được viết bằng **ASP.NET Core Web API** và **Entity Framework Core**.  
API hỗ trợ CRUD công việc (Todo) và trả về dữ liệu theo cấu trúc chuẩn hóa (DTO) gồm: `success`, `data`, `message`, `error`.

---

## Công nghệ: 
- [.NET 7/8](https://dotnet.microsoft.com/)
- [ASP.NET Core Web API](https://learn.microsoft.com/aspnet/core/web-api)
- [Entity Framework Core](https://learn.microsoft.com/ef/core/)
- [SQL Server](https://www.microsoft.com/sql-server)
- [Swagger / OpenAPI](https://swagger.io/)

## Cấu trúc dự án

ToDoList/
│── Controllers/
│ └── TodoController.cs
│── Models/
│ └── Todo.cs
│── Data/
│ └── AppDbContext.cs
│── Dtos/
│ └── ApiResponse.cs
│── Program.cs
│── appsettings.json
│── ToDoList.csproj


## Chạy migrations và tạo bảng bằng code first:
dotnet ef migrations add InitialCreate
dotnet ef database update

## Chạy ứng dụng:
dotnet run

## API Endpoints:
Todo
Method	Endpoint	Mô tả
GET	/api/todo	Lấy danh sách Todos
GET	/api/todo/{id}	Lấy Todo theo Id
POST	/api/todo	Tạo mới Todo
PUT	/api/todo/{id}	Cập nhật Todo
DELETE	/api/todo/{id}	Xóa Todo

## Mọi API Endpoint đều tuân thủ quy tắc sau:
{
  "success": true,
  "data": {},
  "message": "Thành công",
  "error": null
}
