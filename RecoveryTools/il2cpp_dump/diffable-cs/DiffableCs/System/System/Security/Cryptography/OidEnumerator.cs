namespace System.Security.Cryptography;

[Token(Token = "0x20000CB")]
public sealed class OidEnumerator : IEnumerator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003AF")]
	private readonly OidCollection _oids; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003B0")]
	private int _current; //Field offset: 0x18

	[Token(Token = "0x170000C6")]
	public Oid Current
	{
		[Address(RVA = "0x17013B4", Offset = "0x17013B4", Length = "0x1C")]
		[Token(Token = "0x60004C4")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170000C7")]
	private override object System.Collections.IEnumerator.Current
	{
		[Address(RVA = "0x17013D0", Offset = "0x17013D0", Length = "0x4")]
		[Token(Token = "0x60004C5")]
		private get { } //Length: 4
	}

	[Address(RVA = "0x17011CC", Offset = "0x17011CC", Length = "0x30")]
	[Token(Token = "0x60004C3")]
	internal OidEnumerator(OidCollection oids) { }

	[Address(RVA = "0x17013B4", Offset = "0x17013B4", Length = "0x1C")]
	[Token(Token = "0x60004C4")]
	public Oid get_Current() { }

	[Address(RVA = "0x17013D4", Offset = "0x17013D4", Length = "0x4C")]
	[Token(Token = "0x60004C6")]
	public override bool MoveNext() { }

	[Address(RVA = "0x1701420", Offset = "0x1701420", Length = "0xC")]
	[Token(Token = "0x60004C7")]
	public override void Reset() { }

	[Address(RVA = "0x17013D0", Offset = "0x17013D0", Length = "0x4")]
	[Token(Token = "0x60004C5")]
	private override object System.Collections.IEnumerator.get_Current() { }

}

