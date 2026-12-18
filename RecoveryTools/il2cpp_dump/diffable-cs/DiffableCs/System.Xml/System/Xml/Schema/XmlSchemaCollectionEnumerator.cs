namespace System.Xml.Schema;

[Token(Token = "0x2000204")]
public sealed class XmlSchemaCollectionEnumerator : IEnumerator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B16")]
	private IDictionaryEnumerator enumerator; //Field offset: 0x10

	[Token(Token = "0x1700059A")]
	public XmlSchema Current
	{
		[Address(RVA = "0x15B6BC4", Offset = "0x15B6BC4", Length = "0xD8")]
		[Token(Token = "0x60014B9")]
		 get { } //Length: 216
	}

	[Token(Token = "0x1700059B")]
	internal XmlSchemaCollectionNode CurrentNode
	{
		[Address(RVA = "0x15B7200", Offset = "0x15B7200", Length = "0xD4")]
		[Token(Token = "0x60014BA")]
		internal get { } //Length: 212
	}

	[Token(Token = "0x17000599")]
	private override object System.Collections.IEnumerator.Current
	{
		[Address(RVA = "0x15B71FC", Offset = "0x15B71FC", Length = "0x4")]
		[Token(Token = "0x60014B8")]
		private get { } //Length: 4
	}

	[Address(RVA = "0x15B6A10", Offset = "0x15B6A10", Length = "0x44")]
	[Token(Token = "0x60014B4")]
	internal XmlSchemaCollectionEnumerator(Hashtable collection) { }

	[Address(RVA = "0x15B6BC4", Offset = "0x15B6BC4", Length = "0xD8")]
	[Token(Token = "0x60014B9")]
	public XmlSchema get_Current() { }

	[Address(RVA = "0x15B7200", Offset = "0x15B7200", Length = "0xD4")]
	[Token(Token = "0x60014BA")]
	internal XmlSchemaCollectionNode get_CurrentNode() { }

	[Address(RVA = "0x15B6C9C", Offset = "0x15B6C9C", Length = "0xA0")]
	[Token(Token = "0x60014B7")]
	public bool MoveNext() { }

	[Address(RVA = "0x15B71FC", Offset = "0x15B71FC", Length = "0x4")]
	[Token(Token = "0x60014B8")]
	private override object System.Collections.IEnumerator.get_Current() { }

	[Address(RVA = "0x15B715C", Offset = "0x15B715C", Length = "0xA0")]
	[Token(Token = "0x60014B6")]
	private override bool System.Collections.IEnumerator.MoveNext() { }

	[Address(RVA = "0x15B70B8", Offset = "0x15B70B8", Length = "0xA4")]
	[Token(Token = "0x60014B5")]
	private override void System.Collections.IEnumerator.Reset() { }

}

