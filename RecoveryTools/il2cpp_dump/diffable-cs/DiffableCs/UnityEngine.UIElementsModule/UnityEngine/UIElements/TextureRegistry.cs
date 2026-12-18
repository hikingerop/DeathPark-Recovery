namespace UnityEngine.UIElements;

[Token(Token = "0x20002B7")]
internal class TextureRegistry
{
	[Token(Token = "0x20002B8")]
	private struct TextureInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AF9")]
		public Texture texture; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AFA")]
		public bool dynamic; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000AFB")]
		public int refCount; //Field offset: 0xC

	}

	[Token(Token = "0x4000AF7")]
	internal const int maxTextures = 2048; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000AF8")]
	private static readonly TextureRegistry <instance>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AF4")]
	private List<TextureInfo> m_Textures; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AF5")]
	private Dictionary<Texture, TextureId> m_TextureToId; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AF6")]
	private Stack<TextureId> m_FreeIds; //Field offset: 0x20

	[Token(Token = "0x1700039D")]
	public static TextureRegistry instance
	{
		[Address(RVA = "0x1CC71A0", Offset = "0x1CC71A0", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x60012F4")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1CC7AC8", Offset = "0x1CC7AC8", Length = "0x58")]
	[Token(Token = "0x60012FC")]
	private static TextureRegistry() { }

	[Address(RVA = "0x1CC79B4", Offset = "0x1CC79B4", Length = "0x114")]
	[Token(Token = "0x60012FB")]
	public TextureRegistry() { }

	[Address(RVA = "0x1CC7844", Offset = "0x1CC7844", Length = "0x170")]
	[Token(Token = "0x60012F9")]
	public TextureId Acquire(Texture tex) { }

	[Address(RVA = "0x1CC73B0", Offset = "0x1CC73B0", Length = "0x24C")]
	[Token(Token = "0x60012F8")]
	private TextureId AllocAndAcquire(Texture texture, bool dynamic) { }

	[Address(RVA = "0x1CC1C90", Offset = "0x1CC1C90", Length = "0xC")]
	[Token(Token = "0x60012F6")]
	public TextureId AllocAndAcquireDynamic() { }

	[Address(RVA = "0x1CC71A0", Offset = "0x1CC71A0", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x60012F4")]
	public static TextureRegistry get_instance() { }

	[Address(RVA = "0x1CC71F8", Offset = "0x1CC71F8", Length = "0x1B8")]
	[Token(Token = "0x60012F5")]
	public Texture GetTexture(TextureId id) { }

	[Address(RVA = "0x1CC1FC4", Offset = "0x1CC1FC4", Length = "0x274")]
	[Token(Token = "0x60012FA")]
	public void Release(TextureId id) { }

	[Address(RVA = "0x1CC75FC", Offset = "0x1CC75FC", Length = "0x248")]
	[Token(Token = "0x60012F7")]
	public void UpdateDynamic(TextureId id, Texture texture) { }

}

