using DocumentManagement.Application.Common.Interfaces;

namespace DocumentManagement.Infrastructure.Storage
{
    public class DocumentStorageService : IDocumentStorageService
    {
        private readonly string _basePath;

        public DocumentStorageService(IConfiguration configuration) {
            _basePath = configuration.GetValue<string>("Storage:BasePath")
                        ?? Path.Combine(AppContext.BaseDirectory, "Documents");

            if (!Directory.Exists(_basePath))
                Directory.CreateDirectory(_basePath);
        }

        public async Task SaveAsync(string fileName, Stream content, CancellationToken ct = default) {
            var filePath = Path.Combine(_basePath, fileName);
            using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            await content.CopyToAsync(fs, ct);
        }

        public async Task<Stream> GetAsync(string fileName, CancellationToken ct = default) {
            var filePath = Path.Combine(_basePath, fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File {fileName} not found");

            var ms = new MemoryStream();
            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read)) {
                await fs.CopyToAsync(ms, ct);
            }
            ms.Position = 0;
            return ms;
        }

        public Task DeleteAsync(string fileName, CancellationToken ct = default) {
            var filePath = Path.Combine(_basePath, fileName);
            if (File.Exists(filePath))
                File.Delete(filePath);

            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(string fileName, CancellationToken ct = default) {
            var filePath = Path.Combine(_basePath, fileName);
            return Task.FromResult(File.Exists(filePath));
        }
    }
}
