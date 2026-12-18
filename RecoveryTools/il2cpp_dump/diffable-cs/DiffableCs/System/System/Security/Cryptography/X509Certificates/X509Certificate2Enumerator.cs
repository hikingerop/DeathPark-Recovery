namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000E0")]
public sealed class X509Certificate2Enumerator : IEnumerator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000450")]
	private IEnumerator enumerator; //Field offset: 0x10

	[Token(Token = "0x170000E1")]
	public X509Certificate2 Current
	{
		[Address(RVA = "0x17084AC", Offset = "0x17084AC", Length = "0xF0")]
		[Token(Token = "0x6000519")]
		 get { } //Length: 240
	}

	[Token(Token = "0x170000E2")]
	private override object System.Collections.IEnumerator.Current
	{
		[Address(RVA = "0x170863C", Offset = "0x170863C", Length = "0xA4")]
		[Token(Token = "0x600051B")]
		private get { } //Length: 164
	}

	[Address(RVA = "0x170836C", Offset = "0x170836C", Length = "0xB4")]
	[Token(Token = "0x6000518")]
	internal X509Certificate2Enumerator(X509Certificate2Collection collection) { }

	[Address(RVA = "0x17084AC", Offset = "0x17084AC", Length = "0xF0")]
	[Token(Token = "0x6000519")]
	public X509Certificate2 get_Current() { }

	[Address(RVA = "0x170859C", Offset = "0x170859C", Length = "0xA0")]
	[Token(Token = "0x600051A")]
	public bool MoveNext() { }

	[Address(RVA = "0x170863C", Offset = "0x170863C", Length = "0xA4")]
	[Token(Token = "0x600051B")]
	private override object System.Collections.IEnumerator.get_Current() { }

	[Address(RVA = "0x17086E0", Offset = "0x17086E0", Length = "0xA0")]
	[Token(Token = "0x600051C")]
	private override bool System.Collections.IEnumerator.MoveNext() { }

	[Address(RVA = "0x1708780", Offset = "0x1708780", Length = "0xA4")]
	[Token(Token = "0x600051D")]
	private override void System.Collections.IEnumerator.Reset() { }

}

