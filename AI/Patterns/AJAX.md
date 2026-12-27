# AJAX Pattern

Status: Draft
Version: 0.1
Last Review: 2026-09-28

---

## 1. هدف

این فایل الگوی استفاده از AJAX در پروژه های ASP.NET Core / Razor Pages را مشخص می کند.

در این پروژه ها AJAX فقط به معنی ارسال یک درخواست HTTP بدون Refresh صفحه نیست؛ بلکه یک الگوی کامل برای ارتباط بین:

* فرم یا کنترل HTML
* JavaScript
* Razor Page Handler
* Stored Procedure
* Partial View یا JSON
* و بخش مشخصی از صفحه

است.

هدف این Pattern این است که درخواست های AJAX در پروژه ها با ساختار، نام گذاری و رفتار مشابه پیاده سازی شوند.

---

# 2. اصول کلی

### MUST

* قبل از ایجاد روش جدید AJAX، الگوهای موجود پروژه بررسی شود.
* برای عملیات AJAX از همان الگوی `data-ajax-*` موجود در پروژه استفاده شود.
* URL مربوط به Handler به صورت واضح با `data-ajax-url` مشخص شود.
* محل قرارگیری نتیجه AJAX با `data-ajax-update` مشخص شود؛ در مواردی که پاسخ مستقیماً توسط JavaScript پردازش می شود، این مورد می تواند متفاوت باشد.
* Handler مربوط به AJAX باید مسئول آماده سازی نتیجه مورد نیاز View یا JavaScript باشد.
* منطق اصلی Database از طریق Stored Procedure انجام شود.
* عملیات حساس مانند ثبت، اصلاح و حذف در صورت نیاز دارای تأیید کاربر باشند.
* AJAX نباید صرفاً برای AJAX بودن استفاده شود؛ اگر Refresh صفحه ساده تر و مناسب تر است، از AJAX استفاده نشود.

### PREFERRED

* ساختار AJAX بین صفحات مختلف تا حد امکان یکسان باشد.
* از توابع JavaScript موجود پروژه برای Spinner، پیام، Confirm و عملیات DOM استفاده شود.
* درخواست های کوچک که فقط بخشی از صفحه را تغییر می دهند، فقط همان بخش را Update کنند.
* Viewهای AJAX تا حد امکان کوچک و مشخص باشند.
* از ایجاد Framework یا Abstraction جدید برای AJAX بدون نیاز واقعی خودداری شود.

### CONDITIONAL

* نوع پاسخ AJAX بر اساس هدف درخواست انتخاب شود.
* برای تولید HTML یا بخشی از UI از `PartialViewResult` استفاده شود.
* برای نتیجه ای که باید توسط JavaScript پردازش شود از `JsonResult` استفاده شود.
* در صورت وجود قرارداد خاص در پروژه، همان قرارداد بر روش عمومی ترجیح دارد.

---

# 3. AJAX Form

الگوی اصلی AJAX در پروژه استفاده از `form` با `data-ajax` است.

نمونه:

```html
<form method="get"
      data-ajax="true"
      data-ajax-method="get"
      data-ajax-begin="ModalFormSpinner('A', 'پذیرش کالا', 'چند لحظه صبر کنید');"
      data-ajax-url="?handler=FormSabtRepair"
      data-ajax-update="#MsgForm_A_MATN">

    <input type="submit"
           hidden
           id="FormSabtRepairBtn"
           name="Si"
           value="0" />

</form>
```

در این الگو:

* `data-ajax="true"` درخواست را AJAX می کند.
* `data-ajax-method` نوع HTTP Request را مشخص می کند.
* `data-ajax-url` Handler مقصد را مشخص می کند.
* `data-ajax-update` محل قرارگیری نتیجه را مشخص می کند.
* `data-ajax-begin` عملیاتی را که قبل از ارسال درخواست انجام می شود مشخص می کند.

---

# 4. استفاده از دکمه مخفی به عنوان Trigger

در برخی موارد دکمه ظاهری صفحه مستقیماً Submit کننده فرم نیست.

یک Submit مخفی برای AJAX ایجاد می شود:

```html
<input type="submit"
       hidden
       id="FormSabtRepairBtn"
       name="Si"
       value="0" />
```

و دکمه ظاهری با JavaScript آن را فعال می کند:

```javascript
ClickBtnSimpl('FormSabtRepairBtn', '0');
```

این الگو زمانی استفاده می شود که:

* ظاهر دکمه با Submit استاندارد متفاوت باشد.
* لازم باشد قبل از Submit عملیات JavaScript انجام شود.
* یک فرم AJAX دارای Trigger داخلی باشد.

