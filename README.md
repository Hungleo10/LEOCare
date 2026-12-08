# LEOCare Web — Hệ thống quản lý phòng khám

LEOCare Web là đồ án xây dựng ứng dụng quản lý phòng khám trên nền tảng ASP.NET Web Forms. Dự án minh họa quy trình từ đặt lịch, xác nhận lịch hẹn, ghi nhận buổi khám và kê đơn đến tra cứu lịch sử khám, với giao diện riêng cho quản trị viên, bác sĩ và bệnh nhân.

**Website demo:** [Mở LEOCare Web](https://leo1212-001-site1.ctempurl.com/)

## Chức năng

| Vai trò | Chức năng đã triển khai |
| --- | --- |
| **Admin** | Xem tổng quan; quản lý tài khoản, bác sĩ, bệnh nhân, chuyên khoa, lịch làm việc, lịch hẹn, phiếu khám, thuốc, đơn thuốc, tin tức và liên hệ. |
| **Bác sĩ** | Xem tổng quan và lịch làm việc; quản lý lịch hẹn khám, buổi khám và phiếu khám; xem danh sách bệnh nhân thuộc phạm vi phụ trách; kê đơn và cập nhật hồ sơ cá nhân. |
| **Bệnh nhân** | Đăng ký tài khoản; tra cứu chuyên khoa và bác sĩ; đặt lịch, xem và quản lý lịch hẹn của mình; xem lịch sử khám và đơn thuốc đã hoàn tất; cập nhật hồ sơ cá nhân. |

Khách truy cập có thể xem thông tin phòng khám, danh mục chuyên khoa, danh sách bác sĩ, tin tức và trang liên hệ. Ứng dụng cũng có các luồng xác minh email và khôi phục tài khoản qua OTP cho bác sĩ và bệnh nhân.

### Chatbot LEOCare AI

LEOCare AI trả lời câu hỏi về cách sử dụng hệ thống, chuyên khoa và thông tin sức khỏe phổ thông. Tính năng gọi mô hình Gemini cần được cấu hình riêng. Chatbot không xác nhận lịch trống, chẩn đoán bệnh, kê đơn hay thay thế bác sĩ. Không nhập bệnh án hoặc dữ liệu cá nhân vào bản demo. Nếu nghi ngờ tình trạng cấp cứu, hãy gọi **115** tại Việt Nam hoặc đến cơ sở cấp cứu gần nhất; không chờ phản hồi từ chatbot.

## Công nghệ và kiến trúc

- **Ứng dụng:** C#, ASP.NET Web Forms, .NET Framework 4.7.2.
- **Giao diện:** HTML, CSS, JavaScript, Bootstrap và jQuery.
- **Dữ liệu:** Microsoft SQL Server, T-SQL và ADO.NET (`System.Data.SqlClient`).
- **Tích hợp:** Gemini API cho chatbot, SMTP cho email OTP. Mật khẩu tài khoản dùng PBKDF2-HMAC-SHA256.

Dự án tổ chức theo kiến trúc ba lớp. `QLPhongKham.Models` chứa các mô hình và DTO dùng chung.

```mermaid
flowchart LR
    Browser["Trình duyệt"] --> Web["Giao diện · ASP.NET Web Forms"]
    Web --> BLL["Nghiệp vụ · QLPhongKham.BLL"]
    BLL --> DAL["Truy cập dữ liệu · QLPhongKham.DAL"]
    DAL --> SQL["SQL Server · QLPhongKham_Demo"]
```

### Cấu trúc source

```text
.
├── QLPhongKham.slnx          # Solution Visual Studio
├── QLPhongKham/              # Web Forms, cấu hình, tài nguyên giao diện
│   ├── Admin/
│   ├── BacSi/
│   ├── Client/
│   ├── Services/
│   ├── Web.config
│   └── packages.config
├── QLPhongKham.BLL/          # Xử lý nghiệp vụ
├── QLPhongKham.DAL/          # Truy vấn và cập nhật SQL Server
├── QLPhongKham.Models/       # Mô hình và DTO
├── Database/
│   ├── 01_CreateDatabase.sql
│   ├── 02_Schema.sql
│   └── 03_SeedDemo.sql
├── .gitignore
└── README.md
```

## Hướng dẫn dành cho người tải dự án

**Lộ trình nhanh:** Clone hoặc Download ZIP → mở `QLPhongKham.slnx` → Restore NuGet → chạy ba script SQL theo thứ tự → kiểm tra `Web.config` → Build và chạy project `QLPhongKham` bằng IIS Express. Xem [hướng dẫn từng bước](#cài-đặt-và-chạy-cục-bộ) bên dưới.

| Cấu hình trong `Web.config` | Khi nào cần chỉnh? |
| --- | --- |
| **Bắt buộc: kết nối SQL Server** | Connection string `QLPhongKham` phải trỏ tới instance SQL Server cục bộ chứa `QLPhongKham_Demo`. Nếu máy dùng `.\SQLEXPRESS` với xác thực Windows như mẫu, bạn có thể giữ nguyên. |
| **Tùy chọn: Gemini cho LEOCare AI** | Chỉ cần khi muốn chatbot gọi Gemini. Cấu hình mã model và cung cấp API key riêng qua biến môi trường hoặc `Web.config`. |
| **Tùy chọn: SMTP và khóa OTP** | Cần cấu hình cả hai nếu muốn dùng các luồng xác minh email hoặc khôi phục tài khoản qua OTP. Có thể để trống khi chỉ đăng nhập bằng tài khoản demo và trải nghiệm các chức năng không cần gửi email. |

Bạn **không cần sửa mã nguồn hoặc tự viết lệnh `INSERT`**. Ba script SQL tạo và nạp `QLPhongKham_Demo` với **14 bảng**, đầy đủ khóa, ràng buộc và chỉ mục, cùng **105 bản ghi đã làm sạch**. Sau khi cài, dùng các [tài khoản demo](#tài-khoản-demo) để đăng nhập.

Bản GitHub dùng database, tài khoản và cấu hình dịch vụ riêng; dữ liệu mẫu và một số hình ảnh khác với website online. Khi chạy theo cấu hình cục bộ, các thao tác trên bản tải về chỉ ghi vào database demo của bạn, không đồng bộ và không ảnh hưởng website online.

## Cài đặt và chạy cục bộ

### 1. Chuẩn bị môi trường

| Thành phần | Yêu cầu |
| --- | --- |
| Hệ điều hành | Windows |
| IDE | Visual Studio hỗ trợ `.slnx`, có workload **ASP.NET and web development**, NuGet và IIS Express |
| Bộ công cụ .NET | **.NET Framework 4.7.2 Developer Pack** (gồm Targeting Pack) |
| Cơ sở dữ liệu | SQL Server 2022 hoặc mới hơn (có thể dùng Express); SSMS hoặc trình chạy T-SQL tương đương |
| Quyền SQL Server | Có quyền tạo database khi cài đặt; tài khoản Windows chạy ứng dụng có quyền truy cập và đọc/ghi database demo |

### 2. Lấy source và khôi phục NuGet

1. Trên trang GitHub của dự án, chọn **Code** và sao chép URL để `git clone <URL-repository>`. Nếu không dùng Git, chọn **Download ZIP** rồi giải nén.
2. Mở `QLPhongKham.slnx` bằng Visual Studio.
3. Trong **Solution Explorer**, nhấp chuột phải vào solution và chọn **Restore NuGet Packages**. Bản source dùng `packages.config`; thư mục `packages/` được khôi phục từ NuGet và không đi kèm gói.

### 3. Tạo database demo

Kết nối vào instance SQL Server **cục bộ** và chạy lần lượt:

| Thứ tự | Script | Database cần chọn trong cửa sổ truy vấn |
| --- | --- | --- |
| 1 | [`01_CreateDatabase.sql`](Database/01_CreateDatabase.sql) | `master`. Script tạo `QLPhongKham_Demo`, rồi dừng nếu tên này đã tồn tại. |
| 2 | [`02_Schema.sql`](Database/02_Schema.sql) | **`QLPhongKham_Demo`**. Script tạo bảng, khóa, ràng buộc và chỉ mục. |
| 3 | [`03_SeedDemo.sql`](Database/03_SeedDemo.sql) | **`QLPhongKham_Demo`**. Script chèn bộ dữ liệu giả lập và tài khoản demo. |

Trước khi chạy **02** và **03**, chọn `QLPhongKham_Demo` trong danh sách database của **từng cửa sổ truy vấn**. Chạy cả file và kiểm tra kết quả trước khi sang bước tiếp theo. Các script không tự xóa, ghi đè hoặc nạp lại database đã có dữ liệu.

Bộ database demo đã được cài đặt thành công với **14 bảng và 105 bản ghi**. Lịch làm việc, lịch hẹn, phiếu khám và đơn thuốc được tính tương đối theo ngày chạy seed.

### 4. Cấu hình `Web.config`

Mở [`QLPhongKham/Web.config`](QLPhongKham/Web.config) trong bản cục bộ. Giữ tên connection string là `QLPhongKham`; tên database đích là `QLPhongKham_Demo`.

```xml
<connectionStrings>
  <add name="QLPhongKham"
       connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=QLPhongKham_Demo;Integrated Security=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

Đổi `Data Source` nếu instance cục bộ có tên khác. Mẫu dùng xác thực Windows; không cần thêm tên người dùng hoặc mật khẩu SQL.

| Tích hợp | Cấu hình cục bộ |
| --- | --- |
| **Gemini API** | Đặt biến môi trường `GEMINI_API_KEY` cho tiến trình chạy ứng dụng. Nếu biến này trống, ứng dụng đọc `GeminiApiKey` trong `<appSettings>`. Điền thêm `GeminiModel` với mã model tương thích mà tài khoản API của bạn có quyền dùng. Nếu đổi biến môi trường, khởi động lại Visual Studio và IIS Express để nạp giá trị mới. |
| **SMTP** | Trong `<appSettings>`, đặt `SmtpHost`, `SmtpPort`, `SmtpEnableSsl`, `SmtpUserName`, `SmtpAppPassword`, `SmtpFromEmail` và `SmtpFromName` theo nhà cung cấp email. Dùng địa chỉ gửi đã được cấp quyền. |
| **Khóa OTP** | Sinh ngẫu nhiên ít nhất **32 byte** bằng bộ sinh số ngẫu nhiên mật mã, mã hóa Base64 chuẩn và đặt vào `OtpHmacKey` trong `<appSettings>`. Các luồng OTP qua email cần cả khóa này và SMTP hoạt động. |

Chỉ nhập giá trị thật trên máy chạy ứng dụng; không commit khóa API, thông tin SMTP hoặc khóa OTP. Cấu hình mặc định để trống các giá trị nhạy cảm.

### 5. Build và chạy

1. Chọn project Web **`QLPhongKham`** làm **Startup Project**.
2. Chọn **Build → Build Solution** (`Ctrl+Shift+B`).
3. Chọn cấu hình chạy **IIS Express**, nhấn `F5` để chạy kèm trình gỡ lỗi hoặc `Ctrl+F5` để chạy trực tiếp.
4. Mở trang đăng nhập và dùng một tài khoản đại diện bên dưới để xem giao diện theo vai trò.

## Tài khoản demo

Các tài khoản sau **chỉ dùng với `QLPhongKham_Demo` trên máy cục bộ**. Không dùng các mật khẩu mẫu cho hosting hoặc môi trường thật.

| Vai trò | Tên đăng nhập | Mật khẩu demo |
| --- | --- | --- |
| Admin | `demo_admin` | `LEOCare-Demo-Admin!26` |
| Bác sĩ | `demo_bacsi` | `LEOCare-Demo-BacSi!26` |
| Bệnh nhân | `demo_benhnhan` | `LEOCare-Demo-BenhNhan!26` |

## Giới hạn hiện tại

- Source dùng ASP.NET Web Forms trên .NET Framework và hướng dẫn chạy cục bộ dành cho Windows.
- Dữ liệu nghiệp vụ, hồ sơ và hình ảnh trong gói demo là dữ liệu minh họa hoặc đã được thay thế để phân phối. Giao diện và dữ liệu có thể khác website online. Các lịch mẫu được tính tại thời điểm cài đặt và không tự dịch ngày sau khi đã seed.
- Gemini và OTP qua email cần cấu hình dịch vụ bên ngoài; gói source không cung cấp thông tin xác thực cho các dịch vụ đó.
- Kết quả cài đặt database không đồng nghĩa với việc toàn bộ tính năng, tích hợp và kịch bản triển khai đã được kiểm thử. Đây là bản đồ án, không dùng làm hệ thống khám chữa bệnh thực tế.
