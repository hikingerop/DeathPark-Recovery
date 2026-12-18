namespace UnityEngine;

[ExcludeFromPreset]
[NativeHeader("Runtime/Graphics/CubemapTexture.h")]
[Token(Token = "0x2000108")]
public sealed class Cubemap : Texture
{

	[Token(Token = "0x1700011F")]
	public virtual bool isReadable
	{
		[Address(RVA = "0x1A14E14", Offset = "0x1A14E14", Length = "0x78")]
		[Token(Token = "0x600062B")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x1A15434", Offset = "0x1A15434", Length = "0x15C")]
	[Token(Token = "0x6000633")]
	internal Cubemap(int width, TextureFormat textureFormat, int mipCount, IntPtr nativeTex, bool createUninitialized) { }

	[Address(RVA = "0x1A151F4", Offset = "0x1A151F4", Length = "0x3C")]
	[ExcludeFromDocs]
	[Token(Token = "0x600062F")]
	public Cubemap(int width, DefaultFormat format, TextureCreationFlags flags) { }

	[Address(RVA = "0x1A152B8", Offset = "0x1A152B8", Length = "0x4C")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000630")]
	public Cubemap(int width, DefaultFormat format, TextureCreationFlags flags, int mipCount) { }

	[Address(RVA = "0x1A15230", Offset = "0x1A15230", Length = "0x88")]
	[ExcludeFromDocs]
	[RequiredByNativeCode]
	[Token(Token = "0x6000631")]
	public Cubemap(int width, GraphicsFormat format, TextureCreationFlags flags) { }

	[Address(RVA = "0x1A15304", Offset = "0x1A15304", Length = "0xDC")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000632")]
	public Cubemap(int width, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	[Address(RVA = "0x1A15590", Offset = "0x1A15590", Length = "0x90")]
	[Token(Token = "0x6000634")]
	public Cubemap(int width, TextureFormat textureFormat, bool mipChain) { }

	[Address(RVA = "0x1A15620", Offset = "0x1A15620", Length = "0x9C")]
	[Token(Token = "0x6000635")]
	public Cubemap(int width, TextureFormat textureFormat, bool mipChain, bool createUninitialized) { }

	[Address(RVA = "0x1A156BC", Offset = "0x1A156BC", Length = "0xC")]
	[Token(Token = "0x6000636")]
	public Cubemap(int width, TextureFormat format, int mipCount) { }

	[Address(RVA = "0x1A156C8", Offset = "0x1A156C8", Length = "0xC")]
	[Token(Token = "0x6000637")]
	public Cubemap(int width, TextureFormat format, int mipCount, bool createUninitialized) { }

	[Address(RVA = "0x1A157EC", Offset = "0x1A157EC", Length = "0xC")]
	[ExcludeFromDocs]
	[Token(Token = "0x600063B")]
	public void Apply() { }

	[Address(RVA = "0x1A15788", Offset = "0x1A15788", Length = "0x64")]
	[Token(Token = "0x600063A")]
	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	[Address(RVA = "0x1A14D30", Offset = "0x1A14D30", Length = "0x90")]
	[FreeFunction(Name = "CubemapScripting::Apply", HasExplicitThis = True)]
	[Token(Token = "0x600062A")]
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	[Address(RVA = "0x1A14DC0", Offset = "0x1A14DC0", Length = "0x54")]
	[Token(Token = "0x600063D")]
	private static void ApplyImpl_Injected(IntPtr _unity_self, bool updateMipmaps, bool makeNoLongerReadable) { }

	[Address(RVA = "0x1A14E14", Offset = "0x1A14E14", Length = "0x78")]
	[Token(Token = "0x600062B")]
	public virtual bool get_isReadable() { }

	[Address(RVA = "0x1A14E8C", Offset = "0x1A14E8C", Length = "0x3C")]
	[Token(Token = "0x600063E")]
	private static bool get_isReadable_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A14C5C", Offset = "0x1A14C5C", Length = "0xD4")]
	[Token(Token = "0x6000629")]
	private static void Internal_Create(Cubemap mono, int ext, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex) { }

	[Address(RVA = "0x1A14BD8", Offset = "0x1A14BD8", Length = "0x84")]
	[FreeFunction("CubemapScripting::Create")]
	[Token(Token = "0x6000628")]
	private static bool Internal_CreateImpl(Cubemap mono, int ext, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex) { }

	[Address(RVA = "0x1A156DC", Offset = "0x1A156DC", Length = "0xAC")]
	[Token(Token = "0x6000639")]
	public void SetPixel(CubemapFace face, int x, int y, Color color, int mip) { }

	[Address(RVA = "0x1A156D4", Offset = "0x1A156D4", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000638")]
	public void SetPixel(CubemapFace face, int x, int y, Color color) { }

	[Address(RVA = "0x1A14EC8", Offset = "0x1A14EC8", Length = "0xC0")]
	[NativeName("SetPixel")]
	[Token(Token = "0x600062C")]
	private void SetPixelImpl(int image, int mip, int x, int y, Color color) { }

	[Address(RVA = "0x1A14F88", Offset = "0x1A14F88", Length = "0x74")]
	[Token(Token = "0x600063F")]
	private static void SetPixelImpl_Injected(IntPtr _unity_self, int image, int mip, int x, int y, in Color color) { }

	[Address(RVA = "0x1A150CC", Offset = "0x1A150CC", Length = "0x128")]
	[Token(Token = "0x600062E")]
	internal bool ValidateFormat(GraphicsFormat format, int width) { }

	[Address(RVA = "0x1A14FFC", Offset = "0x1A14FFC", Length = "0xD0")]
	[Token(Token = "0x600062D")]
	internal bool ValidateFormat(TextureFormat format, int width) { }

	[Address(RVA = "0x1A153E0", Offset = "0x1A153E0", Length = "0x54")]
	[Token(Token = "0x600063C")]
	private static void ValidateIsNotCrunched(TextureCreationFlags flags) { }

}

