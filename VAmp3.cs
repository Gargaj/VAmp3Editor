namespace VAmp3
{
	public enum DelayType
	{
		Simple = 0,
		Filtered = 1,
		PingPong = 2,
	}

	public enum PreFxType
	{
		None = 0,
		Compressor = 1,
		AutoWah = 2,
	}

	public enum PostFxType
	{
		Rotary = 0,
		Phaser = 1,
		Tremolo = 2,
		ChorusMono = 3,
		ChorusStereo = 4,
		FlangerMono = 5,
		FlangerStereo = 6,
	}

	public class Preset
	{
		public static readonly byte Size = 0x30;

		public byte AmpGain;
		public byte AmpTreble;
		public byte AmpMid;
		public byte AmpBass;
		public byte AmpVol;
		public byte Presence;
		public byte ReverbMix;
		public byte AmpType;
		public byte FxMixAssign;
		public bool FxEnabled;
		public bool ReverbSendEnabled;
		public byte CabinetType;
		public byte ReverbType;
		public byte NoiseGateLevel;
		public bool DriveEnabled;
		public bool WahEnabled;
		public PreFxType PreFxType;
		public byte PreFxParam1;
		public byte PreFxParam2;
		public byte PreFxParam3;
		public byte PreFxParam4;
		public DelayType DelayType;
		public byte DelayTimeHi;
		public byte DelayTimeLo;
		public byte DelaySpread;
		public byte DelayFeedback;
		public byte DelayMix;
		public PostFxType PostFxType;
		public byte PostFxParam1;
		public byte PostFxParam2;
		public byte PostFxParam3;
		public byte PostFxMix;
		public string PresetName = string.Empty;

		public byte[] ToBytes()
		{
			List<byte> data = new List<byte>(32);
			data[0] = AmpGain;
			data[1] = AmpTreble;
			data[2] = AmpMid;
			data[3] = AmpBass;
			data[4] = AmpVol;
			data[5] = Presence;
			data[6] = ReverbMix;
			data[7] = AmpType;
			data[8] = FxMixAssign;
			data[9] = (byte)(FxEnabled ? 1 : 0);
			data[10] = (byte)(ReverbSendEnabled ? 1 : 0);
			data[11] = CabinetType;
			data[12] = ReverbType;
			data[13] = NoiseGateLevel;
			data[14] = (byte)(DriveEnabled ? 1 : 0);
			data[15] = (byte)(WahEnabled ? 1 : 0);
			data[16] = (byte)PreFxType;
			data[17] = PreFxParam1;
			data[18] = PreFxParam2;
			data[19] = PreFxParam3;
			data[20] = PreFxParam4;
			data[21] = (byte)DelayType;
			data[22] = DelayTimeHi;
			data[23] = DelayTimeLo;
			data[24] = DelaySpread;
			data[25] = DelayFeedback;
			data[26] = DelayMix;
			data[27] = (byte)PostFxType;
			data[28] = PostFxParam1;
			data[29] = PostFxParam2;
			data[30] = PostFxParam3;
			data[31] = PostFxMix;

			var presetName = PresetName;
			if (presetName.Length > 16)
			{
				presetName = presetName.Substring(0, 16);
			}
			else if (presetName.Length < 16)
			{
				presetName = presetName.PadRight(16, ' ');
			}
			data.AddRange(System.Text.Encoding.Default.GetBytes(presetName));
			return data.ToArray();
		}
		public void FromBytes(ArraySegment<byte> data)
		{
			AmpGain = data[0];
			AmpTreble = data[1];
			AmpMid = data[2];
			AmpBass = data[3];
			AmpVol = data[4];
			Presence = data[5];
			ReverbMix = data[6];
			AmpType = data[7];
			FxMixAssign = data[8];
			FxEnabled = data[9] != 0;
			ReverbSendEnabled = data[10] != 0;
			CabinetType = data[11];
			ReverbType = data[12];
			NoiseGateLevel = data[13];
			DriveEnabled = data[14] != 0;
			WahEnabled = data[15] != 0;
			PreFxType = (PreFxType)data[16];
			PreFxParam1 = data[17];
			PreFxParam2 = data[18];
			PreFxParam3 = data[19];
			PreFxParam4 = data[20];
			DelayType = (DelayType)data[21];
			DelayTimeHi = data[22];
			DelayTimeLo = data[23];
			DelaySpread = data[24];
			DelayFeedback = data[25];
			DelayMix = data[26];
			PostFxType = (PostFxType)data[27];
			PostFxParam1 = data[28];
			PostFxParam2 = data[29];
			PostFxParam3 = data[30];
			PostFxMix = data[31];
			PresetName = System.Text.Encoding.Default.GetString(data.Slice(32, 16));
		}

		public override string? ToString()
		{
			return $"AmpGain={AmpGain},AmpTreble={AmpTreble},AmpMid={AmpMid},AmpBass={AmpBass},Name=\"{PresetName}\"";
		}
	}

	public enum SysExCommand : byte
	{
		IdentifyDevice = 0x01,
		IdentifyDeviceResponse = 0x02,
		WriteSinglePreset = 0x20,
		WriteAllPresets = 0x21,
		SetMIDIChannel = 0x22,
		SetDeviceName = 0x25,
		RequestSinglePreset = 0x60,
		RequestAllPresets = 0x61,
		RequestDeviceName = 0x65,
	}

	public abstract class SysEx
	{
		static readonly byte[] BehringerID = [0x00, 0x20, 0x32];
		static readonly byte DeviceID = 0;
		static readonly byte ModelID = 0x1C;
		static readonly byte Terminator = 0xF7;

		public abstract SysExCommand Command { get; }

		public byte[] ToBytes()
		{
			List<byte> data = [.. BehringerID, DeviceID, ModelID, (byte)Command, .. GetCommandData(), Terminator];
			return data.ToArray();
		}
		public bool FromBytes(byte[] data)
		{
			if (data[0] != BehringerID[0]
					|| data[1] != BehringerID[1]
					|| data[2] != BehringerID[2])
			{
				return false;
			}

			byte deviceID = data[3];
			byte modelID = data[4];
			if (modelID != ModelID)
			{
				// Might not be a problem
			}

			if (data[data.Length - 1] != Terminator)
			{
				// Might not be a problem
			}

			if (!ParseCommandData(new ArraySegment<byte>(data, 6, data.Length - 7)))
			{
				return false;
			}

			return true;
		}

		public static SysEx CreateCommand(SysExCommand command)
		{
			switch (command)
			{
				case SysExCommand.IdentifyDevice:
					return new SysExIdentifyDevice();
				case SysExCommand.IdentifyDeviceResponse:
					return new SysExIdentifyDeviceResponse();
				case SysExCommand.WriteSinglePreset:
					return new SysExWriteSinglePreset();
				case SysExCommand.WriteAllPresets:
					return new SysExWriteAllPresets();
				case SysExCommand.SetMIDIChannel:
					return new SysExSetMIDIChannel();
				case SysExCommand.SetDeviceName:
					return new SysExSetDeviceName();
				case SysExCommand.RequestSinglePreset:
					return new SysExRequestSinglePreset();
				case SysExCommand.RequestAllPresets:
					return new SysExRequestAllPresets();
				case SysExCommand.RequestDeviceName:
					return new SysExRequestDeviceName();
			}
			return null;
		}

		public static SysEx CreateCommandFromDataBytes(byte[] data)
		{
			SysEx sysexCmd = CreateCommand((SysExCommand)data[5]);
			sysexCmd?.FromBytes(data);
			return sysexCmd;
		}

		protected virtual byte[] GetCommandData() { return Array.Empty<byte>(); }
		protected virtual bool ParseCommandData(ArraySegment<byte> data) { return true; }
	}

	public class SysExIdentifyDevice : SysEx
	{
		public override SysExCommand Command { get; } = SysExCommand.IdentifyDevice;
	}

	public class SysExIdentifyDeviceResponse : SysEx
	{
		public string ProductID { get; private set; } = string.Empty;

		public override SysExCommand Command { get; } = SysExCommand.IdentifyDeviceResponse;

		protected override bool ParseCommandData(ArraySegment<byte> data)
		{
			ProductID = System.Text.Encoding.Default.GetString(data);
			return true;
		}

		public override string? ToString()
		{
			return $"ProductID=\"{ProductID}\"";
		}
	}

	public class SysExWriteSinglePreset : SysEx
	{
		public byte PresetID { get; set; } = 0;
		public Preset Preset { get; set; } = null;
		public override SysExCommand Command { get; } = SysExCommand.WriteSinglePreset;
		protected override byte[] GetCommandData() { return [PresetID, 0x00, .. Preset.ToBytes()]; }
		protected override bool ParseCommandData(ArraySegment<byte> data)
		{
			PresetID = data[0];
			byte len = data[1];

			Preset = new Preset();
			Preset.FromBytes(data.Slice(2, Preset.Size));

			return data.Count - 2 == len;
		}

		public override string? ToString()
		{
			return $"PresetID=\"{PresetID}\"; PresetInfo=({Preset.ToString()})";
		}
	}

	public class SysExWriteAllPresets : SysEx
	{
		public List<Preset> Presets { get; set; } = new List<Preset>();
		public override SysExCommand Command { get; } = SysExCommand.WriteAllPresets;
		protected override byte[] GetCommandData()
		{
			List<byte> data = [(byte)Presets.Count, Preset.Size, /*TODO*/];
			foreach (var preset in Presets)
			{
				data.AddRange(preset.ToBytes());
			}
			return data.ToArray();
		}
		protected override bool ParseCommandData(ArraySegment<byte> data)
		{
			var presetCount = data[0];
			var presetStride = data[1];
			if (presetStride != Preset.Size)
			{
				return false;
			}
			for (int i = 0; i < presetCount; i++)
			{
				var preset = new Preset();
				preset.FromBytes(data.Slice(2 + i * Preset.Size, Preset.Size));
				Presets.Add(preset);
			}
			return data.Count - 2 == presetCount * presetStride;
		}

		public override string? ToString()
		{
			return $"Presets=\"{string.Join(",", Presets.Select(s => $"({s.ToString()})"))}\"";
		}
	}

	public class SysExRequestSinglePreset : SysEx
	{
		public byte PresetID { get; set; }
		public override SysExCommand Command { get; } = SysExCommand.RequestSinglePreset;
		protected override byte[] GetCommandData() { return [PresetID]; }

		public override string? ToString()
		{
			return $"PresetID=\"{PresetID}\"";
		}
	}

	public class SysExRequestAllPresets : SysEx
	{
		public override SysExCommand Command { get; } = SysExCommand.RequestAllPresets;
	}

	public class SysExSetMIDIChannel : SysEx
	{
		public byte ChannelID { get; set; }
		public override SysExCommand Command { get; } = SysExCommand.SetMIDIChannel;
		protected override byte[] GetCommandData() { return [ChannelID]; }

		public override string? ToString()
		{
			return $"ChannelID=\"{ChannelID}\"";
		}
	}

	public class SysExRequestDeviceName : SysEx
	{
		public string DeviceName { get; private set; } = string.Empty;
		public override SysExCommand Command { get; } = SysExCommand.RequestDeviceName;

		protected override bool ParseCommandData(ArraySegment<byte> data)
		{
			DeviceName = System.Text.Encoding.Default.GetString(data);
			return true;
		}

		public override string? ToString()
		{
			return $"DeviceName=\"{DeviceName}\"";
		}
	}

	public class SysExSetDeviceName : SysEx
	{
		public string DeviceName { get; set; } = string.Empty;
		public override SysExCommand Command { get; } = SysExCommand.SetDeviceName;
		protected override byte[] GetCommandData()
		{
			var deviceName = DeviceName;
			if (deviceName.Length > 16)
			{
				deviceName = deviceName.Substring(0, 16);
			}
			else if (deviceName.Length < 16)
			{
				deviceName = deviceName.PadRight(16, ' ');
			}
			return System.Text.Encoding.Default.GetBytes(deviceName);
		}
	}

}