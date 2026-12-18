namespace System;

[AttributeUsage(AttributeTargets::All (32767), Inherited = True, AllowMultiple = False)]
[Token(Token = "0x200009A")]
public sealed class CLSCompliantAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000204")]
	private bool _compliant; //Field offset: 0x10

	[Address(RVA = "0x122A04C", Offset = "0x122A04C", Length = "0x28")]
	[Token(Token = "0x600043F")]
	public CLSCompliantAttribute(bool isCompliant) { }

}

