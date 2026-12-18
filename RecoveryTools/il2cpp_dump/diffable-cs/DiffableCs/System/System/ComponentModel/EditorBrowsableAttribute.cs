namespace System.ComponentModel;

[AttributeUsage(6140)]
[Token(Token = "0x20000F8")]
public sealed class EditorBrowsableAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000491")]
	private EditorBrowsableState browsableState; //Field offset: 0x10

	[Address(RVA = "0x1712130", Offset = "0x1712130", Length = "0x28")]
	[Token(Token = "0x600060F")]
	public EditorBrowsableAttribute(EditorBrowsableState state) { }

	[Address(RVA = "0x1712158", Offset = "0x1712158", Length = "0x80")]
	[Token(Token = "0x6000610")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x17121D8", Offset = "0x17121D8", Length = "0x8")]
	[Token(Token = "0x6000611")]
	public virtual int GetHashCode() { }

}

