namespace System.Data;

[Token(Token = "0x200000B")]
internal sealed class AutoIncrementInt64 : AutoIncrementValue
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400002D")]
	private long _current; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400002E")]
	private long _seed; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400002F")]
	private long _step; //Field offset: 0x28

	[Token(Token = "0x17000030")]
	internal virtual object Current
	{
		[Address(RVA = "0x1457288", Offset = "0x1457288", Length = "0x28")]
		[Token(Token = "0x600008A")]
		internal get { } //Length: 40
		[Address(RVA = "0x14572B0", Offset = "0x14572B0", Length = "0x54")]
		[Token(Token = "0x600008B")]
		internal set { } //Length: 84
	}

	[Token(Token = "0x17000031")]
	internal virtual Type DataType
	{
		[Address(RVA = "0x1457304", Offset = "0x1457304", Length = "0x30")]
		[Token(Token = "0x600008C")]
		internal get { } //Length: 48
	}

	[Token(Token = "0x17000032")]
	internal virtual long Seed
	{
		[Address(RVA = "0x1457334", Offset = "0x1457334", Length = "0x8")]
		[Token(Token = "0x600008D")]
		internal get { } //Length: 8
		[Address(RVA = "0x145733C", Offset = "0x145733C", Length = "0x90")]
		[Token(Token = "0x600008E")]
		internal set { } //Length: 144
	}

	[Token(Token = "0x17000033")]
	internal virtual long Step
	{
		[Address(RVA = "0x145749C", Offset = "0x145749C", Length = "0x8")]
		[Token(Token = "0x600008F")]
		internal get { } //Length: 8
		[Address(RVA = "0x14574A4", Offset = "0x14574A4", Length = "0x80")]
		[Token(Token = "0x6000090")]
		internal set { } //Length: 128
	}

	[Address(RVA = "0x1452734", Offset = "0x1452734", Length = "0x10")]
	[Token(Token = "0x6000095")]
	public AutoIncrementInt64() { }

	[Address(RVA = "0x14573CC", Offset = "0x14573CC", Length = "0xD0")]
	[Token(Token = "0x6000094")]
	private bool BoundaryCheck(BigInteger value) { }

	[Address(RVA = "0x1457288", Offset = "0x1457288", Length = "0x28")]
	[Token(Token = "0x600008A")]
	internal virtual object get_Current() { }

	[Address(RVA = "0x1457304", Offset = "0x1457304", Length = "0x30")]
	[Token(Token = "0x600008C")]
	internal virtual Type get_DataType() { }

	[Address(RVA = "0x1457334", Offset = "0x1457334", Length = "0x8")]
	[Token(Token = "0x600008D")]
	internal virtual long get_Seed() { }

	[Address(RVA = "0x145749C", Offset = "0x145749C", Length = "0x8")]
	[Token(Token = "0x600008F")]
	internal virtual long get_Step() { }

	[Address(RVA = "0x1457564", Offset = "0x1457564", Length = "0x14")]
	[Token(Token = "0x6000091")]
	internal virtual void MoveAfter() { }

	[Address(RVA = "0x14572B0", Offset = "0x14572B0", Length = "0x54")]
	[Token(Token = "0x600008B")]
	internal virtual void set_Current(object value) { }

	[Address(RVA = "0x145733C", Offset = "0x145733C", Length = "0x90")]
	[Token(Token = "0x600008E")]
	internal virtual void set_Seed(long value) { }

	[Address(RVA = "0x14574A4", Offset = "0x14574A4", Length = "0x80")]
	[Token(Token = "0x6000090")]
	internal virtual void set_Step(long value) { }

	[Address(RVA = "0x1457578", Offset = "0x1457578", Length = "0x74")]
	[Token(Token = "0x6000092")]
	internal virtual void SetCurrent(object value, IFormatProvider formatProvider) { }

	[Address(RVA = "0x14575EC", Offset = "0x14575EC", Length = "0x134")]
	[Token(Token = "0x6000093")]
	internal virtual void SetCurrentAndIncrement(object value) { }

}

