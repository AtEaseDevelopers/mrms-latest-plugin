using AutoCount.Authentication;
using Microsoft.Data.SqlClient;
using MRMSPlugin.Constants;
using MRMSPlugin.Controllers;
using MRMSPlugin.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Windows.Forms;

namespace MRMSPlugin
{
    [AutoCount.PlugIn.MenuItem("Sync Data", BeginNewGroup = true, MenuOrder = 99, ShowAsDialog = true)]
    public partial class FrmSyncData : Form
    {
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private UserSession _userSession;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private List<string> _dbAvailableDisplayTerms = new List<string>();

        public FrmSyncData()
        {
            InitializeComponent();
        }

        public FrmSyncData(UserSession userSession)
        {
            _userSession = userSession;

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button1.Location = new System.Drawing.Point(12, 26);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(163, 63);
            this.button1.TabIndex = 0;
            this.button1.Text = "Product Sync To Server";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button2.Location = new System.Drawing.Point(12, 26);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(437, 63);
            this.button2.TabIndex = 1;
            this.button2.Text = "Sync Item From Server";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button3.Location = new System.Drawing.Point(12, 112);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(163, 63);
            this.button3.TabIndex = 2;
            this.button3.Text = "Customer Sync To Server";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Visible = false;
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button4.Location = new System.Drawing.Point(12, 112);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(437, 63);
            this.button4.TabIndex = 3;
            this.button4.Text = "Sync Customer From Server";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button5.Location = new System.Drawing.Point(12, 199);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(437, 63);
            this.button5.TabIndex = 4;
            this.button5.Text = "Sync Supplier From Server";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_ClickAsync);
            // 
            // button6
            // 
            this.button6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button6.Location = new System.Drawing.Point(12, 284);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(437, 63);
            this.button6.TabIndex = 5;
            this.button6.Text = "Sync Quotation From Server";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button7
            // 
            this.button7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button7.Location = new System.Drawing.Point(12, 368);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(437, 63);
            this.button7.TabIndex = 6;
            this.button7.Text = "Sync Delivery Order From Server";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // button8
            // 
            this.button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button8.Location = new System.Drawing.Point(12, 454);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(437, 63);
            this.button8.TabIndex = 7;
            this.button8.Text = "Sync Sales Invoice From Server";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // button9
            // 
            this.button9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button9.Location = new System.Drawing.Point(12, 543);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(437, 63);
            this.button9.TabIndex = 8;
            this.button9.Text = "Sync Purchase Invoice From Server";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // button10
            // 
            this.button10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button10.Location = new System.Drawing.Point(12, 631);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(437, 63);
            this.button10.TabIndex = 9;
            this.button10.Text = "Sync Chart of Account From Server";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.button10_Click);
            // 
            // FrmSyncData
            // 
            this.ClientSize = new System.Drawing.Size(461, 711);
            this.Controls.Add(this.button10);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "FrmSyncData";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sync Data";
            this.ResumeLayout(false);

        }

        private async void button2_Click(object sender, EventArgs e)
        {
            FrmProgressBar progressBar = new FrmProgressBar();
            progressBar.lblTitle.Text = "Sync Item From Server";
            progressBar.Show();

            string logFilePath = $@"{Constant.BaseLogPath}SyncItem.txt";
            string url = $"{Constant.ApiBaseUrl}/item";

            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await TokenController.GetTokenAsync());

                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    List<Item> items = JsonConvert.DeserializeObject<List<Item>>(responseBody);

                    using (SqlConnection conn = new SqlConnection(Constant.ConnectionString))
                    {
                        conn.Open();

                        int index = 0;
                        foreach (var item in items)
                        {
                            index++;
                            UpdateProgressBar(progressBar, item.ItemCode, string.Empty, index, items.Count);

                            try
                            {
                                if (!RecordExists(conn, "Item", "ItemCode", item.ItemCode))
                                {
                                    InsertIntoItem(conn, item);
                                }
                            }
                            catch (Exception sqlEx)
                            {
                                LogError(logFilePath, item.Id, sqlEx, item);
                            }
                        }

                        FinalizeProgressBar(progressBar);
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                ShowError(progressBar, ex.Message);
            }
        }

        private async void button4_Click(object sender, EventArgs e)
        {
            FrmProgressBar progressBar = new FrmProgressBar();
            progressBar.lblTitle.Text = "Sync Customer From Server";
            progressBar.Show();

            string logFilePath = $@"{Constant.BaseLogPath}SyncCustomer.txt";
            string url = $"{Constant.ApiBaseUrl}/customer";

            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await TokenController.GetTokenAsync());

                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    List<Customer> customers = JsonConvert.DeserializeObject<List<Customer>>(responseBody);

                    using (SqlConnection conn = new SqlConnection(Constant.ConnectionString))
                    {
                        conn.Open();

                        int index = 0;
                        foreach (var customer in customers)
                        {
                            index++;
                            UpdateProgressBar(progressBar, customer.CustomerCompanyName ?? customer.CompanyCompanyName, customer.CompanyCompanyCode, index, customers.Count);

                            try
                            {
                                if (!RecordExists(conn, "GLMast", "AccNo", customer.CustomerCustomerCode))
                                {
                                    InsertIntoGLMast(conn, customer.CustomerCustomerCode, customer.CustomerCompanyName ?? customer.CompanyCompanyName, "SL", customer.CustomerCurrency);
                                }

                                if (!RecordExists(conn, "Debtor", "AccNo", customer.CustomerCustomerCode))
                                {
                                    InsertIntoDebtor(conn, customer);
                                }
                            }
                            catch (Exception sqlEx)
                            {
                                LogError(logFilePath, customer.CustomerId, sqlEx, customer);
                            }
                        }

                        FinalizeProgressBar(progressBar);
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                ShowError(progressBar, ex.Message);
            }
        }

        private async void button5_ClickAsync(object sender, EventArgs e)
        {
            FrmProgressBar progressBar = new FrmProgressBar();
            progressBar.lblTitle.Text = "Sync Supplier From Server";
            progressBar.Show();

            string logFilePath = $@"{Constant.BaseLogPath}SyncSupplier.txt";
            string url = $"{Constant.ApiBaseUrl}/supplier";

            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await TokenController.GetTokenAsync());

                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    List<Supplier> suppliers = JsonConvert.DeserializeObject<List<Supplier>>(responseBody);

                    using (SqlConnection conn = new SqlConnection(Constant.ConnectionString))
                    {
                        conn.Open();

                        int index = 0;

                        foreach (var supplier in suppliers)
                        {
                            index++;
                            UpdateProgressBar(progressBar, supplier.SupplierCompanyName ?? supplier.CompanyCompanyName, supplier.SupplierSupplierCode, index, suppliers.Count);

                            try
                            {
                                if (!RecordExists(conn, "GLMast", "AccNo", supplier.SupplierSupplierCode))
                                {
                                    InsertIntoGLMast(conn, supplier.SupplierSupplierCode, supplier.SupplierCompanyName ?? supplier.CompanyCompanyName, "CL", supplier.SupplierCurrency);
                                }

                                if (!RecordExists(conn, "Creditor", "AccNo", supplier.SupplierSupplierCode))
                                {
                                    InsertIntoCreditor(conn, supplier);
                                }
                            }
                            catch (Exception sqlEx)
                            {
                                LogError(logFilePath, supplier.SupplierId, sqlEx, supplier);
                            }
                        }

                        FinalizeProgressBar(progressBar);
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                ShowError(progressBar, ex.Message);
            }
        }

        private async void button6_Click(object sender, EventArgs e)
        {
            FrmProgressBar progressBar = new FrmProgressBar();
            progressBar.lblTitle.Text = "Sync Quotation From Server";
            progressBar.Show();

            string logFilePath = $@"{Constant.BaseLogPath}SyncQuotation.txt";
            string url = $"{Constant.ApiBaseUrl}/quotation";

            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await TokenController.GetTokenAsync());

                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    List<Quotation> quotations = JsonConvert.DeserializeObject<List<Quotation>>(responseBody);

                    using (SqlConnection conn = new SqlConnection(Constant.ConnectionString))
                    {
                        conn.Open();

                        int index = 0;

                        foreach (var quotation in quotations)
                        {
                            index++;
                            UpdateProgressBar(progressBar, quotation.QuotationQuotationNo, string.Empty, index, quotations.Count);

                            try
                            {
                                if (!RecordExists(conn, "QT", "DocNo", quotation.QuotationQuotationNo))
                                {
                                    InsertIntoQuotation(conn, quotation);
                                }
                            }
                            catch (Exception sqlEx)
                            {
                                LogError(logFilePath, quotation.QuotationId, sqlEx, quotation);
                            }
                        }

                        FinalizeProgressBar(progressBar);
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                ShowError(progressBar, ex.Message);
            }
        }

        private async void button7_Click(object sender, EventArgs e)
        {
            FrmProgressBar progressBar = new FrmProgressBar();
            progressBar.lblTitle.Text = "Sync Delivery Order From Server";
            progressBar.Show();

            string logFilePath = $@"{Constant.BaseLogPath}SyncDeliveryOrder.txt";
            string url = $"{Constant.ApiBaseUrl}/deliveryOrder";

            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await TokenController.GetTokenAsync());

                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    List<DeliveryOrder> deliveryOrders = JsonConvert.DeserializeObject<List<DeliveryOrder>>(responseBody);

                    using (SqlConnection conn = new SqlConnection(Constant.ConnectionString))
                    {
                        conn.Open();

                        int index = 0;

                        foreach (var deliveryOrder in deliveryOrders)
                        {
                            index++;
                            UpdateProgressBar(progressBar, deliveryOrder.DeliveryOrderNo, string.Empty, index, deliveryOrders.Count);

                            try
                            {
                                if (!RecordExists(conn, "DO", "DocNo", deliveryOrder.DeliveryOrderNo))
                                {
                                    InsertIntoDeliveryOrder(conn, deliveryOrder);
                                }
                            }
                            catch (Exception sqlEx)
                            {
                                LogError(logFilePath, deliveryOrder.DeliveryOrderId, sqlEx, deliveryOrder);
                            }
                        }

                        FinalizeProgressBar(progressBar);
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                ShowError(progressBar, ex.Message);
            }
        }

        private async void button8_Click(object sender, EventArgs e)
        {
            FrmProgressBar progressBar = new FrmProgressBar();
            progressBar.lblTitle.Text = "Sync Sales Invoice From Server";
            progressBar.Show();

            string logFilePath = $@"{Constant.BaseLogPath}SyncSalesInvoice.txt";
            string url = $"{Constant.ApiBaseUrl}/salesInvoice";

            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await TokenController.GetTokenAsync());

                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    List<SalesInvoice> salesInvoices = JsonConvert.DeserializeObject<List<SalesInvoice>>(responseBody);

                    using (SqlConnection conn = new SqlConnection(Constant.ConnectionString))
                    {
                        conn.Open();

                        int index = 0;

                        foreach (var salesInvoice in salesInvoices)
                        {
                            index++;
                            UpdateProgressBar(progressBar, salesInvoice.DeliveryOrderNo, string.Empty, index, salesInvoices.Count);

                            try
                            {
                                if (!RecordExists(conn, "SO", "DocNo", salesInvoice.SalesInvoiceSalesInvoiceNo))
                                {
                                    InsertIntoSalesInvoice(conn, salesInvoice);
                                }
                            }
                            catch (Exception sqlEx)
                            {
                                LogError(logFilePath, salesInvoice.SalesInvoiceId, sqlEx, salesInvoice);
                            }
                        }

                        FinalizeProgressBar(progressBar);
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                ShowError(progressBar, ex.Message);
            }
        }

        private async void button9_Click(object sender, EventArgs e)
        {
            FrmProgressBar progressBar = new FrmProgressBar();
            progressBar.lblTitle.Text = "Sync Purchase Invoice From Server";
            progressBar.Show();

            string logFilePath = $@"{Constant.BaseLogPath}SyncPurchaseInvoice.txt";
            string url = $"{Constant.ApiBaseUrl}/purchaseInvoice";

            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await TokenController.GetTokenAsync());

                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    List<PurchaseInvoice> purchaseInvoices = JsonConvert.DeserializeObject<List<PurchaseInvoice>>(responseBody);

                    using (SqlConnection conn = new SqlConnection(Constant.ConnectionString))
                    {
                        conn.Open();

                        int index = 0;

                        foreach (var purchaseInvoice in purchaseInvoices)
                        {
                            index++;
                            UpdateProgressBar(progressBar, purchaseInvoice.PurchaseInvoiceInvoiceNo, string.Empty, index, purchaseInvoices.Count);

                            try
                            {
                                if (!RecordExists(conn, "PO", "DocNo", purchaseInvoice.PurchaseInvoiceInvoiceNo))
                                {
                                    InsertIntoPurchaseInvoice(conn, purchaseInvoice);
                                }
                            }
                            catch (Exception sqlEx)
                            {
                                LogError(logFilePath, purchaseInvoice.PurchaseInvoiceId, sqlEx, purchaseInvoice);
                            }
                        }

                        FinalizeProgressBar(progressBar);
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                ShowError(progressBar, ex.Message);
            }
        }

        private async void button10_Click(object sender, EventArgs e)
        {
            FrmProgressBar progressBar = new FrmProgressBar();
            progressBar.lblTitle.Text = "Sync Chart of Account From Server";
            progressBar.Show();

            string logFilePath = $@"{Constant.BaseLogPath}SyncChartOfAccount.txt";
            string url = $"{Constant.ApiBaseUrl}/chartOfAccount";

            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await TokenController.GetTokenAsync());

                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    List<ChartOfAccount> chartOfAccounts = JsonConvert.DeserializeObject<List<ChartOfAccount>>(responseBody);

                    using (SqlConnection conn = new SqlConnection(Constant.ConnectionString))
                    {
                        conn.Open();

                        int index = 0;

                        foreach (var chartOfAccount in chartOfAccounts)
                        {
                            index++;
                            UpdateProgressBar(progressBar, chartOfAccount.AccountNo, string.Empty, index, chartOfAccounts.Count);

                            try
                            {
                                if (!RecordExists(conn, "GLMast", "AccNo", chartOfAccount.AccountNo))
                                {
                                    InsertIntoGLMast(conn, chartOfAccount.AccountNo ?? "NA", chartOfAccount.Description ?? "NA", chartOfAccount.Type ?? "NA", chartOfAccount.CurrencyCode ?? "MYR");
                                }
                            }
                            catch (Exception sqlEx)
                            {
                                LogError(logFilePath, chartOfAccount.Id, sqlEx, chartOfAccount);
                            }
                        }

                        FinalizeProgressBar(progressBar);
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                ShowError(progressBar, ex.Message);
            }
        }

        private void UpdateProgressBar(FrmProgressBar progressBar, string name, string code, int index, int total)
        {
            progressBar.Invoke((Action)(() =>
            {
                progressBar.lblTitle.Text = $"{name}: {code}";
                progressBar.progressBar1.Value = (int)((index / (double)total) * 100);
            }));
        }

        private bool RecordExists(SqlConnection conn, string tableName, string columnName, string value)
        {
            string query = $"SELECT COUNT(*) FROM {tableName} WHERE {columnName} = @Value";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Value", value);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        private void InsertIntoGLMast(SqlConnection conn, string accNo, string description, string accType, string currencyCode)
        {
            string query = @"INSERT INTO GLMast (AccNo, Description, AccType, Guid, CurrencyCode)
                     VALUES (@AccNo, @Description, @AccType, @Guid, @CurrencyCode)";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@AccNo", accNo);
                cmd.Parameters.AddWithValue("@Description", description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@AccType", accType);
                cmd.Parameters.AddWithValue("@CurrencyCode", currencyCode ?? "MYR");
                cmd.Parameters.AddWithValue("@Guid", Guid.NewGuid().ToString().ToUpper());

                cmd.ExecuteNonQuery();
            }
        }

        private string ConvertToAutoCountDisplayTermFormat(SqlConnection conn, string term)
        {
            // Load terms from the database if the list is empty
            if (_dbAvailableDisplayTerms.Count <= 0)
            {
                LoadDisplayTermsFromDatabase(conn);
            }

            // Determine the display term based on the input
            string displayTerm = DetermineDisplayTerm(term);

            // Insert the term into the database if it doesn't already exist
            if (!_dbAvailableDisplayTerms.Contains(displayTerm))
            {
                InsertIntoTerms(conn, displayTerm);
            }

            return displayTerm;
        }

        private void LoadDisplayTermsFromDatabase(SqlConnection conn)
        {
            string query = "SELECT DisplayTerm FROM Terms";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        _dbAvailableDisplayTerms.Add(reader["DisplayTerm"].ToString());
                    }
                }
            }
        }

        private string DetermineDisplayTerm(string term)
        {
            // Handle null or whitespace terms
            if (string.IsNullOrWhiteSpace(term))
            {
                return "C.O.D.";
            }

            term = term.Trim();

            // Handle numeric terms (e.g., "30 Days", "45 Days")
            if (term.EndsWith("Days", StringComparison.OrdinalIgnoreCase))
            {
                string numericPart = term.Split(' ')[0];
                if (int.TryParse(numericPart, out int days))
                {
                    return $"Net {days} days";
                }
            }

            // Default term if no specific format is matched
            return "C.O.D.";
        }

        private void InsertIntoTerms(SqlConnection conn, string displayTerm)
        {
            string query = @"INSERT INTO Terms (DisplayTerm, Terms, LastUpdate)
                     VALUES (@DisplayTerm, @Terms, @LastUpdate)";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@DisplayTerm", displayTerm);
                cmd.Parameters.AddWithValue("@Terms", displayTerm);
                cmd.Parameters.AddWithValue("@LastUpdate", 0);

                int rowsInserted = cmd.ExecuteNonQuery();

                if (rowsInserted > 0)
                {
                    _dbAvailableDisplayTerms.Add(displayTerm);
                }
            }
        }

        private void LogError(string logFilePath, int entityId, Exception ex, object entity = null)
        {
            string errorDetails = $"[{DateTime.Now}] SQL Error for Entity {entityId}: {ex.Message}\n";

            if (entity != null)
            {
                errorDetails += $"Entity Details: {JsonConvert.SerializeObject(entity, Formatting.Indented)}\n";
            }

            errorDetails += $"Stack Trace: {ex.StackTrace}\n";

            File.AppendAllText(logFilePath, errorDetails);
        }

        private void FinalizeProgressBar(FrmProgressBar progressBar)
        {
            progressBar.Invoke((Action)(() =>
            {
                progressBar.Close();
            }));
        }

        private void ShowError(FrmProgressBar progressBar, string errorMessage)
        {
            progressBar.Invoke((Action)(() =>
            {
                AutoCount.AppMessage.ShowErrorMessage($"Request error: {errorMessage}");
                progressBar.Close();
            }));
        }

        private string[] GetAddressChunks(string address)
        {
            // Create an array of 4 chunks
            string[] addressChunks = new string[4];

            // Handle null or white space address
            if (string.IsNullOrWhiteSpace(address))
            {
                // Log a warning if needed
                return addressChunks; // Return an array with 4 null values
            }

            // Define chunk size
            int chunkSize = 40;

            // Loop through and create 4 chunks
            for (int i = 0; i < 4; i++)
            {
                // Get the chunk of the address or null if the address is too short
                if (address.Length > i * chunkSize)
                {
                    addressChunks[i] = address.Substring(i * chunkSize, Math.Min(chunkSize, address.Length - i * chunkSize));
                }
                else
                {
                    addressChunks[i] = null;
                }
            }

            return addressChunks;
        }

        private void InsertIntoItem(SqlConnection conn, Item item)
        {
            string query = @"INSERT INTO Item (ItemCode, DocKey, StockControl, HasSerialNo, HasBatchNo, DutyRate, CostingMethod, SalesUOM, PurchaseUOM, ReportUOM, LastModified, LastModifiedUserID, CreatedTimeStamp, CreatedUserID, IsActive, LastUpdate, Guid, BaseUOM, BackOrderControl, Description, TaxCode, PurchaseTaxCode, TariffCode) 
                     VALUES (@ItemCode, @DocKey, @StockControl, @HasSerialNo, @HasBatchNo, @DutyRate, @CostingMethod, @SalesUOM, @PurchaseUOM, @ReportUOM, @LastModified, @LastModifiedUserID, @CreatedTimeStamp, @CreatedUserID, @IsActive, @LastUpdate, @Guid, @BaseUOM, @BackOrderControl, @Description, @TaxCode, @PurchaseTaxCode, @TariffCode);";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                // non-nullable columns
                cmd.Parameters.AddWithValue("@ItemCode", item.ItemCode);
                cmd.Parameters.AddWithValue("@DocKey", 0);
                cmd.Parameters.AddWithValue("@StockControl", "F");
                cmd.Parameters.AddWithValue("@HasSerialNo", "F");
                cmd.Parameters.AddWithValue("@HasBatchNo", "F");
                cmd.Parameters.AddWithValue("@DutyRate", 0);
                cmd.Parameters.AddWithValue("@CostingMethod", 0);
                cmd.Parameters.AddWithValue("@SalesUOM", item.ItemUom);
                cmd.Parameters.AddWithValue("@PurchaseUOM", item.ItemUom);
                cmd.Parameters.AddWithValue("@ReportUOM", item.ItemUom);
                cmd.Parameters.AddWithValue("@LastModified", DateTime.Now);
                cmd.Parameters.AddWithValue("@LastModifiedUserID", "ADMIN");
                cmd.Parameters.AddWithValue("@CreatedTimeStamp", DateTime.Now);
                cmd.Parameters.AddWithValue("@CreatedUserID", "ADMIN");
                cmd.Parameters.AddWithValue("@IsActive", item.Status == 1 ? "T" : "F");
                cmd.Parameters.AddWithValue("@LastUpdate", 1);
                cmd.Parameters.AddWithValue("@Guid", Guid.NewGuid().ToString().ToUpper());
                cmd.Parameters.AddWithValue("@BaseUOM", item.ItemUom);
                cmd.Parameters.AddWithValue("@BackOrderControl", "T");

                // nullable columns
                cmd.Parameters.AddWithValue("@Description", item.ItemDescription ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TaxCode", item.SupplyTaxCode ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PurchaseTaxCode", item.PurchaseTaxCode ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TariffCode", item.TariffCode ?? (object)DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        private void InsertIntoDebtor(SqlConnection conn, Customer customer)
        {
            string query = @"INSERT INTO Debtor (AccNo, DisplayTerm, CurrencyCode, AllowExceedCreditLimit, DiscountPercent, LastModified, LastModifiedUserID, CreatedTimeStamp, CreatedUserID, HasBonusPoint, IsGroupCompany, IsActive, LastUpdate, InclusiveTax, RoundingMethod, Guid, CompanyName, RegisterNo, EmailAddress, Address1, Address2, Address3, Address4, WebURL, Phone1, Phone2) 
                     VALUES (@AccNo, @DisplayTerm, @CurrencyCode, @AllowExceedCreditLimit, @DiscountPercent, @LastModified, @LastModifiedUserID, @CreatedTimeStamp, @CreatedUserID, @HasBonusPoint, @IsGroupCompany, @IsActive, @LastUpdate, @InclusiveTax, @RoundingMethod, @Guid, @CompanyName, @RegisterNo, @EmailAddress, @Address1, @Address2, @Address3, @Address4, @WebURL, @Phone1, @Phone2);";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                // non-nullable columns
                cmd.Parameters.AddWithValue("@AccNo", customer.CustomerCustomerCode);
                cmd.Parameters.AddWithValue("@DisplayTerm", ConvertToAutoCountDisplayTermFormat(conn, customer.CustomerCreditTerm));
                cmd.Parameters.AddWithValue("@CurrencyCode", customer.CustomerCurrency ?? "MYR");
                cmd.Parameters.AddWithValue("@AllowExceedCreditLimit", true);
                cmd.Parameters.AddWithValue("@DiscountPercent", 0);
                cmd.Parameters.AddWithValue("@LastModified", DateTime.Now);
                cmd.Parameters.AddWithValue("@LastModifiedUserID", "ADMIN");
                cmd.Parameters.AddWithValue("@CreatedTimeStamp", DateTime.Now);
                cmd.Parameters.AddWithValue("@CreatedUserID", "ADMIN");
                cmd.Parameters.AddWithValue("@HasBonusPoint", true);
                cmd.Parameters.AddWithValue("@IsGroupCompany", false);
                cmd.Parameters.AddWithValue("@IsActive", true);
                cmd.Parameters.AddWithValue("@LastUpdate", 1);
                cmd.Parameters.AddWithValue("@InclusiveTax", true);
                cmd.Parameters.AddWithValue("@RoundingMethod", 0);
                cmd.Parameters.AddWithValue("@Guid", Guid.NewGuid().ToString().ToUpper());

                // nullable columns
                cmd.Parameters.AddWithValue("@CompanyName", customer.CustomerCompanyName ?? customer.CompanyCompanyName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@RegisterNo", customer.CustomerRegistrationNumber ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@EmailAddress", customer.CustomerCompanyEmail ?? customer.CustomerContactContactEmail ?? customer.CompanyEmail ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Address1", customer.CustomerAddressAddress1 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Address2", customer.CustomerAddressAddress2 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Address3", customer.CustomerAddressAddress3 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Address4", customer.CustomerAddressAddress4 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@WebURL", customer.CompanyWebsite ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone1", customer.CompanyPhone1 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone2", customer.CompanyPhone2 ?? (object)DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        private void InsertIntoCreditor(SqlConnection conn, Supplier supplier)
        {
            string[] addressChunks = GetAddressChunks(supplier.SupplierContactContactAddress);

            string query = @"INSERT INTO Creditor (AccNo, DisplayTerm, CurrencyCode, AllowExceedCreditLimit, DiscountPercent, LastModified, LastModifiedUserID, CreatedTimeStamp, CreatedUserID, IsGroupCompany, IsActive, LastUpdate, InclusiveTax, RoundingMethod, CompanyName, RegisterNo, Address1, Address2, Address3, Address4, Attention, Phone1, NatureOfBusiness, EmailAddress) 
                     VALUES (@AccNo, @DisplayTerm, @CurrencyCode, @AllowExceedCreditLimit, @DiscountPercent, @LastModified, @LastModifiedUserID, @CreatedTimeStamp, @CreatedUserID, @IsGroupCompany, @IsActive, @LastUpdate, @InclusiveTax, @RoundingMethod, @CompanyName, @RegisterNo, @Address1, @Address2, @Address3, @Address4, @Attention, @Phone1, @NatureOfBusiness, @EmailAddress);";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                // non-nullable columns
                cmd.Parameters.AddWithValue("@AccNo", supplier.SupplierSupplierCode);
                cmd.Parameters.AddWithValue("@DisplayTerm", ConvertToAutoCountDisplayTermFormat(conn, supplier.SupplierCreditTerm));
                cmd.Parameters.AddWithValue("@CurrencyCode", supplier.SupplierCurrency ?? "MYR");
                cmd.Parameters.AddWithValue("@AllowExceedCreditLimit", true);
                cmd.Parameters.AddWithValue("@DiscountPercent", 0);
                cmd.Parameters.AddWithValue("@LastModified", DateTime.Now);
                cmd.Parameters.AddWithValue("@LastModifiedUserID", "ADMIN");
                cmd.Parameters.AddWithValue("@CreatedTimeStamp", DateTime.Now);
                cmd.Parameters.AddWithValue("@CreatedUserID", "ADMIN");
                cmd.Parameters.AddWithValue("@IsGroupCompany", false);
                cmd.Parameters.AddWithValue("@IsActive", true);
                cmd.Parameters.AddWithValue("@LastUpdate", 1);
                cmd.Parameters.AddWithValue("@InclusiveTax", true);
                cmd.Parameters.AddWithValue("@RoundingMethod", 0);

                // nullable columns
                cmd.Parameters.AddWithValue("@CompanyName", supplier.SupplierCompanyName ?? supplier.CompanyCompanyName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@RegisterNo", supplier.SupplierRegistrationNumber ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Address1", addressChunks[0] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Address2", addressChunks[1] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Address3", addressChunks[2] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Address4", addressChunks[3] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Attention", supplier.SupplierContactContactName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone1", supplier.SupplierContactContactNumber ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@NatureOfBusiness", supplier.SupplierSupplierType ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@EmailAddress", supplier.SupplierCompanyEmail ?? supplier.SupplierContactContactEmail ?? supplier.CompanyEmail ?? (object)DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        private void InsertIntoQuotation(SqlConnection conn, Quotation quotation)
        {
            string[] billingAddressChunks = GetAddressChunks(quotation.CustomerBillingAddress ?? quotation.CustomerAddressAddress ?? quotation.CompanyAddress);
            string[] deliveryAddressChunks = GetAddressChunks(quotation.QuotationDeliveryAddress ?? quotation.QuotationManualDeliveryAddress);

            string query = @"INSERT INTO QT (DocKey, DocNo, DocDate, DisplayTerm, CurrencyCode, CurrencyRate, Transferable, PrintCount, Cancelled, LastModified, LastModifiedUserID, CreatedTimeStamp, CreatedUserID, CanSync, LastUpdate, Guid, ToTaxCurrencyRate, InclusiveTax, RoundingMethod, IsRoundAdj, DebtorCode, DebtorName, Phone1, InvAddr1, InvAddr2, InvAddr3, InvAddr4, Attention, DeliverAddr1, DeliverAddr2, DeliverAddr3, DeliverAddr4, DeliverPhone1, PaymentTerm, Total, Tax, Note)
                    VALUES (@DocKey, @DocNo, @DocDate, @DisplayTerm, @CurrencyCode, @CurrencyRate, @Transferable, @PrintCount, @Cancelled, @LastModified, @LastModifiedUserID, @CreatedTimeStamp, @CreatedUserID, @CanSync, @LastUpdate, @Guid, @ToTaxCurrencyRate, @InclusiveTax, @RoundingMethod, @IsRoundAdj, @DebtorCode, @DebtorName, @Phone1, @InvAddr1, @InvAddr2, @InvAddr3, @InvAddr4, @Attention, @DeliverAddr1, @DeliverAddr2, @DeliverAddr3, @DeliverAddr4, @DeliverPhone1, @PaymentTerm, @Total, @Tax, @Note);";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                // non-nullable columns
                cmd.Parameters.AddWithValue("@DocKey", quotation.QuotationId);
                cmd.Parameters.AddWithValue("@DocNo", quotation.QuotationQuotationNo);
                cmd.Parameters.AddWithValue("@DocDate", quotation.QuotationDate ?? quotation.QuotationCreatedAt);
                cmd.Parameters.AddWithValue("@DisplayTerm", ConvertToAutoCountDisplayTermFormat(conn, quotation.QuotationCreditTerm ?? quotation.CustomerCreditTerm));
                cmd.Parameters.AddWithValue("@CurrencyCode", quotation.CustomerCurrency ?? "MYR");
                cmd.Parameters.AddWithValue("@CurrencyRate", quotation.QuotationExchangeRate ?? 0);
                cmd.Parameters.AddWithValue("@Transferable", "F");
                cmd.Parameters.AddWithValue("@PrintCount", 0);
                cmd.Parameters.AddWithValue("@Cancelled", "F");
                cmd.Parameters.AddWithValue("@LastModified", DateTime.Now);
                cmd.Parameters.AddWithValue("@LastModifiedUserID", "ADMIN");
                cmd.Parameters.AddWithValue("@CreatedTimeStamp", DateTime.Now);
                cmd.Parameters.AddWithValue("@CreatedUserID", "ADMIN");
                cmd.Parameters.AddWithValue("@CanSync", "T");
                cmd.Parameters.AddWithValue("@LastUpdate", 0);
                cmd.Parameters.AddWithValue("@Guid", Guid.NewGuid().ToString().ToUpper());
                cmd.Parameters.AddWithValue("@ToTaxCurrencyRate", quotation.QuotationTax ?? 0);
                cmd.Parameters.AddWithValue("@InclusiveTax", quotation.QuotationTax > 0.00m ? "T" : "F");
                cmd.Parameters.AddWithValue("@RoundingMethod", 0);
                cmd.Parameters.AddWithValue("@IsRoundAdj", "F");

                // nullable columns
                cmd.Parameters.AddWithValue("@DebtorCode", quotation.CustomerCustomerCode ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DebtorName", quotation.CustomerCompanyName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone1", quotation.CompanyPhone1 ?? quotation.CompanyPhone2 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr1", billingAddressChunks[0] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr2", billingAddressChunks[1] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr3", billingAddressChunks[2] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr4", billingAddressChunks[3] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Attention", quotation.QuotationAttention ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr1", deliveryAddressChunks[0] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr2", deliveryAddressChunks[1] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr3", deliveryAddressChunks[2] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr4", deliveryAddressChunks[3] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverPhone1", quotation.CompanyPhone1 ?? quotation.CompanyPhone2 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PaymentTerm", quotation.CustomerCreditTerm ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Total", quotation.QuotationTotal ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Tax", quotation.QuotationTax ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Note", quotation.QuotationItemsRaw ?? (object)DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        private void InsertIntoDeliveryOrder(SqlConnection conn, DeliveryOrder deliveryOrder)
        {
            string[] billingAddressChunks = GetAddressChunks(deliveryOrder.CustomerBillingAddress ?? deliveryOrder.CustomerAddressAddress ?? deliveryOrder.CompanyAddress);
            string[] deliveryAddressChunks = GetAddressChunks(deliveryOrder.DeliveryOrderDeliveryAddress ?? deliveryOrder.DeliveryOrderManualDeliveryAddress);

            string query = @"INSERT INTO DO (DocKey, DocNo, DocDate, DebtorCode, DisplayTerm, CurrencyCode, CurrencyRate, PostToStock, Transferable, PrintCount, Cancelled, LastModified, LastModifiedUserID, CreatedTimeStamp, CreatedUserID, CanSync, LastUpdate, Guid, ToTaxCurrencyRate, InclusiveTax, RoundingMethod, DebtorName, InvAddr1, InvAddr2, InvAddr3, InvAddr4, Phone1, Attention, DeliverAddr1, DeliverAddr2, DeliverAddr3, DeliverAddr4, DeliverPhone1, Total, Tax, Note) 
                VALUES (@DocKey, @DocNo, @DocDate, @DebtorCode, @DisplayTerm, @CurrencyCode, @CurrencyRate, @PostToStock, @Transferable, @PrintCount, @Cancelled, @LastModified, @LastModifiedUserID, @CreatedTimeStamp, @CreatedUserID, @CanSync, @LastUpdate, @Guid, @ToTaxCurrencyRate, @InclusiveTax, @RoundingMethod, @DebtorName, @InvAddr1, @InvAddr2, @InvAddr3, @InvAddr4, @Phone1, @Attention, @DeliverAddr1, @DeliverAddr2, @DeliverAddr3, @DeliverAddr4, @DeliverPhone1, @Total, @Tax, @Note);";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                // non-nullable columns
                cmd.Parameters.AddWithValue("@DocKey", deliveryOrder.DeliveryOrderId);
                cmd.Parameters.AddWithValue("@DocNo", deliveryOrder.DeliveryOrderNo);
                cmd.Parameters.AddWithValue("@DocDate", deliveryOrder.DeliveryOrderDate ?? deliveryOrder.DeliveryOrderCreatedAt);
                cmd.Parameters.AddWithValue("@DebtorCode", deliveryOrder.CustomerCustomerCode);
                cmd.Parameters.AddWithValue("@DisplayTerm", ConvertToAutoCountDisplayTermFormat(conn, deliveryOrder.DeliveryOrderCreditTerm ?? deliveryOrder.CustomerCreditTerm));
                cmd.Parameters.AddWithValue("@CurrencyCode", deliveryOrder.CustomerCurrency ?? "MYR");
                cmd.Parameters.AddWithValue("@CurrencyRate", deliveryOrder.DeliveryOrderExchangeRate ?? 0);
                cmd.Parameters.AddWithValue("@PostToStock", "F");
                cmd.Parameters.AddWithValue("@Transferable", "F");
                cmd.Parameters.AddWithValue("@PrintCount", 0);
                cmd.Parameters.AddWithValue("@Cancelled", "F");
                cmd.Parameters.AddWithValue("@LastModified", DateTime.Now);
                cmd.Parameters.AddWithValue("@LastModifiedUserID", "ADMIN");
                cmd.Parameters.AddWithValue("@CreatedTimeStamp", DateTime.Now);
                cmd.Parameters.AddWithValue("@CreatedUserID", "ADMIN");
                cmd.Parameters.AddWithValue("@CanSync", "T");
                cmd.Parameters.AddWithValue("@LastUpdate", 0);
                cmd.Parameters.AddWithValue("@Guid", Guid.NewGuid().ToString().ToUpper());
                cmd.Parameters.AddWithValue("@ToTaxCurrencyRate", deliveryOrder.DeliveryOrderTax ?? 0);
                cmd.Parameters.AddWithValue("@InclusiveTax", deliveryOrder.DeliveryOrderTax > 0.00m ? "T" : "F");
                cmd.Parameters.AddWithValue("@RoundingMethod", 0);

                // nullable columns
                cmd.Parameters.AddWithValue("@DebtorName", deliveryOrder.CustomerCompanyName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr1", billingAddressChunks[0] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr2", billingAddressChunks[1] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr3", billingAddressChunks[2] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr4", billingAddressChunks[3] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone1", deliveryOrder.CompanyPhone1 ?? deliveryOrder.CompanyPhone2 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Attention", deliveryOrder.DeliveryOrderAttention ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr1", deliveryAddressChunks[0] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr2", deliveryAddressChunks[1] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr3", deliveryAddressChunks[2] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr4", deliveryAddressChunks[3] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverPhone1", deliveryOrder.CompanyPhone1 ?? deliveryOrder.CompanyPhone2 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Total", deliveryOrder.DeliveryOrderTotal ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Tax", deliveryOrder.DeliveryOrderTax ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Note", deliveryOrder.DeliveryOrderItemsRaw ?? (object)DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        private void InsertIntoSalesInvoice(SqlConnection conn, SalesInvoice salesInvoice)
        {
            string[] billingAddressChunks = GetAddressChunks(salesInvoice.CustomerBillingAddress ?? salesInvoice.CustomerAddressAddress ?? salesInvoice.CompanyAddress);
            string[] deliveryAddressChunks = GetAddressChunks(salesInvoice.DeliveryOrderDeliveryAddress ?? salesInvoice.DeliveryOrderManualDeliveryAddress);

            string query = @"INSERT INTO SO (DocKey, DocNo, DocDate, DebtorCode, DisplayTerm, CurrencyCode, CurrencyRate, Transferable, PrintCount, Cancelled, LastModified, LastModifiedUserID, CreatedTimeStamp, CreatedUserID, CanSync, LastUpdate, Guid, ToTaxCurrencyRate, InclusiveTax, IsRoundAdj, RoundingMethod, DebtorName, InvAddr1, InvAddr2, InvAddr3, InvAddr4, Phone1, Attention, DeliverAddr1, DeliverAddr2, DeliverAddr3, DeliverAddr4, DeliverPhone1, Total, Tax, Note) 
                VALUES (@DocKey, @DocNo, @DocDate, @DebtorCode, @DisplayTerm, @CurrencyCode, @CurrencyRate, @Transferable, @PrintCount, @Cancelled, @LastModified, @LastModifiedUserID, @CreatedTimeStamp, @CreatedUserID, @CanSync, @LastUpdate, @Guid, @ToTaxCurrencyRate, @InclusiveTax, @IsRoundAdj, @RoundingMethod, @DebtorName, @InvAddr1, @InvAddr2, @InvAddr3, @InvAddr4, @Phone1, @Attention, @DeliverAddr1, @DeliverAddr2, @DeliverAddr3, @DeliverAddr4, @DeliverPhone1, @Total, @Tax, @Note);";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                // non-nullable columns
                cmd.Parameters.AddWithValue("@DocKey", salesInvoice.SalesInvoiceId);
                cmd.Parameters.AddWithValue("@DocNo", salesInvoice.SalesInvoiceSalesInvoiceNo);
                cmd.Parameters.AddWithValue("@DocDate", salesInvoice.SalesInvoiceDate ?? salesInvoice.SalesInvoiceCreatedAt);
                cmd.Parameters.AddWithValue("@DebtorCode", salesInvoice.CustomerCustomerCode);
                cmd.Parameters.AddWithValue("@DisplayTerm", ConvertToAutoCountDisplayTermFormat(conn, salesInvoice.SalesInvoiceCreditTerm ?? salesInvoice.CustomerCreditTerm));
                cmd.Parameters.AddWithValue("@CurrencyCode", salesInvoice.CustomerCurrency ?? "MYR");
                cmd.Parameters.AddWithValue("@CurrencyRate", salesInvoice.SalesInvoiceExchangeRate ?? 0);
                cmd.Parameters.AddWithValue("@Transferable", "F");
                cmd.Parameters.AddWithValue("@PrintCount", 0);
                cmd.Parameters.AddWithValue("@Cancelled", "F");
                cmd.Parameters.AddWithValue("@LastModified", DateTime.Now);
                cmd.Parameters.AddWithValue("@LastModifiedUserID", "ADMIN");
                cmd.Parameters.AddWithValue("@CreatedTimeStamp", DateTime.Now);
                cmd.Parameters.AddWithValue("@CreatedUserID", "ADMIN");
                cmd.Parameters.AddWithValue("@CanSync", "T");
                cmd.Parameters.AddWithValue("@LastUpdate", 0);
                cmd.Parameters.AddWithValue("@Guid", Guid.NewGuid().ToString().ToUpper());
                cmd.Parameters.AddWithValue("@ToTaxCurrencyRate", salesInvoice.SalesInvoiceTax ?? 0);
                cmd.Parameters.AddWithValue("@InclusiveTax", salesInvoice.SalesInvoiceTax > 0.00m ? "T" : "F");
                cmd.Parameters.AddWithValue("@IsRoundAdj", "F");
                cmd.Parameters.AddWithValue("@RoundingMethod", 0);

                // nullable columns
                cmd.Parameters.AddWithValue("@DebtorName", salesInvoice.CustomerCompanyName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr1", billingAddressChunks[0] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr2", billingAddressChunks[1] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr3", billingAddressChunks[2] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr4", billingAddressChunks[3] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone1", salesInvoice.CompanyPhone1 ?? salesInvoice.CompanyPhone2 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Attention", salesInvoice.SalesInvoiceAttention ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr1", deliveryAddressChunks[0] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr2", deliveryAddressChunks[1] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr3", deliveryAddressChunks[2] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr4", deliveryAddressChunks[3] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverPhone1", salesInvoice.CompanyPhone1 ?? salesInvoice.CompanyPhone2 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Total", salesInvoice.SalesInvoiceTotal ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Tax", salesInvoice.SalesInvoiceTax ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Note", salesInvoice.SalesInvoiceItemsRaw ?? (object)DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        private void InsertIntoPurchaseInvoice(SqlConnection conn, PurchaseInvoice purchaseInvoice)
        {
            string[] addressChunks = GetAddressChunks(purchaseInvoice.SupplierContactContactAddress ?? purchaseInvoice.CompanyAddress);

            string query = @"INSERT INTO PO (DocKey, DocNo, DocDate, DisplayTerm, CurrencyCode, CurrencyRate, Transferable, PrintCount, Cancelled, LastModified, LastModifiedUserID, CreatedTimeStamp, CreatedUserID, CanSync, LastUpdate, Guid, ToTaxCurrencyRate, InclusiveTax, RoundingMethod, IsRoundAdj) 
           VALUES (@DocKey, @DocNo, @DocDate, @DisplayTerm, @CurrencyCode, @CurrencyRate, @Transferable, @PrintCount, @Cancelled, @LastModified, @LastModifiedUserID, @CreatedTimeStamp, @CreatedUserID, @CanSync, @LastUpdate, @Guid, @ToTaxCurrencyRate, @InclusiveTax, @RoundingMethod, @IsRoundAdj);";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                // non-nullable columns
                cmd.Parameters.AddWithValue("@DocKey", purchaseInvoice.PurchaseInvoiceId);
                cmd.Parameters.AddWithValue("@DocNo", purchaseInvoice.PurchaseInvoiceInvoiceNo);
                cmd.Parameters.AddWithValue("@DocDate", purchaseInvoice.PurchaseInvoiceInvoiceDate);
                cmd.Parameters.AddWithValue("@DisplayTerm", ConvertToAutoCountDisplayTermFormat(conn, purchaseInvoice.PurchaseInvoiceCreditTerm ?? purchaseInvoice.SupplierCreditTerm));
                cmd.Parameters.AddWithValue("@CurrencyCode", purchaseInvoice.SupplierCurrency ?? "MYR");
                cmd.Parameters.AddWithValue("@CurrencyRate", 0);
                cmd.Parameters.AddWithValue("@Transferable", "F");
                cmd.Parameters.AddWithValue("@PrintCount", 0);
                cmd.Parameters.AddWithValue("@Cancelled", "F");
                cmd.Parameters.AddWithValue("@LastModified", DateTime.Now);
                cmd.Parameters.AddWithValue("@LastModifiedUserID", "ADMIN");
                cmd.Parameters.AddWithValue("@CreatedTimeStamp", DateTime.Now);
                cmd.Parameters.AddWithValue("@CreatedUserID", "ADMIN");
                cmd.Parameters.AddWithValue("@CanSync", "T");
                cmd.Parameters.AddWithValue("@LastUpdate", 0);
                cmd.Parameters.AddWithValue("@Guid", Guid.NewGuid().ToString().ToUpper());
                cmd.Parameters.AddWithValue("@ToTaxCurrencyRate", 0);
                cmd.Parameters.AddWithValue("@InclusiveTax", "F");
                cmd.Parameters.AddWithValue("@RoundingMethod", 0);
                cmd.Parameters.AddWithValue("@IsRoundAdj", "F");

                // nullable columns
                cmd.Parameters.AddWithValue("@CreditorCode", purchaseInvoice.SupplierSupplierCode ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CreditorName", purchaseInvoice.SupplierCompanyName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr1", addressChunks[0] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr2", addressChunks[1] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr3", addressChunks[2] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@InvAddr4", addressChunks[3] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone1", purchaseInvoice.CompanyPhone1 ?? purchaseInvoice.CompanyPhone2 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr1", addressChunks[0] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr2", addressChunks[1] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr3", addressChunks[2] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverAddr4", addressChunks[3] ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DeliverPhone1", purchaseInvoice.CompanyPhone1 ?? purchaseInvoice.CompanyPhone2 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Total", purchaseInvoice.PurchaseInvoiceTotalAmount ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Tax", purchaseInvoice.PurchaseInvoiceTaxAmount ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Note", purchaseInvoice.PurchaseInvoiceRemarks ?? (object)DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }
    }
}