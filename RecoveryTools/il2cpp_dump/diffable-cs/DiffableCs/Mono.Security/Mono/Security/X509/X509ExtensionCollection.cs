namespace Mono.Security.X509;

[DefaultMember("Item")]
[Token(Token = "0x2000017")]
public sealed class X509ExtensionCollection : CollectionBase, IEnumerable
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000072")]
	private bool readOnly; //Field offset: 0x18

	[Token(Token = "0x17000041")]
	public X509Extension Item
	{
		[Address(RVA = "0x1102D30", Offset = "0x1102D30", Length = "0xB0")]
		[Token(Token = "0x60000C8")]
		 get { } //Length: 176
	}

	[Address(RVA = "0x1103668", Offset = "0x1103668", Length = "0x8")]
	[Token(Token = "0x60000C4")]
	public X509ExtensionCollection() { }

	[Address(RVA = "0x10FF614", Offset = "0x10FF614", Length = "0x134")]
	[Token(Token = "0x60000C5")]
	public X509ExtensionCollection(ASN1 asn1) { }

	[Address(RVA = "0x1102D30", Offset = "0x1102D30", Length = "0xB0")]
	[Token(Token = "0x60000C8")]
	public X509Extension get_Item(string oid) { }

	[Address(RVA = "0x1103670", Offset = "0x1103670", Length = "0x138")]
	[Token(Token = "0x60000C6")]
	public int IndexOf(string oid) { }

	[Address(RVA = "0x11037A8", Offset = "0x11037A8", Length = "0x20")]
	[Token(Token = "0x60000C7")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

