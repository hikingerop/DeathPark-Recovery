namespace System.Runtime.Serialization;

[Token(Token = "0x20003B5")]
internal sealed class MemberHolder
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E89")]
	internal readonly Type _memberType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E8A")]
	internal readonly StreamingContext _context; //Field offset: 0x18

	[Address(RVA = "0x11B7EA8", Offset = "0x11B7EA8", Length = "0x3C")]
	[Token(Token = "0x6001CF8")]
	internal MemberHolder(Type type, StreamingContext ctx) { }

	[Address(RVA = "0x11B7F00", Offset = "0x11B7F00", Length = "0x80")]
	[Token(Token = "0x6001CFA")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x11B7EE4", Offset = "0x11B7EE4", Length = "0x1C")]
	[Token(Token = "0x6001CF9")]
	public virtual int GetHashCode() { }

}

