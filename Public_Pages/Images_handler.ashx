<%@ WebHandler Language="C#" Class="ImageHandler" %>
using System;
using System.IO;
using System.Web;

public class ImageHandler : IHttpHandler
{
    private static readonly string[] EXTS = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    public void ProcessRequest(HttpContext ctx)
    {
        int id; if (!int.TryParse(ctx.Request.QueryString["id"], out id)) { ctx.Response.StatusCode = 400; return; }

        // look in /Images/products
        string dir = ctx.Server.MapPath("~/Images/products");
        byte[] bytes = null; string mime = null;

        if (Directory.Exists(dir))
        {
            for (int i = 0; i < EXTS.Length; i++)
            {
                string p = Path.Combine(dir, id + EXTS[i]);
                if (File.Exists(p))
                {
                    bytes = File.ReadAllBytes(p);
                    mime = (EXTS[i] == ".png" ? "image/png" :
                           (EXTS[i] == ".gif" ? "image/gif" :
                           (EXTS[i] == ".webp" ? "image/webp" : "image/jpeg")));
                    break;
                }
            }
        }

        // fallback
        if (bytes == null)
        {
            var ph = ctx.Server.MapPath("~/content/img/placeholder.png");
            if (File.Exists(ph)) { bytes = File.ReadAllBytes(ph); mime = "image/png"; }
            else { bytes = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR4nGMAAQAABQABDQottAAAAABJRU5ErkJggg=="); mime = "image/png"; }
        }

        ctx.Response.ContentType = mime ?? "image/jpeg";
        ctx.Response.Cache.SetCacheability(HttpCacheability.Public);
        ctx.Response.Cache.SetMaxAge(TimeSpan.FromMinutes(10));
        ctx.Response.BinaryWrite(bytes);
    }
    public bool IsReusable { get { return false; } }
}
