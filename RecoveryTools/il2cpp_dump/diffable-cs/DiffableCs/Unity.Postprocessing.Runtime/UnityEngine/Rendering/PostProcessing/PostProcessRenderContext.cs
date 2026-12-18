namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000073")]
public sealed class PostProcessRenderContext
{
	[Token(Token = "0x2000074")]
	internal enum StereoRenderingMode
	{
		MultiPass = 0,
		SinglePass = 1,
		SinglePassInstanced = 2,
		SinglePassMultiview = 3,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001DA")]
	private Camera m_Camera; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001DB")]
	private CommandBuffer <command>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001DC")]
	private RenderTargetIdentifier <source>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001DD")]
	private RenderTargetIdentifier <destination>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40001DE")]
	private RenderTextureFormat <sourceFormat>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40001DF")]
	private bool <flip>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40001E0")]
	private PostProcessResources <resources>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40001E1")]
	private PropertySheetFactory <propertySheets>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40001E2")]
	private Dictionary<String, Object> <userData>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40001E3")]
	private PostProcessDebugLayer <debugLayer>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40001E4")]
	private int <width>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x40001E5")]
	private int <height>k__BackingField; //Field offset: 0x9C
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40001E6")]
	private bool <stereoActive>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x40001E7")]
	private int <xrActiveEye>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40001E8")]
	private int <numberOfEyes>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x40001E9")]
	private StereoRenderingMode <stereoRenderingMode>k__BackingField; //Field offset: 0xAC
	[CompilerGenerated]
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40001EA")]
	private int <screenWidth>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x40001EB")]
	private int <screenHeight>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40001EC")]
	private bool <isSceneView>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x40001ED")]
	private Antialiasing <antialiasing>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40001EE")]
	private TemporalAntialiasing <temporalAntialiasing>k__BackingField; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40001EF")]
	internal PropertySheet uberSheet; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40001F0")]
	internal Texture autoExposureTexture; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x40001F1")]
	internal LogHistogram logHistogram; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40001F2")]
	internal Texture logLut; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40001F3")]
	internal AutoExposure autoExposure; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x40001F4")]
	internal int bloomBufferNameID; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF4")]
	[Token(Token = "0x40001F5")]
	internal bool physicalCamera; //Field offset: 0xF4
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40001F6")]
	private RenderTextureDescriptor m_sourceDescriptor; //Field offset: 0xF8

