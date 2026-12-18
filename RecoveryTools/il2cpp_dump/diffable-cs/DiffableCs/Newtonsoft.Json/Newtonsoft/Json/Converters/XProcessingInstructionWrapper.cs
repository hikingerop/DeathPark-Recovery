namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x2000118")]
internal class XProcessingInstructionWrapper : XObjectWrapper
{

	[Token(Token = "0x17000193")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1393CC0", Offset = "0x1393CC0", Length = "0x1C")]
		[Token(Token = "0x60008BC")]
		 get { } //Length: 28
	}

	[Nullable(1)]
	[Token(Token = "0x17000192")]
	private XProcessingInstruction ProcessingInstruction
	{
		[Address(RVA = "0x1393C48", Offset = "0x1393C48", Length = "0x78")]
		[NullableContext(1)]
		[Token(Token = "0x60008BA")]
		private get { } //Length: 120
	}

	[Token(Token = "0x17000194")]
	public virtual string Value
	{
		[Address(RVA = "0x1393CDC", Offset = "0x1393CDC", Length = "0x1C")]
		[Token(Token = "0x60008BD")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x13931F4", Offset = "0x13931F4", Length = "0x28")]
	[NullableContext(1)]
	[Token(Token = "0x60008BB")]
	public XProcessingInstructionWrapper(XProcessingInstruction processingInstruction) { }

	[Address(RVA = "0x1393CC0", Offset = "0x1393CC0", Length = "0x1C")]
	[Token(Token = "0x60008BC")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1393C48", Offset = "0x1393C48", Length = "0x78")]
	[NullableContext(1)]
	[Token(Token = "0x60008BA")]
	private XProcessingInstruction get_ProcessingInstruction() { }

	[Address(RVA = "0x1393CDC", Offset = "0x1393CDC", Length = "0x1C")]
	[Token(Token = "0x60008BD")]
	public virtual string get_Value() { }

}