نام دکمه ای که توسط JavaScript فعال می شود باید مشخص و قابل شناسایی باشد.

---

# 5. AJAX GET

برای دریافت فرم، لیست، اطلاعات یا بخشی از UI از GET استفاده می شود.

نمونه:

```html
<form method="get"
      data-ajax="true"
      data-ajax-method="get"
      data-ajax-url="?handler=SearchProductsPre"
      data-ajax-update="#ListProductSearchPre">
```

Handler:

```csharp
public async Task<IActionResult> OnGetSearchProductsPre(string Category)
{
    ...
}
```

GET معمولاً برای مواردی مانند:

* دریافت فرم
* جستجو
* دریافت لیست
* دریافت اطلاعات برای نمایش
* پر کردن Select
* دریافت Partial View

استفاده می شود.

---

# 6. AJAX POST

برای عملیاتی که باعث تغییر اطلاعات می شوند از POST استفاده شود.

نمونه:

```html
<form method="post"
      data-ajax-method="post"
      data-ajax="true"
      data-ajax-url="?handler=SabtRepair">
```

Handler:

```csharp
public async Task<IActionResult> OnPostSabtRepair(...)
{
    ...
}
```

POST معمولاً برای مواردی مانند:

* ثبت
* اصلاح
* حذف
* تغییر وضعیت
* سایر عملیات تغییر دهنده اطلاعات

استفاده می شود.

---

# 7. Handler

Handler باید درخواست AJAX را دریافت کرده، اعتبارسنجی های لازم را انجام دهد، اطلاعات مورد نیاز را از Database دریافت یا ذخیره کند و پاسخ مناسب را برگرداند.

نمونه:

```csharp
public async Task<IActionResult> OnGetSearchProductsPre(string Category)
{
    try
    {
        Params = new Dictionary<string, object>
        {
            { "@Act", "Y" },
            { "@Category", Category },
            { "@Filter", "" },
            { "@Sort", "A" },
        };

        ProcName = "dbo.Products_List";

        ListProducts = await DBS.GetReportAsync(ProcName, Params);

        ViewData["Switch"] = "ListProductCategory";
    }
    catch (Exception ex)
    {
        ...
    }

    return new PartialViewResult
    {
        ViewName = VU,
        ViewData = this.ViewData
    };
}
```

منطق Database در Handler مستقیماً پیاده سازی نمی شود و عملیات اصلی از طریق Stored Procedure انجام می شود.

---

# 8. PartialViewResult

وقتی نتیجه AJAX یک بخش HTML از صفحه است، `PartialViewResult` استفاده می شود.

نمونه:

```csharp
return new PartialViewResult
{
    ViewName = VU,
    ViewData = this.ViewData
};
```

نتیجه سپس در عنصر مشخص شده توسط:

```html
data-ajax-update="#..."
```

قرار می گیرد.

مثلاً:

```html
data-ajax-update="#ListProductSearchPre"
```

و نتیجه می تواند فقط شامل:

```html
<option>...</option>
```

باشد.

---

# 9. JSON Result

اگر نتیجه AJAX باید توسط JavaScript پردازش شود، می توان از `JsonResult` استفاده کرد.

نمونه:

```csharp
var SabtNewRES = await DBS.GetReportJsonAsync(ProcName, Params);

return new JsonResult(SabtNewRES);
```

این روش برای عملیات هایی مناسب است که نتیجه آنها قرار نیست مستقیماً به عنوان HTML در DOM قرار بگیرد و یک Callback JavaScript باید نتیجه را بررسی و پردازش کند.

---

# 10. ViewData["Switch"]

در پروژه، Viewهای مختلف AJAX یک Page می توانند در یک فایل View متمرکز قرار بگیرند.

Handler مشخص می کند کدام View باید Render شود:

```csharp
ViewData["Switch"] = "FormSabtRepair";
```

و در فایل View:

```cshtml
case "FormSabtRepair":
    ...
    break;
```

بنابراین ساختار کلی:

```text
Handler
   ↓
ViewData["Switch"]
   ↓
Page_View
   ↓
case
   ↓
HTML
```

است.

این روش برای جلوگیری از پراکندگی Viewهای کوچک یک Page استفاده می شود.

---

# 11. نام گذاری View و Switch

در پروژه هایی که از View متمرکز استفاده می کنند، باید ارتباط بین موارد زیر واضح باشد:

```text
Page
View
Switch
Handler
```

مثال:

```text
Page/Form URL: Repair
View: Repair_View
Switch: FormSabtRepair
Handler: OnGetFormSabtRepair
```

نام Switch باید هدف View را مشخص کند.

---

