namespace System.Xml.Serialization;

[Token(Token = "0x2000102")]
internal sealed class TypeMember
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000601")]
	private Type type; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000602")]
	private string member; //Field offset: 0x18

	[Address(RVA = "0x1663AC4", Offset = "0x1663AC4", Length = "0x2C")]
	[Token(Token = "0x6000C1D")]
	internal TypeMember(Type type, string member) { }

	[Address(RVA = "0x1663B38", Offset = "0x1663B38", Length = "0x70")]
	[Token(Token = "0x6000C1F")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1663BA8", Offset = "0x1663BA8", Length = "0x94")]
	[Token(Token = "0x6000C20")]
	public static bool Equals(TypeMember tm1, TypeMember tm2) { }

	[Address(RVA = "0x1663AF0", Offset = "0x1663AF0", Length = "0x48")]
	[Token(Token = "0x6000C1E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1663C3C", Offset = "0x1663C3C", Length = "0x64")]
	[Token(Token = "0x6000C21")]
	public virtual string ToString() { }

}

