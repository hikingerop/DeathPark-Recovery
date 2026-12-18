namespace System.Reflection;

[AttributeUsage(1036)]
[Token(Token = "0x20004AF")]
public sealed class DefaultMemberAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001277")]
	private readonly string <MemberName>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x1700041A")]
	public string MemberName
	{
		[Address(RVA = "0x11E3B50", Offset = "0x11E3B50", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600214D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11E3B28", Offset = "0x11E3B28", Length = "0x28")]
	[Token(Token = "0x600214C")]
	public DefaultMemberAttribute(string memberName) { }

	[Address(RVA = "0x11E3B50", Offset = "0x11E3B50", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600214D")]
	public string get_MemberName() { }

}