# 12. AJAX برای نمایش Modal

یکی از کاربردهای اصلی AJAX دریافت یک فرم کامل از Server و نمایش آن در Modal است.

الگو:

```text
Button
   ↓
Hidden Submit
   ↓
AJAX GET
   ↓
Handler
   ↓
PartialViewResult
   ↓
Switch
   ↓
Form HTML
   ↓
data-ajax-update
   ↓
Modal Container
```

مثال:

```html
data-ajax-url="?handler=FormSabtRepair"
data-ajax-update="#MsgForm_A_MATN"
```

در این حالت `#MsgForm_A_MATN` محل قرارگیری فرم برگشتی است و فرم می تواند به صورت Modal روی صفحه نمایش داده شود.

---

# 13. یک Handler برای Create و Edit

در صورت مشابه بودن ساختار فرم ثبت و اصلاح، می توان یک Handler و یک View را برای هر دو حالت استفاده کرد.

مثال:

```csharp
if (Si != "0")
{
    // دریافت اطلاعات موجود
}
```

قرارداد:

```text
Si = 0
    → ایجاد رکورد جدید

Si ≠ 0
    → ویرایش رکورد موجود
```

این روش از ایجاد View و Handlerهای تکراری جلوگیری می کند.

---

# 14. AJAX وابسته

یک فرم AJAX می تواند شامل AJAXهای دیگری باشد.

مثلاً:

```text
FormSabtRepair
       │
       ├── Category
       │      ↓
       │  SearchProductsPre
       │      ↓
       │  ListProductCategory
       │      ↓
       │  Product Select
       │
       └── SabtRepair
              ↓
          ثبت اطلاعات
```

نمونه:

```html
<select onchange="ClickBtnValue('SearchProductsBtn',this)">
```

و فرم AJAX مربوط به جستجوی کالا:

```html
<form method="get"
      data-ajax="true"
      data-ajax-method="get"
      data-ajax-url="?handler=SearchProductsPre"
      data-ajax-update="#ListProductSearchPre">
```

این الگو برای Selectهای وابسته مناسب است.

---

# 15. AJAX Confirmation

برای عملیات حساس، از `data-ajax-confirm` استفاده می شود.

مثال:

```html
data-ajax-confirm="آیا قبض پذیرش کالا برای تعمیر ثبت شود؟"
data-ajax-Btn="SabtRepairBtn"
```

در این پروژه `data-ajax-confirm` رفتار استاندارد Browser Confirm را ندارد و توسط JavaScript داخلی پروژه مدیریت می شود.

---

# 16. ConfirmModal

هنگام وجود `data-ajax-confirm`، درخواست AJAX در اولین مرحله ارسال نمی شود.

JavaScript پیام را دریافت می کند:

```javascript
confirm = element.getAttribute("data-ajax-confirm");
```

سپس پیام در:

```html
<h5 id="ConfirmMsg"></h5>
```

قرار می گیرد.

نام Submit مورد نظر نیز در:

```html
<input type="hidden" id="ConfirmFormBtn" value="" />
```

ذخیره می شود.

سپس:

```javascript
SetTextMain('ConfirmMsg', confirm);
SetValueSimpl(
    'ConfirmFormBtn',
    element.getAttribute("data-ajax-Btn")
);

$('#ConfirmModal').css('display', 'flex');

return;
```

در نتیجه AJAX اصلی هنوز به Server ارسال نشده است.

---

# 17. تأیید دو مرحله ای

چرخه Confirm به این شکل است:

```text
Submit
  ↓
data-ajax-confirm
  ↓
ConfirmModal
  ↓
┌───────────────┐
│               │
بلی             خیر
│               │
↓               ↓
Submit مجدد     لغو
│
↓
AJAX واقعی
```

برای مثال:

```html
data-ajax-Btn="SabtRepairBtn"
```

باعث می شود نام دکمه:

```text
SabtRepairBtn
```

در `ConfirmFormBtn` ذخیره شود.

با انتخاب «بلی»:

```javascript
ClickBtn(EleValue('ConfirmFormBtn'));
```

همان Submit دوباره اجرا می شود.

---

# 18. CheckConfirm

متغیر `CheckConfirm` State داخلی سیستم Confirm است.

در هنگام نمایش Confirm:

```javascript
CheckConfirm = false;
```

و AJAX متوقف می شود.

پس از لغو:

```javascript
function SetConfirm()
{
    CheckConfirm = true;
    SetValueSimpl('ConfirmFormBtn', '');
}
```

در نتیجه State برای درخواست بعدی آماده می شود.

