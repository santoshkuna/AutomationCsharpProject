namespace MB.Co.UIRegressionTestSuite.Utils
{
    public static class FileUtils
    {
        public static void DeleteFilesFromFolder(string folder)
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, true);
        }

        public static bool CheckFileFromDownloadsFolder(string folder, string name)
        {
            var fileName = Path.Combine(folder, name);
            return File.Exists(fileName);
        }

        public static void DeleteIfFileExists(string fileName)
        {
            if (File.Exists(fileName))
                File.Delete(fileName);
        }
    }
}