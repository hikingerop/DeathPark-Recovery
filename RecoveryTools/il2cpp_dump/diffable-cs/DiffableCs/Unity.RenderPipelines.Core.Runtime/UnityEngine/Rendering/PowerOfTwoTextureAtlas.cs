namespace UnityEngine.Rendering;

[Token(Token = "0x200018F")]
public class PowerOfTwoTextureAtlas : Texture2DAtlas
{
	[CompilerGenerated]
	[Token(Token = "0x2000191")]
	private sealed class <>c
	{
		[Token(Token = "0x40007B5")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40007B6")]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"instanceId", "size"})]
		public static Comparison<ValueTuple`2<Int32, Vector2Int>> <>9__23_0; //Field offset: 0x8

		[Address(RVA = "0x1939088", Offset = "0x1939088", Length = "0x5C")]
		[Token(Token = "0x6000B15")]
		private static <>c() { }

		[Address(RVA = "0x19390E4", Offset = "0x19390E4", Length = "0x8")]
		[Token(Token = "0x6000B16")]
		public <>c() { }

		[Address(RVA = "0x19390EC", Offset = "0x19390EC", Length = "0x44")]
		[Token(Token = "0x6000B17")]
		internal int <RelayoutEntries>b__23_0(ValueTuple<Int32, Vector2Int> c1, ValueTuple<Int32, Vector2Int> c2) { }

	}

	[Token(Token = "0x2000190")]
	private enum BlitType
	{
		Padding = 0,
		PaddingMultiply = 1,
		OctahedralPadding = 2,
		OctahedralPaddingMultiply = 3,
	}

	[Token(Token = "0x40007AE")]
	private const float k_MipmapFactorApprox = 1.33; //Field offset: 0x0
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40007AD")]
	private readonly int m_MipPadding; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40007AF")]
	private Dictionary<Int32, Vector2Int> m_RequestedTextures; //Field offset: 0x50

	[Token(Token = "0x1700015B")]
	public int mipPadding
	{
		[Address(RVA = "0x19374E8", Offset = "0x19374E8", Length = "0x8")]
		[Token(Token = "0x6000B01")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x193717C", Offset = "0x193717C", Length = "0xF8")]
	[Token(Token = "0x6000B00")]
	public PowerOfTwoTextureAtlas(int size, int mipPadding, GraphicsFormat format, FilterMode filterMode = 0, string name = "", bool useMipMap = true) { }

	[Address(RVA = "0x19380F0", Offset = "0x19380F0", Length = "0x1C8")]
	[Token(Token = "0x6000B0C")]
	public virtual bool AllocateTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture, int width, int height, int overrideInstanceID = -1) { }

	[Address(RVA = "0x19376A8", Offset = "0x19376A8", Length = "0x3EC")]
	[Token(Token = "0x6000B05")]
	private void Blit2DTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, BlitType blitType) { }

	[Address(RVA = "0x1937E9C", Offset = "0x1937E9C", Length = "0x104")]
	[Token(Token = "0x6000B08")]
	public virtual void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1) { }

	[Address(RVA = "0x1937FA0", Offset = "0x1937FA0", Length = "0x104")]
	[Token(Token = "0x6000B09")]
	public void BlitOctahedralTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1) { }

	[Address(RVA = "0x1937B4C", Offset = "0x1937B4C", Length = "0x104")]
	[Token(Token = "0x6000B06")]
	public virtual void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1) { }

	[Address(RVA = "0x1937D98", Offset = "0x1937D98", Length = "0x104")]
	[Token(Token = "0x6000B07")]
	public void BlitTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1) { }

	[Address(RVA = "0x19374E8", Offset = "0x19374E8", Length = "0x8")]
	[Token(Token = "0x6000B01")]
	public int get_mipPadding() { }

	[Address(RVA = "0x1938EE4", Offset = "0x1938EE4", Length = "0xC8")]
	[Token(Token = "0x6000B13")]
	public static long GetApproxCacheSizeInByte(int nbElement, int resolution, bool hasMipmap, GraphicsFormat format) { }

	[Address(RVA = "0x1938FAC", Offset = "0x1938FAC", Length = "0xDC")]
	[Token(Token = "0x6000B14")]
	public static int GetMaxCacheSizeForWeightInByte(int weight, bool hasMipmap, GraphicsFormat format) { }

	[Address(RVA = "0x1937520", Offset = "0x1937520", Length = "0xC4")]
	[Token(Token = "0x6000B03")]
	public Vector4 GetPayloadScaleOffset(Texture texture, in Vector4 scaleOffset) { }

	[Address(RVA = "0x1937670", Offset = "0x1937670", Length = "0x38")]
	[Token(Token = "0x6000B04")]
	public static Vector4 GetPayloadScaleOffset(in Vector2 textureSize, in Vector2 paddingSize, in Vector4 scaleOffset) { }

	[Address(RVA = "0x19375E4", Offset = "0x19375E4", Length = "0x8C")]
	[Token(Token = "0x6000B0B")]
	private Vector2 GetPowerOfTwoTextureSize(Texture texture) { }

	[Address(RVA = "0x19374F0", Offset = "0x19374F0", Length = "0x30")]
	[Token(Token = "0x6000B02")]
	private int GetTexturePadding() { }

	[Address(RVA = "0x1938844", Offset = "0x1938844", Length = "0x620")]
	[Token(Token = "0x6000B12")]
	public bool RelayoutEntries() { }

	[Address(RVA = "0x19384E0", Offset = "0x19384E0", Length = "0x58")]
	[Token(Token = "0x6000B0E")]
	public bool ReserveSpace(Texture texture) { }

	[Address(RVA = "0x1938538", Offset = "0x1938538", Length = "0x44")]
	[Token(Token = "0x6000B0F")]
	public bool ReserveSpace(Texture texture, int width, int height) { }

	[Address(RVA = "0x19386C4", Offset = "0x19386C4", Length = "0x34")]
	[Token(Token = "0x6000B10")]
	public bool ReserveSpace(Texture textureA, Texture textureB, int width, int height) { }

	[Address(RVA = "0x1938594", Offset = "0x1938594", Length = "0x130")]
	[Token(Token = "0x6000B11")]
	public bool ReserveSpace(int id, int width, int height) { }

	[Address(RVA = "0x1938490", Offset = "0x1938490", Length = "0x50")]
	[Token(Token = "0x6000B0D")]
	public void ResetRequestedTexture() { }

	[Address(RVA = "0x19380A4", Offset = "0x19380A4", Length = "0x4C")]
	[Token(Token = "0x6000B0A")]
	private void TextureSizeToPowerOfTwo(Texture texture, ref int width, ref int height) { }

}

