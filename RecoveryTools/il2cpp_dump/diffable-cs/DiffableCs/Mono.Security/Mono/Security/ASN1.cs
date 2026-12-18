namespace Mono.Security;

[DefaultMember("Item")]
[Token(Token = "0x2000003")]
public class ASN1
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000001")]
	private byte m_nTag; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000002")]
	private Byte[] m_aValue; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000003")]
	private ArrayList elist; //Field offset: 0x20

	[Token(Token = "0x17000001")]
	public int Count
	{
		[Address(RVA = "0x10F3DF0", Offset = "0x10F3DF0", Length = "0x1C")]
		[Token(Token = "0x6000006")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000005")]
	public ASN1 Item
	{
		[Address(RVA = "0x10F47E0", Offset = "0x10F47E0", Length = "0x130")]
		[Token(Token = "0x6000011")]
		 get { } //Length: 304
	}

	[Token(Token = "0x17000003")]
	public int Length
	{
		[Address(RVA = "0x10F3E14", Offset = "0x10F3E14", Length = "0x18")]
		[Token(Token = "0x6000008")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000002")]
	public byte Tag
	{
		[Address(RVA = "0x10F3E0C", Offset = "0x10F3E0C", Length = "0x8")]
		[Token(Token = "0x6000007")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000004")]
	public Byte[] Value
	{
		[Address(RVA = "0x10F3E2C", Offset = "0x10F3E2C", Length = "0x90")]
		[Token(Token = "0x6000009")]
		 get { } //Length: 144
		[Address(RVA = "0x10F3EBC", Offset = "0x10F3EBC", Length = "0x9C")]
		[Token(Token = "0x600000A")]
		 set { } //Length: 156
	}

	[Address(RVA = "0x10F3B18", Offset = "0x10F3B18", Length = "0x2C")]
	[Token(Token = "0x6000003")]
	public ASN1(byte tag) { }

	[Address(RVA = "0x10F3B44", Offset = "0x10F3B44", Length = "0x30")]
	[Token(Token = "0x6000004")]
	public ASN1(byte tag, Byte[] data) { }

	[Address(RVA = "0x10F3B74", Offset = "0x10F3B74", Length = "0x164")]
	[Token(Token = "0x6000005")]
	public ASN1(Byte[] data) { }

	[Address(RVA = "0x10F3FD0", Offset = "0x10F3FD0", Length = "0x8C")]
	[Token(Token = "0x600000D")]
	public ASN1 Add(ASN1 asn1) { }

	[Address(RVA = "0x10F3F58", Offset = "0x10F3F58", Length = "0x68")]
	[Token(Token = "0x600000B")]
	private bool CompareArray(Byte[] array1, Byte[] array2) { }

	[Address(RVA = "0x10F3FC0", Offset = "0x10F3FC0", Length = "0x10")]
	[Token(Token = "0x600000C")]
	public bool CompareValue(Byte[] value) { }

	[Address(RVA = "0x10F3CD8", Offset = "0x10F3CD8", Length = "0x118")]
	[Token(Token = "0x600000F")]
	protected void Decode(Byte[] asn1, ref int anPos, int anLength) { }

	[Address(RVA = "0x10F46C4", Offset = "0x10F46C4", Length = "0x11C")]
	[Token(Token = "0x6000010")]
	protected void DecodeTLV(Byte[] asn1, ref int pos, out byte tag, out int length, out Byte[] content) { }

	[Address(RVA = "0x10F4910", Offset = "0x10F4910", Length = "0x154")]
	[Token(Token = "0x6000012")]
	public ASN1 Element(int index, byte anTag) { }

	[Address(RVA = "0x10F3DF0", Offset = "0x10F3DF0", Length = "0x1C")]
	[Token(Token = "0x6000006")]
	public int get_Count() { }

	[Address(RVA = "0x10F47E0", Offset = "0x10F47E0", Length = "0x130")]
	[Token(Token = "0x6000011")]
	public ASN1 get_Item(int index) { }

	[Address(RVA = "0x10F3E14", Offset = "0x10F3E14", Length = "0x18")]
	[Token(Token = "0x6000008")]
	public int get_Length() { }

	[Address(RVA = "0x10F3E0C", Offset = "0x10F3E0C", Length = "0x8")]
	[Token(Token = "0x6000007")]
	public byte get_Tag() { }

	[Address(RVA = "0x10F3E2C", Offset = "0x10F3E2C", Length = "0x90")]
	[Token(Token = "0x6000009")]
	public Byte[] get_Value() { }

	[Address(RVA = "0x10F405C", Offset = "0x10F405C", Length = "0x668")]
	[Token(Token = "0x600000E")]
	public override Byte[] GetBytes() { }

	[Address(RVA = "0x10F3EBC", Offset = "0x10F3EBC", Length = "0x9C")]
	[Token(Token = "0x600000A")]
	public void set_Value(Byte[] value) { }

	[Address(RVA = "0x10F4A64", Offset = "0x10F4A64", Length = "0x294")]
	[Token(Token = "0x6000013")]
	public virtual string ToString() { }

}

