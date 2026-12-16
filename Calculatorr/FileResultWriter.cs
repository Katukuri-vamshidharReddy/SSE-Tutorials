using System.IO;

namespace CalculatorApp
{
    public class FileResultWriter : IResultWriter
    {
        private readonly string _filePath;

        public FileResultWriter(string filePath)
        {
            _filePath = filePath;
        }

        public void Write(string content)
        {
            File.AppendAllText(_filePath, content + Environment.NewLine);
        }
    }
}