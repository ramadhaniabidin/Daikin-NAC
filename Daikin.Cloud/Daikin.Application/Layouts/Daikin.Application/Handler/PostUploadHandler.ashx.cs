using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace Daikin.Application.Layouts.Daikin.Application.Handler
{
    //[Guid("606194A6-0DAF-4E3A-8291-723D77204614")]

    public class PostUploadHandler : IHttpHandler
    {
        public string Message { get; set; }

        public class PostFile
        {
            public string name { get; set; }

            public int size { get; set; }
        }

        public void ProcessRequest(HttpContext context)
        {
            PostFile postFile = new PostFile();

            if (context.Request.Files.Count > 0)
            {
                HttpFileCollection SelectedFiles = context.Request.Files;
                for (int i = 0; i < SelectedFiles.Count; i++)
                {
                    HttpPostedFile PostedFile = SelectedFiles[i];

                    string fname;
                    if (HttpContext.Current.Request.Browser.Browser.ToUpper() == "IE" || HttpContext.Current.Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                    {
                        string[] testfiles = PostedFile.FileName.Split(new char[] { '\\' });
                        fname = testfiles[testfiles.Length - 1];
                    }
                    else
                    {
                        fname = PostedFile.FileName;
                    }
                    //fname = GetValidFileName(fname);

                    string FileName = context.Server.MapPath("~/Commercials/" + fname);
                    PostedFile.SaveAs(FileName);


                    postFile.name = fname;
                    postFile.size = PostedFile.ContentLength;

                    Message = "Files Uploaded Successfully!!";
                }
            }
            else
            {
                Message = "Please Select Files";
            }

            var result = new
            {
                ProcessSuccess = true,
                InfoMessage = "OK",
                Message = Message,
                PostedFile = postFile
            };

            context.Response.Write(new JavaScriptSerializer().Serialize(result));
        }

        private static string GetValidFileName(string fileName)
        {
            // remove any invalid character from the filename.  
            String ret = Regex.Replace(fileName.Trim(), "[^A-Za-z0-9_. ]+", "");

            return ret.Replace(" ", String.Empty);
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
