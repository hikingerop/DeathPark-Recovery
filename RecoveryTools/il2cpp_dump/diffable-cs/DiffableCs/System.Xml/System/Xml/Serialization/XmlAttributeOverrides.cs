namespace System.Xml.Serialization;

[DefaultMember("Item")]
[Token(Token = "0x200010B")]
public class XmlAttributeOverrides
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400061C")]
	private Hashtable overrides; //Field offset: 0x10

	[Token(Token = "0x17000327")]
	public XmlAttributes Item
	{
		[Address(RVA = "0x1667B60", Offset = "0x1667B60", Length = "0x18")]
		[Token(Token = "0x6000C50")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000328")]
	public XmlAttributes Item
	{
		[Address(RVA = "0x1667B78", Offset = "0x1667B78", Length = "0xB4")]
		[Token(Token = "0x6000C51")]
		 get { } //Length: 180
	}

	[Address(RVA = "0x1667AFC", Offset = "0x1667AFC", Length = "0x64")]
	[Token(Token = "0x6000C4F")]
	public XmlAttributeOverrides() { }

	[Address(RVA = "0x1667C98", Offset = "0x1667C98", Length = "0x4B8")]
	[Token(Token = "0x6000C53")]
	internal void AddKeyHash(StringBuilder sb) { }

	[Address(RVA = "0x1667B60", Offset = "0x1667B60", Length = "0x18")]
	[Token(Token = "0x6000C50")]
	public XmlAttributes get_Item(Type type) { }

	[Address(RVA = "0x1667B78", Offset = "0x1667B78", Length = "0xB4")]
	[Token(Token = "0x6000C51")]
	public XmlAttributes get_Item(Type type, string member) { }

	[Address(RVA = "0x1667C2C", Offset = "0x1667C2C", Length = "0x6C")]
	[Token(Token = "0x6000C52")]
	private TypeMember GetKey(Type type, string member) { }

}

