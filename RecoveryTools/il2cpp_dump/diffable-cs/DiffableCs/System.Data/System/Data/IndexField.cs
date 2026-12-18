namespace System.Data;

[IsReadOnly]
[Token(Token = "0x2000085")]
internal struct IndexField
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002A0")]
	public readonly DataColumn Column; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40002A1")]
	public readonly bool IsDescending; //Field offset: 0x8

	[Address(RVA = "0x149E1F0", Offset = "0x149E1F0", Length = "0xC")]
	[Token(Token = "0x60006BA")]
	internal IndexField(DataColumn column, bool isDescending) { }

	[Address(RVA = "0x149E210", Offset = "0x149E210", Length = "0x88")]
	[Token(Token = "0x60006BC")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x149E298", Offset = "0x149E298", Length = "0x60")]
	[Token(Token = "0x60006BD")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x149E1FC", Offset = "0x149E1FC", Length = "0x14")]
	[Token(Token = "0x60006BB")]
	public static bool op_Equality(IndexField if1, IndexField if2) { }

}

