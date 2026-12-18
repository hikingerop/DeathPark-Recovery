namespace System;

[Token(Token = "0x2000168")]
internal class ReflectionOnlyType : RuntimeType
{

	[Token(Token = "0x1700013E")]
	public virtual RuntimeTypeHandle TypeHandle
	{
		[Address(RVA = "0x12D87D0", Offset = "0x12D87D0", Length = "0x50")]
		[Token(Token = "0x6000E57")]
		 get { } //Length: 80
	}

	[Address(RVA = "0x12D8778", Offset = "0x12D8778", Length = "0x58")]
	[Token(Token = "0x6000E56")]
	private ReflectionOnlyType() { }

	[Address(RVA = "0x12D87D0", Offset = "0x12D87D0", Length = "0x50")]
	[Token(Token = "0x6000E57")]
	public virtual RuntimeTypeHandle get_TypeHandle() { }

}

