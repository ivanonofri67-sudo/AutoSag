<%@ WebHandler Language="C#" Class="fileDelete" %>

using System;
using System.Web;
using System.IO;
public class fileDelete : IHttpHandler {

    public void ProcessRequest (HttpContext context) {
        context.Response.ContentType = "text/plain";
        try
        {
            string dirFullPath = HttpContext.Current.Server.MapPath("~/MediaUploader/");
            string file = context.Request.Form["file"];

            string pathToSave_100 = HttpContext.Current.Server.MapPath("~/MediaUploader/") +  file ;
            if (File.Exists(pathToSave_100))
            {
                    File.Delete(pathToSave_100);
            }
            context.Response.Write(file);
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