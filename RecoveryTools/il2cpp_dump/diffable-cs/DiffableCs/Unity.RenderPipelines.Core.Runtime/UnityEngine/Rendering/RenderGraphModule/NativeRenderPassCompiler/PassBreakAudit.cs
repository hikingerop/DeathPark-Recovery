namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("{reason} : {breakPass}")]
[Token(Token = "0x2000295")]
internal struct PassBreakAudit
{
	[Token(Token = "0x4000BDB")]
	public static readonly String[] BreakReasonMessages; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000BD9")]
	public PassBreakReason reason; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000BDA")]
	public int breakPass; //Field offset: 0x4

	[Address(RVA = "0x1988CE4", Offset = "0x1988CE4", Length = "0x260")]
	[Token(Token = "0x60011E5")]
	private static PassBreakAudit() { }

	[Address(RVA = "0x1988CDC", Offset = "0x1988CDC", Length = "0x8")]
	[Token(Token = "0x60011E4")]
	public PassBreakAudit(PassBreakReason reason, int breakPass) { }

}

