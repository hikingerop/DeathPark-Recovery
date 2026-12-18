namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x200023E")]
public struct RenderGraphContext : IDerivedRendergraphContext
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A21")]
	private InternalRenderGraphContext wrappedContext; //Field offset: 0x0

	[Token(Token = "0x170001F9")]
	public CommandBuffer cmd
	{
		[Address(RVA = "0x1969604", Offset = "0x1969604", Length = "0x18")]
		[Token(Token = "0x6000F8F")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170001FB")]
	public RenderGraphDefaultResources defaultResources
	{
		[Address(RVA = "0x196967C", Offset = "0x196967C", Length = "0x18")]
		[Token(Token = "0x6000F91")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170001F8")]
	public ScriptableRenderContext renderContext
	{
		[Address(RVA = "0x196964C", Offset = "0x196964C", Length = "0x18")]
		[Token(Token = "0x6000F8E")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170001FA")]
	public RenderGraphObjectPool renderGraphPool
	{
		[Address(RVA = "0x1969664", Offset = "0x1969664", Length = "0x18")]
		[Token(Token = "0x6000F90")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1969644", Offset = "0x1969644", Length = "0x8")]
	[Token(Token = "0x6000F8D")]
	public override void FromInternalContext(InternalRenderGraphContext context) { }

	[Address(RVA = "0x1969604", Offset = "0x1969604", Length = "0x18")]
	[Token(Token = "0x6000F8F")]
	public CommandBuffer get_cmd() { }

	[Address(RVA = "0x196967C", Offset = "0x196967C", Length = "0x18")]
	[Token(Token = "0x6000F91")]
	public RenderGraphDefaultResources get_defaultResources() { }

	[Address(RVA = "0x196964C", Offset = "0x196964C", Length = "0x18")]
	[Token(Token = "0x6000F8E")]
	public ScriptableRenderContext get_renderContext() { }

	[Address(RVA = "0x1969664", Offset = "0x1969664", Length = "0x18")]
	[Token(Token = "0x6000F90")]
	public RenderGraphObjectPool get_renderGraphPool() { }

}

