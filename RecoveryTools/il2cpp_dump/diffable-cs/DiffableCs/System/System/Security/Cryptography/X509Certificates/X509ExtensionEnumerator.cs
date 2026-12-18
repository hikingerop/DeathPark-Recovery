namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000F2")]
public sealed class X509ExtensionEnumerator : IEnumerator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000480")]
	private IEnumerator enumerator; //Field offset: 0x10

	[Token(Token = "0x17000129")]
	public X509Extension Current
	{
		[Address(RVA = "0x17065F4", Offset = "0x17065F4", Length = "0xF0")]
		[Token(Token = "0x60005E0")]
		 get { } //Length: 240
	}

	[Token(Token = "0x1700012A")]
	private override object System.Collections.IEnumerator.Current
	{
		[Address(RVA = "0x170FC90", Offset = "0x170FC90", Length = "0xA4")]
		[Token(Token = "0x60005E1")]
		private get { } //Length: 164
	}

	[Address(RVA = "0x170FB88", Offset = "0x170FB88", Length = "0x44")]
	[Token(Token = "0x60005DF")]
	internal X509ExtensionEnumerator(ArrayList list) { }

	[Address(RVA = "0x17065F4", Offset = "0x17065F4", Length = "0xF0")]
	[Token(Token = "0x60005E0")]
	public X509Extension get_Current() { }

	[Address(RVA = "0x17066E4", Offset = "0x17066E4", Length = "0xA0")]
	[Token(Token = "0x60005E2")]
	public override bool MoveNext() { }

	[Address(RVA = "0x170FD34", Offset = "0x170FD34", Length = "0xA4")]
	[Token(Token = "0x60005E3")]
	public override void Reset() { }

	[Address(RVA = "0x170FC90", Offset = "0x170FC90", Length = "0xA4")]
	[Token(Token = "0x60005E1")]
	private override object System.Collections.IEnumerator.get_Current() { }

}

