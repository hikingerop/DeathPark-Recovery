namespace Mono;

[Token(Token = "0x2000017")]
internal struct RuntimePropertyHandle
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400008F")]
	private IntPtr value; //Field offset: 0x0

	[Token(Token = "0x1700000A")]
	public IntPtr Value
	{
		[Address(RVA = "0x1127F08", Offset = "0x1127F08", Length = "0x8")]
		[Token(Token = "0x6000048")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1127F00", Offset = "0x1127F00", Length = "0x8")]
	[Token(Token = "0x6000047")]
	internal RuntimePropertyHandle(IntPtr v) { }

	[Address(RVA = "0x1127F10", Offset = "0x1127F10", Length = "0xF8")]
	[Token(Token = "0x6000049")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1127F08", Offset = "0x1127F08", Length = "0x8")]
	[Token(Token = "0x6000048")]
	public IntPtr get_Value() { }

	[Address(RVA = "0x1128008", Offset = "0x1128008", Length = "0x8")]
	[Token(Token = "0x600004A")]
	public virtual int GetHashCode() { }

}

