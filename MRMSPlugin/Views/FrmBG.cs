using AutoCount.Authentication;
using DevExpress.Utils.Filtering;
using DevExpress.XtraCharts.Designer.Native;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoCount.Invoicing;
using AutoCount.Invoicing.Sales;
using DevExpress.Utils.Extensions;
using AutoCount.Data;
using System.IO;
using AutoCount.Invoicing.Sales.DeliveryOrder;
using DevExpress.XtraReports.UI;
using AutoCount.Tax;
using DevExpress.XtraReports;
using AutoCount.Report;
using DevExpress.Diagram.Core.Native;
using DevExpress.DataAccess.DataFederation;

namespace MRMSPlugin
{
    public partial class FrmBG : Form
    {
        //private UserSession _userSession;
        //private System.Windows.Forms.Timer _timer;
        //private string _email;
        //private string _currentId;

        //public FrmBG()
        //{
          
        //    InitializeTimer();
        //}

        //public FrmBG(UserSession userSession)
        //{
        //    InitializeComponent();


        //    _userSession = userSession;

        //    _email = CommonLib.GetCompanyEmail(_userSession.DBSetting);


        //    InitializeTimer();
        //}

        //protected override void OnLoad(EventArgs e)
        //{
        //    base.OnLoad(e);

        //    // Hide the form immediately after it loads
        //    this.Hide();
        //}

        //private void InitializeTimer()
        //{
        //    _timer = new System.Windows.Forms.Timer();
        //    _timer.Interval = 10000; // 60 seconds
        //    _timer.Tick += Timer_Tick;
        //    _timer.Start();
        //}

        //private async void Timer_Tick(object sender, EventArgs e)
        //{
        //    // Perform your background task here
            
        //    try
        //    {
        //        var isSync = await SyncOrder("process");

        //        if(!isSync)
        //        {
        //            await SyncOrder("pending");
        //        }

        //    }
        //    catch (HttpRequestException ex)
        //    {
        //        AutoCount.AppMessage.ShowMessage(ex.Message);

        //    }
        //}

        //private async Task<bool> SyncOrder(string type)
        //{
        //    string url = CommonLib.APIBASEURL + "/api/order/" + type + "?branch_id=" + _email;

        //    HttpClient client = new HttpClient();

        //    // Sending the GET request
        //    HttpResponseMessage response = await client.GetAsync(url);
        //    response.EnsureSuccessStatusCode();

        //    if (response.IsSuccessStatusCode)
        //    {
        //        // Reading the response as a string
        //        string responseBody = await response.Content.ReadAsStringAsync();

        //        if(string.IsNullOrEmpty(responseBody))
        //            return false;

        //        var order = JsonConvert.DeserializeObject<OrderSyncModel>(responseBody);

        //        if (order != null)
        //        {
        //            //if (_currentId == order.order.id.ToString()) return true;

        //            if(type == "process")
        //            {
        //                if(order.order.payment_method == "cod")
        //                {
        //                    NewSalesCashSales(order);
        //                }
        //                else
        //                {
        //                    NewSalesInvoice(order);
        //                }
        //            }
        //            else
        //            if(type == "pending")
        //            {
        //                NewSaleSalesOrder(order);
        //            }

        //            _currentId = order.order.id.ToString();

        //            return true;
        //        }
        //    }
        //    return false;
        //}

        //private async void NewSaleSalesOrder(OrderSyncModel source)
        //{
        //    try
        //    {
        //        string newDocStr = "<<New>>";
        //        AutoCount.Invoicing.Sales.SalesOrder.SalesOrderCommand cmd =
        //            AutoCount.Invoicing.Sales.SalesOrder.SalesOrderCommand.Create(_userSession, _userSession.DBSetting);
        //        AutoCount.Invoicing.Sales.SalesOrder.SalesOrder doc = cmd.AddNew();



        //        doc.DebtorCode = source.order.customer.api_account_no;
        //        doc.DocNo = newDocStr;
        //        doc.DocDate = source.order.created_at;
        //        doc.CurrencyRate = 1;
        //        doc.CurrencyCode = "MYR";
        //        doc.Agent = source.order.agentname;
        //        doc.InclusiveTax = true;

        //        source.detail.ForEach(s => AddSaleSalesOrderDetail(s, doc.AddDetail));
        //        doc.Save();

        //        NewDeliveryOrder(doc, source);
        //    }           
        //    catch(Exception ex)
        //    {
        //        var logModel = new ErrorLogModel()
        //        {
        //            message = "NEW DO LOG:" + ex.Message,
        //            model   = source
        //        };
                
