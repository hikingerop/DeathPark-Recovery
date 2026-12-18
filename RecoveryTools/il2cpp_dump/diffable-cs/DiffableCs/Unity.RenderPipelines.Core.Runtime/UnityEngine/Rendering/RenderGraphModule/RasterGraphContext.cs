namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x200023F")]
public struct RasterGraphContext : IDerivedRendergraphContext
{
	[Token(Token = "0x4000A24")]
	internal static RasterCommandBuffer rastercmd; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A22")]
	private InternalRenderGraphContext wrappedContext; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000A23")]
	public RasterCommandBuffer cmd; //Field offset: 0x8

	[Token(Token = "0x170001FC")]
	public RenderGraphDefaultResources defaultResources
	{
		[Address(RVA = "0x1969694", Offset = "0x1969694", Length = "0x18")]
		[Token(Token = "0x6000F92")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170001FD")]
	public RenderGraphObjectPool renderGraphPool
	{
		[Address(RVA = "0x19696AC", Offset = "0x19696AC", Length = "0x18")]
		[Token(Token = "0x6000F93")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1969764", Offset = "0x1969764", Length = "0x7C")]
	[Token(Token = "0x6000F95")]
	private static RasterGraphContext() { }

	[Address(RVA = "0x19696C4", Offset = "0x19696C4", Length = "0xA0")]
	[Token(Token = "0x6000F94")]
	public override void FromInternalContext(InternalRenderGraphContext context) { }

	[Address(RVA = "0x1969694", Offset = "0x1969694", Length = "0x18")]
	[Token(Token = "0x6000F92")]
	public RenderGraphDefaultResources get_defaultResources() { }

	[Address(RVA = "0x19696AC", Offset = "0x19696AC", Length = "0x18")]
	[Token(Token = "0x6000F93")]
	public RenderGraphObjectPool get_renderGraphPool() { }

}

