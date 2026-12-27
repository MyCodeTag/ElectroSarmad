# RazorPage Pattern

Status: Draft  
Version: 0.3  
Last Review: 2026-11-25

---

## 1. Goal

Razor Page در معماری پروژه نقش **پل ارتباطی بین Client و Database** را دارد.

جریان کلی:

```text
Browser
   ↓
Razor Page
   ↓
DBS
   ↓
Stored Procedure
   ↓
SQL Server
```

Razor Page مسئول دریافت درخواست، کنترل شرایط لازم، آماده سازی پارامترها، فراخوانی `DBS` و تحویل نتیجه مناسب به Client است.

Business Logic اصلی و اعتبارسنجی قواعد داده در Stored Procedure قرار دارد.

---

## 2. General Principles

* Razor Page باید ساده و مستقیم باشد.
* از ایجاد لایه های اضافی بدون نیاز واقعی خودداری شود.
* عملیات Database از طریق کلاس مرکزی `DBS` انجام شود.
* SQL مستقیم داخل Razor Page نوشته نشود.
* Stored Procedure لایه اصلی Database و Business Logic است.
* Data معمولاً با `DataTable` و `DataRow` دریافت می شود.
* Handler فقط اطلاعات مورد نیاز درخواست را دریافت و آماده کند.
* اطلاعات غیرضروری در Load اولیه صفحه دریافت نشوند.
* الگوهای موجود پروژه قبل از ایجاد الگوی جدید بررسی شوند.
* تغییرات باید حداقل و سازگار با ساختار موجود باشند.

---

## 3. Architecture

ساختار عمومی:

```text
Client
  ↓
Razor Page Handler
  ↓
DBS
  ↓
Stored Procedure
  ↓
SQL Server
```

در سمت برگشت:

```text
SQL Server
  ↓
DBS
  ↓
Handler
  ↓
PartialView / JSON / Content / File Link
  ↓
Client
```

Razor Page نباید به یک Business Layer مستقل و پیچیده تبدیل شود.

---

## 4. Initial Page Load

در `OnGet` یا Handler اولیه، فقط اطلاعات ضروری برای نمایش اولیه صفحه دریافت شود.

برای مثال:

* ساختار و اطلاعات ضروری فرم
* تاریخ روز
* گزینه های اولیه مورد نیاز
* شناسه یا شماره جدید مورد نیاز

اطلاعات وابسته به انتخاب کاربر یا اطلاعات سنگین، در صورت امکان بعداً و به صورت AJAX دریافت شوند.

اصل:

> Initial Load باید سریع و حداقلی باشد.

مثال:

```csharp
ViewData["Today"] = await DBS.Emruzasync();
```

در صورت نیاز:

```csharp
ListCategories = await DBS.GetReportAsync(
    "dbo.Categories_List",
    Params);
```

اطلاعاتی که فقط بعد از انتخاب کاربر لازم هستند، در Load اولیه دریافت نشوند.

---

## 5. Handler

## 5.1 Handler Naming

نام Handlerها بر اساس نوع کاری که انجام می دهند انتخاب شود.
### Form

`Form` معمولاً در ابتدای نام Handler قرار می گیرد، وقتی نتیجه، فرم ثبت یا ویرایش باشد که در Modal یا ناحیه مشخص نمایش داده می شود.

مثال:

```text
FormSabtRepair
```

### Report

`Report` معمولاً برای Handlerهای دریافت گزارش جدولی استفاده می شود؛ اما الزام نیست.

به دلیل اینکه بعضی فرم ها چندین تب و گزارش دارند، وجود `Report` در تمام Handlerهای گزارش ضروری نیست.

### Chap

`Chap` برای Handlerهای مربوط به خروجی چاپ یا فایل استفاده می شود.

مقادیر نوع خروجی در قرارداد فعلی:

```text
CHAP
PDF
XLS
```

### سایر نام ها

برای Prefixهایی مانند `Search`، `Action` و موارد مشابه، قانون سختی تعریف نشده است.

اصل:

> Convention واقعی پروژه بر قانون مصنوعی و بیش ازحد سخت ترجیح دارد.

## 5.2 مدیریت خطا در Handlerها

تمام متدهای Handler در PageModel باید داخل `try/catch` نوشته شوند.

هدف از این کار:
- جلوگیری از خروج کنترل نشده Exception از متد.
- ثبت خطا در سیستم با استفاده از `DBS.LogErrorSaveAsync`.
- هدایت کاربر به صفحه خطای عمومی پس از وقوع خطای غیرمنتظره.

الگوی استاندارد:

