using System.IO;

namespace PetOffice.WpfApp.Services.Storage
{
    internal static class FileStorageHelper
    {
        // Validate the path before a file operation.
        public static void ValidatePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException(
                    "File path is required.", nameof(path));
            }
        }

        // Ensure that the destination directory exists.
        public static void PrepareSavePath(string path)
        {
            ValidatePath(path);

            string? directory = Path.GetDirectoryName(path);

            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
    }
}