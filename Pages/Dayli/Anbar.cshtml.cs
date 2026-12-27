using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Org.BouncyCastle.Asn1.Ocsp;
using Sarmad.Models;
using Sarmad.Services;
using System.Collections.Concurrent;
using System.Data;
using System.Reflection;
using ZXing;

namespace Sarmad.Pages.Dayli
{
    public class AnbarModel : PageModel
    {
        private string ProcName = ""; private Dictionary<string, object>? Params;
        private string VU = "./Anbar_View";

        public readonly int FormId = 9;
        public UserInfo userInfo = new UserInfo();
        public required FormData formData { get; set; }

        public required DataTable ListData { get; set; }
        public required DataTable ListInv { get; set; }
        public required DataTable ListCategories { get; set; }
        public required DataTable ListDoc { get; set; }
        public required DataTable ListPersons { get; set; }
        public required DataTable ListProducts { get; set; }
        public required DataTable ListUNT { get; set; }
        public required DataTable ListRef { get; set; }
        public required DataTable ListBOM { get; set; }
        public required DataRow RowData { get; set; }
        public async Task<IActionResult> OnGet()
        {
   
            await DBS.CheckToken(HttpContext, userInfo);
            if (userInfo.Active == "N") return RedirectToPage("/Login", new { returnUrl = Url.PageLink() });

            formData = await DBS.GetFormData(userInfo.Si, FormId);
            formData.Today = await DBS.Emruzasync();
            // لیست انبارها
            Params = new Dictionary<string, object>
            {
                { "@Lg", "Y" },
            };
            ProcName = "dbo.ComDt_InvList";
            ListInv = await DBS.GetReportAsync(ProcName, Params);

            // لیست گروه های کالا
            Params = new Dictionary<string, object>
            {
                { "@Filter", "" },
                { "@Sort", "A" },
            };
            ProcName = "dbo.Categories_List";
            ListCategories = await DBS.GetReportAsync(ProcName, Params);

            // لیست اسناد 
            Params = new Dictionary<string, object>
            {
                { "@KndForm", 0 },
                { "@Lg", 'Y' },
            };
            ProcName = "dbo.ComDt_InvDocList";
            ListDoc = await DBS.GetReportAsync(ProcName, Params);

            return Page();
        }

        public async Task<IActionResult> OnGetFormRefSearch(int KndForm, int KndDoc, string Date, int Id_Taraf, string Tozihat)
        {
            ViewData["RefKndForm"] = KndForm;
            ViewData["RefKndDoc"] = KndDoc;
            ViewData["RefDate"] = Date;
            ViewData["RefIdTaraf"] = Id_Taraf;
            ViewData["RefTozihat"] = Tozihat ?? "";
            ViewData["Switch"] = "FormFindRef";

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = ViewData
            };
        }

