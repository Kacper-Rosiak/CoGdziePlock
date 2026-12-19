using CoGdziePlock.Web.Infrastructure;
using Microsoft.AspNetCore.Http;

namespace CoGdziePlock.Tests
{
    // Testy zapisu plakatów
    public class ImageFileUploadTests
    {
        private static IFormFile CreateFile(byte[] content, string fileName)
        {
            return new FormFile(new MemoryStream(content), 0, content.Length, "poster", fileName);
        }

        [Fact]
        public void PlikPng_JestZapisywanyPodNowaNazwa()
        {
            var environment = new FakeWebHostEnvironment();
            var upload = new ImageFileUpload(environment);
            byte[] png = { 0x89, 0x50, 0x4E, 0x47, 0, 0, 0, 0 };

            var result = upload.SendFile(CreateFile(png, "moj plakat.png"), "posters");

            Assert.True(result.Success);
            Assert.EndsWith(".png", result.Name);
            Assert.True(File.Exists(Path.Combine(environment.WebRootPath, "posters", result.Name!)));
        }

        [Fact]
        public void SkryptZeZmienionaNazwa_JestOdrzucany()
        {
            var upload = new ImageFileUpload(new FakeWebHostEnvironment());
            byte[] script = System.Text.Encoding.UTF8.GetBytes("<script>alert(1)</script>");

            var result = upload.SendFile(CreateFile(script, "plakat.png"), "posters");

            Assert.False(result.Success);
        }

        [Fact]
        public void NiedozwolonyTypPliku_JestOdrzucany()
        {
            var upload = new ImageFileUpload(new FakeWebHostEnvironment());

            var result = upload.SendFile(CreateFile(new byte[] { 1, 2, 3 }, "program.exe"), "posters");

            Assert.False(result.Success);
            Assert.Equal("Plakat musi być plikiem graficznym JPG lub PNG.", result.Error);
        }
    }
}
