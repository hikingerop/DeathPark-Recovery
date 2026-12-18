namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x2000241")]
public class UnsafeGraphContext : IDerivedRendergraphContext
{
	[Token(Token = "0x4000A2A")]
	internal static UnsafeCommandBuffer unsCmd; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A28")]
	private InternalRenderGraphContext wrappedContext; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A29")]
	public UnsafeCommandBuffer cmd; //Field offset: 0x18

	[Token(Token = "0x17000200")]
	public RenderGraphDefaultResources defaultResources
	{
		[Address(RVA = "0x1969934", Offset = "0x1969934", Length = "0x18")]
		[Token(Token = "0x6000F9B")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000201")]
	public RenderGraphObjectPool renderGraphPool
	{
		[Address(RVA = "0x196994C", Offset = "0x196994C", Length = "0x18")]
		[Token(Token = "0x6000F9C")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1969A0C", Offset = "0x1969A0C", Length = "0x7C")]
	[Token(Token = "0x6000F9F")]
	private static UnsafeGraphContext() { }

	[Address(RVA = "0x1969A04", Offset = "0x1969A04", Length = "0x8")]
	[Token(Token = "0x6000F9E")]
	public UnsafeGraphContext() { }

	[Address(RVA = "0x1969964", Offset = "0x1969964", Length = "0xA0")]
	[Token(Token = "0x6000F9D")]
	public override void FromInternalContext(InternalRenderGraphContext context) { }

	[Address(RVA = "0x1969934", Offset = "0x1969934", Length = "0x18")]
	[Token(Token = "0x6000F9B")]
	public RenderGraphDefaultResources get_defaultResources() { }

	[Address(RVA = "0x196994C", Offset = "0x196994C", Length = "0x18")]
	[Token(Token = "0x6000F9C")]
	public RenderGraphObjectPool get_renderGraphPool() { }

}

