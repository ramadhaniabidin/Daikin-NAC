using Daikin.BusinessLogics.Apps.Batch.Model;
﻿using Daikin.BusinessLogics.Apps.Commercials.Model;
using Daikin.BusinessLogics.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.Batch.Repository
{
    public class BatchRepository
    {
        private readonly string connString;
        private readonly DatabaseManager db;

        public BatchRepository(DatabaseManager db)
        {
            this.db = db;
            connString = db.GetSQLConnectionString();
        }

        public BatchFilePathModel GetFilePathLocation(int folderId)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_mastersapfolderlocation_getbyid", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "id", folderId);
                using (var reader = cmd.ExecuteReader())
                {
                    var list = Utility.MapReaderToList<BatchFilePathModel>(reader);
                    return list.Any() ? list[0] : null;
                }
            }
        }

        public List<Model.BatchModel> GetBatchFileContents(string moduleCode, int headerID)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("SAP.[usp_Utility_CreateBatchFile]", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Module_Code", moduleCode);
                db.AddInParameter(cmd, "Header_ID", headerID);
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<Model.BatchModel>(reader);
                }
            }
        }

        public void SaveBatchFileHistory(string moduleCode, int headerID, string formNo, string targetFile)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            using (SqlCommand cmd = new SqlCommand("usp_BatchFileHistory_Save", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                db.AddInParameter(cmd, "Module_Code", moduleCode);
                db.AddInParameter(cmd, "Header_ID", headerID);
                db.AddInParameter(cmd, "Form_No", formNo);
                db.AddInParameter(cmd, "Generated_File_Path", targetFile);
                cmd.ExecuteNonQuery();
            }
        }

        public async Task<List<Model.BatchModel>> GetBatch2Contents(string Form_No)
        {
            using (var _conn = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_Utility_CreateBatchFile2", _conn))
            {
                await _conn.OpenAsync().ConfigureAwait(false);
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Transaction_No", Form_No);
                using (var _r = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                {
                    return await Utility.MapReaderToListAsync<Model.BatchModel>(_r).ConfigureAwait(false);
                }
            }
        }
    }
}
