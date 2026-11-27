using SDRSharp.Common;
using SDRSharp.Radio;
using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;

namespace SDRSharp.AudioRecorderPlus
{
    public class AudioRecorderPlusPlugin : ISharpPlugin, ICanLazyLoadGui, ISupportStatus, IExtendedNameProvider
    {
        private ISharpControl _control;
        private AudioRecorderPlusProcessor _processor;
        private ProcessorPanel _configGui;

        public UserControl Gui
        {
            get
            {
                LoadGui();
                return _configGui;
            }
        }

        public bool IsActive => _processor.Enabled;

        public string DisplayName => "Audio Recorder+";

        public string Category => SharpConstants.CategoryNameAudio;

        public string MenuItemName => "Audio Recorder+";

        public void Initialize(ISharpControl control)
        {
            _control = control;

            _processor = new AudioRecorderPlusProcessor(_control);
            var builtInFolder = Path.GetFullPath(Utils.GetStringSetting("plugin.audio.recorder.targetFolder", Environment.CurrentDirectory));
            _processor.Folder = Utils.GetStringSetting("plugin.audiorecorderplus.folder", Path.Combine(builtInFolder, "Audio"));
            _processor.BitsPerSample = Utils.GetIntSetting("plugin.audiorecorderplus.bitsPerSample", 16);
            _processor.Channels = Utils.GetIntSetting("plugin.audiorecorderplus.channels", 2);
            _processor.AutoPause = Utils.GetBooleanSetting("plugin.audiorecorderplus.autoPause");
            _processor.HangTime = Utils.GetDoubleSetting("plugin.audiorecorderplus.hangTime", 3.0);
            _processor.NewFilePerTransmission = Utils.GetBooleanSetting("plugin.audiorecorderplus.newFilePerTransmission");
            _processor.NewFileOnFrequencyChange = Utils.GetBooleanSetting("plugin.audiorecorderplus.newFileOnFrequencyChange");
            _processor.MinimumLength = Utils.GetDoubleSetting("plugin.audiorecorderplus.minimumLength", 0);
            _processor.Enabled = Utils.GetBooleanSetting("plugin.audiorecorderplus.enabled", true);
            _processor.ReadHostState();

            _control.RegisterStreamHook(_processor, ProcessorType.MonitorAF);
            _control.PropertyChanged += control_PropertyChanged;
        }

        public void Close()
        {
            Utils.SaveSetting("plugin.audiorecorderplus.enabled", _processor.Enabled);
            Utils.SaveSetting("plugin.audiorecorderplus.folder", _processor.Folder);
            Utils.SaveSetting("plugin.audiorecorderplus.bitsPerSample", _processor.BitsPerSample);
            Utils.SaveSetting("plugin.audiorecorderplus.channels", _processor.Channels);
            Utils.SaveSetting("plugin.audiorecorderplus.autoPause", _processor.AutoPause);
            Utils.SaveSetting("plugin.audiorecorderplus.hangTime", _processor.HangTime);
            Utils.SaveSetting("plugin.audiorecorderplus.newFilePerTransmission", _processor.NewFilePerTransmission);
            Utils.SaveSetting("plugin.audiorecorderplus.newFileOnFrequencyChange", _processor.NewFileOnFrequencyChange);
            Utils.SaveSetting("plugin.audiorecorderplus.minimumLength", _processor.MinimumLength);
            _processor.Enabled = false;
            if (_configGui != null)
            {
                _configGui.StopTimer();
            }
            _processor.Dispose();
        }

        public void LoadGui()
        {
            if (_configGui == null)
            {
                _configGui = new ProcessorPanel(_processor, _control);
            }
        }

        private void control_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Frequency":
                    _processor.Frequency = _control.Frequency;
                    break;

                case "DetectorType":
                case "SquelchEnabled":
                case "StartRadio":
                    _processor.ReadHostState();
                    break;

                case "StopRadio":
                    _processor.StopRecording();
                    break;
            }
        }
    }
}
