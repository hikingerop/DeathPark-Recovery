namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("{reason} : {passId} / MSAA {msaaReason} : {msaaPassId}")]
[Token(Token = "0x2000293")]
internal struct StoreAudit
{
	[Token(Token = "0x4000BC7")]
	public static readonly String[] StoreReasonMessages; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000BC8")]
	public StoreReason reason; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000BC9")]
	public int passId; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000BCA")]
	public StoreReason msaaReason; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000BCB")]
	public int msaaPassId; //Field offset: 0xC

	[Address(RVA = "0x1988B6C", Offset = "0x1988B6C", Length = "0x170")]
	[Token(Token = "0x60011E3")]
	private static StoreAudit() { }

	[Address(RVA = "0x1988B60", Offset = "0x1988B60", Length = "0xC")]
	[Token(Token = "0x60011E2")]
	public StoreAudit(StoreReason setReason, int setPassId = -1, StoreReason setMsaaReason = 6, int setMsaaPassId = -1) { }

}

