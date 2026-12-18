namespace System.Runtime.Remoting.Contexts;

[Token(Token = "0x200034A")]
internal class DynamicPropertyCollection
{
	[Token(Token = "0x200034B")]
	private class DynamicPropertyReg
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000DC0")]
		public IDynamicProperty Property; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000DC1")]
		public IDynamicMessageSink Sink; //Field offset: 0x18

		[Address(RVA = "0x11A4D18", Offset = "0x11A4D18", Length = "0x8")]
		[Token(Token = "0x6001B1D")]
		public DynamicPropertyReg() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DBF")]
	private ArrayList _properties; //Field offset: 0x10

	[Token(Token = "0x170002F8")]
	public bool HasProperties
	{
		[Address(RVA = "0x118C498", Offset = "0x118C498", Length = "0x30")]
		[Token(Token = "0x6001B17")]
		 get { } //Length: 48
	}

	[Address(RVA = "0x118C3F8", Offset = "0x118C3F8", Length = "0x60")]
	[Token(Token = "0x6001B1C")]
	public DynamicPropertyCollection() { }

	[Address(RVA = "0x11A4BB4", Offset = "0x11A4BB4", Length = "0x164")]
	[Token(Token = "0x6001B1B")]
	private int FindProperty(string name) { }

	[Address(RVA = "0x118C498", Offset = "0x118C498", Length = "0x30")]
	[Token(Token = "0x6001B17")]
	public bool get_HasProperties() { }

	[Address(RVA = "0x118C54C", Offset = "0x118C54C", Length = "0x5DC")]
	[Token(Token = "0x6001B1A")]
	public void NotifyMessage(bool start, IMessage msg, bool client_site, bool async) { }

	[Address(RVA = "0x11A2F40", Offset = "0x11A2F40", Length = "0x2EC")]
	[Token(Token = "0x6001B18")]
	public bool RegisterDynamicProperty(IDynamicProperty prop) { }

	[Address(RVA = "0x11A32A4", Offset = "0x11A32A4", Length = "0x170")]
	[Token(Token = "0x6001B19")]
	public bool UnregisterDynamicProperty(string name) { }

}

