using Daikin.JobSchedulersLogic.Common.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Controller
{
    public class SAPPaymentVoucherModel
    {
        public string Nintex_No { get; set; }
        public string MIRO_No { get; set; }
        public string Payment_Date { get; set; }
        public string Payment_Reff_No { get; set; }
        public string Payment_No { get; set; }
        public string Doc_Payment_No { get; set; }
        public string Source_File { get; set; }
    }


    public class SAPPaymentVoucherController
    {
        public static int IDX_NINTEX_NO = 0;
        public static int IDX_MIRO_NO = 1;
        public static int IDX_PAYMENT_DATE = 2;
        public static int IDX_PAYMENT_REFF_NO = 3;
        public static int IDX_PAYMENT_NO = 4;
        public static int IDX_DOC_PAYMENT_NO = 5;

        public static DatabaseManager db = new DatabaseManager();

        public static string GetFileName(string text, string child_folder)
        {
            try
            {
                string searchFolder = $@"\\dbs1\Nintex\Subcon\PO_GR\SAP\{child_folder}";
                string targetFolder = @"\\dbs1\Nintex\Subcon\PO_GR\SAP";
                int file_count = 1;
                var directoryInfo = new DirectoryInfo(searchFolder);
                var files = directoryInfo.GetFiles("*.txt")
                                 .OrderByDescending(f => f.LastWriteTime);
                foreach (var fileInfo in files)
                {
                    Console.WriteLine($"\nFile count: {file_count}");
                    string file_name = fileInfo.Name;
                    Console.WriteLine($"File name: {file_name}");
                    string[] lines = File.ReadAllLines(fileInfo.FullName);
                    foreach (string line in lines)
                    {
                        //Console.WriteLine($"Line: {line}");
                        if (line.Contains(text))
                        {
                            string destinationPath = Path.Combine(targetFolder, file_name);
                            if (File.Exists(destinationPath))
                            {
                                Console.WriteLine($"File {destinationPath} already exists. Deleting...");
                                File.Delete(destinationPath);
                            }

                            File.Move(fileInfo.FullName, destinationPath);
                            Console.WriteLine($"Moved {file_name} to {targetFolder}");
                            return file_name;
                        }
                    }
                    file_count++;
                }
                return "";
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public static void ReadAllLines()
        {
            try
            {
                string folder = new Utility().GetConfigValue("NetworkPath");
                folder += @"\Batch 3";
                string Nintex_No = "";
                foreach (string file in Directory.EnumerateFiles(folder, "*.txt"))
                {
                    string file_name = Path.GetFileName(file);
                    try
                    {
                        string[] lines = File.ReadAllLines(file);
                        foreach (string line in lines)
                        {
                            string[] split_data = line.Split(';');
                            try
                            {
                                #region Read & Save
                                SAPPaymentVoucherModel data = new SAPPaymentVoucherModel();
                                data.Doc_Payment_No = split_data[IDX_DOC_PAYMENT_NO];
                                data.MIRO_No = split_data[IDX_MIRO_NO];
                                data.Payment_Date = split_data[IDX_PAYMENT_DATE];
                                data.Payment_No = split_data[IDX_PAYMENT_NO];
                                data.Payment_Reff_No = split_data[IDX_PAYMENT_REFF_NO];
                                data.Nintex_No = split_data[IDX_NINTEX_NO];
                                data.Source_File = file_name;
                                Nintex_No = data.Nintex_No;
                                if (!string.IsNullOrEmpty(data.Payment_No))
                                {
                                    Save(data);
                                }
                                #endregion

                                Utility.SaveLog("SAP Payment Voucher", split_data[IDX_NINTEX_NO], file, "", 1);
                                Console.WriteLine(line);
                            }
                            catch (Exception ex)
                            {
                                Utility.SaveLog("SAP Payment Voucher", split_data[IDX_NINTEX_NO], file, ex.Message, 0);
                            }


                        }

                        System.IO.File.Move(folder + "\\" + file_name, folder + "\\DONE\\" + file_name);

                    }
                    catch (Exception ex)
                    {
                        Utility.SaveLog("SAP Payment Voucher", Nintex_No, file, ex.Message, 0);
                        System.IO.File.Move(folder + "\\" + file_name, folder + "\\ERROR\\" + file_name);
                    }

                }
            }
            catch (Exception ex)
            {
                Utility.SaveLog("SAP Payment Voucher - ReadAllLines", "", "", ex.Message, 0);
            }
        }

        public static void Save(SAPPaymentVoucherModel data)
        {
            SqlConnection conn = new SqlConnection();
            try
            {
                //var date = DateTime.ParseExact(data.Payment_No, "dd.MM.yyyy", CultureInfo.InvariantCulture);
                //string dateString = date.ToString("yyyy-MM-dd");

                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_BatchFile3History_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Nintex_No", data.Nintex_No);
                db.AddInParameter(db.cmd, "MIRO_No", data.MIRO_No);
                db.AddInParameter(db.cmd, "Payment_Date", data.Payment_Date);
                db.AddInParameter(db.cmd, "Payment_No", data.Payment_No);
                db.AddInParameter(db.cmd, "Payment_Reff_No", data.Payment_Reff_No);
                db.AddInParameter(db.cmd, "Doc_Payment_No", data.Doc_Payment_No);
                db.AddInParameter(db.cmd, "Source_File", data.Source_File);

                db.cmd.ExecuteNonQuery();

                db.CloseConnection(ref conn);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

    }
}
