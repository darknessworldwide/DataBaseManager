namespace DatabaseManager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.contextMenuStripTreeViewExplorer = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemCreate = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStripCreateDatabase = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStripCreateTable = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.contextMenuStripProject = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStripEditData = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.contextMenuStripRename = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStripRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.contextMenuStripRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStripTabControl = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextMenuStripTabControlSave = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStripTabControlClose = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.toolStripButtonCreateDatabase = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonRefresh = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonCreateQuery = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonExecuteQuery = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButtonCreateForeignKey = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonRemoveForeignKey = new System.Windows.Forms.ToolStripButton();
            this.menuStripItemFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripItemConnectServer = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuStripItemImport = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripItemImportDatabase = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripItemImportTable = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripItemExport = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripItemExportDatabase = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripItemExportTable = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.menuStripItemExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.treeViewExplorer = new System.Windows.Forms.TreeView();
            this.imageListTreeView = new System.Windows.Forms.ImageList(this.components);
            this.nestedTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.contextMenuStripTreeViewExplorer.SuspendLayout();
            this.contextMenuStripTabControl.SuspendLayout();
            this.toolStrip.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.tableLayoutPanel.SuspendLayout();
            this.nestedTableLayoutPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStripTreeViewExplorer
            // 
            this.contextMenuStripTreeViewExplorer.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemCreate,
            this.contextMenuStripSeparator1,
            this.contextMenuStripProject,
            this.contextMenuStripEditData,
            this.contextMenuStripSeparator2,
            this.contextMenuStripRename,
            this.contextMenuStripRemove,
            this.contextMenuStripSeparator3,
            this.contextMenuStripRefresh});
            this.contextMenuStripTreeViewExplorer.Name = "contextMenuStrip";
            this.contextMenuStripTreeViewExplorer.Size = new System.Drawing.Size(181, 154);
            // 
            // toolStripMenuItemCreate
            // 
            this.toolStripMenuItemCreate.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.contextMenuStripCreateDatabase,
            this.contextMenuStripCreateTable});
            this.toolStripMenuItemCreate.Name = "toolStripMenuItemCreate";
            this.toolStripMenuItemCreate.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItemCreate.Text = "Создать";
            // 
            // contextMenuStripCreateDatabase
            // 
            this.contextMenuStripCreateDatabase.Name = "contextMenuStripCreateDatabase";
            this.contextMenuStripCreateDatabase.Size = new System.Drawing.Size(142, 22);
            this.contextMenuStripCreateDatabase.Text = "Базу данных";
            this.contextMenuStripCreateDatabase.Click += new System.EventHandler(this.CreateDatabase);
            // 
            // contextMenuStripCreateTable
            // 
            this.contextMenuStripCreateTable.Name = "contextMenuStripCreateTable";
            this.contextMenuStripCreateTable.Size = new System.Drawing.Size(142, 22);
            this.contextMenuStripCreateTable.Text = "Таблицу";
            this.contextMenuStripCreateTable.Click += new System.EventHandler(this.contextMenuStripCreateTable_Click);
            // 
            // contextMenuStripSeparator1
            // 
            this.contextMenuStripSeparator1.Name = "contextMenuStripSeparator1";
            this.contextMenuStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // contextMenuStripProject
            // 
            this.contextMenuStripProject.Name = "contextMenuStripProject";
            this.contextMenuStripProject.Size = new System.Drawing.Size(180, 22);
            this.contextMenuStripProject.Text = "Проект";
            this.contextMenuStripProject.Click += new System.EventHandler(this.contextMenuStripProject_Click);
            // 
            // contextMenuStripEditData
            // 
            this.contextMenuStripEditData.Name = "contextMenuStripEditData";
            this.contextMenuStripEditData.Size = new System.Drawing.Size(180, 22);
            this.contextMenuStripEditData.Text = "Изменение данных";
            this.contextMenuStripEditData.Click += new System.EventHandler(this.contextMenuStripEditData_Click);
            // 
            // contextMenuStripSeparator2
            // 
            this.contextMenuStripSeparator2.Name = "contextMenuStripSeparator2";
            this.contextMenuStripSeparator2.Size = new System.Drawing.Size(177, 6);
            // 
            // contextMenuStripRename
            // 
            this.contextMenuStripRename.Name = "contextMenuStripRename";
            this.contextMenuStripRename.Size = new System.Drawing.Size(180, 22);
            this.contextMenuStripRename.Text = "Переименовать";
            this.contextMenuStripRename.Click += new System.EventHandler(this.contextMenuStripRename_Click);
            // 
            // contextMenuStripRemove
            // 
            this.contextMenuStripRemove.Name = "contextMenuStripRemove";
            this.contextMenuStripRemove.Size = new System.Drawing.Size(180, 22);
            this.contextMenuStripRemove.Text = "Удалить";
            this.contextMenuStripRemove.Click += new System.EventHandler(this.contextMenuStripRemove_Click);
            // 
            // contextMenuStripSeparator3
            // 
            this.contextMenuStripSeparator3.Name = "contextMenuStripSeparator3";
            this.contextMenuStripSeparator3.Size = new System.Drawing.Size(177, 6);
            // 
            // contextMenuStripRefresh
            // 
            this.contextMenuStripRefresh.Name = "contextMenuStripRefresh";
            this.contextMenuStripRefresh.Size = new System.Drawing.Size(180, 22);
            this.contextMenuStripRefresh.Text = "Обновить";
            this.contextMenuStripRefresh.Click += new System.EventHandler(this.RefreshTreeViewExplorer);
            // 
            // contextMenuStripTabControl
            // 
            this.contextMenuStripTabControl.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.contextMenuStripTabControlSave,
            this.contextMenuStripTabControlClose});
            this.contextMenuStripTabControl.Name = "contextMenuStripTabControl";
            this.contextMenuStripTabControl.Size = new System.Drawing.Size(134, 48);
            // 
            // contextMenuStripTabControlSave
            // 
            this.contextMenuStripTabControlSave.Name = "contextMenuStripTabControlSave";
            this.contextMenuStripTabControlSave.Size = new System.Drawing.Size(133, 22);
            this.contextMenuStripTabControlSave.Text = "Сохранить";
            this.contextMenuStripTabControlSave.Click += new System.EventHandler(this.contextMenuStripTabControlSave_Click);
            // 
            // contextMenuStripTabControlClose
            // 
            this.contextMenuStripTabControlClose.Name = "contextMenuStripTabControlClose";
            this.contextMenuStripTabControlClose.Size = new System.Drawing.Size(133, 22);
            this.contextMenuStripTabControlClose.Text = "Закрыть";
            this.contextMenuStripTabControlClose.Click += new System.EventHandler(this.contextMenuStripTabControlClose_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStrip
            // 
            this.toolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButtonCreateDatabase,
            this.toolStripButtonRefresh,
            this.toolStripSeparator1,
            this.toolStripButtonCreateQuery,
            this.toolStripButtonExecuteQuery,
            this.toolStripSeparator2,
            this.toolStripButtonCreateForeignKey,
            this.toolStripButtonRemoveForeignKey});
            this.toolStrip.Location = new System.Drawing.Point(0, 24);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(1199, 25);
            this.toolStrip.TabIndex = 0;
            this.toolStrip.Text = "toolStrip1";
            // 
            // toolStripButtonCreateDatabase
            // 
            this.toolStripButtonCreateDatabase.Image = global::DatabaseManager.Properties.Resources.database;
            this.toolStripButtonCreateDatabase.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonCreateDatabase.Name = "toolStripButtonCreateDatabase";
            this.toolStripButtonCreateDatabase.Size = new System.Drawing.Size(141, 22);
            this.toolStripButtonCreateDatabase.Text = "Создать базу данных";
            this.toolStripButtonCreateDatabase.Click += new System.EventHandler(this.CreateDatabase);
            // 
            // toolStripButtonRefresh
            // 
            this.toolStripButtonRefresh.Image = global::DatabaseManager.Properties.Resources.refresh;
            this.toolStripButtonRefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonRefresh.Name = "toolStripButtonRefresh";
            this.toolStripButtonRefresh.Size = new System.Drawing.Size(81, 22);
            this.toolStripButtonRefresh.Text = "Обновить";
            this.toolStripButtonRefresh.Click += new System.EventHandler(this.RefreshTreeViewExplorer);
            // 
            // toolStripButtonCreateQuery
            // 
            this.toolStripButtonCreateQuery.Image = global::DatabaseManager.Properties.Resources.createQuery;
            this.toolStripButtonCreateQuery.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonCreateQuery.Name = "toolStripButtonCreateQuery";
            this.toolStripButtonCreateQuery.Size = new System.Drawing.Size(111, 22);
            this.toolStripButtonCreateQuery.Text = "Создать запрос";
            this.toolStripButtonCreateQuery.Click += new System.EventHandler(this.toolStripButtonCreateQuery_Click);
            // 
            // toolStripButtonExecuteQuery
            // 
            this.toolStripButtonExecuteQuery.Image = global::DatabaseManager.Properties.Resources.executeQuery;
            this.toolStripButtonExecuteQuery.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonExecuteQuery.Name = "toolStripButtonExecuteQuery";
            this.toolStripButtonExecuteQuery.Size = new System.Drawing.Size(89, 22);
            this.toolStripButtonExecuteQuery.Text = "Выполнить";
            this.toolStripButtonExecuteQuery.Click += new System.EventHandler(this.toolStripButtonExecuteQuery_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButtonCreateForeignKey
            // 
            this.toolStripButtonCreateForeignKey.Image = global::DatabaseManager.Properties.Resources.createForeignKey;
            this.toolStripButtonCreateForeignKey.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonCreateForeignKey.Name = "toolStripButtonCreateForeignKey";
            this.toolStripButtonCreateForeignKey.Size = new System.Drawing.Size(157, 22);
            this.toolStripButtonCreateForeignKey.Text = "Создать внешний ключ";
            this.toolStripButtonCreateForeignKey.Click += new System.EventHandler(this.toolStripButtonCreateForeignKey_Click);
            // 
            // toolStripButtonRemoveForeignKey
            // 
            this.toolStripButtonRemoveForeignKey.Image = global::DatabaseManager.Properties.Resources.removeForeignKey;
            this.toolStripButtonRemoveForeignKey.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonRemoveForeignKey.Name = "toolStripButtonRemoveForeignKey";
            this.toolStripButtonRemoveForeignKey.Size = new System.Drawing.Size(103, 22);
            this.toolStripButtonRemoveForeignKey.Text = "Удалить связь";
            this.toolStripButtonRemoveForeignKey.Click += new System.EventHandler(this.toolStripButtonRemoveForeignKey_Click);
            // 
            // menuStripItemFile
            // 
            this.menuStripItemFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuStripItemConnectServer,
            this.menuStripSeparator1,
            this.menuStripItemImport,
            this.menuStripItemExport,
            this.menuStripSeparator2,
            this.menuStripItemExit});
            this.menuStripItemFile.Name = "menuStripItemFile";
            this.menuStripItemFile.Size = new System.Drawing.Size(48, 20);
            this.menuStripItemFile.Text = "Файл";
            // 
            // menuStripItemConnectServer
            // 
            this.menuStripItemConnectServer.Name = "menuStripItemConnectServer";
            this.menuStripItemConnectServer.Size = new System.Drawing.Size(194, 22);
            this.menuStripItemConnectServer.Text = "Подключить сервер...";
            this.menuStripItemConnectServer.Click += new System.EventHandler(this.ConnectServer);
            // 
            // menuStripSeparator1
            // 
            this.menuStripSeparator1.Name = "menuStripSeparator1";
            this.menuStripSeparator1.Size = new System.Drawing.Size(191, 6);
            // 
            // menuStripItemImport
            // 
            this.menuStripItemImport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuStripItemImportDatabase,
            this.menuStripItemImportTable});
            this.menuStripItemImport.Name = "menuStripItemImport";
            this.menuStripItemImport.Size = new System.Drawing.Size(194, 22);
            this.menuStripItemImport.Text = "Импорт";
            // 
            // menuStripItemImportDatabase
            // 
            this.menuStripItemImportDatabase.Name = "menuStripItemImportDatabase";
            this.menuStripItemImportDatabase.Size = new System.Drawing.Size(231, 22);
            this.menuStripItemImportDatabase.Text = "Базы данных из файла SQL...";
            this.menuStripItemImportDatabase.Click += new System.EventHandler(this.menuStripImportDatabase_Click);
            // 
            // menuStripItemImportTable
            // 
            this.menuStripItemImportTable.Name = "menuStripItemImportTable";
            this.menuStripItemImportTable.Size = new System.Drawing.Size(231, 22);
            this.menuStripItemImportTable.Text = "Таблицы из файла CSV...";
            this.menuStripItemImportTable.Click += new System.EventHandler(this.menuStripItemImportTable_Click);
            // 
            // menuStripItemExport
            // 
            this.menuStripItemExport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuStripItemExportDatabase,
            this.menuStripItemExportTable});
            this.menuStripItemExport.Name = "menuStripItemExport";
            this.menuStripItemExport.Size = new System.Drawing.Size(194, 22);
            this.menuStripItemExport.Text = "Экспорт";
            // 
            // menuStripItemExportDatabase
            // 
            this.menuStripItemExportDatabase.Name = "menuStripItemExportDatabase";
            this.menuStripItemExportDatabase.Size = new System.Drawing.Size(219, 22);
            this.menuStripItemExportDatabase.Text = "Базы данных в файл SQL...";
            this.menuStripItemExportDatabase.Click += new System.EventHandler(this.menuStripExportDatabase_Click);
            // 
            // menuStripItemExportTable
            // 
            this.menuStripItemExportTable.Name = "menuStripItemExportTable";
            this.menuStripItemExportTable.Size = new System.Drawing.Size(219, 22);
            this.menuStripItemExportTable.Text = "Таблицы в файл CSV...";
            this.menuStripItemExportTable.Click += new System.EventHandler(this.menuStripItemExportTable_Click);
            // 
            // menuStripSeparator2
            // 
            this.menuStripSeparator2.Name = "menuStripSeparator2";
            this.menuStripSeparator2.Size = new System.Drawing.Size(191, 6);
            // 
            // menuStripItemExit
            // 
            this.menuStripItemExit.Name = "menuStripItemExit";
            this.menuStripItemExit.Size = new System.Drawing.Size(194, 22);
            this.menuStripItemExit.Text = "Выход";
            this.menuStripItemExit.Click += new System.EventHandler(this.menuStripItemExit_Click);
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuStripItemFile});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1199, 24);
            this.menuStrip.TabIndex = 1;
            this.menuStrip.Text = "menuStrip1";
            // 
            // tableLayoutPanel
            // 
            this.tableLayoutPanel.ColumnCount = 2;
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 305F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel.Controls.Add(this.treeViewExplorer, 0, 0);
            this.tableLayoutPanel.Controls.Add(this.nestedTableLayoutPanel, 1, 0);
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel.Location = new System.Drawing.Point(0, 49);
            this.tableLayoutPanel.Name = "tableLayoutPanel";
            this.tableLayoutPanel.RowCount = 1;
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 596F));
            this.tableLayoutPanel.Size = new System.Drawing.Size(1199, 590);
            this.tableLayoutPanel.TabIndex = 2;
            // 
            // treeViewExplorer
            // 
            this.treeViewExplorer.ContextMenuStrip = this.contextMenuStripTreeViewExplorer;
            this.treeViewExplorer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeViewExplorer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.treeViewExplorer.ImageIndex = 0;
            this.treeViewExplorer.ImageList = this.imageListTreeView;
            this.treeViewExplorer.LabelEdit = true;
            this.treeViewExplorer.Location = new System.Drawing.Point(3, 3);
            this.treeViewExplorer.Name = "treeViewExplorer";
            this.treeViewExplorer.SelectedImageIndex = 0;
            this.treeViewExplorer.Size = new System.Drawing.Size(299, 584);
            this.treeViewExplorer.TabIndex = 5;
            this.treeViewExplorer.AfterLabelEdit += new System.Windows.Forms.NodeLabelEditEventHandler(this.TreeViewExplorer_AfterLabelEdit);
            this.treeViewExplorer.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TreeViewExplorer_AfterSelect);
            this.treeViewExplorer.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TreeViewExplorer_MouseDown);
            // 
            // imageListTreeView
            // 
            this.imageListTreeView.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListTreeView.ImageStream")));
            this.imageListTreeView.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListTreeView.Images.SetKeyName(0, "table.png");
            this.imageListTreeView.Images.SetKeyName(1, "tables.png");
            this.imageListTreeView.Images.SetKeyName(2, "database.png");
            this.imageListTreeView.Images.SetKeyName(3, "server.png");
            // 
            // nestedTableLayoutPanel
            // 
            this.nestedTableLayoutPanel.ColumnCount = 1;
            this.nestedTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.nestedTableLayoutPanel.Controls.Add(this.tabControl, 0, 0);
            this.nestedTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nestedTableLayoutPanel.Location = new System.Drawing.Point(308, 3);
            this.nestedTableLayoutPanel.Name = "nestedTableLayoutPanel";
            this.nestedTableLayoutPanel.RowCount = 2;
            this.nestedTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.nestedTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 0F));
            this.nestedTableLayoutPanel.Size = new System.Drawing.Size(888, 584);
            this.nestedTableLayoutPanel.TabIndex = 6;
            // 
            // tabControl
            // 
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(3, 3);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(882, 578);
            this.tabControl.TabIndex = 7;
            this.tabControl.MouseUp += new System.Windows.Forms.MouseEventHandler(this.TabControl_MouseUp);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1199, 639);
            this.Controls.Add(this.tableLayoutPanel);
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.menuStrip);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Database Manager";
            this.Shown += new System.EventHandler(this.ConnectServer);
            this.contextMenuStripTreeViewExplorer.ResumeLayout(false);
            this.contextMenuStripTabControl.ResumeLayout(false);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.tableLayoutPanel.ResumeLayout(false);
            this.nestedTableLayoutPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip contextMenuStripTreeViewExplorer;
        private System.Windows.Forms.ToolStripSeparator contextMenuStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemCreate;
        private System.Windows.Forms.ToolStripSeparator contextMenuStripSeparator2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripTabControl;
        private System.Windows.Forms.ToolStripSeparator contextMenuStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripMenuItem menuStripItemFile;
        private System.Windows.Forms.ToolStripSeparator menuStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuStripItemImport;
        private System.Windows.Forms.ToolStripMenuItem menuStripItemImportDatabase;
        private System.Windows.Forms.ToolStripMenuItem menuStripItemImportTable;
        private System.Windows.Forms.ToolStripMenuItem menuStripItemExport;
        private System.Windows.Forms.ToolStripMenuItem menuStripItemExportDatabase;
        private System.Windows.Forms.ToolStripMenuItem menuStripItemExportTable;
        private System.Windows.Forms.ToolStripSeparator menuStripSeparator2;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private System.Windows.Forms.TreeView treeViewExplorer;
        private System.Windows.Forms.TableLayoutPanel nestedTableLayoutPanel;
        private System.Windows.Forms.TabControl tabControl;
        public System.Windows.Forms.ToolStripMenuItem menuStripItemConnectServer;
        public System.Windows.Forms.ToolStripMenuItem menuStripItemExit;
        public System.Windows.Forms.ToolStripButton toolStripButtonCreateDatabase;
        public System.Windows.Forms.ToolStripButton toolStripButtonRefresh;
        public System.Windows.Forms.ToolStripButton toolStripButtonCreateQuery;
        public System.Windows.Forms.ToolStripButton toolStripButtonExecuteQuery;
        public System.Windows.Forms.ToolStripMenuItem contextMenuStripRename;
        public System.Windows.Forms.ToolStripMenuItem contextMenuStripRemove;
        public System.Windows.Forms.ToolStripMenuItem contextMenuStripRefresh;
        public System.Windows.Forms.ToolStripMenuItem contextMenuStripCreateDatabase;
        public System.Windows.Forms.ToolStripMenuItem contextMenuStripCreateTable;
        public System.Windows.Forms.ToolStripMenuItem contextMenuStripProject;
        public System.Windows.Forms.ToolStripMenuItem contextMenuStripEditData;
        public System.Windows.Forms.ToolStripMenuItem contextMenuStripTabControlSave;
        public System.Windows.Forms.ToolStripMenuItem contextMenuStripTabControlClose;
        private System.Windows.Forms.ImageList imageListTreeView;
        private System.Windows.Forms.ToolStripButton toolStripButtonCreateForeignKey;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton toolStripButtonRemoveForeignKey;
    }
}