	[Token(Token = "0x17000022")]
	public internal Antialiasing antialiasing
	{
		[Address(RVA = "0x17CE1D8", Offset = "0x17CE1D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001A6")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE1E0", Offset = "0x17CE1E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001A7")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700000F")]
	public Camera camera
	{
		[Address(RVA = "0x17CE078", Offset = "0x17CE078", Length = "0x8")]
		[Token(Token = "0x6000180")]
		 get { } //Length: 8
		[Address(RVA = "0x17C5FC8", Offset = "0x17C5FC8", Length = "0x5C")]
		[Token(Token = "0x6000181")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000010")]
	public CommandBuffer command
	{
		[Address(RVA = "0x17CE080", Offset = "0x17CE080", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000182")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE088", Offset = "0x17CE088", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000183")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000018")]
	public internal PostProcessDebugLayer debugLayer
	{
		[Address(RVA = "0x17CE138", Offset = "0x17CE138", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000192")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE140", Offset = "0x17CE140", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000193")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000012")]
	public RenderTargetIdentifier destination
	{
		[Address(RVA = "0x17CE0B8", Offset = "0x17CE0B8", Length = "0x18")]
		[CompilerGenerated]
		[Token(Token = "0x6000186")]
		 get { } //Length: 24
		[Address(RVA = "0x17CE0D0", Offset = "0x17CE0D0", Length = "0x18")]
		[CompilerGenerated]
		[Token(Token = "0x6000187")]
		 set { } //Length: 24
	}

	[Token(Token = "0x17000014")]
	public bool flip
	{
		[Address(RVA = "0x17CE0F8", Offset = "0x17CE0F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600018A")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE100", Offset = "0x17CE100", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600018B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	public private int height
	{
		[Address(RVA = "0x17CE158", Offset = "0x17CE158", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000196")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE160", Offset = "0x17CE160", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000197")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000021")]
	public internal bool isSceneView
	{
		[Address(RVA = "0x17CE1C8", Offset = "0x17CE1C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001A4")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE1D0", Offset = "0x17CE1D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001A5")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700001D")]
	public private int numberOfEyes
	{
		[Address(RVA = "0x17CE188", Offset = "0x17CE188", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600019C")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE190", Offset = "0x17CE190", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600019D")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000016")]
	public internal PropertySheetFactory propertySheets
	{
		[Address(RVA = "0x17CE118", Offset = "0x17CE118", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600018E")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE120", Offset = "0x17CE120", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600018F")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	public internal PostProcessResources resources
	{
		[Address(RVA = "0x17CE108", Offset = "0x17CE108", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600018C")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE110", Offset = "0x17CE110", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600018D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000020")]
	public private int screenHeight
	{
		[Address(RVA = "0x17CE1B8", Offset = "0x17CE1B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001A2")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE1C0", Offset = "0x17CE1C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001A3")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700001F")]
	public private int screenWidth
	{
		[Address(RVA = "0x17CE1A8", Offset = "0x17CE1A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001A0")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE1B0", Offset = "0x17CE1B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001A1")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public RenderTargetIdentifier source
	{
		[Address(RVA = "0x17CE090", Offset = "0x17CE090", Length = "0x14")]
		[CompilerGenerated]
		[Token(Token = "0x6000184")]
		 get { } //Length: 20
		[Address(RVA = "0x17CE0A4", Offset = "0x17CE0A4", Length = "0x14")]
		[CompilerGenerated]
		[Token(Token = "0x6000185")]
		 set { } //Length: 20
	}

	[Token(Token = "0x17000013")]
	public RenderTextureFormat sourceFormat
	{
		[Address(RVA = "0x17CE0E8", Offset = "0x17CE0E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000188")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE0F0", Offset = "0x17CE0F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000189")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001B")]
	public private bool stereoActive
	{
		[Address(RVA = "0x17CE168", Offset = "0x17CE168", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000198")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE170", Offset = "0x17CE170", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000199")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public private StereoRenderingMode stereoRenderingMode
	{
		[Address(RVA = "0x17CE198", Offset = "0x17CE198", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600019E")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE1A0", Offset = "0x17CE1A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600019F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000023")]
	public internal TemporalAntialiasing temporalAntialiasing
	{
		[Address(RVA = "0x17CE1E8", Offset = "0x17CE1E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001A8")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE1F0", Offset = "0x17CE1F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001A9")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000017")]
	public private Dictionary<String, Object> userData
	{
		[Address(RVA = "0x17CE128", Offset = "0x17CE128", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000190")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE130", Offset = "0x17CE130", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000191")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	public private int width
	{
		[Address(RVA = "0x17CE148", Offset = "0x17CE148", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000194")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE150", Offset = "0x17CE150", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000195")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700001C")]
	public int xrActiveEye
	{
		[Address(RVA = "0x17CE178", Offset = "0x17CE178", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600019A")]
		 get { } //Length: 8
		[Address(RVA = "0x17CE180", Offset = "0x17CE180", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600019B")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17C3F58", Offset = "0x17C3F58", Length = "0x8")]
	[Token(Token = "0x60001B2")]
	public PostProcessRenderContext() { }

	[Address(RVA = "0x17CE1D8", Offset = "0x17CE1D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001A6")]
	public Antialiasing get_antialiasing() { }

	[Address(RVA = "0x17CE078", Offset = "0x17CE078", Length = "0x8")]
	[Token(Token = "0x6000180")]
	public Camera get_camera() { }

	[Address(RVA = "0x17CE080", Offset = "0x17CE080", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000182")]
	public CommandBuffer get_command() { }

	[Address(RVA = "0x17CE138", Offset = "0x17CE138", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000192")]
	public PostProcessDebugLayer get_debugLayer() { }

	[Address(RVA = "0x17CE0B8", Offset = "0x17CE0B8", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6000186")]
	public RenderTargetIdentifier get_destination() { }

	[Address(RVA = "0x17CE0F8", Offset = "0x17CE0F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600018A")]
	public bool get_flip() { }

	[Address(RVA = "0x17CE158", Offset = "0x17CE158", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000196")]
	public int get_height() { }

	[Address(RVA = "0x17CE1C8", Offset = "0x17CE1C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001A4")]
	public bool get_isSceneView() { }

	[Address(RVA = "0x17CE188", Offset = "0x17CE188", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600019C")]
	public int get_numberOfEyes() { }

	[Address(RVA = "0x17CE118", Offset = "0x17CE118", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600018E")]
	public PropertySheetFactory get_propertySheets() { }

	[Address(RVA = "0x17CE108", Offset = "0x17CE108", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600018C")]
	public PostProcessResources get_resources() { }

	[Address(RVA = "0x17CE1B8", Offset = "0x17CE1B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001A2")]
	public int get_screenHeight() { }

	[Address(RVA = "0x17CE1A8", Offset = "0x17CE1A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001A0")]
	public int get_screenWidth() { }

	[Address(RVA = "0x17CE090", Offset = "0x17CE090", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6000184")]
	public RenderTargetIdentifier get_source() { }

	[Address(RVA = "0x17CE0E8", Offset = "0x17CE0E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000188")]
	public RenderTextureFormat get_sourceFormat() { }

	[Address(RVA = "0x17CE168", Offset = "0x17CE168", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000198")]
	public bool get_stereoActive() { }

	[Address(RVA = "0x17CE198", Offset = "0x17CE198", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600019E")]
	public StereoRenderingMode get_stereoRenderingMode() { }

	[Address(RVA = "0x17CE1E8", Offset = "0x17CE1E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001A8")]
	public TemporalAntialiasing get_temporalAntialiasing() { }

	[Address(RVA = "0x17CE128", Offset = "0x17CE128", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000190")]
	public Dictionary<String, Object> get_userData() { }

	[Address(RVA = "0x17CE148", Offset = "0x17CE148", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000194")]
	public int get_width() { }

	[Address(RVA = "0x17CE178", Offset = "0x17CE178", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600019A")]
	public int get_xrActiveEye() { }

	[Address(RVA = "0x17CE250", Offset = "0x17CE250", Length = "0x1D4")]
	[Token(Token = "0x60001AE")]
	internal RenderTextureDescriptor GetDescriptor(int depthBufferBits = 0, RenderTextureFormat colorFormat = 7, RenderTextureReadWrite readWrite = 0) { }

	[Address(RVA = "0x17C5D5C", Offset = "0x17C5D5C", Length = "0xCC")]
	[Token(Token = "0x60001AF")]
	public void GetScreenSpaceTemporaryRT(CommandBuffer cmd, int nameID, int depthBufferBits = 0, RenderTextureFormat colorFormat = 7, RenderTextureReadWrite readWrite = 0, FilterMode filter = 1, int widthOverride = 0, int heightOverride = 0) { }

	[Address(RVA = "0x17CE424", Offset = "0x17CE424", Length = "0x78")]
	[Token(Token = "0x60001B0")]
	public RenderTexture GetScreenSpaceTemporaryRT(int depthBufferBits = 0, RenderTextureFormat colorFormat = 7, RenderTextureReadWrite readWrite = 0, int widthOverride = 0, int heightOverride = 0) { }

	[Address(RVA = "0x17CE1F8", Offset = "0x17CE1F8", Length = "0x20")]
	[Token(Token = "0x60001AC")]
	public bool IsDebugOverlayEnabled(DebugOverlay overlay) { }

	[Address(RVA = "0x17C50E0", Offset = "0x17C50E0", Length = "0x34")]
	[Token(Token = "0x60001AB")]
	public bool IsTemporalAntialiasingActive() { }

	[Address(RVA = "0x17CE218", Offset = "0x17CE218", Length = "0x38")]
	[Token(Token = "0x60001AD")]
	public void PushDebugOverlay(CommandBuffer cmd, RenderTargetIdentifier source, PropertySheet sheet, int pass) { }

	[Address(RVA = "0x17C5E4C", Offset = "0x17C5E4C", Length = "0x17C")]
	[Token(Token = "0x60001AA")]
	public void Reset() { }

	[Address(RVA = "0x17CE1E0", Offset = "0x17CE1E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001A7")]
	internal void set_antialiasing(Antialiasing value) { }

	[Address(RVA = "0x17C5FC8", Offset = "0x17C5FC8", Length = "0x5C")]
	[Token(Token = "0x6000181")]
	public void set_camera(Camera value) { }

	[Address(RVA = "0x17CE088", Offset = "0x17CE088", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000183")]
	public void set_command(CommandBuffer value) { }

	[Address(RVA = "0x17CE140", Offset = "0x17CE140", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000193")]
	internal void set_debugLayer(PostProcessDebugLayer value) { }

	[Address(RVA = "0x17CE0D0", Offset = "0x17CE0D0", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6000187")]
	public void set_destination(RenderTargetIdentifier value) { }

	[Address(RVA = "0x17CE100", Offset = "0x17CE100", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600018B")]
	public void set_flip(bool value) { }

	[Address(RVA = "0x17CE160", Offset = "0x17CE160", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000197")]
	private void set_height(int value) { }

	[Address(RVA = "0x17CE1D0", Offset = "0x17CE1D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001A5")]
	internal void set_isSceneView(bool value) { }

	[Address(RVA = "0x17CE190", Offset = "0x17CE190", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600019D")]
	private void set_numberOfEyes(int value) { }

	[Address(RVA = "0x17CE120", Offset = "0x17CE120", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600018F")]
	internal void set_propertySheets(PropertySheetFactory value) { }

	[Address(RVA = "0x17CE110", Offset = "0x17CE110", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600018D")]
	internal void set_resources(PostProcessResources value) { }

	[Address(RVA = "0x17CE1C0", Offset = "0x17CE1C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001A3")]
	private void set_screenHeight(int value) { }

	[Address(RVA = "0x17CE1B0", Offset = "0x17CE1B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001A1")]
	private void set_screenWidth(int value) { }

	[Address(RVA = "0x17CE0A4", Offset = "0x17CE0A4", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6000185")]
	public void set_source(RenderTargetIdentifier value) { }

	[Address(RVA = "0x17CE0F0", Offset = "0x17CE0F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000189")]
	public void set_sourceFormat(RenderTextureFormat value) { }

	[Address(RVA = "0x17CE170", Offset = "0x17CE170", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000199")]
	private void set_stereoActive(bool value) { }

	[Address(RVA = "0x17CE1A0", Offset = "0x17CE1A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600019F")]
	private void set_stereoRenderingMode(StereoRenderingMode value) { }

	[Address(RVA = "0x17CE1F0", Offset = "0x17CE1F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001A9")]
	internal void set_temporalAntialiasing(TemporalAntialiasing value) { }

	[Address(RVA = "0x17CE130", Offset = "0x17CE130", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000191")]
	private void set_userData(Dictionary<String, Object> value) { }

	[Address(RVA = "0x17CE150", Offset = "0x17CE150", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000195")]
	private void set_width(int value) { }

	[Address(RVA = "0x17CE180", Offset = "0x17CE180", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600019B")]
	public void set_xrActiveEye(int value) { }

	[Address(RVA = "0x17C6274", Offset = "0x17C6274", Length = "0x4")]
	[Token(Token = "0x60001B1")]
	public void UpdateSinglePassStereoState(bool isTAAEnabled, bool isAOEnabled, bool isSSREnabled) { }

}

