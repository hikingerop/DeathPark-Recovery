namespace System.Xml.Schema;

[Token(Token = "0x2000153")]
internal class ChameleonKey
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000726")]
	internal string targetNS; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000727")]
	internal Uri chameleonLocation; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000728")]
	internal XmlSchema originalSchema; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000729")]
	private int hashCode; //Field offset: 0x28

	[Address(RVA = "0x168FBA4", Offset = "0x168FBA4", Length = "0x58")]
	[Token(Token = "0x6000EB6")]
	public ChameleonKey(string ns, XmlSchema originalSchema) { }

	[Address(RVA = "0x168FC80", Offset = "0x168FC80", Length = "0xD4")]
	[Token(Token = "0x6000EB8")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x168FBFC", Offset = "0x168FBFC", Length = "0x84")]
	[Token(Token = "0x6000EB7")]
	public virtual int GetHashCode() { }

}

