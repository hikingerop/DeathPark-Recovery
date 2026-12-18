namespace Mono.Security;

[DefaultMember("Item")]
[Token(Token = "0x2000040")]
internal class ASN1
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400013B")]
	private byte m_nTag; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400013C")]
	private Byte[] m_aValue; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400013D")]
	private ArrayList elist; //Field offset: 0x20

	[Token(Token = "0x17000017")]
	public int Count
	{
		[Address(RVA = "0x1132FE8", Offset = "0x1132FE8", Length = "0x1C")]
		[Token(Token = "0x60000FF")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000018")]
	public Byte[] Value
	{
		[Address(RVA = "0x1133004", Offset = "0x1133004", Length = "0x90")]
		[Token(Token = "0x6000100")]
		 get { } //Length: 144
	}

	[Address(RVA = "0x1132D10", Offset = "0x1132D10", Length = "0x2C")]
	[Token(Token = "0x60000FC")]
	public ASN1(byte tag) { }

	[Address(RVA = "0x1132D3C", Offset = "0x1132D3C", Length = "0x30")]
	[Token(Token = "0x60000FD")]
	public ASN1(byte tag, Byte[] data) { }

	[Address(RVA = "0x1132D6C", Offset = "0x1132D6C", Length = "0x164")]
	[Token(Token = "0x60000FE")]
	public ASN1(Byte[] data) { }

	[Address(RVA = "0x1133094", Offset = "0x1133094", Length = "0x8C")]
	[Token(Token = "0x6000101")]
	public ASN1 Add(ASN1 asn1) { }

	[Address(RVA = "0x1132ED0", Offset = "0x1132ED0", Length = "0x118")]
	[Token(Token = "0x6000103")]
	protected void Decode(Byte[] asn1, ref int anPos, int anLength) { }

	[Address(RVA = "0x1133788", Offset = "0x1133788", Length = "0x11C")]
	[Token(Token = "0x6000104")]
	protected void DecodeTLV(Byte[] asn1, ref int pos, out byte tag, out int length, out Byte[] content) { }

	[Address(RVA = "0x1132FE8", Offset = "0x1132FE8", Length = "0x1C")]
	[Token(Token = "0x60000FF")]
	public int get_Count() { }

	[Address(RVA = "0x1133004", Offset = "0x1133004", Length = "0x90")]
	[Token(Token = "0x6000100")]
	public Byte[] get_Value() { }

	[Address(RVA = "0x1133120", Offset = "0x1133120", Length = "0x668")]
	[Token(Token = "0x6000102")]
	public override Byte[] GetBytes() { }

	[Address(RVA = "0x11338A4", Offset = "0x11338A4", Length = "0x294")]
	[Token(Token = "0x6000105")]
	public virtual string ToString() { }

}