```csharp
try
{
    // Handler implementation
}
catch (Exception ex)
{
    await DBS.LogErrorSaveAsync(
        ProcName,
        Params,
        Center.GetUserId(Request.Cookies["User.Sarmad.ir"]),
        FormId,
        MethodBase.GetCurrentMethod().Name,
        ex.Message
    );

    return RedirectToPage("/Khata", new { returnUrl = Url.PageLink() });
}
```

نکات الزامی:

- تمام کدهای اجرایی Handler، از جمله بررسی Token و اجرای Stored Procedure، باید داخل `try` قرار بگیرند.
- در صورت وقوع Exception، خطا باید با `LogErrorSaveAsync` ثبت شود.
- پس از ثبت خطا، کاربر به صفحه `/Khata` هدایت شود.
- خطاهای قابل پیش بینی و تجاری نباید با Exception مدیریت شوند؛ این موارد باید با پیام مناسب و خروجی متناسب با نوع درخواست (JSON یا PartialView) برگردانده شوند.
- استفاده از `try/catch` فقط برای Handlerها الزامی است و نباید بدون ضرورت به تمام متدهای داخلی و کمکی تعمیم داده شود.
- در متدهای جدید، نام متغیرهای `ProcName` و `Params` مطابق الگوی موجود پروژه حفظ شود تا اطلاعات اجرای Stored Procedure هنگام ثبت خطا در دسترس باشند.

---

## 6. Client → Handler Parameters

### GET

پارامترهای GET معمولاً از کنترل های داخل Form ارسال می شوند.

`name` کنترل، نام پارامتری است که به Handler ارسال می شود.

مثال:

```html
<input type="submit"
       id="SearchProductsBtn"
       name="Category"
       hidden />
```

Handler:

```csharp
public async Task<PartialViewResult> OnGetSearchProductsPre(
    string Category)
```

### Hidden Submit

در AJAX GETهای وابسته به انتخاب کاربر، می توان مقدار انتخاب شده را روی یک Submit مخفی قرار داد و همان Submit را اجرا کرد.

مثال:

```html
<select onchange="ClickBtnValue('SearchProductsBtn',this)">
```

و:

```html
<input type="submit"
       id="SearchProductsBtn"
       name="Category"
       hidden />
```

این الگو در پروژه برای Searchهای وابسته به انتخاب کاربر استفاده می شود.

---

## 7. POST Parameters

در POST، روش معمول این است که پارامترها از کنترل های همان Form ارسال شوند.

مثال:

```html
<input name="Si" />
<input name="Description" />
<input name="Amount" />
```

Handler:

```csharp
public async Task<JsonResult> OnPostSabtRepair(
    string Si,
    string Description,
    string Amount)
```

استفاده از مقادیر خارج از Form در موارد خاص انجام می شود.

دو روش رایج:

### روش اول

در زمان تغییر مقدار، یک Hidden داخل Form پر شود.

### روش دوم

در `data-ajax-begin` یا تابعی که قبل از Submit اجرا می شود، مقدار لازم از کنترل خارج از Form خوانده و در Form قرار گیرد.

اصل:

> Form مرجع اصلی داده های ارسالی به Handler است؛ JavaScript فقط در موارد خاص داده های خارج از Form را وارد چرخه ارسال می کند.

در درخواست های POST، Anti-Forgery Token نیز باید مطابق تنظیمات Razor Pages ارسال و در سمت Server اعتبارسنجی شود.

---

## 8. Client Is Not Trusted

هر داده ای که از Client ارسال می شود، به جز هویت استخراج شده از مکانیزم احراز هویت معتبر، باید قابل تغییر توسط کاربر در نظر گرفته شود.

پارامترهای زیر قابل اعتماد فرض نشوند:

```text
Id
Si
Amount
Price
Status
AccountId
UserId
...
```

مقادیر ارسالی باید در سمت Server و Database کنترل و اعتبارسنجی شوند.

اعتبارسنجی اصلی قواعد داده و Business Logic در Stored Procedure انجام می شود.

مثال:

```sql
IF ISNULL(@Nq,0)=0
BEGIN
    SELECT
        'notOK' AS success,
        N'مقدار کالا را بنویسید' AS message;

    RETURN;
END
```

مواردی مانند احراز هویت، دسترسی به فرم، اعتبار درخواست و کنترل های امنیتی لازم نیز باید در سمت Server انجام شوند.

اصل:

> اعتبارسنجی Client برای تجربه کاربری است و جایگزین اعتبارسنجی Server نیست.

---

## 9. User Identity

برای درخواست هایی که به هویت کاربر وابسته هستند، اطلاعات کاربر باید از مکانیزم احراز هویت معتبر پروژه دریافت شود.

