using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Daikin.Application.Layouts.Daikin.Application.Handler
{
    public class UploadHandler: IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            string action = context.Request["action"];

            if (string.IsNullOrEmpty(action))
            {
                action = "upload";
            }

            if (action.Equals("delete", StringComparison.OrdinalIgnoreCase))
            {
                DeleteFile(context);
                return;
            }

            UploadFile(context);
        }

        private void UploadFile(HttpContext context)
        {
            if (context.Request.Files.Count <= 0)
            {
                context.Response.StatusCode = 400;
                context.Response.Write("Please Select Files");
                return;
            }

            HttpFileCollection files = context.Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                string folder = context.Request["folder"] ?? "";
                if (folder.Equals("Tax Payment", StringComparison.OrdinalIgnoreCase))
                {
                    folder = "Tax Payment";
                }
                else
                {
                    folder = "Commercials";
                }

                HttpPostedFile postedFile = files[i];
                string fileName = GetFileName(postedFile, context);
                string savePath = context.Server.MapPath($"~/{folder}/{fileName}");
                postedFile.SaveAs(savePath);
            }
            context.Response.ContentType = "text/plain";
            context.Response.Write("Files Uploaded Successfully!!");
        }

        private void DeleteFile(HttpContext context)
        {
            string fileName = context.Request["fileName"];
            string folder = context.Request["folder"] ?? "";
            if (folder.Equals("Tax Payment", StringComparison.OrdinalIgnoreCase))
            {
                folder = "Tax Payment";
            }
            else
            {
                folder = "Commercials";
            }

            if (string.IsNullOrEmpty(fileName))
            {
                context.Response.StatusCode = 400;
                context.Response.Write("File name is required");
                return;
            }

            string filePath = context.Server.MapPath($"~/{folder}/{fileName}");

            if (!File.Exists(filePath))
            {
                context.Response.StatusCode = 404;
                context.Response.Write("File not found");
                return;
            }

            File.Delete(filePath);

            context.Response.ContentType = "text/plain";
            context.Response.Write("File deleted successfully");
        }

        private string GetFileName(HttpPostedFile postedFile, HttpContext context)
        {
            if (context.Request.Browser.Browser.ToUpper().Contains("IE"))
            {
                string[] files = postedFile.FileName.Split('\\');
                return files[files.Length - 1];
            }
            return postedFile.FileName;
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}
