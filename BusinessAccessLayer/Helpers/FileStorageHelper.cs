namespace BusinessAccessLayer.Helpers
{
    /// <summary>
    /// Saves uploads under the web root so they are served as /Blogimage/... and /ProductCatalogues/...
    /// (the relative paths are what the database stores). Initialize once at startup, like Cryptohelper.Initialize in Health_360.
    /// </summary>
    public static class FileStorageHelper
    {
        private static string _root;

        public static void Initialize(string rootPath)
        {
            _root = Path.GetFullPath(rootPath);
            Directory.CreateDirectory(_root);
        }

        /// <summary>Returns the relative path "folder/fileName".</summary>
        public static async Task<string> SaveAsync(string folder, string fileName, Stream content)
        {
            if (_root == null) throw new InvalidOperationException("FileStorageHelper is not initialized.");

            string safeName = Path.GetFileName(fileName); // blocks path traversal
            string dir = Path.Combine(_root, folder);
            Directory.CreateDirectory(dir);
            await using var fs = new FileStream(Path.Combine(dir, safeName), FileMode.Create, FileAccess.Write, FileShare.None);
            await content.CopyToAsync(fs);
            return folder + "/" + safeName;
        }

        public static string FindFile(string folder, string fileName)
        {
            if (_root == null) return null;
            string full = Path.Combine(_root, folder, Path.GetFileName(fileName));
            return File.Exists(full) ? full : null;
        }
    }
}
