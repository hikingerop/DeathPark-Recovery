namespace System.Xml;

[Token(Token = "0x2000090")]
public abstract class XmlCharacterData : XmlLinkedNode
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000424")]
	private string data; //Field offset: 0x20

	[Token(Token = "0x170001D6")]
	public override string Data
	{
		[Address(RVA = "0x162EE74", Offset = "0x162EE74", Length = "0x24")]
		[Token(Token = "0x6000796")]
		 get { } //Length: 36
		[Address(RVA = "0x162EE98", Offset = "0x162EE98", Length = "0xA0")]
		[Token(Token = "0x6000797")]
		 set { } //Length: 160
	}

	[Token(Token = "0x170001D5")]
	public virtual string InnerText
	{
		[Address(RVA = "0x162EE5C", Offset = "0x162EE5C", Length = "0xC")]
		[Token(Token = "0x6000794")]
		 get { } //Length: 12
		[Address(RVA = "0x162EE68", Offset = "0x162EE68", Length = "0xC")]
		[Token(Token = "0x6000795")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170001D4")]
	public virtual string Value
	{
		[Address(RVA = "0x162EE3C", Offset = "0x162EE3C", Length = "0x10")]
		[Token(Token = "0x6000792")]
		 get { } //Length: 16
		[Address(RVA = "0x162EE4C", Offset = "0x162EE4C", Length = "0x10")]
		[Token(Token = "0x6000793")]
		 set { } //Length: 16
	}

	[Address(RVA = "0x162EC70", Offset = "0x162EC70", Length = "0x2C")]
	[Token(Token = "0x6000791")]
	protected private XmlCharacterData(string data, XmlDocument doc) { }

	[Address(RVA = "0x162EF38", Offset = "0x162EF38", Length = "0x3C")]
	[Token(Token = "0x6000798")]
	internal bool CheckOnData(string data) { }

	[Address(RVA = "0x162EE74", Offset = "0x162EE74", Length = "0x24")]
	[Token(Token = "0x6000796")]
	public override string get_Data() { }

	[Address(RVA = "0x162EE5C", Offset = "0x162EE5C", Length = "0xC")]
	[Token(Token = "0x6000794")]
	public virtual string get_InnerText() { }

	[Address(RVA = "0x162EE3C", Offset = "0x162EE3C", Length = "0x10")]
	[Token(Token = "0x6000792")]
	public virtual string get_Value() { }

	[Address(RVA = "0x162EE98", Offset = "0x162EE98", Length = "0xA0")]
	[Token(Token = "0x6000797")]
	public override void set_Data(string value) { }

	[Address(RVA = "0x162EE68", Offset = "0x162EE68", Length = "0xC")]
	[Token(Token = "0x6000795")]
	public virtual void set_InnerText(string value) { }

	[Address(RVA = "0x162EE4C", Offset = "0x162EE4C", Length = "0x10")]
	[Token(Token = "0x6000793")]
	public virtual void set_Value(string value) { }

}