        //        var content = new StringContent(CommonLib.ToJson(logModel), Encoding.UTF8, "application/json");

        //        HttpClient clientSync = new HttpClient();
        //        string urlSync = CommonLib.APIBASEURL + "/api/order/update-log";

        //        // Sending the GET request
        //        HttpResponseMessage responseSync = await clientSync.PostAsync(urlSync, content);
        //        responseSync.EnsureSuccessStatusCode();
        //    }
        //}

        //private void AddSaleSalesOrderDetail(Detail sourceDtl, Func<AutoCount.Invoicing.Sales.SalesOrder.SalesOrderDetail> addToDoc)
        //{
        //    AutoCount.Invoicing.Sales.SalesOrder.SalesOrderDetail dtl = addToDoc();

        //    dtl.ItemCode              = sourceDtl.Item;
        //    dtl.Description           = sourceDtl.Description ?? dtl.Description;            
            
        //    dtl.Qty                   = sourceDtl.Qty;
        //    dtl.UOM                   = sourceDtl.UOM;
        //    dtl.UnitPrice             = Decimal.Parse(sourceDtl.UnitPrice);
        //    dtl.Discount              = sourceDtl.Discount ?? dtl.Discount;
        //    dtl.SubTotal              = sourceDtl.SubTotal;
        //}

        //private async void NewDeliveryOrder(AutoCount.Invoicing.Sales.SalesOrder.SalesOrder source, OrderSyncModel model)
        //{
        //    AutoCount.Invoicing.Sales.TransferFrom transferFrom              = AutoCount.Invoicing.Sales.TransferFrom.SalesOrder;
        //    AutoCount.Invoicing.Sales.DeliveryOrder.DeliveryOrderCommand cmd = AutoCount.Invoicing.Sales.DeliveryOrder.DeliveryOrderCommand.Create(_userSession, _userSession.DBSetting);
        //    AutoCount.Invoicing.Sales.DeliveryOrder.DeliveryOrder doc        = cmd.AddNew();

        //    string newDocStr = "<<New>>";

        //    doc.DebtorCode   = source.DebtorCode;
        //    doc.DocNo        = newDocStr;
        //    doc.DocDate      = DateTime.Parse(model.order.delivery_datetime);
        //    doc.CurrencyRate = 1;
        //    doc.CurrencyCode = "MYR";
        //    doc.Agent        = source.Agent;
        //    doc.InclusiveTax = true;

        //    doc.FullTransfer(new string[] { source.DocNo }, transferFrom, FullTransferOption.FullDetails);

        //    doc.Save();

        //    OrderUpdateSyncModel syncModel = new OrderUpdateSyncModel()
        //    {
        //        model  = model,
        //        doc_id = doc.DocKey,
        //        id     = model.order.id.ToString(),
        //        type   = "DO",
        //        number = doc.DocNo
        //    };

        //    var content = new StringContent(CommonLib.ToJson(syncModel), Encoding.UTF8, "application/json");

        //    HttpClient clientSync = new HttpClient();
        //    string urlSync = CommonLib.APIBASEURL + "/api/order/update";

        //    // Sending the GET request
        //    HttpResponseMessage responseSync = await clientSync.PostAsync(urlSync, content);
        //    responseSync.EnsureSuccessStatusCode();

        //    if (responseSync.IsSuccessStatusCode)
        //    {
        //        string responseBodySync = await responseSync.Content.ReadAsStringAsync();

        //        if (responseBodySync != "OK")
        //        {
        //            AutoCount.AppMessage.ShowMessage(responseBodySync);

        //        }
        //    }
        //    else
        //    {
        //        AutoCount.AppMessage.ShowMessage(responseSync.ReasonPhrase);
        //    }

        //}

        //private async void NewSalesCashSales(OrderSyncModel model)
        //{
        //    var itemRec = await _userSession.DBSetting.GetFirstDataRowAsync(string.Format("SELECT * FROM DO WHERE DocNo='{0}'", model.order.api_do_id));

        //    AutoCount.Invoicing.Sales.TransferFrom transferFrom = AutoCount.Invoicing.Sales.TransferFrom.DeliveryOrder;
        //    AutoCount.Invoicing.Sales.CashSale.CashSaleCommand cmd = AutoCount.Invoicing.Sales.CashSale.CashSaleCommand.Create(_userSession, _userSession.DBSetting);
        //    AutoCount.Invoicing.Sales.CashSale.CashSale doc = cmd.AddNew();

