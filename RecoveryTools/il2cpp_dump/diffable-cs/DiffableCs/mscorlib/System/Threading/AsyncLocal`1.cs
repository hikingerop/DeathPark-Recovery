namespace System.Threading;

[Token(Token = "0x20001C3")]
public sealed class AsyncLocal : IAsyncLocal
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008DA")]
	private readonly Action<AsyncLocalValueChangedArgs`1<T>> m_valueChangedHandler; //Field offset: 0x0

	[Token(Token = "0x17000184")]
	public T Value
	{
		[Address(RVA = "0xF8C190", Offset = "0xF8C190", Length = "0x104")]
		[Token(Token = "0x60010CF")]
		 set { } //Length: 260
	}

	[Address(RVA = "0xF8C168", Offset = "0xF8C168", Length = "0x28")]
	[Token(Token = "0x60010CE")]
	public AsyncLocal`1(Action<AsyncLocalValueChangedArgs`1<T>> valueChangedHandler) { }

	[Address(RVA = "0xF8C190", Offset = "0xF8C190", Length = "0x104")]
	[Token(Token = "0x60010CF")]
	public void set_Value(T value) { }

	[Address(RVA = "0xF8C294", Offset = "0xF8C294", Length = "0x2A8")]
	[Token(Token = "0x60010D0")]
	private override void System.Threading.IAsyncLocal.OnValueChanged(object previousValueObj, object currentValueObj, bool contextChanged) { }

}

