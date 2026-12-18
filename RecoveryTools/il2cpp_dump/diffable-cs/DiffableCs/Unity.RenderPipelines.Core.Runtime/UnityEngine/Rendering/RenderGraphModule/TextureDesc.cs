namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x2000274")]
public struct TextureDesc
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000ADF")]
	public TextureSizeMode sizeMode; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000AE0")]
	public int width; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000AE1")]
	public int height; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000AE2")]
	public int slices; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AE3")]
	public Vector2 scale; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AE4")]
	public ScaleFunc func; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AE5")]
	public GraphicsFormat format; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000AE6")]
	public FilterMode filterMode; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AE7")]
	public TextureWrapMode wrapMode; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000AE8")]
	public TextureDimension dimension; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000AE9")]
	public bool enableRandomWrite; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x4000AEA")]
	public bool useMipMap; //Field offset: 0x31
	[FieldOffset(Offset = "0x32")]
	[Token(Token = "0x4000AEB")]
	public bool autoGenerateMips; //Field offset: 0x32
	[FieldOffset(Offset = "0x33")]
	[Token(Token = "0x4000AEC")]
	public bool isShadowMap; //Field offset: 0x33
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000AED")]
	public int anisoLevel; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000AEE")]
	public float mipMapBias; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000AEF")]
	public MSAASamples msaaSamples; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000AF0")]
	public bool bindTextureMS; //Field offset: 0x40
	[FieldOffset(Offset = "0x41")]
	[Token(Token = "0x4000AF1")]
	public bool useDynamicScale; //Field offset: 0x41
	[FieldOffset(Offset = "0x42")]
	[Token(Token = "0x4000AF2")]
	public bool useDynamicScaleExplicit; //Field offset: 0x42
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000AF3")]
	public RenderTextureMemoryless memoryless; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000AF4")]
	public VRTextureUsage vrUsage; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000AF5")]
	public string name; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000AF6")]
	public FastMemoryDesc fastMemoryDesc; //Field offset: 0x58
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000AF7")]
	public bool fallBackToBlackTexture; //Field offset: 0x64
	[FieldOffset(Offset = "0x65")]
	[Token(Token = "0x4000AF8")]
	public bool disableFallBackToImportedTexture; //Field offset: 0x65
	[FieldOffset(Offset = "0x66")]
	[Token(Token = "0x4000AF9")]
	public bool clearBuffer; //Field offset: 0x66
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000AFA")]
	public Color clearColor; //Field offset: 0x68
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000AFB")]
	public bool discardBuffer; //Field offset: 0x78

	[Token(Token = "0x17000228")]
	public GraphicsFormat colorFormat
	{
		[Address(RVA = "0x19790A4", Offset = "0x19790A4", Length = "0x70")]
		[Token(Token = "0x600114F")]
		 get { } //Length: 112
		[Address(RVA = "0x1979114", Offset = "0x1979114", Length = "0x8")]
		[Token(Token = "0x6001150")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000227")]
	public DepthBits depthBufferBits
	{
		[Address(RVA = "0x1978FB4", Offset = "0x1978FB4", Length = "0x5C")]
		[Token(Token = "0x600114D")]
		 get { } //Length: 92
		[Address(RVA = "0x1979010", Offset = "0x1979010", Length = "0x94")]
		[Token(Token = "0x600114E")]
		 set { } //Length: 148
	}

	[Address(RVA = "0x19791E8", Offset = "0x19791E8", Length = "0x2C")]
	[Token(Token = "0x6001152")]
	public TextureDesc(int width, int height, bool dynamicResolution = false, bool xrReady = false) { }

	[Address(RVA = "0x1979214", Offset = "0x1979214", Length = "0x30")]
	[Token(Token = "0x6001153")]
	public TextureDesc(Vector2 scale, bool dynamicResolution = false, bool xrReady = false) { }

	[Address(RVA = "0x1979244", Offset = "0x1979244", Length = "0x38")]
	[Token(Token = "0x6001154")]
	public TextureDesc(ScaleFunc func, bool dynamicResolution = false, bool xrReady = false) { }

	[Address(RVA = "0x197927C", Offset = "0x197927C", Length = "0x8")]
	[Token(Token = "0x6001155")]
	public TextureDesc(TextureDesc input) { }

	[Address(RVA = "0x1979284", Offset = "0x1979284", Length = "0x174")]
	[Token(Token = "0x6001156")]
	public TextureDesc(RenderTextureDescriptor input) { }

	[Address(RVA = "0x1974DB8", Offset = "0x1974DB8", Length = "0xD4")]
	[Token(Token = "0x6001157")]
	public TextureDesc(RenderTexture input) { }

	[Address(RVA = "0x19759E0", Offset = "0x19759E0", Length = "0xFC")]
	[Token(Token = "0x6001159")]
	public Vector2Int CalculateFinalDimensions() { }

	[Address(RVA = "0x19790A4", Offset = "0x19790A4", Length = "0x70")]
	[Token(Token = "0x600114F")]
	public GraphicsFormat get_colorFormat() { }

	[Address(RVA = "0x1978FB4", Offset = "0x1978FB4", Length = "0x5C")]
	[Token(Token = "0x600114D")]
	public DepthBits get_depthBufferBits() { }

	[Address(RVA = "0x19793F8", Offset = "0x19793F8", Length = "0x1E4")]
	[Token(Token = "0x6001158")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x197911C", Offset = "0x197911C", Length = "0xCC")]
	[Token(Token = "0x6001151")]
	private void InitDefaultValues(bool dynamicResolution, bool xrReady) { }

	[Address(RVA = "0x1979114", Offset = "0x1979114", Length = "0x8")]
	[Token(Token = "0x6001150")]
	public void set_colorFormat(GraphicsFormat value) { }

	[Address(RVA = "0x1979010", Offset = "0x1979010", Length = "0x94")]
	[Token(Token = "0x600114E")]
	public void set_depthBufferBits(DepthBits value) { }

}

