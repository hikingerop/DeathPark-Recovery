namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x2000377")]
internal class IllogicalCallContext
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DEF")]
	private Hashtable m_Datastore; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DF0")]
	private object m_HostContext; //Field offset: 0x18

	[Token(Token = "0x17000321")]
	private Hashtable Datastore
	{
		[Address(RVA = "0x11A994C", Offset = "0x11A994C", Length = "0x64")]
		[Token(Token = "0x6001B9E")]
		private get { } //Length: 100
	}

	[Token(Token = "0x17000323")]
	internal bool HasUserData
	{
		[Address(RVA = "0x11A99C0", Offset = "0x11A99C0", Length = "0x2C")]
		[Token(Token = "0x6001BA1")]
		internal get { } //Length: 44
	}

	[Token(Token = "0x17000322")]
	internal object HostContext
	{
		[Address(RVA = "0x11A99B0", Offset = "0x11A99B0", Length = "0x8")]
		[Token(Token = "0x6001B9F")]
		internal get { } //Length: 8
		[Address(RVA = "0x11A99B8", Offset = "0x11A99B8", Length = "0x8")]
		[Token(Token = "0x6001BA0")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x11A9C30", Offset = "0x11A9C30", Length = "0x8")]
	[Token(Token = "0x6001BA3")]
	public IllogicalCallContext() { }

	[Address(RVA = "0x11A99EC", Offset = "0x11A99EC", Length = "0x244")]
	[Token(Token = "0x6001BA2")]
	public IllogicalCallContext CreateCopy() { }

	[Address(RVA = "0x11A994C", Offset = "0x11A994C", Length = "0x64")]
	[Token(Token = "0x6001B9E")]
	private Hashtable get_Datastore() { }

	[Address(RVA = "0x11A99C0", Offset = "0x11A99C0", Length = "0x2C")]
	[Token(Token = "0x6001BA1")]
	internal bool get_HasUserData() { }

	[Address(RVA = "0x11A99B0", Offset = "0x11A99B0", Length = "0x8")]
	[Token(Token = "0x6001B9F")]
	internal object get_HostContext() { }

	[Address(RVA = "0x11A99B8", Offset = "0x11A99B8", Length = "0x8")]
	[Token(Token = "0x6001BA0")]
	internal void set_HostContext(object value) { }

}

