# JavaScript Coding Rules

> این فایل قوانین اختصاصی JavaScript برای پروژه های من است.
> هدف آن تعیین روش طراحی، نوشتن، اصلاح و نگهداری کد JavaScript است.
> قوانین عمومی `General.md` نیز باید رعایت شوند.

**Status:** Draft
**Version:** 0.1
**Last Review:** 2026-09-28

---

# 1. اصل کلی

JavaScript باید تا حد امکان:

* ساده
* مستقیم
* قابل فهم
* هماهنگ با ساختار موجود پروژه
* قابل نگهداری

باشد.

هدف، کمترین مقدار کد لازم برای انجام صحیح کار است.

### اصل:

> Do not write JavaScript that the project does not need.

---

# 2. قبل از نوشتن JavaScript

قبل از ایجاد Function یا Script جدید:

1. فایل های JavaScript موجود را بررسی کن.
2. Functionهای مشابه را پیدا کن.
3. Event Handlerهای مشابه را پیدا کن.
4. الگوی AJAX پروژه را بررسی کن.
5. Libraryهای موجود را بررسی کن.
6. CSS و HTML مرتبط را بررسی کن.

اگر قابلیت مشابهی وجود دارد، ابتدا استفاده مجدد یا توسعه همان را بررسی کن.

---

# 3. حفظ الگوی موجود پروژه

اگر پروژه از الگوی مشخصی برای JavaScript استفاده می کند، همان الگو باید حفظ شود.

موارد زیر نباید بدون دلیل تغییر کنند:

* ساختار Functionها
* نحوه Bind کردن Eventها
* نحوه ارسال AJAX
* نحوه دریافت Response
* نحوه نمایش پیام
* نحوه مدیریت Loading
* نحوه مدیریت Error
* نحوه کار با Modal
* نحوه کار با Form
* Naming

### اصل:

> Existing JavaScript Pattern First.

---

# 4. AJAX

در پروژه هایی که از AJAX استفاده می کنند، عملیات هایی که نیازی به Refresh کامل صفحه ندارند باید تا حد امکان بدون Refresh انجام شوند.

قبل از ایجاد AJAX جدید، الگوی AJAX موجود پروژه را بررسی کن.

الگوی زیر فقط نمونه مفهومی است:

```javascript
$.ajax({
    url: url,
    type: "POST",
    data: data,
    success: function (result) {
        // ...
    },
    error: function (xhr) {
        // ...
    }
});
```

ساختار واقعی باید مطابق پروژه باشد.

---

# 5. AJAX و Razor Pages

در پروژه های Razor Pages:

* Handlerهای موجود بررسی شوند.
* Route و URL واقعی پروژه بررسی شود.
* نحوه ارسال Form Data مطابق الگوی موجود باشد.
* نحوه دریافت Response مطابق قرارداد Backend باشد.
* از ایجاد Endpoint جدید بدون نیاز خودداری شود.

اگر پروژه از `data-ajax-*` یا Unobtrusive AJAX استفاده می کند، همان روش باید حفظ شود.

---

# 6. Page Refresh

در عملیات‌هایی که الگوی AJAX پروژه برای آن‌ها تعریف شده است، فقط بخش موردنیاز صفحه به‌روزرسانی شود. Refresh کامل صفحه فقط زمانی انجام شود که منطق عملیات یا ساختار موجود پروژه آن را لازم بداند.
هدف:

```text
User Action
    ↓
AJAX
    ↓
Server
    ↓
Response
    ↓
Update Required Part
```

به جای:

```text
User Action
    ↓
Full Page Reload
```

---

# 7. DOM

هنگام کار با DOM:

* Element موجود را پیدا و استفاده کن.
* Element جدید فقط در صورت نیاز ایجاد شود.
* از جستجوی مکرر یک Element در یک عملیات خودداری کن، اگر نگهداری Reference خوانایی یا Performance را بهتر می کند.
* Selectorها باید تا حد امکان مشخص و قابل فهم باشند.

از Selectorهای بسیار پیچیده بدون نیاز خودداری کن.

---

# 8. Event Handling

Event Handlerها باید:

* واضح باشند.
* مسئولیت مشخص داشته باشند.
* با ساختار HTML موجود هماهنگ باشند.

اگر Elementها به صورت Dynamic ایجاد می شوند، قبل از Bind کردن Event بررسی کن که Event Delegation مناسب تر است یا خیر.

Event Handlerهای تکراری ایجاد نکن.

---

# 9. Event Delegation

برای Elementهایی که Dynamic ایجاد می شوند، در صورت مناسب بودن از Event Delegation استفاده کن.

مثلاً:

```javascript
$(document).on("click", ".btn-delete", function () {
    // ...
});
```

اما Event Delegation را صرفاً به عنوان یک الگوی اجباری استفاده نکن.

