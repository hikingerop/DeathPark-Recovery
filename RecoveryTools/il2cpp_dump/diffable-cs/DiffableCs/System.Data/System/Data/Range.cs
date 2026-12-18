namespace System.Data;

[Token(Token = "0x2000077")]
internal struct Range
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000255")]
	private int _min; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000256")]
	private int _max; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000257")]
	private bool _isNotNull; //Field offset: 0x8

	[Token(Token = "0x170000F2")]
	public int Count
	{
		[Address(RVA = "0x1497284", Offset = "0x1497284", Length = "0x20")]
		[Token(Token = "0x600064E")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000F3")]
	public bool IsNull
	{
		[Address(RVA = "0x1496DDC", Offset = "0x1496DDC", Length = "0x10")]
		[Token(Token = "0x600064F")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000F4")]
	public int Min
	{
		[Address(RVA = "0x14972A4", Offset = "0x14972A4", Length = "0x18")]
		[Token(Token = "0x6000650")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x149C624", Offset = "0x149C624", Length = "0x48")]
	[Token(Token = "0x600064D")]
	public Range(int min, int max) { }

	[Address(RVA = "0x149C66C", Offset = "0x149C66C", Length = "0x34")]
	[Token(Token = "0x6000651")]
	internal void CheckNull() { }

	[Address(RVA = "0x1497284", Offset = "0x1497284", Length = "0x20")]
	[Token(Token = "0x600064E")]
	public int get_Count() { }

	[Address(RVA = "0x1496DDC", Offset = "0x1496DDC", Length = "0x10")]
	[Token(Token = "0x600064F")]
	public bool get_IsNull() { }

	[Address(RVA = "0x14972A4", Offset = "0x14972A4", Length = "0x18")]
	[Token(Token = "0x6000650")]
	public int get_Min() { }

}

