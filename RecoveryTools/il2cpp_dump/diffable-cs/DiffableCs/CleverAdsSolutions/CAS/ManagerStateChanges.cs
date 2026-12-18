namespace CAS;

[Token(Token = "0x200000D")]
internal sealed class ManagerStateChanges : MulticastDelegate
{

	[Address(RVA = "0xEC50C4", Offset = "0xEC50C4", Length = "0x8C")]
	[Token(Token = "0x6000099")]
	public ManagerStateChanges(object object, IntPtr method) { }

	[Address(RVA = "0xEC5164", Offset = "0xEC5164", Length = "0x70")]
	[Token(Token = "0x600009B")]
	public override IAsyncResult BeginInvoke(int index, CASManagerBase manager, AsyncCallback callback, object object) { }

	[Address(RVA = "0xEC51D4", Offset = "0xEC51D4", Length = "0xC")]
	[Token(Token = "0x600009C")]
	public override void EndInvoke(IAsyncResult result) { }

	[Address(RVA = "0xEC5150", Offset = "0xEC5150", Length = "0x14")]
	[Token(Token = "0x600009A")]
	public override void Invoke(int index, CASManagerBase manager) { }

}

