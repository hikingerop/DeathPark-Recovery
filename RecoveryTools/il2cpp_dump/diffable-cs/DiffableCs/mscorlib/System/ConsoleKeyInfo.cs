namespace System;

[IsReadOnly]
[Token(Token = "0x2000136")]
public struct ConsoleKeyInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400049E")]
	private readonly char _keyChar; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400049F")]
	private readonly ConsoleKey _key; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40004A0")]
	private readonly ConsoleModifiers _mods; //Field offset: 0x8

	[Token(Token = "0x17000101")]
	public ConsoleKey Key
	{
		[Address(RVA = "0x12B79C0", Offset = "0x12B79C0", Length = "0x8")]
		[Token(Token = "0x6000BC6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000100")]
	public char KeyChar
	{
		[Address(RVA = "0x12B79B8", Offset = "0x12B79B8", Length = "0x8")]
		[Token(Token = "0x6000BC5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12B7924", Offset = "0x12B7924", Length = "0x94")]
	[Token(Token = "0x6000BC4")]
	public ConsoleKeyInfo(char keyChar, ConsoleKey key, bool shift, bool alt, bool control) { }

	[Address(RVA = "0x12B79C8", Offset = "0x12B79C8", Length = "0x98")]
	[Token(Token = "0x6000BC7")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x12B7A60", Offset = "0x12B7A60", Length = "0x34")]
	[Token(Token = "0x6000BC8")]
	public bool Equals(ConsoleKeyInfo obj) { }

	[Address(RVA = "0x12B79C0", Offset = "0x12B79C0", Length = "0x8")]
	[Token(Token = "0x6000BC6")]
	public ConsoleKey get_Key() { }

	[Address(RVA = "0x12B79B8", Offset = "0x12B79B8", Length = "0x8")]
	[Token(Token = "0x6000BC5")]
	public char get_KeyChar() { }

	[Address(RVA = "0x12B7A94", Offset = "0x12B7A94", Length = "0x14")]
	[Token(Token = "0x6000BC9")]
	public virtual int GetHashCode() { }

}