در پروژه هایی که اطلاعات کاربر در Cookie نگهداری می شود، می توان از توابع اختصاصی پروژه برای استخراج اطلاعات استفاده کرد.

مثال مفهومی:

```csharp
var userId = Center.GetUserId(userCookie);
```

یا:

```csharp
var userInfo = Center.GetUserData(userCookie);
```

نام Cookie، روش اعتبارسنجی و توابع استخراج اطلاعات باید از پیاده سازی واقعی همان پروژه گرفته شوند.

صرف وجود مقدار UserId در یک Cookie به معنی معتبر بودن هویت کاربر نیست.

UserId مورد استفاده در عملیات حساس نباید از یک Input عادی Client دریافت شود.

---

## 10. Authentication and Token

نیاز به Authentication بر اساس ماهیت درخواست و قرارداد امنیتی پروژه تعیین می شود.

در پروژه هایی که برای عملیات حساس از Token استفاده می کنند، اعتبار Token باید قبل از اجرای عملیات کنترل شود.

جریان عمومی:

```text
Request
   ↓
Token Validation
   ↓
Authenticated User
   ↓
Sensitive Operation
```

متد بررسی Token و نحوه دریافت اطلاعات کاربر باید مطابق پیاده سازی واقعی پروژه باشد.

در صورت استفاده از `CheckToken`، اطلاعات واقعی کاربر باید از منبع معتبر احراز هویت دریافت شود.

مواردی مانند UserId، UserName، FullName، Kind و وضعیت فعال بودن کاربر، در صورت وجود در قرارداد پروژه، می توانند در UserInfo قرار بگیرند.

---

## 11. Token Expiration

در پروژه هایی که اعتبار Token در Database کنترل می شود، زمان انقضای Token باید مطابق قرارداد همان پروژه بررسی شود.

اگر با هر درخواست معتبر، زمان اعتبار Token تمدید می شود، این رفتار باید در مستندات اختصاصی پروژه مشخص باشد.

AI نباید بدون بررسی Source Code فرض کند:

* Token چه مدت اعتبار دارد.
* آیا در هر درخواست تمدید می شود.
* زمان انقضا در کدام جدول یا فیلد نگهداری می شود.
* تمدید Token در چه شرایطی انجام می شود.

---

## 12. Authentication Rules

نیاز به احراز هویت بر اساس ماهیت درخواست تعیین می شود، نه صرفاً نوع GET یا POST.

### گزارش مستقل از User

اگر گزارش وابسته به کاربر نباشد و اطلاعات آن عمومی باشد، لزوماً نیاز به دریافت UserId ندارد.

### گزارش وابسته به User

در صورت نیاز، UserId باید از مکانیزم هویت معتبر پروژه دریافت شود.

### گزارش حساس

برای اطلاعات حساس، هویت کاربر باید مطابق مکانیزم امنیتی پروژه کنترل شود.

### فرم عملیاتی

قبل از نمایش یا اجرای عملیات، کنترل های دسترسی و احراز هویت مورد نیاز انجام شوند.

اصل:

> GET بودن یک درخواست به معنی عمومی بودن آن نیست و POST بودن نیز به تنهایی امنیت ایجاد نمی کند.

---

## 13. Form-Based Access

در پروژه هایی که مدل دسترسی بر اساس Form تعریف شده است، دسترسی کاربر به فرم مبنای مجاز بودن استفاده از آن فرم است.

در این مدل، دسترسی به یک Form به معنی دسترسی به امکانات همان Form است و برای عملیات داخلی آن سطح دسترسی مجزایی تعریف نشده است.

AI نباید بدون وجود چنین قراردادی، Role یا Permission جدیدی برای عملیات داخلی فرم ایجاد کند.

قواعد واقعی دسترسی باید از مستندات اختصاصی و Source Code پروژه بررسی شوند.

---

## 14. DBS

تمام عملیات Database از طریق کلاس مرکزی `DBS` انجام شود.

Razor Page مسئول موارد زیر است:

* تعیین Procedure
* ساخت Parameters
* فراخوانی `DBS`
* دریافت نتیجه
* آماده سازی Response

مثال:

```csharp
Params = new Dictionary<string, object>
{
    { "@Category", Category }
};

ProcName = "dbo.Products_List";

ListData = await DBS.GetReportAsync(
    ProcName,
    Params);
```

از روش های Database Access خارج از قرارداد پروژه استفاده نشود.

---

## 15. Stored Procedures

Stored Procedure لایه اصلی Database و Business Logic است.

Razor Page نباید منطق SQL پیچیده را در خود نگه دارد.

موارد زیر عمدتاً در Stored Procedure قرار می گیرند:

