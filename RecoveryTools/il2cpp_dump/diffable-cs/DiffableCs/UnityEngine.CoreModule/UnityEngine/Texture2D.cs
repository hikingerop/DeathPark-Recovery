namespace UnityEngine;

[ExcludeFromPreset]
[HelpURL("texture-type-default")]
[NativeHeader("Runtime/Graphics/GeneratedTextures.h")]
[NativeHeader("Runtime/Graphics/Texture2D.h")]
[Token(Token = "0x2000107")]
[UsedByNativeCode]
public sealed class Texture2D : Texture
{
	[Token(Token = "0x4000379")]
	internal const int streamingMipmapsPriorityMin = -128; //Field offset: 0x0
	[Token(Token = "0x400037A")]
	internal const int streamingMipmapsPriorityMax = 127; //Field offset: 0x0

	[StaticAccessor("builtintex", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x1700011D")]
	public static Texture2D blackTexture
	{
		[Address(RVA = "0x1A12D60", Offset = "0x1A12D60", Length = "0x60")]
		[Token(Token = "0x60005EE")]
		 get { } //Length: 96
	}

	[Token(Token = "0x1700011B")]
	public TextureFormat format
	{
		[Address(RVA = "0x1A12C24", Offset = "0x1A12C24", Length = "0x78")]
		[NativeName("GetTextureFormat")]
		[Token(Token = "0x60005EC")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700011E")]
	public virtual bool isReadable
	{
		[Address(RVA = "0x1A13124", Offset = "0x1A13124", Length = "0x78")]
		[Token(Token = "0x60005F2")]
		 get { } //Length: 120
	}

	[StaticAccessor("builtintex", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x1700011C")]
	public static Texture2D whiteTexture
	{
		[Address(RVA = "0x1A12CD8", Offset = "0x1A12CD8", Length = "0x60")]
		[Token(Token = "0x60005ED")]
		 get { } //Length: 96
	}

	[Address(RVA = "0x1A1446C", Offset = "0x1A1446C", Length = "0x24")]
	[Token(Token = "0x6000605")]
	public Texture2D(int width, int height, TextureFormat textureFormat, int mipCount, bool linear) { }

	[Address(RVA = "0x1A14224", Offset = "0x1A14224", Length = "0xA4")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000603")]
	public Texture2D(int width, int height, GraphicsFormat format, TextureCreationFlags flags) { }

	[Address(RVA = "0x1A14110", Offset = "0x1A14110", Length = "0x114")]
	[Token(Token = "0x6000602")]
	internal Texture2D(int width, int height, GraphicsFormat format, TextureCreationFlags flags, int mipCount, IntPtr nativeTex, MipmapLimitDescriptor mipmapLimitDescriptor) { }

	[Address(RVA = "0x1A14490", Offset = "0x1A14490", Length = "0xB8")]
	[Token(Token = "0x6000606")]
	public Texture2D(int width, int height, TextureFormat textureFormat, bool mipChain, bool linear) { }

	[Address(RVA = "0x1A14548", Offset = "0x1A14548", Length = "0xB4")]
	[Token(Token = "0x6000607")]
	public Texture2D(int width, int height, TextureFormat textureFormat, bool mipChain) { }

	[Address(RVA = "0x1A145FC", Offset = "0x1A145FC", Length = "0x144")]
	[Token(Token = "0x6000608")]
	public Texture2D(int width, int height) { }

	[Address(RVA = "0x1A142C8", Offset = "0x1A142C8", Length = "0x1A4")]
	[Token(Token = "0x6000604")]
	internal Texture2D(int width, int height, TextureFormat textureFormat, int mipCount, bool linear, IntPtr nativeTex, bool createUninitialized, MipmapLimitDescriptor mipmapLimitDescriptor) { }

	[Address(RVA = "0x1A14A4C", Offset = "0x1A14A4C", Length = "0x64")]
	[Token(Token = "0x600060F")]
	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	[Address(RVA = "0x1A14AB0", Offset = "0x1A14AB0", Length = "0xC")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000610")]
	public void Apply() { }

	[Address(RVA = "0x1A131D8", Offset = "0x1A131D8", Length = "0x90")]
	[NativeName("Apply")]
	[Token(Token = "0x60005F3")]
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	[Address(RVA = "0x1A13268", Offset = "0x1A13268", Length = "0x54")]
	[Token(Token = "0x600061C")]
	private static void ApplyImpl_Injected(IntPtr _unity_self, bool updateMipmaps, bool makeNoLongerReadable) { }

	[Address(RVA = "0x1A12D60", Offset = "0x1A12D60", Length = "0x60")]
	[Token(Token = "0x60005EE")]
	public static Texture2D get_blackTexture() { }

	[Address(RVA = "0x1A12DC0", Offset = "0x1A12DC0", Length = "0x28")]
	[Token(Token = "0x6000619")]
	private static IntPtr get_blackTexture_Injected() { }

	[Address(RVA = "0x1A12C24", Offset = "0x1A12C24", Length = "0x78")]
	[NativeName("GetTextureFormat")]
	[Token(Token = "0x60005EC")]
	public TextureFormat get_format() { }

	[Address(RVA = "0x1A12C9C", Offset = "0x1A12C9C", Length = "0x3C")]
	[Token(Token = "0x6000617")]
	private static TextureFormat get_format_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A13124", Offset = "0x1A13124", Length = "0x78")]
	[Token(Token = "0x60005F2")]
	public virtual bool get_isReadable() { }

	[Address(RVA = "0x1A1319C", Offset = "0x1A1319C", Length = "0x3C")]
	[Token(Token = "0x600061B")]
	private static bool get_isReadable_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A12CD8", Offset = "0x1A12CD8", Length = "0x60")]
	[Token(Token = "0x60005ED")]
	public static Texture2D get_whiteTexture() { }

	[Address(RVA = "0x1A12D38", Offset = "0x1A12D38", Length = "0x28")]
	[Token(Token = "0x6000618")]
	private static IntPtr get_whiteTexture_Injected() { }

	[Address(RVA = "0x1A13C1C", Offset = "0x1A13C1C", Length = "0x78")]
	[Token(Token = "0x60005FC")]
	private ulong GetImageDataSize() { }

	[Address(RVA = "0x1A13C94", Offset = "0x1A13C94", Length = "0x3C")]
	[Token(Token = "0x6000625")]
	private static ulong GetImageDataSize_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A148DC", Offset = "0x1A148DC", Length = "0x68")]
	[ExcludeFromDocs]
	[Token(Token = "0x600060C")]
	public Color GetPixelBilinear(float u, float v) { }

	[Address(RVA = "0x1A134D4", Offset = "0x1A134D4", Length = "0xC4")]
	[NativeName("GetPixelBilinear")]
	[Token(Token = "0x60005F6")]
	private Color GetPixelBilinearImpl(int image, int mip, float u, float v) { }

	[Address(RVA = "0x1A13598", Offset = "0x1A13598", Length = "0x74")]
	[Token(Token = "0x600061F")]
	private static void GetPixelBilinearImpl_Injected(IntPtr _unity_self, int image, int mip, float u, float v, out Color ret) { }

	[Address(RVA = "0x1A13E34", Offset = "0x1A13E34", Length = "0x80")]
	[FreeFunction("Texture2DScripting::GetPixels32", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x60005FE")]
	public Color32[] GetPixels32(int miplevel) { }

	[Address(RVA = "0x1A13EF8", Offset = "0x1A13EF8", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x60005FF")]
	public Color32[] GetPixels32() { }

	[Address(RVA = "0x1A13EB4", Offset = "0x1A13EB4", Length = "0x44")]
	[Token(Token = "0x6000627")]
	private static Color32[] GetPixels32_Injected(IntPtr _unity_self, int miplevel) { }

	[Address(RVA = "0xF56F08", Offset = "0xF56F08", Length = "0xE4")]
	[Token(Token = "0x600060E")]
	public NativeArray<T> GetRawTextureData() { }

	[Address(RVA = "0x1A13B58", Offset = "0x1A13B58", Length = "0x80")]
	[Token(Token = "0x60005FB")]
	private IntPtr GetWritableImageData(int frame) { }

	[Address(RVA = "0x1A13BD8", Offset = "0x1A13BD8", Length = "0x44")]
	[Token(Token = "0x6000624")]
	private static IntPtr GetWritableImageData_Injected(IntPtr _unity_self, int frame) { }

	[Address(RVA = "0x1A130B0", Offset = "0x1A130B0", Length = "0x74")]
	[Token(Token = "0x60005F1")]
	private static void Internal_Create(Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex, bool ignoreMipmapLimit, string mipmapLimitGroupName) { }

	[Address(RVA = "0x1A12DE8", Offset = "0x1A12DE8", Length = "0x3C")]
	[FreeFunction("Texture2DScripting::CreateEmpty")]
	[Token(Token = "0x60005EF")]
	private static bool Internal_CreateEmptyImpl(Texture2D mono) { }

	[Address(RVA = "0x1A12E24", Offset = "0x1A12E24", Length = "0x1E4")]
	[FreeFunction("Texture2DScripting::Create")]
	[Token(Token = "0x60005F0")]
	private static bool Internal_CreateImpl(Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex, bool ignoreMipmapLimit, string mipmapLimitGroupName) { }

	[Address(RVA = "0x1A13008", Offset = "0x1A13008", Length = "0xA8")]
	[Token(Token = "0x600061A")]
	private static bool Internal_CreateImpl_Injected(Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex, bool ignoreMipmapLimit, ref ManagedSpanWrapper mipmapLimitGroupName) { }

	[Address(RVA = "0x1A14944", Offset = "0x1A14944", Length = "0x108")]
	[Token(Token = "0x600060D")]
	public void LoadRawTextureData(Byte[] data) { }

	[Address(RVA = "0x1A13A10", Offset = "0x1A13A10", Length = "0x104")]
	[FreeFunction(Name = "Texture2DScripting::LoadRawData", HasExplicitThis = True)]
	[Token(Token = "0x60005FA")]
	private bool LoadRawTextureDataImplArray(Byte[] data) { }

	[Address(RVA = "0x1A13B14", Offset = "0x1A13B14", Length = "0x44")]
	[Token(Token = "0x6000623")]
	private static bool LoadRawTextureDataImplArray_Injected(IntPtr _unity_self, ref ManagedSpanWrapper data) { }

	[Address(RVA = "0x1A14BC4", Offset = "0x1A14BC4", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000614")]
	public void ReadPixels(Rect source, int destX, int destY) { }

	[Address(RVA = "0x1A14B24", Offset = "0x1A14B24", Length = "0xA0")]
	[Token(Token = "0x6000613")]
	public void ReadPixels(Rect source, int destX, int destY, bool recalculateMipMaps) { }

	[Address(RVA = "0x1A13720", Offset = "0x1A13720", Length = "0xB0")]
	[FreeFunction(Name = "Texture2DScripting::ReadPixels", HasExplicitThis = True)]
	[Token(Token = "0x60005F8")]
	private void ReadPixelsImpl(Rect source, int destX, int destY, bool recalculateMipMaps) { }

	[Address(RVA = "0x1A137D0", Offset = "0x1A137D0", Length = "0x6C")]
	[Token(Token = "0x6000621")]
	private static void ReadPixelsImpl_Injected(IntPtr _unity_self, in Rect source, int destX, int destY, bool recalculateMipMaps) { }

	[Address(RVA = "0x1A14B20", Offset = "0x1A14B20", Length = "0x4")]
	[Token(Token = "0x6000612")]
	public bool Reinitialize(int width, int height, TextureFormat format, bool hasMipMap) { }

	[Address(RVA = "0x1A14ABC", Offset = "0x1A14ABC", Length = "0x64")]
	[Token(Token = "0x6000611")]
	public bool Reinitialize(int width, int height) { }

	[Address(RVA = "0x1A132BC", Offset = "0x1A132BC", Length = "0x90")]
	[NativeName("Reinitialize")]
	[Token(Token = "0x60005F4")]
	private bool ReinitializeImpl(int width, int height) { }

	[Address(RVA = "0x1A1334C", Offset = "0x1A1334C", Length = "0x54")]
	[Token(Token = "0x600061D")]
	private static bool ReinitializeImpl_Injected(IntPtr _unity_self, int width, int height) { }

	[Address(RVA = "0x1A1360C", Offset = "0x1A1360C", Length = "0xA8")]
	[FreeFunction(Name = "Texture2DScripting::ReinitializeWithTextureFormat", HasExplicitThis = True)]
	[Token(Token = "0x60005F7")]
	private bool ReinitializeWithTextureFormatImpl(int width, int height, TextureFormat textureFormat, bool hasMipMap) { }

	[Address(RVA = "0x1A136B4", Offset = "0x1A136B4", Length = "0x6C")]
	[Token(Token = "0x6000620")]
	private static bool ReinitializeWithTextureFormatImpl_Injected(IntPtr _unity_self, int width, int height, TextureFormat textureFormat, bool hasMipMap) { }

	[Address(RVA = "0x1A13CD0", Offset = "0x1A13CD0", Length = "0x110")]
	[FreeFunction("Texture2DScripting::SetAllPixels32", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x60005FD")]
	private void SetAllPixels32(Color32[] colors, int miplevel) { }

	[Address(RVA = "0x1A13DE0", Offset = "0x1A13DE0", Length = "0x54")]
	[Token(Token = "0x6000626")]
	private static void SetAllPixels32_Injected(IntPtr _unity_self, ref ManagedSpanWrapper colors, int miplevel) { }

	[Address(RVA = "0x1A14740", Offset = "0x1A14740", Length = "0x9C")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000609")]
	public void SetPixel(int x, int y, Color color) { }

	[Address(RVA = "0x1A133A0", Offset = "0x1A133A0", Length = "0xC0")]
	[NativeName("SetPixel")]
	[Token(Token = "0x60005F5")]
	private void SetPixelImpl(int image, int mip, int x, int y, Color color) { }

	[Address(RVA = "0x1A13460", Offset = "0x1A13460", Length = "0x74")]
	[Token(Token = "0x600061E")]
	private static void SetPixelImpl_Injected(IntPtr _unity_self, int image, int mip, int x, int y, in Color color) { }

	[Address(RVA = "0x1A14880", Offset = "0x1A14880", Length = "0x5C")]
	[ExcludeFromDocs]
	[Token(Token = "0x600060B")]
	public void SetPixels(Color[] colors) { }

	[Address(RVA = "0x1A147DC", Offset = "0x1A147DC", Length = "0xA4")]
	[Token(Token = "0x600060A")]
	public void SetPixels(int x, int y, int blockWidth, int blockHeight, Color[] colors, int miplevel) { }

	[Address(RVA = "0x1A14BD0", Offset = "0x1A14BD0", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000616")]
	public void SetPixels32(Color32[] colors) { }

	[Address(RVA = "0x1A14BCC", Offset = "0x1A14BCC", Length = "0x4")]
	[Token(Token = "0x6000615")]
	public void SetPixels32(Color32[] colors, int miplevel) { }

	[Address(RVA = "0x1A1383C", Offset = "0x1A1383C", Length = "0x148")]
	[FreeFunction(Name = "Texture2DScripting::SetPixels", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x60005F9")]
	private void SetPixelsImpl(int x, int y, int w, int h, Color[] pixel, int miplevel, int frame) { }

	[Address(RVA = "0x1A13984", Offset = "0x1A13984", Length = "0x8C")]
	[Token(Token = "0x6000622")]
	private static void SetPixelsImpl_Injected(IntPtr _unity_self, int x, int y, int w, int h, ref ManagedSpanWrapper pixel, int miplevel, int frame) { }

	[Address(RVA = "0x1A13FDC", Offset = "0x1A13FDC", Length = "0x134")]
	[Token(Token = "0x6000601")]
	internal bool ValidateFormat(GraphicsFormat format, int width, int height) { }

	[Address(RVA = "0x1A13F00", Offset = "0x1A13F00", Length = "0xDC")]
	[Token(Token = "0x6000600")]
	internal bool ValidateFormat(TextureFormat format, int width, int height) { }

}

