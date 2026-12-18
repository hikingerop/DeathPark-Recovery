namespace UnityEngine.Rendering;

[Token(Token = "0x2000197")]
public struct RTHandleAllocInfo
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40007CD")]
	private int <slices>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40007CE")]
	private GraphicsFormat <format>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40007CF")]
	private FilterMode <filterMode>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40007D0")]
	private TextureWrapMode <wrapModeU>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007D1")]
	private TextureWrapMode <wrapModeV>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40007D2")]
	private TextureWrapMode <wrapModeW>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007D3")]
	private TextureDimension <dimension>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40007D4")]
	private bool <enableRandomWrite>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1D")]
	[Token(Token = "0x40007D5")]
	private bool <useMipMap>k__BackingField; //Field offset: 0x1D
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1E")]
	[Token(Token = "0x40007D6")]
	private bool <autoGenerateMips>k__BackingField; //Field offset: 0x1E
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007D7")]
	private int <anisoLevel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40007D8")]
	private float <mipMapBias>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007D9")]
	private MSAASamples <msaaSamples>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40007DA")]
	private bool <bindTextureMS>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x2D")]
	[Token(Token = "0x40007DB")]
	private bool <useDynamicScale>k__BackingField; //Field offset: 0x2D
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007DC")]
	private RenderTextureMemoryless <memoryless>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40007DD")]
	private VRTextureUsage <vrUsage>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40007DE")]
	private string <name>k__BackingField; //Field offset: 0x38

	[Token(Token = "0x17000172")]
	public int anisoLevel
	{
		[Address(RVA = "0x193C9DC", Offset = "0x193C9DC", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B6E")]
		 get { } //Length: 8
		[Address(RVA = "0x193C9E4", Offset = "0x193C9E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B6F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000171")]
	public bool autoGenerateMips
	{
		[Address(RVA = "0x193C9CC", Offset = "0x193C9CC", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B6C")]
		 get { } //Length: 8
		[Address(RVA = "0x193C9D4", Offset = "0x193C9D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B6D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000175")]
	public bool bindTextureMS
	{
		[Address(RVA = "0x193CA0C", Offset = "0x193CA0C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B74")]
		 get { } //Length: 8
		[Address(RVA = "0x193CA14", Offset = "0x193CA14", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B75")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700016E")]
	public TextureDimension dimension
	{
		[Address(RVA = "0x193C99C", Offset = "0x193C99C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B66")]
		 get { } //Length: 8
		[Address(RVA = "0x193C9A4", Offset = "0x193C9A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B67")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700016F")]
	public bool enableRandomWrite
	{
		[Address(RVA = "0x193C9AC", Offset = "0x193C9AC", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B68")]
		 get { } //Length: 8
		[Address(RVA = "0x193C9B4", Offset = "0x193C9B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B69")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700016A")]
	public FilterMode filterMode
	{
		[Address(RVA = "0x193C95C", Offset = "0x193C95C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B5E")]
		 get { } //Length: 8
		[Address(RVA = "0x193C964", Offset = "0x193C964", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B5F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000169")]
	public GraphicsFormat format
	{
		[Address(RVA = "0x193C94C", Offset = "0x193C94C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B5C")]
		 get { } //Length: 8
		[Address(RVA = "0x193C954", Offset = "0x193C954", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B5D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000177")]
	public RenderTextureMemoryless memoryless
	{
		[Address(RVA = "0x193CA2C", Offset = "0x193CA2C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B78")]
		 get { } //Length: 8
		[Address(RVA = "0x193CA34", Offset = "0x193CA34", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B79")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000173")]
	public float mipMapBias
	{
		[Address(RVA = "0x193C9EC", Offset = "0x193C9EC", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B70")]
		 get { } //Length: 8
		[Address(RVA = "0x193C9F4", Offset = "0x193C9F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B71")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000174")]
	public MSAASamples msaaSamples
	{
		[Address(RVA = "0x193C9FC", Offset = "0x193C9FC", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B72")]
		 get { } //Length: 8
		[Address(RVA = "0x193CA04", Offset = "0x193CA04", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B73")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000179")]
	public string name
	{
		[Address(RVA = "0x193CA4C", Offset = "0x193CA4C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B7C")]
		 get { } //Length: 8
		[Address(RVA = "0x193CA54", Offset = "0x193CA54", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B7D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000168")]
	public int slices
	{
		[Address(RVA = "0x193C93C", Offset = "0x193C93C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B5A")]
		 get { } //Length: 8
		[Address(RVA = "0x193C944", Offset = "0x193C944", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B5B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000176")]
	public bool useDynamicScale
	{
		[Address(RVA = "0x193CA1C", Offset = "0x193CA1C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B76")]
		 get { } //Length: 8
		[Address(RVA = "0x193CA24", Offset = "0x193CA24", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B77")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000170")]
	public bool useMipMap
	{
		[Address(RVA = "0x193C9BC", Offset = "0x193C9BC", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B6A")]
		 get { } //Length: 8
		[Address(RVA = "0x193C9C4", Offset = "0x193C9C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B6B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000178")]
	public VRTextureUsage vrUsage
	{
		[Address(RVA = "0x193CA3C", Offset = "0x193CA3C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B7A")]
		 get { } //Length: 8
		[Address(RVA = "0x193CA44", Offset = "0x193CA44", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B7B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700016B")]
	public TextureWrapMode wrapModeU
	{
		[Address(RVA = "0x193C96C", Offset = "0x193C96C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B60")]
		 get { } //Length: 8
		[Address(RVA = "0x193C974", Offset = "0x193C974", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B61")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700016C")]
	public TextureWrapMode wrapModeV
	{
		[Address(RVA = "0x193C97C", Offset = "0x193C97C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B62")]
		 get { } //Length: 8
		[Address(RVA = "0x193C984", Offset = "0x193C984", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B63")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700016D")]
	public TextureWrapMode wrapModeW
	{
		[Address(RVA = "0x193C98C", Offset = "0x193C98C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000B64")]
		 get { } //Length: 8
		[Address(RVA = "0x193C994", Offset = "0x193C994", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B65")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x193CA5C", Offset = "0x193CA5C", Length = "0x38")]
	[Token(Token = "0x6000B7E")]
	public RTHandleAllocInfo(string name = "") { }

	[Address(RVA = "0x193C9DC", Offset = "0x193C9DC", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B6E")]
	public int get_anisoLevel() { }

	[Address(RVA = "0x193C9CC", Offset = "0x193C9CC", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B6C")]
	public bool get_autoGenerateMips() { }

	[Address(RVA = "0x193CA0C", Offset = "0x193CA0C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B74")]
	public bool get_bindTextureMS() { }

	[Address(RVA = "0x193C99C", Offset = "0x193C99C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B66")]
	public TextureDimension get_dimension() { }

	[Address(RVA = "0x193C9AC", Offset = "0x193C9AC", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B68")]
	public bool get_enableRandomWrite() { }

	[Address(RVA = "0x193C95C", Offset = "0x193C95C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B5E")]
	public FilterMode get_filterMode() { }

	[Address(RVA = "0x193C94C", Offset = "0x193C94C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B5C")]
	public GraphicsFormat get_format() { }

	[Address(RVA = "0x193CA2C", Offset = "0x193CA2C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B78")]
	public RenderTextureMemoryless get_memoryless() { }

	[Address(RVA = "0x193C9EC", Offset = "0x193C9EC", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B70")]
	public float get_mipMapBias() { }

	[Address(RVA = "0x193C9FC", Offset = "0x193C9FC", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B72")]
	public MSAASamples get_msaaSamples() { }

	[Address(RVA = "0x193CA4C", Offset = "0x193CA4C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B7C")]
	public string get_name() { }

	[Address(RVA = "0x193C93C", Offset = "0x193C93C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B5A")]
	public int get_slices() { }

	[Address(RVA = "0x193CA1C", Offset = "0x193CA1C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B76")]
	public bool get_useDynamicScale() { }

	[Address(RVA = "0x193C9BC", Offset = "0x193C9BC", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B6A")]
	public bool get_useMipMap() { }

	[Address(RVA = "0x193CA3C", Offset = "0x193CA3C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B7A")]
	public VRTextureUsage get_vrUsage() { }

	[Address(RVA = "0x193C96C", Offset = "0x193C96C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B60")]
	public TextureWrapMode get_wrapModeU() { }

	[Address(RVA = "0x193C97C", Offset = "0x193C97C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B62")]
	public TextureWrapMode get_wrapModeV() { }

	[Address(RVA = "0x193C98C", Offset = "0x193C98C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000B64")]
	public TextureWrapMode get_wrapModeW() { }

	[Address(RVA = "0x193C9E4", Offset = "0x193C9E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B6F")]
	public void set_anisoLevel(int value) { }

	[Address(RVA = "0x193C9D4", Offset = "0x193C9D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B6D")]
	public void set_autoGenerateMips(bool value) { }

	[Address(RVA = "0x193CA14", Offset = "0x193CA14", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B75")]
	public void set_bindTextureMS(bool value) { }

	[Address(RVA = "0x193C9A4", Offset = "0x193C9A4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B67")]
	public void set_dimension(TextureDimension value) { }

	[Address(RVA = "0x193C9B4", Offset = "0x193C9B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B69")]
	public void set_enableRandomWrite(bool value) { }

	[Address(RVA = "0x193C964", Offset = "0x193C964", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B5F")]
	public void set_filterMode(FilterMode value) { }

	[Address(RVA = "0x193C954", Offset = "0x193C954", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B5D")]
	public void set_format(GraphicsFormat value) { }

	[Address(RVA = "0x193CA34", Offset = "0x193CA34", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B79")]
	public void set_memoryless(RenderTextureMemoryless value) { }

	[Address(RVA = "0x193C9F4", Offset = "0x193C9F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B71")]
	public void set_mipMapBias(float value) { }

	[Address(RVA = "0x193CA04", Offset = "0x193CA04", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B73")]
	public void set_msaaSamples(MSAASamples value) { }

	[Address(RVA = "0x193CA54", Offset = "0x193CA54", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B7D")]
	public void set_name(string value) { }

	[Address(RVA = "0x193C944", Offset = "0x193C944", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B5B")]
	public void set_slices(int value) { }

	[Address(RVA = "0x193CA24", Offset = "0x193CA24", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B77")]
	public void set_useDynamicScale(bool value) { }

	[Address(RVA = "0x193C9C4", Offset = "0x193C9C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B6B")]
	public void set_useMipMap(bool value) { }

	[Address(RVA = "0x193CA44", Offset = "0x193CA44", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B7B")]
	public void set_vrUsage(VRTextureUsage value) { }

	[Address(RVA = "0x193C974", Offset = "0x193C974", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B61")]
	public void set_wrapModeU(TextureWrapMode value) { }

	[Address(RVA = "0x193C984", Offset = "0x193C984", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B63")]
	public void set_wrapModeV(TextureWrapMode value) { }

	[Address(RVA = "0x193C994", Offset = "0x193C994", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B65")]
	public void set_wrapModeW(TextureWrapMode value) { }

}

