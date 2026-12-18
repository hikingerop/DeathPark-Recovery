namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x2000270")]
internal struct TextureAccess
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000AD1")]
	public TextureHandle textureHandle; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AD2")]
	public int mipLevel; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000AD3")]
	public int depthSlice; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AD4")]
	public AccessFlags flags; //Field offset: 0x18

	[Address(RVA = "0x197058C", Offset = "0x197058C", Length = "0x10")]
	[Token(Token = "0x6001141")]
	public TextureAccess(TextureHandle handle, AccessFlags flags, int mipLevel, int depthSlice) { }

}

