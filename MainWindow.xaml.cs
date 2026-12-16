using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Xml.Serialization;

namespace VAmp3Editor
{
	public partial class MainWindow : Window, INotifyPropertyChanged
	{
		private string _deviceName = string.Empty;
		private List<VAmp3.Preset> _presetData = new List<VAmp3.Preset>();

		public ObservableCollection<PresetButton> PresetButtonList { get; } = new ObservableCollection<PresetButton>();
		public ObservableCollection<MIDIDevice> MIDIDevices { get; } = new ObservableCollection<MIDIDevice>();
		public MIDIDevice SelectedDevice { get; set; }

		public string DeviceName
		{
			get => _deviceName;
			set
			{
				_deviceName = value;
				SelectedDevice?.OutputDevice?.SendEvent(new Melanchall.DryWetMidi.Core.NormalSysExEvent(new VAmp3.SysExSetDeviceName() { DeviceName = _deviceName }.ToBytes()));
			}
		}

		public byte SelectedPresetIndex { get; set; } = 255;

		public List<string> AmpTypes { get; } = new List<string>()
				{
						"Tube Pre",
						"Classic Clean",
						"Clean V-Amp",
						"Black Twin",
						"American",
						"Deluxe Blues",
						"Brit Blues",
						"Custom Blues",
						"Numetal Gain",
						"Savage Beast",
						"Brit Hi Gain",
						"Ultrazonic",
						"Rock 59SL",
						"Hibrit 100",
						"Amber 120",
						"Brit Classic",
						"Small Combo",
						"Tweed Combo",
						"Calif Clean",
						"Custom Clean",
						"Fuzz Box",
						"V-Amp Drive",
						"V-Crunch",
						"Brit Classic 50 W",
						"Numetal HD",
						"Custom Hi Gain",
						"Modern Hi Gain",
						"Ultimate Plus",
						"Brit Class A",
						"Custom Class A",
						"Class A Norm",
						"Brit Class A 15 W",
				};


		public List<string> CabTypes { get; } = new List<string>()
				{
						"none",
						"1 x 8\" Vintage Tweed",
						"4 x 10\" Vintage Bass",
						"4 x 10\" V-AMP Custom",
						"1 x 12\" Mid Combo",
						"1 x 12\" Blackface",
						"1 x 12\" Brit '60",
						"1 x 12\" Deluxe '52",
						"2 x 12\" Twin Combo",
						"2 x 12\" US Class A",
						"2 x 12\" V-AMP Custom",
						"2 x 12\" Brit '67",
						"4 x 12\" Vintage 30",
						"4 x 12\" Standard '78",
						"4 x 12\" Off Axis",
						"4 x 12\" V-AMP Custom",
				};

		public List<string> FxPresets { get; } = new List<string>()
				{
						"Echo (R/L with filter)",
						"Delay",
						"Ping Pong (L/R/C)",
						"Phaser/Delay",
						"Flanger/Delay 1",
						"Flanger/Delay 2",
						"Chorus/Delay 1",
						"Chorus/Delay 2",
						"Chorus/Compressor",
						"Compressor",
						"Auto Wah",
						"Phaser",
						"Chorus",
						"Flanger",
						"Tremolo",
						"Rotary",
				};

		public List<string> PreFxTypes { get; } = Enum.GetNames(typeof(VAmp3.PreFxType)).ToList();
		public List<string> DelayTypes { get; } = Enum.GetNames(typeof(VAmp3.DelayType)).ToList();
		public List<string> PostFxTypes { get; } = Enum.GetNames(typeof(VAmp3.PostFxType)).ToList();
		public List<string> ReverbTypes { get; } = new List<string>()
				{
						"Tiny room",
						"Small room",
						"Medium room",
						"Large room",
						"Ultra room",
						"Small spring",
						"Medium spring",
						"Short ambience",
						"Long ambience",
				};

		public string PresetName { get; set; } = string.Empty;

