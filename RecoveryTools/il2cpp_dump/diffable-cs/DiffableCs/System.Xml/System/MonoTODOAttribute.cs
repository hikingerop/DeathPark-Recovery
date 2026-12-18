namespace System;

[AttributeUsage(AttributeTargets::All (32767), AllowMultiple = True)]
[Token(Token = "0x2000005")]
internal class MonoTODOAttribute : Attribute
{

	[Address(RVA = "0x15334EC", Offset = "0x15334EC", Length = "0x8")]
	[Token(Token = "0x6000005")]
	public MonoTODOAttribute() { }

}

