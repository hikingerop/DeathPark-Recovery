namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x2000383")]
internal class CADMethodCallMessage : CADMessageBase
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E1E")]
	private string _uri; //Field offset: 0x38

	[Token(Token = "0x17000335")]
	internal int PropertiesCount
	{
		[Address(RVA = "0x11AE028", Offset = "0x11AE028", Length = "0x8")]
		[Token(Token = "0x6001BE5")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000334")]
	internal string Uri
	{
		[Address(RVA = "0x11ADC58", Offset = "0x11ADC58", Length = "0x8")]
		[Token(Token = "0x6001BE0")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x11ADCE8", Offset = "0x11ADCE8", Length = "0x1F4")]
	[Token(Token = "0x6001BE2")]
	internal CADMethodCallMessage(IMethodCallMessage callMsg) { }

	[Address(RVA = "0x11ADC60", Offset = "0x11ADC60", Length = "0x88")]
	[Token(Token = "0x6001BE1")]
	internal static CADMethodCallMessage Create(IMessage callMsg) { }

	[Address(RVA = "0x11AE028", Offset = "0x11AE028", Length = "0x8")]
	[Token(Token = "0x6001BE5")]
	internal int get_PropertiesCount() { }

	[Address(RVA = "0x11ADC58", Offset = "0x11ADC58", Length = "0x8")]
	[Token(Token = "0x6001BE0")]
	internal string get_Uri() { }

	[Address(RVA = "0x11AE018", Offset = "0x11AE018", Length = "0x10")]
	[Token(Token = "0x6001BE4")]
	internal Object[] GetArgs(ArrayList args) { }

	[Address(RVA = "0x11ADEDC", Offset = "0x11ADEDC", Length = "0x13C")]
	[Token(Token = "0x6001BE3")]
	internal ArrayList GetArguments() { }

}

