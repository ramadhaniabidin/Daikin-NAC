using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Daikin.BusinessLogics.Apps.BusinessPartner.Controller
{
    public class BPFormController
    {
        private readonly NintexCloudManager nintexCloudManager = new NintexCloudManager();

        private static readonly Dictionary<string, int> OutcomeActionMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            { "Approve", 7 },
            { "Reject",  6 },
            { "Revise",  5 }
        };

        public CommonResponseModel ApprovalAction(
            string moduleCode,
            int headerId,
            int itemId,
            string formNo,
            string nacGuid,
            string outcome,
            string comment)
        {
            try
            {
                if (string.IsNullOrEmpty(nacGuid))
                {
                    return new CommonResponseModel
                    {
                        Success = false,
                        Message = "NAC_Guid is missing"
                    };
                }

                var responder = nintexCloudManager.Commercial_GetTaskResponder(
                    moduleCode,
                    headerId,
                    formNo
                );

                if (responder == null)
                {
                    return new CommonResponseModel
                    {
                        Success = false,
                        Message = "Unable to resolve SharePoint user context"
                    };
                }

                // DEV only. For PROD: use responder.Email
                string approverEmail = "approver1@daikin.co.id";

                var tasksResponse = nintexCloudManager.GetTasks_(
                    nacGuid,
                    moduleCode,
                    headerId,
                    formNo
                );

                if (!tasksResponse.Success || tasksResponse.Tasks == null)
                {
                    return new CommonResponseModel
                    {
                        Success = false,
                        Message = "No tasks found for this workflow instance"
                    };
                }

                dynamic targetTask = null;

                foreach (var task in tasksResponse.Tasks)
                {
                    foreach (var assignment in task["taskAssignments"])
                    {
                        if (assignment["assignee"] == null)
                            continue;

                        if (assignment["assignee"]
                                .ToString()
                                .Equals(approverEmail, StringComparison.OrdinalIgnoreCase))
                        {
                            targetTask = task;
                            break;
                        }
                    }

                    if (targetTask != null)
                        break;
                }

                if (targetTask == null)
                {
                    return new CommonResponseModel
                    {
                        Success = false,
                        Message = "No active approval task found for current user"
                    };
                }

                var result = nintexCloudManager.ProcessNACTask(
                    targetTask,
                    approverEmail,
                    outcome
                );

                if (result.Success)
                {
                    int actionId;
                    if (!OutcomeActionMap.TryGetValue(outcome, out actionId))
                        actionId = 7;

                    using (var conn = new SqlConnection(Utility.GetSqlConnection()))
                    {
                        conn.Open();

                        string approverRole = null;
                        using (var cmdRole = new SqlCommand(
                            "SELECT Pending_Approver_Role FROM BPHeader WHERE ID = @HeaderID",
                            conn))
                        {
                            cmdRole.Parameters.AddWithValue("@HeaderID", headerId);
                            var val = cmdRole.ExecuteScalar();
                            approverRole = (val != null && val != DBNull.Value) ? val.ToString() : null;
                        }

                        using (var cmdUpdate = new SqlCommand(
                            "UPDATE BPHeader " +
                            "SET LastComments = @Comment, Modified_Date = GETDATE(), Modified_By = @ApprovedBy " +
                            "WHERE ID = @HeaderID",
                            conn))
                        {
                            cmdUpdate.Parameters.AddWithValue("@HeaderID", headerId);
                            cmdUpdate.Parameters.AddWithValue("@ApprovedBy", approverEmail);
                            cmdUpdate.Parameters.AddWithValue("@Comment", (object)comment ?? DBNull.Value);
                            cmdUpdate.ExecuteNonQuery();
                        }

                        using (var cmdLog = new SqlCommand(
                            "INSERT INTO WorkflowHistoryLog " +
                            "(Module_Code, Module_Name, Transaction_ID, Form_No, " +
                            " Personal_Name, Personal_Account, Position, Comments, Action, Action_Date) " +
                            "VALUES (@ModuleCode, @ModuleName, @TransactionID, @FormNo, " +
                            " @PersonalName, @PersonalAccount, @Position, @Comments, @Action, GETDATE())",
                            conn))
                        {
                            cmdLog.Parameters.AddWithValue("@ModuleCode", moduleCode);
                            cmdLog.Parameters.AddWithValue("@ModuleName", "Business Partner");
                            cmdLog.Parameters.AddWithValue("@TransactionID", itemId);
                            cmdLog.Parameters.AddWithValue("@FormNo", formNo);
                            cmdLog.Parameters.AddWithValue("@PersonalName", responder != null ? responder.FullName : approverEmail);
                            cmdLog.Parameters.AddWithValue("@PersonalAccount", approverEmail);
                            cmdLog.Parameters.AddWithValue("@Position", (object)approverRole ?? (object)DBNull.Value);
                            cmdLog.Parameters.AddWithValue("@Comments", (object)comment ?? DBNull.Value);
                            cmdLog.Parameters.AddWithValue("@Action", actionId);
                            cmdLog.ExecuteNonQuery();
                        }
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                return new CommonResponseModel
                {
                    Success = false,
                    Message = "BP approval error | " + ex.Message
                };
            }
        }
    }
}
