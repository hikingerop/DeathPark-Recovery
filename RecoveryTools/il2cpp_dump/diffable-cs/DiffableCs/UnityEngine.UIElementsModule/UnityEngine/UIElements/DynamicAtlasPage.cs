namespace UnityEngine.UIElements;

[Token(Token = "0x20002A4")]
internal class DynamicAtlasPage : IDisposable
{
	[Token(Token = "0x4000AA0")]
	private static int s_TextureCounter; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A95")]
	private TextureId <textureId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A96")]
	private RenderTexture <atlas>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A97")]
	private readonly RenderTextureFormat <format>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000A98")]
	private readonly FilterMode <filterMode>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A99")]
	private readonly Vector2Int <minSize>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A9A")]
	private readonly Vector2Int <maxSize>k__BackingField; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000A9B")]
	private readonly int m_1Padding; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000A9C")]
	private readonly int m_2Padding; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000A9D")]
	private Allocator2D m_Allocator; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000A9E")]
	private TextureBlitter m_Blitter; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000A9F")]
	private Vector2Int m_CurrentSize; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000AA1")]
	private bool <disposed>k__BackingField; //Field offset: 0x58

	[Token(Token = "0x17000385")]
	public private RenderTexture atlas
	{
		[Address(RVA = "0x1CC1B20", Offset = "0x1CC1B20", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600126F")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC1B28", Offset = "0x1CC1B28", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001270")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000388")]
	protected private bool disposed
	{
		[Address(RVA = "0x1CC1C9C", Offset = "0x1CC1C9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001274")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC1CA4", Offset = "0x1CC1CA4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001275")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000387")]
	public FilterMode filterMode
	{
		[Address(RVA = "0x1CC1B38", Offset = "0x1CC1B38", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001272")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000386")]
	public RenderTextureFormat format
	{
		[Address(RVA = "0x1CC1B30", Offset = "0x1CC1B30", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001271")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000384")]
	public private TextureId textureId
	{
		[Address(RVA = "0x1CC1B10", Offset = "0x1CC1B10", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600126D")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC1B18", Offset = "0x1CC1B18", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600126E")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1CC1B40", Offset = "0x1CC1B40", Length = "0x150")]
	[Token(Token = "0x6001273")]
	public DynamicAtlasPage(RenderTextureFormat format, FilterMode filterMode, Vector2Int minSize, Vector2Int maxSize) { }

	[Address(RVA = "0x1CC2738", Offset = "0x1CC2738", Length = "0x44")]
	[Token(Token = "0x600127B")]
	public void Commit() { }

	[Address(RVA = "0x1CC2AD8", Offset = "0x1CC2AD8", Length = "0x130")]
	[Token(Token = "0x600127D")]
	private RenderTexture CreateAtlasTexture() { }

	[Address(RVA = "0x1CC1D18", Offset = "0x1CC1D18", Length = "0x1D4")]
	[Token(Token = "0x6001277")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1CC1CAC", Offset = "0x1CC1CAC", Length = "0x6C")]
	[Token(Token = "0x6001276")]
	public override void Dispose() { }

	[Address(RVA = "0x1CC1B20", Offset = "0x1CC1B20", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600126F")]
	public RenderTexture get_atlas() { }

	[Address(RVA = "0x1CC1C9C", Offset = "0x1CC1C9C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001274")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1CC1B38", Offset = "0x1CC1B38", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001272")]
	public FilterMode get_filterMode() { }

	[Address(RVA = "0x1CC1B30", Offset = "0x1CC1B30", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001271")]
	public RenderTextureFormat get_format() { }

	[Address(RVA = "0x1CC1B10", Offset = "0x1CC1B10", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600126D")]
	public TextureId get_textureId() { }

	[Address(RVA = "0x1CC2668", Offset = "0x1CC2668", Length = "0xD0")]
	[Token(Token = "0x600127A")]
	public void Remove(Alloc2D alloc) { }

	[Address(RVA = "0x1CC1B28", Offset = "0x1CC1B28", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001270")]
	private void set_atlas(RenderTexture value) { }

	[Address(RVA = "0x1CC1CA4", Offset = "0x1CC1CA4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001275")]
	private void set_disposed(bool value) { }

	[Address(RVA = "0x1CC1B18", Offset = "0x1CC1B18", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600126E")]
	private void set_textureId(TextureId value) { }

	[Address(RVA = "0x1CC2238", Offset = "0x1CC2238", Length = "0x2D0")]
	[Token(Token = "0x6001278")]
	public bool TryAdd(Texture2D image, out Alloc2D alloc, out RectInt rect) { }

	[Address(RVA = "0x1CC2524", Offset = "0x1CC2524", Length = "0x144")]
	[Token(Token = "0x6001279")]
	public void Update(Texture2D image, RectInt rect) { }

	[Address(RVA = "0x1CC277C", Offset = "0x1CC277C", Length = "0x35C")]
	[Token(Token = "0x600127C")]
	private void UpdateAtlasTexture() { }

}

