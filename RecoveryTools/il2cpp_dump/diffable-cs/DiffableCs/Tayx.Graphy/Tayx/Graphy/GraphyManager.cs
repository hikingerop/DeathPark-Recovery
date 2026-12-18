namespace Tayx.Graphy;

[Token(Token = "0x200000F")]
public class GraphyManager : G_Singleton<GraphyManager>
{
	[Token(Token = "0x2000014")]
	internal enum LookForAudioListener
	{
		ALWAYS = 0,
		ON_SCENE_LOAD = 1,
		NEVER = 2,
	}

	[Token(Token = "0x2000010")]
	internal enum Mode
	{
		FULL = 0,
		LIGHT = 1,
	}

	[Token(Token = "0x2000013")]
	internal enum ModulePosition
	{
		TOP_RIGHT = 0,
		TOP_LEFT = 1,
		BOTTOM_RIGHT = 2,
		BOTTOM_LEFT = 3,
		FREE = 4,
	}

	[Token(Token = "0x2000015")]
	internal enum ModulePreset
	{
		FPS_BASIC = 0,
		FPS_TEXT = 1,
		FPS_FULL = 2,
		FPS_TEXT_RAM_TEXT = 3,
		FPS_FULL_RAM_TEXT = 4,
		FPS_FULL_RAM_FULL = 5,
		FPS_TEXT_RAM_TEXT_AUDIO_TEXT = 6,
		FPS_FULL_RAM_TEXT_AUDIO_TEXT = 7,
		FPS_FULL_RAM_FULL_AUDIO_TEXT = 8,
		FPS_FULL_RAM_FULL_AUDIO_FULL = 9,
		FPS_FULL_RAM_FULL_AUDIO_FULL_ADVANCED_FULL = 10,
		FPS_BASIC_ADVANCED_FULL = 11,
	}

	[Token(Token = "0x2000012")]
	internal enum ModuleState
	{
		FULL = 0,
		TEXT = 1,
		BASIC = 2,
		BACKGROUND = 3,
		OFF = 4,
	}

