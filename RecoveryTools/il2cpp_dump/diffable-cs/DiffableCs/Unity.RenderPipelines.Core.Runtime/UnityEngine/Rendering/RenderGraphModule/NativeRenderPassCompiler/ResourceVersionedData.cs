namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[Token(Token = "0x2000299")]
internal struct ResourceVersionedData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000BFE")]
	public bool written; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000BFF")]
	public int writePassId; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000C00")]
	public int numReaders; //Field offset: 0x8

	[Address(RVA = "0x198BA70", Offset = "0x198BA70", Length = "0x13C")]
	[Token(Token = "0x60011F9")]
	public void RegisterReadingPass(CompilerContextData ctx, ResourceHandle h, int passId, int index) { }

	[Address(RVA = "0x198BBAC", Offset = "0x198BBAC", Length = "0x240")]
	[Token(Token = "0x60011FA")]
	public void RemoveReadingPass(CompilerContextData ctx, ResourceHandle h, int passId) { }

	[Address(RVA = "0x198BA60", Offset = "0x198BA60", Length = "0x10")]
	[Token(Token = "0x60011F8")]
	public void SetWritingPass(CompilerContextData ctx, ResourceHandle h, int passId) { }

}

