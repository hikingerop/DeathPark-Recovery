namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("PassFragmentData: Res({resource.index}):{accessFlags}")]
[Token(Token = "0x200028B")]
internal struct PassFragmentData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B80")]
	public ResourceHandle resource; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000B81")]
	public AccessFlags accessFlags; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B82")]
	public int mipLevel; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000B83")]
	public int depthSlice; //Field offset: 0x14

	[Address(RVA = "0x1987F20", Offset = "0x1987F20", Length = "0xB8")]
	[Token(Token = "0x60011CC")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1987FD8", Offset = "0x1987FD8", Length = "0x98")]
	[Token(Token = "0x60011CD")]
	public static bool SameSubResource(in PassFragmentData x, in PassFragmentData y) { }

}

