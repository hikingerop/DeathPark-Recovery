namespace System.Data;

[Token(Token = "0x200000C")]
internal sealed class AutoIncrementBigInteger : AutoIncrementValue
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000030")]
	private BigInteger _current; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000031")]
	private long _seed; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000032")]
	private BigInteger _step; //Field offset: 0x30

	[Token(Token = "0x17000034")]
	internal virtual object Current
	{
		[Address(RVA = "0x1457720", Offset = "0x1457720", Length = "0x5C")]
		[Token(Token = "0x6000096")]
		internal get { } //Length: 92
		[Address(RVA = "0x145777C", Offset = "0x145777C", Length = "0x78")]
		[Token(Token = "0x6000097")]
		internal set { } //Length: 120
	}

	[Token(Token = "0x17000035")]
	internal virtual Type DataType
	{
		[Address(RVA = "0x14577F4", Offset = "0x14577F4", Length = "0x60")]
		[Token(Token = "0x6000098")]
		internal get { } //Length: 96
	}

	[Token(Token = "0x17000036")]
	internal virtual long Seed
	{
		[Address(RVA = "0x1457854", Offset = "0x1457854", Length = "0x8")]
		[Token(Token = "0x6000099")]
		internal get { } //Length: 8
		[Address(RVA = "0x145785C", Offset = "0x145785C", Length = "0xE0")]
		[Token(Token = "0x600009A")]
		internal set { } //Length: 224
	}

	[Token(Token = "0x17000037")]
	internal virtual long Step
	{
		[Address(RVA = "0x1457A64", Offset = "0x1457A64", Length = "0x60")]
		[Token(Token = "0x600009B")]
		internal get { } //Length: 96
		[Address(RVA = "0x1457AC4", Offset = "0x1457AC4", Length = "0x168")]
		[Token(Token = "0x600009C")]
		internal set { } //Length: 360
	}

	[Address(RVA = "0x1452744", Offset = "0x1452744", Length = "0x6C")]
	[Token(Token = "0x60000A1")]
	public AutoIncrementBigInteger() { }

	[Address(RVA = "0x145793C", Offset = "0x145793C", Length = "0x128")]
	[Token(Token = "0x60000A0")]
	private bool BoundaryCheck(BigInteger value) { }

	[Address(RVA = "0x1457720", Offset = "0x1457720", Length = "0x5C")]
	[Token(Token = "0x6000096")]
	internal virtual object get_Current() { }

	[Address(RVA = "0x14577F4", Offset = "0x14577F4", Length = "0x60")]
	[Token(Token = "0x6000098")]
	internal virtual Type get_DataType() { }

	[Address(RVA = "0x1457854", Offset = "0x1457854", Length = "0x8")]
	[Token(Token = "0x6000099")]
	internal virtual long get_Seed() { }

	[Address(RVA = "0x1457A64", Offset = "0x1457A64", Length = "0x60")]
	[Token(Token = "0x600009B")]
	internal virtual long get_Step() { }

	[Address(RVA = "0x1457C2C", Offset = "0x1457C2C", Length = "0x7C")]
	[Token(Token = "0x600009D")]
	internal virtual void MoveAfter() { }

	[Address(RVA = "0x145777C", Offset = "0x145777C", Length = "0x78")]
	[Token(Token = "0x6000097")]
	internal virtual void set_Current(object value) { }

	[Address(RVA = "0x145785C", Offset = "0x145785C", Length = "0xE0")]
	[Token(Token = "0x600009A")]
	internal virtual void set_Seed(long value) { }

	[Address(RVA = "0x1457AC4", Offset = "0x1457AC4", Length = "0x168")]
	[Token(Token = "0x600009C")]
	internal virtual void set_Step(long value) { }

	[Address(RVA = "0x1457CA8", Offset = "0x1457CA8", Length = "0x24")]
	[Token(Token = "0x600009E")]
	internal virtual void SetCurrent(object value, IFormatProvider formatProvider) { }

	[Address(RVA = "0x1457CCC", Offset = "0x1457CCC", Length = "0xC0")]
	[Token(Token = "0x600009F")]
	internal virtual void SetCurrentAndIncrement(object value) { }

}

