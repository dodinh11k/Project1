# Tính năng Quên Mật Khẩu - Phiên bản đơn giản

## ✅ Đã hoàn thành
Tính năng quên mật khẩu đã được thêm vào ứng dụng **KHÔNG CẦN** thay đổi database!

## 🔧 Cách hoạt động
- **Token lưu trong memory** thay vì database
- **Tự động dọn dẹp** token hết hạn
- **Bảo mật cao** với token ngẫu nhiên
- **Thời hạn 1 giờ** cho mỗi token

## 📧 Cấu hình Email
Chỉ cần cập nhật thông tin email trong `EmailService.cs`:

```csharp
private readonly string _smtpUsername = "your-email@gmail.com";
private readonly string _smtpPassword = "your-app-password";
private readonly string _fromEmail = "your-email@gmail.com";
```

## 🚀 Cách sử dụng

### 1. Người dùng quên mật khẩu
1. Vào `/Auth/Login`
2. Nhấp "Bạn quên mật khẩu?"
3. Nhập email → Nhận email reset

### 2. Đặt lại mật khẩu
1. Nhấp link trong email
2. Nhập mật khẩu mới (tối thiểu 6 ký tự)
3. Đăng nhập với mật khẩu mới

## 🔒 Bảo mật
- ✅ Token có thời hạn 1 giờ
- ✅ Token được tạo ngẫu nhiên an toàn
- ✅ Mật khẩu được hash SHA256
- ✅ Token bị xóa sau khi sử dụng
- ✅ Tự động dọn dẹp token hết hạn

## 📝 Lưu ý
- **Không cần thay đổi database**
- **Token lưu trong memory** (sẽ mất khi restart server)
- **Phù hợp cho development và production nhỏ**
- **Có thể nâng cấp lên Redis sau này nếu cần**

## 🎯 Tính năng
- ✅ Giao diện đẹp mắt
- ✅ Responsive design
- ✅ Password strength indicator
- ✅ Validation mạnh
- ✅ Auto-hide alerts
- ✅ Vietnamese language support
