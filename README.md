🚀 Cách sử dụng
1. Chuẩn bị

Cài .NET 6/7/8 SDK

Cài SQL Server (hoặc SQL Express)

Cài LM Studio: https://lmstudio.ai

2. Tải model trong LM Studio

Mở LM Studio → Models → chọn model hỗ trợ tiếng Việt (ví dụ: mistral-7b-instruct, nous-hermes-2-mistral-7b-dpo)

Nhấn Download rồi Start Server

Kiểm tra server: http://127.0.0.1:1234 phải hiện reachable

3. Chuẩn bị database

Tạo database ChatGPTApp trong SQL Server

Chạy file init.sql (trong thư mục Database) để tạo bảng Sessions và Messages

4. Cấu hình kết nối

Trong AppDbContext.cs, chỉnh lại chuỗi kết nối cho đúng:

optionsBuilder.UseSqlServer("Server=.;Database=ChatGPTApp;User Id=sa;Password=yourpassword;");

5. Chạy ứng dụng

Mở project trong Visual Studio

Nhấn F5 (Debug) hoặc Ctrl+F5 (Run)

Khi mở app:

Nhập server URL (vd: http://127.0.0.1:1234)

Nhập model name (vd: mistral-7b-instruct)

Nhập system prompt (vai trò trợ lý, vd: Bạn là trợ lý tài chính, hãy trả lời ngắn gọn.)

6. Chat

Danh sách hội thoại ở bên trái (New, Rename, Delete).

Chat bubble bên phải, Enter = gửi, Shift+Enter = xuống dòng.

Bot sẽ nhớ lịch sử hội thoại khi bạn mở lại.

🛠 Build ra file .exe

Trong Visual Studio: Build → Publish

Chọn Folder → build ra file .exe trong bin\Release\netX\publish

Copy cả thư mục sang máy khác (cần .NET Runtime hoặc publish self-contained).

📌 Ghi chú

Nếu model quá nặng, hãy chọn bản nhẹ hơn (Q4, Q5) để chạy mượt trên GPU/CPU.

Bot nhớ tối đa ~20 tin nhắn gần nhất (có thể chỉnh trong code historyLimit).