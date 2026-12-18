namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000EA")]
public sealed class X509ChainElementEnumerator : IEnumerator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400045F")]
	private IEnumerator enumerator; //Field offset: 0x10

	[Token(Token = "0x1700010E")]
	public X509ChainElement Current
	{
		[Address(RVA = "0x170BAE4", Offset = "0x170BAE4", Length = "0xF0")]
		[Token(Token = "0x6000586")]
		 get { } //Length: 240
	}

	[Token(Token = "0x1700010F")]
	private override object System.Collections.IEnumerator.Current
	{
		[Address(RVA = "0x170BBD4", Offset = "0x170BBD4", Length = "0xA4")]
		[Token(Token = "0x6000587")]
		private get { } //Length: 164
	}

	[Address(RVA = "0x170B824", Offset = "0x170B824", Length = "0xB4")]
	[Token(Token = "0x6000585")]
	internal X509ChainElementEnumerator(IEnumerable enumerable) { }

	[Address(RVA = "0x170BAE4", Offset = "0x170BAE4", Length = "0xF0")]
	[Token(Token = "0x6000586")]
	public X509ChainElement get_Current() { }

	[Address(RVA = "0x170BC78", Offset = "0x170BC78", Length = "0xA0")]
	[Token(Token = "0x6000588")]
	public override bool MoveNext() { }

	[Address(RVA = "0x170BD18", Offset = "0x170BD18", Length = "0xA4")]
	[Token(Token = "0x6000589")]
	public override void Reset() { }

	[Address(RVA = "0x170BBD4", Offset = "0x170BBD4", Length = "0xA4")]
	[Token(Token = "0x6000587")]
	private override object System.Collections.IEnumerator.get_Current() { }

}