ساختار مناسب باید بر اساس DOM واقعی پروژه انتخاب شود.

---

# 10. jQuery

اگر پروژه از jQuery استفاده می کند:

* از همان jQuery موجود استفاده کن.
* برای عملیات ساده، jQuery را با Vanilla JavaScript مخلوط نکن مگر اینکه دلیل مشخصی وجود داشته باشد.
* jQuery جدید اضافه نکن.
* Version موجود پروژه را حفظ کن.

اگر پروژه با jQuery نوشته شده است، بازنویسی یک بخش کوچک به Vanilla JS بدون دلیل انجام نشود.

---

# 11. Library و Framework

Framework یا Library جدید فقط در صورت نیاز واقعی اضافه شود.

قبل از اضافه کردن:

* بررسی کن آیا پروژه قبلاً Library مشابه دارد.
* بررسی کن آیا قابلیت موردنظر با JavaScript موجود قابل پیاده سازی است.
* تأثیر Dependency جدید را در نظر بگیر.

برای یک قابلیت ساده، Library جدید اضافه نکن.

---

# 12. Functionها

Function باید وظیفه مشخص داشته باشد.

از Functionهای بسیار بزرگ که چند مسئولیت متفاوت دارند خودداری کن.

در عین حال، Function را فقط برای جدا کردن یک خط ساده ایجاد نکن.

### مثال:

نامناسب:

```javascript
function setUserName(name) {
    $("#UserName").val(name);
}
```

اگر این Function فقط یک بار و بدون ارزش مفهومی استفاده می شود، ایجاد آن ضروری نیست.

مناسب تر است که Function زمانی ایجاد شود که:

* منطق چندمرحله ای باشد؛
* چند بار استفاده شود؛
* مفهوم مشخصی داشته باشد؛
* تست یا نگهداری آن مستقل باشد.

---

# 13. Naming

Naming باید با پروژه هماهنگ باشد.

نام ها باید:

* واضح باشند.
* مفهوم واقعی را منتقل کنند.
* با Naming موجود هماهنگ باشند.
* از مخفف های غیرضروری استفاده نکنند.

نام Function باید تا حد امکان بیانگر Action آن باشد.

مثال:

```javascript
loadUserReports()
saveUserPermission()
deleteUser()
```

---

# 14. Variableها

Variableها باید نام واضح داشته باشند.

از نام های مبهم مانند:

```javascript
x
a
tmp
data1
obj
res
```

بدون دلیل خودداری کن.

اما برای Scopeهای بسیار کوچک و واضح، استفاده از نام کوتاه در صورت هماهنگی با کد موجود قابل قبول است.

---

# 15. Scope

Variable و Function را در کوچک ترین Scope منطقی نگه دار.

از Global Variable بدون نیاز خودداری کن.

اگر پروژه الگوی مشخصی برای Global Object یا Namespace دارد، همان الگو را حفظ کن.

---

# 16. Data و Response

قبل از استفاده از Response سمت Server، ساختار واقعی Response را بررسی کن.

ساختار فرضی ایجاد نکن.

اگر Backend مثلاً:

```json
{
    "success": true,
    "message": "..."
}
```

برمی گرداند، JavaScript باید با همان قرارداد کار کند.

در صورت نیاز به تغییر Response، Backend و Frontend باید هماهنگ تغییر کنند.

---

# 17. Error Handling

Error Handling باید مطابق قرارداد پروژه باشد.

در AJAX:

* Error Response را نادیده نگیر.
* پیام مناسب به کاربر نمایش داده شود.
* Errorهای فنی نباید بدون نیاز به کاربر نمایش داده شوند.
* Logging مطابق قرارداد پروژه انجام شود.

روش دقیق ذخیره و نمایش خطا باید در صورت وجود قرارداد مشخص پروژه، به صورت قطعی در Rules ثبت شود.

---

# 18. User Feedback

بعد از عملیات هایی مانند:

* Save
* Delete
* Update
* Send
* Approve
* Reject

کاربر باید Feedback مناسب دریافت کند، مطابق الگوی UI پروژه.

اگر پروژه از سیستم مشخصی برای نمایش Message استفاده می کند، همان سیستم را استفاده کن.

برای یک عملیات، روش جدیدی برای نمایش Message ایجاد نکن.

---

# 19. Loading

برای عملیات Async که ممکن است زمان بر باشند، وضعیت Loading در صورت وجود الگوی مناسب پروژه مدیریت شود.

اگر پروژه روش مشخصی برای:

* Disable کردن Button
* نمایش Spinner
* نمایش Loading

دارد، همان روش استفاده شود.

روش جدید بدون نیاز ایجاد نکن.

---

# 20. جلوگیری از ارسال تکراری