* Query
* Validation قواعد داده
* Business Rules
* Data Modification
* محاسبات و کنترل های اصلی داده

کنترل های لازم برای اعتبار درخواست، Authentication و Access در سمت Server نیز باید انجام شوند.

---

## 16. DataTable / DataRow

روش معمول دریافت داده در پروژه هایی که از این قرارداد استفاده می کنند:

```csharp
DataTable
```

و دسترسی به رکورد:

```csharp
DataRow
```

است.

مثال:

```csharp
foreach (DataRow item in ListData.Rows)
{
    ...
}
```

از ایجاد Modelهای غیرضروری فقط برای انتقال داده ساده خودداری شود.

اگر بخش موجود پروژه از ساختار داده دیگری استفاده می کند، همان قرارداد موجود حفظ شود.

---

## 17. ViewData["Switch"]

در پروژه هایی که از قرارداد Switch استفاده می کنند، برای تشخیص نوع Partial یا View مورد نیاز می توان از:

```csharp
ViewData["Switch"]
```

استفاده کرد.

مثال:

```csharp
ViewData["Switch"] = "FormSabtRepair";
```

در صورت نیاز، View بر اساس این مقدار یا قرارداد موجود پروژه انتخاب می شود.

این روش الزام عمومی Razor Pages نیست و فقط در پروژه هایی استفاده شود که چنین الگویی در آن ها پیاده سازی شده است.

---

## 18. PartialViewResult

`PartialViewResult` زمانی استفاده شود که Server باید بخشی از UI را تولید کند.

موارد رایج:

* فرم داخل Modal
* محتوای یک ناحیه مشخص
* Search Result
* جدول
* گزارش
* لیست وابسته به انتخاب کاربر
* Partial Viewهای AJAX

جریان معمول:

```text
AJAX
  ↓
Handler
  ↓
PartialViewResult
  ↓
data-ajax-update
  ↓
DOM
```

---

## 19. JsonResult

`JsonResult` زمانی استفاده شود که Handler باید چند مقدار داده ای را برای JavaScript برگرداند.

در پروژه معمولاً یک Row یا Record با فیلدهای مورد نیاز Client به JSON تبدیل می شود.

مثال:

```sql
SELECT
    'OK' AS success,
    N'قبض با موفقیت ثبت شد' AS message,
    @Id AS id;
```

Client داده را دریافت و بر اساس فیلدها تصمیم گیری می کند.

نمونه:

```javascript
function ProcessResult(RES)
{
    const JS = RES.responseJSON;

    if (JS.success == "OK")
    {
        ...
    }
}
```

نوع واقعی Response باید با قرارداد Callback و رفتار کتابخانه AJAX پروژه هماهنگ باشد.

اگر Response از قبل به Object تبدیل شده است، نباید دوباره `JSON.parse` روی آن اجرا شود.

اصل:

> JsonResult در این پروژه یک بسته داده برای JavaScript است، نه فقط یک Message.

---

## 20. AJAX Complete

`data-ajax-complete` نقطه معمول پردازش پایان درخواست AJAX در Client است.

مثال:

```html
data-ajax-complete="SabtRepairComplet_15"
```

و:

```javascript
SabtRepairComplet_15 = function (RES)
{
    ...
}
```

JavaScript می تواند:

* JSON را بررسی کند.
* Message مناسب را نمایش دهد.
* Modal را ببندد.
* Spinner را ببندد.
* Id برگشتی را استفاده کند.
* عملیات بعدی مانند چاپ را اجرا کند.

نکته مهم:

`data-ajax-complete` بعد از پایان درخواست، چه موفق و چه ناموفق، اجرا می شود.

برای تشخیص موفقیت یا خطا باید Response و وضعیت درخواست بررسی شود.

---

## 21. Content

`Content` برای زمانی استفاده شود که فقط یک مقدار ساده، متن یا Message مورد نیاز است.

مثال:

```csharp
return Content("OK");
```

اگر چند مقدار مرتبط باید برگردند، `JsonResult` انتخاب مناسب تری است.

---

## 22. Result Type Selection

به صورت کلی:

```text
PartialViewResult → UI / Partial
JsonResult        → چند مقدار برای JavaScript
Content           → یک مقدار یا Message
File              → خروجی مستقیم فایل، در صورت تعریف Pattern
```

انتخاب Result باید بر اساس نیاز واقعی Client و قرارداد موجود پروژه باشد.

---

## 23. Error Handling

در Handlerهایی که عملیات چندمرحله ای یا نیازمند مدیریت خطا دارند، عملیات اصلی می تواند داخل `try/catch` قرار گیرد.