        public async Task<IActionResult> OnGetFindRef(int KndForm, int KndDoc, string Date, int Id_Taraf, string Tozihat)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@KndForm", KndForm },
                    { "@KndDoc", KndDoc },
                    { "@Date", Date ?? "" },
                    { "@Id_Taraf", Id_Taraf },
                    { "@Tozihat", Tozihat ?? "" },
                };
                ProcName = "dbo.AnbarDocHd_FindRef";
                ListRef = await DBS.GetReportAsync(ProcName, Params);
                ViewData["Switch"] = "ListRef";
            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error";
                VU = "_CommonView";
            }

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = ViewData
            };
        }

        public async Task<IActionResult> OnGetFormIncoming(string IDSanad)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                ViewData["IDSanad"] = IDSanad;
                ViewData["Switch"] = "FormAnbarDoc";
                ViewData["KndForm"] = "V";
                var GetDate = await DBS.DateSegmantAsync();
                ViewData["Today"] = GetDate["Today"].ToString();
                ViewData["ThisTime"] = GetDate["ThisTime"].ToString();
                // لیست انبارها
                Params = new Dictionary<string, object>
                {
                    { "@Lg", 'Y' },
                };
                ProcName = "dbo.ComDt_InvList";
                ListInv = await DBS.GetReportAsync(ProcName, Params);

                // لیست اسناد وارده
                Params = new Dictionary<string, object>
                {
                    { "@KndForm", 1 },
                    { "@Lg", 'Y' },
                };
                ProcName = "dbo.ComDt_InvDocList";
                ListDoc = await DBS.GetReportAsync(ProcName, Params);

                if (IDSanad != "0")
                {
                    Params = new Dictionary<string, object>
                    {
                        { "@Id", IDSanad },
                    };
                    ProcName = "dbo.AnbarDocHd_Info";
                    RowData = await DBS.GetReportRowAsync(ProcName, Params);
                }

            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error";
                VU = "_CommonView";
            }

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = ViewData
            };
        }


        public async Task<IActionResult> OnGetFormChangSit(string IDSanad, string ReportBtn)
        {
            try
            {
                ViewData["IDSanad"] = IDSanad;
                ViewData["Switch"] = "FormChangSit";
                ViewData["ReportBtn"] = ReportBtn;
                Params = new Dictionary<string, object>
                {
                    { "@Id", IDSanad },
                };
                ProcName = "dbo.AnbarDocHd_Info";
                RowData = await DBS.GetReportRowAsync(ProcName, Params);

            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error";
                VU = "_CommonView";
            }

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = ViewData
            };
        }

        public async Task<IActionResult> OnPostChangSit(string IDSanad, string SitNew)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                ViewData["IDSanad"] = IDSanad;
                Params = new Dictionary<string, object>
                {
                    { "@Si_Editor", userInfo.Si },
                    { "@Id", IDSanad },
                    { "@Sit", SitNew },
                };
                ProcName = "dbo.AnbarDocHd_RestStatus";
                var RestStatus = await DBS.GetReportRowAsync(ProcName, Params);
                return new JsonResult(RestStatus.ToJsonObject());
            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error";
                VU = "_CommonView";
            }

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = ViewData
            };
        }


        public async Task<IActionResult> OnGetFormOutgoing(string IDSanad)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                ViewData["IDSanad"] = IDSanad;
                ViewData["Switch"] = "FormAnbarDoc";
                ViewData["KndForm"] = "S";
                var GetDate = await DBS.DateSegmantAsync();
                ViewData["Today"] = GetDate["Today"].ToString();
                ViewData["ThisTime"] = GetDate["ThisTime"].ToString();

                Params = new Dictionary<string, object> { { "@Lg", 'Y' } };
                ProcName = "dbo.ComDt_InvList";
                ListInv = await DBS.GetReportAsync(ProcName, Params);

                Params = new Dictionary<string, object>
                {
                    { "@KndForm", 2 },
                    { "@Lg", 'Y' },
                };
                ProcName = "dbo.ComDt_InvDocList";
                ListDoc = await DBS.GetReportAsync(ProcName, Params);

                if (IDSanad != "0")
                {
                    Params = new Dictionary<string, object> { { "@Id", IDSanad } };
                    ProcName = "dbo.AnbarDocHd_Info";
                    RowData = await DBS.GetReportRowAsync(ProcName, Params);
                }
            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error";
                VU = "_CommonView";
            }

            return new PartialViewResult { ViewName = VU, ViewData = ViewData };
        }

        public async Task<IActionResult> OnGetFormTransfer(string IDSanad)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                ViewData["IDSanad"] = IDSanad;
                ViewData["Switch"] = "FormAnbarDoc";
                ViewData["KndForm"] = "E";
                var GetDate = await DBS.DateSegmantAsync();
                ViewData["Today"] = GetDate["Today"].ToString();
                ViewData["ThisTime"] = GetDate["ThisTime"].ToString();

                Params = new Dictionary<string, object> { { "@Lg", 'Y' } };
                ProcName = "dbo.ComDt_InvList";
                ListInv = await DBS.GetReportAsync(ProcName, Params);

                Params = new Dictionary<string, object>
                {
                    { "@KndForm", 3 },
                    { "@Lg", 'Y' },
                };
                ProcName = "dbo.ComDt_InvDocList";
                ListDoc = await DBS.GetReportAsync(ProcName, Params);

                if (IDSanad != "0")
                {
                    Params = new Dictionary<string, object> { { "@Id", IDSanad } };
                    ProcName = "dbo.AnbarDocHd_Info";
                    RowData = await DBS.GetReportRowAsync(ProcName, Params);

                    Params = new Dictionary<string, object> { { "@Id_Hd", IDSanad } };
                    ProcName = "dbo.AnbarDocDt_List";
                    ListData = await DBS.GetReportAsync(ProcName, Params);
                }
            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error";
                VU = "_CommonView";
            }

            return new PartialViewResult { ViewName = VU, ViewData = ViewData };
        }

        public async Task<IActionResult> OnPostUpdateOutgoing(
            int IDSanad, int KndDoc, string DDate, string TTime, int Id_AnbarFrom,
            int Id_Taraf, string Tozihat)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@Si_Editor", userInfo.Si }, { "@Id", IDSanad }, { "@KndForm", 2 },
                    { "@KndDoc", KndDoc }, { "@DDate", DDate ?? "" }, { "@TTime", TTime ?? "" },
                    { "@Id_AnbarFrom", Id_AnbarFrom }, { "@Id_AnbarTo", 0 }, { "@Id_Taraf", Id_Taraf },
                    { "@Id_RefDoc", 0 }, { "@Sit", 1 }, { "@Tozihat", Tozihat ?? "" },
                };
                ProcName = "dbo.AnbarDocHd_Update";
                await DBS.TestProcedure(ProcName, Params);
                var result = await DBS.GetReportRowAsync(ProcName, Params);
                return new JsonResult(result.ToJsonObject());
            }
            catch (Exception ex)
            {
                await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                return RedirectToPage("/Khata", new { returnUrl = Url.PageLink() });
            }
        }

        public async Task<IActionResult> OnPostUpdateTransfer(
            int IDSanad, int KndDoc, string DDate, string TTime,
            int Id_AnbarFrom, int Id_AnbarTo, int Id_Taraf, string Tozihat)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@Si_Editor", userInfo.Si }, { "@Id", IDSanad }, { "@KndForm", 3 },
                    { "@KndDoc", KndDoc }, { "@DDate", DDate ?? "" }, { "@TTime", TTime ?? "" },
                    { "@Id_AnbarFrom", Id_AnbarFrom }, { "@Id_AnbarTo", Id_AnbarTo }, { "@Id_Taraf", Id_Taraf },
                    { "@Id_RefDoc", 0 }, { "@Sit", 1 }, { "@Tozihat", Tozihat ?? "" },
                };
                ProcName = "dbo.AnbarDocHd_Update";
                await DBS.TestProcedure(ProcName, Params);
                var result = await DBS.GetReportRowAsync(ProcName, Params);
                return new JsonResult(result.ToJsonObject());
            }
            catch (Exception ex)
            {
                await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                return RedirectToPage("/Khata", new { returnUrl = Url.PageLink() });
            }
        }

        public async Task<IActionResult> OnGetTransferReport(
            int KndDoc, string Code, int Id_AnbarFrom, int Id_AnbarTo,
            int Id_Taraf, string NameTaraf, string DateFrom, string DateTo,
            byte Sit, string Tozihat)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@KndForm", 3 },
                    { "@KndDoc", KndDoc },
                    { "@Code", Code ?? "" },
                    { "@Id_AnbarFrom", Id_AnbarFrom },
                    { "@Id_AnbarTo", Id_AnbarTo },
                    { "@Id_Taraf", Id_Taraf },
                    { "@NameTaraf", NameTaraf ?? "" },
                    { "@DateFrom", DateFrom ?? "" },
                    { "@DateTo", DateTo ?? "" },
                    { "@Sit", Sit },
                    { "@Tozihat", Tozihat ?? "" },
                };
                ProcName = "dbo.AnbarDocHd_Report";
                ListData = await DBS.GetReportAsync(ProcName, Params);
                ViewData["Switch"] = "AnbarDocReport";
                ViewData["ReportKndForm"] = "3";
                ViewData["ReportBtn"] = "TransferReportBtn";
            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error";
                VU = "_CommonView";
            }

            return new PartialViewResult { ViewName = VU, ViewData = ViewData };
        }

        public async Task<IActionResult> OnGetGardeshReport(
            string FromDate, string ToDate, int KndForm, int KndDoc,
            string Code, int Id_Anbar, string NameKala, string NameBasteBandi,
            string NameTaraf, string TozihatHd, string TozihatDt, int SortType)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@FromDate", FromDate ?? "" },
                    { "@ToDate", ToDate ?? "" },
                    { "@KndForm", KndForm },
                    { "@KndDoc", KndDoc },
                    { "@Code", Code ?? "" },
                    { "@Id_Anbar", Id_Anbar },
                    { "@NameKala", NameKala ?? "" },
                    { "@NameBasteBandi", NameBasteBandi ?? "" },
                    { "@NameTaraf", NameTaraf ?? "" },
                    { "@TozihatHd", TozihatHd ?? "" },
                    { "@TozihatDt", TozihatDt ?? "" },
                    { "@SortType", SortType },
                };
                ProcName = "dbo.AnbarDocMovements_Report";
                ListData = await DBS.GetReportAsync(ProcName, Params);
                ViewData["Switch"] = "GardeshReport";
            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error";
                VU = "_CommonView";
            }

            return new PartialViewResult { ViewName = VU, ViewData = ViewData };
        }

        public async Task<IActionResult> OnGetIncomingReport(
            int KndDoc, string Code, int Id_AnbarFrom, int Id_AnbarTo,
            int Id_Taraf, byte Sit, string NameTaraf, string DateFrom, string DateTo,
            string Tozihat)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@KndForm", 1 },
                    { "@KndDoc", KndDoc },
                    { "@Code", Code ?? "" },
                    { "@Id_AnbarFrom", Id_AnbarFrom },
                    { "@Id_AnbarTo", Id_AnbarTo },
                    { "@Id_Taraf", Id_Taraf },
                    { "@NameTaraf", NameTaraf ?? "" },
                    { "@DateFrom", DateFrom ?? "" },
                    { "@DateTo", DateTo ?? "" },
                    { "@Sit", Sit },
                    { "@Tozihat", Tozihat ?? "" },
                };
                ProcName = "dbo.AnbarDocHd_Report";
                ListData = await DBS.GetReportAsync(ProcName, Params);
                ViewData["Switch"] = "AnbarDocReport";
                ViewData["ReportKndForm"] = "1";
                ViewData["ReportBtn"] = "IncomingReportBtn";

            }

            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error";
                VU = "_CommonView";
            }

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = ViewData
            };
        }

        public async Task<IActionResult> OnGetOutgoingReport(
            int KndDoc, string Code, int Id_AnbarFrom, int Id_AnbarTo,
            int Id_Taraf, string NameTaraf, string DateFrom, string DateTo,
            byte Sit, string Tozihat)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@KndForm", 2 },
                    { "@KndDoc", KndDoc },
                    { "@Code", Code ?? "" },
                    { "@Id_AnbarFrom", Id_AnbarFrom },
                    { "@Id_AnbarTo", Id_AnbarTo },
                    { "@Id_Taraf", Id_Taraf },
                    { "@NameTaraf", NameTaraf ?? "" },
                    { "@DateFrom", DateFrom ?? "" },
                    { "@DateTo", DateTo ?? "" },
                    { "@Sit", Sit },
                    { "@Tozihat", Tozihat ?? "" },
                };
                ProcName = "dbo.AnbarDocHd_Report";
                ListData = await DBS.GetReportAsync(ProcName, Params);
                ViewData["Switch"] = "AnbarDocReport";
                ViewData["ReportKndForm"] = "2";
                ViewData["ReportBtn"] = "OutgoingReportBtn";

            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error";
                VU = "_CommonView";
            }

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = ViewData
            };
        }

        public async Task<IActionResult> OnPostUpdateIncoming(
            int IDSanad, int KndDoc, string DDate, string TTime, int Id_AnbarTo,
            int Id_Taraf, int Id_RefDoc, byte Sit, string Tozihat)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@Si_Editor", userInfo.Si },
                    { "@Id", IDSanad },
                    { "@KndForm", 1 },
                    { "@KndDoc", KndDoc },
                    { "@DDate", DDate ?? "" },
                    { "@TTime", TTime ?? "" },
                    { "@Id_AnbarFrom", 0 },
                    { "@Id_AnbarTo", Id_AnbarTo },
                    { "@Id_Taraf", Id_Taraf },
                    { "@Id_RefDoc", Id_RefDoc },
                    { "@Sit", 1 },
                    { "@Tozihat", Tozihat ?? "" },
                };
                ProcName = "dbo.AnbarDocHd_Update";
                await DBS.TestProcedure(ProcName, Params);
                var result = await DBS.GetReportRowAsync(ProcName, Params);
                return new JsonResult(result.ToJsonObject());
            }
            catch (Exception ex)
            {
                await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                return RedirectToPage("/Khata", new { returnUrl = Url.PageLink() });
            }
        }

        public async Task<IActionResult> OnGetInventoryReport(
            int Id_Anbar, int Id_Group, string NameKala, byte KndMojoodi, byte SortBy)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@Id_Anbar", Id_Anbar },
                    { "@Id_Group", Id_Group },
                    { "@NameKala", NameKala ?? "" },
                    { "@KndMojoodi", KndMojoodi },
                    { "@SortBy", SortBy },
                };
                ProcName = "dbo.AnbarMojoodi_Report";
                ListData = await DBS.GetReportAsync(ProcName, Params);
                ViewData["Switch"] = "InventoryReport";
            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error";
                VU = "_CommonView";
            }

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = ViewData
            };
        }

        public async Task<IActionResult> OnGetPeymankarReport(
            string NameTaraf, string NameKala, byte KndMande, byte SortBy, string FromDate)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@NameTaraf", NameTaraf ?? "" },
                    { "@NameKala", NameKala ?? "" },
                    { "@KndMande", KndMande },
                    { "@SortBy", SortBy },
                    { "@FromDate", FromDate ?? "" },
                };
                ProcName = "dbo.AnbarPeymankar_Mojoodi_Report";
                ListData = await DBS.GetReportAsync(ProcName, Params);
                ViewData["Switch"] = "PeymankarReport";
            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error";
                VU = "_CommonView";
            }

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = ViewData
            };
        }

        public async Task<IActionResult> OnGetFormPersonSearch()
        {// فرم پیدا کردن شخص
            ViewData["Switch"] = "FormFindPerson";

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = this.ViewData
            };
        }

        public async Task<IActionResult> OnGetFindPerson(string Filter)
        {// لیست اشخاص فیلتر شده
            try
            {
                Params = new Dictionary<string, object>
                {
                    { "@Act", "Y" },
                    { "@Filter", Filter },
                    { "@Sort", "A" },
                };
                ProcName = "dbo.Persons_List";

                ListPersons = await DBS.GetReportAsync(ProcName, Params);
                if (ListPersons.Rows.Count == 0)
                {
                    ViewData["Switch"] = "MSG";
                    ViewData["MSG"] = "فردی با مشخصات فوق پیدا نشد. شرایط جستجو را تغییر بدهید و دوباره گزارش بگیرید";

                    return new PartialViewResult
                    {
                        ViewName = "_CommonView",
                        ViewData = this.ViewData
                    };
                }
                ;

                ViewData["Switch"] = "ListPersonFiltered";

            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error"; VU = "_CommonView";
            }

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = this.ViewData
            };

        }
        public async Task<IActionResult> OnPostAddAnbarDocDtItem(
            string KalaId,
            string Quantity,
            string Sharh,
            string KndForm,
            string IDSanad,
            string BasteBandi,
            string DocProduct
            )
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                if (IDSanad == "0")
                {// ذخیره موقت کالاها در سبد
                    Params = new Dictionary<string, object>
                    {
                        { "@PersonId", userInfo.Si },
                        { "@Id_Kala", KalaId },
                        { "@Id_BasteBandi", BasteBandi },
                        { "@Nq", Quantity },
                        { "@Note", Sharh },
                        { "@Id_DocProduct", DocProduct },
                        { "@Form", KndForm }
                    };

                    ProcName = "dbo.TempSelectKala_Add";
                }
                else
                {// سربرگ قبلا ایجاد شده است و میخواهیم به آن کالا اضافه کنیم
                    Params = new Dictionary<string, object>
                    {
                        { "@Si_Editor", userInfo.Si },
                        { "@Id_Hd", IDSanad },
                        { "@Id_Kala", KalaId },
                        { "@Id_BasteBandi", BasteBandi },
                        { "@MeghdarVarede", (KndForm =="V") ? Quantity : 0 },
                        { "@MeghdarSadere", (KndForm =="S") ? Quantity : 0 },
                        { "@Tozihat", Sharh },
                    };

                    ProcName = "dbo.AnbarDocDt_Add";

                }

                var Result = await DBS.GetReportRowAsync(ProcName, Params);

                return new JsonResult(Result.ToJsonObject());
            }
            catch (Exception ex)
            {
                await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                return RedirectToPage("/Khata", new { returnUrl = Url.PageLink() });
            }
        }

        public async Task<IActionResult> OnGetFormItems(string IDSanad, string KndForm)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                ViewData["IDSanad"] = IDSanad;
                ViewData["KndForm"] = KndForm;

                if (IDSanad == "0")
                {
                    Params = new Dictionary<string, object>
                    {
                        { "@PersonId", userInfo.Si },
                        { "@Form", KndForm }
                    };
                    ProcName = "dbo.TempSelectKala_List";
                }
                else
                {
                    Params = new Dictionary<string, object>
                    {
                        { "@Id_Hd", IDSanad },
                    };
                    ProcName = "dbo.AnbarDocDt_List";

                }

                ListData = await DBS.GetReportAsync(ProcName, Params);

                    ViewData["Switch"] = "VaredeItems";

            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error"; VU = "_CommonView";
            }
            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = this.ViewData
            };
        }

        public async Task<IActionResult> OnGetFormProductSearch()
        {
            ViewData["Switch"] = "FormProductSearch";

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = this.ViewData
            };
        }

        public async Task<IActionResult> OnGetProductSearch(string Filter)
        {// لیست محصولات فیلتر شده
            try
            {
                Params = new Dictionary<string, object>
                {
                    { "@Category", 0 },
                    { "@Prod", Filter },
                };
                ProcName = "dbo.Products_ListSearch";

                ListProducts = await DBS.GetReportAsync(ProcName, Params);
                if (ListProducts.Rows.Count == 0)
                {
                    ViewData["Switch"] = "MSG";
                    ViewData["MSG"] = "کالایی با مشخصات فوق پیدا نشد. شرایط جستجو را تغییر بدهید و دوباره گزارش بگیرید";

                    return new PartialViewResult
                    {
                        ViewName = "_CommonView",
                        ViewData = this.ViewData
                    };
                };
                //واحدهای بسته بندی یا سنجش
                Params = new Dictionary<string, object>
                {
                    { "@Prod", Filter },
                };
                ProcName = "dbo.Products_ListUnit";

                ListUNT = await DBS.GetReportAsync(ProcName, Params);

                //لیست تعهدات تولید
                Params = new Dictionary<string, object>
                {
                    { "@Filter", Filter },
                };
                ProcName = "dbo.AnbarDocProduct_OpenList";

                ListBOM = await DBS.GetReportAsync(ProcName, Params);

                ViewData["Switch"] = "ProductSearch";

            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error"; VU = "_CommonView";
            }

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = this.ViewData
            };

        }

        public async Task<IActionResult> OnGetProductOpenList(string Id_Kala)
        {// لیست محصولات فیلتر شده
            try
            {
                //لیست تعهدات تولید
                Params = new Dictionary<string, object>
                {
                    { "@Id_Kala", Id_Kala },
                };
                ProcName = "dbo.AnbarDocProduct_OpenList";

                ListBOM = await DBS.GetReportAsync(ProcName, Params);

                ViewData["Switch"] = "AnbarDocProduct_OpenList";

            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error"; VU = "_CommonView";
            }

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = this.ViewData
            };

        }

        public async Task<IActionResult> OnGetFormBOMSearch()
        {
            ViewData["Switch"] = "FormBOMSearch";

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = this.ViewData
            };
        }


        public async Task<IActionResult> OnGetBOMSearch(string Filter)
        {// لیست الگوهای فیلتر شده
            try
            {
                Params = new Dictionary<string, object>
                {
                    { "@Filter", Filter },
                };
                ProcName = "dbo.ProductBOM_ListActive";

                ListBOM = await DBS.GetReportAsync(ProcName, Params);
//                await DBS.TestProcedure(ProcName, Params);
                if (ListBOM.Rows.Count == 0)
                {
                    ViewData["Switch"] = "MSG";
                    ViewData["MSG"] = "الکویی با مشخصات فوق پیدا نشد. شرایط جستجو را تغییر بدهید و دوباره گزارش بگیرید";

                    return new PartialViewResult
                    {
                        ViewName = "_CommonView",
                        ViewData = this.ViewData
                    };
                }
                ;
                ViewData["Switch"] = "BOMSearch";

            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error"; VU = "_CommonView";
            }

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = this.ViewData
            };

        }


        public async Task<IActionResult> OnPostRemoveDtItem(string Si, string IDSanad)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo)) return RedirectToPage("/LoginFast");

                if (IDSanad == "0")
                { // حذف از سبد موقت
                    Params = new Dictionary<string, object>
                    {
                        { "@PersonId", userInfo.Si },
                        { "@Si", Si },
                    };

                    ProcName = "dbo.TempSelectKala_Delete";

                }
                else
                { // حذف از خود سند
                    Params = new Dictionary<string, object>
                    {
                        { "@Si_Editor", userInfo.Si },
                        { "@Id_Hd", IDSanad },
                        { "@Id", Si },
                    };

                    ProcName = "dbo.AnbarDocDt_Delete";
                }
                await DBS.RunCommandAsync(ProcName, Params);
            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error"; VU = "_CommonView";
            }
            return Content("OK");
        }


        public async Task<IActionResult> OnGetCalculateBOM(int IDSanad, int BomId, string Quantity, string Sharh, string KND, string KndForm)
        {
            try {
                if (!await DBS.CheckToken(HttpContext, userInfo)) return RedirectToPage("/LoginFast");

                // مشخصات الگو
                Params = new Dictionary<string, object> { { "@Si", BomId } };
                ProcName = "dbo.ProductBOM_Info";
                RowData = await DBS.GetReportRowAsync(ProcName, Params);

                // لیست مواد در الگو با ضرب در تعداد الگو
                Params = new Dictionary<string, object>
                {
                    { "@PersonId", userInfo.Si },
                    { "@OlguId", BomId },
                    { "@Form", KndForm },
                    { "@Knd", KND },
                    { "@Note", Sharh },
                    { "@Nq", Quantity.ClearComma() },
                };

                ProcName = "dbo.ProductBOMDetail_Calculate";

                ListBOM = await DBS.GetReportAsync(ProcName, Params);

                ViewData["IDSanad"] = IDSanad;
                ViewData["Quantity"] = Quantity;
                ViewData["KndForm"] = KndForm;
                ViewData["Sharh"] = Sharh;

                ViewData["KND"] = (KND == "T") ? "تودرتو" : "مستقیم";
                ViewData["KNDTp"] = (KND == "T") ? "محاسبه وارد الگوی نیم‌ساخته‌های زیرمجموعه می‌شود و در نهایت تمام مواد موردنیاز را استخراج می‌کند." 
                                                 : "فقط اقلام تعریف‌شده در الگوی همین محصول را استخراج می‌کند؛ حتی اگر بعضی از آن‌ها نیم‌ساخته باشند.";

                ViewData["Switch"] = "TahlilBOM";

            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error"; VU = "_CommonView";
            }
            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = this.ViewData
            };
        }
        public async Task<IActionResult> OnPostAcceptBomItems(string KndForm, int IDSanad)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo)) return RedirectToPage("/LoginFast");

                // تائید نمایش موقت لیست الگو و ذخیره در جدول موقت کالاهای سند و یا بصورت مستقیم در سند اصلی
                if(IDSanad != 0)
                {
                    Params = new Dictionary<string, object>
                    {
                        { "@Si_Editor", userInfo.Si },
                        { "@Id_Hd", IDSanad },
                    };
                    ProcName = "dbo.AnbarDocDt_AcceptBOM";
                }
                else
                {
                    Params = new Dictionary<string, object>
                    {
                        { "@PersonId", userInfo.Si },
                        { "@Form", KndForm },
                    };
                    ProcName = "dbo.TempSelectKala_AcceptBOM";
                }

                var AcceptBOMRes = await DBS.GetReportRowAsync(ProcName, Params);

                return new JsonResult(AcceptBOMRes.ToJsonObject());

            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error"; VU = "_CommonView";
            }
            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = this.ViewData
            };
        }

        public async Task<IActionResult> OnGetFormProductKardexSearch()
        {
            ViewData["Switch"] = "FormProductKardexSearch";

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = this.ViewData
            };
        }

        public async Task<IActionResult> OnGetProductKardexSearch(string Filter)
        {// لیست محصولات فیلتر شده
            try
            {
                Params = new Dictionary<string, object>
                {
                    { "@Category", 0 },
                    { "@Prod", Filter },
                };
                ProcName = "dbo.Products_ListSearch";

                ListProducts = await DBS.GetReportAsync(ProcName, Params);
                if (ListProducts.Rows.Count == 0)
                {
                    ViewData["Switch"] = "MSG";
                    ViewData["MSG"] = "کالایی با مشخصات فوق پیدا نشد. شرایط جستجو را تغییر بدهید و دوباره گزارش بگیرید";

                    return new PartialViewResult
                    {
                        ViewName = "_CommonView",
                        ViewData = this.ViewData
                    };
                };

                ViewData["Switch"] = "KardexSearch";

            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error"; VU = "_CommonView";
            }

            return new PartialViewResult
            {
                ViewName = VU,
                ViewData = this.ViewData
            };

        }


        public async Task<IActionResult> OnGetKardexReport(
            string FromDate, string ToDate, int Id_Anbar, string Id_Kala)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@FromDate", FromDate ?? "" },
                    { "@ToDate", ToDate ?? "" },
                    { "@Id_Anbar", Id_Anbar },
                    { "@Id_Kala", Id_Kala ?? "" },
                };
                ProcName = "dbo.AnbarKala_Kardex";
                ListData = await DBS.GetReportAsync(ProcName, Params);
                ViewData["Switch"] = "KardexReport";
            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error";
                VU = "_CommonView";
            }

            return new PartialViewResult { ViewName = VU, ViewData = ViewData };
        }

    }
}
