namespace System.Xml.Linq;

[Token(Token = "0x2000022")]
public class XProcessingInstruction : XNode
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000059")]
	internal string target; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400005A")]
	internal string data; //Field offset: 0x30

	[Token(Token = "0x1700002A")]
	public string Data
	{
		[Address(RVA = "0x154B4AC", Offset = "0x154B4AC", Length = "0x8")]
		[Token(Token = "0x60000D3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002B")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x154B4B4", Offset = "0x154B4B4", Length = "0x8")]
		[Token(Token = "0x60000D4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002C")]
	public string Target
	{
		[Address(RVA = "0x154B4BC", Offset = "0x154B4BC", Length = "0x8")]
		[Token(Token = "0x60000D5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1547304", Offset = "0x1547304", Length = "0x80")]
	[Token(Token = "0x60000D1")]
	public XProcessingInstruction(string target, string data) { }

	[Address(RVA = "0x154B434", Offset = "0x154B434", Length = "0x78")]
	[Token(Token = "0x60000D2")]
	public XProcessingInstruction(XProcessingInstruction other) { }

	[Address(RVA = "0x154B530", Offset = "0x154B530", Length = "0x58")]
	[Token(Token = "0x60000D7")]
	internal virtual XNode CloneNode() { }

	[Address(RVA = "0x154B4AC", Offset = "0x154B4AC", Length = "0x8")]
	[Token(Token = "0x60000D3")]
	public string get_Data() { }

	[Address(RVA = "0x154B4B4", Offset = "0x154B4B4", Length = "0x8")]
	[Token(Token = "0x60000D4")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x154B4BC", Offset = "0x154B4BC", Length = "0x8")]
	[Token(Token = "0x60000D5")]
	public string get_Target() { }

	[Address(RVA = "0x154B35C", Offset = "0x154B35C", Length = "0xD8")]
	[Token(Token = "0x60000D8")]
	private static void ValidateName(string name) { }

	[Address(RVA = "0x154B4C4", Offset = "0x154B4C4", Length = "0x6C")]
	[Token(Token = "0x60000D6")]
	public virtual void WriteTo(XmlWriter writer) { }

}

