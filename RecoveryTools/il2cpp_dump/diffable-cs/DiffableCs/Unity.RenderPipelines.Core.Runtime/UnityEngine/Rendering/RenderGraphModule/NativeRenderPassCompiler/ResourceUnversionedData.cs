namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[Token(Token = "0x2000298")]
internal struct ResourceUnversionedData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000BEE")]
	public readonly bool isImported; //Field offset: 0x0
	[FieldOffset(Offset = "0x1")]
	[Token(Token = "0x4000BEF")]
	public bool isShared; //Field offset: 0x1
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000BF0")]
	public int tag; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000BF1")]
	public int lastUsePassID; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000BF2")]
	public int lastWritePassID; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000BF3")]
	public int firstUsePassID; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000BF4")]
	public bool memoryLess; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000BF5")]
	public readonly int width; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000BF6")]
	public readonly int height; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000BF7")]
	public readonly int volumeDepth; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000BF8")]
	public readonly int msaaSamples; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000BF9")]
	public readonly GraphicsFormat graphicsFormat; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000BFA")]
	public int latestVersionNumber; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000BFB")]
	public readonly bool clear; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x4000BFC")]
	public readonly bool discard; //Field offset: 0x31
	[FieldOffset(Offset = "0x32")]
	[Token(Token = "0x4000BFD")]
	public readonly bool bindMS; //Field offset: 0x32

	[Address(RVA = "0x198B960", Offset = "0x198B960", Length = "0x5C")]
	[Token(Token = "0x60011F4")]
	public ResourceUnversionedData(IRenderGraphResource rll, ref RenderTargetInfo info, ref TextureDesc desc, bool isResourceShared) { }

	[Address(RVA = "0x198B9BC", Offset = "0x198B9BC", Length = "0x48")]
	[Token(Token = "0x60011F5")]
	public ResourceUnversionedData(IRenderGraphResource rll, ref BufferDesc _, bool isResourceShared) { }

	[Address(RVA = "0x198BA04", Offset = "0x198BA04", Length = "0x48")]
	[Token(Token = "0x60011F6")]
	public ResourceUnversionedData(IRenderGraphResource rll, ref RayTracingAccelerationStructureDesc _, bool isResourceShared) { }

	[Address(RVA = "0x198B93C", Offset = "0x198B93C", Length = "0x24")]
	[Token(Token = "0x60011F3")]
	public string GetName(CompilerContextData ctx, ResourceHandle h) { }

	[Address(RVA = "0x198BA4C", Offset = "0x198BA4C", Length = "0x14")]
	[Token(Token = "0x60011F7")]
	public void InitializeNullResource() { }

}

