namespace System.Runtime.Remoting.Channels;

[Token(Token = "0x200035A")]
internal class CrossAppDomainData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DCA")]
	private object _ContextID; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DCB")]
	private int _DomainID; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000DCC")]
	private string _processGuid; //Field offset: 0x20

	[Token(Token = "0x170002FC")]
	internal int DomainID
	{
		[Address(RVA = "0x11A6CA4", Offset = "0x11A6CA4", Length = "0x8")]
		[Token(Token = "0x6001B43")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170002FD")]
	internal string ProcessID
	{
		[Address(RVA = "0x11A6CAC", Offset = "0x11A6CAC", Length = "0x8")]
		[Token(Token = "0x6001B44")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x118D4FC", Offset = "0x118D4FC", Length = "0x94")]
	[Token(Token = "0x6001B42")]
	internal CrossAppDomainData(int domainId) { }

	[Address(RVA = "0x11A6CA4", Offset = "0x11A6CA4", Length = "0x8")]
	[Token(Token = "0x6001B43")]
	internal int get_DomainID() { }

	[Address(RVA = "0x11A6CAC", Offset = "0x11A6CAC", Length = "0x8")]
	[Token(Token = "0x6001B44")]
	internal string get_ProcessID() { }

}

