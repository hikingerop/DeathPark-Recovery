namespace System.Xml.Serialization;

[Token(Token = "0x200013A")]
internal class XmlTypeMapMemberElement : XmlTypeMapMember
{
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40006C7")]
	private XmlTypeMapElementInfoList _elementInfo; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40006C8")]
	private string _choiceMember; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40006C9")]
	private bool _isTextCollector; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40006CA")]
	private TypeData _choiceTypeData; //Field offset: 0x70

	[Token(Token = "0x17000387")]
	public string ChoiceMember
	{
		[Address(RVA = "0x16879C8", Offset = "0x16879C8", Length = "0x8")]
		[Token(Token = "0x6000DEB")]
		 get { } //Length: 8
		[Address(RVA = "0x16879D0", Offset = "0x16879D0", Length = "0x8")]
		[Token(Token = "0x6000DEC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000388")]
	public TypeData ChoiceTypeData
	{
		[Address(RVA = "0x16879D8", Offset = "0x16879D8", Length = "0x8")]
		[Token(Token = "0x6000DED")]
		 get { } //Length: 8
		[Address(RVA = "0x16879E0", Offset = "0x16879E0", Length = "0x8")]
		[Token(Token = "0x6000DEE")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000386")]
	public XmlTypeMapElementInfoList ElementInfo
	{
		[Address(RVA = "0x1681EC8", Offset = "0x1681EC8", Length = "0x64")]
		[Token(Token = "0x6000DE9")]
		 get { } //Length: 100
		[Address(RVA = "0x16879C0", Offset = "0x16879C0", Length = "0x8")]
		[Token(Token = "0x6000DEA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000389")]
	public bool IsXmlTextCollector
	{
		[Address(RVA = "0x16879F8", Offset = "0x16879F8", Length = "0x8")]
		[Token(Token = "0x6000DF1")]
		 get { } //Length: 8
		[Address(RVA = "0x1687A00", Offset = "0x1687A00", Length = "0x8")]
		[Token(Token = "0x6000DF2")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x16879BC", Offset = "0x16879BC", Length = "0x4")]
	[Token(Token = "0x6000DE8")]
	public XmlTypeMapMemberElement() { }

	[Address(RVA = "0x1683244", Offset = "0x1683244", Length = "0x68C")]
	[Token(Token = "0x6000DEF")]
	public XmlTypeMapElementInfo FindElement(object ob, object memberValue) { }

	[Address(RVA = "0x16879C8", Offset = "0x16879C8", Length = "0x8")]
	[Token(Token = "0x6000DEB")]
	public string get_ChoiceMember() { }

	[Address(RVA = "0x16879D8", Offset = "0x16879D8", Length = "0x8")]
	[Token(Token = "0x6000DED")]
	public TypeData get_ChoiceTypeData() { }

	[Address(RVA = "0x1681EC8", Offset = "0x1681EC8", Length = "0x64")]
	[Token(Token = "0x6000DE9")]
	public XmlTypeMapElementInfoList get_ElementInfo() { }

	[Address(RVA = "0x16879F8", Offset = "0x16879F8", Length = "0x8")]
	[Token(Token = "0x6000DF1")]
	public bool get_IsXmlTextCollector() { }

	[Address(RVA = "0x16879D0", Offset = "0x16879D0", Length = "0x8")]
	[Token(Token = "0x6000DEC")]
	public void set_ChoiceMember(string value) { }

	[Address(RVA = "0x16879E0", Offset = "0x16879E0", Length = "0x8")]
	[Token(Token = "0x6000DEE")]
	public void set_ChoiceTypeData(TypeData value) { }

	[Address(RVA = "0x16879C0", Offset = "0x16879C0", Length = "0x8")]
	[Token(Token = "0x6000DEA")]
	public void set_ElementInfo(XmlTypeMapElementInfoList value) { }

	[Address(RVA = "0x1687A00", Offset = "0x1687A00", Length = "0x8")]
	[Token(Token = "0x6000DF2")]
	public void set_IsXmlTextCollector(bool value) { }

	[Address(RVA = "0x16879E8", Offset = "0x16879E8", Length = "0x10")]
	[Token(Token = "0x6000DF0")]
	public void SetChoice(object ob, object choice) { }

}

