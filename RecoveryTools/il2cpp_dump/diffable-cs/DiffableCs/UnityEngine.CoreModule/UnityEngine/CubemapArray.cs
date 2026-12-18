namespace UnityEngine;

[ExcludeFromPreset]
[NativeHeader("Runtime/Graphics/CubemapArrayTexture.h")]
[Token(Token = "0x200010B")]
public sealed class CubemapArray : Texture
{

	[Token(Token = "0x17000124")]
	public virtual bool isReadable
	{
		[Address(RVA = "0x1A17440", Offset = "0x1A17440", Length = "0x78")]
		[Token(Token = "0x6000674")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x1A17B3C", Offset = "0x1A17B3C", Length = "0x16C")]
	[Token(Token = "0x600067E")]
	public CubemapArray(int width, int cubemapCount, TextureFormat textureFormat, int mipCount, bool linear, bool createUninitialized) { }

	[Address(RVA = "0x1A17E04", Offset = "0x1A17E04", Length = "0xA0")]
	[Token(Token = "0x6000682")]
	public CubemapArray(int width, int cubemapCount, TextureFormat textureFormat, bool mipChain) { }

	[Address(RVA = "0x1A17D60", Offset = "0x1A17D60", Length = "0xA4")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000681")]
	public CubemapArray(int width, int cubemapCount, TextureFormat textureFormat, bool mipChain, bool linear) { }

	[Address(RVA = "0x1A178CC", Offset = "0x1A178CC", Length = "0x4C")]
	[ExcludeFromDocs]
	[Token(Token = "0x600067A")]
	public CubemapArray(int width, int cubemapCount, DefaultFormat format, TextureCreationFlags flags) { }

	[Address(RVA = "0x1A179A8", Offset = "0x1A179A8", Length = "0x54")]
	[ExcludeFromDocs]
	[Token(Token = "0x600067B")]
	public CubemapArray(int width, int cubemapCount, DefaultFormat format, TextureCreationFlags flags, int mipCount) { }

	[Address(RVA = "0x1A17918", Offset = "0x1A17918", Length = "0x90")]
	[RequiredByNativeCode]
	[Token(Token = "0x600067C")]
	public CubemapArray(int width, int cubemapCount, GraphicsFormat format, TextureCreationFlags flags) { }

	[Address(RVA = "0x1A179FC", Offset = "0x1A179FC", Length = "0xEC")]
	[ExcludeFromDocs]
	[Token(Token = "0x600067D")]
	public CubemapArray(int width, int cubemapCount, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	[Address(RVA = "0x1A17CA8", Offset = "0x1A17CA8", Length = "0x8")]
	[Token(Token = "0x600067F")]
	public CubemapArray(int width, int cubemapCount, TextureFormat textureFormat, int mipCount, bool linear) { }

	[Address(RVA = "0x1A17CB0", Offset = "0x1A17CB0", Length = "0xB0")]
	[Token(Token = "0x6000680")]
	public CubemapArray(int width, int cubemapCount, TextureFormat textureFormat, bool mipChain, bool linear, bool createUninitialized) { }

	[Address(RVA = "0x1A17F08", Offset = "0x1A17F08", Length = "0xC")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000684")]
	public void Apply() { }

	[Address(RVA = "0x1A17EA4", Offset = "0x1A17EA4", Length = "0x64")]
	[Token(Token = "0x6000683")]
	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	[Address(RVA = "0x1A1764C", Offset = "0x1A1764C", Length = "0x90")]
	[FreeFunction(Name = "CubemapArrayScripting::Apply", HasExplicitThis = True)]
	[Token(Token = "0x6000677")]
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	[Address(RVA = "0x1A176DC", Offset = "0x1A176DC", Length = "0x54")]
	[Token(Token = "0x6000687")]
	private static void ApplyImpl_Injected(IntPtr _unity_self, bool updateMipmaps, bool makeNoLongerReadable) { }

	[Address(RVA = "0x1A17440", Offset = "0x1A17440", Length = "0x78")]
	[Token(Token = "0x6000674")]
	public virtual bool get_isReadable() { }

	[Address(RVA = "0x1A174B8", Offset = "0x1A174B8", Length = "0x3C")]
	[Token(Token = "0x6000686")]
	private static bool get_isReadable_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A17578", Offset = "0x1A17578", Length = "0xD4")]
	[Token(Token = "0x6000676")]
	private static void Internal_Create(CubemapArray mono, int ext, int count, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags) { }

	[Address(RVA = "0x1A174F4", Offset = "0x1A174F4", Length = "0x84")]
	[FreeFunction("CubemapArrayScripting::Create")]
	[Token(Token = "0x6000675")]
	private static bool Internal_CreateImpl(CubemapArray mono, int ext, int count, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags) { }

	[Address(RVA = "0x1A17730", Offset = "0x1A17730", Length = "0x128")]
	[FreeFunction(Name = "CubemapArrayScripting::SetPixels", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000678")]
	public void SetPixels(Color[] colors, CubemapFace face, int arrayElement, int miplevel) { }

	[Address(RVA = "0x1A178C4", Offset = "0x1A178C4", Length = "0x8")]
	[Token(Token = "0x6000679")]
	public void SetPixels(Color[] colors, CubemapFace face, int arrayElement) { }

	[Address(RVA = "0x1A17858", Offset = "0x1A17858", Length = "0x6C")]
	[Token(Token = "0x6000688")]
	private static void SetPixels_Injected(IntPtr _unity_self, ref ManagedSpanWrapper colors, CubemapFace face, int arrayElement, int miplevel) { }

	[Address(RVA = "0x1A17AE8", Offset = "0x1A17AE8", Length = "0x54")]
	[Token(Token = "0x6000685")]
	private static void ValidateIsNotCrunched(TextureCreationFlags flags) { }

}