		public byte AmpGain { get => field; set { field = value; SendCC(12, value); } } = 0;
		public byte AmpTreble { get => field; set { field = value; SendCC(13, value); } } = 0;
		public byte AmpMid { get => field; set { field = value; SendCC(14, value); } } = 0;
		public byte AmpBass { get => field; set { field = value; SendCC(15, value); } } = 0;
		public byte AmpVol { get => field; set { field = value; SendCC(16, value); } } = 0;
		public byte Presence { get => field; set { field = value; SendCC(17, value); } } = 0;
		public byte ReverbMix { get => field; set { field = value; SendCC(18, value); } } = 0;
		public byte AmpType { get => field; set { field = value; SendCC(19, value); } } = 0;
		public byte FxMixAssign { get => field; set { field = value; SendCC(20, value); } } = 0;
		public bool FxEnabled { get => field; set { field = value; SendCC(21, (byte)(value ? 127 : 0)); } } = false;
		public bool ReverbSendEnabled { get => field; set { field = value; SendCC(22, (byte)(value ? 127 : 0)); } } = false;
		public byte CabinetType { get => field; set { field = value; SendCC(23, value); } } = 0;
		public byte ReverbType { get => field; set { field = value; SendCC(24, value); } } = 0;
		public byte NoiseGateLevel { get => field; set { field = value; SendCC(25, value); } } = 0;
		public bool DriveEnabled { get => field; set { field = value; SendCC(26, (byte)(value ? 127 : 0)); } } = false;
		public bool WahEnabled { get => field; set { field = value; SendCC(27, (byte)(value ? 127 : 0)); } } = false;
		public byte PreFxType
		{
			get => field; set
			{
				field = value;
				SendCC(44, value);
				OnPropertyChanged(nameof(PreFxParamName1));
				OnPropertyChanged(nameof(PreFxParamName2));
				OnPropertyChanged(nameof(PreFxParamName3));
				OnPropertyChanged(nameof(PreFxParamName4));
			}
		} = 0;
		public byte PreFxParam1 { get => field; set { field = value; SendCC(45, value); } } = 0;
		public byte PreFxParam2 { get => field; set { field = value; SendCC(46, value); } } = 0;
		public byte PreFxParam3 { get => field; set { field = value; SendCC(47, value); } } = 0;
		public byte PreFxParam4 { get => field; set { field = value; SendCC(48, value); } } = 0;
		public byte DelayType { get => field; set { field = value; SendCC(49, value); } } = 0;
		public ushort DelayTime { get => field; set { field = value; SendCC(50, (byte)(value / 128)); SendCC(51, (byte)(value & 127)); } } = 0;
		public byte DelaySpread { get => field; set { field = value; SendCC(52, value); } } = 0;
		public byte DelayFeedback { get => field; set { field = value; SendCC(53, value); } } = 0;
		public byte DelayMix { get => field; set { field = value; SendCC(54, value); } } = 0;
		public byte PostFxType
		{
			get => field; set
			{
				field = value;
				SendCC(55, value);
				OnPropertyChanged(nameof(PostFxParamName1));
				OnPropertyChanged(nameof(PostFxParamName2));
				OnPropertyChanged(nameof(PostFxParamName3));
			}
		} = 0;
		public byte PostFxParam1 { get => field; set { field = value; SendCC(56, value); } } = 0;
		public byte PostFxParam2 { get => field; set { field = value; SendCC(57, value); } } = 0;
		public byte PostFxParam3 { get => field; set { field = value; SendCC(58, value); } } = 0;
		public byte PostFxMix { get => field; set { field = value; SendCC(59, value); } } = 0;

		public string PreFxParamName1
		{
			get
			{
				switch ((VAmp3.PreFxType)PreFxType)
				{
					case VAmp3.PreFxType.Compressor: return "Ratio";
					case VAmp3.PreFxType.AutoWah: return "Speed";
					default: return string.Empty;
				}
			}
		}

		public bool PreFxParam1Enabled => !string.IsNullOrEmpty(PreFxParamName1);

		public string PreFxParamName2
		{
			get
			{
				switch ((VAmp3.PreFxType)PreFxType)
				{
					case VAmp3.PreFxType.Compressor: return "Attack";
					case VAmp3.PreFxType.AutoWah: return "Depth";
					default: return string.Empty;
				}
			}
		}

		public bool PreFxParam2Enabled => !string.IsNullOrEmpty(PreFxParamName2);

		public string PreFxParamName3
		{
			get
			{
				switch ((VAmp3.PreFxType)PreFxType)
				{
					case VAmp3.PreFxType.AutoWah: return "Offset";
					default: return string.Empty;
				}
			}
		}

