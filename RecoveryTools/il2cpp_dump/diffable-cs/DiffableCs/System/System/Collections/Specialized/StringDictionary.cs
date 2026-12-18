namespace System.Collections.Specialized;

[DefaultMember("Item")]
[Token(Token = "0x2000189")]
public class StringDictionary : IEnumerable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005BE")]
	internal Hashtable contents; //Field offset: 0x10

	[Token(Token = "0x170001E7")]
	public override string Item
	{
		[Address(RVA = "0x1745E30", Offset = "0x1745E30", Length = "0xA8")]
		[Token(Token = "0x60009B0")]
		 get { } //Length: 168
	}

	[Address(RVA = "0x1745DD0", Offset = "0x1745DD0", Length = "0x60")]
	[Token(Token = "0x60009AF")]
	public StringDictionary() { }

	[Address(RVA = "0x1745E30", Offset = "0x1745E30", Length = "0xA8")]
	[Token(Token = "0x60009B0")]
	public override string get_Item(string key) { }

	[Address(RVA = "0x1745ED8", Offset = "0x1745ED8", Length = "0x20")]
	[Token(Token = "0x60009B1")]
	public override IEnumerator GetEnumerator() { }

}

