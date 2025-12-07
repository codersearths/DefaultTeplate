public static class FileHelper
{
    public static bool DeletePhysicalFile(string dbFilePath, string webRootPath)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dbFilePath))
                return false;

            // DB path normalize → remove starting slash and spaces
            string cleanedPath = dbFilePath.TrimStart('/').Trim();

            // Convert to physical path
            string physicalPath = Path.Combine(webRootPath, cleanedPath)
                                  .Replace("/", "\\");

            Console.WriteLine("PHYSICAL PATH = " + physicalPath);

            if (File.Exists(physicalPath))
            {
                File.Delete(physicalPath);
                Console.WriteLine("FILE DELETED SUCCESSFULLY");
                return true;
            }
            else
            {
                Console.WriteLine("ERROR: FILE NOT FOUND at location");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("DELETE ERROR: " + ex.Message);
            return false;
        }
    }
}