در صورت خطا:

* خطا مطابق الگوی پروژه Log شود.
* Response مناسب برای Client آماده شود.
* در صورت نیاز View یا Partial خطا نمایش داده شود.
* جزئیات فنی و اطلاعات حساس Exception مستقیماً به کاربر نمایش داده نشود.

نمونه مفهومی:

```csharp
catch (Exception ex)
{
    // Log error according to project convention

    // Prepare a suitable response
}
```

روش Logging، نام متدها و View مربوط به نمایش خطا باید از پیاده سازی واقعی پروژه گرفته شود.

از ایجاد `try/catch` غیرضروری که صرفاً خطا را پنهان می کند خودداری شود.

---

## 24. Report Loading

برای گزارش ها، Handler پارامترهای انتخاب شده توسط کاربر را جمع آوری کرده و Stored Procedure گزارش را اجرا می کند.

مثال:

```csharp
Params = new Dictionary<string, object>
{
    { "@UserId", userId },
    { "@ToDate", ToDate },
    { "@CashMin", CashMin.ClearComma() },
    { "@CashMax", CashMax.ClearComma() },
    { "@BuildingId", BuildingId },
    { "@FloorId", FloorId },
    { "@UnitNumber", UnitNumber },
    { "@PersonName", PersonName },
    { "@SitCode", SitCode },
    { "@Responsibility", Responsibility },
    { "@BedBes", BedBes },
    { "@Sort", Sort }
};

ProcName = "dbo.FinancialEvents_ReportBedehkaran";

ListData = await DBS.GetReportAsync(
    ProcName,
    Params);
```

پارامترها و نام Procedure باید مطابق ساختار واقعی پروژه باشند.

---

## 25. ComText and Report Output

در پروژه هایی که از `ComText` برای نگهداری دستور گزارش استفاده می کنند، متن دستور می تواند هنگام اجرای گزارش ساخته شود.

مثال:

```csharp
ViewData["ComText"] =
    Center.CommandText(ProcName, Params);
```

این اطلاعات ممکن است برای ساخت خروجی بعدی مورد استفاده قرار گیرد.

### Security

اگر `ComText` از Client دریافت شود، نباید معتبر فرض شود.

اجرای مستقیم SQL Command دریافت شده از Client می تواند ریسک امنیتی ایجاد کند.

روش ترجیحی این است که:

```text
Report Parameters
   ↓
Server
   ↓
Validate Parameters
   ↓
Rebuild Report Command
   ↓
Execute
```

یا از یک شناسه و Context سمت Server برای شناسایی گزارش استفاده شود.

اگر پروژه فعلاً از انتقال `ComText` استفاده می کند، این رفتار باید به عنوان یک Technical Review Item شناخته شود، نه یک الگوی امنیتی پیشنهادی.

---

## 26. PDF / Excel / CHAP

روش تولید فایل باید مطابق قرارداد واقعی پروژه باشد.

در الگویی که فایل مستقیماً در Response اصلی نمایش داده نمی شود، جریان به این صورت است:

```text
Report
  ↓
Report Parameters / ComText
  ↓
Execute Report
  ↓
Build File on Server
  ↓
Save File
  ↓
Return File Link
  ↓
<a href="...">
```

نوع خروجی در قرارداد فعلی می تواند با مقادیر زیر مشخص شود:

```text
CHAP
PDF
XLS
```

یک Handler می تواند براساس نوع خروجی، فایل مناسب را تولید کند.

---

## 27. Same Data Source for Report Outputs

HTML Report و خروجی های PDF/Excel باید تا حد امکان از همان Stored Procedure و همان پارامترهای گزارش استفاده کنند.

جریان:

```text
Report Request
   ↓
Stored Procedure
   ↓
DataTable
   ↓
HTML Report
```

و:

```text
PDF/XLS Request
   ↓
Same Report Parameters
   ↓
Same Stored Procedure
   ↓
DataTable
   ↓
PDF/XLS
```

این کار از ایجاد Query مستقل و متفاوت برای هر خروجی جلوگیری می کند.

---

## 28. Pagination

اگر قرارداد فعلی پروژه Pagination ندارد، گزارش معمولاً به صورت کامل با `DataTable` دریافت می شود.

Pagination فقط در صورت ایجاد مشکل واقعی مانند موارد زیر بررسی شود:

* فشار زیاد روی SQL Server
* مصرف بالای حافظه
* زمان پاسخ غیرقابل قبول
* حجم بسیار زیاد داده

اصل:

> تا زمانی که مشکل واقعی وجود ندارد، Pagination به معماری تحمیل نشود.

---

## 29. Form + AJAX Flow

