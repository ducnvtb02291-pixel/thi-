# BÁO CÁO THẨM ĐỊNH AI (Y7) — ĐỀ 06: Kiểm thử Validation & Ca biên Form Checkout Step 1

- **Nhóm:** Nhóm Đề 06 (4 thành viên)
- **Thành viên phụ trách chính (M4):** Thành viên 4 (AI Audit & Docs)
- **Nguyên tắc:** *AI soạn, người duyệt — mọi locator và assertion đều phải đối chiếu trên trang thật `https://www.saucedemo.com/`.*

---

## 1. Prompt đã sử dụng để sinh bộ Test Case
> *(Nguyên văn prompt nhóm đã nhập cho AI)*

```text
Hãy đóng vai QA Automation Engineer, sinh bộ test case kiểm thử Validation và ca biên cho Form Checkout Step 1 (First Name, Last Name, Postal Code, nút Continue, nút Cancel) trên trang https://www.saucedemo.com/ bằng .NET 8, NUnit 4 và Selenium WebDriver 4 theo chuẩn Page Object Model (không dùng Thread.Sleep).
```

## 2. Bảng chọn lọc Test Case (GIỮ / BỎ / SỬA)
> *(Ghi rõ lý do loại/sửa ít nhất **3 test case** sau khi đối chiếu trên trang thật)*

| STT | Tên Test Case AI đề xuất | Quyết định (GIỮ / BỎ / SỬA) | Lý do thẩm định |
|-----|---------------------------|-----------------------------|----------------|
| 1   | Bỏ trống cả 3 trường → hiển thị `Error: First Name is required` | **GIỮ** | Khớp hoàn toàn với hành vi validation và thứ tự ưu tiên lỗi trên `saucedemo.com`. |
| 2   | Nhập chữ vào Postal Code (VD: `"ABCDE"`) → báo lỗi sai định dạng số | **BỎ** | Kiểm chứng thực tế trên `saucedemo.com`: trường Postal Code không kiểm tra định dạng số, nhập chữ vẫn chuyển sang `checkout-step-two.html`. |
| 3   | Nhập First Name dài 100 ký tự → báo lỗi vượt độ dài tối đa | **BỎ** | Trang thật không giới hạn độ dài 100 ký tự; nhập chuỗi 100 ký tự vẫn hợp lệ và qua được Step 2. |
| 4   | Bỏ trống cả 3 trường → hiển thị `Error: Postal Code is required` | **SỬA** | AI đoán sai thứ tự ưu tiên lỗi; khi cả 3 ô đều rỗng, hệ thống luôn báo `Error: First Name is required` trước. |
| 5   | Bấm nút `Cancel` ở Checkout Step 1 → quay về giỏ hàng | **SỬA** | Bổ sung assertion kiểm tra sau khi quay lại `/cart.html` thì số lượng/sản phẩm trong giỏ vẫn được giữ nguyên. |

## 3. Biên bản Bắt lỗi AI (BẮT BUỘC — đối chiếu `Tests/AI_Generated_Draft.cs`)
> *(Các lỗi đã phát hiện trong `Tests/AI_Generated_Draft.cs`)*

| STT | Loại lỗi (Locator bịa / Thread.Sleep / Assert sai nghiệp vụ) | Đoạn code AI viết sai | Giải thích vì sao sai & Cách phát hiện trên trang thật | Cách nhóm đã sửa |
|-----|--------------------------------------------------------------|-----------------------|--------------------------------------------------------|------------------|
| 1   | Locator bịa | `driver.FindElement(By.Id("zip-code")).SendKeys("");` | Kiểm tra DevTools (F12) trên `checkout-step-one.html` không tồn tại `id="zip-code"`; locator thật là `id="postal-code"` (`[data-test='postalCode']`). | Đưa locator thật `[data-test='postalCode']` vào `private readonly By` trong Page Object. |
| 2   | `Thread.Sleep` | `Thread.Sleep(1000);` | Chờ cứng gây chậm bộ test, dễ flaky trên CI và vi phạm quy chuẩn Explicit Wait. | Xóa `Thread.Sleep`, thay bằng `WebDriverWait` trong `BasePage` (`WaitVisible`, `Click`, `GetText`). |
| 3   | Assert sai nghiệp vụ | `Assert.That(err, Does.Contain("Postal Code is required"));` | Khi bỏ trống cả 3 ô và bấm `Continue`, `saucedemo.com` kiểm tra theo thứ tự First Name → Last Name → Postal Code nên lỗi đầu tiên là `First Name is required`. | Sửa assertion thành `Does.Contain("First Name is required")` và viết lại test kế thừa `BaseTest` + dùng POM. |

## 4. Checklist thẩm định 6 điểm cho Code AI sinh ra
- [x] 1. Không còn `Thread.Sleep` trong toàn bộ dự án *(trong `AI_Generated_Draft.cs` đã xóa hoàn toàn)*.
- [x] 2. Mọi locator đều đã kiểm chứng tồn tại trên DevTools của `saucedemo.com` (ưu tiên `data-test` / `id`).
- [x] 3. Đúng chuẩn Page Object Model (locator để `private` trong Page, Test không gọi trực tiếp `By.*`).
- [x] 4. Assertion kiểm tra đúng nghiệp vụ thực tế (không assert lỏng lẻo hoặc bịa nội dung).
- [x] 5. Không hardcode URL/credentials/dữ liệu test (sử dụng cấu hình từ `appsettings.json` qua `BaseTest`).
- [x] 6. Chạy xanh ổn định trên Chrome Headless (`HEADLESS=true dotnet test`).
