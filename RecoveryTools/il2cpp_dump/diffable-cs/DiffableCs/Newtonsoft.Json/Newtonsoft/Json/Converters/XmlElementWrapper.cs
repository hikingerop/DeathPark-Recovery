namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200010A")]
internal class XmlElementWrapper : XmlNodeWrapper, IXmlElement, IXmlNode
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40003A7")]
	private readonly XmlElement _element; //Field offset: 0x28

	[Token(Token = "0x1700015B")]
	public override bool IsEmpty
	{
		[Address(RVA = "0x139196C", Offset = "0x139196C", Length = "0x18")]
		[Token(Token = "0x600085C")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x13915A0", Offset = "0x13915A0", Length = "0x2C")]
	[Token(Token = "0x6000859")]
	public XmlElementWrapper(XmlElement element) { }

	[Address(RVA = "0x139196C", Offset = "0x139196C", Length = "0x18")]
	[Token(Token = "0x600085C")]
	public override bool get_IsEmpty() { }

	[Address(RVA = "0x139194C", Offset = "0x139194C", Length = "0x20")]
	[Token(Token = "0x600085B")]
	public override string GetPrefixOfNamespace(string namespaceUri) { }

	[Address(RVA = "0x1391864", Offset = "0x1391864", Length = "0xE8")]
	[Token(Token = "0x600085A")]
	public override void SetAttributeNode(IXmlNode attribute) { }

}