در عملیات هایی مانند Save یا Submit که ممکن است چند بار کلیک شوند، در صورت مناسب بودن:

* Button موقتاً Disable شود؛
* یا از روش موجود پروژه برای جلوگیری از درخواست تکراری استفاده شود.

این کار نباید باعث شود کاربر در صورت خطا نتواند دوباره عملیات را انجام دهد.

پس بعد از Error باید State UI به وضعیت مناسب برگردد.

---

# 21. Formها

در Formها:

* Validation سمت Client فقط جایگزین Validation سمت Server نیست.
* ساختار Form موجود پروژه حفظ شود.
* Submit مطابق الگوی پروژه انجام شود.
* در صورت استفاده از AJAX، Full Page Reload ایجاد نشود مگر اینکه لازم باشد.

---

# 22. Validation

Validation سمت Client برای تجربه کاربری مفید است، اما نباید به عنوان Security Boundary در نظر گرفته شود.

Validation اصلی باید در Backend/Server نیز انجام شود.

از تکرار بی دلیل یک Validation در چندین محل خودداری کن.

---

# 23. Modal

اگر پروژه از Modal استفاده می کند:

* Modalهای موجود را بررسی کن.
* از ساخت Modal جدید برای رفتار مشابه خودداری کن.
* باز و بسته شدن Modal مطابق الگوی موجود باشد.
* Data موردنیاز Modal را مطابق ساختار پروژه منتقل کن.

---

# 24. Dynamic HTML

اگر HTML به صورت Dynamic تولید می شود:

* ابتدا بررسی کن آیا Partial یا Component موجود برای این کار وجود دارد.
* از تولید HTML بسیار طولانی داخل JavaScript خودداری کن.
* اگر پروژه الگوی مشخصی برای Template دارد، همان روش استفاده شود.

در صورت امکان، ساختار View و Server-side Rendering را بر Dynamic HTML پیچیده ترجیح بده؛ مگر اینکه منطق صفحه واقعاً Dynamic باشد.

---

# 25. String و HTML

هنگام ساخت HTML از مقدارهای ورودی کاربر، خطر XSS را در نظر بگیر.

HTML را با Concatenation طولانی و پیچیده تولید نکن.

اگر مقدار از Server یا User دریافت می شود، مشخص کن که آیا باید Encode شود یا خیر.

---

# 26. Security

JavaScript سمت Client قابل اعتماد نیست.

هیچ Permission یا Authorization مهمی نباید فقط با JavaScript کنترل شود.

مواردی مانند:

* نمایش Button
* Disable کردن Button
* مخفی کردن Element
* Validation Client-side

نباید جایگزین Authorization سمت Server شوند.

---

# 27. Async Operations

برای عملیات Async:

* State صفحه را مدیریت کن.
* Loading را در صورت نیاز نمایش بده.
* Success را مدیریت کن.
* Error را مدیریت کن.
* در پایان، UI را به State صحیح برگردان.

در صورت وجود عملیات Async متعدد، از Race Conditionهای احتمالی آگاه باش.

---

# 28. Promise و async/await

از `async/await` در مواردی که خوانایی را بهتر می کند استفاده کن.

اگر پروژه الگوی Promise یا Callback مشخصی دارد، بدون دلیل یک بخش کوچک را به روش کاملاً متفاوت بازنویسی نکن.

ترکیب الگوهای مختلف Async بدون نیاز انجام نشود.

---

# 29. Browser Compatibility

قبل از استفاده از APIهای جدید Browser، Browserهای مورد پشتیبانی پروژه را در نظر بگیر.

اگر پروژه Browserهای قدیمی تری را پشتیبانی می کند، Syntax یا API ناسازگار استفاده نکن.

---

# 30. Performance

JavaScript را بدون دلیل پیچیده و Optimize نکن.

قبل از بهینه سازی:

1. مشکل واقعی را مشخص کن.
2. محل مشکل را پیدا کن.
3. راه حل را اندازه گیری کن.

از Micro-Optimization که خوانایی را کاهش می دهد خودداری کن.

---

# 31. جلوگیری از کد تکراری

اگر یک منطق JavaScript در چند محل تکرار شده است:

1. بررسی کن آیا واقعاً یک منطق یکسان است.
2. اگر تکرار واقعی و قابل توجه است، Function مشترک ایجاد کن.
3. اگر فقط شباهت ظاهری دارد، آن را به زور یکی نکن.

هدف حذف Duplicate واقعی است، نه کاهش تعداد خطوط کد به هر قیمت.

---

# 32. Refactoring

هنگام اصلاح یک Bug یا افزودن یک قابلیت:

* فقط کد مرتبط را تغییر بده.
* JavaScript سالم را بدون دلیل بازنویسی نکن.
* Functionهای موجود را بدون دلیل تغییر نده.
* Library را بدون نیاز جایگزین نکن.

