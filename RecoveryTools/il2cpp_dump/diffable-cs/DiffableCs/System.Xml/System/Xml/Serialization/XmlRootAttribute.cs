namespace System.Xml.Serialization;

[AttributeUsage(9244)]
[Token(Token = "0x200011D")]
public class XmlRootAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000652")]
	private string dataType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000653")]
	private string elementName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000654")]
	private bool isNullable; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000655")]
	private string ns; //Field offset: 0x28

	[Token(Token = "0x17000351")]
	public string DataType
	{
		[Address(RVA = "0x16721D4", Offset = "0x16721D4", Length = "0x24")]
		[Token(Token = "0x6000CB7")]
		 get { } //Length: 36
		[Address(RVA = "0x16721F8", Offset = "0x16721F8", Length = "0x8")]
		[Token(Token = "0x6000CB8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000352")]
	public string ElementName
	{
		[Address(RVA = "0x166E84C", Offset = "0x166E84C", Length = "0x24")]
		[Token(Token = "0x6000CB9")]
		 get { } //Length: 36
		[Address(RVA = "0x1672200", Offset = "0x1672200", Length = "0x8")]
		[Token(Token = "0x6000CBA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000353")]
	public bool IsNullable
	{
		[Address(RVA = "0x1672208", Offset = "0x1672208", Length = "0x8")]
		[Token(Token = "0x6000CBB")]
		 get { } //Length: 8
		[Address(RVA = "0x1672210", Offset = "0x1672210", Length = "0x8")]
		[Token(Token = "0x6000CBC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000354")]
	public string Namespace
	{
		[Address(RVA = "0x1672218", Offset = "0x1672218", Length = "0x8")]
		[Token(Token = "0x6000CBD")]
		 get { } //Length: 8
		[Address(RVA = "0x1672220", Offset = "0x1672220", Length = "0x8")]
		[Token(Token = "0x6000CBE")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1672194", Offset = "0x1672194", Length = "0x10")]
	[Token(Token = "0x6000CB5")]
	public XmlRootAttribute() { }

	[Address(RVA = "0x16721A4", Offset = "0x16721A4", Length = "0x30")]
	[Token(Token = "0x6000CB6")]
	public XmlRootAttribute(string elementName) { }

	[Address(RVA = "0x16699C4", Offset = "0x16699C4", Length = "0xB8")]
	[Token(Token = "0x6000CBF")]
	internal void AddKeyHash(StringBuilder sb) { }

	[Address(RVA = "0x16721D4", Offset = "0x16721D4", Length = "0x24")]
	[Token(Token = "0x6000CB7")]
	public string get_DataType() { }

	[Address(RVA = "0x166E84C", Offset = "0x166E84C", Length = "0x24")]
	[Token(Token = "0x6000CB9")]
	public string get_ElementName() { }

	[Address(RVA = "0x1672208", Offset = "0x1672208", Length = "0x8")]
	[Token(Token = "0x6000CBB")]
	public bool get_IsNullable() { }

	[Address(RVA = "0x1672218", Offset = "0x1672218", Length = "0x8")]
	[Token(Token = "0x6000CBD")]
	public string get_Namespace() { }

	[Address(RVA = "0x16721F8", Offset = "0x16721F8", Length = "0x8")]
	[Token(Token = "0x6000CB8")]
	public void set_DataType(string value) { }

	[Address(RVA = "0x1672200", Offset = "0x1672200", Length = "0x8")]
	[Token(Token = "0x6000CBA")]
	public void set_ElementName(string value) { }

	[Address(RVA = "0x1672210", Offset = "0x1672210", Length = "0x8")]
	[Token(Token = "0x6000CBC")]
	public void set_IsNullable(bool value) { }

	[Address(RVA = "0x1672220", Offset = "0x1672220", Length = "0x8")]
	[Token(Token = "0x6000CBE")]
	public void set_Namespace(string value) { }

}

