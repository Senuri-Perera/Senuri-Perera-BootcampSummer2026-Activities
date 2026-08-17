using System.IO;

namespace CSharp.Activity.CoreUtilities
{
    public class FileHandling
    {
        private readonly string filePath;

        public FileHandling(string fileName)
        {
            filePath = fileName;
        }

        public void WriteToDisk(string contents)
        {
            using (FileStream fileStream = new FileStream(
                filePath,
                FileMode.Create,
                FileAccess.Write))
            {
                using (StreamWriter streamWriter = new StreamWriter(fileStream))
                {
                    streamWriter.Write(contents);
                }
            }
        }

        public string ReadFromDisk()
        {
            using (FileStream fileStream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read))
            {
                using (StreamReader streamReader = new StreamReader(fileStream))
                {
                    return streamReader.ReadToEnd();
                }
            }
        }
    }
}