یک فرم AJAX معمولی می تواند چنین ساختاری داشته باشد:

```html
<form method="post"
      data-ajax="true"
      data-ajax-method="post"
      data-ajax-confirm="..."
      data-ajax-Btn="SabtRepairBtn"
      data-ajax-begin="SpinnerShowForm('چند لحظه صبر کنید');"
      data-ajax-url="?handler=SabtRepair"
      data-ajax-complete="SabtRepairComplet_15">
```

جریان:

```text
Form
 ↓
AJAX Submit
 ↓
Handler
 ↓
Authentication / Access Check
 ↓
Prepare Parameters
 ↓
DBS
 ↓
Stored Procedure
 ↓
Response
 ↓
data-ajax-complete
 ↓
JavaScript
 ↓
UI Update
```

جزئیات Attributeها و Callbackها باید با AJAX Pattern و قرارداد واقعی پروژه هماهنگ باشند.

---

## 30. Dynamic / Dependent Forms

اطلاعات وابسته به انتخاب کاربر بهتر است بعد از انتخاب دریافت شوند.

مثال:

```text
FormSabtRepair
   ↓
Load Categories
   ↓
User selects Category
   ↓
SearchProductsPre
   ↓
Load Products
```

این الگو باعث می شود Initial Load فرم فقط اطلاعات لازم برای شروع کار را دریافت کند.

---

## 31. Shared Layout

Layout مسئول عناصر مشترک برنامه است:

* Header
* Footer
* Menu
* Modalهای عمومی
* Spinner
* ابزارهای عمومی
* Scriptها و CSSهای مشترک
* اجزای قابل استفاده مجدد

اطلاعات اختصاصی یک فرم یا گزارش، تا حد امکان در Handler همان صفحه آماده شود و بدون دلیل به Layout منتقل نشود.

---

## 32. Client / Server / Database Responsibility

### Client

مسئول:

* نمایش UI
* گرفتن انتخاب کاربر
* اجرای AJAX
* نمایش Loading/Spinner
* پردازش Response
* تغییر DOM
* نمایش Message
* اجرای عملیات UI بعدی

### Razor Page

مسئول:

* دریافت Request
* Authentication و Access Check مورد نیاز
* کنترل اعتبار اولیه درخواست
* ساخت Parameters
* فراخوانی `DBS`
* انتخاب Result Type
* آماده سازی ViewData
* دریافت Data از Database

### SQL / Stored Procedure

مسئول:

* Query
* Validation قواعد داده
* Business Rules
* Data Modification
* محاسبات و کنترل های اصلی داده

---

## 33. Razor Page Is Not Business Logic Layer

از قرار دادن Business Logic پیچیده داخل Handler خودداری شود.

به جای:

```text
Razor Page
  ↓
منطق پیچیده
  ↓
چندین شرط Database
  ↓
محاسبات
```

ترجیح:

```text
Razor Page
  ↓
Parameters
  ↓
DBS
  ↓
Stored Procedure
  ↓
Result
```

Handler باید بیشتر نقش Orchestrator بین Client و Database را داشته باشد.

---

## 34. Standard Display Handler

الگوی عمومی:

```csharp
public async Task<IActionResult> OnGetExample(string Si)
{
    try
    {
        // Prepare required data

        Params = new Dictionary<string, object>
        {
            { "@Si", Si }
        };

        ProcName = "dbo.Example_Info";

        RowData = await DBS.GetReportRowAsync(
            ProcName,
            Params);
    }
    catch (Exception ex)
    {
        // Log error according to project convention
    }

    return new PartialViewResult
    {
        ViewName = VU,
        ViewData = this.ViewData
    };
}
```

این فقط الگوی عمومی است و باید با ساختار واقعی هر فرم تطبیق داده شود.

---

## 35. Standard Mutation Handler

برای عملیات ثبت، ویرایش و حذف:

```text
Request
  ↓
Validate Request
  ↓
Authentication / Access Check
  ↓
Prepare Parameters
  ↓
DBS
  ↓
Stored Procedure
  ↓
JsonResult / Result
```

برای عملیات حساس، کنترل Token مطابق قرارداد امنیتی پروژه انجام شود.

Validation اصلی قواعد داده در Stored Procedure باقی بماند.

---

## 36. Record-Based JSON

وقتی نتیجه عملیات شامل چند مقدار است، بهتر است یک Record/Row شامل فیلدهای مورد نیاز Client برگردد.

مثال:

```text
success
message
id
...
```

JavaScript بر اساس آن تصمیم می گیرد.

این روش از Responseهای متعدد جلوگیری کرده و قرارداد Client/Server را ساده نگه می دارد.

