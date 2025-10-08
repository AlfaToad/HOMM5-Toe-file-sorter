using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HOMM5_Toe_file_sorter
{
    internal class File
    {
        public File(string name, string startPath, string Extension)
        {
            this.Name = name;
            this.StartPath = startPath;
            this.Extension = Extension;
        }
        public string Name;
        public string StartPath;
        //public string EndPath;
        public string Extension;
        //public List<string> UID;
        //public List<string> References;
    }
}
