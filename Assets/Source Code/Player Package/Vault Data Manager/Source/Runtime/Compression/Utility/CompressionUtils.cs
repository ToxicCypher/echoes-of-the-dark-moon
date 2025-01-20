namespace VDM.Compression
{
    using System.IO;
    using System.IO.Compression;
    using VDM.Parameters;
    using UnityEngine;

    /// <summary>
    /// Provides utility methods for compressing and decompressing files, as well as checking whether content is already compressed.
    /// </summary>
    public static class CompressionUtils
    {

        /// <summary>
        /// Checks if the given string content represents compressed data, based on known file signatures (ZIP or RAR).
        /// </summary>
        /// <param name="content">The content to check for compression markers.</param>
        /// <returns>True if the content is compressed, false otherwise.</returns>
        public static bool IsCompressed(string content)
        {
            if (content.StartsWith("PK") == true || content.StartsWith("Rar!") == true)
            {
                return true;
            }
            else if (content.EndsWith(".zip") == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Compresses the specified file into a .zip archive and deletes the original file.
        /// </summary>
        /// <param name="path">The full path of the file to compress.</param>
        public static void CompressFile(string path)
        {
            if (path.EndsWith(".zip") == true)
            {
                path = path.Replace(".zip", "");
            }

            string zip = $"{path}.zip";

            using (FileStream stream = new FileStream(zip, FileMode.Create, FileAccess.ReadWrite))
            {
                using (ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Create, true))
                {
                    archive.CreateEntryFromFile(path, Path.GetFileName(path));
                }
            }
            File.Delete(path);
        }

        /// <summary>
        /// Decompresses the specified .zip archive into the directory specified in <see cref="VaultParameters.PATH_TO_SAVE_FILES"/> and deletes the ZIP file after extraction.
        /// </summary>
        /// <param name="path">The full path of the file to decompress (without .zip extension).</param>
        public static void DecompressFile(string path)
        {
            string zip = path;

            if (path.EndsWith(".zip") == false) {
                zip = $"{path}.zip";
            }
            ZipFile.ExtractToDirectory(zip, VaultParameters.PATH_TO_SAVE_FILES);
            File.Delete(zip);
        }

        /// <summary>
        /// Extracts the contents of a .zip file to a specified directory, reads the content of the extracted file, 
        /// deletes the extracted file, and returns the file content as a string.
        /// </summary>
        /// <param name="path">The full path of the .zip file to extract and read.</param>
        /// <returns>The content of the extracted file as a string.</returns>
        public static string Peek(string path)
        {
            ZipFile.ExtractToDirectory(path, VaultParameters.PATH_TO_SAVE_FILES);

            if (path.EndsWith(".zip") == true)
            {
                path = path.Replace(".zip", "");
            }

            string content = File.ReadAllText(path);
            File.Delete(path);
            return content;
        }

    }
}
