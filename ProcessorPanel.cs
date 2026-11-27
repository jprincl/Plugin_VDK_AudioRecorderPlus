using SDRSharp.Common;
using SDRSharp.PanView;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace SDRSharp.AudioRecorderPlus
{
    public partial class ProcessorPanel : UserControl
    {
        private const int IconSize = 20; // px

        private AudioRecorderPlusProcessor _processor;
        private ISharpControl _control;
        private Bitmap _recordIcon;
        private Bitmap _pauseIcon;
        private Bitmap _stopIcon;

        public ProcessorPanel(AudioRecorderPlusProcessor processor, ISharpControl control)
        {
            _processor = processor;
            _control = control;

            InitializeComponent();

            this.AutoSize = true;
            this.Dock = DockStyle.Top;

            toolTip.SetToolTip(recordButton, "Start recording to a new file");
            toolTip.SetToolTip(pauseCheckBox, "Pause / resume writing to the same file");
            toolTip.SetToolTip(stopButton, "Stop recording and close the file");
            toolTip.SetToolTip(browseButton, "Choose the folder for new recordings");
            toolTip.SetToolTip(openFolderButton, "Open the recording folder in Explorer");

            enableCheckBox.Checked = _processor.Enabled;
            formatComboBox.SelectedIndex = _processor.BitsPerSample == 8 ? 1 : 0;
            channelsComboBox.SelectedIndex = _processor.Channels == 1 ? 0 : 1;
            autoPauseCheckBox.Checked = _processor.AutoPause;
            hangNumericUpDown.Value = Math.Min(Math.Max((decimal)_processor.HangTime, hangNumericUpDown.Minimum), hangNumericUpDown.Maximum);
            newFilePerTransmissionCheckBox.Checked = _processor.NewFilePerTransmission;
            newFileOnFrequencyCheckBox.Checked = _processor.NewFileOnFrequencyChange;
            minimumNumericUpDown.Value = Math.Min(Math.Max((decimal)_processor.MinimumLength, minimumNumericUpDown.Minimum), minimumNumericUpDown.Maximum);

            enableCheckBox_ValueChanged(null, null);
            formatComboBox_SelectedIndexChanged(null, null);
            channelsComboBox_SelectedIndexChanged(null, null);
            autoPauseCheckBox_CheckedChanged(null, null);
            hangNumericUpDown_ValueChanged(null, null);
            newFilePerTransmissionCheckBox_CheckedChanged(null, null);
            newFileOnFrequencyCheckBox_CheckedChanged(null, null);
            minimumNumericUpDown_ValueChanged(null, null);
            ShowFolder();

            _control.PropertyChanged += control_PropertyChanged;
            ApplyTheme();
        }

        public void StopTimer()
        {
            refreshTimer.Enabled = false;
        }

        private void control_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "ThemeIsDark":
                    ApplyTheme();
                    break;

                case "StartRadio":
                case "StopRadio":
                    UpdateControls();
                    break;
            }
        }

        private void ApplyTheme()
        {
            var dark = _control.ThemeIsDark;
            var foreColor = _control.ThemeForeColor;
            var recordColor = dark ? Color.FromArgb(240, 80, 80) : Color.FromArgb(200, 30, 30);

            ReplaceIcon(ref _recordIcon, MakeIcon(0, recordColor));
            ReplaceIcon(ref _pauseIcon, MakeIcon(1, foreColor));
            ReplaceIcon(ref _stopIcon, MakeIcon(2, foreColor));
            recordButton.Image = _recordIcon;
            pauseCheckBox.Image = _pauseIcon;
            stopButton.Image = _stopIcon;
            pauseCheckBox.FlatAppearance.CheckedBackColor = dark ? ThemeService.DarkButtonColor : ThemeService.LightButtonColor;
        }

        private static void ReplaceIcon(ref Bitmap icon, Bitmap newIcon)
        {
            var old = icon;
            icon = newIcon;
            if (old != null)
            {
                old.Dispose();
            }
        }

        // kind: 0 = record (disc), 1 = pause (two bars), 2 = stop (square)
        private static Bitmap MakeIcon(int kind, Color color)
        {
            var bitmap = new Bitmap(IconSize, IconSize);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var brush = new SolidBrush(color))
                {
                    switch (kind)
                    {
                        case 0:
                            graphics.FillEllipse(brush, 2, 2, IconSize - 4, IconSize - 4);
                            break;

                        case 1:
                            graphics.FillRectangle(brush, 4, 3, 4, IconSize - 6);
                            graphics.FillRectangle(brush, IconSize - 8, 3, 4, IconSize - 6);
                            break;

                        default:
                            graphics.FillRectangle(brush, 4, 4, IconSize - 8, IconSize - 8);
                            break;
                    }
                }
            }
            return bitmap;
        }

        private void UpdateControls()
        {
            var enabled = _processor.Enabled;
            var active = _processor.SessionActive;

            recordButton.Enabled = enabled && !active && _control.IsPlaying;
            pauseCheckBox.Enabled = enabled && active;
            stopButton.Enabled = enabled && active;
            formatComboBox.Enabled = !active;
            channelsComboBox.Enabled = !active;
            browseButton.Enabled = !active;

            if (!active && pauseCheckBox.Checked)
            {
                pauseCheckBox.Checked = false;
            }
        }

        private void ShowFolder()
        {
            folderLabel.Text = _processor.Folder;
            toolTip.SetToolTip(folderLabel, _processor.Folder);
        }

        private void enableCheckBox_ValueChanged(object sender, EventArgs e)
        {
            _processor.Enabled = enableCheckBox.Checked;
            refreshTimer.Enabled = _processor.Enabled;
            UpdateControls();
            refreshTimer_Tick(null, null);
        }

        private void recordButton_Click(object sender, EventArgs e)
        {
            _processor.ReadHostState();
            _processor.StartRecording();
            UpdateControls();
            refreshTimer_Tick(null, null);
        }

        private void pauseCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _processor.ManualPause = pauseCheckBox.Checked;
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            _processor.StopRecording();
            UpdateControls();
            refreshTimer_Tick(null, null);
        }

        private void browseButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Folder for new recordings";
                dialog.UseDescriptionForTitle = true;
                dialog.SelectedPath = _processor.Folder;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _processor.Folder = dialog.SelectedPath;
                    ShowFolder();
                }
            }
        }

        private void openFolderButton_Click(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(_processor.Folder);
                var startInfo = new ProcessStartInfo();
                startInfo.FileName = _processor.Folder;
                startInfo.UseShellExecute = true;
                using (Process.Start(startInfo))
                {
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Unable to open " + _processor.Folder + ": " + ex.Message, "Audio Recorder+", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void formatComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            _processor.BitsPerSample = formatComboBox.SelectedIndex == 1 ? 8 : 16;
        }

        private void channelsComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            _processor.Channels = channelsComboBox.SelectedIndex == 0 ? 1 : 2;
        }

        private void autoPauseCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _processor.AutoPause = autoPauseCheckBox.Checked;
        }

        private void hangNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            _processor.HangTime = (double)hangNumericUpDown.Value;
        }

        private void newFilePerTransmissionCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _processor.NewFilePerTransmission = newFilePerTransmissionCheckBox.Checked;
        }

        private void newFileOnFrequencyCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _processor.NewFileOnFrequencyChange = newFileOnFrequencyCheckBox.Checked;
        }

        private void minimumNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            _processor.MinimumLength = (double)minimumNumericUpDown.Value;
        }

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!_processor.Enabled)
            {
                var failure = _processor.Failure;
                statusLabel.Text = failure != null ? "Failed: " + failure : "Disabled";
                UpdateControls();
                return;
            }

            _processor.ReadHostState();
            if (_processor.Failed)
            {
                _processor.StopRecording();
            }
            UpdateControls();

            var active = _processor.SessionActive;
            var status = _processor.Status;
            var error = _processor.Error;
            var rate = _processor.AudioRate;
            var frames = _processor.FileFrames;
            var bytes = _processor.FileBytes;
            var hang = _processor.HangRemaining;
            var dropped = _processor.DroppedFrames;
            var available = _processor.AvailableBytes;
            var fileName = _processor.FileName;
            var discarded = _processor.FileDiscarded;

            if (!active)
            {
                statusLabel.Text = error != null ? "Stopped: " + error : "Stopped";
            }
            else if (_processor.ManualPause)
            {
                statusLabel.Text = "Paused (manual)";
            }
            else
            {
                switch (status)
                {
                    case RecorderStatus.Recording:
                        statusLabel.Text = "Recording";
                        break;

                    case RecorderStatus.Waiting:
                        statusLabel.Text = "Waiting for squelch";
                        break;

                    case RecorderStatus.HangTime:
                        statusLabel.Text = "Hang time (" + (rate > 0 ? (double)hang / rate : 0.0).ToString("0.0") + " s left)";
                        break;

                    default:
                        statusLabel.Text = "Waiting for audio";
                        break;
                }
            }

            var seconds = rate > 0 ? frames / rate : 0;
            durationLabel.Text = (seconds / 3600).ToString("00") + ":" + (seconds / 60 % 60).ToString("00") + ":" + (seconds % 60).ToString("00");
            sizeLabel.Text = (bytes / 1048576.0).ToString("0.00") + " MB";
            rateLabel.Text = rate > 0 ? rate.ToString() + " Hz" : "-";
            droppedLabel.Text = (rate > 0 ? (double)dropped / rate : 0.0).ToString("0.0") + " s";
            freeLabel.Text = available >= 0 ? (available / 1073741824.0).ToString("0.0") + " GB" : "-";

            var fileText = fileName != null ? Path.GetFileName(fileName) : "-";
            if (discarded)
            {
                fileText += " (discarded: too short)";
            }
            if (fileLabel.Text != fileText)
            {
                fileLabel.Text = fileText;
                toolTip.SetToolTip(fileLabel, fileName != null ? fileName : string.Empty);
            }

            if (!_processor.SquelchActive)
            {
                squelchLabel.Text = autoPauseCheckBox.Checked ? "Squelch off: no pause" : "Squelch off";
            }
            else
            {
                squelchLabel.Text = _control.IsSquelchOpen ? "Squelch open" : "Squelch closed";
            }
        }
    }
}