	[Token(Token = "0x2000011")]
	internal enum ModuleType
	{
		FPS = 0,
		RAM = 1,
		AUDIO = 2,
		ADVANCED = 3,
	}

	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000039")]
	private Mode m_graphyMode; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Token(Token = "0x400003A")]
	private bool m_enableOnStartup; //Field offset: 0x24
	[FieldOffset(Offset = "0x25")]
	[SerializeField]
	[Token(Token = "0x400003B")]
	private bool m_keepAlive; //Field offset: 0x25
	[FieldOffset(Offset = "0x26")]
	[SerializeField]
	[Token(Token = "0x400003C")]
	private bool m_background; //Field offset: 0x26
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x400003D")]
	private Color m_backgroundColor; //Field offset: 0x28
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x400003E")]
	private bool m_enableHotkeys; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	[Token(Token = "0x400003F")]
	private KeyCode m_toggleModeKeyCode; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000040")]
	private bool m_toggleModeCtrl; //Field offset: 0x40
	[FieldOffset(Offset = "0x41")]
	[SerializeField]
	[Token(Token = "0x4000041")]
	private bool m_toggleModeAlt; //Field offset: 0x41
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	[Token(Token = "0x4000042")]
	private KeyCode m_toggleActiveKeyCode; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x4000043")]
	private bool m_toggleActiveCtrl; //Field offset: 0x48
	[FieldOffset(Offset = "0x49")]
	[SerializeField]
	[Token(Token = "0x4000044")]
	private bool m_toggleActiveAlt; //Field offset: 0x49
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	[Token(Token = "0x4000045")]
	private ModulePosition m_graphModulePosition; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x4000046")]
	private ModuleState m_fpsModuleState; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Range(0, 200)]
	[SerializeField]
	[Token(Token = "0x4000047")]
	[Tooltip("Time (in seconds) to reset the minimum and maximum framerates if they don't change in the specified time. Set to 0 if you don't want it to reset.")]
	private int m_timeToResetMinMaxFps; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x4000048")]
	private Color m_goodFpsColor; //Field offset: 0x58
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x4000049")]
	private int m_goodFpsThreshold; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[SerializeField]
	[Token(Token = "0x400004A")]
	private Color m_cautionFpsColor; //Field offset: 0x6C
	[FieldOffset(Offset = "0x7C")]
	[SerializeField]
	[Token(Token = "0x400004B")]
	private int m_cautionFpsThreshold; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	[Token(Token = "0x400004C")]
	private Color m_criticalFpsColor; //Field offset: 0x80
	[FieldOffset(Offset = "0x90")]
	[Range(10, 300)]
	[SerializeField]
	[Token(Token = "0x400004D")]
	private int m_fpsGraphResolution; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Range(1, 200)]
	[SerializeField]
	[Token(Token = "0x400004E")]
	private int m_fpsTextUpdateRate; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	[Token(Token = "0x400004F")]
	private ModuleState m_ramModuleState; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[SerializeField]
	[Token(Token = "0x4000050")]
	private Color m_allocatedRamColor; //Field offset: 0x9C
	[FieldOffset(Offset = "0xAC")]
	[SerializeField]
	[Token(Token = "0x4000051")]
	private Color m_reservedRamColor; //Field offset: 0xAC
	[FieldOffset(Offset = "0xBC")]
	[SerializeField]
	[Token(Token = "0x4000052")]
	private Color m_monoRamColor; //Field offset: 0xBC
	[FieldOffset(Offset = "0xCC")]
	[Range(10, 300)]
	[SerializeField]
	[Token(Token = "0x4000053")]
	private int m_ramGraphResolution; //Field offset: 0xCC
	[FieldOffset(Offset = "0xD0")]
	[Range(1, 200)]
	[SerializeField]
	[Token(Token = "0x4000054")]
	private int m_ramTextUpdateRate; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD4")]
	[SerializeField]
	[Token(Token = "0x4000055")]
	private ModuleState m_audioModuleState; //Field offset: 0xD4
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	[Token(Token = "0x4000056")]
	private LookForAudioListener m_findAudioListenerInCameraIfNull; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	[Token(Token = "0x4000057")]
	private AudioListener m_audioListener; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	[Token(Token = "0x4000058")]
	private Color m_audioGraphColor; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF8")]
	[Range(10, 300)]
	[SerializeField]
	[Token(Token = "0x4000059")]
	private int m_audioGraphResolution; //Field offset: 0xF8
	[FieldOffset(Offset = "0xFC")]
	[Range(1, 200)]
	[SerializeField]
	[Token(Token = "0x400005A")]
	private int m_audioTextUpdateRate; //Field offset: 0xFC
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	[Token(Token = "0x400005B")]
	private FFTWindow m_FFTWindow; //Field offset: 0x100
	[FieldOffset(Offset = "0x104")]
	[SerializeField]
	[Token(Token = "0x400005C")]
	[Tooltip("Must be a power of 2 and between 64-8192")]
	private int m_spectrumSize; //Field offset: 0x104
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	[Token(Token = "0x400005D")]
	private ModulePosition m_advancedModulePosition; //Field offset: 0x108
	[FieldOffset(Offset = "0x10C")]
	[SerializeField]
	[Token(Token = "0x400005E")]
	private ModuleState m_advancedModuleState; //Field offset: 0x10C
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x400005F")]
	private bool m_initialized; //Field offset: 0x110
	[FieldOffset(Offset = "0x111")]
	[Token(Token = "0x4000060")]
	private bool m_active; //Field offset: 0x111
	[FieldOffset(Offset = "0x112")]
	[Token(Token = "0x4000061")]
	private bool m_focused; //Field offset: 0x112
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4000062")]
	private G_FpsManager m_fpsManager; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x4000063")]
	private G_RamManager m_ramManager; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x4000064")]
	private G_AudioManager m_audioManager; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x4000065")]
	private G_AdvancedData m_advancedData; //Field offset: 0x130
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x4000066")]
	private G_FpsMonitor m_fpsMonitor; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x4000067")]
	private G_RamMonitor m_ramMonitor; //Field offset: 0x140
	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x4000068")]
	private G_AudioMonitor m_audioMonitor; //Field offset: 0x148
	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x4000069")]
	private ModulePreset m_modulePresetState; //Field offset: 0x150

	[Token(Token = "0x17000029")]
	public ModulePosition AdvancedModulePosition
	{
		[Address(RVA = "0x1797274", Offset = "0x1797274", Length = "0x8")]
		[Token(Token = "0x6000066")]
		 get { } //Length: 8
		[Address(RVA = "0x179727C", Offset = "0x179727C", Length = "0x1C")]
		[Token(Token = "0x6000067")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000028")]
	public ModuleState AdvancedModuleState
	{
		[Address(RVA = "0x17971D4", Offset = "0x17971D4", Length = "0x8")]
		[Token(Token = "0x6000064")]
		 get { } //Length: 8
		[Address(RVA = "0x17971DC", Offset = "0x17971DC", Length = "0x20")]
		[Token(Token = "0x6000065")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700001B")]
	public float AllocatedRam
	{
		[Address(RVA = "0x1796CBC", Offset = "0x1796CBC", Length = "0x18")]
		[Token(Token = "0x600004F")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000016")]
	public Color AllocatedRamColor
	{
		[Address(RVA = "0x17969E8", Offset = "0x17969E8", Length = "0xC")]
		[Token(Token = "0x6000045")]
		 get { } //Length: 12
		[Address(RVA = "0x17969F4", Offset = "0x17969F4", Length = "0x20")]
		[Token(Token = "0x6000046")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000021")]
	public Color AudioGraphColor
	{
		[Address(RVA = "0x17970E8", Offset = "0x17970E8", Length = "0xC")]
		[Token(Token = "0x6000058")]
		 get { } //Length: 12
		[Address(RVA = "0x17970F4", Offset = "0x17970F4", Length = "0x20")]
		[Token(Token = "0x6000059")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000022")]
	public int AudioGraphResolution
	{
		[Address(RVA = "0x1797114", Offset = "0x1797114", Length = "0x8")]
		[Token(Token = "0x600005A")]
		 get { } //Length: 8
		[Address(RVA = "0x179711C", Offset = "0x179711C", Length = "0x1C")]
		[Token(Token = "0x600005B")]
		 set { } //Length: 28
	}

	[Token(Token = "0x1700001F")]
	public AudioListener AudioListener
	{
		[Address(RVA = "0x1796E80", Offset = "0x1796E80", Length = "0x8")]
		[Token(Token = "0x6000054")]
		 get { } //Length: 8
		[Address(RVA = "0x1796E88", Offset = "0x1796E88", Length = "0x1C")]
		[Token(Token = "0x6000055")]
		 set { } //Length: 28
	}

	[Token(Token = "0x1700001E")]
	public ModuleState AudioModuleState
	{
		[Address(RVA = "0x1796D04", Offset = "0x1796D04", Length = "0x8")]
		[Token(Token = "0x6000052")]
		 get { } //Length: 8
		[Address(RVA = "0x1796D0C", Offset = "0x1796D0C", Length = "0x20")]
		[Token(Token = "0x6000053")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000023")]
	public int AudioTextUpdateRate
	{
		[Address(RVA = "0x1797138", Offset = "0x1797138", Length = "0x8")]
		[Token(Token = "0x600005C")]
		 get { } //Length: 8
		[Address(RVA = "0x1797140", Offset = "0x1797140", Length = "0x1C")]
		[Token(Token = "0x600005D")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000012")]
	public float AverageFPS
	{
		[Address(RVA = "0x1796824", Offset = "0x1796824", Length = "0x18")]
		[Token(Token = "0x6000040")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000005")]
	public bool Background
	{
		[Address(RVA = "0x1795994", Offset = "0x1795994", Length = "0x8")]
		[Token(Token = "0x6000027")]
		 get { } //Length: 8
		[Address(RVA = "0x179599C", Offset = "0x179599C", Length = "0x8")]
		[Token(Token = "0x6000028")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000006")]
	public Color BackgroundColor
	{
		[Address(RVA = "0x17959A4", Offset = "0x17959A4", Length = "0xC")]
		[Token(Token = "0x6000029")]
		 get { } //Length: 12
		[Address(RVA = "0x17959B0", Offset = "0x17959B0", Length = "0xC")]
		[Token(Token = "0x600002A")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700000B")]
	public Color CautionFPSColor
	{
		[Address(RVA = "0x1796724", Offset = "0x1796724", Length = "0xC")]
		[Token(Token = "0x6000033")]
		 get { } //Length: 12
		[Address(RVA = "0x1796730", Offset = "0x1796730", Length = "0x20")]
		[Token(Token = "0x6000034")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700000E")]
	public int CautionFPSThreshold
	{
		[Address(RVA = "0x17967A0", Offset = "0x17967A0", Length = "0x8")]
		[Token(Token = "0x6000039")]
		 get { } //Length: 8
		[Address(RVA = "0x17967A8", Offset = "0x17967A8", Length = "0x1C")]
		[Token(Token = "0x600003A")]
		 set { } //Length: 28
	}

	[Token(Token = "0x1700000C")]
	public Color CriticalFPSColor
	{
		[Address(RVA = "0x1796750", Offset = "0x1796750", Length = "0xC")]
		[Token(Token = "0x6000035")]
		 get { } //Length: 12
		[Address(RVA = "0x179675C", Offset = "0x179675C", Length = "0x20")]
		[Token(Token = "0x6000036")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000011")]
	public float CurrentFPS
	{
		[Address(RVA = "0x179680C", Offset = "0x179680C", Length = "0x18")]
		[Token(Token = "0x600003F")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000003")]
	public bool EnableOnStartup
	{
		[Address(RVA = "0x1795984", Offset = "0x1795984", Length = "0x8")]
		[Token(Token = "0x6000025")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000024")]
	public FFTWindow FftWindow
	{
		[Address(RVA = "0x179715C", Offset = "0x179715C", Length = "0x8")]
		[Token(Token = "0x600005E")]
		 get { } //Length: 8
		[Address(RVA = "0x1797164", Offset = "0x1797164", Length = "0x1C")]
		[Token(Token = "0x600005F")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000020")]
	public LookForAudioListener FindAudioListenerInCameraIfNull
	{
		[Address(RVA = "0x17970C4", Offset = "0x17970C4", Length = "0x8")]
		[Token(Token = "0x6000056")]
		 get { } //Length: 8
		[Address(RVA = "0x17970CC", Offset = "0x17970CC", Length = "0x1C")]
		[Token(Token = "0x6000057")]
		 set { } //Length: 28
	}

	[Token(Token = "0x1700000F")]
	public int FpsGraphResolution
	{
		[Address(RVA = "0x17967C4", Offset = "0x17967C4", Length = "0x8")]
		[Token(Token = "0x600003B")]
		 get { } //Length: 8
		[Address(RVA = "0x17967CC", Offset = "0x17967CC", Length = "0x1C")]
		[Token(Token = "0x600003C")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000008")]
	public ModuleState FpsModuleState
	{
		[Address(RVA = "0x17962C8", Offset = "0x17962C8", Length = "0x8")]
		[Token(Token = "0x600002D")]
		 get { } //Length: 8
		[Address(RVA = "0x17962D0", Offset = "0x17962D0", Length = "0x20")]
		[Token(Token = "0x600002E")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000010")]
	public int FpsTextUpdateRate
	{
		[Address(RVA = "0x17967E8", Offset = "0x17967E8", Length = "0x8")]
		[Token(Token = "0x600003D")]
		 get { } //Length: 8
		[Address(RVA = "0x17967F0", Offset = "0x17967F0", Length = "0x1C")]
		[Token(Token = "0x600003E")]
		 set { } //Length: 28
	}

	[Token(Token = "0x1700000A")]
	public Color GoodFPSColor
	{
		[Address(RVA = "0x17966F8", Offset = "0x17966F8", Length = "0xC")]
		[Token(Token = "0x6000031")]
		 get { } //Length: 12
		[Address(RVA = "0x1796704", Offset = "0x1796704", Length = "0x20")]
		[Token(Token = "0x6000032")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700000D")]
	public int GoodFPSThreshold
	{
		[Address(RVA = "0x179677C", Offset = "0x179677C", Length = "0x8")]
		[Token(Token = "0x6000037")]
		 get { } //Length: 8
		[Address(RVA = "0x1796784", Offset = "0x1796784", Length = "0x1C")]
		[Token(Token = "0x6000038")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000007")]
	public ModulePosition GraphModulePosition
	{
		[Address(RVA = "0x17959BC", Offset = "0x17959BC", Length = "0x8")]
		[Token(Token = "0x600002B")]
		 get { } //Length: 8
		[Address(RVA = "0x17959C4", Offset = "0x17959C4", Length = "0x40")]
		[Token(Token = "0x600002C")]
		 set { } //Length: 64
	}

	[Token(Token = "0x17000002")]
	public Mode GraphyMode
	{
		[Address(RVA = "0x1795934", Offset = "0x1795934", Length = "0x8")]
		[Token(Token = "0x6000023")]
		 get { } //Length: 8
		[Address(RVA = "0x179593C", Offset = "0x179593C", Length = "0x8")]
		[Token(Token = "0x6000024")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000004")]
	public bool KeepAlive
	{
		[Address(RVA = "0x179598C", Offset = "0x179598C", Length = "0x8")]
		[Token(Token = "0x6000026")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000027")]
	public float MaxDB
	{
		[Address(RVA = "0x17971BC", Offset = "0x17971BC", Length = "0x18")]
		[Token(Token = "0x6000063")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000014")]
	public float MaxFPS
	{
		[Address(RVA = "0x1796854", Offset = "0x1796854", Length = "0x18")]
		[Token(Token = "0x6000042")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000013")]
	public float MinFPS
	{
		[Address(RVA = "0x179683C", Offset = "0x179683C", Length = "0x18")]
		[Token(Token = "0x6000041")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700001D")]
	public float MonoRam
	{
		[Address(RVA = "0x1796CEC", Offset = "0x1796CEC", Length = "0x18")]
		[Token(Token = "0x6000051")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000018")]
	public Color MonoRamColor
	{
		[Address(RVA = "0x1796C48", Offset = "0x1796C48", Length = "0xC")]
		[Token(Token = "0x6000049")]
		 get { } //Length: 12
		[Address(RVA = "0x1796C54", Offset = "0x1796C54", Length = "0x20")]
		[Token(Token = "0x600004A")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000019")]
	public int RamGraphResolution
	{
		[Address(RVA = "0x1796C74", Offset = "0x1796C74", Length = "0x8")]
		[Token(Token = "0x600004B")]
		 get { } //Length: 8
		[Address(RVA = "0x1796C7C", Offset = "0x1796C7C", Length = "0x1C")]
		[Token(Token = "0x600004C")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000015")]
	public ModuleState RamModuleState
	{
		[Address(RVA = "0x179686C", Offset = "0x179686C", Length = "0x8")]
		[Token(Token = "0x6000043")]
		 get { } //Length: 8
		[Address(RVA = "0x1796874", Offset = "0x1796874", Length = "0x20")]
		[Token(Token = "0x6000044")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700001A")]
	public int RamTextUpdateRate
	{
		[Address(RVA = "0x1796C98", Offset = "0x1796C98", Length = "0x8")]
		[Token(Token = "0x600004D")]
		 get { } //Length: 8
		[Address(RVA = "0x1796CA0", Offset = "0x1796CA0", Length = "0x1C")]
		[Token(Token = "0x600004E")]
		 set { } //Length: 28
	}

	[Token(Token = "0x1700001C")]
	public float ReservedRam
	{
		[Address(RVA = "0x1796CD4", Offset = "0x1796CD4", Length = "0x18")]
		[Token(Token = "0x6000050")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000017")]
	public Color ReservedRamColor
	{
		[Address(RVA = "0x1796C1C", Offset = "0x1796C1C", Length = "0xC")]
		[Token(Token = "0x6000047")]
		 get { } //Length: 12
		[Address(RVA = "0x1796C28", Offset = "0x1796C28", Length = "0x20")]
		[Token(Token = "0x6000048")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000026")]
	public Single[] Spectrum
	{
		[Address(RVA = "0x17971A4", Offset = "0x17971A4", Length = "0x18")]
		[Token(Token = "0x6000062")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000025")]
	public int SpectrumSize
	{
		[Address(RVA = "0x1797180", Offset = "0x1797180", Length = "0x8")]
		[Token(Token = "0x6000060")]
		 get { } //Length: 8
		[Address(RVA = "0x1797188", Offset = "0x1797188", Length = "0x1C")]
		[Token(Token = "0x6000061")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000009")]
	public int TimeToResetMinMaxFps
	{
		[Address(RVA = "0x17964A8", Offset = "0x17964A8", Length = "0x8")]
		[Token(Token = "0x600002F")]
		 get { } //Length: 8
		[Address(RVA = "0x17964B0", Offset = "0x17964B0", Length = "0x1C")]
		[Token(Token = "0x6000030")]
		 set { } //Length: 28
	}

	[Address(RVA = "0x17957F0", Offset = "0x17957F0", Length = "0x144")]
	[Token(Token = "0x6000022")]
	protected GraphyManager() { }

	[Address(RVA = "0x1798860", Offset = "0x1798860", Length = "0xC")]
	[Token(Token = "0x6000074")]
	private bool CheckFor1KeyPress(KeyCode key) { }

	[Address(RVA = "0x17987F4", Offset = "0x17987F4", Length = "0x6C")]
	[Token(Token = "0x6000075")]
	private bool CheckFor2KeyPress(KeyCode key1, KeyCode key2) { }

	[Address(RVA = "0x1798734", Offset = "0x1798734", Length = "0xC0")]
	[Token(Token = "0x6000076")]
	private bool CheckFor3KeyPress(KeyCode key1, KeyCode key2, KeyCode key3) { }

	[Address(RVA = "0x1797FF4", Offset = "0x1797FF4", Length = "0x178")]
	[Token(Token = "0x6000073")]
	private void CheckForHotkeyPresses() { }

	[Address(RVA = "0x179869C", Offset = "0x179869C", Length = "0x68")]
	[Token(Token = "0x6000071")]
	public void Disable() { }

	[Address(RVA = "0x1798630", Offset = "0x1798630", Length = "0x6C")]
	[Token(Token = "0x6000070")]
	public void Enable() { }

	[Address(RVA = "0x1797274", Offset = "0x1797274", Length = "0x8")]
	[Token(Token = "0x6000066")]
	public ModulePosition get_AdvancedModulePosition() { }

	[Address(RVA = "0x17971D4", Offset = "0x17971D4", Length = "0x8")]
	[Token(Token = "0x6000064")]
	public ModuleState get_AdvancedModuleState() { }

	[Address(RVA = "0x1796CBC", Offset = "0x1796CBC", Length = "0x18")]
	[Token(Token = "0x600004F")]
	public float get_AllocatedRam() { }

	[Address(RVA = "0x17969E8", Offset = "0x17969E8", Length = "0xC")]
	[Token(Token = "0x6000045")]
	public Color get_AllocatedRamColor() { }

	[Address(RVA = "0x17970E8", Offset = "0x17970E8", Length = "0xC")]
	[Token(Token = "0x6000058")]
	public Color get_AudioGraphColor() { }

	[Address(RVA = "0x1797114", Offset = "0x1797114", Length = "0x8")]
	[Token(Token = "0x600005A")]
	public int get_AudioGraphResolution() { }

	[Address(RVA = "0x1796E80", Offset = "0x1796E80", Length = "0x8")]
	[Token(Token = "0x6000054")]
	public AudioListener get_AudioListener() { }

	[Address(RVA = "0x1796D04", Offset = "0x1796D04", Length = "0x8")]
	[Token(Token = "0x6000052")]
	public ModuleState get_AudioModuleState() { }

	[Address(RVA = "0x1797138", Offset = "0x1797138", Length = "0x8")]
	[Token(Token = "0x600005C")]
	public int get_AudioTextUpdateRate() { }

	[Address(RVA = "0x1796824", Offset = "0x1796824", Length = "0x18")]
	[Token(Token = "0x6000040")]
	public float get_AverageFPS() { }

	[Address(RVA = "0x1795994", Offset = "0x1795994", Length = "0x8")]
	[Token(Token = "0x6000027")]
	public bool get_Background() { }

	[Address(RVA = "0x17959A4", Offset = "0x17959A4", Length = "0xC")]
	[Token(Token = "0x6000029")]
	public Color get_BackgroundColor() { }

	[Address(RVA = "0x1796724", Offset = "0x1796724", Length = "0xC")]
	[Token(Token = "0x6000033")]
	public Color get_CautionFPSColor() { }

	[Address(RVA = "0x17967A0", Offset = "0x17967A0", Length = "0x8")]
	[Token(Token = "0x6000039")]
	public int get_CautionFPSThreshold() { }

	[Address(RVA = "0x1796750", Offset = "0x1796750", Length = "0xC")]
	[Token(Token = "0x6000035")]
	public Color get_CriticalFPSColor() { }

	[Address(RVA = "0x179680C", Offset = "0x179680C", Length = "0x18")]
	[Token(Token = "0x600003F")]
	public float get_CurrentFPS() { }

	[Address(RVA = "0x1795984", Offset = "0x1795984", Length = "0x8")]
	[Token(Token = "0x6000025")]
	public bool get_EnableOnStartup() { }

	[Address(RVA = "0x179715C", Offset = "0x179715C", Length = "0x8")]
	[Token(Token = "0x600005E")]
	public FFTWindow get_FftWindow() { }

	[Address(RVA = "0x17970C4", Offset = "0x17970C4", Length = "0x8")]
	[Token(Token = "0x6000056")]
	public LookForAudioListener get_FindAudioListenerInCameraIfNull() { }

	[Address(RVA = "0x17967C4", Offset = "0x17967C4", Length = "0x8")]
	[Token(Token = "0x600003B")]
	public int get_FpsGraphResolution() { }

	[Address(RVA = "0x17962C8", Offset = "0x17962C8", Length = "0x8")]
	[Token(Token = "0x600002D")]
	public ModuleState get_FpsModuleState() { }

	[Address(RVA = "0x17967E8", Offset = "0x17967E8", Length = "0x8")]
	[Token(Token = "0x600003D")]
	public int get_FpsTextUpdateRate() { }

	[Address(RVA = "0x17966F8", Offset = "0x17966F8", Length = "0xC")]
	[Token(Token = "0x6000031")]
	public Color get_GoodFPSColor() { }

	[Address(RVA = "0x179677C", Offset = "0x179677C", Length = "0x8")]
	[Token(Token = "0x6000037")]
	public int get_GoodFPSThreshold() { }

	[Address(RVA = "0x17959BC", Offset = "0x17959BC", Length = "0x8")]
	[Token(Token = "0x600002B")]
	public ModulePosition get_GraphModulePosition() { }

	[Address(RVA = "0x1795934", Offset = "0x1795934", Length = "0x8")]
	[Token(Token = "0x6000023")]
	public Mode get_GraphyMode() { }

	[Address(RVA = "0x179598C", Offset = "0x179598C", Length = "0x8")]
	[Token(Token = "0x6000026")]
	public bool get_KeepAlive() { }

	[Address(RVA = "0x17971BC", Offset = "0x17971BC", Length = "0x18")]
	[Token(Token = "0x6000063")]
	public float get_MaxDB() { }

	[Address(RVA = "0x1796854", Offset = "0x1796854", Length = "0x18")]
	[Token(Token = "0x6000042")]
	public float get_MaxFPS() { }

	[Address(RVA = "0x179683C", Offset = "0x179683C", Length = "0x18")]
	[Token(Token = "0x6000041")]
	public float get_MinFPS() { }

	[Address(RVA = "0x1796CEC", Offset = "0x1796CEC", Length = "0x18")]
	[Token(Token = "0x6000051")]
	public float get_MonoRam() { }

	[Address(RVA = "0x1796C48", Offset = "0x1796C48", Length = "0xC")]
	[Token(Token = "0x6000049")]
	public Color get_MonoRamColor() { }

	[Address(RVA = "0x1796C74", Offset = "0x1796C74", Length = "0x8")]
	[Token(Token = "0x600004B")]
	public int get_RamGraphResolution() { }

	[Address(RVA = "0x179686C", Offset = "0x179686C", Length = "0x8")]
	[Token(Token = "0x6000043")]
	public ModuleState get_RamModuleState() { }

	[Address(RVA = "0x1796C98", Offset = "0x1796C98", Length = "0x8")]
	[Token(Token = "0x600004D")]
	public int get_RamTextUpdateRate() { }

	[Address(RVA = "0x1796CD4", Offset = "0x1796CD4", Length = "0x18")]
	[Token(Token = "0x6000050")]
	public float get_ReservedRam() { }

	[Address(RVA = "0x1796C1C", Offset = "0x1796C1C", Length = "0xC")]
	[Token(Token = "0x6000047")]
	public Color get_ReservedRamColor() { }

	[Address(RVA = "0x17971A4", Offset = "0x17971A4", Length = "0x18")]
	[Token(Token = "0x6000062")]
	public Single[] get_Spectrum() { }

	[Address(RVA = "0x1797180", Offset = "0x1797180", Length = "0x8")]
	[Token(Token = "0x6000060")]
	public int get_SpectrumSize() { }

	[Address(RVA = "0x17964A8", Offset = "0x17964A8", Length = "0x8")]
	[Token(Token = "0x600002F")]
	public int get_TimeToResetMinMaxFps() { }

	[Address(RVA = "0x1797A88", Offset = "0x1797A88", Length = "0x554")]
	[Token(Token = "0x6000072")]
	private void Init() { }

	[Address(RVA = "0x179816C", Offset = "0x179816C", Length = "0x18")]
	[Token(Token = "0x600006A")]
	private void OnApplicationFocus(bool isFocused) { }

	[Address(RVA = "0x1798184", Offset = "0x1798184", Length = "0x40")]
	[Token(Token = "0x6000078")]
	private void RefreshAllParameters() { }

	[Address(RVA = "0x179727C", Offset = "0x179727C", Length = "0x1C")]
	[Token(Token = "0x6000067")]
	public void set_AdvancedModulePosition(ModulePosition value) { }

	[Address(RVA = "0x17971DC", Offset = "0x17971DC", Length = "0x20")]
	[Token(Token = "0x6000065")]
	public void set_AdvancedModuleState(ModuleState value) { }

	[Address(RVA = "0x17969F4", Offset = "0x17969F4", Length = "0x20")]
	[Token(Token = "0x6000046")]
	public void set_AllocatedRamColor(Color value) { }

	[Address(RVA = "0x17970F4", Offset = "0x17970F4", Length = "0x20")]
	[Token(Token = "0x6000059")]
	public void set_AudioGraphColor(Color value) { }

	[Address(RVA = "0x179711C", Offset = "0x179711C", Length = "0x1C")]
	[Token(Token = "0x600005B")]
	public void set_AudioGraphResolution(int value) { }

	[Address(RVA = "0x1796E88", Offset = "0x1796E88", Length = "0x1C")]
	[Token(Token = "0x6000055")]
	public void set_AudioListener(AudioListener value) { }

	[Address(RVA = "0x1796D0C", Offset = "0x1796D0C", Length = "0x20")]
	[Token(Token = "0x6000053")]
	public void set_AudioModuleState(ModuleState value) { }

	[Address(RVA = "0x1797140", Offset = "0x1797140", Length = "0x1C")]
	[Token(Token = "0x600005D")]
	public void set_AudioTextUpdateRate(int value) { }

	[Address(RVA = "0x179599C", Offset = "0x179599C", Length = "0x8")]
	[Token(Token = "0x6000028")]
	public void set_Background(bool value) { }

	[Address(RVA = "0x17959B0", Offset = "0x17959B0", Length = "0xC")]
	[Token(Token = "0x600002A")]
	public void set_BackgroundColor(Color value) { }

	[Address(RVA = "0x1796730", Offset = "0x1796730", Length = "0x20")]
	[Token(Token = "0x6000034")]
	public void set_CautionFPSColor(Color value) { }

	[Address(RVA = "0x17967A8", Offset = "0x17967A8", Length = "0x1C")]
	[Token(Token = "0x600003A")]
	public void set_CautionFPSThreshold(int value) { }

	[Address(RVA = "0x179675C", Offset = "0x179675C", Length = "0x20")]
	[Token(Token = "0x6000036")]
	public void set_CriticalFPSColor(Color value) { }

	[Address(RVA = "0x1797164", Offset = "0x1797164", Length = "0x1C")]
	[Token(Token = "0x600005F")]
	public void set_FftWindow(FFTWindow value) { }

	[Address(RVA = "0x17970CC", Offset = "0x17970CC", Length = "0x1C")]
	[Token(Token = "0x6000057")]
	public void set_FindAudioListenerInCameraIfNull(LookForAudioListener value) { }

	[Address(RVA = "0x17967CC", Offset = "0x17967CC", Length = "0x1C")]
	[Token(Token = "0x600003C")]
	public void set_FpsGraphResolution(int value) { }

	[Address(RVA = "0x17962D0", Offset = "0x17962D0", Length = "0x20")]
	[Token(Token = "0x600002E")]
	public void set_FpsModuleState(ModuleState value) { }

	[Address(RVA = "0x17967F0", Offset = "0x17967F0", Length = "0x1C")]
	[Token(Token = "0x600003E")]
	public void set_FpsTextUpdateRate(int value) { }

	[Address(RVA = "0x1796704", Offset = "0x1796704", Length = "0x20")]
	[Token(Token = "0x6000032")]
	public void set_GoodFPSColor(Color value) { }

	[Address(RVA = "0x1796784", Offset = "0x1796784", Length = "0x1C")]
	[Token(Token = "0x6000038")]
	public void set_GoodFPSThreshold(int value) { }

	[Address(RVA = "0x17959C4", Offset = "0x17959C4", Length = "0x40")]
	[Token(Token = "0x600002C")]
	public void set_GraphModulePosition(ModulePosition value) { }

	[Address(RVA = "0x179593C", Offset = "0x179593C", Length = "0x8")]
	[Token(Token = "0x6000024")]
	public void set_GraphyMode(Mode value) { }

	[Address(RVA = "0x1796C54", Offset = "0x1796C54", Length = "0x20")]
	[Token(Token = "0x600004A")]
	public void set_MonoRamColor(Color value) { }

	[Address(RVA = "0x1796C7C", Offset = "0x1796C7C", Length = "0x1C")]
	[Token(Token = "0x600004C")]
	public void set_RamGraphResolution(int value) { }

	[Address(RVA = "0x1796874", Offset = "0x1796874", Length = "0x20")]
	[Token(Token = "0x6000044")]
	public void set_RamModuleState(ModuleState value) { }

	[Address(RVA = "0x1796CA0", Offset = "0x1796CA0", Length = "0x1C")]
	[Token(Token = "0x600004E")]
	public void set_RamTextUpdateRate(int value) { }

	[Address(RVA = "0x1796C28", Offset = "0x1796C28", Length = "0x20")]
	[Token(Token = "0x6000048")]
	public void set_ReservedRamColor(Color value) { }

	[Address(RVA = "0x1797188", Offset = "0x1797188", Length = "0x1C")]
	[Token(Token = "0x6000061")]
	public void set_SpectrumSize(int value) { }

	[Address(RVA = "0x17964B0", Offset = "0x17964B0", Length = "0x1C")]
	[Token(Token = "0x6000030")]
	public void set_TimeToResetMinMaxFps(int value) { }

	[Address(RVA = "0x1798244", Offset = "0x1798244", Length = "0x94")]
	[Token(Token = "0x600006C")]
	public void SetModuleMode(ModuleType moduleType, ModuleState moduleState) { }

	[Address(RVA = "0x17981C4", Offset = "0x17981C4", Length = "0x80")]
	[Token(Token = "0x600006B")]
	public void SetModulePosition(ModuleType moduleType, ModulePosition modulePosition) { }

	[Address(RVA = "0x17983A0", Offset = "0x17983A0", Length = "0x280")]
	[Token(Token = "0x600006E")]
	public void SetPreset(ModulePreset modulePreset) { }

	[Address(RVA = "0x1797A84", Offset = "0x1797A84", Length = "0x4")]
	[Token(Token = "0x6000068")]
	private void Start() { }

	[Address(RVA = "0x1798620", Offset = "0x1798620", Length = "0x10")]
	[Token(Token = "0x600006F")]
	public void ToggleActive() { }

	[Address(RVA = "0x17982D8", Offset = "0x17982D8", Length = "0xC8")]
	[Token(Token = "0x600006D")]
	public void ToggleModes() { }

	[Address(RVA = "0x1797FDC", Offset = "0x1797FDC", Length = "0x18")]
	[Token(Token = "0x6000069")]
	private void Update() { }

	[Address(RVA = "0x1795944", Offset = "0x1795944", Length = "0x40")]
	[Token(Token = "0x6000077")]
	private void UpdateAllParameters() { }

}

