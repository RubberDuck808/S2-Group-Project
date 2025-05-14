using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

// Removed: using Microsoft.AspNetCore.Hosting;
// Removed: using Microsoft.AspNetCore.Http;

namespace TableTab.Services
{
    public class ImageSaveResult
    {
        public string? RelativePath { get; set; }
        public string? ErrorMessage { get; set; }
        public bool Success => string.IsNullOrEmpty(ErrorMessage) && !string.IsNullOrEmpty(RelativePath);
    }

    public class ImageFileService
    {
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
        private const string DefaultImageSubfolder = "images/menu";

        // Constructor no longer takes IWebHostEnvironment
        public ImageFileService()
        {
        }

        /// <summary>
        /// Saves an image stream to a specified subfolder within a given root path.
        /// </summary>
        /// <param name="imageStream">The stream of the image file.</param>
        /// <param name="originalFileName">The original name of the file, used for its extension.</param>
        /// <param name="webRootPath">The absolute path to the wwwroot folder (or equivalent root for saving files).</param>
        /// <param name="subfolder">The subfolder within the webRootPath (e.g., "images/menu"). Defaults to "images/menu".</param>
        /// <returns>An ImageSaveResult indicating success or failure and the relative path or error message.</returns>
        public async Task<ImageSaveResult> SaveImageAsync(
            Stream imageStream,
            string originalFileName,
            string webRootPath,
            string? subfolder = null)
        {
            if (imageStream == null || imageStream.Length == 0)
            {
                return new ImageSaveResult { ErrorMessage = "No image stream provided or stream is empty." };
            }

            if (string.IsNullOrWhiteSpace(originalFileName))
            {
                return new ImageSaveResult { ErrorMessage = "Original file name is required." };
            }

            var ext = Path.GetExtension(originalFileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !AllowedImageExtensions.Contains(ext))
            {
                return new ImageSaveResult { ErrorMessage = "Invalid file type. Only JPG, JPEG, PNG, GIF are allowed." };
            }

            var targetSubfolder = string.IsNullOrWhiteSpace(subfolder) ? DefaultImageSubfolder : subfolder;
            targetSubfolder = targetSubfolder.TrimStart('/', '\\');

            try
            {
                string uploadsFolderAbsolute = Path.Combine(webRootPath, targetSubfolder);
                Directory.CreateDirectory(uploadsFolderAbsolute);

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileNameWithoutExtension(originalFileName) + ext;
                string filePathAbsolute = Path.Combine(uploadsFolderAbsolute, uniqueFileName);

                using (var fileStream = new FileStream(filePathAbsolute, FileMode.Create))
                {
                    imageStream.Seek(0, SeekOrigin.Begin); // Ensure stream is at the beginning
                    await imageStream.CopyToAsync(fileStream);
                }

                string relativePath = Path.Combine("/", targetSubfolder, uniqueFileName).Replace('\\', '/');
                return new ImageSaveResult { RelativePath = relativePath };
            }
            catch (Exception ex)
            {
                return new ImageSaveResult { ErrorMessage = $"An error occurred saving the image: {ex.Message}" };
            }
        }

        /// <summary>
        /// Deletes an image file from a given root path using its relative path.
        /// </summary>
        /// <param name="relativeImagePath">The relative path of the image (e.g., "/images/menu/image.jpg").</param>
        /// <param name="webRootPath">The absolute path to the wwwroot folder (or equivalent root where files are stored).</param>
        public void DeleteImage(string? relativeImagePath, string webRootPath)
        {
            if (string.IsNullOrWhiteSpace(relativeImagePath) || string.IsNullOrWhiteSpace(webRootPath)) return;

            try
            {
                string correctedRelativePath = relativeImagePath.StartsWith("/") ? relativeImagePath.Substring(1) : relativeImagePath;
                correctedRelativePath = correctedRelativePath.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);

                string fullPath = Path.Combine(webRootPath, correctedRelativePath);

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting file {relativeImagePath}: {ex.Message}");
            }
        }
    }
}