using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HOMM5_Toe_file_sorter
{
    public partial class MainForm : Form
    {
        //public static int valueProgressBar = 0;
        public const int numberTextColorChanges = 70; //ЧЁРНЫЙ-БЕЛЫЙ
        public MainForm()
        {
            InitializeComponent();
            //StartTree_progressBar.Value = valueProgressBar;
            StartTree_progressBar.Visible = false;
        }
        /*
        private void SelectDir_button_Click(object sender, EventArgs e)
        {
            if (SelectDir_folderBrowserDialog.ShowDialog() == DialogResult.Cancel) return;


            StartTree_progressBar.Value = 0;        //
            StartTree_progressBar.Visible = true;   //


            string path = SelectDir_folderBrowserDialog.SelectedPath; //путь до папки
            SourceFolder selectedDir = new SourceFolder();
            selectedDir.SourceFolderPath = path;
            selectedDir.DirSearch(path);
            SelectedDirPath_label.Text = $"Текущая папка:\r\n{path}"; // ДОБАВИТЬ ОБРЕЗКУ ПО ДЛИННЕ
            SelectedDirPathLable_toolTip.SetToolTip(SelectedDirPath_label, path);
            
            // Очищаем DataGridView перед добавлением новых данных
            SelectedDirFilesCount_dataGridView.Rows.Clear();

            StartTree_progressBar.Maximum = selectedDir.CountOfSelectedDirAndFiles();   //

            foreach (var pair in selectedDir.NumberOfFilesByExtension)
            {
                SelectedDirFilesCount_dataGridView.Rows.Add(pair.Key, pair.Value.Item1);
                SelectedDirFilesCount_dataGridView.Rows[SelectedDirFilesCount_dataGridView.Rows.Count - 1].DefaultCellStyle.BackColor = pair.Value.Item2;
                SelectedDirFilesCount_dataGridView.Rows[SelectedDirFilesCount_dataGridView.Rows.Count - 1].DefaultCellStyle.ForeColor = SourceFolder.GetColorByLuminance(pair.Value.Item2.R, pair.Value.Item2.G, pair.Value.Item2.B);
                StartTree_progressBar.PerformStep();    //
                if (StartTree_progressBar.Value == StartTree_progressBar.Maximum) StartTree_progressBar.Visible = false;    //
            }

            // Заполняем TreeView
            selectedDir.PopulateTreeView(SelectedDir_treeView, path);
        }*/

        private async void SelectDir_button_Click(object sender, EventArgs e)
        {
            if (SelectDir_folderBrowserDialog.ShowDialog() == DialogResult.Cancel)
                return;

            string path = SelectDir_folderBrowserDialog.SelectedPath;
            SourceFolder selectedDir = new SourceFolder();
            selectedDir.SourceFolderPath = path;

            // Настраиваем прогресс-бар
            StartTree_progressBar.Value = 0;
            StartTree_progressBar.Maximum = selectedDir.CountOfSelectedDirAndFiles();
            StartTree_progressBar.Visible = true;

            // Прогресс для DirSearchAsync
            var searchProgress = new Progress<int>(value =>
            {
                StartTree_progressBar.Value = value;
            });

            // Выполняем сканирование файлов
            await selectedDir.DirSearchAsync(path, searchProgress);

            // Обновляем DataGridView
            SelectedDirFilesCount_dataGridView.Rows.Clear();
            foreach (var pair in selectedDir.NumberOfFilesByExtension)
            {
                SelectedDirFilesCount_dataGridView.Rows.Add(pair.Key, pair.Value.Item1);
                SelectedDirFilesCount_dataGridView.Rows[SelectedDirFilesCount_dataGridView.Rows.Count - 1].DefaultCellStyle.BackColor = pair.Value.Item2;
                SelectedDirFilesCount_dataGridView.Rows[SelectedDirFilesCount_dataGridView.Rows.Count - 1].DefaultCellStyle.ForeColor = SourceFolder.GetColorByLuminance(pair.Value.Item2.R, pair.Value.Item2.G, pair.Value.Item2.B);
            }

            // Прогресс для PopulateTreeView (продолжаем с того же места)
            var treeProgress = new Progress<int>(value =>
            {
                StartTree_progressBar.Value = value;
                if (value == StartTree_progressBar.Maximum)
                    StartTree_progressBar.Visible = false;
            });

            // Заполняем TreeView
            await Task.Run(() => selectedDir.PopulateTreeView(SelectedDir_treeView, path, treeProgress));

            SelectedDirPath_label.Text = $"Текущая папка:\r\n{path}";
            SelectedDirPathLable_toolTip.SetToolTip(SelectedDirPath_label, path);
        }

        private void ClearDir_button_Click(object sender, EventArgs e)
        {
            // Очищаем TreeView и другие элементы
            SelectedDir_treeView.Nodes.Clear();
            SelectedDirFilesCount_dataGridView.Rows.Clear();
            SelectedDirPath_label.Text = "Текущая папка:\r\nNone";
        }

        private void SelectedDirFilesCount_dataGridView_SelectionChanged(object sender, EventArgs e)
        {
            this.SelectedDirFilesCount_dataGridView.ClearSelection();
        }

        private void expandAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SelectedDir_treeView.ExpandAll();
        }

        private void collapseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SelectedDir_treeView.CollapseAll();
        }
    }
}