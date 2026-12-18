namespace System.Runtime.Remoting.Channels;

[ComVisible(True)]
[Token(Token = "0x2000367")]
public class SinkProviderData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DD5")]
	private string sinkName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DD6")]
	private ArrayList children; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000DD7")]
	private Hashtable properties; //Field offset: 0x20

	[Token(Token = "0x17000308")]
	public IList Children
	{
		[Address(RVA = "0x11A7CF0", Offset = "0x11A7CF0", Length = "0x8")]
		[Token(Token = "0x6001B65")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000309")]
	public IDictionary Properties
	{
		[Address(RVA = "0x11A7CF8", Offset = "0x11A7CF8", Length = "0x8")]
		[Token(Token = "0x6001B66")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1195510", Offset = "0x1195510", Length = "0xA0")]
	[Token(Token = "0x6001B64")]
	public SinkProviderData(string name) { }

	[Address(RVA = "0x11A7CF0", Offset = "0x11A7CF0", Length = "0x8")]
	[Token(Token = "0x6001B65")]
	public IList get_Children() { }

	[Address(RVA = "0x11A7CF8", Offset = "0x11A7CF8", Length = "0x8")]
	[Token(Token = "0x6001B66")]
	public IDictionary get_Properties() { }

}

