namespace System.Xml.Serialization;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = False)]
[Token(Token = "0x2000100")]
internal class XmlTypeConvertorAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005F3")]
	private string <Method>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000302")]
	public private string Method
	{
		[Address(RVA = "0x1661B6C", Offset = "0x1661B6C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C04")]
		 get { } //Length: 8
		[Address(RVA = "0x1661B74", Offset = "0x1661B74", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C05")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1661B7C", Offset = "0x1661B7C", Length = "0x28")]
	[Token(Token = "0x6000C06")]
	public XmlTypeConvertorAttribute(string method) { }

	[Address(RVA = "0x1661B6C", Offset = "0x1661B6C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C04")]
	public string get_Method() { }

	[Address(RVA = "0x1661B74", Offset = "0x1661B74", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C05")]
	private void set_Method(string value) { }

}

