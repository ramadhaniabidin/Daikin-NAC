using Daikin.JobSchedulersLogic.Common;
using Daikin.JobSchedulersLogic.Common.Model;
using Daikin.JobSchedulersLogic.Repository;
using Daikin.JobSchedulersLogic.WorkflowHandler;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Controller
{
    public class SAPTaxPaymentController
    {
        private readonly DatabaseManager db;
        private readonly BatchRepository batchRepo;
        private readonly SAPTaxPaymentRepository taxPaymentRepo;
        private readonly TaxPaymentWorkflowHandler workflowHandler;
        private readonly NintexCloudManager ntxManager;
        private readonly string processName;

        public SAPTaxPaymentController()
        {
            db = new DatabaseManager();
            batchRepo = new BatchRepository(db);
            taxPaymentRepo = new SAPTaxPaymentRepository(db);
            processName = "Read Feedback Tax Payment";
            ntxManager = new NintexCloudManager();
            workflowHandler = new TaxPaymentWorkflowHandler(ntxManager);
        }

        public void ReadFeedback(int folderId)
        {
            var folderObj = batchRepo.GetFolderLocation(folderId);
            foreach (var file in Directory.EnumerateFiles(folderObj.Path_Location, "*.txt"))
            {
                ReadEachFile(folderObj.Path_Location, file);
            }
        }

        private void ReadEachFile(string folder, string file)
        {
            string fileName = Path.GetFileName(file);
            try
            {
                string[] lines = File.ReadAllLines(file);
                foreach (string line in lines)
                {
                    string[] splitData = line.Split(';');
                    var idObj = taxPaymentRepo.SaveFeedback(splitData);
                    workflowHandler.TriggerWorkflow(idObj.Item_ID, idObj.Header_ID);
                    Utility.SaveLog(processName, splitData[0], file, "", 1);
                }
                MoveFile($"{folder}\\{fileName}", $"{folder}\\DONE\\{fileName}");
            }
            catch(Exception ex)
            {
                Utility.SaveLog(processName, "-", file, ex.Message, 0);
                MoveFile($"{folder}\\{fileName}", $"{folder}\\ERROR\\{fileName}");
            }
        }

        private void MoveFile(string source, string destination)
        {
            if (File.Exists(destination))
            {
                File.Delete(destination);
            }
            File.Move(source, destination);
        }
    }
}
