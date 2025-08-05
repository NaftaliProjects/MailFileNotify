using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Linq;


namespace SendToPaz
{
    public class FileDetector
    {
        private readonly ILogger<FileDetector> _logger;

        private string _folderToCheckPath;
        private string _archivePath;
        private string _fileType;

        public FileDetector(ILogger<FileDetector> logger , String setupFile = "STP_Setup.ini")
        {
            string iniFilePath = setupFile;

            //get setup information from .ini file
            IniFile iniFileHandler = new IniFile(iniFilePath);
            string folderPath = iniFileHandler.Read("folderPath", "FolderSettings");
            string archivePath = iniFileHandler.Read("archivePath", "FolderSettings");
            string fileType = iniFileHandler.Read("fileType", "FolderSettings");

            //avoid spam
            if (folderPath.Equals(archivePath)) { throw new InvalidOperationException("Archive and folderToCheck cannot be the same!"); }

            _logger = logger;
            _folderToCheckPath = folderPath;
            _archivePath = archivePath;
            _fileType = fileType;
        }


        public List<FileInfo> getFiles()
        {
            if (_logger.IsEnabled(LogLevel.Information)) { _logger.LogInformation("checking directory : {dirPath}", _folderToCheckPath); }
            DirectoryInfo dirInfo = new DirectoryInfo(_folderToCheckPath);

            //check if directory exist, if not -> create one
            if (!dirInfo.Exists)
                dirInfo.Create();

            if (_fileType == null || _fileType.Length == 0)
            {
                throw new ArgumentNullException("FileType");
            }

            List<FileInfo> specificFilesInfo = new List<FileInfo>();
            FileInfo[] filesInfo = dirInfo.GetFiles();

            foreach(FileInfo file in filesInfo)
            {
                if (file.Extension == _fileType) { specificFilesInfo.Add(file); }
            }

            return specificFilesInfo;
        }

        public void archiveFiles(List<FileInfo> files)
        {
            DirectoryInfo dirInfo = new DirectoryInfo(_archivePath);

            //check if directory exist, if not -> create one
            if (!dirInfo.Exists)
                dirInfo.Create();


            if (_logger.IsEnabled(LogLevel.Information)) { _logger.LogInformation("file entries : {fileEntries}", files); }
            

            foreach (FileInfo fiTemp in files)
            {

                if (_logger.IsEnabled(LogLevel.Information)) { _logger.LogInformation("file extansion : {fiTemp.Extension}", fiTemp.Extension); }
               
                if (fiTemp.Extension == _fileType)
                {
                    string fromPath = _folderToCheckPath + "\\" + fiTemp.Name;
                    string moveToPath = _archivePath + "\\" + fiTemp.Name;
                    /*
                    if (File.Exists(moveToPath))
                        File.Delete(moveToPath);
                    */

                    if (_logger.IsEnabled(LogLevel.Information)) { _logger.LogInformation("moving file : {fileName} \nfrom {dirPath} \nto {subFolder}", fiTemp.Name, fromPath, moveToPath); }
                    File.Move(fromPath, moveToPath);
                }
            }
        }
    }
}