این مکانیزم باید هنگام تغییر سیستم Confirm با دقت بررسی شود؛ زیرا رفتار Submit مجدد و جلوگیری از باز شدن دوباره Confirm به این State وابسته است.

---

# 19. Begin / Complete

برای عملیات قبل و بعد از AJAX از Callbackهای `data-ajax-*` استفاده می شود.

مثال:

```html
data-ajax-begin="SpinnerShowForm('چند لحظه صبر کنید');"
data-ajax-complete="SabtRepairComplet_15"
```

یا:

```html
data-ajax-begin="SelectWait('ListProductSearchPre', 'چند لحظه صبر کنید');"
data-ajax-complete="CheckErrorSelect('ListProductSearchPre');"
```

### Begin

برای مواردی مانند:

* نمایش Spinner
* غیرفعال کردن موقت UI
* نمایش حالت انتظار

استفاده می شود.

### Complete

برای مواردی مانند:

* بررسی نتیجه
* مدیریت خطا
* به روزرسانی UI
* پایان حالت انتظار

استفاده می شود.

توابع موجود پروژه باید تا حد امکان استفاده شوند و برای یک رفتار تکراری تابع جدید ساخته نشود.

---

# 20. Confirm برای عملیات حساس

برای عملیات هایی مانند:

* ثبت
* اصلاح
* حذف
* تغییرات مهم

در صورت نیاز از Confirm استفاده شود.

نمونه:

```html
data-ajax-confirm="آیا قبض پذیرش کالا اصلاح شود؟"
```

Confirm باید قبل از ارسال واقعی درخواست انجام شود.

---

# 21. Authentication و Security

AJAX نیز مانند درخواست عادی باید احراز هویت و اعتبار Session/Token را رعایت کند.

برای عملیات حساس، Handler باید اعتبار کاربر را بررسی کند.

نمونه:

```csharp
if (!await DBS.CheckToken(
    Center.TrimTxt(Request.Cookies["Sarmad.ir"]),
    userInfo))
{
    return RedirectToPage("/LoginFast");
}
```

AJAX بودن درخواست نباید باعث شود کنترل های امنیتی حذف شوند.

---

# 22. Error Handling

الگوی موجود پروژه برای خطاها باید حفظ شود.

نمونه:

```csharp
catch (Exception ex)
{
    ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(
        ProcName,
        Params,
        Center.GetUserId(Request.Cookies["Sarmad.ir"]),
        FormId,
        MethodBase.GetCurrentMethod().Name,
        ex.Message);

    ViewData["ERRRes"] = ex.Message;
    ViewData["Switch"] = "Error";
    VU = "_CommonView";
}
```

در صورت خطا، نتیجه مناسب برای JavaScript یا View بر اساس نوع AJAX برگردانده شود.

---

# 23. Database

AJAX نباید محل اجرای منطق اصلی Business باشد.

الگوی معمول:

```text
AJAX Handler
     ↓
Params
     ↓
DBS
     ↓
Stored Procedure
     ↓
Database
```

مثال:

```csharp
Params = new Dictionary<string, object>
{
    { "@Category", Category },
    { "@Filter", "" },
    { "@Sort", "A" },
};

ProcName = "dbo.Products_List";

ListProducts = await DBS.GetReportAsync(ProcName, Params);
```

---

# 24. Update فقط بخش مورد نیاز

اگر AJAX فقط بخشی از UI را تغییر می دهد، نباید کل صفحه Refresh شود.

مثلاً برای Select کالا:

```html
data-ajax-update="#ListProductSearchPre"
```

و Server فقط:

```html
<option>...</option>
```

برمی گرداند.

این روش باعث کاهش حجم پاسخ و حفظ وضعیت سایر بخش های صفحه می شود.

---

# 25. JavaScript و AJAX

JavaScript مسئول کنترل رفتار Client است، اما منطق اصلی Business نباید به Client منتقل شود.

JavaScript می تواند مسئول موارد زیر باشد:

* Trigger کردن Submit
* نمایش Modal
* نمایش Spinner
* Confirm
* تغییر DOM
* پردازش JSON
* کنترل وضعیت ظاهری UI

اما اعتبارسنجی نهایی و منطق اصلی باید در Server/Database انجام شود.

---

# 26. الگوی کلی عملیات AJAX

الگوی معمول پروژه:

```text
HTML
  ↓
data-ajax-*
  ↓
JavaScript
  ↓
Razor Page Handler
  ↓
Authentication / Validation
  ↓
DBS
  ↓
Stored Procedure
  ↓
Result
  ↓
PartialViewResult / JsonResult
  ↓
JavaScript / data-ajax-update
  ↓
UI
```

---

# 27. MUST

