namespace System.Xml;

[DefaultMember("ItemOf")]
[Token(Token = "0x20000A7")]
public abstract class XmlNodeList : IEnumerable, IDisposable
{

	[Token(Token = "0x1700026E")]
	public abstract int Count
	{
		[Token(Token = "0x6000922")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700026F")]
	public override XmlNode ItemOf
	{
		[Address(RVA = "0x163EB8C", Offset = "0x163EB8C", Length = "0xC")]
		[Token(Token = "0x6000924")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x163EBA8", Offset = "0x163EBA8", Length = "0x8")]
	[Token(Token = "0x6000927")]
	protected XmlNodeList() { }

	[Token(Token = "0x6000922")]
	public abstract int get_Count() { }

	[Address(RVA = "0x163EB8C", Offset = "0x163EB8C", Length = "0xC")]
	[Token(Token = "0x6000924")]
	public override XmlNode get_ItemOf(int i) { }

	[Token(Token = "0x6000923")]
	public abstract IEnumerator GetEnumerator() { }

	[Token(Token = "0x6000921")]
	public abstract XmlNode Item(int index) { }

	[Address(RVA = "0x163EBA4", Offset = "0x163EBA4", Length = "0x4")]
	[Token(Token = "0x6000926")]
	protected override void PrivateDisposeNodeList() { }

	[Address(RVA = "0x163EB98", Offset = "0x163EB98", Length = "0xC")]
	[Token(Token = "0x6000925")]
	private override void System.IDisposable.Dispose() { }

}

