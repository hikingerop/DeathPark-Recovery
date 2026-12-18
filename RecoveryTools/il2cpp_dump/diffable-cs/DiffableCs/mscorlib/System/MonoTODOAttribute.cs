namespace System;

[AttributeUsage(AttributeTargets::All (32767), AllowMultiple = True)]
[Token(Token = "0x2000148")]
internal class MonoTODOAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004BF")]
	private string comment; //Field offset: 0x10

	[Address(RVA = "0x12BF878", Offset = "0x12BF878", Length = "0x8")]
	[Token(Token = "0x6000CDB")]
	public MonoTODOAttribute() { }

	[Address(RVA = "0x12BF888", Offset = "0x12BF888", Length = "0x28")]
	[Token(Token = "0x6000CDC")]
	public MonoTODOAttribute(string comment) { }

}