* AJAX موجود قبل از ایجاد AJAX جدید بررسی شود.
* از `data-ajax="true"` در الگوی استاندارد پروژه استفاده شود.
* Handler مشخص و قابل تشخیص باشد.
* عملیات Database از طریق Stored Procedure انجام شود.
* پاسخ بر اساس هدف درخواست انتخاب شود.
* برای Partial HTML از `PartialViewResult` استفاده شود.
* برای نتیجه قابل پردازش توسط JavaScript از `JsonResult` استفاده شود.
* `data-ajax-update` فقط به بخش مورد نیاز صفحه اشاره کند.
* عملیات حساس در صورت نیاز Confirm داشته باشند.
* Confirm قبل از ارسال واقعی درخواست انجام شود.
* Authentication و کنترل Token در عملیات حساس حذف نشود.
* Error Handling الگوی موجود پروژه را رعایت کند.

---

# 28. PREFERRED

* از Patternهای موجود پروژه استفاده شود.
* از توابع JavaScript موجود برای رفتارهای تکراری استفاده شود.
* فرم های Create/Edit مشابه در صورت امکان از Handler و View مشترک استفاده کنند.
* Viewهای کوچک AJAX در صورت استفاده از معماری Switch در همان Page_View قرار گیرند.
* AJAXهای وابسته مانند Category → Product از همین الگو پیروی کنند.
* پاسخ AJAX تا حد امکان کوچک و متناسب با مقصد باشد.

---

# 29. CONDITIONAL

* استفاده از `PartialViewResult` یا `JsonResult` بر اساس نیاز UI انتخاب شود.
* استفاده از Confirm بر اساس حساسیت عملیات تعیین شود.
* استفاده از AJAX در صورتی انجام شود که تجربه کاربری یا ساختار صفحه از آن سود ببرد.
* برای عملیات ساده ای که نیاز به AJAX ندارند، از AJAX صرفاً برای جلوگیری از Refresh استفاده نشود.
* ایجاد Pattern جدید فقط زمانی انجام شود که Pattern موجود پاسخگوی نیاز نباشد.

---

# 30. Checklist

قبل از ایجاد یا تغییر AJAX بررسی شود:

* [ ] آیا نمونه مشابه در پروژه وجود دارد؟
* [ ] GET است یا POST؟
* [ ] Handler مشخص است؟
* [ ] `data-ajax-url` صحیح است؟
* [ ] `data-ajax-update` مقصد درستی دارد؟
* [ ] پاسخ باید HTML باشد یا JSON؟
* [ ] آیا نیاز به `data-ajax-begin` وجود دارد؟
* [ ] آیا نیاز به `data-ajax-success` وجود دارد؟
* [ ] آیا نیاز به `data-ajax-complete` وجود دارد؟
* [ ] آیا عملیات نیاز به Confirm دارد؟
* [ ] اگر Confirm دارد، `data-ajax-Btn` صحیح است؟
* [ ] آیا Authentication/Token باید بررسی شود؟
* [ ] آیا Database از طریق Stored Procedure فراخوانی می شود؟
* [ ] آیا فقط بخش مورد نیاز صفحه Update می شود؟
* [ ] آیا Error Handling مطابق Pattern پروژه است؟
* [ ] آیا JavaScript موجود می تواند این کار را انجام دهد و نیازی به تابع جدید نیست؟

---

# 31. Priority

در صورت تعارض:

1. Security و اعتبارسنجی Server
2. Rules عمومی پروژه
3. قراردادهای قطعی AJAX
4. Patternهای پروژه
5. Pattern عمومی AJAX
6. سادگی و کمترین تغییر
7. بهبودهای اختیاری

---

# 32. Final Principle

AJAX در این پروژه ها یک تکنیک جدا از معماری نیست.

الگوی مطلوب این است:

```text
Simple UI
    ↓
Simple AJAX
    ↓
Clear Handler
    ↓
Stored Procedure
    ↓
Small Result
    ↓
Targeted UI Update
```

و اصل مهم:

> **تا زمانی که یک Pattern موجود و قابل استفاده است، Pattern جدید ایجاد نکن.**

---

## Review

این فایل Draft است و پس از استفاده در چند درخواست واقعی باید بازبینی شود.

مواردی که ممکن است در نسخه های بعدی دقیق تر شوند:

* قرارداد کامل توابع JavaScript مربوط به AJAX
* `data-ajax-Btn`
* رفتار کامل `CheckConfirm`
* قرارداد JSON Response
* استاندارد Success / Error Response
* الگوی Refresh جدول ها
* الگوی AJAX داخل Modal
* الگوی Delete
* الگوی Upload
* الگوی Pagination و Search
