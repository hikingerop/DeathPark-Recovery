namespace System.Xml.Serialization;

[DefaultMember("Item")]
[Token(Token = "0x2000118")]
public class XmlMembersMapping : XmlMapping
{
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000640")]
	private bool _hasWrapperElement; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000641")]
	private XmlMemberMapping[] _mapping; //Field offset: 0x50

	[Token(Token = "0x1700034A")]
	public int Count
	{
		[Address(RVA = "0x166B530", Offset = "0x166B530", Length = "0x18")]
		[Token(Token = "0x6000C8E")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700034B")]
	internal bool HasWrapperElement
	{
		[Address(RVA = "0x166B548", Offset = "0x166B548", Length = "0x8")]
		[Token(Token = "0x6000C8F")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x166B530", Offset = "0x166B530", Length = "0x18")]
	[Token(Token = "0x6000C8E")]
	public int get_Count() { }

	[Address(RVA = "0x166B548", Offset = "0x166B548", Length = "0x8")]
	[Token(Token = "0x6000C8F")]
	internal bool get_HasWrapperElement() { }

}

