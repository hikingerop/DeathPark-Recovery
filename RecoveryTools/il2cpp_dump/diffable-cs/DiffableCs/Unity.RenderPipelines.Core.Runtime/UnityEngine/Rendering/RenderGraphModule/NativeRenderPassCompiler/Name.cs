namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[Token(Token = "0x2000281")]
internal struct Name
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B48")]
	public readonly string name; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B49")]
	public readonly int utf8ByteCount; //Field offset: 0x8

	[Address(RVA = "0x197CCA4", Offset = "0x197CCA4", Length = "0xA8")]
	[Token(Token = "0x6001189")]
	public Name(string name, bool computeUTF8ByteCount = false) { }

}

