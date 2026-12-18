namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200055E")]
internal class TextureBlitter : IDisposable
{
	[Token(Token = "0x200055F")]
	private struct BlitInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40012CF")]
		public Texture src; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012D0")]
		public RectInt srcRect; //Field offset: 0x8
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40012D1")]
		public Vector2Int dstPos; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40012D2")]
		public int border; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40012D3")]
		public Color tint; //Field offset: 0x24

	}

	[Token(Token = "0x40012C6")]
	private static readonly Int32[] k_TextureIds; //Field offset: 0x0
	[Token(Token = "0x40012C7")]
	private static ProfilerMarker s_CommitSampler; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40012C8")]
	private BlitInfo[] m_SingleBlit; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40012C9")]
	private Material m_BlitMaterial; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40012CA")]
	private MaterialPropertyBlock m_Properties; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40012CB")]
	private RectInt m_Viewport; //Field offset: 0x28
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40012CC")]
	private RenderTexture m_PrevRT; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40012CD")]
	private List<BlitInfo> m_PendingBlits; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40012CE")]
	private bool <disposed>k__BackingField; //Field offset: 0x48

	[Token(Token = "0x170009B6")]
	protected private bool disposed
	{
		[Address(RVA = "0x1BE256C", Offset = "0x1BE256C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600262B")]
		 get { } //Length: 8
		[Address(RVA = "0x1BE2574", Offset = "0x1BE2574", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600262C")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BE2664", Offset = "0x1BE2664", Length = "0x134")]
	[Token(Token = "0x600262F")]
	private static TextureBlitter() { }

	[Address(RVA = "0x1BE2798", Offset = "0x1BE2798", Length = "0xB4")]
	[Token(Token = "0x6002630")]
	public TextureBlitter(int capacity = 512) { }

	[Address(RVA = "0x1BE29B4", Offset = "0x1BE29B4", Length = "0x1F8")]
	[Token(Token = "0x6002634")]
	private void BeginBlit(RenderTexture dst) { }

	[Address(RVA = "0x1BE293C", Offset = "0x1BE293C", Length = "0x78")]
	[Token(Token = "0x6002632")]
	public void BlitOneNow(RenderTexture dst, Texture src, RectInt srcRect, Vector2Int dstPos, bool addBorder, Color tint) { }

	[Address(RVA = "0x1BE31D4", Offset = "0x1BE31D4", Length = "0x118")]
	[Token(Token = "0x6002633")]
	public void Commit(RenderTexture dst) { }

	[Address(RVA = "0x1BE257C", Offset = "0x1BE257C", Length = "0x6C")]
	[Token(Token = "0x600262D")]
	public override void Dispose() { }

	[Address(RVA = "0x1BE25E8", Offset = "0x1BE25E8", Length = "0x7C")]
	[Token(Token = "0x600262E")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1BE2BAC", Offset = "0x1BE2BAC", Length = "0x5AC")]
	[Token(Token = "0x6002635")]
	private void DoBlit(IList<BlitInfo> blitInfos, int startIndex) { }

	[Address(RVA = "0x1BE3158", Offset = "0x1BE3158", Length = "0x7C")]
	[Token(Token = "0x6002636")]
	private void EndBlit() { }

	[Address(RVA = "0x1BE256C", Offset = "0x1BE256C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600262B")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1BE284C", Offset = "0x1BE284C", Length = "0xF0")]
	[Token(Token = "0x6002631")]
	public void QueueBlit(Texture src, RectInt srcRect, Vector2Int dstPos, bool addBorder, Color tint) { }

	[Address(RVA = "0x1BE2574", Offset = "0x1BE2574", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600262C")]
	private void set_disposed(bool value) { }

}

