namespace System.Xml.Schema;

[DefaultMember("Item")]
[Token(Token = "0x2000152")]
internal sealed class BitSet
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000724")]
	private int count; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000725")]
	private UInt32[] bits; //Field offset: 0x18

	[Token(Token = "0x170003CD")]
	public int Count
	{
		[Address(RVA = "0x168F45C", Offset = "0x168F45C", Length = "0x8")]
		[Token(Token = "0x6000EA7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003CF")]
	public bool IsEmpty
	{
		[Address(RVA = "0x168FA64", Offset = "0x168FA64", Length = "0x60")]
		[Token(Token = "0x6000EB2")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170003CE")]
	public bool Item
	{
		[Address(RVA = "0x168F464", Offset = "0x168F464", Length = "0x4")]
		[Token(Token = "0x6000EA8")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x168F3DC", Offset = "0x168F3DC", Length = "0x8")]
	[Token(Token = "0x6000EA5")]
	private BitSet() { }

	[Address(RVA = "0x168F3E4", Offset = "0x168F3E4", Length = "0x70")]
	[Token(Token = "0x6000EA6")]
	public BitSet(int count) { }

	[Address(RVA = "0x168F694", Offset = "0x168F694", Length = "0xC4")]
	[Token(Token = "0x6000EAD")]
	public void And(BitSet other) { }

	[Address(RVA = "0x168F4B8", Offset = "0x168F4B8", Length = "0x54")]
	[Token(Token = "0x6000EA9")]
	public void Clear() { }

	[Address(RVA = "0x168F990", Offset = "0x168F990", Length = "0xD4")]
	[Token(Token = "0x6000EB1")]
	public BitSet Clone() { }

	[Address(RVA = "0x168F568", Offset = "0x168F568", Length = "0x94")]
	[Token(Token = "0x6000EB5")]
	private void EnsureLength(int nRequiredLength) { }

	[Address(RVA = "0x168F834", Offset = "0x168F834", Length = "0x15C")]
	[Token(Token = "0x6000EB0")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x168F468", Offset = "0x168F468", Length = "0x50")]
	[Token(Token = "0x6000EAB")]
	public bool Get(int index) { }

	[Address(RVA = "0x168F45C", Offset = "0x168F45C", Length = "0x8")]
	[Token(Token = "0x6000EA7")]
	public int get_Count() { }

	[Address(RVA = "0x168FA64", Offset = "0x168FA64", Length = "0x60")]
	[Token(Token = "0x6000EB2")]
	public bool get_IsEmpty() { }

	[Address(RVA = "0x168F464", Offset = "0x168F464", Length = "0x4")]
	[Token(Token = "0x6000EA8")]
	public bool get_Item(int index) { }

	[Address(RVA = "0x168F7FC", Offset = "0x168F7FC", Length = "0x38")]
	[Token(Token = "0x6000EAF")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x168FAC4", Offset = "0x168FAC4", Length = "0xE0")]
	[Token(Token = "0x6000EB3")]
	public bool Intersects(BitSet other) { }

	[Address(RVA = "0x168F5FC", Offset = "0x168F5FC", Length = "0x98")]
	[Token(Token = "0x6000EAC")]
	public int NextSet(int startFrom) { }

	[Address(RVA = "0x168F758", Offset = "0x168F758", Length = "0xA4")]
	[Token(Token = "0x6000EAE")]
	public void Or(BitSet other) { }

	[Address(RVA = "0x168F50C", Offset = "0x168F50C", Length = "0x5C")]
	[Token(Token = "0x6000EAA")]
	public void Set(int index) { }

	[Address(RVA = "0x168F454", Offset = "0x168F454", Length = "0x8")]
	[Token(Token = "0x6000EB4")]
	private int Subscript(int bitIndex) { }

}