		public bool PreFxParam3Enabled => !string.IsNullOrEmpty(PreFxParamName3);

		public string PreFxParamName4
		{
			get
			{
				switch ((VAmp3.PreFxType)PreFxType)
				{
					case VAmp3.PreFxType.AutoWah: return "Freq Limit";
					default: return string.Empty;
				}
			}
		}

		public bool PreFxParam4Enabled => !string.IsNullOrEmpty(PreFxParamName4);


		public string PostFxParamName1 => "Speed";

		public bool PostFxParam1Enabled => !string.IsNullOrEmpty(PostFxParamName1);


		public string PostFxParamName2
		{
			get
			{
				switch ((VAmp3.PostFxType)PreFxType)
				{
					case VAmp3.PostFxType.Tremolo: return string.Empty;
					default: return "Depth";
				}
			}
		}

		public bool PostFxParam2Enabled => !string.IsNullOrEmpty(PostFxParamName2);


		public string PostFxParamName3
		{
			get
			{
				switch ((VAmp3.PostFxType)PreFxType)
				{
					case VAmp3.PostFxType.Phaser:
					case VAmp3.PostFxType.FlangerMono:
					case VAmp3.PostFxType.FlangerStereo: return "Feedback";
					default: return string.Empty;
				}
			}
		}

		public bool PostFxParam3Enabled => !string.IsNullOrEmpty(PostFxParamName3);


		public MainWindow()
		{
			InitializeComponent();
			LayoutRoot.DataContext = this;

			foreach (var input in Melanchall.DryWetMidi.Multimedia.InputDevice.GetAll())
			{
				var output = Melanchall.DryWetMidi.Multimedia.OutputDevice.GetByName(input.Name);
				if (output == null)
				{
					continue;
				}

				MIDIDevices.Add(new MIDIDevice()
				{
					InputDevice = input,
					OutputDevice = output,
					Text = input.Name
				});

				input.EventReceived += OnEventReceived;
				input.StartEventsListening();
				output.SendEvent(new Melanchall.DryWetMidi.Core.NormalSysExEvent(new VAmp3.SysExIdentifyDevice().ToBytes()));
			}
		}

		private void OnEventReceived(object sender, Melanchall.DryWetMidi.Multimedia.MidiEventReceivedEventArgs e)
		{
			Dispatcher.Invoke(() =>
			{
				HandleEvent(sender as Melanchall.DryWetMidi.Multimedia.InputDevice, e.Event);
			});
		}

