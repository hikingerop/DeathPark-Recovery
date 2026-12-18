namespace UnityEngine.Rendering;

[Token(Token = "0x200019F")]
public static class TextureXR
{
	[Token(Token = "0x4000808")]
	private static int m_MaxViews; //Field offset: 0x0
	[Token(Token = "0x4000809")]
	private static Texture m_BlackUIntTexture2DArray; //Field offset: 0x8
	[Token(Token = "0x400080A")]
	private static Texture m_BlackUIntTexture; //Field offset: 0x10
	[Token(Token = "0x400080B")]
	private static RTHandle m_BlackUIntTexture2DArrayRTH; //Field offset: 0x18
	[Token(Token = "0x400080C")]
	private static RTHandle m_BlackUIntTextureRTH; //Field offset: 0x20
	[Token(Token = "0x400080D")]
	private static Texture2DArray m_ClearTexture2DArray; //Field offset: 0x28
	[Token(Token = "0x400080E")]
	private static Texture2D m_ClearTexture; //Field offset: 0x30
	[Token(Token = "0x400080F")]
	private static RTHandle m_ClearTexture2DArrayRTH; //Field offset: 0x38
	[Token(Token = "0x4000810")]
	private static RTHandle m_ClearTextureRTH; //Field offset: 0x40
	[Token(Token = "0x4000811")]
	private static Texture2DArray m_MagentaTexture2DArray; //Field offset: 0x48
	[Token(Token = "0x4000812")]
	private static Texture2D m_MagentaTexture; //Field offset: 0x50
	[Token(Token = "0x4000813")]
	private static RTHandle m_MagentaTexture2DArrayRTH; //Field offset: 0x58
	[Token(Token = "0x4000814")]
	private static RTHandle m_MagentaTextureRTH; //Field offset: 0x60
	[Token(Token = "0x4000815")]
	private static Texture2D m_BlackTexture; //Field offset: 0x68
	[Token(Token = "0x4000816")]
	private static Texture3D m_BlackTexture3D; //Field offset: 0x70
	[Token(Token = "0x4000817")]
	private static Texture2DArray m_BlackTexture2DArray; //Field offset: 0x78
	[Token(Token = "0x4000818")]
	private static RTHandle m_BlackTexture2DArrayRTH; //Field offset: 0x80
	[Token(Token = "0x4000819")]
	private static RTHandle m_BlackTextureRTH; //Field offset: 0x88
	[Token(Token = "0x400081A")]
	private static RTHandle m_BlackTexture3DRTH; //Field offset: 0x90
	[Token(Token = "0x400081B")]
	private static Texture2DArray m_WhiteTexture2DArray; //Field offset: 0x98
	[Token(Token = "0x400081C")]
	private static RTHandle m_WhiteTexture2DArrayRTH; //Field offset: 0xA0
	[Token(Token = "0x400081D")]
	private static RTHandle m_WhiteTextureRTH; //Field offset: 0xA8

	[Token(Token = "0x17000180")]
	public static TextureDimension dimension
	{
		[Address(RVA = "0x19403A8", Offset = "0x19403A8", Length = "0x60")]
		[Token(Token = "0x6000BD6")]
		 get { } //Length: 96
	}

	[Token(Token = "0x1700017D")]
	public static int maxViews
	{
		[Address(RVA = "0x194028C", Offset = "0x194028C", Length = "0x5C")]
		[Token(Token = "0x6000BD3")]
		 set { } //Length: 92
	}

	[Token(Token = "0x1700017E")]
	public static int slices
	{
		[Address(RVA = "0x19402E8", Offset = "0x19402E8", Length = "0x58")]
		[Token(Token = "0x6000BD4")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700017F")]
	public static bool useTexArray
	{
		[Address(RVA = "0x1940340", Offset = "0x1940340", Length = "0x68")]
		[Token(Token = "0x6000BD5")]
		 get { } //Length: 104
	}

	[Address(RVA = "0x1941354", Offset = "0x1941354", Length = "0x4C")]
	[Token(Token = "0x6000BE3")]
	private static TextureXR() { }

	[Address(RVA = "0x1941294", Offset = "0x1941294", Length = "0xC0")]
	[Token(Token = "0x6000BE2")]
	private static Texture3D CreateBlackTexture3D(string name) { }

	[Address(RVA = "0x1940F08", Offset = "0x1940F08", Length = "0x1AC")]
	[Token(Token = "0x6000BE1")]
	private static Texture CreateBlackUintTexture(CommandBuffer cmd, ComputeShader clearR32_UIntShader) { }

	[Address(RVA = "0x1940CC4", Offset = "0x1940CC4", Length = "0x244")]
	[Token(Token = "0x6000BE0")]
	private static Texture CreateBlackUIntTextureArray(CommandBuffer cmd, ComputeShader clearR32_UIntShader) { }

	[Address(RVA = "0x19410B4", Offset = "0x19410B4", Length = "0x1E0")]
	[Token(Token = "0x6000BDF")]
	private static Texture2DArray CreateTexture2DArrayFromTexture2D(Texture2D source, string name) { }

	[Address(RVA = "0x19403A8", Offset = "0x19403A8", Length = "0x60")]
	[Token(Token = "0x6000BD6")]
	public static TextureDimension get_dimension() { }

	[Address(RVA = "0x19402E8", Offset = "0x19402E8", Length = "0x58")]
	[Token(Token = "0x6000BD4")]
	public static int get_slices() { }

	[Address(RVA = "0x1940340", Offset = "0x1940340", Length = "0x68")]
	[Token(Token = "0x6000BD5")]
	public static bool get_useTexArray() { }

	[Address(RVA = "0x19405B8", Offset = "0x19405B8", Length = "0x90")]
	[Token(Token = "0x6000BDA")]
	public static RTHandle GetBlackTexture() { }

	[Address(RVA = "0x19406A0", Offset = "0x19406A0", Length = "0x58")]
	[Token(Token = "0x6000BDC")]
	public static RTHandle GetBlackTexture3D() { }

	[Address(RVA = "0x1940648", Offset = "0x1940648", Length = "0x58")]
	[Token(Token = "0x6000BDB")]
	public static RTHandle GetBlackTextureArray() { }

	[Address(RVA = "0x1940408", Offset = "0x1940408", Length = "0x90")]
	[Token(Token = "0x6000BD7")]
	public static RTHandle GetBlackUIntTexture() { }

	[Address(RVA = "0x1940498", Offset = "0x1940498", Length = "0x90")]
	[Token(Token = "0x6000BD8")]
	public static RTHandle GetClearTexture() { }

	[Address(RVA = "0x1940528", Offset = "0x1940528", Length = "0x90")]
	[Token(Token = "0x6000BD9")]
	public static RTHandle GetMagentaTexture() { }

	[Address(RVA = "0x19406F8", Offset = "0x19406F8", Length = "0x90")]
	[Token(Token = "0x6000BDD")]
	public static RTHandle GetWhiteTexture() { }

	[Address(RVA = "0x1940788", Offset = "0x1940788", Length = "0x53C")]
	[Token(Token = "0x6000BDE")]
	public static void Initialize(CommandBuffer cmd, ComputeShader clearR32_UIntShader) { }

	[Address(RVA = "0x194028C", Offset = "0x194028C", Length = "0x5C")]
	[Token(Token = "0x6000BD3")]
	public static void set_maxViews(int value) { }

}