---

## 37. File Generation

برای PDF و Excel:

1. پارامترهای گزارش مشخص شوند.
2. Query گزارش اجرا شود.
3. Data مورد نیاز دریافت شود.
4. فایل روی Server ساخته شود.
5. فایل ذخیره شود.
6. Client مسیر فایل را دریافت کند یا از مسیر آماده استفاده کند.
7. کاربر با `<a href>` به فایل دسترسی پیدا کند.

نحوه ارائه فایل به Browser باید مطابق قرارداد فعلی پروژه باشد.

اگر قرار است فایل مستقیماً در Response برگردانده شود، رفتار آن باید با یک Pattern مشخص تعریف شود.

---

## 38. Performance Philosophy

* Initial Load سبک نگه داشته شود.
* اطلاعات وابسته به انتخاب کاربر به صورت On-Demand دریافت شوند.
* Pagination فعلاً الزامی نیست.
* گزارش سنگین به خودی خود دلیل کافی برای محدود کردن Client نیست؛ مشکل واقعی باید بررسی شود.
* قبل از اضافه کردن Cache، Pagination، Service Layer یا Abstraction جدید، وجود نیاز واقعی بررسی شود.
* Performance براساس حجم واقعی داده، زمان اجرا و رفتار سیستم ارزیابی شود.

---

## 39. Security Philosophy

امنیت بر اساس چند کنترل مکمل انجام می شود:

```text
Request Validation
   ↓
Authentication
   ↓
Form Access Check
   ↓
Server-side Validation
   ↓
Stored Procedure Validation
   ↓
Database Business Rules
```

Client قابل اعتماد فرض نمی شود.

UserId و سایر اطلاعات هویتی حساس باید از منبع معتبر احراز هویت دریافت شوند.

GET یا POST بودن درخواست به تنهایی تعیین کننده امنیت آن نیست.

---

## 40. What Razor Page Should Not Do

Razor Page نباید:

* SQL پیچیده را مستقیماً اجرا کند.
* جای Stored Procedure را بگیرد.
* Business Logic پیچیده را در Handler پیاده سازی کند.
* Validation اصلی Business را فقط به Client واگذار کند.
* Role/Permission جدیدی برای هر Handler اختراع کند.
* برای هر عملیات Model یا Service جدید بدون نیاز واقعی ایجاد کند.
* تمام داده های ممکن را در Initial Load دریافت کند.
* به دلیل احتمال نیاز در آینده، معماری پیچیده ایجاد کند.
* اطلاعات حساس Exception را مستقیماً به Client نمایش دهد.
* SQL Command دریافت شده از Client را بدون اعتبارسنجی و کنترل امنیتی اجرا کند.

---

## 41. AI Working Rules

هنگام تولید یا تغییر Razor Page:

1. ابتدا Handlerها و Viewهای موجود بررسی شوند.
2. Patternهای فعلی همان پروژه حفظ شوند.
3. نام گذاری موجود رعایت شود.
4. از `DBS` برای Database استفاده شود.
5. Stored Procedure به عنوان لایه اصلی Database استفاده شود.
6. DataTable/DataRow در صورت هماهنگی با کد موجود حفظ شود.
7. Authentication فقط در سطح مورد نیاز درخواست اعمال شود.
8. Token برای عملیات حساس، مطابق قرارداد پروژه، بررسی شود.
9. پارامترهای Client معتبر فرض نشوند.
10. Anti-Forgery در POST مطابق تنظیمات پروژه رعایت شود.
11. Validation اصلی قواعد داده در SQL باقی بماند.
12. Result Type بر اساس نیاز Client انتخاب شود.
13. از Abstraction جدید بدون نیاز واقعی اجتناب شود.
14. نام Cookie، Token، Handler، View و متدهای اختصاصی از روی Source Code بررسی شوند و حدس زده نشوند.

---

## 42. MUST

* Database Access از طریق `DBS`.
* استفاده از Stored Procedure برای عملیات اصلی Database.
* عدم اعتماد به داده های Client.
* اعتبارسنجی Server-side درخواست.
* Validation اصلی قواعد داده در SQL.
* بررسی Authentication و Access در سطح مورد نیاز.
* بررسی Token برای عملیات حساس، مطابق قرارداد پروژه.
* استخراج UserId حساس از هویت معتبر.
* رعایت Anti-Forgery در POST مطابق تنظیمات پروژه.
* حفظ الگوی AJAX موجود پروژه.
* استفاده از Result Type متناسب با نیاز Client.
* Initial Load فقط شامل داده های ضروری باشد.

---

## 43. PREFERRED

