namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("Res({handle.index}) : {loadAction} : {storeAction} : {memoryless}")]
[Token(Token = "0x200028F")]
internal struct NativePassAttachment
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000BAD")]
	public ResourceHandle handle; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000BAE")]
	public RenderBufferLoadAction loadAction; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000BAF")]
	public RenderBufferStoreAction storeAction; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000BB0")]
	public bool memoryless; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000BB1")]
	public int mipLevel; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000BB2")]
	public int depthSlice; //Field offset: 0x1C

}