        //    string newDocStr = "<<New>>";

        //    doc.DebtorCode   = model.order.customer.api_account_no;
        //    doc.DocNo        = newDocStr;
        //    doc.DocDate      = DateTime.Now; // model.order.updated_at;
        //    doc.CurrencyRate = 1;
        //    doc.CurrencyCode = "MYR";
        //    doc.Agent        = model.order.agentname;
        //    doc.InclusiveTax = true;

        //    doc.FullTransfer(new string[] { itemRec["DocNo"].ToString() }, transferFrom, FullTransferOption.FullDetails);

        //    doc.Save();

        //    OrderUpdateSyncModel syncModel = new OrderUpdateSyncModel()
        //    {
        //        model = model,
        //        doc_id = doc.DocKey,
        //        id = model.order.id.ToString(),
        //        type = "CS",
        //        number = doc.DocNo
        //    };

        //    var content = new StringContent(CommonLib.ToJson(syncModel), Encoding.UTF8, "application/json");

        //    HttpClient clientSync = new HttpClient();
        //    string urlSync = CommonLib.APIBASEURL + "/api/order/update";

        //    // Sending the GET request
        //    HttpResponseMessage responseSync = await clientSync.PostAsync(urlSync, content);
        //    responseSync.EnsureSuccessStatusCode();

        //    if (responseSync.IsSuccessStatusCode)
        //    {
        //        string responseBodySync = await responseSync.Content.ReadAsStringAsync();

        //        if (responseBodySync != "OK")
        //        {
        //            AutoCount.AppMessage.ShowMessage(responseBodySync);

        //        }
        //    }
        //    else
        //    {
        //        AutoCount.AppMessage.ShowMessage(responseSync.ReasonPhrase);
        //    }

        //}

        //private async void NewSalesInvoice(OrderSyncModel model)
        //{
        //    var itemRec = await _userSession.DBSetting.GetFirstDataRowAsync(string.Format("SELECT * FROM DO WHERE DocNo='{0}'", model.order.api_do_id));


        //    AutoCount.Invoicing.Sales.TransferFrom transferFrom = AutoCount.Invoicing.Sales.TransferFrom.DeliveryOrder;
        //    AutoCount.Invoicing.Sales.Invoice.InvoiceCommand cmd = AutoCount.Invoicing.Sales.Invoice.InvoiceCommand.Create(_userSession, _userSession.DBSetting);
        //    AutoCount.Invoicing.Sales.Invoice.Invoice doc = cmd.AddNew();

        //    string newDocStr = "<<New>>";

        //    doc.DebtorCode   = model.order.customer.api_account_no;
        //    doc.DocNo        = newDocStr;
        //    doc.DocDate      = DateTime.Now;  //model.order.updated_at;
        //    doc.CurrencyRate = 1;
        //    doc.CurrencyCode = "MYR";
        //    doc.Agent        = model.order.agentname;
        //    doc.InclusiveTax = true;

        //    doc.FullTransfer(new string[] { itemRec["DocNo"].ToString() }, transferFrom, FullTransferOption.FullDetails);

        //    doc.Save();

        //    OrderUpdateSyncModel syncModel = new OrderUpdateSyncModel()
        //    {
        //        model = model,
        //        doc_id = doc.DocKey,
        //        id = model.order.id.ToString(),
        //        type = "INV",
        //        number = doc.DocNo
        //    };

        //    var content = new StringContent(CommonLib.ToJson(syncModel), Encoding.UTF8, "application/json");

        //    HttpClient clientSync = new HttpClient();
        //    string urlSync = CommonLib.APIBASEURL + "/api/order/update";

        //    // Sending the GET request
        //    HttpResponseMessage responseSync = await clientSync.PostAsync(urlSync, content);
        //    responseSync.EnsureSuccessStatusCode();

        //    if (responseSync.IsSuccessStatusCode)
        //    {
        //        string responseBodySync = await responseSync.Content.ReadAsStringAsync();

        //        if (responseBodySync != "OK")
        //        {
        //            AutoCount.AppMessage.ShowMessage(responseBodySync);

        //        }
        //    }
        //    else
        //    {
        //        AutoCount.AppMessage.ShowMessage(responseSync.ReasonPhrase);
        //    }

        //}


        //protected override void OnFormClosing(FormClosingEventArgs e)
        //{
        //    // Clean up the timer
        //    if (_timer != null)
        //    {
        //        _timer.Stop();
        //        _timer.Dispose();
        //        _timer = null;
        //    }
        //    base.OnFormClosing(e);
        //}
    }
}