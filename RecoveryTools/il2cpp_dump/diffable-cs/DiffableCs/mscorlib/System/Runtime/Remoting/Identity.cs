namespace System.Runtime.Remoting;

[Token(Token = "0x2000323")]
internal abstract class Identity
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D30")]
	protected string _objectUri; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D31")]
	protected IMessageSink _channelSink; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D32")]
	protected IMessageSink _envoySink; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000D33")]
	private DynamicPropertyCollection _clientDynamicProperties; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000D34")]
	private DynamicPropertyCollection _serverDynamicProperties; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000D35")]
	protected ObjRef _objRef; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000D36")]
	private bool _disposed; //Field offset: 0x40

	[Token(Token = "0x170002BE")]
	public IMessageSink ChannelSink
	{
		[Address(RVA = "0x118C350", Offset = "0x118C350", Length = "0x8")]
		[Token(Token = "0x60019D9")]
		 get { } //Length: 8
		[Address(RVA = "0x118C358", Offset = "0x118C358", Length = "0x8")]
		[Token(Token = "0x60019DA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002C3")]
	public DynamicPropertyCollection ClientDynamicProperties
	{
		[Address(RVA = "0x118C398", Offset = "0x118C398", Length = "0x60")]
		[Token(Token = "0x60019E1")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170002C2")]
	public bool Disposed
	{
		[Address(RVA = "0x118C388", Offset = "0x118C388", Length = "0x8")]
		[Token(Token = "0x60019DF")]
		 get { } //Length: 8
		[Address(RVA = "0x118C390", Offset = "0x118C390", Length = "0x8")]
		[Token(Token = "0x60019E0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002BF")]
	public IMessageSink EnvoySink
	{
		[Address(RVA = "0x118C360", Offset = "0x118C360", Length = "0x8")]
		[Token(Token = "0x60019DB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002C4")]
	public bool HasServerDynamicSinks
	{
		[Address(RVA = "0x118C458", Offset = "0x118C458", Length = "0x40")]
		[Token(Token = "0x60019E2")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170002C1")]
	public bool IsConnected
	{
		[Address(RVA = "0x118C378", Offset = "0x118C378", Length = "0x10")]
		[Token(Token = "0x60019DE")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170002C0")]
	public string ObjectUri
	{
		[Address(RVA = "0x118C368", Offset = "0x118C368", Length = "0x8")]
		[Token(Token = "0x60019DC")]
		 get { } //Length: 8
		[Address(RVA = "0x118C370", Offset = "0x118C370", Length = "0x8")]
		[Token(Token = "0x60019DD")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x118C328", Offset = "0x118C328", Length = "0x28")]
	[Token(Token = "0x60019D7")]
	public Identity(string objectUri) { }

	[Token(Token = "0x60019D8")]
	public abstract ObjRef CreateObjRef(Type requestedType) { }

	[Address(RVA = "0x118C350", Offset = "0x118C350", Length = "0x8")]
	[Token(Token = "0x60019D9")]
	public IMessageSink get_ChannelSink() { }

	[Address(RVA = "0x118C398", Offset = "0x118C398", Length = "0x60")]
	[Token(Token = "0x60019E1")]
	public DynamicPropertyCollection get_ClientDynamicProperties() { }

	[Address(RVA = "0x118C388", Offset = "0x118C388", Length = "0x8")]
	[Token(Token = "0x60019DF")]
	public bool get_Disposed() { }

	[Address(RVA = "0x118C360", Offset = "0x118C360", Length = "0x8")]
	[Token(Token = "0x60019DB")]
	public IMessageSink get_EnvoySink() { }

	[Address(RVA = "0x118C458", Offset = "0x118C458", Length = "0x40")]
	[Token(Token = "0x60019E2")]
	public bool get_HasServerDynamicSinks() { }

	[Address(RVA = "0x118C378", Offset = "0x118C378", Length = "0x10")]
	[Token(Token = "0x60019DE")]
	public bool get_IsConnected() { }

	[Address(RVA = "0x118C368", Offset = "0x118C368", Length = "0x8")]
	[Token(Token = "0x60019DC")]
	public string get_ObjectUri() { }

	[Address(RVA = "0x118C4C8", Offset = "0x118C4C8", Length = "0x84")]
	[Token(Token = "0x60019E3")]
	public void NotifyClientDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async) { }

	[Address(RVA = "0x118CB28", Offset = "0x118CB28", Length = "0x84")]
	[Token(Token = "0x60019E4")]
	public void NotifyServerDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async) { }

	[Address(RVA = "0x118C358", Offset = "0x118C358", Length = "0x8")]
	[Token(Token = "0x60019DA")]
	public void set_ChannelSink(IMessageSink value) { }

	[Address(RVA = "0x118C390", Offset = "0x118C390", Length = "0x8")]
	[Token(Token = "0x60019E0")]
	public void set_Disposed(bool value) { }

	[Address(RVA = "0x118C370", Offset = "0x118C370", Length = "0x8")]
	[Token(Token = "0x60019DD")]
	public void set_ObjectUri(string value) { }

}

