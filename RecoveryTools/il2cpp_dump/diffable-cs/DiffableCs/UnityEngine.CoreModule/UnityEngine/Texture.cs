namespace UnityEngine;

[NativeHeader("Runtime/Graphics/Texture.h")]
[NativeHeader("Runtime/Streaming/TextureStreamingManager.h")]
[Token(Token = "0x2000106")]
[UsedByNativeCode]
public class Texture : object
{
	[Token(Token = "0x4000378")]
	public static readonly int GenerateAllMips; //Field offset: 0x0

	[Token(Token = "0x1700011A")]
	internal ColorSpace activeTextureColorSpace
	{
		[Address(RVA = "0x1A12534", Offset = "0x1A12534", Length = "0x18")]
		[Token(Token = "0x60005CC")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "Unity.UIElements"})]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000116")]
	public int anisoLevel
	{
		[Address(RVA = "0x1A11E1C", Offset = "0x1A11E1C", Length = "0x9C")]
		[Token(Token = "0x60005C4")]
		 get { } //Length: 156
		[Address(RVA = "0x1A11EF4", Offset = "0x1A11EF4", Length = "0xAC")]
		[Token(Token = "0x60005C5")]
		 set { } //Length: 172
	}

	[Token(Token = "0x1700010F")]
	public override TextureDimension dimension
	{
		[Address(RVA = "0x1A116A8", Offset = "0x1A116A8", Length = "0x4")]
		[Token(Token = "0x60005BA")]
		 get { } //Length: 4
		[Address(RVA = "0x1A116AC", Offset = "0x1A116AC", Length = "0x38")]
		[Token(Token = "0x60005BB")]
		 set { } //Length: 56
	}

	[Token(Token = "0x17000115")]
	public FilterMode filterMode
	{
		[Address(RVA = "0x1A11C54", Offset = "0x1A11C54", Length = "0x9C")]
		[Token(Token = "0x60005C2")]
		 get { } //Length: 156
		[Address(RVA = "0x1A11D2C", Offset = "0x1A11D2C", Length = "0xAC")]
		[Token(Token = "0x60005C3")]
		 set { } //Length: 172
	}

	[Token(Token = "0x1700010C")]
	public override GraphicsFormat graphicsFormat
	{
		[Address(RVA = "0x1A11350", Offset = "0x1A11350", Length = "0x58")]
		[Token(Token = "0x60005B2")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700010E")]
	public override int height
	{
		[Address(RVA = "0x1A1166C", Offset = "0x1A1166C", Length = "0x4")]
		[Token(Token = "0x60005B8")]
		 get { } //Length: 4
		[Address(RVA = "0x1A11670", Offset = "0x1A11670", Length = "0x38")]
		[Token(Token = "0x60005B9")]
		 set { } //Length: 56
	}

	[Token(Token = "0x17000110")]
	public override bool isReadable
	{
		[Address(RVA = "0x1A116E4", Offset = "0x1A116E4", Length = "0x9C")]
		[Token(Token = "0x60005BC")]
		 get { } //Length: 156
	}

	[Token(Token = "0x17000117")]
	public float mipMapBias
	{
		[Address(RVA = "0x1A11FE4", Offset = "0x1A11FE4", Length = "0x9C")]
		[Token(Token = "0x60005C6")]
		 get { } //Length: 156
		[Address(RVA = "0x1A120BC", Offset = "0x1A120BC", Length = "0xAC")]
		[Token(Token = "0x60005C7")]
		 set { } //Length: 172
	}

	[Token(Token = "0x1700010B")]
	public int mipmapCount
	{
		[Address(RVA = "0x1A11278", Offset = "0x1A11278", Length = "0x9C")]
		[NativeName("GetMipmapCount")]
		[Token(Token = "0x60005B1")]
		 get { } //Length: 156
	}

	[Token(Token = "0x17000118")]
	public Vector2 texelSize
	{
		[Address(RVA = "0x1A121B4", Offset = "0x1A121B4", Length = "0xB4")]
		[NativeName("GetTexelSize")]
		[Token(Token = "0x60005C8")]
		 get { } //Length: 180
	}

	[Token(Token = "0x17000119")]
	public uint updateCount
	{
		[Address(RVA = "0x1A122AC", Offset = "0x1A122AC", Length = "0x9C")]
		[Token(Token = "0x60005C9")]
		 get { } //Length: 156
	}

	[Token(Token = "0x1700010D")]
	public override int width
	{
		[Address(RVA = "0x1A11630", Offset = "0x1A11630", Length = "0x4")]
		[Token(Token = "0x60005B6")]
		 get { } //Length: 4
		[Address(RVA = "0x1A11634", Offset = "0x1A11634", Length = "0x38")]
		[Token(Token = "0x60005B7")]
		 set { } //Length: 56
	}

	[Token(Token = "0x17000111")]
	public TextureWrapMode wrapMode
	{
		[Address(RVA = "0x1A117BC", Offset = "0x1A117BC", Length = "0x9C")]
		[NativeName("GetWrapModeU")]
		[Token(Token = "0x60005BD")]
		 get { } //Length: 156
		[Address(RVA = "0x1A11894", Offset = "0x1A11894", Length = "0xAC")]
		[Token(Token = "0x60005BE")]
		 set { } //Length: 172
	}

	[Token(Token = "0x17000112")]
	public TextureWrapMode wrapModeU
	{
		[Address(RVA = "0x1A11984", Offset = "0x1A11984", Length = "0xAC")]
		[Token(Token = "0x60005BF")]
		 set { } //Length: 172
	}

	[Token(Token = "0x17000113")]
	public TextureWrapMode wrapModeV
	{
		[Address(RVA = "0x1A11A74", Offset = "0x1A11A74", Length = "0xAC")]
		[Token(Token = "0x60005C0")]
		 set { } //Length: 172
	}

	[Token(Token = "0x17000114")]
	public TextureWrapMode wrapModeW
	{
		[Address(RVA = "0x1A11B64", Offset = "0x1A11B64", Length = "0xAC")]
		[Token(Token = "0x60005C1")]
		 set { } //Length: 172
	}

	[Address(RVA = "0x1A12BD8", Offset = "0x1A12BD8", Length = "0x4C")]
	[Token(Token = "0x60005D5")]
	private static Texture() { }

	[Address(RVA = "0x1A11220", Offset = "0x1A11220", Length = "0x58")]
	[Token(Token = "0x60005B0")]
	protected Texture() { }

	[Address(RVA = "0x1A12B6C", Offset = "0x1A12B6C", Length = "0x6C")]
	[Token(Token = "0x60005D4")]
	internal UnityException CreateNativeArrayLengthOverflowException() { }

	[Address(RVA = "0x1A12ACC", Offset = "0x1A12ACC", Length = "0xA0")]
	[Token(Token = "0x60005D3")]
	internal UnityException CreateNonReadableException(Texture t) { }

	[Address(RVA = "0x1A12534", Offset = "0x1A12534", Length = "0x18")]
	[Token(Token = "0x60005CC")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "Unity.UIElements"})]
	internal ColorSpace get_activeTextureColorSpace() { }

	[Address(RVA = "0x1A11E1C", Offset = "0x1A11E1C", Length = "0x9C")]
	[Token(Token = "0x60005C4")]
	public int get_anisoLevel() { }

	[Address(RVA = "0x1A11EB8", Offset = "0x1A11EB8", Length = "0x3C")]
	[Token(Token = "0x60005E2")]
	private static int get_anisoLevel_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A116A8", Offset = "0x1A116A8", Length = "0x4")]
	[Token(Token = "0x60005BA")]
	public override TextureDimension get_dimension() { }

	[Address(RVA = "0x1A11C54", Offset = "0x1A11C54", Length = "0x9C")]
	[Token(Token = "0x60005C2")]
	public FilterMode get_filterMode() { }

	[Address(RVA = "0x1A11CF0", Offset = "0x1A11CF0", Length = "0x3C")]
	[Token(Token = "0x60005E0")]
	private static FilterMode get_filterMode_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A11350", Offset = "0x1A11350", Length = "0x58")]
	[Token(Token = "0x60005B2")]
	public override GraphicsFormat get_graphicsFormat() { }

	[Address(RVA = "0x1A1166C", Offset = "0x1A1166C", Length = "0x4")]
	[Token(Token = "0x60005B8")]
	public override int get_height() { }

	[Address(RVA = "0x1A116E4", Offset = "0x1A116E4", Length = "0x9C")]
	[Token(Token = "0x60005BC")]
	public override bool get_isReadable() { }

	[Address(RVA = "0x1A11780", Offset = "0x1A11780", Length = "0x3C")]
	[Token(Token = "0x60005DA")]
	private static bool get_isReadable_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A11FE4", Offset = "0x1A11FE4", Length = "0x9C")]
	[Token(Token = "0x60005C6")]
	public float get_mipMapBias() { }

	[Address(RVA = "0x1A12080", Offset = "0x1A12080", Length = "0x3C")]
	[Token(Token = "0x60005E4")]
	private static float get_mipMapBias_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A11278", Offset = "0x1A11278", Length = "0x9C")]
	[NativeName("GetMipmapCount")]
	[Token(Token = "0x60005B1")]
	public int get_mipmapCount() { }

	[Address(RVA = "0x1A11314", Offset = "0x1A11314", Length = "0x3C")]
	[Token(Token = "0x60005D6")]
	private static int get_mipmapCount_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A121B4", Offset = "0x1A121B4", Length = "0xB4")]
	[NativeName("GetTexelSize")]
	[Token(Token = "0x60005C8")]
	public Vector2 get_texelSize() { }

	[Address(RVA = "0x1A12268", Offset = "0x1A12268", Length = "0x44")]
	[Token(Token = "0x60005E6")]
	private static void get_texelSize_Injected(IntPtr _unity_self, out Vector2 ret) { }

	[Address(RVA = "0x1A122AC", Offset = "0x1A122AC", Length = "0x9C")]
	[Token(Token = "0x60005C9")]
	public uint get_updateCount() { }

	[Address(RVA = "0x1A12348", Offset = "0x1A12348", Length = "0x3C")]
	[Token(Token = "0x60005E7")]
	private static uint get_updateCount_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A11630", Offset = "0x1A11630", Length = "0x4")]
	[Token(Token = "0x60005B6")]
	public override int get_width() { }

	[Address(RVA = "0x1A117BC", Offset = "0x1A117BC", Length = "0x9C")]
	[NativeName("GetWrapModeU")]
	[Token(Token = "0x60005BD")]
	public TextureWrapMode get_wrapMode() { }

	[Address(RVA = "0x1A11858", Offset = "0x1A11858", Length = "0x3C")]
	[Token(Token = "0x60005DB")]
	private static TextureWrapMode get_wrapMode_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A11480", Offset = "0x1A11480", Length = "0x9C")]
	[ThreadSafe]
	[Token(Token = "0x60005B4")]
	private int GetDataHeight() { }

	[Address(RVA = "0x1A1151C", Offset = "0x1A1151C", Length = "0x3C")]
	[Token(Token = "0x60005D8")]
	private static int GetDataHeight_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A113A8", Offset = "0x1A113A8", Length = "0x9C")]
	[ThreadSafe]
	[Token(Token = "0x60005B3")]
	private int GetDataWidth() { }

	[Address(RVA = "0x1A11444", Offset = "0x1A11444", Length = "0x3C")]
	[Token(Token = "0x60005D7")]
	private static int GetDataWidth_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A11558", Offset = "0x1A11558", Length = "0x9C")]
	[ThreadSafe]
	[Token(Token = "0x60005B5")]
	private TextureDimension GetDimension() { }

	[Address(RVA = "0x1A115F4", Offset = "0x1A115F4", Length = "0x3C")]
	[Token(Token = "0x60005D9")]
	private static TextureDimension GetDimension_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A12654", Offset = "0x1A12654", Length = "0xB4")]
	[Token(Token = "0x60005CE")]
	internal ulong GetPixelDataOffset(int mipLevel, int element = 0) { }

	[Address(RVA = "0x1A12708", Offset = "0x1A12708", Length = "0x54")]
	[Token(Token = "0x60005EB")]
	private static ulong GetPixelDataOffset_Injected(IntPtr _unity_self, int mipLevel, int element) { }

	[Address(RVA = "0x1A1254C", Offset = "0x1A1254C", Length = "0xB4")]
	[Token(Token = "0x60005CD")]
	internal ulong GetPixelDataSize(int mipLevel, int element = 0) { }

	[Address(RVA = "0x1A12600", Offset = "0x1A12600", Length = "0x54")]
	[Token(Token = "0x60005EA")]
	private static ulong GetPixelDataSize_Injected(IntPtr _unity_self, int mipLevel, int element) { }

	[Address(RVA = "0x1A1275C", Offset = "0x1A1275C", Length = "0xC")]
	[Token(Token = "0x60005CF")]
	internal TextureColorSpace GetTextureColorSpace(bool linear) { }

	[Address(RVA = "0x1A12768", Offset = "0x1A12768", Length = "0x60")]
	[Token(Token = "0x60005D0")]
	internal TextureColorSpace GetTextureColorSpace(GraphicsFormat format) { }

	[Address(RVA = "0x1A12384", Offset = "0x1A12384", Length = "0x9C")]
	[Token(Token = "0x60005CA")]
	public void IncrementUpdateCount() { }

	[Address(RVA = "0x1A12420", Offset = "0x1A12420", Length = "0x3C")]
	[Token(Token = "0x60005E8")]
	private static void IncrementUpdateCount_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A1245C", Offset = "0x1A1245C", Length = "0x9C")]
	[NativeMethod("GetActiveTextureColorSpace")]
	[Token(Token = "0x60005CB")]
	private int Internal_GetActiveTextureColorSpace() { }

	[Address(RVA = "0x1A124F8", Offset = "0x1A124F8", Length = "0x3C")]
	[Token(Token = "0x60005E9")]
	private static int Internal_GetActiveTextureColorSpace_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A11EF4", Offset = "0x1A11EF4", Length = "0xAC")]
	[Token(Token = "0x60005C5")]
	public void set_anisoLevel(int value) { }

	[Address(RVA = "0x1A11FA0", Offset = "0x1A11FA0", Length = "0x44")]
	[Token(Token = "0x60005E3")]
	private static void set_anisoLevel_Injected(IntPtr _unity_self, int value) { }

	[Address(RVA = "0x1A116AC", Offset = "0x1A116AC", Length = "0x38")]
	[Token(Token = "0x60005BB")]
	public override void set_dimension(TextureDimension value) { }

	[Address(RVA = "0x1A11D2C", Offset = "0x1A11D2C", Length = "0xAC")]
	[Token(Token = "0x60005C3")]
	public void set_filterMode(FilterMode value) { }

	[Address(RVA = "0x1A11DD8", Offset = "0x1A11DD8", Length = "0x44")]
	[Token(Token = "0x60005E1")]
	private static void set_filterMode_Injected(IntPtr _unity_self, FilterMode value) { }

	[Address(RVA = "0x1A11670", Offset = "0x1A11670", Length = "0x38")]
	[Token(Token = "0x60005B9")]
	public override void set_height(int value) { }

	[Address(RVA = "0x1A120BC", Offset = "0x1A120BC", Length = "0xAC")]
	[Token(Token = "0x60005C7")]
	public void set_mipMapBias(float value) { }

	[Address(RVA = "0x1A12168", Offset = "0x1A12168", Length = "0x4C")]
	[Token(Token = "0x60005E5")]
	private static void set_mipMapBias_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x1A11634", Offset = "0x1A11634", Length = "0x38")]
	[Token(Token = "0x60005B7")]
	public override void set_width(int value) { }

	[Address(RVA = "0x1A11894", Offset = "0x1A11894", Length = "0xAC")]
	[Token(Token = "0x60005BE")]
	public void set_wrapMode(TextureWrapMode value) { }

	[Address(RVA = "0x1A11940", Offset = "0x1A11940", Length = "0x44")]
	[Token(Token = "0x60005DC")]
	private static void set_wrapMode_Injected(IntPtr _unity_self, TextureWrapMode value) { }

	[Address(RVA = "0x1A11984", Offset = "0x1A11984", Length = "0xAC")]
	[Token(Token = "0x60005BF")]
	public void set_wrapModeU(TextureWrapMode value) { }

	[Address(RVA = "0x1A11A30", Offset = "0x1A11A30", Length = "0x44")]
	[Token(Token = "0x60005DD")]
	private static void set_wrapModeU_Injected(IntPtr _unity_self, TextureWrapMode value) { }

	[Address(RVA = "0x1A11A74", Offset = "0x1A11A74", Length = "0xAC")]
	[Token(Token = "0x60005C0")]
	public void set_wrapModeV(TextureWrapMode value) { }

	[Address(RVA = "0x1A11B20", Offset = "0x1A11B20", Length = "0x44")]
	[Token(Token = "0x60005DE")]
	private static void set_wrapModeV_Injected(IntPtr _unity_self, TextureWrapMode value) { }

	[Address(RVA = "0x1A11B64", Offset = "0x1A11B64", Length = "0xAC")]
	[Token(Token = "0x60005C1")]
	public void set_wrapModeW(TextureWrapMode value) { }

	[Address(RVA = "0x1A11C10", Offset = "0x1A11C10", Length = "0x44")]
	[Token(Token = "0x60005DF")]
	private static void set_wrapModeW_Injected(IntPtr _unity_self, TextureWrapMode value) { }

	[Address(RVA = "0x1A12990", Offset = "0x1A12990", Length = "0x13C")]
	[Token(Token = "0x60005D2")]
	internal bool ValidateFormat(GraphicsFormat format, GraphicsFormatUsage usage) { }

	[Address(RVA = "0x1A127C8", Offset = "0x1A127C8", Length = "0x1C8")]
	[Token(Token = "0x60005D1")]
	internal bool ValidateFormat(TextureFormat format) { }

}

