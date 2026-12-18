namespace System.Xml.Schema;

[Token(Token = "0x2000232")]
public class XmlSchemaObjectEnumerator : IEnumerator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000BA5")]
	private IEnumerator enumerator; //Field offset: 0x10

	[Token(Token = "0x1700061D")]
	public XmlSchemaObject Current
	{
		[Address(RVA = "0x15BB6D4", Offset = "0x15BB6D4", Length = "0xF0")]
		[Token(Token = "0x6001609")]
		 get { } //Length: 240
	}

	[Token(Token = "0x1700061E")]
	private override object System.Collections.IEnumerator.Current
	{
		[Address(RVA = "0x15BB908", Offset = "0x15BB908", Length = "0xA4")]
		[Token(Token = "0x600160C")]
		private get { } //Length: 164
	}

	[Address(RVA = "0x15BB60C", Offset = "0x15BB60C", Length = "0x28")]
	[Token(Token = "0x6001607")]
	internal XmlSchemaObjectEnumerator(IEnumerator enumerator) { }

	[Address(RVA = "0x15BB6D4", Offset = "0x15BB6D4", Length = "0xF0")]
	[Token(Token = "0x6001609")]
	public XmlSchemaObject get_Current() { }

	[Address(RVA = "0x15BB634", Offset = "0x15BB634", Length = "0xA0")]
	[Token(Token = "0x6001608")]
	public bool MoveNext() { }

	[Address(RVA = "0x15BB908", Offset = "0x15BB908", Length = "0xA4")]
	[Token(Token = "0x600160C")]
	private override object System.Collections.IEnumerator.get_Current() { }

	[Address(RVA = "0x15BB868", Offset = "0x15BB868", Length = "0xA0")]
	[Token(Token = "0x600160B")]
	private override bool System.Collections.IEnumerator.MoveNext() { }

	[Address(RVA = "0x15BB7C4", Offset = "0x15BB7C4", Length = "0xA4")]
	[Token(Token = "0x600160A")]
	private override void System.Collections.IEnumerator.Reset() { }

}

