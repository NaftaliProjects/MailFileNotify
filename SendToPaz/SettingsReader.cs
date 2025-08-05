using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SendToPaz
{
    public class SettingsReader
    {
        private IniFile _iniFileHandler;
        public SettingsReader(String settingFile = "STP_Setup.ini") 
        {
            _iniFileHandler = new IniFile(settingFile);
        }
        public string Read(string valToSearch)
        {
            return _iniFileHandler.Read(valToSearch, "FolderSettings");
        }
    }


}
