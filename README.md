# SauceDemo.Exam.De06 — Đề 06: Checkout Form Validation

[![Automated Tests CI](https://github.com/ducnvtb02291-pixel/thi-/actions/workflows/tests.yml/badge.svg?branch=main)](https://github.com/ducnvtb02291-pixel/thi-/actions/workflows/tests.yml)

## 1. Giới thiệu
- **Môn học:** Kiểm thử nâng cao bằng AI (`KiemthunangcaobangAI`) — FPT Polytechnic
- **Mã đề:** `DE-06` — Kiểm thử Validation & Ca biên Form Checkout Step 1
- **Hệ thống kiểm thử:** `https://www.saucedemo.com/`
- **GitHub Repository (Public):** https://github.com/ducnvtb02291-pixel/thi-

### Danh sách 4 thành viên nhóm
| Thành viên | Tài khoản Git / Email | Nhiệm vụ chính | Nhánh / Pull Request |
|---|---|---|---|
| **Tâm** | `tam` (`tamnlctb02234@gmail.com`) | **Câu 1 & Câu 2:** Kiến trúc POM, locator `private` (`data-test`), tái cấu trúc `LegacyCheckoutValidationTests.cs` bỏ `Thread.Sleep` | `feat/pom-and-checkout-validation` (PR #4) |
| **Kha** | `khattttb022140-claudia` (`khattttb022140@gmail.com`) | **Câu 3:** Cấu hình `appsettings.json`, kiểm tra trình duyệt, mở rộng 7 test case JSON & `[TestCaseSource]` | `feat/cau-3-data-driven-config` (PR #1) |
| **Đức** | `ducnvtb02291-pixel` (`ducnvtb02291@gmail.com`) | **Câu 4, 6, 7 & 8:** Chạy song song `ParallelScope.Fixtures`, logging tiến trình, `.trx`, tự động chụp ảnh lỗi, CI/CD GitHub Actions & README | `feat/duc-cau4-parallel-logging` (PR #2), `ci/duc-cau7-github-actions` (PR #5) |
| **Vũ Hoàng** | `vũ hoàng` / `vuhktb02238h-svg` (`vuhktb02238h@gmail.com`) | **Câu 5:** Thẩm định AI (`AI_Audit_Report.md`) & sửa chuẩn `Tests/AI_Generated_Draft.cs` | `docs/ai-audit-readme` (PR #3) |

---

## 2. Công nghệ sử dụng
- **.NET 8 / C#**
- **NUnit 4** (`NUnit 4.2.2`, `NUnit3TestAdapter 4.6.0`, `NUnit.Analyzers 4.3.0`)
- **Selenium WebDriver 4** (`4.25.0`) + **Explicit Wait (`WebDriverWait`)** — không sử dụng `Thread.Sleep`
- **Microsoft.Extensions.Configuration** — đọc cấu hình từ `appsettings.json` và biến môi trường `HEADLESS`
- **GitHub Actions CI** — tự động build & chạy kiểm thử Chrome Headless, xuất artifact `.trx` và ảnh lỗi

---

## 3. Cấu trúc thư mục dự án
```text
SauceDemo.Exam.De06/
├── .github/
│   └── workflows/
│       └── tests.yml                              # Workflow CI/CD GitHub Actions (Chrome Headless)
├── Config/
│   └── TestSettings.cs                            # Đọc cấu hình từ appsettings.json & override HEADLESS
├── Pages/
│   ├── BasePage.cs                                # Hàm dùng chung kèm WebDriverWait tường minh
│   ├── LoginPage.cs                               # Trang đăng nhập
│   ├── InventoryPage.cs                           # Trang danh sách sản phẩm (/inventory.html)
│   ├── CartPage.cs                                # Trang giỏ hàng (/cart.html)
│   ├── CheckoutPage.cs                            # Trang checkout dùng cho Data-Driven
│   ├── CheckoutStepOnePage.cs                     # Trang Checkout Step 1 (/checkout-step-one.html)
│   └── CheckoutStepTwoPage.cs                     # Trang Checkout Step 2 (/checkout-step-two.html)
├── TestData/
│   ├── CheckoutValidationCase.cs                  # Model & hàm LoadCases() cho [TestCaseSource]
│   └── checkout_validation_cases.json             # 7 test case validation & ca biên
├── Tests/
│   ├── BaseTest.cs                                # Khởi tạo Chrome, logging tiến trình & chụp ảnh khi FAIL
│   ├── LegacyCheckoutValidationTests.cs           # Kiểm thử các luồng Checkout Step 1 (đã tái cấu trúc POM)
│   ├── CheckoutValidationDataDrivenTests.cs       # Kiểm thử hướng dữ liệu từ JSON
│   ├── ParallelLoggingTests.cs                    # Kiểm chứng chạy song song, logging & demo chụp ảnh lỗi
│   └── AI_Generated_Draft.cs                      # Code AI đã thẩm định & sửa chuẩn POM
├── screenshots/
│   ├── test-pass-3-runs.png                       # Ảnh minh chứng chạy xanh 3 lần liên tiếp
│   └── FAIL_DemoAutoScreenshotOnFailure_Explicit_20261219_115612_796.png
├── AI_Audit_Report.md                             # Báo cáo thẩm định & bắt lỗi AI (Câu 5)
├── AssemblyInfo.cs                                # Bật [assembly: Parallelizable(ParallelScope.Fixtures)]
├── appsettings.json                               # Cấu hình BaseUrl, Browser, Headless, TimeoutSeconds, WindowSize
└── SauceDemo.Exam.De06.csproj
```

---

## 4. Hướng dẫn chạy kiểm thử

### Cài đặt & Build
```bash
dotnet restore
dotnet build --configuration Release
```

### Chạy kiểm thử và xuất báo cáo `.trx`
```bash
dotnet test --no-build --configuration Release --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults --logger "console;verbosity=normal"
```

### Chạy chế độ Headless giống CI
**Windows (PowerShell):**
```powershell
$env:HEADLESS="true"
dotnet test --no-build --configuration Release --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults --logger "console;verbosity=normal"
```

**macOS / Linux (Bash):**
```bash
HEADLESS=true dotnet test --no-build --configuration Release --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults --logger "console;verbosity=normal"
```

### Chạy demo tự động chụp ảnh khi test FAIL
```powershell
$env:HEADLESS="true"
dotnet test --no-build --configuration Release --filter "FullyQualifiedName~DemoAutoScreenshotOnFailure_Explicit" --logger "trx;LogFileName=fail-demo.trx" --results-directory ./TestResults -- NUnit.ExplicitMode=Strict
```
Ảnh chụp lỗi được tự động lưu vào `screenshots/` và đính kèm trong file báo cáo `.trx` (`<ResultFiles>`).

---

## 5. Quản lý mã nguồn Git (Câu 6)
Dự án áp dụng mô hình Feature Branch + Pull Request + Conventional Commits (`feat:`, `ci:`, `docs:`) với sự tham gia của đủ 4 thành viên:
- **PR #3:** `docs/ai-audit-readme` → `main` (`docs: câu 5`)
- **PR #4:** `feat/pom-and-checkout-validation` → `main` (`feat(checkout): implement POM pages and refactor validation tests with WebDriverWait`)
- **PR #1:** `feat/cau-3-data-driven-config` → `main` (`feat: add data-driven checkout validation tests`)
- **PR #2:** `feat/duc-cau4-parallel-logging` → `main` (`feat: enable fixture parallel execution, progress logging, and failure screenshot capture`)
- **PR #5:** `ci/duc-cau7-github-actions` → `main` (`ci: complete GitHub Actions workflow with headless tests and artifact uploads`)

---

## 6. Kết quả & Ảnh minh họa

### Chạy ổn định 3 lần liên tiếp (18/18 Passed — Chrome Headless)
- **Run #1:** `Passed! - Failed: 0, Passed: 18, Skipped: 0, Total: 18, Duration: 33 s`
- **Run #2:** `Passed! - Failed: 0, Passed: 18, Skipped: 0, Total: 18, Duration: 28 s`
- **Run #3:** `Passed! - Failed: 0, Passed: 18, Skipped: 0, Total: 18, Duration: 25 s`

![Kết quả chạy xanh 3 lần liên tiếp](screenshots/test-pass-3-runs.png)

### Tự động chụp ảnh màn hình vào `screenshots/` khi test FAIL
![Ảnh tự động chụp khi test FAIL](screenshots/FAIL_DemoAutoScreenshotOnFailure_Explicit_20261219_115612_796.png)
