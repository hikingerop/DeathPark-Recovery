namespace RuStore.Internal;

[Token(Token = "0x200005B")]
public abstract class ResponseListener : ErrorListener
{
	[CompilerGenerated]
	[Token(Token = "0x200005C")]
	private sealed class <>c__DisplayClass2_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D6")]
		public ResponseListener<T> <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D7")]
		public T response; //Field offset: 0x0

		[Address(RVA = "0xF6DDE0", Offset = "0xF6DDE0", Length = "0x8")]
		[Token(Token = "0x6000122")]
		public <>c__DisplayClass2_0() { }

		[Address(RVA = "0xF6DDE8", Offset = "0xF6DDE8", Length = "0x104")]
		[Token(Token = "0x6000123")]
		internal void <OnSuccess>b__0() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000D5")]
	private Action<T> onSuccessAction; //Field offset: 0x0

	[Address(RVA = "0x1047CA8", Offset = "0x1047CA8", Length = "0x28")]
	[Token(Token = "0x600011F")]
	public ResponseListener`1(string className, Action<RuStoreError> onFailure, Action<T> onSuccess) { }

	[Token(Token = "0x6000121")]
	protected abstract T ConvertResponse(AndroidJavaObject responseObject) { }

	[Address(RVA = "0x1047CD0", Offset = "0x1047CD0", Length = "0x19C")]
	[Token(Token = "0x6000120")]
	public void OnSuccess(AndroidJavaObject responseObject) { }

}

