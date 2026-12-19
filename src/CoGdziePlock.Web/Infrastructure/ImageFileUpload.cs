namespace CoGdziePlock.Web.Infrastructure
{
    // Zapisuje plakaty wydarzeń w katalogu wwwroot/posters
    public class ImageFileUpload
    {
        // maksymalny rozmiar plakatu: 5 MB
        public const long MaxFileSize = 5 * 1024 * 1024;

        private readonly IWebHostEnvironment hostingEnvironment;

        public ImageFileUpload(IWebHostEnvironment environment)
        {
            hostingEnvironment = environment;
        }

        // Sprawdza, czy plik ma dozwolone rozszerzenie
        private static bool FileTypeCheck(string extension)
        {
            return extension.ToLower() switch
            {
                ".jpg" or ".jpeg" or ".png" => true,
                _ => false,
            };
        }

        // Sprawdza pierwsze bajty pliku. Prawdziwy plik JPG zaczyna się od bajtów FF D8,
        // a PNG od 89 50 ("‰P"). Dzięki temu nie da się wgrać np. skryptu ze zmienioną nazwą.
        private static bool IsRealImage(IFormFile picture)
        {
            byte[] header = new byte[2];
            using (var stream = picture.OpenReadStream())
            {
                stream.Read(header, 0, 2);
            }

            bool isJpg = header[0] == 0xFF && header[1] == 0xD8;
            bool isPng = header[0] == 0x89 && header[1] == 0x50;
            return isJpg || isPng;
        }

        public FileSendResult SendFile(IFormFile picture, string destination)
        {
            var result = new FileSendResult();

            try
            {
                string extension = Path.GetExtension(picture.FileName);

                if (!FileTypeCheck(extension) || !IsRealImage(picture))
                {
                    result.Name = Path.GetFileName(picture.FileName);
                    result.Success = false;
                    result.Error = "Plakat musi być plikiem graficznym JPG lub PNG.";
                    return result;
                }

                if (picture.Length > MaxFileSize)
                {
                    result.Name = Path.GetFileName(picture.FileName);
                    result.Success = false;
                    result.Error = "Plakat może mieć maksymalnie 5 MB.";
                    return result;
                }

                // nowa, unikalna nazwa pliku – pliki o tej samej nazwie nie nadpiszą się
                result.Name = Guid.NewGuid().ToString() + extension.ToLower();

                var uploadPath = Path.Combine(hostingEnvironment.WebRootPath, destination);
                Directory.CreateDirectory(uploadPath);
                var filePath = Path.Combine(uploadPath, result.Name);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    picture.CopyTo(fileStream);
                }

                result.Success = true;
                return result;
            }
            catch (Exception)
            {
                result.Success = false;
                result.Error = "Nie udało się zapisać plakatu. Spróbuj ponownie.";
                return result;
            }
        }

        // Usuwa plakat z serwera (np. po usunięciu wydarzenia)
        public void DeleteFile(string? fileName, string destination)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return;
            }

            // Path.GetFileName usuwa ewentualne fragmenty ścieżki typu "../"
            var filePath = Path.Combine(hostingEnvironment.WebRootPath, destination, Path.GetFileName(fileName));
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
