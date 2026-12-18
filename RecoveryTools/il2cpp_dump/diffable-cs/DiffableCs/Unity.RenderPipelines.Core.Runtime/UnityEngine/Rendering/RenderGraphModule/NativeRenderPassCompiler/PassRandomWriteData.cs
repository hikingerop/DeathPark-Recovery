namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("PassRandomWriteData: Res({resource.index}):{index}:{preserveCounterValue}")]
[Token(Token = "0x200028C")]
internal struct PassRandomWriteData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B84")]
	public ResourceHandle resource; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000B85")]
	public int index; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B86")]
	public bool preserveCounterValue; //Field offset: 0x10

	[Address(RVA = "0x1988070", Offset = "0x1988070", Length = "0x88")]
	[Token(Token = "0x60011CE")]
	public virtual int GetHashCode() { }

}

