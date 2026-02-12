<%@ WebHandler Language="C#" Class="fileUploader" %>

using System;
using System.Web;
using System.IO;
using System.Configuration;
public class fileUploader : IHttpHandler {

    public void ProcessRequest (HttpContext context) {
        context.Response.ContentType = "text/plain";
        try
        {
            string dirFullPath = HttpContext.Current.Server.MapPath("~/MediaUploader/");
            string[] files;
            int numFiles=0;
            files = System.IO.Directory.GetFiles(dirFullPath);
            //numFiles = files.Length;
            //numFiles = numFiles + 1;
            string str_image = "";
            int IDarticle = Convert.ToInt32(context.Request.QueryString["IDarticle"]);
            foreach (string s in context.Request.Files)
            {
                HttpPostedFile file = context.Request.Files[s];
                string fileName = file.FileName;
                string fileExtension = file.ContentType;

                if (!string.IsNullOrEmpty(fileName))
                {
                    fileExtension = Path.GetExtension(fileName);
                    if (fileExtension == ".jpg")
                    {


                        numFiles = 0;

                        //str_image = "ph" + IDarticle + "-" + numFiles.ToString() + fileEtension;
                        //string pathToSave_100 = HttpContext.Current.Server.MapPath("~/MediaUploader/") + "ph" + IDarticle + "-" + numFiles.ToString() + fileExtension;
                        string pathToSave_100 = "";
                        do
                        {
                            numFiles += 1;
                            pathToSave_100 = HttpContext.Current.Server.MapPath("~/MediaUploader/") + "ph" + IDarticle + "-" + numFiles.ToString() + fileExtension;
                            str_image = "ph" + IDarticle + "-" + numFiles.ToString() + fileExtension;
                        } while (File.Exists(pathToSave_100));

                        //string pathToSave_100 = HttpContext.Current.Server.MapPath("~/MediaUploader/") + str_image;
                        file.SaveAs(pathToSave_100);
                    }
                }
            }
            //  database record update logic here  ()
            context.Response.Write(str_image);
        }
        catch (Exception ac)
        {

        }
    }

    public bool IsReusable {
        get {
            return false;
        }
    }

}