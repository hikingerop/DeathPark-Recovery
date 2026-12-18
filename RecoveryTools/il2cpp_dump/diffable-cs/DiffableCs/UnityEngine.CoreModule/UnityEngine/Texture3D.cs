namespace UnityEngine;

[ExcludeFromPreset]
[NativeHeader("Runtime/Graphics/Texture3D.h")]
[Token(Token = "0x2000109")]
public sealed class Texture3D : Texture
{

	[Token(Token = "0x17000120")]
	public int depth
	{
		[Address(RVA = "0x1A157F8", Offset = "0x1A157F8", Length = "0x78")]
		[NativeName("GetTextureLayerCount")]
		[Token(Token = "0x6000640")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000121")]
	public virtual bool isReadable
	{
		[Address(RVA = "0x1A158AC", Offset = "0x1A158AC", Length = "0x78")]
		[Token(Token = "0x6000641")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x1A161FC", Offset = "0x1A161FC", Length = "0x164")]
	[Token(Token = "0x600064F")]
	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, int mipCount, IntPtr nativeTex, bool createUninitialized) { }

	[Address(RVA = "0x1A164D4", Offset = "0x1A164D4", Length = "0xC0")]
	[Token(Token = "0x6000652")]
	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, IntPtr nativeTex) { }

	[Address(RVA = "0x1A16414", Offset = "0x1A16414", Length = "0xC0")]
	[Token(Token = "0x6000651")]
	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, bool createUninitialized) { }

	[Address(RVA = "0x1A16360", Offset = "0x1A16360", Length = "0xB4")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000650")]
	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, bool mipChain) { }

	[Address(RVA = "0x1A15F28", Offset = "0x1A15F28", Length = "0x54")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000649")]
	public Texture3D(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags) { }

	[Address(RVA = "0x1A1601C", Offset = "0x1A1601C", Length = "0x64")]
	[ExcludeFromDocs]
	[Token(Token = "0x600064A")]
	public Texture3D(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags, int mipCount) { }

	[Address(RVA = "0x1A15F7C", Offset = "0x1A15F7C", Length = "0xA0")]
	[ExcludeFromDocs]
	[RequiredByNativeCode]
	[Token(Token = "0x600064B")]
	public Texture3D(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags) { }

	[Address(RVA = "0x1A16080", Offset = "0x1A16080", Length = "0xEC")]
	[ExcludeFromDocs]
	[Token(Token = "0x600064C")]
	public Texture3D(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	[Address(RVA = "0x1A161C0", Offset = "0x1A161C0", Length = "0x20")]
	[ExcludeFromDocs]
	[Token(Token = "0x600064D")]
	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, int mipCount) { }

	[Address(RVA = "0x1A161E0", Offset = "0x1A161E0", Length = "0x1C")]
	[Token(Token = "0x600064E")]
	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, int mipCount, IntPtr nativeTex) { }

	[Address(RVA = "0x1A16600", Offset = "0x1A16600", Length = "0xC")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000655")]
	public void Apply() { }

	[Address(RVA = "0x1A165F8", Offset = "0x1A165F8", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000654")]
	public void Apply(bool updateMipmaps) { }

	[Address(RVA = "0x1A16594", Offset = "0x1A16594", Length = "0x64")]
	[Token(Token = "0x6000653")]
	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	[Address(RVA = "0x1A15C24", Offset = "0x1A15C24", Length = "0x90")]
	[FreeFunction(Name = "Texture3DScripting::Apply", HasExplicitThis = True)]
	[Token(Token = "0x6000645")]
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	[Address(RVA = "0x1A15CB4", Offset = "0x1A15CB4", Length = "0x54")]
	[Token(Token = "0x600065C")]
	private static void ApplyImpl_Injected(IntPtr _unity_self, bool updateMipmaps, bool makeNoLongerReadable) { }

	[Address(RVA = "0x1A157F8", Offset = "0x1A157F8", Length = "0x78")]
	[NativeName("GetTextureLayerCount")]
	[Token(Token = "0x6000640")]
	public int get_depth() { }

	[Address(RVA = "0x1A15870", Offset = "0x1A15870", Length = "0x3C")]
	[Token(Token = "0x6000659")]
	private static int get_depth_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A158AC", Offset = "0x1A158AC", Length = "0x78")]
	[Token(Token = "0x6000641")]
	public virtual bool get_isReadable() { }

	[Address(RVA = "0x1A15924", Offset = "0x1A15924", Length = "0x3C")]
	[Token(Token = "0x600065A")]
	private static bool get_isReadable_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A15E74", Offset = "0x1A15E74", Length = "0x78")]
	[Token(Token = "0x6000648")]
	private IntPtr GetImageData() { }

	[Address(RVA = "0x1A15EEC", Offset = "0x1A15EEC", Length = "0x3C")]
	[Token(Token = "0x600065E")]
	private static IntPtr GetImageData_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0xF56FEC", Offset = "0xF56FEC", Length = "0x290")]
	[Token(Token = "0x6000657")]
	public NativeArray<T> GetPixelData(int mipLevel) { }

	[Address(RVA = "0x1A15B30", Offset = "0x1A15B30", Length = "0xF4")]
	[Token(Token = "0x6000644")]
	private static void Internal_Create(Texture3D mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex) { }

	[Address(RVA = "0x1A15A94", Offset = "0x1A15A94", Length = "0x9C")]
	[FreeFunction("Texture3DScripting::Create")]
	[Token(Token = "0x6000643")]
	private static bool Internal_CreateImpl(Texture3D mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex) { }

	[Address(RVA = "0x1A1660C", Offset = "0x1A1660C", Length = "0xAC")]
	[Token(Token = "0x6000656")]
	public void SetPixel(int x, int y, int z, Color color, int mipLevel) { }

	[Address(RVA = "0x1A15960", Offset = "0x1A15960", Length = "0xC0")]
	[NativeName("SetPixel")]
	[Token(Token = "0x6000642")]
	private void SetPixelImpl(int mip, int x, int y, int z, Color color) { }

	[Address(RVA = "0x1A15A20", Offset = "0x1A15A20", Length = "0x74")]
	[Token(Token = "0x600065B")]
	private static void SetPixelImpl_Injected(IntPtr _unity_self, int mip, int x, int y, int z, in Color color) { }

	[Address(RVA = "0x1A15E6C", Offset = "0x1A15E6C", Length = "0x8")]
	[Token(Token = "0x6000647")]
	public void SetPixels(Color[] colors) { }

	[Address(RVA = "0x1A15D08", Offset = "0x1A15D08", Length = "0x110")]
	[FreeFunction(Name = "Texture3DScripting::SetPixels", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000646")]
	public void SetPixels(Color[] colors, int miplevel) { }

	[Address(RVA = "0x1A15E18", Offset = "0x1A15E18", Length = "0x54")]
	[Token(Token = "0x600065D")]
	private static void SetPixels_Injected(IntPtr _unity_self, ref ManagedSpanWrapper colors, int miplevel) { }

	[Address(RVA = "0x1A1616C", Offset = "0x1A1616C", Length = "0x54")]
	[Token(Token = "0x6000658")]
	private static void ValidateIsNotCrunched(TextureCreationFlags flags) { }

}

