using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using ContosoUniversity.Services;
using ContosoUniversity.Models;
using ContosoUniversity.Data;

namespace ContosoUniversity.Controllers
{
    public abstract class BaseController : Controller
    {
        protected readonly SchoolContext db;
        protected readonly NotificationService notificationService;
        protected readonly IWebHostEnvironment HostEnvironment;

        protected BaseController(SchoolContext context, NotificationService notificationService, IWebHostEnvironment hostEnvironment)
        {
            db = context;
            this.notificationService = notificationService;
            HostEnvironment = hostEnvironment;
        }

        /// <summary>
        /// Resolves an application-relative virtual path (e.g. "~/Uploads/TeachingMaterials/")
        /// to a physical path under wwwroot, replacing the former <c>Server.MapPath</c>.
        /// </summary>
        protected string MapPath(string virtualPath)
        {
            var relative = virtualPath.TrimStart('~').TrimStart('/', '\\');
            return System.IO.Path.Combine(HostEnvironment.WebRootPath, relative.Replace('/', System.IO.Path.DirectorySeparatorChar));
        }

        protected void SendEntityNotification(string entityType, string entityId, EntityOperation operation)
        {
            SendEntityNotification(entityType, entityId, null, operation);
        }

        protected void SendEntityNotification(string entityType, string entityId, string entityDisplayName, EntityOperation operation)
        {
            try
            {
                var userName = "System"; // No authentication, use System as default user
                notificationService.SendNotification(entityType, entityId, entityDisplayName, operation, userName);
            }
            catch (Exception ex)
            {
                // Log the error but don't break the main operation
                System.Diagnostics.Debug.WriteLine($"Failed to send notification: {ex.Message}");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
