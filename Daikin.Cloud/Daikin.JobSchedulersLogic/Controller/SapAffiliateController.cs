using Daikin.JobSchedulersLogic.Common.Model;
using Daikin.JobSchedulersLogic.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Controller
{
    public class SapAffiliateController
    {
        private readonly DatabaseManager db;
        private readonly BatchRepository batchRepo;
        private readonly AffiliateClaimRepository repo;

        public SapAffiliateController()
        {
            db = new DatabaseManager();
            batchRepo = new BatchRepository(db);
            repo = new AffiliateClaimRepository(db);
        }

        public string ReadFeedbackPark(int folderId)
        {
            var folderObj = batchRepo.GetFolderLocation(folderId);
            var fileCollection = Directory.EnumerateFiles(folderObj.Path_Location, "*.txt");
            int errorCount = 0;
            int fileProcessed = 0;
            foreach (var file in fileCollection)
            {
                var success = ReadEachFileFeedbackPark(folderObj.Path_Location, file, folderObj.Module_Code);
                fileProcessed++;
                if (!success) errorCount++;
            }
            return $"{errorCount} error of {fileProcessed} files";
        }

        public void ReadFeedbackPost(int folderId)
        {
            var folderObj = batchRepo.GetFolderLocation(folderId);
            foreach (var file in Directory.EnumerateFiles(folderObj.Path_Location, "*.txt"))
            {
                ReadEachFileFeedbackPost(folderObj.Path_Location, file);
            }
        }

        private bool ReadEachFileFeedbackPark(string folder, string file, string moduleCode)
        {
            string fileName = Path.GetFileName(file);
            string processName = "Read Feedback Park Affiliate";
            bool success = true;
            try
            {
                string[] lines = File.ReadAllLines(file);
                foreach (string line in lines)
                {
                    string[] splitData = line.Split(';');
                    repo.SaveFeedbackPark(splitData, fileName, moduleCode);
                    Utility.SaveLog(processName, splitData[0], file, "", 1);
                }
            }
            catch (Exception ex)
            {
                Utility.SaveLog(processName, "-", file, ex.Message, 0);
                success = false;
            }
            finally
            {
                Utility.MoveFile($"{folder}\\{fileName}", $"{folder}\\Archived\\{fileName}");
            }
            return success;
        }

        private void ReadEachFileFeedbackPost(string folder, string file)
        {
            string fileName = Path.GetFileName(file);
            string processName = "Read Feedback Post Affiliate";
            string childPath = "DONE";
            try
            {
                string[] lines = File.ReadAllLines(file);
                foreach (string line in lines)
                {
                    string[] splitData = line.Split(';');
                    repo.SaveFeedbackPost(splitData);
                    Utility.SaveLog(processName, splitData[0], file, "", 1);
                }
            }
            catch (Exception ex)
            {
                Utility.SaveLog(processName, "-", file, ex.Message, 0);
                childPath = "ERROR";
            }
            finally
            {
                Utility.MoveFile($"{folder}\\{fileName}", $"{folder}\\{childPath}\\{fileName}");
            }
        }
    }
}
