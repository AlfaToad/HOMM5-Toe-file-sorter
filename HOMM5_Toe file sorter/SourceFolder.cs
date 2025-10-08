using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HOMM5_Toe_file_sorter
{
    internal class SourceFolder
    {
        public string SourceFolderPath;
        public Dictionary<string, (int, Color)> NumberOfFilesByExtension = new Dictionary<string, (int, Color)>();
        public List<object> Tree = new List<object>();
        public string[] colorPull = ["#FF6347", "#FF4500", "#FF7F50", "#FF8C00", "#FFA500", "#FFD700", "#F0E68C", "#EEE8AA", "#FFFFE0", "#FAFAD2", "#9ACD32", "#6B8E23", "#556B2F", "#228B22", "#008000", "#2E8B57", "#3CB371", "#8FBC8F", "#90EE90", "#98FB98", "#00FA9A", "#7FFFD4", "#66CDAA", "#20B2AA", "#008080", "#5F9EA0", "#48D1CC", "#40E0D0", "#00FFFF", "#AFEEEE", "#E0FFFF", "#B0E0E6", "#ADD8E6", "#87CEEB", "#87CEFA", "#00BFFF", "#1E90FF", "#6495ED", "#4169E1", "#4682B4", "#6A5ACD", "#7B68EE", "#9370DB", "#8A2BE2", "#9932CC", "#BA55D3", "#DA70D6", "#EE82EE", "#DDA0DD", "#D8BFD8", "#E6E6FA", "#9400D3", "#8B008B", "#800080", "#4B0082", "#483D8B", "#2F4F4F", "#F5F5DC", "#FAEBD7", "#FFEBCD", "#FFE4C4", "#FFDEAD", "#F5DEB3", "#D2B48C", "#DEB887", "#F4A460", "#FFA07A", "#E9967A", "#FA8072", "#FFDAB9", "#FFE4E1", "#FFF0F5", "#F5FFFA", "#F0FFF0", "#FFEFD5", "#FFF8DC", "#BDB76B", "#B8860B", "#DAA520", "#B0C4DE", "#708090", "#778899"];
            //["#F5F5DC", "#E6E6FA", "#B0E0E6", "#98FB98", "#FFDAB9", "#FFE4E1", "#F0FFF0", "#F5FFFA", "#FFF0F5", "#FAEBD7", "#FFEFD5", "#FFEBCD", "#FFE4C4", "#FFF8DC", "#F0E68C", "#EEDD82", "#EEE8AA", "#FAFAD2", "#FFFFE0", "#F5DEB3", "#FFDEAD", "#F4A460", "#D2B48C", "#DEB887", "#FFE4B5", "#FFA07A", "#FFA500", "#FF8C00", "#FF7F50", "#FF6347", "#FFD700", "#E6E6FA", "#D8BFD8", "#DDA0DD", "#EE82EE", "#DA70D6", "#BA55D3", "#9370DB", "#8A2BE2", "#9932CC", "#9400D3", "#8B008B", "#800080", "#4B0082", "#483D8B", "#6A5ACD", "#7B68EE", "#4169E1", "#6495ED", "#1E90FF", "#00BFFF", "#87CEEB", "#87CEFA", "#4682B4", "#B0C4DE", "#ADD8E6", "#B0E0E6", "#AFEEEE", "#E0FFFF", "#00FFFF", "#40E0D0", "#48D1CC", "#20B2AA", "#5F9EA0", "#008B8B", "#008080", "#2F4F4F", "#66CDAA", "#7FFFD4", "#00FA9A", "#90EE90", "#98FB98", "#8FBC8F", "#3CB371", "#2E8B57", "#228B22", "#008000", "#006400", "#9ACD32", "#6B8E23", "#556B2F", "#BDB76B", "#F0E68C", "#EEE8AA", "#FFE4B5", "#FFA07A", "#FA8072", "#E9967A", "#FF7F50", "#FF6347", "#FF4500", "#FF8C00", "#FFA500", "#FFD700", "#B8860B", "#DAA520", "#EEE8AA", "#F5DEB3", "#DEB887", "#D2B48C"];
        public int colorCount = 0; // В ПУЛЛЕ ДОЛЖЕН БЫТЬ ХОТЯ БЫ 1 ЦВЕТ
        /* Старый метод
        public void DirSearch(string sDir, IProgress<int> progress = null)
        {
            try
            {
                ///
                int processedFilesCount = 0;
                ///
                foreach (string f in Directory.GetFiles(sDir))
                {
                    //Debug.WriteLine(f);
                    
                    Tree.Add(new File(Path.GetFileNameWithoutExtension(f), f, Path.GetExtension(f)));
                    if (!NumberOfFilesByExtension.ContainsKey(Path.GetExtension(f)))
                    {
                        if (colorCount == 0) 
                        {
                            colorCount = -(colorPull.Length);
                        }
                        NumberOfFilesByExtension.Add(Path.GetExtension(f), (1, ColorTranslator.FromHtml(colorPull[colorPull.Length + colorCount])));
                        colorCount += 1;
                    }
                    else
                    {
                        var TheNumberOfFilesBySpecificExtension = NumberOfFilesByExtension[Path.GetExtension(f)];
                        TheNumberOfFilesBySpecificExtension.Item1 += 1;
                        NumberOfFilesByExtension[Path.GetExtension(f)] = TheNumberOfFilesBySpecificExtension;
                    }
                    ///
                    processedFilesCount++;
                    if (progress != null)
                    {
                        progress.Report(processedFilesCount);
                    }
                    ///
                }
                foreach (string d in Directory.GetDirectories(sDir))
                {
                    DirSearch(d);
                    Tree.Add(d);
                }
            }
            catch (System.Exception excpt)
            {
                Debug.WriteLine(excpt.Message);
            }
        }*/
        public async Task DirSearchAsync(string sDir, IProgress<int> progress = null)
        {
            try
            {
                int processedFilesCount = 0;

                foreach (string f in Directory.GetFiles(sDir))
                {
                    Tree.Add(new File(Path.GetFileNameWithoutExtension(f), f, Path.GetExtension(f)));
                    if (!NumberOfFilesByExtension.ContainsKey(Path.GetExtension(f)))
                    {
                        if (colorCount == 0)
                        {
                            colorCount = -(colorPull.Length);
                        }
                        NumberOfFilesByExtension.Add(Path.GetExtension(f), (1, ColorTranslator.FromHtml(colorPull[colorPull.Length + colorCount])));
                        colorCount += 1;
                    }
                    else
                    {
                        var TheNumberOfFilesBySpecificExtension = NumberOfFilesByExtension[Path.GetExtension(f)];
                        TheNumberOfFilesBySpecificExtension.Item1 += 1;
                        NumberOfFilesByExtension[Path.GetExtension(f)] = TheNumberOfFilesBySpecificExtension;
                    }

                    processedFilesCount++;
                    progress?.Report(processedFilesCount);
                    await Task.Delay(1); //небольшая задержка для обеспечения отзывчивости UI
                }

                foreach (string d in Directory.GetDirectories(sDir))
                {
                    await DirSearchAsync(d, progress);
                    Tree.Add(d);
                }
            }
            catch (System.Exception excpt)
            {
                Debug.WriteLine(excpt.Message);
            }
        }


        public static Color GetColorByLuminance(byte r, byte g, byte b)
        {
            Color color = Color.FromArgb(r, g, b);
            float hue, saturation, lightness;
            color.GetHue(); // Не используется, но можно учесть
            saturation = color.GetSaturation(); // Насыщенность (0..1)
            lightness = color.GetBrightness(); // Яркость (0..1)

            // Если цвет ненасыщенный (близок к серому), решаем по яркости
            if (saturation < 0.5)
            {
                return lightness > 0.5 ? Color.Black : Color.White;
            }
            // Если цвет насыщенный, повышаем порог для чёрного текста
            else
            {
                double luminance = 0.299 * r + 0.587 * g + 0.114 * b;
                return luminance > 150 ? Color.Black : Color.White;
            }
        }
        /*
        // Старый метод для построения дерева папок и файлов
        public void PopulateTreeView(TreeView treeView, string path)
        {
            treeView.Nodes.Clear();
            var rootDirectoryInfo = new DirectoryInfo(path);
            treeView.Nodes.Add(CreateDirectoryNode(rootDirectoryInfo));
        }*/

        public void PopulateTreeView(TreeView treeView, string path, IProgress<int> progress = null)
        {
            if (treeView.InvokeRequired)
            {
                treeView.Invoke(new Action(() => PopulateTreeView(treeView, path, progress)));
                return;
            }

            treeView.Nodes.Clear();
            var rootDirectoryInfo = new DirectoryInfo(path);
            int processedFiles = progress != null ? StartTree_progressBar.Value : 0;

            var rootNode = CreateDirectoryNode(rootDirectoryInfo, ref processedFiles, progress);
            treeView.Nodes.Add(rootNode);
        }

        private TreeNode CreateDirectoryNode(DirectoryInfo directoryInfo, ref int processedFiles, IProgress<int> progress)
        {
            var directoryNode = new TreeNode(directoryInfo.Name);

            //файлы
            foreach (var file in directoryInfo.GetFiles())
            {
                var fileNode = new TreeNode(file.Name);
                fileNode.BackColor = NumberOfFilesByExtension[file.Extension].Item2;
                fileNode.ForeColor = GetColorByLuminance(fileNode.BackColor.R, fileNode.BackColor.G, fileNode.BackColor.B);
                directoryNode.Nodes.Add(fileNode);

                processedFiles++;
                progress?.Report(processedFiles);
            }

            //подпапки
            foreach (var directory in directoryInfo.GetDirectories())
            {
                directoryNode.Nodes.Add(CreateDirectoryNode(directory, ref processedFiles, progress));
            }

            return directoryNode;
        }
        /*
        // Старый Рекурсивный метод для создания узлов дерева
        private TreeNode CreateDirectoryNode(DirectoryInfo directoryInfo)
        {
            var directoryNode = new TreeNode(directoryInfo.Name);

            //подпапки
            foreach (var directory in directoryInfo.GetDirectories())
            {
                directoryNode.Nodes.Add(CreateDirectoryNode(directory));
                //MainForm.valueProgressBar += 1;
            }

            //файлы
            foreach (var file in directoryInfo.GetFiles())
            {
                var fileNode = new TreeNode(file.Name);
                fileNode.BackColor = NumberOfFilesByExtension[Path.GetExtension(file.Extension)].Item2;
                fileNode.ForeColor = GetColorByLuminance(fileNode.BackColor.R, fileNode.BackColor.G, fileNode.BackColor.B);
                directoryNode.Nodes.Add(fileNode);
                //MainForm.valueProgressBar += 1;
            }

            return directoryNode;
        }*/
        public int CountOfSelectedDirAndFiles()
        {
            return Directory.GetFiles(SourceFolderPath, "*", SearchOption.AllDirectories).Length;
        }
    }
}