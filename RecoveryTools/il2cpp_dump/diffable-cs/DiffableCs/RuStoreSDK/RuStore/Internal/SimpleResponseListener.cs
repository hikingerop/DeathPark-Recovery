namespace RuStore.Internal;

[Token(Token = "0x200005D")]
public class SimpleResponseListener : ErrorListener
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000D8")]
	private Action onSuccessAction; //Field offset: 0x28

	[Address(RVA = "0x139F168", Offset = "0x139F168", Length = "0x24")]
	[Token(Token = "0x6000124")]
	public SimpleResponseListener(string className, Action<RuStoreError> onFailure, Action onSuccess) { }

	[Address(RVA = "0x13A8D00", Offset = "0x13A8D00", Length = "0x20")]
	[CompilerGenerated]
	[Token(Token = "0x6000126")]
	private void <OnSuccess>b__2_0() { }

	[Address(RVA = "0x13A8C84", Offset = "0x13A8C84", Length = "0x7C")]
	[Token(Token = "0x6000125")]
	public void OnSuccess() { }

}

