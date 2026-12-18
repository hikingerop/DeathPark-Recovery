namespace UnityEngine;

[Token(Token = "0x200010E")]
public struct RenderTextureDescriptor
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400037B")]
	private int <width>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400037C")]
	private int <height>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400037D")]
	private int <msaaSamples>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400037E")]
	private int <volumeDepth>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400037F")]
	private int <mipCount>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000380")]
	private GraphicsFormat _graphicsFormat; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000381")]
	private GraphicsFormat <stencilFormat>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000382")]
	private GraphicsFormat <depthStencilFormat>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000383")]
	private TextureDimension <dimension>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000384")]
	private ShadowSamplingMode <shadowSamplingMode>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000385")]
	private VRTextureUsage <vrUsage>k__BackingField; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000386")]
	private RenderTextureCreationFlags _flags; //Field offset: 0x2C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000387")]
	private RenderTextureMemoryless <memoryless>k__BackingField; //Field offset: 0x30

	[Token(Token = "0x17000147")]
	public bool autoGenerateMips
	{
		[Address(RVA = "0x1A1B7E8", Offset = "0x1A1B7E8", Length = "0xC")]
		[Token(Token = "0x6000723")]
		 get { } //Length: 12
		[Address(RVA = "0x1A1B7F4", Offset = "0x1A1B7F4", Length = "0x20")]
		[Token(Token = "0x6000724")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000149")]
	public bool bindMS
	{
		[Address(RVA = "0x1A1B840", Offset = "0x1A1B840", Length = "0xC")]
		[Token(Token = "0x6000727")]
		 get { } //Length: 12
		[Address(RVA = "0x1A1B84C", Offset = "0x1A1B84C", Length = "0x20")]
		[Token(Token = "0x6000728")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700013F")]
	public RenderTextureFormat colorFormat
	{
		[Address(RVA = "0x1A1AE94", Offset = "0x1A1AE94", Length = "0x7C")]
		[Token(Token = "0x600070B")]
		 get { } //Length: 124
		[Address(RVA = "0x1A1B360", Offset = "0x1A1B360", Length = "0xC0")]
		[Token(Token = "0x600070C")]
		 set { } //Length: 192
	}

	[Token(Token = "0x1700014A")]
	internal bool createdFromScript
	{
		[Address(RVA = "0x1A1AF54", Offset = "0x1A1AF54", Length = "0x20")]
		[Token(Token = "0x6000729")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x17000141")]
	public int depthBufferBits
	{
		[Address(RVA = "0x1A1B47C", Offset = "0x1A1B47C", Length = "0x5C")]
		[Token(Token = "0x600070F")]
		 get { } //Length: 92
		[Address(RVA = "0x1A1B57C", Offset = "0x1A1B57C", Length = "0x2C")]
		[Token(Token = "0x6000710")]
		 set { } //Length: 44
	}

	[Token(Token = "0x1700013E")]
	public GraphicsFormat depthStencilFormat
	{
		[Address(RVA = "0x1A1B350", Offset = "0x1A1B350", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000709")]
		 get { } //Length: 8
		[Address(RVA = "0x1A1B358", Offset = "0x1A1B358", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600070A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000142")]
	public TextureDimension dimension
	{
		[Address(RVA = "0x1A1B5A8", Offset = "0x1A1B5A8", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000711")]
		 get { } //Length: 8
		[Address(RVA = "0x1A1B5B0", Offset = "0x1A1B5B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000712")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000148")]
	public bool enableRandomWrite
	{
		[Address(RVA = "0x1A1B814", Offset = "0x1A1B814", Length = "0xC")]
		[Token(Token = "0x6000725")]
		 get { } //Length: 12
		[Address(RVA = "0x1A1B820", Offset = "0x1A1B820", Length = "0x20")]
		[Token(Token = "0x6000726")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700013C")]
	public GraphicsFormat graphicsFormat
	{
		[Address(RVA = "0x1A1AE8C", Offset = "0x1A1AE8C", Length = "0x8")]
		[Token(Token = "0x6000706")]
		 get { } //Length: 8
		[Address(RVA = "0x1A1B2A4", Offset = "0x1A1B2A4", Length = "0x88")]
		[Token(Token = "0x6000707")]
		 set { } //Length: 136
	}

	[Token(Token = "0x17000138")]
	public int height
	{
		[Address(RVA = "0x1A1B26C", Offset = "0x1A1B26C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60006FF")]
		 get { } //Length: 8
		[Address(RVA = "0x1A1B274", Offset = "0x1A1B274", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000700")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000145")]
	public RenderTextureMemoryless memoryless
	{
		[Address(RVA = "0x1A1B5D8", Offset = "0x1A1B5D8", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000717")]
		 get { } //Length: 8
		[Address(RVA = "0x1A1B5E0", Offset = "0x1A1B5E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000718")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700013B")]
	public int mipCount
	{
		[Address(RVA = "0x1A1B29C", Offset = "0x1A1B29C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000705")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000139")]
	public int msaaSamples
	{
		[Address(RVA = "0x1A1B27C", Offset = "0x1A1B27C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000701")]
		 get { } //Length: 8
		[Address(RVA = "0x1A1B284", Offset = "0x1A1B284", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000702")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000143")]
	public ShadowSamplingMode shadowSamplingMode
	{
		[Address(RVA = "0x1A1B5B8", Offset = "0x1A1B5B8", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000713")]
		 get { } //Length: 8
		[Address(RVA = "0x1A1B5C0", Offset = "0x1A1B5C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000714")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000140")]
	public bool sRGB
	{
		[Address(RVA = "0x1A1B420", Offset = "0x1A1B420", Length = "0x5C")]
		[Token(Token = "0x600070D")]
		 get { } //Length: 92
		[Address(RVA = "0x1A1B4D8", Offset = "0x1A1B4D8", Length = "0xA4")]
		[Token(Token = "0x600070E")]
		 set { } //Length: 164
	}

	[Token(Token = "0x1700013D")]
	public GraphicsFormat stencilFormat
	{
		[Address(RVA = "0x1A1B348", Offset = "0x1A1B348", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000708")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700014B")]
	public bool useDynamicScale
	{
		[Address(RVA = "0x1A1B86C", Offset = "0x1A1B86C", Length = "0xC")]
		[Token(Token = "0x600072A")]
		 get { } //Length: 12
		[Address(RVA = "0x1A1B0E4", Offset = "0x1A1B0E4", Length = "0x20")]
		[Token(Token = "0x600072B")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700014C")]
	public bool useDynamicScaleExplicit
	{
		[Address(RVA = "0x1A1B878", Offset = "0x1A1B878", Length = "0xC")]
		[Token(Token = "0x600072C")]
		 get { } //Length: 12
		[Address(RVA = "0x1A1B884", Offset = "0x1A1B884", Length = "0x20")]
		[Token(Token = "0x600072D")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000146")]
	public bool useMipMap
	{
		[Address(RVA = "0x1A1B7CC", Offset = "0x1A1B7CC", Length = "0xC")]
		[Token(Token = "0x6000721")]
		 get { } //Length: 12
		[Address(RVA = "0x1A1B7D8", Offset = "0x1A1B7D8", Length = "0x10")]
		[Token(Token = "0x6000722")]
		 set { } //Length: 16
	}

	[Token(Token = "0x1700013A")]
	public int volumeDepth
	{
		[Address(RVA = "0x1A1B28C", Offset = "0x1A1B28C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000703")]
		 get { } //Length: 8
		[Address(RVA = "0x1A1B294", Offset = "0x1A1B294", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000704")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000144")]
	public VRTextureUsage vrUsage
	{
		[Address(RVA = "0x1A1B5C8", Offset = "0x1A1B5C8", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000715")]
		 get { } //Length: 8
		[Address(RVA = "0x1A1B5D0", Offset = "0x1A1B5D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000716")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000137")]
	public int width
	{
		[Address(RVA = "0x1A1B25C", Offset = "0x1A1B25C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60006FD")]
		 get { } //Length: 8
		[Address(RVA = "0x1A1B264", Offset = "0x1A1B264", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60006FE")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A1B76C", Offset = "0x1A1B76C", Length = "0x60")]
	[ExcludeFromDocs]
	[Token(Token = "0x600071F")]
	public RenderTextureDescriptor(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat, int mipCount) { }

	[Address(RVA = "0x1A1B5FC", Offset = "0x1A1B5FC", Length = "0x94")]
	[ExcludeFromDocs]
	[Token(Token = "0x600071B")]
	public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits) { }

	[Address(RVA = "0x1A1B690", Offset = "0x1A1B690", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x600071C")]
	public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits, int mipCount) { }

	[Address(RVA = "0x1A1B698", Offset = "0x1A1B698", Length = "0xD4")]
	[Token(Token = "0x600071D")]
	public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits, int mipCount, RenderTextureReadWrite readWrite) { }

	[Address(RVA = "0x1A1B5E8", Offset = "0x1A1B5E8", Length = "0xC")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000719")]
	public RenderTextureDescriptor(int width, int height) { }

	[Address(RVA = "0x1A1B024", Offset = "0x1A1B024", Length = "0xC0")]
	[ExcludeFromDocs]
	[Token(Token = "0x600071E")]
	public RenderTextureDescriptor(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat) { }

	[Address(RVA = "0x1A1B5F4", Offset = "0x1A1B5F4", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x600071A")]
	public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat) { }

	[Address(RVA = "0x1A1B7E8", Offset = "0x1A1B7E8", Length = "0xC")]
	[Token(Token = "0x6000723")]
	public bool get_autoGenerateMips() { }

	[Address(RVA = "0x1A1B840", Offset = "0x1A1B840", Length = "0xC")]
	[Token(Token = "0x6000727")]
	public bool get_bindMS() { }

	[Address(RVA = "0x1A1AE94", Offset = "0x1A1AE94", Length = "0x7C")]
	[Token(Token = "0x600070B")]
	public RenderTextureFormat get_colorFormat() { }

	[Address(RVA = "0x1A1B47C", Offset = "0x1A1B47C", Length = "0x5C")]
	[Token(Token = "0x600070F")]
	public int get_depthBufferBits() { }

	[Address(RVA = "0x1A1B350", Offset = "0x1A1B350", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000709")]
	public GraphicsFormat get_depthStencilFormat() { }

	[Address(RVA = "0x1A1B5A8", Offset = "0x1A1B5A8", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000711")]
	public TextureDimension get_dimension() { }

	[Address(RVA = "0x1A1B814", Offset = "0x1A1B814", Length = "0xC")]
	[Token(Token = "0x6000725")]
	public bool get_enableRandomWrite() { }

	[Address(RVA = "0x1A1AE8C", Offset = "0x1A1AE8C", Length = "0x8")]
	[Token(Token = "0x6000706")]
	public GraphicsFormat get_graphicsFormat() { }

	[Address(RVA = "0x1A1B26C", Offset = "0x1A1B26C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60006FF")]
	public int get_height() { }

	[Address(RVA = "0x1A1B5D8", Offset = "0x1A1B5D8", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000717")]
	public RenderTextureMemoryless get_memoryless() { }

	[Address(RVA = "0x1A1B27C", Offset = "0x1A1B27C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000701")]
	public int get_msaaSamples() { }

	[Address(RVA = "0x1A1B5B8", Offset = "0x1A1B5B8", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000713")]
	public ShadowSamplingMode get_shadowSamplingMode() { }

	[Address(RVA = "0x1A1B420", Offset = "0x1A1B420", Length = "0x5C")]
	[Token(Token = "0x600070D")]
	public bool get_sRGB() { }

	[Address(RVA = "0x1A1B86C", Offset = "0x1A1B86C", Length = "0xC")]
	[Token(Token = "0x600072A")]
	public bool get_useDynamicScale() { }

	[Address(RVA = "0x1A1B878", Offset = "0x1A1B878", Length = "0xC")]
	[Token(Token = "0x600072C")]
	public bool get_useDynamicScaleExplicit() { }

	[Address(RVA = "0x1A1B7CC", Offset = "0x1A1B7CC", Length = "0xC")]
	[Token(Token = "0x6000721")]
	public bool get_useMipMap() { }

	[Address(RVA = "0x1A1B28C", Offset = "0x1A1B28C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000703")]
	public int get_volumeDepth() { }

	[Address(RVA = "0x1A1B5C8", Offset = "0x1A1B5C8", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000715")]
	public VRTextureUsage get_vrUsage() { }

	[Address(RVA = "0x1A1B25C", Offset = "0x1A1B25C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60006FD")]
	public int get_width() { }

	[Address(RVA = "0x1A1B7F4", Offset = "0x1A1B7F4", Length = "0x20")]
	[Token(Token = "0x6000724")]
	public void set_autoGenerateMips(bool value) { }

	[Address(RVA = "0x1A1B84C", Offset = "0x1A1B84C", Length = "0x20")]
	[Token(Token = "0x6000728")]
	public void set_bindMS(bool value) { }

	[Address(RVA = "0x1A1B360", Offset = "0x1A1B360", Length = "0xC0")]
	[Token(Token = "0x600070C")]
	public void set_colorFormat(RenderTextureFormat value) { }

	[Address(RVA = "0x1A1AF54", Offset = "0x1A1AF54", Length = "0x20")]
	[Token(Token = "0x6000729")]
	internal void set_createdFromScript(bool value) { }

	[Address(RVA = "0x1A1B57C", Offset = "0x1A1B57C", Length = "0x2C")]
	[Token(Token = "0x6000710")]
	public void set_depthBufferBits(int value) { }

	[Address(RVA = "0x1A1B358", Offset = "0x1A1B358", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600070A")]
	public void set_depthStencilFormat(GraphicsFormat value) { }

	[Address(RVA = "0x1A1B5B0", Offset = "0x1A1B5B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000712")]
	public void set_dimension(TextureDimension value) { }

	[Address(RVA = "0x1A1B820", Offset = "0x1A1B820", Length = "0x20")]
	[Token(Token = "0x6000726")]
	public void set_enableRandomWrite(bool value) { }

	[Address(RVA = "0x1A1B2A4", Offset = "0x1A1B2A4", Length = "0x88")]
	[Token(Token = "0x6000707")]
	public void set_graphicsFormat(GraphicsFormat value) { }

	[Address(RVA = "0x1A1B274", Offset = "0x1A1B274", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000700")]
	public void set_height(int value) { }

	[Address(RVA = "0x1A1B5E0", Offset = "0x1A1B5E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000718")]
	public void set_memoryless(RenderTextureMemoryless value) { }

	[Address(RVA = "0x1A1B29C", Offset = "0x1A1B29C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000705")]
	public void set_mipCount(int value) { }

	[Address(RVA = "0x1A1B284", Offset = "0x1A1B284", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000702")]
	public void set_msaaSamples(int value) { }

	[Address(RVA = "0x1A1B5C0", Offset = "0x1A1B5C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000714")]
	public void set_shadowSamplingMode(ShadowSamplingMode value) { }

	[Address(RVA = "0x1A1B4D8", Offset = "0x1A1B4D8", Length = "0xA4")]
	[Token(Token = "0x600070E")]
	public void set_sRGB(bool value) { }

	[Address(RVA = "0x1A1B348", Offset = "0x1A1B348", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000708")]
	public void set_stencilFormat(GraphicsFormat value) { }

	[Address(RVA = "0x1A1B0E4", Offset = "0x1A1B0E4", Length = "0x20")]
	[Token(Token = "0x600072B")]
	public void set_useDynamicScale(bool value) { }

	[Address(RVA = "0x1A1B884", Offset = "0x1A1B884", Length = "0x20")]
	[Token(Token = "0x600072D")]
	public void set_useDynamicScaleExplicit(bool value) { }

	[Address(RVA = "0x1A1B7D8", Offset = "0x1A1B7D8", Length = "0x10")]
	[Token(Token = "0x6000722")]
	public void set_useMipMap(bool value) { }

	[Address(RVA = "0x1A1B294", Offset = "0x1A1B294", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000704")]
	public void set_volumeDepth(int value) { }

	[Address(RVA = "0x1A1B5D0", Offset = "0x1A1B5D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000716")]
	public void set_vrUsage(VRTextureUsage value) { }

	[Address(RVA = "0x1A1B264", Offset = "0x1A1B264", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60006FE")]
	public void set_width(int value) { }

	[Address(RVA = "0x1A1B32C", Offset = "0x1A1B32C", Length = "0x1C")]
	[Token(Token = "0x6000720")]
	private void SetOrClearRenderTextureCreationFlag(bool value, RenderTextureCreationFlags flag) { }

}

