namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("{reason} : {passId}")]
[Token(Token = "0x2000291")]
internal struct LoadAudit
{
	[Token(Token = "0x4000BBB")]
	public static readonly String[] LoadReasonMessages; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000BBC")]
	public LoadReason reason; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000BBD")]
	public int passId; //Field offset: 0x4

	[Address(RVA = "0x1988A14", Offset = "0x1988A14", Length = "0x14C")]
	[Token(Token = "0x60011E1")]
	private static LoadAudit() { }

	[Address(RVA = "0x1988A0C", Offset = "0x1988A0C", Length = "0x8")]
	[Token(Token = "0x60011E0")]
	public LoadAudit(LoadReason setReason, int setPassId = -1) { }

}

