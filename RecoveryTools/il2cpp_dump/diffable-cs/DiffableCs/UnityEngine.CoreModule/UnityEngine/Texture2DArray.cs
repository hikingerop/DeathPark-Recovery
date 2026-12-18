namespace UnityEngine;

[ExcludeFromPreset]
[NativeHeader("Runtime/Graphics/Texture2DArray.h")]
[Token(Token = "0x200010A")]
public sealed class Texture2DArray : Texture
{

	[Token(Token = "0x17000122")]
	public static int allSlices
	{
		[Address(RVA = "0x1A166B8", Offset = "0x1A166B8", Length = "0x28")]
		[NativeName("GetAllTextureLayersIdentifier")]
		[Token(Token = "0x600065F")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000123")]
	public virtual bool isReadable
	{
		[Address(RVA = "0x1A166E0", Offset = "0x1A166E0", Length = "0x78")]
		[Token(Token = "0x6000660")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x1A16E1C", Offset = "0x1A16E1C", Length = "0x1C")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000669")]
	public Texture2DArray(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	[Address(RVA = "0x1A17388", Offset = "0x1A17388", Length = "0xB8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000670")]
	public Texture2DArray(int width, int height, int depth, TextureFormat textureFormat, bool mipChain) { }

	[Address(RVA = "0x1A172C4", Offset = "0x1A172C4", Length = "0xC4")]
	[Token(Token = "0x600066F")]
	public Texture2DArray(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, bool linear) { }

	[Address(RVA = "0x1A171FC", Offset = "0x1A171FC", Length = "0xC8")]
	[Token(Token = "0x600066E")]
	public Texture2DArray(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, bool linear, bool createUninitialized) { }

	[Address(RVA = "0x1A171DC", Offset = "0x1A171DC", Length = "0x20")]
	[Token(Token = "0x600066D")]
	public Texture2DArray(int width, int height, int depth, TextureFormat textureFormat, int mipCount, bool linear) { }

	[Address(RVA = "0x1A171C0", Offset = "0x1A171C0", Length = "0x1C")]
	[Token(Token = "0x600066C")]
	public Texture2DArray(int width, int height, int depth, TextureFormat textureFormat, int mipCount, bool linear, bool createUninitialized) { }

	[Address(RVA = "0x1A16CA4", Offset = "0x1A16CA4", Length = "0x54")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000665")]
	public Texture2DArray(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags) { }

	[Address(RVA = "0x1A16DA8", Offset = "0x1A16DA8", Length = "0x74")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000666")]
	public Texture2DArray(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags, int mipCount) { }

	[Address(RVA = "0x1A16E38", Offset = "0x1A16E38", Length = "0x74")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000667")]
	public Texture2DArray(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags, int mipCount, MipmapLimitDescriptor mipmapLimitDescriptor) { }

	[Address(RVA = "0x1A16CF8", Offset = "0x1A16CF8", Length = "0xB0")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000668")]
	public Texture2DArray(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags) { }

	[Address(RVA = "0x1A17018", Offset = "0x1A17018", Length = "0x1A8")]
	[Token(Token = "0x600066B")]
	public Texture2DArray(int width, int height, int depth, TextureFormat textureFormat, int mipCount, bool linear, bool createUninitialized, MipmapLimitDescriptor mipmapLimitDescriptor) { }

	[Address(RVA = "0x1A16EAC", Offset = "0x1A16EAC", Length = "0x118")]
	[ExcludeFromDocs]
	[Token(Token = "0x600066A")]
	public Texture2DArray(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags, int mipCount, MipmapLimitDescriptor mipmapLimitDescriptor) { }

	[Address(RVA = "0x1A166B8", Offset = "0x1A166B8", Length = "0x28")]
	[NativeName("GetAllTextureLayersIdentifier")]
	[Token(Token = "0x600065F")]
	public static int get_allSlices() { }

	[Address(RVA = "0x1A166E0", Offset = "0x1A166E0", Length = "0x78")]
	[Token(Token = "0x6000660")]
	public virtual bool get_isReadable() { }

	[Address(RVA = "0x1A16758", Offset = "0x1A16758", Length = "0x3C")]
	[Token(Token = "0x6000672")]
	private static bool get_isReadable_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A16A20", Offset = "0x1A16A20", Length = "0x74")]
	[Token(Token = "0x6000662")]
	private static void Internal_Create(Texture2DArray mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, bool ignoreMipmapLimit, string mipmapLimitGroupName) { }

	[Address(RVA = "0x1A16794", Offset = "0x1A16794", Length = "0x1E4")]
	[FreeFunction("Texture2DArrayScripting::Create")]
	[Token(Token = "0x6000661")]
	private static bool Internal_CreateImpl(Texture2DArray mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, bool ignoreMipmapLimit, string mipmapLimitGroupName) { }

	[Address(RVA = "0x1A16978", Offset = "0x1A16978", Length = "0xA8")]
	[Token(Token = "0x6000673")]
	private static bool Internal_CreateImpl_Injected(Texture2DArray mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, bool ignoreMipmapLimit, ref ManagedSpanWrapper mipmapLimitGroupName) { }

	[Address(RVA = "0x1A16B70", Offset = "0x1A16B70", Length = "0x134")]
	[Token(Token = "0x6000664")]
	internal bool ValidateFormat(GraphicsFormat format, int width, int height) { }

	[Address(RVA = "0x1A16A94", Offset = "0x1A16A94", Length = "0xDC")]
	[Token(Token = "0x6000663")]
	internal bool ValidateFormat(TextureFormat format, int width, int height) { }

	[Address(RVA = "0x1A16FC4", Offset = "0x1A16FC4", Length = "0x54")]
	[Token(Token = "0x6000671")]
	private static void ValidateIsNotCrunched(TextureCreationFlags flags) { }

}

