namespace System.Runtime.Serialization;

[Token(Token = "0x20003C7")]
internal class TypeLoadExceptionHolder
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000EC9")]
	private string m_typeName; //Field offset: 0x10

	[Token(Token = "0x170003C4")]
	internal string TypeName
	{
		[Address(RVA = "0x11BFA7C", Offset = "0x11BFA7C", Length = "0x8")]
		[Token(Token = "0x6001D92")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x11BFA54", Offset = "0x11BFA54", Length = "0x28")]
	[Token(Token = "0x6001D91")]
	internal TypeLoadExceptionHolder(string typeName) { }

	[Address(RVA = "0x11BFA7C", Offset = "0x11BFA7C", Length = "0x8")]
	[Token(Token = "0x6001D92")]
	internal string get_TypeName() { }

}

