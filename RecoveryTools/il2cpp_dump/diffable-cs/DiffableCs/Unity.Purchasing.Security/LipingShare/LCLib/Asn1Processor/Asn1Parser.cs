namespace LipingShare.LCLib.Asn1Processor;

[Token(Token = "0x2000004")]
internal class Asn1Parser
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000012")]
	private Byte[] rawData; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000013")]
	private Asn1Node rootNode; //Field offset: 0x18

	[Token(Token = "0x1700000B")]
	public Asn1Node RootNode
	{
		[Address(RVA = "0x18A0DFC", Offset = "0x18A0DFC", Length = "0x8")]
		[Token(Token = "0x600003B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x18A0C78", Offset = "0x18A0C78", Length = "0x5C")]
	[Token(Token = "0x6000039")]
	public Asn1Parser() { }

	[Address(RVA = "0x18A0DFC", Offset = "0x18A0DFC", Length = "0x8")]
	[Token(Token = "0x600003B")]
	public Asn1Node get_RootNode() { }

	[Address(RVA = "0x18A0F44", Offset = "0x18A0F44", Length = "0x4C")]
	[Token(Token = "0x600003E")]
	public static string GetNodeText(Asn1Node node, int lineLen) { }

	[Address(RVA = "0x18A0E04", Offset = "0x18A0E04", Length = "0x134")]
	[Token(Token = "0x600003C")]
	public static string GetNodeTextHeader(int lineLen) { }

	[Address(RVA = "0x18A0CD4", Offset = "0x18A0CD4", Length = "0x128")]
	[Token(Token = "0x600003A")]
	public void LoadData(Stream stream) { }

	[Address(RVA = "0x18A0F38", Offset = "0x18A0F38", Length = "0xC")]
	[Token(Token = "0x600003D")]
	public virtual string ToString() { }

}