		private void HandleEvent(Melanchall.DryWetMidi.Multimedia.InputDevice inputDevice, Melanchall.DryWetMidi.Core.MidiEvent e)
		{
			var device = MIDIDevices.First(s => s?.InputDevice == inputDevice);

			var pc = e as Melanchall.DryWetMidi.Core.ProgramChangeEvent;
			if (pc != null)
			{
				SelectPreset(pc.ProgramNumber);
			}

			var cc = e as Melanchall.DryWetMidi.Core.ControlChangeEvent;
			if (cc != null)
			{
				switch (cc.ControlNumber)
				{
					case 12: AmpGain = cc.ControlValue; OnPropertyChanged(nameof(AmpGain)); break;
					case 13: AmpTreble = cc.ControlValue; OnPropertyChanged(nameof(AmpTreble)); break;
					case 14: AmpMid = cc.ControlValue; OnPropertyChanged(nameof(AmpMid)); break;
					case 15: AmpBass = cc.ControlValue; OnPropertyChanged(nameof(AmpBass)); break;
					case 16: AmpVol = cc.ControlValue; OnPropertyChanged(nameof(AmpVol)); break;
					case 17: Presence = cc.ControlValue; OnPropertyChanged(nameof(Presence)); break;
					case 18: ReverbMix = cc.ControlValue; OnPropertyChanged(nameof(ReverbMix)); break;
					case 19: AmpType = cc.ControlValue; OnPropertyChanged(nameof(AmpType)); break;
					case 20: FxMixAssign = cc.ControlValue; OnPropertyChanged(nameof(FxMixAssign)); break;
					case 21: FxEnabled = cc.ControlValue != 0; OnPropertyChanged(nameof(FxEnabled)); break;
					case 22: ReverbSendEnabled = cc.ControlValue != 0; OnPropertyChanged(nameof(ReverbSendEnabled)); break;
					case 23: CabinetType = cc.ControlValue; OnPropertyChanged(nameof(CabinetType)); break;
					case 24: ReverbType = cc.ControlValue; OnPropertyChanged(nameof(ReverbType)); break;
					case 25: NoiseGateLevel = cc.ControlValue; OnPropertyChanged(nameof(NoiseGateLevel)); break;
					case 26: DriveEnabled = cc.ControlValue != 0; OnPropertyChanged(nameof(DriveEnabled)); break;
					case 27: WahEnabled = cc.ControlValue != 0; OnPropertyChanged(nameof(WahEnabled)); break;

					case 44:
						PreFxType = cc.ControlValue;
						OnPropertyChanged(nameof(PreFxType));
						OnPropertyChanged(nameof(PreFxParamName1));
						OnPropertyChanged(nameof(PreFxParamName2));
						OnPropertyChanged(nameof(PreFxParamName3));
						OnPropertyChanged(nameof(PreFxParamName4));
						break;
					case 45: PreFxParam1 = cc.ControlValue; OnPropertyChanged(nameof(PreFxParam1)); break;
					case 46: PreFxParam2 = cc.ControlValue; OnPropertyChanged(nameof(PreFxParam2)); break;
					case 47: PreFxParam3 = cc.ControlValue; OnPropertyChanged(nameof(PreFxParam3)); break;
					case 48: PreFxParam4 = cc.ControlValue; OnPropertyChanged(nameof(PreFxParam4)); break;
					case 49: DelayType = cc.ControlValue; OnPropertyChanged(nameof(DelayType)); break;
					case 50: DelayTime = (ushort)((DelayTime & 0xFF80) + cc.ControlValue); OnPropertyChanged(nameof(DelayTime)); break;
					case 51: DelayTime = (ushort)((DelayTime & 0x007F) + cc.ControlValue * 128); OnPropertyChanged(nameof(DelayTime)); break;
					case 52: DelaySpread = cc.ControlValue; OnPropertyChanged(nameof(DelaySpread)); break;
					case 53: DelayFeedback = cc.ControlValue; OnPropertyChanged(nameof(DelayFeedback)); break;
					case 54: DelayMix = cc.ControlValue; OnPropertyChanged(nameof(DelayMix)); break;
					case 55:
						PostFxType = cc.ControlValue;
						OnPropertyChanged(nameof(PostFxType));
						OnPropertyChanged(nameof(PostFxParamName1));
						OnPropertyChanged(nameof(PostFxParamName2));
						OnPropertyChanged(nameof(PostFxParamName3));
						break;
					case 56: PostFxParam1 = cc.ControlValue; OnPropertyChanged(nameof(PostFxParam1)); break;
					case 57: PostFxParam2 = cc.ControlValue; OnPropertyChanged(nameof(PostFxParam2)); break;
					case 58: PostFxParam3 = cc.ControlValue; OnPropertyChanged(nameof(PostFxParam3)); break;
					case 59: PostFxMix = cc.ControlValue; OnPropertyChanged(nameof(PostFxMix)); break;
				}
			}

			var sysex = e as Melanchall.DryWetMidi.Core.NormalSysExEvent;
			if (sysex != null)
			{
				var sysexCmd = VAmp3.SysEx.CreateCommandFromDataBytes(sysex.Data);

				var identifyDevice = sysexCmd as VAmp3.SysExIdentifyDeviceResponse;
				if (identifyDevice != null)
				{
					device.Text = $"{inputDevice.Name} ({identifyDevice.ProductID})";
					device.OnPropertyChanged("Text");

					if (SelectedDevice == null)
					{
						SelectedDevice = device;
						OnPropertyChanged(nameof(SelectedDevice));
					}

					device.OutputDevice?.SendEvent(new Melanchall.DryWetMidi.Core.NormalSysExEvent(new VAmp3.SysExRequestDeviceName().ToBytes()));
					device.OutputDevice?.SendEvent(new Melanchall.DryWetMidi.Core.NormalSysExEvent(new VAmp3.SysExRequestAllPresets().ToBytes()));
				}

				var deviceName = sysexCmd as VAmp3.SysExSetDeviceName;
				if (deviceName != null)
				{
					_deviceName = deviceName.DeviceName;
					OnPropertyChanged(nameof(DeviceName));
				}

				var allPresets = sysexCmd as VAmp3.SysExWriteAllPresets;
				if (allPresets != null)
				{
					_presetData.Clear();
					for (int i = 0; i < allPresets.Presets.Count; i++)
					{
						PresetButtonList.Add(new PresetButton()
						{
							PresetName = allPresets.Presets[i].PresetName,
							Index = (byte)i,
							Bank = (byte)(i / 5),
							Patch = (byte)(i % 5)
						});
						_presetData.Add(allPresets.Presets[i]);
					}
					OnPropertyChanged(nameof(PresetButtonList));
				}
			}
		}

