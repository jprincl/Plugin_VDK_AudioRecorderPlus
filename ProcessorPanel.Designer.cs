namespace SDRSharp.AudioRecorderPlus
{
    partial class ProcessorPanel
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            enableCheckBox = new System.Windows.Forms.CheckBox();
            transportTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            recordButton = new System.Windows.Forms.Button();
            pauseCheckBox = new System.Windows.Forms.CheckBox();
            stopButton = new System.Windows.Forms.Button();
            statusCaptionLabel = new System.Windows.Forms.Label();
            statusLabel = new System.Windows.Forms.Label();
            durationCaptionLabel = new System.Windows.Forms.Label();
            durationLabel = new System.Windows.Forms.Label();
            sizeCaptionLabel = new System.Windows.Forms.Label();
            sizeLabel = new System.Windows.Forms.Label();
            rateCaptionLabel = new System.Windows.Forms.Label();
            rateLabel = new System.Windows.Forms.Label();
            droppedCaptionLabel = new System.Windows.Forms.Label();
            droppedLabel = new System.Windows.Forms.Label();
            freeCaptionLabel = new System.Windows.Forms.Label();
            freeLabel = new System.Windows.Forms.Label();
            fileLabel = new System.Windows.Forms.Label();
            folderCaptionLabel = new System.Windows.Forms.Label();
            folderTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            browseButton = new System.Windows.Forms.Button();
            openFolderButton = new System.Windows.Forms.Button();
            folderLabel = new System.Windows.Forms.Label();
            formatCaptionLabel = new System.Windows.Forms.Label();
            formatComboBox = new SDRSharp.PanView.DoubleBufferedComboBox();
            channelsCaptionLabel = new System.Windows.Forms.Label();
            channelsComboBox = new SDRSharp.PanView.DoubleBufferedComboBox();
            autoPauseCheckBox = new System.Windows.Forms.CheckBox();
            squelchLabel = new System.Windows.Forms.Label();
            hangCaptionLabel = new System.Windows.Forms.Label();
            hangNumericUpDown = new SDRSharp.PanView.DoubleBufferedNumericUpDown();
            newFilePerTransmissionCheckBox = new System.Windows.Forms.CheckBox();
            newFileOnFrequencyCheckBox = new System.Windows.Forms.CheckBox();
            minimumCaptionLabel = new System.Windows.Forms.Label();
            minimumNumericUpDown = new SDRSharp.PanView.DoubleBufferedNumericUpDown();
            mainTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            refreshTimer = new System.Windows.Forms.Timer(components);
            toolTip = new System.Windows.Forms.ToolTip(components);
            transportTableLayoutPanel.SuspendLayout();
            folderTableLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)hangNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)minimumNumericUpDown).BeginInit();
            mainTableLayoutPanel.SuspendLayout();
            SuspendLayout();
            //
            // enableCheckBox
            //
            enableCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            enableCheckBox.AutoSize = true;
            enableCheckBox.Name = "enableCheckBox";
            enableCheckBox.TabIndex = 0;
            enableCheckBox.Text = "Enabled";
            enableCheckBox.CheckedChanged += enableCheckBox_ValueChanged;
            //
            // recordButton
            //
            recordButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            recordButton.FlatAppearance.BorderSize = 0;
            recordButton.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            recordButton.Margin = new System.Windows.Forms.Padding(3);
            recordButton.Name = "recordButton";
            recordButton.Size = new System.Drawing.Size(40, 40);
            recordButton.TabIndex = 0;
            recordButton.Click += recordButton_Click;
            //
            // pauseCheckBox
            //
            pauseCheckBox.Appearance = System.Windows.Forms.Appearance.Button;
            pauseCheckBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            pauseCheckBox.FlatAppearance.BorderSize = 0;
            pauseCheckBox.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            pauseCheckBox.Margin = new System.Windows.Forms.Padding(3);
            pauseCheckBox.Name = "pauseCheckBox";
            pauseCheckBox.Size = new System.Drawing.Size(40, 40);
            pauseCheckBox.TabIndex = 1;
            pauseCheckBox.CheckedChanged += pauseCheckBox_CheckedChanged;
            //
            // stopButton
            //
            stopButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            stopButton.FlatAppearance.BorderSize = 0;
            stopButton.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            stopButton.Margin = new System.Windows.Forms.Padding(3);
            stopButton.Name = "stopButton";
            stopButton.Size = new System.Drawing.Size(40, 40);
            stopButton.TabIndex = 2;
            stopButton.Click += stopButton_Click;
            //
            // transportTableLayoutPanel
            //
            transportTableLayoutPanel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            transportTableLayoutPanel.AutoSize = true;
            transportTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            transportTableLayoutPanel.ColumnCount = 3;
            transportTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            transportTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            transportTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            transportTableLayoutPanel.Controls.Add(recordButton, 0, 0);
            transportTableLayoutPanel.Controls.Add(pauseCheckBox, 1, 0);
            transportTableLayoutPanel.Controls.Add(stopButton, 2, 0);
            transportTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            transportTableLayoutPanel.Name = "transportTableLayoutPanel";
            transportTableLayoutPanel.RowCount = 1;
            transportTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            transportTableLayoutPanel.TabIndex = 1;
            //
            // statusCaptionLabel
            //
            statusCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            statusCaptionLabel.AutoSize = true;
            statusCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            statusCaptionLabel.Name = "statusCaptionLabel";
            statusCaptionLabel.Text = "Status";
            statusCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // statusLabel
            //
            statusLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            statusLabel.AutoSize = true;
            statusLabel.Margin = new System.Windows.Forms.Padding(3);
            statusLabel.Name = "statusLabel";
            statusLabel.Text = "Stopped";
            statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // durationCaptionLabel
            //
            durationCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            durationCaptionLabel.AutoSize = true;
            durationCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            durationCaptionLabel.Name = "durationCaptionLabel";
            durationCaptionLabel.Text = "Duration (h:m:s)";
            durationCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // durationLabel
            //
            durationLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            durationLabel.AutoSize = true;
            durationLabel.Margin = new System.Windows.Forms.Padding(3);
            durationLabel.Name = "durationLabel";
            durationLabel.Text = "00:00:00";
            durationLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // sizeCaptionLabel
            //
            sizeCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            sizeCaptionLabel.AutoSize = true;
            sizeCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            sizeCaptionLabel.Name = "sizeCaptionLabel";
            sizeCaptionLabel.Text = "File Size";
            sizeCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // sizeLabel
            //
            sizeLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            sizeLabel.AutoSize = true;
            sizeLabel.Margin = new System.Windows.Forms.Padding(3);
            sizeLabel.Name = "sizeLabel";
            sizeLabel.Text = "0.00 MB";
            sizeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // rateCaptionLabel
            //
            rateCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            rateCaptionLabel.AutoSize = true;
            rateCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            rateCaptionLabel.Name = "rateCaptionLabel";
            rateCaptionLabel.Text = "Sample Rate";
            rateCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // rateLabel
            //
            rateLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            rateLabel.AutoSize = true;
            rateLabel.Margin = new System.Windows.Forms.Padding(3);
            rateLabel.Name = "rateLabel";
            rateLabel.Text = "-";
            rateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // droppedCaptionLabel
            //
            droppedCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            droppedCaptionLabel.AutoSize = true;
            droppedCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            droppedCaptionLabel.Name = "droppedCaptionLabel";
            droppedCaptionLabel.Text = "Dropped Audio";
            droppedCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // droppedLabel
            //
            droppedLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            droppedLabel.AutoSize = true;
            droppedLabel.Margin = new System.Windows.Forms.Padding(3);
            droppedLabel.Name = "droppedLabel";
            droppedLabel.Text = "0.0 s";
            droppedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // freeCaptionLabel
            //
            freeCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            freeCaptionLabel.AutoSize = true;
            freeCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            freeCaptionLabel.Name = "freeCaptionLabel";
            freeCaptionLabel.Text = "Free Space";
            freeCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // freeLabel
            //
            freeLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            freeLabel.AutoSize = true;
            freeLabel.Margin = new System.Windows.Forms.Padding(3);
            freeLabel.Name = "freeLabel";
            freeLabel.Text = "-";
            freeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // fileLabel
            //
            fileLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            fileLabel.AutoEllipsis = true;
            mainTableLayoutPanel.SetColumnSpan(fileLabel, 2);
            fileLabel.Margin = new System.Windows.Forms.Padding(3);
            fileLabel.Name = "fileLabel";
            fileLabel.Size = new System.Drawing.Size(240, 17);
            fileLabel.Text = "-";
            fileLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // folderCaptionLabel
            //
            folderCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            folderCaptionLabel.AutoSize = true;
            folderCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            folderCaptionLabel.Name = "folderCaptionLabel";
            folderCaptionLabel.Text = "Folder";
            folderCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // browseButton
            //
            browseButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            browseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            browseButton.Margin = new System.Windows.Forms.Padding(3);
            browseButton.Name = "browseButton";
            browseButton.TabIndex = 0;
            browseButton.Text = "Browse...";
            browseButton.Click += browseButton_Click;
            //
            // openFolderButton
            //
            openFolderButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            openFolderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            openFolderButton.Margin = new System.Windows.Forms.Padding(3);
            openFolderButton.Name = "openFolderButton";
            openFolderButton.TabIndex = 1;
            openFolderButton.Text = "Open Folder";
            openFolderButton.Click += openFolderButton_Click;
            //
            // folderTableLayoutPanel
            //
            folderTableLayoutPanel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            folderTableLayoutPanel.AutoSize = true;
            folderTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            folderTableLayoutPanel.ColumnCount = 2;
            folderTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            folderTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            folderTableLayoutPanel.Controls.Add(browseButton, 0, 0);
            folderTableLayoutPanel.Controls.Add(openFolderButton, 1, 0);
            folderTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            folderTableLayoutPanel.Name = "folderTableLayoutPanel";
            folderTableLayoutPanel.RowCount = 1;
            folderTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            folderTableLayoutPanel.TabIndex = 3;
            //
            // folderLabel
            //
            folderLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            folderLabel.AutoEllipsis = true;
            mainTableLayoutPanel.SetColumnSpan(folderLabel, 2);
            folderLabel.Margin = new System.Windows.Forms.Padding(3);
            folderLabel.Name = "folderLabel";
            folderLabel.Size = new System.Drawing.Size(240, 17);
            folderLabel.Text = "-";
            folderLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // formatCaptionLabel
            //
            formatCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            formatCaptionLabel.AutoSize = true;
            formatCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            formatCaptionLabel.Name = "formatCaptionLabel";
            formatCaptionLabel.Text = "Sample Format";
            formatCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // formatComboBox
            //
            formatComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            formatComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            formatComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            formatComboBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            formatComboBox.Items.AddRange(new object[] { "16 Bit PCM", "8 Bit PCM" });
            formatComboBox.Margin = new System.Windows.Forms.Padding(3);
            formatComboBox.Name = "formatComboBox";
            formatComboBox.TabIndex = 4;
            formatComboBox.SelectedIndexChanged += formatComboBox_SelectedIndexChanged;
            //
            // channelsCaptionLabel
            //
            channelsCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            channelsCaptionLabel.AutoSize = true;
            channelsCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            channelsCaptionLabel.Name = "channelsCaptionLabel";
            channelsCaptionLabel.Text = "Channels";
            channelsCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // channelsComboBox
            //
            channelsComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            channelsComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            channelsComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            channelsComboBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            channelsComboBox.Items.AddRange(new object[] { "Mono", "Stereo" });
            channelsComboBox.Margin = new System.Windows.Forms.Padding(3);
            channelsComboBox.Name = "channelsComboBox";
            channelsComboBox.TabIndex = 5;
            channelsComboBox.SelectedIndexChanged += channelsComboBox_SelectedIndexChanged;
            //
            // autoPauseCheckBox
            //
            autoPauseCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            autoPauseCheckBox.AutoSize = true;
            autoPauseCheckBox.Name = "autoPauseCheckBox";
            autoPauseCheckBox.TabIndex = 6;
            autoPauseCheckBox.Text = "Pause on Squelch";
            autoPauseCheckBox.CheckedChanged += autoPauseCheckBox_CheckedChanged;
            //
            // squelchLabel
            //
            squelchLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            squelchLabel.AutoSize = true;
            squelchLabel.Margin = new System.Windows.Forms.Padding(3);
            squelchLabel.Name = "squelchLabel";
            squelchLabel.Text = "-";
            squelchLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // hangCaptionLabel
            //
            hangCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            hangCaptionLabel.AutoSize = true;
            hangCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            hangCaptionLabel.Name = "hangCaptionLabel";
            hangCaptionLabel.Text = "Hang Time (s)";
            hangCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // hangNumericUpDown
            //
            hangNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            hangNumericUpDown.DecimalPlaces = 1;
            hangNumericUpDown.Font = new System.Drawing.Font("Segoe UI", 11F);
            hangNumericUpDown.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            hangNumericUpDown.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            hangNumericUpDown.MinimumSize = new System.Drawing.Size(30, 0);
            hangNumericUpDown.Name = "hangNumericUpDown";
            hangNumericUpDown.TabIndex = 7;
            hangNumericUpDown.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            hangNumericUpDown.ValueChanged += hangNumericUpDown_ValueChanged;
            //
            // newFilePerTransmissionCheckBox
            //
            newFilePerTransmissionCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            newFilePerTransmissionCheckBox.AutoSize = true;
            mainTableLayoutPanel.SetColumnSpan(newFilePerTransmissionCheckBox, 2);
            newFilePerTransmissionCheckBox.Name = "newFilePerTransmissionCheckBox";
            newFilePerTransmissionCheckBox.TabIndex = 8;
            newFilePerTransmissionCheckBox.Text = "New File per Transmission";
            newFilePerTransmissionCheckBox.CheckedChanged += newFilePerTransmissionCheckBox_CheckedChanged;
            //
            // newFileOnFrequencyCheckBox
            //
            newFileOnFrequencyCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            newFileOnFrequencyCheckBox.AutoSize = true;
            mainTableLayoutPanel.SetColumnSpan(newFileOnFrequencyCheckBox, 2);
            newFileOnFrequencyCheckBox.Name = "newFileOnFrequencyCheckBox";
            newFileOnFrequencyCheckBox.TabIndex = 9;
            newFileOnFrequencyCheckBox.Text = "New File on Frequency Change";
            newFileOnFrequencyCheckBox.CheckedChanged += newFileOnFrequencyCheckBox_CheckedChanged;
            //
            // minimumCaptionLabel
            //
            minimumCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            minimumCaptionLabel.AutoSize = true;
            minimumCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            minimumCaptionLabel.Name = "minimumCaptionLabel";
            minimumCaptionLabel.Text = "Discard Shorter Than (s)";
            minimumCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // minimumNumericUpDown
            //
            minimumNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            minimumNumericUpDown.Font = new System.Drawing.Font("Segoe UI", 11F);
            minimumNumericUpDown.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            minimumNumericUpDown.MinimumSize = new System.Drawing.Size(30, 0);
            minimumNumericUpDown.Name = "minimumNumericUpDown";
            minimumNumericUpDown.TabIndex = 10;
            minimumNumericUpDown.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            minimumNumericUpDown.ValueChanged += minimumNumericUpDown_ValueChanged;
            //
            // mainTableLayoutPanel
            //
            mainTableLayoutPanel.AutoSize = true;
            mainTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            mainTableLayoutPanel.ColumnCount = 2;
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainTableLayoutPanel.Controls.Add(enableCheckBox, 0, 0);
            mainTableLayoutPanel.Controls.Add(transportTableLayoutPanel, 0, 1);
            mainTableLayoutPanel.Controls.Add(statusCaptionLabel, 0, 2);
            mainTableLayoutPanel.Controls.Add(statusLabel, 1, 2);
            mainTableLayoutPanel.Controls.Add(durationCaptionLabel, 0, 3);
            mainTableLayoutPanel.Controls.Add(durationLabel, 1, 3);
            mainTableLayoutPanel.Controls.Add(sizeCaptionLabel, 0, 4);
            mainTableLayoutPanel.Controls.Add(sizeLabel, 1, 4);
            mainTableLayoutPanel.Controls.Add(rateCaptionLabel, 0, 5);
            mainTableLayoutPanel.Controls.Add(rateLabel, 1, 5);
            mainTableLayoutPanel.Controls.Add(droppedCaptionLabel, 0, 6);
            mainTableLayoutPanel.Controls.Add(droppedLabel, 1, 6);
            mainTableLayoutPanel.Controls.Add(freeCaptionLabel, 0, 7);
            mainTableLayoutPanel.Controls.Add(freeLabel, 1, 7);
            mainTableLayoutPanel.Controls.Add(fileLabel, 0, 8);
            mainTableLayoutPanel.Controls.Add(folderCaptionLabel, 0, 9);
            mainTableLayoutPanel.Controls.Add(folderTableLayoutPanel, 1, 9);
            mainTableLayoutPanel.Controls.Add(folderLabel, 0, 10);
            mainTableLayoutPanel.Controls.Add(formatCaptionLabel, 0, 11);
            mainTableLayoutPanel.Controls.Add(formatComboBox, 1, 11);
            mainTableLayoutPanel.Controls.Add(channelsCaptionLabel, 0, 12);
            mainTableLayoutPanel.Controls.Add(channelsComboBox, 1, 12);
            mainTableLayoutPanel.Controls.Add(autoPauseCheckBox, 0, 13);
            mainTableLayoutPanel.Controls.Add(squelchLabel, 1, 13);
            mainTableLayoutPanel.Controls.Add(hangCaptionLabel, 0, 14);
            mainTableLayoutPanel.Controls.Add(hangNumericUpDown, 1, 14);
            mainTableLayoutPanel.Controls.Add(newFilePerTransmissionCheckBox, 0, 15);
            mainTableLayoutPanel.Controls.Add(newFileOnFrequencyCheckBox, 0, 16);
            mainTableLayoutPanel.Controls.Add(minimumCaptionLabel, 0, 17);
            mainTableLayoutPanel.Controls.Add(minimumNumericUpDown, 1, 17);
            mainTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Top;
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.RowCount = 18;
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.SetColumnSpan(transportTableLayoutPanel, 2);
            mainTableLayoutPanel.TabIndex = 0;
            //
            // refreshTimer
            //
            refreshTimer.Interval = 500;
            refreshTimer.Tick += refreshTimer_Tick;
            //
            // ProcessorPanel
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            Controls.Add(mainTableLayoutPanel);
            Name = "ProcessorPanel";
            Size = new System.Drawing.Size(250, 600);
            transportTableLayoutPanel.ResumeLayout(false);
            folderTableLayoutPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)hangNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)minimumNumericUpDown).EndInit();
            mainTableLayoutPanel.ResumeLayout(false);
            mainTableLayoutPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.CheckBox enableCheckBox;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel transportTableLayoutPanel;
        private System.Windows.Forms.Button recordButton;
        private System.Windows.Forms.CheckBox pauseCheckBox;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Label statusCaptionLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label durationCaptionLabel;
        private System.Windows.Forms.Label durationLabel;
        private System.Windows.Forms.Label sizeCaptionLabel;
        private System.Windows.Forms.Label sizeLabel;
        private System.Windows.Forms.Label rateCaptionLabel;
        private System.Windows.Forms.Label rateLabel;
        private System.Windows.Forms.Label droppedCaptionLabel;
        private System.Windows.Forms.Label droppedLabel;
        private System.Windows.Forms.Label freeCaptionLabel;
        private System.Windows.Forms.Label freeLabel;
        private System.Windows.Forms.Label fileLabel;
        private System.Windows.Forms.Label folderCaptionLabel;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel folderTableLayoutPanel;
        private System.Windows.Forms.Button browseButton;
        private System.Windows.Forms.Button openFolderButton;
        private System.Windows.Forms.Label folderLabel;
        private System.Windows.Forms.Label formatCaptionLabel;
        private SDRSharp.PanView.DoubleBufferedComboBox formatComboBox;
        private System.Windows.Forms.Label channelsCaptionLabel;
        private SDRSharp.PanView.DoubleBufferedComboBox channelsComboBox;
        private System.Windows.Forms.CheckBox autoPauseCheckBox;
        private System.Windows.Forms.Label squelchLabel;
        private System.Windows.Forms.Label hangCaptionLabel;
        private SDRSharp.PanView.DoubleBufferedNumericUpDown hangNumericUpDown;
        private System.Windows.Forms.CheckBox newFilePerTransmissionCheckBox;
        private System.Windows.Forms.CheckBox newFileOnFrequencyCheckBox;
        private System.Windows.Forms.Label minimumCaptionLabel;
        private SDRSharp.PanView.DoubleBufferedNumericUpDown minimumNumericUpDown;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel mainTableLayoutPanel;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
