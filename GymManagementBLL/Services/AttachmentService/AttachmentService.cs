using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System.IO;


namespace GymManagementBLL.Services.AttachmentService
{
    public class AttachmentService : IAttachmentService
    {
        public AttachmentService(IWebHostEnvironment webHost)
        {
            _webHost = webHost;
        }

        private readonly string[] allowedExtension = { ".jpg", ".jpeg", ".png" };
        private readonly long maxFileSize = 5 * 1024 * 1024;
        private readonly IWebHostEnvironment _webHost;

        public string? Upload(string folderName, IFormFile file)
        {
            try
            {
                if (file is null || folderName is null || file.Length == 0) return null;

                if (file.Length > maxFileSize) return null;
                var extension = Path.GetExtension(file.FileName).ToLower();

                if (!allowedExtension.Contains(extension)) return null;


                var folderPath = Path.Combine(_webHost.WebRootPath, "images", folderName);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var fileName = Guid.NewGuid().ToString() + extension;
                var filePath = Path.Combine(folderPath, fileName);
                using var filestream = new FileStream(filePath, FileMode.Create);

                file.CopyTo(filestream);
                return fileName;
            }
            catch(Exception ex) 
            {
                Console.WriteLine($"Faild to upload file to folder = {folderName} : {ex}");
                return null;
            }
        }

        public bool Delete(string fileName, string folderName)
        {
            try
            {
                if(string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) 
                    return false;
                var fullpath = Path.Combine(_webHost.WebRootPath, "images", folderName, fileName);
                if (File.Exists(fullpath))
                {
                    File.Delete(fullpath);
                    return true;
                }
                return false;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Faild to Delete file with Name= {fileName} : {ex}");
                return false;
            }
        }
    }
}
