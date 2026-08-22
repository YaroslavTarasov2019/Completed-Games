using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using System.Drawing;
using System.Drawing.Imaging;

namespace GameCatalog.Api.Services
{
    public class FileService : IFileService
    {
        private readonly string _staticFilesRoot;
        private readonly IGet_List_Repository _get_List_Repository;

        public FileService(IWebHostEnvironment env, IGet_List_Repository get_List_Repository)
        {
            _get_List_Repository = get_List_Repository;
            _staticFilesRoot = Path.Combine(env.WebRootPath, "StaticFiles");
        }
/*
        public static void ResizeAndCompressImage(string inputPath, string outputPath, int width = 928, int height = 522, long quality = 80L)
        {
            using var original = Image.FromFile(inputPath);

            using var resized = new Bitmap(width, height);

            using (var graphics = Graphics.FromImage(resized))
            {
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

                graphics.DrawImage(original, 0, 0, width, height);
            }

            var encoder = ImageCodecInfo.GetImageDecoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
            var encoderParams = new EncoderParameters(1);
            encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, quality);

            resized.Save(outputPath, encoder, encoderParams);
        }

        public async Task<(string fileName, int fileId)> UploadAsync(IFormFile file, int gameId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file uploaded.");

            var ext = Path.GetExtension(file.FileName).ToLower();
            var allowedExtensions = new[] { ".png", ".jpg", ".jpeg", ".gif" };
            if (!allowedExtensions.Contains(ext))
                throw new ArgumentException("Invalid file type.");

            if (!Directory.Exists(_staticFilesRoot))
                Directory.CreateDirectory(_staticFilesRoot);

            var newFileName = $"{gameId}.jpg";
            var filePath = Path.Combine(_staticFilesRoot, newFileName);

            var tempPath = Path.GetTempFileName();

            using (var stream = new FileStream(tempPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            ResizeAndCompressImage(tempPath, filePath, 928, 522, 80L);

            File.Delete(tempPath);

            return (newFileName, gameId);
        }

        public int CountImagesStartingWithGameId(int game_id)
        {
            var listofimage = _get_List_Repository.GetListOfImageFile_StartWithValue_NameFile(game_id);

            return listofimage.Count;
        }
        */
    }
}
