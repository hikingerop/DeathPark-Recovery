namespace System;

[Token(Token = "0x20001A4")]
internal interface TypeIdentifier : TypeName, IEquatable<TypeName>
{

	[Token(Token = "0x17000168")]
	public string InternalName
	{
		[Token(Token = "0x6000FDF")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000FDF")]
	public string get_InternalName() { }

}

