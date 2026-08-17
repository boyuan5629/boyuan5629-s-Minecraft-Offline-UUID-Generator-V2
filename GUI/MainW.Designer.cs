namespace BMOUG2.GUI
{
    partial class MainW
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            UUID = new Panel();
            PlayerUUIDOutput = new TextBox();
            PlayerUUID = new Label();
            Generate = new Button();
            PlayerNameInput = new TextBox();
            PlayerName = new Label();
            Export = new Panel();
            ExportProgressN = new Label();
            ExportProgressB = new ProgressBar();
            ExportSelected = new Button();
            AvailableServerWhitelistFile = new CheckedListBox();
            RefreshB = new Button();
            SeekInfo = new Label();
            InfoAndSettings = new Panel();
            BrowseSeekPath = new Button();
            SeekPathInput = new TextBox();
            SeekPath = new Label();
            LanguageSelector = new ComboBox();
            Lang = new Label();
            Else = new Panel();
            OpenLogs = new Button();
            SeekFolderBrowserDialog = new FolderBrowserDialog();
            UUID.SuspendLayout();
            Export.SuspendLayout();
            InfoAndSettings.SuspendLayout();
            Else.SuspendLayout();
            SuspendLayout();
            // 
            // UUID
            // 
            UUID.BackColor = SystemColors.Control;
            UUID.Controls.Add(PlayerUUIDOutput);
            UUID.Controls.Add(PlayerUUID);
            UUID.Controls.Add(Generate);
            UUID.Controls.Add(PlayerNameInput);
            UUID.Controls.Add(PlayerName);
            UUID.Location = new Point(12, 12);
            UUID.Name = "UUID";
            UUID.Size = new Size(776, 59);
            UUID.TabIndex = 0;
            // 
            // PlayerUUIDOutput
            // 
            PlayerUUIDOutput.BackColor = SystemColors.Control;
            PlayerUUIDOutput.Cursor = Cursors.IBeam;
            PlayerUUIDOutput.Location = new Point(134, 30);
            PlayerUUIDOutput.Name = "PlayerUUIDOutput";
            PlayerUUIDOutput.PlaceholderText = "gui.uuid.playeruuid.output";
            PlayerUUIDOutput.ReadOnly = true;
            PlayerUUIDOutput.Size = new Size(639, 23);
            PlayerUUIDOutput.TabIndex = 4;
            // 
            // PlayerUUID
            // 
            PlayerUUID.Location = new Point(3, 33);
            PlayerUUID.Name = "PlayerUUID";
            PlayerUUID.Size = new Size(125, 20);
            PlayerUUID.TabIndex = 3;
            PlayerUUID.Text = "gui.uuid.playeruuid";
            PlayerUUID.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Generate
            // 
            Generate.Location = new Point(681, 3);
            Generate.Name = "Generate";
            Generate.Size = new Size(92, 23);
            Generate.TabIndex = 2;
            Generate.Text = "gui.uuid.generate";
            Generate.UseVisualStyleBackColor = true;
            Generate.Click += Generate_Click;
            // 
            // PlayerNameInput
            // 
            PlayerNameInput.BackColor = SystemColors.Window;
            PlayerNameInput.Cursor = Cursors.IBeam;
            PlayerNameInput.ForeColor = SystemColors.WindowText;
            PlayerNameInput.Location = new Point(134, 3);
            PlayerNameInput.MaxLength = 32;
            PlayerNameInput.Name = "PlayerNameInput";
            PlayerNameInput.PlaceholderText = "gui.uuid.playername.input";
            PlayerNameInput.Size = new Size(541, 23);
            PlayerNameInput.TabIndex = 1;
            // 
            // PlayerName
            // 
            PlayerName.Location = new Point(3, 6);
            PlayerName.Name = "PlayerName";
            PlayerName.Size = new Size(125, 17);
            PlayerName.TabIndex = 0;
            PlayerName.Text = "gui.uuid.playername";
            PlayerName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Export
            // 
            Export.Controls.Add(ExportProgressN);
            Export.Controls.Add(ExportProgressB);
            Export.Controls.Add(ExportSelected);
            Export.Controls.Add(AvailableServerWhitelistFile);
            Export.Controls.Add(RefreshB);
            Export.Controls.Add(SeekInfo);
            Export.Location = new Point(12, 77);
            Export.Name = "Export";
            Export.Size = new Size(776, 320);
            Export.TabIndex = 1;
            // 
            // ExportProgressN
            // 
            ExportProgressN.Location = new Point(710, 295);
            ExportProgressN.Name = "ExportProgressN";
            ExportProgressN.Size = new Size(63, 17);
            ExportProgressN.TabIndex = 7;
            ExportProgressN.Text = "gui.status.ready";
            // 
            // ExportProgressB
            // 
            ExportProgressB.Location = new Point(184, 292);
            ExportProgressB.MarqueeAnimationSpeed = 50;
            ExportProgressB.Maximum = 50;
            ExportProgressB.Name = "ExportProgressB";
            ExportProgressB.Size = new Size(520, 23);
            ExportProgressB.Step = 1;
            ExportProgressB.TabIndex = 6;
            // 
            // ExportSelected
            // 
            ExportSelected.Location = new Point(5, 292);
            ExportSelected.Name = "ExportSelected";
            ExportSelected.Size = new Size(173, 23);
            ExportSelected.TabIndex = 5;
            ExportSelected.Text = "gui.export.exportsele";
            ExportSelected.UseVisualStyleBackColor = true;
            ExportSelected.Click += ExportSelected_Click;
            // 
            // AvailableServerWhitelistFile
            // 
            AvailableServerWhitelistFile.FormattingEnabled = true;
            AvailableServerWhitelistFile.HorizontalScrollbar = true;
            AvailableServerWhitelistFile.Location = new Point(5, 34);
            AvailableServerWhitelistFile.Name = "AvailableServerWhitelistFile";
            AvailableServerWhitelistFile.Size = new Size(768, 256);
            AvailableServerWhitelistFile.TabIndex = 4;
            // 
            // RefreshB
            // 
            RefreshB.Location = new Point(681, 5);
            RefreshB.Name = "RefreshB";
            RefreshB.Size = new Size(92, 26);
            RefreshB.TabIndex = 3;
            RefreshB.Text = "gui.export.Refresh";
            RefreshB.UseVisualStyleBackColor = true;
            RefreshB.Click += RefreshB_Click;
            // 
            // SeekInfo
            // 
            SeekInfo.Location = new Point(5, 5);
            SeekInfo.Name = "SeekInfo";
            SeekInfo.Size = new Size(670, 25);
            SeekInfo.TabIndex = 0;
            SeekInfo.Text = "gui.export.findserver";
            // 
            // InfoAndSettings
            // 
            InfoAndSettings.Controls.Add(BrowseSeekPath);
            InfoAndSettings.Controls.Add(SeekPathInput);
            InfoAndSettings.Controls.Add(SeekPath);
            InfoAndSettings.Controls.Add(LanguageSelector);
            InfoAndSettings.Controls.Add(Lang);
            InfoAndSettings.Location = new Point(12, 403);
            InfoAndSettings.Name = "InfoAndSettings";
            InfoAndSettings.Size = new Size(549, 42);
            InfoAndSettings.TabIndex = 2;
            // 
            // BrowseSeekPath
            // 
            BrowseSeekPath.Location = new Point(471, 10);
            BrowseSeekPath.Name = "BrowseSeekPath";
            BrowseSeekPath.Size = new Size(75, 23);
            BrowseSeekPath.TabIndex = 4;
            BrowseSeekPath.Text = "gui.ias.browse";
            BrowseSeekPath.UseVisualStyleBackColor = true;
            BrowseSeekPath.Click += BrowseSeekPath_Click;
            // 
            // SeekPathInput
            // 
            SeekPathInput.Location = new Point(348, 10);
            SeekPathInput.Name = "SeekPathInput";
            SeekPathInput.Size = new Size(117, 23);
            SeekPathInput.TabIndex = 3;
            SeekPathInput.TextChanged += SeekPathInput_TextChanged;
            // 
            // SeekPath
            // 
            SeekPath.AutoSize = true;
            SeekPath.Location = new Point(241, 13);
            SeekPath.Name = "SeekPath";
            SeekPath.Size = new Size(101, 17);
            SeekPath.TabIndex = 2;
            SeekPath.Text = "gui.ias.seekpath";
            // 
            // LanguageSelector
            // 
            LanguageSelector.FormattingEnabled = true;
            LanguageSelector.Items.AddRange(new object[] { "en_us" });
            LanguageSelector.Location = new Point(110, 10);
            LanguageSelector.Name = "LanguageSelector";
            LanguageSelector.Size = new Size(121, 25);
            LanguageSelector.TabIndex = 1;
            LanguageSelector.SelectedIndexChanged += LanguageSelector_SelectedIndexChanged;
            // 
            // Lang
            // 
            Lang.AutoSize = true;
            Lang.Location = new Point(5, 13);
            Lang.Name = "Lang";
            Lang.Size = new Size(108, 17);
            Lang.TabIndex = 0;
            Lang.Text = "gui.ias.languages";
            Lang.TextAlign = ContentAlignment.TopRight;
            // 
            // Else
            // 
            Else.Controls.Add(OpenLogs);
            Else.Location = new Point(567, 403);
            Else.Name = "Else";
            Else.Size = new Size(221, 42);
            Else.TabIndex = 3;
            // 
            // OpenLogs
            // 
            OpenLogs.Location = new Point(3, 3);
            OpenLogs.Name = "OpenLogs";
            OpenLogs.Size = new Size(215, 36);
            OpenLogs.TabIndex = 0;
            OpenLogs.Text = "gui.else.openlogs";
            OpenLogs.UseVisualStyleBackColor = true;
            OpenLogs.Click += OpenLogs_Click;
            // 
            // MainW
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.Control;
            ClientSize = new Size(800, 450);
            Controls.Add(Else);
            Controls.Add(InfoAndSettings);
            Controls.Add(Export);
            Controls.Add(UUID);
            MaximizeBox = false;
            Name = "MainW";
            ShowIcon = false;
            Text = "core.FullName";
            FormClosing += MainW_FormClosing;
            UUID.ResumeLayout(false);
            UUID.PerformLayout();
            Export.ResumeLayout(false);
            InfoAndSettings.ResumeLayout(false);
            InfoAndSettings.PerformLayout();
            Else.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel UUID;
        private Label PlayerName;
        private Button Generate;
        private TextBox PlayerNameInput;
        private TextBox PlayerUUIDOutput;
        private Label PlayerUUID;
        private Panel Export;
        private Label SeekInfo;
        private Button RefreshB;
        private CheckedListBox AvailableServerWhitelistFile;
        private Button ExportSelected;
        private ProgressBar ExportProgressB;
        private Panel InfoAndSettings;
        private Panel Else;
        private Button OpenLogs;
        private Label ExportProgressN;
        private Label Lang;
        private TextBox SeekPathInput;
        private Label SeekPath;
        private ComboBox LanguageSelector;
        private Button BrowseSeekPath;
        private FolderBrowserDialog SeekFolderBrowserDialog;
    }
}