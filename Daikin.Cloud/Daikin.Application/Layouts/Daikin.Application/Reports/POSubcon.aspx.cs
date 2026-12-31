using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;
using System.Data;
using Daikin.BusinessLogics.Common;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Daikin.Application.Layouts.Daikin.Application.Reports
{
    public partial class POSubcon : LayoutsPageBase
    {
        DatabaseManager db = new DatabaseManager();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    PopulateDropdowns();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void PopulateDropdowns()
        {
            List<int> years = new List<int>();

            for (int y = 2020; y <= DateTime.Now.Year; y++)
            {
                years.Add(y);
            }


            ddl_Years.DataSource = years;
            ddl_Years.DataBind();
            ddl_Years.Items.Insert(0, "=YEARS=");

            List<string> Months = new List<string>();
            for (int m = 1; m <= 12; m++)
            {
                DateTime dt = new DateTime(2025, m, 1);
                Months.Add(dt.ToString("MMM"));
            }

            ddl_Months.DataSource = Months;
            ddl_Months.DataBind();

            ddl_Months.Items.Insert(0, "=MONTHS=");
            Branches();

        }

        private DataTable GetDataByFilter()
        {
            DataTable dtReport = new DataTable();
            try
            {
                //usp_Report_POSubconPeriodic
                using (SqlConnection conn = new SqlConnection(db.GetSQLConnectionString()))
                {
                    conn.Open();
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "usp_Report_POSubconPeriodic";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();

                        cmd.Parameters.AddWithValue("Bulan", ddl_Months.SelectedIndex);
                        cmd.Parameters.AddWithValue("Tahun", ddl_Years.SelectedItem.Text);
                        cmd.Parameters.AddWithValue("Branch", ddl_Branchs.SelectedItem.Text);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dtReport.Load(reader);
                            return dtReport;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void Branches()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(db.GetSQLConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "[usp_Utility_DropDowns]";
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.AddWithValue("@Table", "MasterBusinessArea");
                    cmd.Parameters.AddWithValue("@NeedFirstOption", "0");
                    cmd.Parameters.AddWithValue("@FirstDescription", "");
                    cmd.Parameters.AddWithValue("@FirstValue", "");
                    cmd.Parameters.AddWithValue("@FieldCode", "Code");
                    cmd.Parameters.AddWithValue("@FieldName", "Branches");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                        ddl_Branchs.DataSource = dt;
                        ddl_Branchs.DataTextField = "Name";
                        ddl_Branchs.DataValueField = "Code";
                        ddl_Branchs.DataBind();

                        ddl_Branchs.Items.Insert(0, "ALL");
                    }
                }
            }
        }


        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetDataByFilter();
                new ExcelManager().ExportToExcel(dt,
                    "POSubconReport_" + DateTime.Now.ToString("yyyyMMddhhmmss"), Response);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

    }
}
