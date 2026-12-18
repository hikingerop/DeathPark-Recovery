namespace UnityEngine.Rendering;

[Token(Token = "0x2000042")]
public sealed class PerformDynamicRes : MulticastDelegate
{

	[Address(RVA = "0x18E3EF4", Offset = "0x18E3EF4", Length = "0x88")]
	[Token(Token = "0x6000451")]
	public PerformDynamicRes(object object, IntPtr method) { }

	[Address(RVA = "0x18E3F90", Offset = "0x18E3F90", Length = "0x1C")]
	[Token(Token = "0x6000453")]
	public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

	[Address(RVA = "0x18E3FAC", Offset = "0x18E3FAC", Length = "0x28")]
	[Token(Token = "0x6000454")]
	public override float EndInvoke(IAsyncResult result) { }

	[Address(RVA = "0x18E3F7C", Offset = "0x18E3F7C", Length = "0x14")]
	[Token(Token = "0x6000452")]
	public override float Invoke() { }

}

