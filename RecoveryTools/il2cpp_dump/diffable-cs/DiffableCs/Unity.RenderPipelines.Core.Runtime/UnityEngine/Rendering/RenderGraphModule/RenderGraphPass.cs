namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("RenderPass: {name} (Index:{index} Async:{enableAsyncCompute})")]
[Token(Token = "0x200024E")]
internal abstract class RenderGraphPass
{
	[Token(Token = "0x200024F")]
	internal struct RandomWriteResourceInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A6B")]
		public ResourceHandle h; //Field offset: 0x0
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000A6C")]
		public bool preserveCounterValue; //Field offset: 0xC

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A53")]
	private string <name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A54")]
	private int <index>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000A55")]
	private RenderGraphPassType <type>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A56")]
	private ProfilingSampler <customSampler>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A57")]
	private bool <enableAsyncCompute>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000A58")]
	private bool <allowPassCulling>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	[FieldOffset(Offset = "0x2A")]
	[Token(Token = "0x4000A59")]
	private bool <allowGlobalState>k__BackingField; //Field offset: 0x2A
	[CompilerGenerated]
	[FieldOffset(Offset = "0x2B")]
	[Token(Token = "0x4000A5A")]
	private bool <enableFoveatedRasterization>k__BackingField; //Field offset: 0x2B
	[CompilerGenerated]
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000A5B")]
	private TextureAccess <depthAccess>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000A5C")]
	private TextureAccess[] <colorBufferAccess>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000A5D")]
	private int <colorBufferMaxIndex>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000A5E")]
	private TextureAccess[] <fragmentInputAccess>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000A5F")]
	private int <fragmentInputMaxIndex>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000A60")]
	private RandomWriteResourceInfo[] <randomAccessResource>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000A61")]
	private int <randomAccessResourceMaxIndex>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000A62")]
	private bool <generateDebugData>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	[FieldOffset(Offset = "0x75")]
	[Token(Token = "0x4000A63")]
	private bool <allowRendererListCulling>k__BackingField; //Field offset: 0x75
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000A64")]
	public List<ResourceHandle>[] resourceReadLists; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000A65")]
	public List<ResourceHandle>[] resourceWriteLists; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000A66")]
	public List<ResourceHandle>[] transientResourceList; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000A67")]
	public List<RendererListHandle> usedRendererListList; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000A68")]
	public List<ValueTuple`2<TextureHandle, Int32>> setGlobalsList; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000A69")]
	public bool useAllGlobalTextures; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000A6A")]
	public List<ResourceHandle> implicitReadsList; //Field offset: 0xA8

	[Token(Token = "0x17000212")]
	public bool allowGlobalState
	{
		[Address(RVA = "0x196E91C", Offset = "0x196E91C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001030")]
		 get { } //Length: 8
		[Address(RVA = "0x196E924", Offset = "0x196E924", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001031")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000211")]
	public bool allowPassCulling
	{
		[Address(RVA = "0x196E90C", Offset = "0x196E90C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600102E")]
		 get { } //Length: 8
		[Address(RVA = "0x196E914", Offset = "0x196E914", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600102F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700021C")]
	public bool allowRendererListCulling
	{
		[Address(RVA = "0x196E9DC", Offset = "0x196E9DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001044")]
		 get { } //Length: 8
		[Address(RVA = "0x196E9E4", Offset = "0x196E9E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001045")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000215")]
	public TextureAccess[] colorBufferAccess
	{
		[Address(RVA = "0x196E96C", Offset = "0x196E96C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001036")]
		 get { } //Length: 8
		[Address(RVA = "0x196E974", Offset = "0x196E974", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001037")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000216")]
	public int colorBufferMaxIndex
	{
		[Address(RVA = "0x196E97C", Offset = "0x196E97C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001038")]
		 get { } //Length: 8
		[Address(RVA = "0x196E984", Offset = "0x196E984", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001039")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700020F")]
	public ProfilingSampler customSampler
	{
		[Address(RVA = "0x196E8EC", Offset = "0x196E8EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600102A")]
		 get { } //Length: 8
		[Address(RVA = "0x196E8F4", Offset = "0x196E8F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600102B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000214")]
	public TextureAccess depthAccess
	{
		[Address(RVA = "0x196E93C", Offset = "0x196E93C", Length = "0x14")]
		[CompilerGenerated]
		[Token(Token = "0x6001034")]
		 get { } //Length: 20
		[Address(RVA = "0x196E950", Offset = "0x196E950", Length = "0x1C")]
		[CompilerGenerated]
		[Token(Token = "0x6001035")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000210")]
	public bool enableAsyncCompute
	{
		[Address(RVA = "0x196E8FC", Offset = "0x196E8FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600102C")]
		 get { } //Length: 8
		[Address(RVA = "0x196E904", Offset = "0x196E904", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600102D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000213")]
	public bool enableFoveatedRasterization
	{
		[Address(RVA = "0x196E92C", Offset = "0x196E92C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001032")]
		 get { } //Length: 8
		[Address(RVA = "0x196E934", Offset = "0x196E934", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001033")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000217")]
	public TextureAccess[] fragmentInputAccess
	{
		[Address(RVA = "0x196E98C", Offset = "0x196E98C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600103A")]
		 get { } //Length: 8
		[Address(RVA = "0x196E994", Offset = "0x196E994", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600103B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000218")]
	public int fragmentInputMaxIndex
	{
		[Address(RVA = "0x196E99C", Offset = "0x196E99C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600103C")]
		 get { } //Length: 8
		[Address(RVA = "0x196E9A4", Offset = "0x196E9A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600103D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700021B")]
	public bool generateDebugData
	{
		[Address(RVA = "0x196E9CC", Offset = "0x196E9CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001042")]
		 get { } //Length: 8
		[Address(RVA = "0x196E9D4", Offset = "0x196E9D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001043")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700020D")]
	public int index
	{
		[Address(RVA = "0x196E8CC", Offset = "0x196E8CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001026")]
		 get { } //Length: 8
		[Address(RVA = "0x196E8D4", Offset = "0x196E8D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001027")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700020C")]
	public string name
	{
		[Address(RVA = "0x196E8BC", Offset = "0x196E8BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001024")]
		 get { } //Length: 8
		[Address(RVA = "0x196E8C4", Offset = "0x196E8C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001025")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000219")]
	public RandomWriteResourceInfo[] randomAccessResource
	{
		[Address(RVA = "0x196E9AC", Offset = "0x196E9AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600103E")]
		 get { } //Length: 8
		[Address(RVA = "0x196E9B4", Offset = "0x196E9B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600103F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700021A")]
	public int randomAccessResourceMaxIndex
	{
		[Address(RVA = "0x196E9BC", Offset = "0x196E9BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001040")]
		 get { } //Length: 8
		[Address(RVA = "0x196E9C4", Offset = "0x196E9C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001041")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700020E")]
	public internal RenderGraphPassType type
	{
		[Address(RVA = "0x196E8DC", Offset = "0x196E8DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001028")]
		 get { } //Length: 8
		[Address(RVA = "0x196E8E4", Offset = "0x196E8E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001029")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x196E9EC", Offset = "0x196E9EC", Length = "0x304")]
	[Token(Token = "0x6001046")]
	public RenderGraphPass() { }

	[Address(RVA = "0x196FAA4", Offset = "0x196FAA4", Length = "0xF0")]
	[Token(Token = "0x600104E")]
	public void AddResourceRead(in ResourceHandle res) { }

	[Address(RVA = "0x196F9B4", Offset = "0x196F9B4", Length = "0xF0")]
	[Token(Token = "0x600104D")]
	public void AddResourceWrite(in ResourceHandle res) { }

	[Address(RVA = "0x196FB94", Offset = "0x196FB94", Length = "0xF0")]
	[Token(Token = "0x600104F")]
	public void AddTransientResource(in ResourceHandle res) { }

	[Address(RVA = "0x196FD18", Offset = "0x196FD18", Length = "0x8")]
	[Token(Token = "0x6001055")]
	public void AllowGlobalState(bool value) { }

	[Address(RVA = "0x196FD00", Offset = "0x196FD00", Length = "0x8")]
	[Token(Token = "0x6001052")]
	public void AllowPassCulling(bool value) { }

	[Address(RVA = "0x196FD10", Offset = "0x196FD10", Length = "0x8")]
	[Token(Token = "0x6001054")]
	public void AllowRendererListCulling(bool value) { }

	[Address(RVA = "0x196ECF0", Offset = "0x196ECF0", Length = "0x324")]
	[Token(Token = "0x6001047")]
	public void Clear() { }

	[Address(RVA = "0x1970F5C", Offset = "0x1970F5C", Length = "0x8EC")]
	[Token(Token = "0x600105E")]
	public void ComputeHash(ref HashFNV1A32 generator, RenderGraphResourceRegistry resources) { }

	[Address(RVA = "0x1971848", Offset = "0x1971848", Length = "0xA8")]
	[Token(Token = "0x600105F")]
	private static void ComputeHashForTextureAccess(ref HashFNV1A32 generator, in ResourceHandle handle, in TextureAccess textureAccess) { }

	[Address(RVA = "0x1970758", Offset = "0x1970758", Length = "0x4B4")]
	[Token(Token = "0x600105D")]
	private void ComputeTextureHash(ref HashFNV1A32 generator, in ResourceHandle handle, RenderGraphResourceRegistry resources) { }

	[Address(RVA = "0x196FCF8", Offset = "0x196FCF8", Length = "0x8")]
	[Token(Token = "0x6001051")]
	public void EnableAsyncCompute(bool value) { }

	[Address(RVA = "0x196FD08", Offset = "0x196FD08", Length = "0x8")]
	[Token(Token = "0x6001053")]
	public void EnableFoveatedRasterization(bool value) { }

	[Token(Token = "0x6001020")]
	public abstract void Execute(InternalRenderGraphContext renderGraphContext) { }

	[Address(RVA = "0x196FD20", Offset = "0x196FD20", Length = "0x8")]
	[Token(Token = "0x6001056")]
	public void GenerateDebugData(bool value) { }

	[Address(RVA = "0x196E91C", Offset = "0x196E91C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001030")]
	public bool get_allowGlobalState() { }

	[Address(RVA = "0x196E90C", Offset = "0x196E90C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600102E")]
	public bool get_allowPassCulling() { }

	[Address(RVA = "0x196E9DC", Offset = "0x196E9DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001044")]
	public bool get_allowRendererListCulling() { }

	[Address(RVA = "0x196E96C", Offset = "0x196E96C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001036")]
	public TextureAccess[] get_colorBufferAccess() { }

	[Address(RVA = "0x196E97C", Offset = "0x196E97C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001038")]
	public int get_colorBufferMaxIndex() { }

	[Address(RVA = "0x196E8EC", Offset = "0x196E8EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600102A")]
	public ProfilingSampler get_customSampler() { }

	[Address(RVA = "0x196E93C", Offset = "0x196E93C", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6001034")]
	public TextureAccess get_depthAccess() { }

	[Address(RVA = "0x196E8FC", Offset = "0x196E8FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600102C")]
	public bool get_enableAsyncCompute() { }

	[Address(RVA = "0x196E92C", Offset = "0x196E92C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001032")]
	public bool get_enableFoveatedRasterization() { }

	[Address(RVA = "0x196E98C", Offset = "0x196E98C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600103A")]
	public TextureAccess[] get_fragmentInputAccess() { }

	[Address(RVA = "0x196E99C", Offset = "0x196E99C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600103C")]
	public int get_fragmentInputMaxIndex() { }

	[Address(RVA = "0x196E9CC", Offset = "0x196E9CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001042")]
	public bool get_generateDebugData() { }

	[Address(RVA = "0x196E8CC", Offset = "0x196E8CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001026")]
	public int get_index() { }

	[Address(RVA = "0x196E8BC", Offset = "0x196E8BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001024")]
	public string get_name() { }

	[Address(RVA = "0x196E9AC", Offset = "0x196E9AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600103E")]
	public RandomWriteResourceInfo[] get_randomAccessResource() { }

	[Address(RVA = "0x196E9BC", Offset = "0x196E9BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001040")]
	public int get_randomAccessResourceMaxIndex() { }

	[Address(RVA = "0x196E8DC", Offset = "0x196E8DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001028")]
	public RenderGraphPassType get_type() { }

	[Token(Token = "0x6001023")]
	public abstract int GetRenderFuncHash() { }

	[Address(RVA = "0x196F014", Offset = "0x196F014", Length = "0x1DC")]
	[Token(Token = "0x6001048")]
	public bool HasRenderAttachments() { }

	[Token(Token = "0x6001022")]
	public abstract bool HasRenderFunc() { }

	[Address(RVA = "0x196F754", Offset = "0x196F754", Length = "0x260")]
	[Token(Token = "0x600104C")]
	public bool IsAttachment(in TextureHandle res) { }

	[Address(RVA = "0x196F510", Offset = "0x196F510", Length = "0x244")]
	[Token(Token = "0x600104B")]
	public bool IsRead(in ResourceHandle res) { }

	[Address(RVA = "0x196F1F0", Offset = "0x196F1F0", Length = "0x190")]
	[Token(Token = "0x6001049")]
	public bool IsTransient(in ResourceHandle res) { }

	[Address(RVA = "0x196F380", Offset = "0x196F380", Length = "0x190")]
	[Token(Token = "0x600104A")]
	public bool IsWritten(in ResourceHandle res) { }

	[Token(Token = "0x6001021")]
	public abstract void Release(RenderGraphObjectPool pool) { }

	[Address(RVA = "0x196E924", Offset = "0x196E924", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001031")]
	protected void set_allowGlobalState(bool value) { }

	[Address(RVA = "0x196E914", Offset = "0x196E914", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600102F")]
	protected void set_allowPassCulling(bool value) { }

	[Address(RVA = "0x196E9E4", Offset = "0x196E9E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001045")]
	protected void set_allowRendererListCulling(bool value) { }

	[Address(RVA = "0x196E974", Offset = "0x196E974", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001037")]
	protected void set_colorBufferAccess(TextureAccess[] value) { }

	[Address(RVA = "0x196E984", Offset = "0x196E984", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001039")]
	protected void set_colorBufferMaxIndex(int value) { }

	[Address(RVA = "0x196E8F4", Offset = "0x196E8F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600102B")]
	protected void set_customSampler(ProfilingSampler value) { }

	[Address(RVA = "0x196E950", Offset = "0x196E950", Length = "0x1C")]
	[CompilerGenerated]
	[Token(Token = "0x6001035")]
	protected void set_depthAccess(TextureAccess value) { }

	[Address(RVA = "0x196E904", Offset = "0x196E904", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600102D")]
	protected void set_enableAsyncCompute(bool value) { }

	[Address(RVA = "0x196E934", Offset = "0x196E934", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001033")]
	protected void set_enableFoveatedRasterization(bool value) { }

	[Address(RVA = "0x196E994", Offset = "0x196E994", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600103B")]
	protected void set_fragmentInputAccess(TextureAccess[] value) { }

	[Address(RVA = "0x196E9A4", Offset = "0x196E9A4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600103D")]
	protected void set_fragmentInputMaxIndex(int value) { }

	[Address(RVA = "0x196E9D4", Offset = "0x196E9D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001043")]
	protected void set_generateDebugData(bool value) { }

	[Address(RVA = "0x196E8D4", Offset = "0x196E8D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001027")]
	protected void set_index(int value) { }

	[Address(RVA = "0x196E8C4", Offset = "0x196E8C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001025")]
	protected void set_name(string value) { }

	[Address(RVA = "0x196E9B4", Offset = "0x196E9B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600103F")]
	protected void set_randomAccessResource(RandomWriteResourceInfo[] value) { }

	[Address(RVA = "0x196E9C4", Offset = "0x196E9C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001041")]
	protected void set_randomAccessResourceMaxIndex(int value) { }

	[Address(RVA = "0x196E8E4", Offset = "0x196E8E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001029")]
	internal void set_type(RenderGraphPassType value) { }

	[Address(RVA = "0x196FD28", Offset = "0x196FD28", Length = "0xB0")]
	[Token(Token = "0x6001057")]
	public void SetColorBuffer(in TextureHandle resource, int index) { }

	[Address(RVA = "0x196FDD8", Offset = "0x196FDD8", Length = "0x284")]
	[Token(Token = "0x6001058")]
	public void SetColorBufferRaw(in TextureHandle resource, int index, AccessFlags accessFlags, int mipLevel, int depthSlice) { }

	[Address(RVA = "0x197052C", Offset = "0x197052C", Length = "0x60")]
	[Token(Token = "0x600105B")]
	public void SetDepthBuffer(in TextureHandle resource, DepthAccess flags) { }

	[Address(RVA = "0x197059C", Offset = "0x197059C", Length = "0x1BC")]
	[Token(Token = "0x600105C")]
	public void SetDepthBufferRaw(in TextureHandle resource, AccessFlags accessFlags, int mipLevel, int depthSlice) { }

	[Address(RVA = "0x197005C", Offset = "0x197005C", Length = "0x284")]
	[Token(Token = "0x6001059")]
	public void SetFragmentInputRaw(in TextureHandle resource, int index, AccessFlags accessFlags, int mipLevel, int depthSlice) { }

	[Address(RVA = "0x19702E0", Offset = "0x19702E0", Length = "0x24C")]
	[Token(Token = "0x600105A")]
	public void SetRandomWriteResourceRaw(in ResourceHandle resource, int index, bool preserveCounterValue, AccessFlags accessFlags) { }

	[Address(RVA = "0x196FC84", Offset = "0x196FC84", Length = "0x74")]
	[Token(Token = "0x6001050")]
	public void UseRendererList(in RendererListHandle rendererList) { }

}

