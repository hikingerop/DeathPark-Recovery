namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("Texture ({handle.index})")]
[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x2000271")]
public struct TextureHandle
{
	[Token(Token = "0x4000AD5")]
	private static TextureHandle s_NullHandle; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000AD6")]
	internal ResourceHandle handle; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000AD7")]
	private bool builtin; //Field offset: 0xC

	[Token(Token = "0x17000226")]
	public static TextureHandle nullHandle
	{
		[Address(RVA = "0x1978804", Offset = "0x1978804", Length = "0x58")]
		[Token(Token = "0x6001142")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1978FB0", Offset = "0x1978FB0", Length = "0x4")]
	[Token(Token = "0x600114C")]
	private static TextureHandle() { }

	[Address(RVA = "0x197885C", Offset = "0x197885C", Length = "0x18")]
	[Token(Token = "0x6001143")]
	internal TextureHandle(in ResourceHandle h) { }

	[Address(RVA = "0x1974E8C", Offset = "0x1974E8C", Length = "0x50")]
	[Token(Token = "0x6001144")]
	internal TextureHandle(int handle, bool shared = false, bool builtin = false) { }

	[Address(RVA = "0x1978804", Offset = "0x1978804", Length = "0x58")]
	[Token(Token = "0x6001142")]
	public static TextureHandle get_nullHandle() { }

	[Address(RVA = "0x1978F68", Offset = "0x1978F68", Length = "0x48")]
	[Token(Token = "0x600114B")]
	public TextureDesc GetDescriptor(RenderGraph renderGraph) { }

	[Address(RVA = "0x1978F60", Offset = "0x1978F60", Length = "0x8")]
	[Token(Token = "0x600114A")]
	internal bool IsBuiltin() { }

	[Address(RVA = "0x1978E90", Offset = "0x1978E90", Length = "0xD0")]
	[Token(Token = "0x6001149")]
	public bool IsValid() { }

	[Address(RVA = "0x1978874", Offset = "0x1978874", Length = "0x1AC")]
	[Token(Token = "0x6001145")]
	public static RenderTargetIdentifier op_Implicit(TextureHandle texture) { }

	[Address(RVA = "0x1978A20", Offset = "0x1978A20", Length = "0x17C")]
	[Token(Token = "0x6001146")]
	public static Texture op_Implicit(TextureHandle texture) { }

	[Address(RVA = "0x1978B9C", Offset = "0x1978B9C", Length = "0x17C")]
	[Token(Token = "0x6001147")]
	public static RenderTexture op_Implicit(TextureHandle texture) { }

	[Address(RVA = "0x1978D18", Offset = "0x1978D18", Length = "0x178")]
	[Token(Token = "0x6001148")]
	public static RTHandle op_Implicit(TextureHandle texture) { }

}