Refactoring گسترده باید جدا از تغییر اصلی بررسی شود.

---

# 33. Debugging

هنگام Debug کردن:

1. ابتدا Error واقعی را پیدا کن.
2. Console را بررسی کن.
3. Network Request را در صورت مرتبط بودن بررسی کن.
4. Request URL و Method را بررسی کن.
5. Request Data را بررسی کن.
6. Response را بررسی کن.
7. سپس کد را تغییر بده.

صرفاً با حدس، چند قسمت مختلف JavaScript را همزمان تغییر نده.

---

# 34. AJAX Debugging

برای خطاهای AJAX، این موارد باید جداگانه بررسی شوند:

```text
Browser
   ↓
URL
   ↓
HTTP Method
   ↓
Request Data
   ↓
Server Handler / Endpoint
   ↓
Database
   ↓
Response
   ↓
JavaScript
   ↓
UI
```

قبل از تغییر JavaScript، مشخص کن خطا در کدام بخش این زنجیره قرار دارد.

---

# 35. JavaScript و CSS

JavaScript نباید بدون نیاز مسئولیت Style پیچیده را بر عهده بگیرد.

در صورت امکان:

* JavaScript State را کنترل کند.
* CSS ظاهر را کنترل کند.

مثلاً به جای تغییر مستقیم چندین Style:

```javascript
element.style.color = "...";
element.style.display = "...";
element.style.background = "...";
```

در صورت مناسب بودن، از Class استفاده کن:

```javascript
element.classList.add("active");
```

و Style را در CSS تعریف کن.

البته اگر پروژه الگوی متفاوتی دارد، همان الگو را حفظ کن.

---

# 36. JavaScript و HTML

JavaScript نباید ساختار HTML پروژه را بدون دلیل در خود جای دهد.

اگر امکان استفاده از HTML موجود یا Partial/Component وجود دارد، ابتدا آن را بررسی کن.

HTML، CSS و JavaScript باید تا حد امکان مسئولیت های مشخص خود را حفظ کنند.

---

# 37. تست قبل از ارائه

قبل از ارائه JavaScript جدید، در صورت امکان بررسی کن:

* [ ] Syntax صحیح است.
* [ ] Selectorها صحیح هستند.
* [ ] Eventها درست Bind شده اند.
* [ ] URL صحیح است.
* [ ] HTTP Method صحیح است.
* [ ] Data صحیح ارسال می شود.
* [ ] Response با کد هماهنگ است.
* [ ] Success مدیریت شده است.
* [ ] Error مدیریت شده است.
* [ ] Loading State مدیریت شده است.
* [ ] امکان ارسال تکراری بررسی شده است.
* [ ] Full Page Reload غیرضروری وجود ندارد.
* [ ] Authorization فقط به Client وابسته نیست.
* [ ] کد با Libraryهای موجود سازگار است.

---

# 38. چک لیست نهایی

قبل از ارائه کد JavaScript بررسی کن:

* [ ] کد مشابه موجود بررسی شده است.
* [ ] از Function یا Utility موجود استفاده شده است.
* [ ] Library جدید بدون نیاز اضافه نشده است.
* [ ] Naming با پروژه هماهنگ است.
* [ ] AJAX مطابق الگوی پروژه است.
* [ ] Full Page Reload غیرضروری ایجاد نشده است.
* [ ] Error Handling وجود دارد.
* [ ] User Feedback مطابق UI پروژه است.
* [ ] Validation سمت Server همچنان وجود دارد.
* [ ] Security فقط به Client وابسته نیست.
* [ ] کد Duplicate غیرضروری ایجاد نشده است.
* [ ] Refactoring غیرضروری انجام نشده است.
* [ ] کد با Browser و Libraryهای مورد پشتیبانی سازگار است.

---

# 39. اولویت تصمیم گیری JavaScript

اگر چند راه حل معتبر وجود داشت:

```text
Existing Project Pattern
        ↓
Reuse Existing JavaScript
        ↓
Simplicity
        ↓
Minimal Change
        ↓
Readable Code
        ↓
Maintainability
        ↓
Performance Optimization
```

---

# 40. اصل نهایی JavaScript

> ابتدا JavaScript موجود پروژه را بررسی کن.

> اگر Function یا Pattern مشابه وجود دارد، دوباره ایجادش نکن.

> AJAX را مطابق قرارداد پروژه پیاده سازی کن.

> برای یک تغییر کوچک، ساختار JavaScript را بازنویسی نکن.

> Client فقط برای UI و User Experience قابل اعتماد است؛ Security باید در Server کنترل شود.

> JavaScript باید ساده، مستقیم و هماهنگ با HTML، CSS و Backend پروژه باشد.

> کد جدید باید شبیه ادامه طبیعی JavaScript موجود پروژه باشد.