		private void SendCC(byte program, byte value)
		{
			SelectedDevice?.OutputDevice?.SendEvent(new Melanchall.DryWetMidi.Core.ControlChangeEvent(
				new Melanchall.DryWetMidi.Common.SevenBitNumber(program),
				new Melanchall.DryWetMidi.Common.SevenBitNumber(value)
			));
		}

		private void SelectPreset(byte index)
		{
			SelectedPresetIndex = index;
			var presetData = _presetData[SelectedPresetIndex];

			PresetName = presetData.PresetName;

			AmpGain = presetData.AmpGain;
			AmpTreble = presetData.AmpTreble;
			AmpMid = presetData.AmpMid;
			AmpBass = presetData.AmpBass;
			AmpVol = presetData.AmpVol;
			Presence = presetData.Presence;
			ReverbMix = presetData.ReverbMix;
			AmpType = presetData.AmpType;
			FxMixAssign = presetData.FxMixAssign;
			FxEnabled = presetData.FxEnabled;
			ReverbSendEnabled = presetData.ReverbSendEnabled;
			CabinetType = presetData.CabinetType;
			ReverbType = presetData.ReverbType;
			NoiseGateLevel = presetData.NoiseGateLevel;
			DriveEnabled = presetData.DriveEnabled;
			WahEnabled = presetData.WahEnabled;
			PreFxType = (byte)presetData.PreFxType;
			PreFxParam1 = presetData.PreFxParam1;
			PreFxParam2 = presetData.PreFxParam2;
			PreFxParam3 = presetData.PreFxParam3;
			PreFxParam4 = presetData.PreFxParam4;
			DelayType = (byte)presetData.DelayType;
			DelayTime = (ushort)(presetData.DelayTimeHi * 128 + presetData.DelayTimeLo);
			DelaySpread = presetData.DelaySpread;
			DelayFeedback = presetData.DelayFeedback;
			DelayMix = presetData.DelayMix;
			PostFxType = (byte)presetData.PostFxType;
			PostFxParam1 = presetData.PostFxParam1;
			PostFxParam2 = presetData.PostFxParam2;
			PostFxParam3 = presetData.PostFxParam3;
			PostFxMix = presetData.PostFxMix;

			OnPropertyChanged(nameof(PresetName));

			OnPropertyChanged(nameof(AmpGain));
			OnPropertyChanged(nameof(AmpTreble));
			OnPropertyChanged(nameof(AmpMid));
			OnPropertyChanged(nameof(AmpBass));
			OnPropertyChanged(nameof(AmpVol));
			OnPropertyChanged(nameof(Presence));
			OnPropertyChanged(nameof(ReverbMix));
			OnPropertyChanged(nameof(AmpType));
			OnPropertyChanged(nameof(FxMixAssign));
			OnPropertyChanged(nameof(FxEnabled));
			OnPropertyChanged(nameof(ReverbSendEnabled));
			OnPropertyChanged(nameof(CabinetType));
			OnPropertyChanged(nameof(ReverbType));
			OnPropertyChanged(nameof(NoiseGateLevel));
			OnPropertyChanged(nameof(DriveEnabled));
			OnPropertyChanged(nameof(WahEnabled));
			OnPropertyChanged(nameof(PreFxType));
			OnPropertyChanged(nameof(PreFxParam1));
			OnPropertyChanged(nameof(PreFxParam2));
			OnPropertyChanged(nameof(PreFxParam3));
			OnPropertyChanged(nameof(PreFxParam4));
			OnPropertyChanged(nameof(DelayType));
			OnPropertyChanged(nameof(DelayTime));
			OnPropertyChanged(nameof(DelaySpread));
			OnPropertyChanged(nameof(DelayFeedback));
			OnPropertyChanged(nameof(DelayMix));
			OnPropertyChanged(nameof(PostFxType));
			OnPropertyChanged(nameof(PostFxParam1));
			OnPropertyChanged(nameof(PostFxParam2));
			OnPropertyChanged(nameof(PostFxParam3));
			OnPropertyChanged(nameof(PostFxMix));

			OnPropertyChanged(nameof(PreFxParamName1));
			OnPropertyChanged(nameof(PreFxParamName2));
			OnPropertyChanged(nameof(PreFxParamName3));
			OnPropertyChanged(nameof(PreFxParamName4));
			OnPropertyChanged(nameof(PostFxParamName1));
			OnPropertyChanged(nameof(PostFxParamName2));
			OnPropertyChanged(nameof(PostFxParamName3));

			SelectedDevice?.OutputDevice?.SendEvent(new Melanchall.DryWetMidi.Core.ProgramChangeEvent(new Melanchall.DryWetMidi.Common.SevenBitNumber(SelectedPresetIndex)));
		}

