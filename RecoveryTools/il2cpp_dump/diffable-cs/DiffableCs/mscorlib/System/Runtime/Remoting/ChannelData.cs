namespace System.Runtime.Remoting;

[Token(Token = "0x2000329")]
internal class ChannelData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D56")]
	internal string Ref; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D57")]
	internal string Type; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D58")]
	internal string Id; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000D59")]
	internal string DelayLoadAsClientChannel; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000D5A")]
	private ArrayList _serverProviders; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000D5B")]
	private ArrayList _clientProviders; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000D5C")]
	private Hashtable _customProperties; //Field offset: 0x40

	[Token(Token = "0x170002D0")]
	public ArrayList ClientProviders
	{
		[Address(RVA = "0x11914FC", Offset = "0x11914FC", Length = "0x64")]
		[Token(Token = "0x6001A2B")]
		 get { } //Length: 100
	}

	[Token(Token = "0x170002D1")]
	public Hashtable CustomProperties
	{
		[Address(RVA = "0x1195AA4", Offset = "0x1195AA4", Length = "0x64")]
		[Token(Token = "0x6001A2C")]
		 get { } //Length: 100
	}

	[Token(Token = "0x170002CF")]
	internal ArrayList ServerProviders
	{
		[Address(RVA = "0x1190E0C", Offset = "0x1190E0C", Length = "0x64")]
		[Token(Token = "0x6001A2A")]
		internal get { } //Length: 100
	}

	[Address(RVA = "0x11959F8", Offset = "0x11959F8", Length = "0xAC")]
	[Token(Token = "0x6001A2E")]
	public ChannelData() { }

	[Address(RVA = "0x1190584", Offset = "0x1190584", Length = "0x888")]
	[Token(Token = "0x6001A2D")]
	public void CopyFrom(ChannelData other) { }

	[Address(RVA = "0x11914FC", Offset = "0x11914FC", Length = "0x64")]
	[Token(Token = "0x6001A2B")]
	public ArrayList get_ClientProviders() { }

	[Address(RVA = "0x1195AA4", Offset = "0x1195AA4", Length = "0x64")]
	[Token(Token = "0x6001A2C")]
	public Hashtable get_CustomProperties() { }

	[Address(RVA = "0x1190E0C", Offset = "0x1190E0C", Length = "0x64")]
	[Token(Token = "0x6001A2A")]
	internal ArrayList get_ServerProviders() { }

}

