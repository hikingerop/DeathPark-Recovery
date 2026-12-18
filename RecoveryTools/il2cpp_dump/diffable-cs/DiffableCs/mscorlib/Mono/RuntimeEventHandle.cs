namespace Mono;

[Token(Token = "0x2000016")]
internal struct RuntimeEventHandle
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400008E")]
	private IntPtr value; //Field offset: 0x0

	[Token(Token = "0x17000009")]
	public IntPtr Value
	{
		[Address(RVA = "0x1127DF8", Offset = "0x1127DF8", Length = "0x8")]
		[Token(Token = "0x6000044")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1127DF0", Offset = "0x1127DF0", Length = "0x8")]
	[Token(Token = "0x6000043")]
	internal RuntimeEventHandle(IntPtr v) { }

	[Address(RVA = "0x1127E00", Offset = "0x1127E00", Length = "0xF8")]
	[Token(Token = "0x6000045")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1127DF8", Offset = "0x1127DF8", Length = "0x8")]
	[Token(Token = "0x6000044")]
	public IntPtr get_Value() { }

	[Address(RVA = "0x1127EF8", Offset = "0x1127EF8", Length = "0x8")]
	[Token(Token = "0x6000046")]
	public virtual int GetHashCode() { }

}

