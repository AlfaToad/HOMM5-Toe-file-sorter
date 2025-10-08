namespace HOMM5_Toe_file_sorter
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.Main_TabControl = new System.Windows.Forms.TabControl();
            this.Start_tabPage = new System.Windows.Forms.TabPage();
            this.StartTree_progressBar = new System.Windows.Forms.ProgressBar();
            this.SelectedDirFilesCount_groupBox = new System.Windows.Forms.GroupBox();
            this.SelectedDirFilesCount_dataGridView = new System.Windows.Forms.DataGridView();
            this.FileExtension = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumberOfFiles = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SelectedDir_groupBox = new System.Windows.Forms.GroupBox();
            this.SelectedDirPath_label = new System.Windows.Forms.Label();
            this.SelectDir_button = new System.Windows.Forms.Button();
            this.ClearDir_button = new System.Windows.Forms.Button();
            this.SelectedDir_treeView = new System.Windows.Forms.TreeView();
            this.End_tabPage = new System.Windows.Forms.TabPage();
            this.NewDirFilesCount_groupBox = new System.Windows.Forms.GroupBox();
            this.NewDirFilesCount_dataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NewDir_groupBox = new System.Windows.Forms.GroupBox();
            this.SelectedDirPathSave_label = new System.Windows.Forms.Label();
            this.SelectDirSave_button = new System.Windows.Forms.Button();
            this.SaveDir_button = new System.Windows.Forms.Button();
            this.NewDir_treeView = new System.Windows.Forms.TreeView();
            this.Main_MenuStrip = new System.Windows.Forms.MenuStrip();
            this.Param_toolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.языкToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.русскийToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.englishToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.директорияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.раскрытьВсёToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.свернутьВсёToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SelectDir_folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.SelectedDirPathLable_toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.Main_TabControl.SuspendLayout();
            this.Start_tabPage.SuspendLayout();
            this.SelectedDirFilesCount_groupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SelectedDirFilesCount_dataGridView)).BeginInit();
            this.SelectedDir_groupBox.SuspendLayout();
            this.End_tabPage.SuspendLayout();
            this.NewDirFilesCount_groupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NewDirFilesCount_dataGridView)).BeginInit();
            this.NewDir_groupBox.SuspendLayout();
            this.Main_MenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // Main_TabControl
            // 
            this.Main_TabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Main_TabControl.Controls.Add(this.Start_tabPage);
            this.Main_TabControl.Controls.Add(this.End_tabPage);
            this.Main_TabControl.Location = new System.Drawing.Point(12, 27);
            this.Main_TabControl.Name = "Main_TabControl";
            this.Main_TabControl.SelectedIndex = 0;
            this.Main_TabControl.Size = new System.Drawing.Size(776, 411);
            this.Main_TabControl.TabIndex = 0;
            // 
            // Start_tabPage
            // 
            this.Start_tabPage.Controls.Add(this.StartTree_progressBar);
            this.Start_tabPage.Controls.Add(this.SelectedDirFilesCount_groupBox);
            this.Start_tabPage.Controls.Add(this.SelectedDir_groupBox);
            this.Start_tabPage.Controls.Add(this.SelectedDir_treeView);
            this.Start_tabPage.Location = new System.Drawing.Point(4, 22);
            this.Start_tabPage.Name = "Start_tabPage";
            this.Start_tabPage.Padding = new System.Windows.Forms.Padding(3);
            this.Start_tabPage.Size = new System.Drawing.Size(768, 385);
            this.Start_tabPage.TabIndex = 0;
            this.Start_tabPage.Text = "Исходники";
            this.Start_tabPage.UseVisualStyleBackColor = true;
            // 
            // StartTree_progressBar
            // 
            this.StartTree_progressBar.Location = new System.Drawing.Point(6, 363);
            this.StartTree_progressBar.Name = "StartTree_progressBar";
            this.StartTree_progressBar.Size = new System.Drawing.Size(480, 16);
            this.StartTree_progressBar.Step = 1;
            this.StartTree_progressBar.TabIndex = 5;
            this.StartTree_progressBar.Visible = false;
            // 
            // SelectedDirFilesCount_groupBox
            // 
            this.SelectedDirFilesCount_groupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SelectedDirFilesCount_groupBox.Controls.Add(this.SelectedDirFilesCount_dataGridView);
            this.SelectedDirFilesCount_groupBox.Location = new System.Drawing.Point(492, 103);
            this.SelectedDirFilesCount_groupBox.Name = "SelectedDirFilesCount_groupBox";
            this.SelectedDirFilesCount_groupBox.Size = new System.Drawing.Size(270, 276);
            this.SelectedDirFilesCount_groupBox.TabIndex = 4;
            this.SelectedDirFilesCount_groupBox.TabStop = false;
            this.SelectedDirFilesCount_groupBox.Text = "Кол-во файлов";
            // 
            // SelectedDirFilesCount_dataGridView
            // 
            this.SelectedDirFilesCount_dataGridView.AllowUserToAddRows = false;
            this.SelectedDirFilesCount_dataGridView.AllowUserToDeleteRows = false;
            this.SelectedDirFilesCount_dataGridView.AllowUserToResizeColumns = false;
            this.SelectedDirFilesCount_dataGridView.AllowUserToResizeRows = false;
            this.SelectedDirFilesCount_dataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SelectedDirFilesCount_dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.SelectedDirFilesCount_dataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.SelectedDirFilesCount_dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.SelectedDirFilesCount_dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.SelectedDirFilesCount_dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.FileExtension,
            this.NumberOfFiles});
            this.SelectedDirFilesCount_dataGridView.GridColor = System.Drawing.SystemColors.Window;
            this.SelectedDirFilesCount_dataGridView.Location = new System.Drawing.Point(6, 16);
            this.SelectedDirFilesCount_dataGridView.MultiSelect = false;
            this.SelectedDirFilesCount_dataGridView.Name = "SelectedDirFilesCount_dataGridView";
            this.SelectedDirFilesCount_dataGridView.ReadOnly = true;
            this.SelectedDirFilesCount_dataGridView.RowHeadersVisible = false;
            this.SelectedDirFilesCount_dataGridView.Size = new System.Drawing.Size(258, 254);
            this.SelectedDirFilesCount_dataGridView.TabIndex = 0;
            this.SelectedDirFilesCount_dataGridView.SelectionChanged += new System.EventHandler(this.SelectedDirFilesCount_dataGridView_SelectionChanged);
            // 
            // FileExtension
            // 
            this.FileExtension.HeaderText = "Расширение";
            this.FileExtension.Name = "FileExtension";
            this.FileExtension.ReadOnly = true;
            // 
            // NumberOfFiles
            // 
            this.NumberOfFiles.HeaderText = "Кол-во";
            this.NumberOfFiles.Name = "NumberOfFiles";
            this.NumberOfFiles.ReadOnly = true;
            // 
            // SelectedDir_groupBox
            // 
            this.SelectedDir_groupBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.SelectedDir_groupBox.Controls.Add(this.SelectedDirPath_label);
            this.SelectedDir_groupBox.Controls.Add(this.SelectDir_button);
            this.SelectedDir_groupBox.Controls.Add(this.ClearDir_button);
            this.SelectedDir_groupBox.Location = new System.Drawing.Point(492, 6);
            this.SelectedDir_groupBox.Name = "SelectedDir_groupBox";
            this.SelectedDir_groupBox.Size = new System.Drawing.Size(270, 90);
            this.SelectedDir_groupBox.TabIndex = 3;
            this.SelectedDir_groupBox.TabStop = false;
            this.SelectedDir_groupBox.Text = "Текущая папка";
            // 
            // SelectedDirPath_label
            // 
            this.SelectedDirPath_label.AutoSize = true;
            this.SelectedDirPath_label.Location = new System.Drawing.Point(7, 49);
            this.SelectedDirPath_label.Name = "SelectedDirPath_label";
            this.SelectedDirPath_label.Size = new System.Drawing.Size(88, 26);
            this.SelectedDirPath_label.TabIndex = 3;
            this.SelectedDirPath_label.Text = "Текущая папка:\r\nNone";
            // 
            // SelectDir_button
            // 
            this.SelectDir_button.Location = new System.Drawing.Point(6, 19);
            this.SelectDir_button.Name = "SelectDir_button";
            this.SelectDir_button.Size = new System.Drawing.Size(125, 23);
            this.SelectDir_button.TabIndex = 1;
            this.SelectDir_button.Text = "Выбрать папку";
            this.SelectDir_button.UseVisualStyleBackColor = true;
            this.SelectDir_button.Click += new System.EventHandler(this.SelectDir_button_Click);
            // 
            // ClearDir_button
            // 
            this.ClearDir_button.Location = new System.Drawing.Point(139, 19);
            this.ClearDir_button.Name = "ClearDir_button";
            this.ClearDir_button.Size = new System.Drawing.Size(125, 23);
            this.ClearDir_button.TabIndex = 2;
            this.ClearDir_button.Text = "Очистить папку";
            this.ClearDir_button.UseVisualStyleBackColor = true;
            this.ClearDir_button.Click += new System.EventHandler(this.ClearDir_button_Click);
            // 
            // SelectedDir_treeView
            // 
            this.SelectedDir_treeView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SelectedDir_treeView.Location = new System.Drawing.Point(6, 6);
            this.SelectedDir_treeView.Name = "SelectedDir_treeView";
            this.SelectedDir_treeView.Size = new System.Drawing.Size(480, 373);
            this.SelectedDir_treeView.TabIndex = 0;
            // 
            // End_tabPage
            // 
            this.End_tabPage.Controls.Add(this.NewDirFilesCount_groupBox);
            this.End_tabPage.Controls.Add(this.NewDir_groupBox);
            this.End_tabPage.Controls.Add(this.NewDir_treeView);
            this.End_tabPage.Location = new System.Drawing.Point(4, 22);
            this.End_tabPage.Name = "End_tabPage";
            this.End_tabPage.Padding = new System.Windows.Forms.Padding(3);
            this.End_tabPage.Size = new System.Drawing.Size(768, 385);
            this.End_tabPage.TabIndex = 1;
            this.End_tabPage.Text = "Результат";
            this.End_tabPage.UseVisualStyleBackColor = true;
            // 
            // NewDirFilesCount_groupBox
            // 
            this.NewDirFilesCount_groupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.NewDirFilesCount_groupBox.Controls.Add(this.NewDirFilesCount_dataGridView);
            this.NewDirFilesCount_groupBox.Location = new System.Drawing.Point(492, 103);
            this.NewDirFilesCount_groupBox.Name = "NewDirFilesCount_groupBox";
            this.NewDirFilesCount_groupBox.Size = new System.Drawing.Size(270, 276);
            this.NewDirFilesCount_groupBox.TabIndex = 7;
            this.NewDirFilesCount_groupBox.TabStop = false;
            this.NewDirFilesCount_groupBox.Text = "Кол-во файлов";
            // 
            // NewDirFilesCount_dataGridView
            // 
            this.NewDirFilesCount_dataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.NewDirFilesCount_dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.NewDirFilesCount_dataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.NewDirFilesCount_dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.NewDirFilesCount_dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.NewDirFilesCount_dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.NewDirFilesCount_dataGridView.DefaultCellStyle = dataGridViewCellStyle1;
            this.NewDirFilesCount_dataGridView.GridColor = System.Drawing.SystemColors.Window;
            this.NewDirFilesCount_dataGridView.Location = new System.Drawing.Point(6, 16);
            this.NewDirFilesCount_dataGridView.Name = "NewDirFilesCount_dataGridView";
            this.NewDirFilesCount_dataGridView.RowHeadersVisible = false;
            this.NewDirFilesCount_dataGridView.Size = new System.Drawing.Size(258, 254);
            this.NewDirFilesCount_dataGridView.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Расширение";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Кол-во";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // NewDir_groupBox
            // 
            this.NewDir_groupBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.NewDir_groupBox.Controls.Add(this.SelectedDirPathSave_label);
            this.NewDir_groupBox.Controls.Add(this.SelectDirSave_button);
            this.NewDir_groupBox.Controls.Add(this.SaveDir_button);
            this.NewDir_groupBox.Location = new System.Drawing.Point(492, 6);
            this.NewDir_groupBox.Name = "NewDir_groupBox";
            this.NewDir_groupBox.Size = new System.Drawing.Size(270, 90);
            this.NewDir_groupBox.TabIndex = 6;
            this.NewDir_groupBox.TabStop = false;
            this.NewDir_groupBox.Text = "Итоговая папка";
            // 
            // SelectedDirPathSave_label
            // 
            this.SelectedDirPathSave_label.AutoSize = true;
            this.SelectedDirPathSave_label.Location = new System.Drawing.Point(7, 49);
            this.SelectedDirPathSave_label.Name = "SelectedDirPathSave_label";
            this.SelectedDirPathSave_label.Size = new System.Drawing.Size(88, 26);
            this.SelectedDirPathSave_label.TabIndex = 3;
            this.SelectedDirPathSave_label.Text = "Текущая папка:\r\nNone";
            // 
            // SelectDirSave_button
            // 
            this.SelectDirSave_button.Location = new System.Drawing.Point(6, 19);
            this.SelectDirSave_button.Name = "SelectDirSave_button";
            this.SelectDirSave_button.Size = new System.Drawing.Size(125, 23);
            this.SelectDirSave_button.TabIndex = 1;
            this.SelectDirSave_button.Text = "Выбрать папку";
            this.SelectDirSave_button.UseVisualStyleBackColor = true;
            // 
            // SaveDir_button
            // 
            this.SaveDir_button.Location = new System.Drawing.Point(139, 19);
            this.SaveDir_button.Name = "SaveDir_button";
            this.SaveDir_button.Size = new System.Drawing.Size(125, 23);
            this.SaveDir_button.TabIndex = 2;
            this.SaveDir_button.Text = "Сохранить";
            this.SaveDir_button.UseVisualStyleBackColor = true;
            // 
            // NewDir_treeView
            // 
            this.NewDir_treeView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.NewDir_treeView.Location = new System.Drawing.Point(6, 6);
            this.NewDir_treeView.Name = "NewDir_treeView";
            this.NewDir_treeView.Size = new System.Drawing.Size(480, 373);
            this.NewDir_treeView.TabIndex = 5;
            // 
            // Main_MenuStrip
            // 
            this.Main_MenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Param_toolStripMenuItem});
            this.Main_MenuStrip.Location = new System.Drawing.Point(0, 0);
            this.Main_MenuStrip.Name = "Main_MenuStrip";
            this.Main_MenuStrip.Size = new System.Drawing.Size(800, 24);
            this.Main_MenuStrip.TabIndex = 1;
            // 
            // Param_toolStripMenuItem
            // 
            this.Param_toolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.языкToolStripMenuItem,
            this.директорияToolStripMenuItem});
            this.Param_toolStripMenuItem.Name = "Param_toolStripMenuItem";
            this.Param_toolStripMenuItem.Size = new System.Drawing.Size(79, 20);
            this.Param_toolStripMenuItem.Text = "Настройки";
            // 
            // языкToolStripMenuItem
            // 
            this.языкToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.русскийToolStripMenuItem,
            this.englishToolStripMenuItem});
            this.языкToolStripMenuItem.Name = "языкToolStripMenuItem";
            this.языкToolStripMenuItem.Size = new System.Drawing.Size(140, 22);
            this.языкToolStripMenuItem.Text = "Язык";
            // 
            // русскийToolStripMenuItem
            // 
            this.русскийToolStripMenuItem.Name = "русскийToolStripMenuItem";
            this.русскийToolStripMenuItem.Size = new System.Drawing.Size(119, 22);
            this.русскийToolStripMenuItem.Text = "Русский";
            // 
            // englishToolStripMenuItem
            // 
            this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
            this.englishToolStripMenuItem.Size = new System.Drawing.Size(119, 22);
            this.englishToolStripMenuItem.Text = "English";
            // 
            // директорияToolStripMenuItem
            // 
            this.директорияToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.раскрытьВсёToolStripMenuItem,
            this.свернутьВсёToolStripMenuItem});
            this.директорияToolStripMenuItem.Name = "директорияToolStripMenuItem";
            this.директорияToolStripMenuItem.Size = new System.Drawing.Size(140, 22);
            this.директорияToolStripMenuItem.Text = "Директория";
            // 
            // раскрытьВсёToolStripMenuItem
            // 
            this.раскрытьВсёToolStripMenuItem.Name = "раскрытьВсёToolStripMenuItem";
            this.раскрытьВсёToolStripMenuItem.Size = new System.Drawing.Size(147, 22);
            this.раскрытьВсёToolStripMenuItem.Text = "Раскрыть всё";
            this.раскрытьВсёToolStripMenuItem.Click += new System.EventHandler(this.expandAllToolStripMenuItem_Click);
            // 
            // свернутьВсёToolStripMenuItem
            // 
            this.свернутьВсёToolStripMenuItem.Name = "свернутьВсёToolStripMenuItem";
            this.свернутьВсёToolStripMenuItem.Size = new System.Drawing.Size(147, 22);
            this.свернутьВсёToolStripMenuItem.Text = "Свернуть всё";
            this.свернутьВсёToolStripMenuItem.Click += new System.EventHandler(this.collapseAllToolStripMenuItem_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Main_TabControl);
            this.Controls.Add(this.Main_MenuStrip);
            this.MainMenuStrip = this.Main_MenuStrip;
            this.Name = "MainForm";
            this.Text = "v 0.0.1 06.07.25";
            this.Main_TabControl.ResumeLayout(false);
            this.Start_tabPage.ResumeLayout(false);
            this.SelectedDirFilesCount_groupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.SelectedDirFilesCount_dataGridView)).EndInit();
            this.SelectedDir_groupBox.ResumeLayout(false);
            this.SelectedDir_groupBox.PerformLayout();
            this.End_tabPage.ResumeLayout(false);
            this.NewDirFilesCount_groupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.NewDirFilesCount_dataGridView)).EndInit();
            this.NewDir_groupBox.ResumeLayout(false);
            this.NewDir_groupBox.PerformLayout();
            this.Main_MenuStrip.ResumeLayout(false);
            this.Main_MenuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl Main_TabControl;
        private System.Windows.Forms.TabPage Start_tabPage;
        private System.Windows.Forms.TabPage End_tabPage;
        private System.Windows.Forms.MenuStrip Main_MenuStrip;
        private System.Windows.Forms.ToolStripMenuItem Param_toolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem языкToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem русскийToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem englishToolStripMenuItem;
        private System.Windows.Forms.TreeView SelectedDir_treeView;
        private System.Windows.Forms.Button SelectDir_button;
        private System.Windows.Forms.Button ClearDir_button;
        private System.Windows.Forms.GroupBox SelectedDir_groupBox;
        private System.Windows.Forms.GroupBox SelectedDirFilesCount_groupBox;
        private System.Windows.Forms.Label SelectedDirPath_label;
        private System.Windows.Forms.DataGridView SelectedDirFilesCount_dataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn FileExtension;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumberOfFiles;
        private System.Windows.Forms.GroupBox NewDirFilesCount_groupBox;
        private System.Windows.Forms.DataGridView NewDirFilesCount_dataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.GroupBox NewDir_groupBox;
        private System.Windows.Forms.Label SelectedDirPathSave_label;
        private System.Windows.Forms.Button SelectDirSave_button;
        private System.Windows.Forms.Button SaveDir_button;
        private System.Windows.Forms.TreeView NewDir_treeView;
        private System.Windows.Forms.FolderBrowserDialog SelectDir_folderBrowserDialog;
        private System.Windows.Forms.ToolTip SelectedDirPathLable_toolTip;
        private System.Windows.Forms.ProgressBar StartTree_progressBar;
        private System.Windows.Forms.ToolStripMenuItem директорияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem раскрытьВсёToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem свернутьВсёToolStripMenuItem;
    }
}

