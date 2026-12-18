namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000555")]
internal class ShaderInfoStorage : BaseShaderInfoStorage
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400129F")]
	private readonly int m_InitialSize; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012A0")]
	private readonly int m_MaxSize; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012A1")]
	private readonly TextureFormat m_Format; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012A2")]
	private readonly Func<Color, T> m_Convert; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012A3")]
	private UIRAtlasAllocator m_Allocator; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012A4")]
	private Texture2D m_Texture; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012A5")]
	private NativeArray<T> m_Texels; //Field offset: 0x0

	[Token(Token = "0x170009B0")]
	public virtual Texture2D texture
	{
		[Address(RVA = "0x104C9D8", Offset = "0x104C9D8", Length = "0x8")]
		[Token(Token = "0x6002604")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x104C7F8", Offset = "0x104C7F8", Length = "0x134")]
	[Token(Token = "0x6002602")]
	public ShaderInfoStorage`1(TextureFormat format, Func<Color, T> convert, int initialSize = 64, int maxSize = 4096) { }

	[Address(RVA = "0x104C9E0", Offset = "0x104C9E0", Length = "0x104")]
	[Token(Token = "0x6002605")]
	public virtual bool AllocateRect(int width, int height, out RectInt uvs) { }

	[Address(RVA = "0x104D038", Offset = "0x104D038", Length = "0x1BC")]
	[Token(Token = "0x6002609")]
	private static void CpuBlit(NativeArray<T> src, int srcWidth, int srcHeight, NativeArray<T> dst, int dstWidth, int dstHeight) { }

	[Address(RVA = "0x104CD48", Offset = "0x104CD48", Length = "0x2F0")]
	[Token(Token = "0x6002608")]
	private void CreateOrExpandTexture() { }

	[Address(RVA = "0x104C92C", Offset = "0x104C92C", Length = "0xAC")]
	[Token(Token = "0x6002603")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x104C9D8", Offset = "0x104C9D8", Length = "0x8")]
	[Token(Token = "0x6002604")]
	public virtual Texture2D get_texture() { }

	[Address(RVA = "0x104CAE4", Offset = "0x104CAE4", Length = "0x1B0")]
	[Token(Token = "0x6002606")]
	public virtual void SetTexel(int x, int y, Color color) { }

	[Address(RVA = "0x104CC94", Offset = "0x104CC94", Length = "0xB4")]
	[Token(Token = "0x6002607")]
	public virtual void UpdateTexture() { }

}