		private VAmp3.Preset CreatePreset()
		{
			return new VAmp3.Preset()
			{
				PresetName = PresetName,

				AmpGain = AmpGain,
				AmpTreble = AmpTreble,
				AmpMid = AmpMid,
				AmpBass = AmpBass,
				AmpVol = AmpVol,
				Presence = Presence,
				ReverbMix = ReverbMix,
				AmpType = AmpType,
				FxMixAssign = FxMixAssign,
				FxEnabled = FxEnabled,
				ReverbSendEnabled = ReverbSendEnabled,
				CabinetType = CabinetType,
				ReverbType = ReverbType,
				NoiseGateLevel = NoiseGateLevel,
				DriveEnabled = DriveEnabled,
				WahEnabled = WahEnabled,
				PreFxType = (VAmp3.PreFxType)PreFxType,
				PreFxParam1 = PreFxParam1,
				PreFxParam2 = PreFxParam2,
				PreFxParam3 = PreFxParam3,
				PreFxParam4 = PreFxParam4,
				DelayType = (VAmp3.DelayType)DelayType,
				DelayTimeLo = (byte)(DelayTime & 0x7F),
				DelayTimeHi = (byte)(DelayTime / 128),
				DelaySpread = DelaySpread,
				DelayFeedback = DelayFeedback,
				DelayMix = DelayMix,
				PostFxType = (VAmp3.PostFxType)PostFxType,
				PostFxParam1 = PostFxParam1,
				PostFxParam2 = PostFxParam2,
				PostFxParam3 = PostFxParam3,
				PostFxMix = PostFxMix,
			};
		}

		private void SavePreset(int index, VAmp3.Preset preset)
		{
			PresetButtonList[index].PresetName = preset.PresetName;
			PresetButtonList[index].OnPropertyChanged("PresetName");

			SelectedDevice?.OutputDevice?.SendEvent(new Melanchall.DryWetMidi.Core.NormalSysExEvent(new VAmp3.SysExWriteSinglePreset()
			{
				PresetID = (byte)index,
				Preset = preset
			}.ToBytes()));
		}

		private void SaveSelectedPreset()
		{
			_presetData[SelectedPresetIndex] = CreatePreset();
			SavePreset(SelectedPresetIndex, _presetData[SelectedPresetIndex]);
		}

		private void PresetButton_Click(object sender, RoutedEventArgs e)
		{
			var button = e.OriginalSource as FrameworkElement;
			var preset = button?.DataContext as PresetButton;
			if (preset == null)
			{
				return;
			}
			SelectPreset(preset.Index);
		}

		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{
			SaveSelectedPreset();
		}

		private void SaveAllButton_Click(object sender, RoutedEventArgs e)
		{
			SelectedDevice?.OutputDevice?.SendEvent(new Melanchall.DryWetMidi.Core.NormalSysExEvent(new VAmp3.SysExWriteAllPresets()
			{
				Presets = _presetData
			}.ToBytes()));
		}