* استفاده از `Form` برای فرم های Modal.
* استفاده از `Report` برای گزارش های جدولی در مواردی که نام گذاری را شفاف تر می کند.
* استفاده از `Chap` برای خروجی های `CHAP/PDF/XLS` در صورت وجود این قرارداد.
* استفاده از Hidden Submit برای AJAX GETهای وابسته به انتخاب کاربر.
* دریافت JSON به صورت یک Record شامل همه مقادیر مورد نیاز Client.
* استفاده مشترک از Query گزارش برای HTML/PDF/XLS.
* دریافت اطلاعات وابسته به انتخاب کاربر به صورت On-Demand.
* حفظ Context فرم هنگام ورود مجدد، در پروژه هایی که چنین مکانیزمی دارند.

---

## 44. CONDITIONAL

موارد زیر فقط در صورت نیاز واقعی بررسی شوند:

* Pagination
* محدودیت حجم گزارش
* Cache
* Service Layer جدید
* Abstraction اضافی
* Permission در سطح Operation
* Query جداگانه برای PDF/Excel
* معماری جدید برای مدیریت خروجی فایل
* جایگزین کردن `ComText` با شناسه یا Context سمت Server
* تغییر مکانیزم Authentication یا Token

---

## 45. Checklist

قبل از نهایی کردن یک Razor Page یا Handler:

### Handler

* نام Handler واضح است؟
* نوع Handler با قرارداد پروژه هماهنگ است؟
* GET/POST درست انتخاب شده؟
* پارامترها به درستی دریافت می شوند؟

### Authentication

* آیا این عملیات به Authentication نیاز دارد؟
* آیا دسترسی کاربر به Form بررسی شده؟
* اگر عملیات حساس است، Token مطابق قرارداد پروژه بررسی شده؟
* UserId از منبع معتبر گرفته شده؟

### Security

* آیا پارامترهای Client قابل تغییر در نظر گرفته شده اند؟
* اعتبار درخواست در Server کنترل شده؟
* Anti-Forgery در POST رعایت شده؟
* اطلاعات حساس Exception به Client نمایش داده نمی شوند؟

### Database

* از `DBS` استفاده شده؟
* Stored Procedure مناسب انتخاب شده؟
* Parameters کامل و صحیح هستند؟
* Validation اصلی قواعد داده در SQL انجام می شود؟

### Response

* PartialView لازم است؟
* JSON لازم است؟
* Content کافی است؟
* خروجی فایل باید روی Server ساخته شود؟
* قرارداد Response با JavaScript هماهنگ است؟

### Performance

* Initial Load بیش از حد سنگین نیست؟
* اطلاعات On-Demand قابل جداسازی است؟
* Pagination واقعاً لازم است یا هنوز نه؟

### UI

* `data-ajax-update` صحیح است؟
* `data-ajax-complete` نتیجه را درست پردازش می کند؟
* رفتار خطا و Authentication در AJAX صحیح است؟
* Context فرم در صورت نیاز حفظ می شود؟

---

## 46. Priority

در صورت تعارض:

```text
1. Security
2. Data Correctness
3. Existing Project Contract
4. Simplicity
5. Performance
6. Readability
7. Refactoring
8. Abstraction
```

Performance یا Abstraction نباید بدون نیاز واقعی باعث پیچیده شدن ساختار شوند.

---

## 47. Final Principle

Razor Page باید یک لایه ساده و قابل فهم بین UI و Database باشد.

```text
Client
  ↓
Razor Page
  ↓
DBS
  ↓
Stored Procedure
  ↓
SQL Server
```

Razor Page باید درخواست را درست دریافت کند، اعتبار و هویت لازم را بررسی کند، پارامترهای مناسب را آماده کند، نتیجه را از Database بگیرد و آن را در قالب مناسب به Client برگرداند.

Business Logic و Validation اصلی قواعد داده در SQL باقی بماند.

> **Razor Page باید تا حد امکان یک پل ساده، مستقیم و قابل پیش بینی بین Client و Database باقی بماند.**

---

## 48. Review / Future Refinement

این Pattern بعد از استفاده در چند درخواست واقعی بازبینی شود.

مواردی که در آینده ممکن است نیاز به Refinement داشته باشند:

* استاندارد دقیق تر برای نام Handlerها
* استانداردهای بیشتر برای Responseهای JSON
* روش امن تر برای نگهداری و بازسازی `ComText`
* مدیریت گزارش های بسیار بزرگ
* الگوی استانداردتر تولید فایل
* بررسی نیاز واقعی به Permissionهای سطح پایین در صورت تغییر معماری پروژه
* بررسی و یکسان سازی مستندات Authentication در پروژه های مختلف