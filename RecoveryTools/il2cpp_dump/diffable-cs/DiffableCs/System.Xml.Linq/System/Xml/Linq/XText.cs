namespace System.Xml.Linq;

[Token(Token = "0x2000024")]
public class XText : XNode
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400005D")]
	internal string text; //Field offset: 0x28

	[Token(Token = "0x1700002D")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x154B588", Offset = "0x154B588", Length = "0x8")]
		[Token(Token = "0x60000DB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002E")]
	public string Value
	{
		[Address(RVA = "0x154B590", Offset = "0x154B590", Length = "0x8")]
		[Token(Token = "0x60000DC")]
		 get { } //Length: 8
		[Address(RVA = "0x1545844", Offset = "0x1545844", Length = "0xF0")]
		[Token(Token = "0x60000DD")]
		 set { } //Length: 240
	}

	[Address(RVA = "0x15440D8", Offset = "0x15440D8", Length = "0x74")]
	[Token(Token = "0x60000D9")]
	public XText(string value) { }

	[Address(RVA = "0x1544150", Offset = "0x1544150", Length = "0x78")]
	[Token(Token = "0x60000DA")]
	public XText(XText other) { }

	[Address(RVA = "0x154B684", Offset = "0x154B684", Length = "0x20")]
	[Token(Token = "0x60000DF")]
	internal virtual void AppendText(StringBuilder sb) { }

	[Address(RVA = "0x154B6A4", Offset = "0x154B6A4", Length = "0x58")]
	[Token(Token = "0x60000E0")]
	internal virtual XNode CloneNode() { }

	[Address(RVA = "0x154B588", Offset = "0x154B588", Length = "0x8")]
	[Token(Token = "0x60000DB")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x154B590", Offset = "0x154B590", Length = "0x8")]
	[Token(Token = "0x60000DC")]
	public string get_Value() { }

	[Address(RVA = "0x1545844", Offset = "0x1545844", Length = "0xF0")]
	[Token(Token = "0x60000DD")]
	public void set_Value(string value) { }

	[Address(RVA = "0x154B598", Offset = "0x154B598", Length = "0xEC")]
	[Token(Token = "0x60000DE")]
	public virtual void WriteTo(XmlWriter writer) { }

}

