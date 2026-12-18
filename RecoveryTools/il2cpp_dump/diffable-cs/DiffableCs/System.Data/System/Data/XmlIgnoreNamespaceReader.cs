namespace System.Data;

[Token(Token = "0x2000096")]
internal sealed class XmlIgnoreNamespaceReader : XmlNodeReader
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002F0")]
	private List<String> _namespacesToIgnore; //Field offset: 0x30

	[Address(RVA = "0x14B9090", Offset = "0x14B9090", Length = "0x98")]
	[Token(Token = "0x60007A2")]
	internal XmlIgnoreNamespaceReader(XmlDocument xdoc, String[] namespacesToIgnore) { }

	[Address(RVA = "0x14B9128", Offset = "0x14B9128", Length = "0x110")]
	[Token(Token = "0x60007A3")]
	public virtual bool MoveToFirstAttribute() { }

	[Address(RVA = "0x14B9238", Offset = "0x14B9238", Length = "0x10C")]
	[Token(Token = "0x60007A4")]
	public virtual bool MoveToNextAttribute() { }

}

