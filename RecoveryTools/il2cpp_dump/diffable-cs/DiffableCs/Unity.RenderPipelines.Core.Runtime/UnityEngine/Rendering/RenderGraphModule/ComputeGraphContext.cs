namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x2000240")]
public class ComputeGraphContext : IDerivedRendergraphContext
{
	[Token(Token = "0x4000A27")]
	internal static ComputeCommandBuffer computecmd; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A25")]
	private InternalRenderGraphContext wrappedContext; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A26")]
	public ComputeCommandBuffer cmd; //Field offset: 0x18

	[Token(Token = "0x170001FE")]
	public RenderGraphDefaultResources defaultResources
	{
		[Address(RVA = "0x19697E0", Offset = "0x19697E0", Length = "0x18")]
		[Token(Token = "0x6000F96")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170001FF")]
	public RenderGraphObjectPool renderGraphPool
	{
		[Address(RVA = "0x19697F8", Offset = "0x19697F8", Length = "0x18")]
		[Token(Token = "0x6000F97")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x19698B8", Offset = "0x19698B8", Length = "0x7C")]
	[Token(Token = "0x6000F9A")]
	private static ComputeGraphContext() { }

	[Address(RVA = "0x19698B0", Offset = "0x19698B0", Length = "0x8")]
	[Token(Token = "0x6000F99")]
	public ComputeGraphContext() { }

	[Address(RVA = "0x1969810", Offset = "0x1969810", Length = "0xA0")]
	[Token(Token = "0x6000F98")]
	public override void FromInternalContext(InternalRenderGraphContext context) { }

	[Address(RVA = "0x19697E0", Offset = "0x19697E0", Length = "0x18")]
	[Token(Token = "0x6000F96")]
	public RenderGraphDefaultResources get_defaultResources() { }

	[Address(RVA = "0x19697F8", Offset = "0x19697F8", Length = "0x18")]
	[Token(Token = "0x6000F97")]
	public RenderGraphObjectPool get_renderGraphPool() { }

}

