# Partial View Pattern

> **Status:** Draft
> **Version:** 0.1

---

## 1. هدف

این فایل الگوی استاندارد نمایش Partial Viewها در پروژه Sarmad را مشخص می کند.

در این پروژه، برای نمایش بخش های مختلف یک صفحه، از یک View اصلی استفاده می شود و انتخاب بخش موردنظر از طریق `ViewData["Switch"]` انجام می گیرد.

## 2. View اصلی

در ابتدای PageModel، مسیر View اصلی در متغیر `VU` تعریف می شود:

```csharp
private string VU = "./Requests_View";
```

نام View متناسب با PageModel تعیین می شود.

## 3. انتخاب بخش موردنظر

در Handler، پیش از بازگرداندن View، مقدار `Switch` تعیین می شود:

```csharp
ViewData["Switch"] = "ProductSearch";
```

مقدار Switch باید دقیقاً با یکی از Caseهای تعریف شده در View اصلی مطابقت داشته باشد.

## 4. بازگرداندن View

تمام Handlerهایی که یک Partial View برمی گردانند، باید از الگوی زیر استفاده کنند:

```csharp
return new PartialViewResult
{
    ViewName = VU,
    ViewData = this.ViewData
};
```

## 5. ساختار View اصلی

بخش های مختلف صفحه در فایل View اصلی و داخل Switch تعریف می شوند:

```cshtml
@switch (ViewData["Switch"])
{
    case "FormProductSearch":
        // Form Product Search
        break;

    case "ProductSearch":
        // Product Search Results
        break;
}
```

هر بخش جدید باید به عنوان یک Case جدید به همین ساختار اضافه شود.

## 6. انتقال اطلاعات به View

اطلاعات موردنیاز View از طریق `ViewData` ارسال می شوند.

مقداردهی ViewData باید پیش از بازگرداندن Partial انجام شود.

```csharp
ViewData["ListData"] = ListData;
ViewData["Switch"] = "ProductSearch";
```

در View اصلی، اطلاعات از طریق همان ViewData قابل دسترسی هستند.

## 7. قوانین الزامی برای Copilot

- از `return Partial("ViewName")` برای نمایش بخش های داخلی صفحه استفاده نکن.
- برای هر بخش، Partial مستقل جدید ایجاد نکن؛ مگر اینکه صراحتاً درخواست شده باشد.
- از الگوی `PartialViewResult` و متغیر `VU` استفاده کن.
- انتخاب بخش نمایش داده شده فقط از طریق `ViewData["Switch"]` انجام می شود.
- نام Switch باید با Case مربوطه در View اصلی یکسان باشد.
- ساختار و نام گذاری Viewهای موجود را بدون درخواست تغییر نده.
- از ایجاد متدهای واسط و لایه های اضافی برای بازگرداندن View خودداری کن.
- هنگام توسعه بخش جدید، ابتدا View اصلی موجود را بررسی کن و مطابق ساختار آن پیش برو.

## 8. نکته مهم

این الگو یک استاندارد عمومی برای تمام PageModelهای پروژه است. نام View اصلی و Caseهای آن ممکن است در صفحات مختلف متفاوت باشند؛ اما روش بازگرداندن Partial باید مطابق همین Pattern باشد.