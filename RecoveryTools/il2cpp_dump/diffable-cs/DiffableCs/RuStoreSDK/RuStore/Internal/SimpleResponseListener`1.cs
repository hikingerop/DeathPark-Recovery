namespace RuStore.Internal;

[Token(Token = "0x200005E")]
public class SimpleResponseListener : ErrorListener
{
	[CompilerGenerated]
	[Token(Token = "0x200005F")]
	private sealed class <>c__DisplayClass2_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000DA")]
		public SimpleResponseListener<T> <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000DB")]
		public T response; //Field offset: 0x0

		[Address(RVA = "0xF6DEEC", Offset = "0xF6DEEC", Length = "0x8")]
		[Token(Token = "0x6000129")]
		public <>c__DisplayClass2_0() { }

		[Address(RVA = "0xF6DEF4", Offset = "0xF6DEF4", Length = "0x104")]
		[Token(Token = "0x600012A")]
		internal void <OnSuccess>b__0() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000D9")]
	private Action<T> onSuccessAction; //Field offset: 0x0

	[Address(RVA = "0x104DA7C", Offset = "0x104DA7C", Length = "0x28")]
	[Token(Token = "0x6000127")]
	public SimpleResponseListener`1(string className, Action<RuStoreError> onFailure, Action<T> onSuccess) { }

	[Address(RVA = "0x104DAA4", Offset = "0x104DAA4", Length = "0x1A0")]
	[Token(Token = "0x6000128")]
	public void OnSuccess(T response) { }

}

