using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;
using System.Data.SqlClient;
using Daikin.BusinessLogics.Common;
using System.Data;
using System.Collections.Generic;

namespace Daikin.Application.Layouts.Daikin.Application.Reports
{
    public partial class PendingTasks : LayoutsPageBase
    {
        DatabaseManager db = new DatabaseManager();

        void ExportToExcel(string CurrentLogin, string CurrentUsername, string CurrentUserEmail)
        {
            using (SqlConnection conn = new SqlConnection(db.GetSQLConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "dbo.usp_NWC_ListPendingApproval";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.AddWithValue("CurrentUserLogin", CurrentLogin);
                    cmd.Parameters.AddWithValue("CurrentUsername", CurrentUsername);
                    cmd.Parameters.AddWithValue("CurrentUserEmail", CurrentUserEmail);
                    cmd.Parameters.AddWithValue("PageIndex", 1);
                    cmd.Parameters.AddWithValue("PageSize", 10000);
                    cmd.Parameters.AddWithValue("SearchBy", "Form_No");
                    cmd.Parameters.AddWithValue("Keywords", "");

                    SqlParameter param = new SqlParameter("RecordCount", SqlDbType.Int);
                    param.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(param);

                    DataTable dt = new DataTable();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                    int RecordCount = Convert.ToInt32(cmd.Parameters["RecordCount"].Value);

                    new ExcelManager().ExportToExcel(dt,
                        "PendingTasks_" + CurrentUserEmail + "_" + DateTime.Now.ToString("ddMMMyyyyhhmmss"), Response);

                }
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    List<string> Filters = new List<string>();
                    Filters.Add("Email");
                    Filters.Add("Username");

                    ddlFilter.DataSource = Filters;
                    ddlFilter.DataBind();

                    if (Request.QueryString["k"] != null)
                    {
                        //SPWeb oWeb = SPContext.Current.Web;
                        //string CurrentLogin = oWeb.CurrentUser.Name;
                        //string CurrentUsername = oWeb.CurrentUser.LoginName;
                        //string CurrentUserEmail = oWeb.CurrentUser.Email;
                        //ExportToExcel(CurrentLogin, CurrentUsername, CurrentUserEmail);

                        using (SPWeb oWeb = SPContext.Current.Web)
                        {
                            oWeb.AllowUnsafeUpdates = true;
                            SPUser oUser = oWeb.EnsureUser(Request.QueryString["k"].ToString());
                            ExportToExcel("", "", oUser.Email);
                            txtCurrentUser.Text = "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnxport_Click(object sender, EventArgs e)
        {
            try
            {
                //ExportToExcel("", "", oUser.Email);
                Response.Redirect("/_layouts/15/Daikin.Application/Reports/PendingTasks.aspx?k=" + txtCurrentUser.Text);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void ddlFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFilter.SelectedItem.Text == "Email")
            {
                lblDomainEmail.Visible = true;
            }
            else
            {
                lblDomainEmail.Visible = false;
            }
        }
    }
}