		private void CopyPreset_Click(object sender, RoutedEventArgs e)
		{
			var button = e.OriginalSource as FrameworkElement;
			var preset = button?.DataContext as PresetButton;
			if (preset == null)
			{
				return;
			}

			XmlSerializer serializer = new XmlSerializer(typeof(VAmp3.Preset));
			using (StringWriter writer = new StringWriter())
			{
				serializer.Serialize(writer, _presetData[preset.Index]);
				Clipboard.SetText(writer.ToString());
			}
		}

		private void PastePresetWithName_Click(object sender, RoutedEventArgs e)
		{
			var button = e.OriginalSource as FrameworkElement;
			var preset = button?.DataContext as PresetButton;
			if (preset == null)
			{
				return;
			}

			var text = Clipboard.GetText();
			XmlSerializer serializer = new XmlSerializer(typeof(VAmp3.Preset));
			using (StringReader reader = new StringReader(text))
			{
				_presetData[preset.Index] = serializer?.Deserialize(reader) as VAmp3.Preset;
				SavePreset(preset.Index, _presetData[preset.Index]);
			}
		}

		private void PastePresetDataOnly_Click(object sender, RoutedEventArgs e)
		{
			var button = e.OriginalSource as FrameworkElement;
			var preset = button?.DataContext as PresetButton;
			if (preset == null)
			{
				return;
			}

			var text = Clipboard.GetText();
			XmlSerializer serializer = new XmlSerializer(typeof(VAmp3.Preset));
			using (StringReader reader = new StringReader(text))
			{
				var presetData = serializer?.Deserialize(reader) as VAmp3.Preset;
				var oldName = _presetData[preset.Index].PresetName;
				_presetData[preset.Index] = presetData;
				_presetData[preset.Index].PresetName = oldName;
				SavePreset(preset.Index, _presetData[preset.Index]);
			}
		}

		private void LoadPresetsFromDisk_Click(object sender, RoutedEventArgs e)
		{
			var dlg = new Microsoft.Win32.OpenFileDialog
			{
				FileName = "presets.vamp3xml",
				DefaultExt = ".vamp3xml",
				Filter = "V-AMP 3 preset bank (.vamp3xml)|*.vamp3xml"
			};
			if (dlg.ShowDialog() == true)
			{
				var str = File.ReadAllText(dlg.FileName);
				XmlSerializer serializer = new XmlSerializer(typeof(List<VAmp3.Preset>));
				using (StringReader reader = new StringReader(str))
				{
					_presetData = serializer?.Deserialize(reader) as List<VAmp3.Preset>;
				}
			}
		}

		private void SavePresetsToDisk_Click(object sender, RoutedEventArgs e)
		{
			var dlg = new Microsoft.Win32.SaveFileDialog
			{
				FileName = "presets.vamp3xml",
				DefaultExt = ".vamp3xml",
				Filter = "V-AMP 3 preset bank (.vamp3xml)|*.vamp3xml"
			};
			if (dlg.ShowDialog() == true)
			{
				XmlSerializer serializer = new XmlSerializer(typeof(List<VAmp3.Preset>));
				using (StringWriter writer = new StringWriter())
				{
					serializer.Serialize(writer, _presetData);
					File.WriteAllText(dlg.FileName, writer.ToString());
				}
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;
		protected virtual void OnPropertyChanged(string propertyName)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		public class PresetButton : INotifyPropertyChanged
		{
			public string PresetName { get; set; } = string.Empty;
			public byte Index { get; set; } = 0;
			public byte Bank { get; set; } = 0;
			public byte Patch { get; set; } = 0;

			public event PropertyChangedEventHandler? PropertyChanged;
			public virtual void OnPropertyChanged(string propertyName)
			{
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		public class MIDIDevice : INotifyPropertyChanged
		{
			public Melanchall.DryWetMidi.Multimedia.InputDevice InputDevice { get; set; }
			public Melanchall.DryWetMidi.Multimedia.OutputDevice OutputDevice { get; set; }
			public string Text { get; set; } = string.Empty;

			public event PropertyChangedEventHandler? PropertyChanged;
			public virtual void OnPropertyChanged(string propertyName)
			{
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			}
		}
	}
}