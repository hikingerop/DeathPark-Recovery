namespace System.Xml.Schema;

[DefaultMember("Item")]
[Token(Token = "0x2000160")]
internal class Positions
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400075A")]
	private ArrayList positions; //Field offset: 0x10

	[Token(Token = "0x170003E7")]
	public int Count
	{
		[Address(RVA = "0x1692FE0", Offset = "0x1692FE0", Length = "0x20")]
		[Token(Token = "0x6000EF5")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170003E6")]
	public Position Item
	{
		[Address(RVA = "0x1692F50", Offset = "0x1692F50", Length = "0x90")]
		[Token(Token = "0x6000EF4")]
		 get { } //Length: 144
	}

	[Address(RVA = "0x1693000", Offset = "0x1693000", Length = "0x60")]
	[Token(Token = "0x6000EF6")]
	public Positions() { }

	[Address(RVA = "0x1692EC0", Offset = "0x1692EC0", Length = "0x90")]
	[Token(Token = "0x6000EF3")]
	public int Add(int symbol, object particle) { }

	[Address(RVA = "0x1692FE0", Offset = "0x1692FE0", Length = "0x20")]
	[Token(Token = "0x6000EF5")]
	public int get_Count() { }

	[Address(RVA = "0x1692F50", Offset = "0x1692F50", Length = "0x90")]
	[Token(Token = "0x6000EF4")]
	public Position get_Item(int pos) { }

}

