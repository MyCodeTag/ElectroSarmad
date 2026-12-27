using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Org.BouncyCastle.Asn1.Ocsp;
using Sarmad.Models;
using Sarmad.Services;
using System.Collections.Concurrent;
using System.Data;
using System.Reflection;

namespace Sarmad.Pages.Dayli
{
    public class RequestsModel : PageModel
    {
        private string ProcName = ""; private Dictionary<string, object>? Params;
        private string VU = "./Requests_View";

        public readonly int FormId = 8;
        public UserInfo userInfo = new UserInfo();
        public required FormData formData { get; set; }
        public List<MockRequestItem> SelectedItems { get; private set; } = new();

        public required DataTable ListData { get; set; }
        public required DataTable ListInv { get; set; }
        public required DataTable SearchProducts { get; set; }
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
                { "@Lg", 'Y' },
            };
            ProcName = "dbo.ComDt_InvList";
            ListInv = await DBS.GetReportAsync(ProcName, Params);

            return Page();
        }

        public async Task<IActionResult> OnGetWaitingList(int FromInvId, int ToInvId, int ReqNo, string Sharh, string PersonName, string DateFrom, string DateTo)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@FromInvId", FromInvId },
                    { "@ToInvId", ToInvId },
                    { "@ReqNo", ReqNo },
                    { "@Sharh", Sharh ?? "" },
                    { "@PersonName", PersonName ?? "" },
                    { "@DateFrom", DateFrom ?? "" },
                    { "@DateTo", DateTo ?? "" },
                };
                ProcName = "dbo.GoodsRequest_WaitingList";
                ListData = await DBS.GetReportAsync(ProcName, Params);
                ViewData["Switch"] = "WaitingList";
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
                ViewData = ViewData
            };
        }

        public async Task<IActionResult> OnGetGeneralRequestList(int FromInvId, int ToInvId, int ReqNo, string Sharh, string PersonFromAnbar, string PersonToAnbar, string DateFrom, string DateTo, byte Status = 100)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@FromInvId", FromInvId },
                    { "@ToInvId", ToInvId },
                    { "@ReqNo", ReqNo },
                    { "@Sharh", Sharh ?? "" },
                    { "@PersonFromAnbar", PersonFromAnbar ?? "" },
                    { "@PersonToAnbar", PersonToAnbar ?? "" },
                    { "@DateFrom", DateFrom ?? "" },
                    { "@DateTo", DateTo ?? "" },
                    { "@Status", Status },
                };
                ProcName = "dbo.GoodsRequest_Report";
                ListData = await DBS.GetReportAsync(ProcName, Params);
                await DBS.TestProcedure(ProcName, Params);
                ViewData["Switch"] = "GeneralRequestList";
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
                ViewData = ViewData
            };
        }

        public async Task<IActionResult> OnGetRequestDetails(string ID)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@PersonId", userInfo.Si },
                    { "@Si", ID },
                };
                ProcName = "dbo.GoodsRequest_Info";
                RowData = await DBS.GetReportRowAsync(ProcName, Params);

                Params = new Dictionary<string, object>
                {
                    { "@ReqId", ID },
                };
                ProcName = "dbo.GoodsRequestItems_List";
                ListData = await DBS.GetReportAsync(ProcName, Params);
                ViewData["ID"] = ID;
                ViewData["Switch"] = "RequestDetails";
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
                ViewData = ViewData
            };
        }

        public async Task<IActionResult> OnGetFormRequest(string ID)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                ViewData["ID"] = ID;
                ViewData["Switch"] = "FormRequest";
                // لیست انبارها
                Params = new Dictionary<string, object>
                {
                    { "@Lg", 'Y' },
                };
                ProcName = "dbo.ComDt_InvList";
                ListInv = await DBS.GetReportAsync(ProcName, Params);
                ViewData["Today"] = await DBS.Emruzasync();

                if(ID != "0")
                {
                    Params = new Dictionary<string, object>
                    {
                        { "@PersonId", userInfo.Si },
                        { "@Si", ID },
                    };
                    ProcName = "dbo.GoodsRequest_Info";
                    RowData = await DBS.GetReportRowAsync(ProcName, Params);


                    Params = new Dictionary<string, object>
                    {
                        { "@ReqId", ID },
                    };
                    ProcName = "dbo.GoodsRequestItems_List";
                    ListData = await DBS.GetReportAsync(ProcName, Params);
                }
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

        public async Task<IActionResult> OnGetRequestList(string ReqNumber, string FromDate, string ToDate, string FromAnbar, string Sharh, string Status)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");


                Params = new Dictionary<string, object>
                {
                    { "@PersonId", userInfo.Si },
                    { "@ReqNumber", ReqNumber },
                    { "@Status", Status },
                    { "@FromDate", FromDate },
                    { "@ToDate", ToDate },
                    { "@FromAnbar", FromAnbar },
                    { "@Sharh", Sharh },
                };
                ProcName = "dbo.GoodsRequest_MyRequest";

                ListData = await DBS.GetReportAsync(ProcName, Params);

                ViewData["Switch"] = "RequestList";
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
        public async Task<IActionResult> OnGetRequestItems(string ReqId)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                ViewData["ReqId"] = ReqId;

                if (ReqId == "0")
                {
                    Params = new Dictionary<string, object>
                    {
                        { "@PersonId", userInfo.Si },
                        { "@Form", "A" }
                    };
                    ProcName = "dbo.TempSelectKala_List";
                    ViewData["Switch"] = "RequestItems";
                }
                else
                {
                    Params = new Dictionary<string, object>
                    {
                        { "@ReqId", ReqId },
                    };
                    ProcName = "dbo.GoodsRequestItems_List";

                    ViewData["Switch"] = "RequestItems";
                }

                ListData = await DBS.GetReportAsync(ProcName, Params);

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

        public async Task<IActionResult> OnGetFormProductSearch(string ReqId)
        {
            ViewData["ReqId"] = ReqId;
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

                SearchProducts = await DBS.GetReportAsync(ProcName, Params);
                if (SearchProducts.Rows.Count == 0)
                {
                    ViewData["Switch"] = "MSG";
                    ViewData["MSG"] = "کالایی با مشخصات فوق پیدا نشد. شرایط جستجو را تغییر بدهید و دوباره گزارش بگیرید";

                    return new PartialViewResult
                    {
                        ViewName = "_CommonView",
                        ViewData = this.ViewData
                    };
                };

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

        public async Task<IActionResult> OnPostAddRequestItem(
            string KalaId,
            string Quantity,
            string Sharh,
            string ReqId
            )
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                return RedirectToPage("/LoginFast");

                if (ReqId == "0")
                {
                    Params = new Dictionary<string, object>
                    {
                        { "@PersonId", userInfo.Si },
                        { "@Id_Kala", KalaId },
                        { "@Id_BasteBandi", 0 },
                        { "@Nq", Quantity },
                        { "@Note", Sharh },
                        { "@Form", "R" }
                    };

                    ProcName = "dbo.TempSelectKala_Add";
                }
                else
                {
                    Params = new Dictionary<string, object>
                    {
                        { "@ReqId", ReqId },
                        { "@KalaId", KalaId },
                        { "@ReqQty", Quantity },
                        { "@Sharh", Sharh },
                    };

                    ProcName = "dbo.GoodsRequestItems_Add";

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


        public async Task<IActionResult> OnPostRemoveRequestItem(string Si, string ReqId)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo)) return RedirectToPage("/LoginFast");

                if (ReqId == "0")
                {
                    Params = new Dictionary<string, object>
                    {
                        { "@PersonId", userInfo.Si },
                        { "@Si", Si },
                    };

                    ProcName = "dbo.TempSelectKala_Delete";

                }
                else
                {
                    Params = new Dictionary<string, object>
                    {
                        { "@PersonId", userInfo.Si },
                        { "@ReqId", ReqId },
                        { "@Si", Si },
                    };

                    ProcName = "dbo.GoodsRequestItems_Delete";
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

        public async Task<IActionResult> OnPostRemoveRequest(string ReqId)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo)) return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@PersonId", userInfo.Si },
                    { "@Si", ReqId },
                };

                ProcName = "dbo.GoodsRequest_Delete";
                await DBS.TestProcedure(ProcName, Params);
                var Result = await DBS.GetReportRowAsync(ProcName, Params);

                return new JsonResult(Result.ToJsonObject());

            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                ViewData["Switch"] = "Error"; VU = "_CommonView";
            }
            return Content("OK");
        }

        public async Task<IActionResult> OnPostPreviewRequest(string ID, string FromInvId, string ToInvId, string Sharh)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@PersonId", userInfo.Si },
                    { "@Si", ID },
                    { "@FromInvId", FromInvId },
                    { "@ToInvId", ToInvId },
                    { "@Sharh", Sharh }
                };

                ProcName = "dbo.GoodsRequest_Update";

                var Result = await DBS.GetReportRowAsync(ProcName, Params);

                return new JsonResult(Result.ToJsonObject());
            }
            catch (Exception ex)
            {
                await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                return RedirectToPage("/Khata", new { returnUrl = Url.PageLink() });
            }
  
        }

        public async Task<IActionResult> OnPostRestStatus(string Si, byte Status)
        {
            try
            {
                if (!await DBS.CheckToken(HttpContext, userInfo))
                    return RedirectToPage("/LoginFast");

                Params = new Dictionary<string, object>
                {
                    { "@Si", Si },
                    { "@PersonId", userInfo.Si },
                    { "@Status", Status },
                };
                ProcName = "dbo.GoodsRequest_RestStatus";
                var result = await DBS.GetReportRowAsync(ProcName, Params);
                return new JsonResult(result.ToJsonObject());
            }
            catch (Exception ex)
            {
                ViewData["ERRComm"] = await DBS.LogErrorSaveAsync(ProcName, Params, Center.GetUserId(Request.Cookies["User.Sarmad.ir"]), FormId, MethodBase.GetCurrentMethod().Name, ex.Message);
                ViewData["ERRRes"] = ex.Message;
                return new JsonResult(new
                {
                    success = "notOK",
                    message = "تغییر وضعیت درخواست انجام نشد"
                });
            }
        }

        public class MockRequestItem
        {
            public string ProductId { get; set; } = "";
            public string Name { get; set; } = "";
            public string Description { get; set; } = "";
            public string Unit { get; set; } = "";
            public decimal Quantity { get; set; }
            public string Note { get; set; } = "";
        }
    }
}
