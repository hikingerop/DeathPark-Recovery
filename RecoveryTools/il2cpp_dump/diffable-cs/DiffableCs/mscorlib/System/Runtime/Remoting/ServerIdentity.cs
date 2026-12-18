namespace System.Runtime.Remoting;

[Token(Token = "0x200032F")]
internal abstract class ServerIdentity : Identity
{
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000D6C")]
	protected Type _objectType; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000D6D")]
	protected MarshalByRefObject _serverObject; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000D6E")]
	protected IMessageSink _serverSink; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000D6F")]
	protected Context _context; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000D70")]
	protected Lease _lease; //Field offset: 0x68

	[Token(Token = "0x170002D4")]
	public Context Context
	{
		[Address(RVA = "0x119BEF4", Offset = "0x119BEF4", Length = "0x8")]
		[Token(Token = "0x6001A68")]
		 get { } //Length: 8
		[Address(RVA = "0x119BEFC", Offset = "0x119BEFC", Length = "0x8")]
		[Token(Token = "0x6001A69")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002D3")]
	public Lease Lease
	{
		[Address(RVA = "0x119BEEC", Offset = "0x119BEEC", Length = "0x8")]
		[Token(Token = "0x6001A67")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002D2")]
	public Type ObjectType
	{
		[Address(RVA = "0x119B88C", Offset = "0x119B88C", Length = "0x8")]
		[Token(Token = "0x6001A62")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x119B84C", Offset = "0x119B84C", Length = "0x40")]
	[Token(Token = "0x6001A61")]
	public ServerIdentity(string objectUri, Context context, Type objectType) { }

	[Token(Token = "0x6001A6B")]
	public abstract IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x119AAD0", Offset = "0x119AAD0", Length = "0x5C")]
	[Token(Token = "0x6001A66")]
	public void AttachServerObject(MarshalByRefObject serverObject, Context context) { }

	[Address(RVA = "0x119BAD4", Offset = "0x119BAD4", Length = "0x19C")]
	[Token(Token = "0x6001A65")]
	public virtual ObjRef CreateObjRef(Type requestedType) { }

	[Address(RVA = "0x119BA58", Offset = "0x119BA58", Length = "0x7C")]
	[Token(Token = "0x6001A6C")]
	protected void DisposeServerObject() { }

	[Address(RVA = "0x119BEF4", Offset = "0x119BEF4", Length = "0x8")]
	[Token(Token = "0x6001A68")]
	public Context get_Context() { }

	[Address(RVA = "0x119BEEC", Offset = "0x119BEEC", Length = "0x8")]
	[Token(Token = "0x6001A67")]
	public Lease get_Lease() { }

	[Address(RVA = "0x119B88C", Offset = "0x119B88C", Length = "0x8")]
	[Token(Token = "0x6001A62")]
	public Type get_ObjectType() { }

	[Address(RVA = "0x119BA54", Offset = "0x119BA54", Length = "0x4")]
	[Token(Token = "0x6001A64")]
	public override void OnLifetimeExpired() { }

	[Address(RVA = "0x119BEFC", Offset = "0x119BEFC", Length = "0x8")]
	[Token(Token = "0x6001A69")]
	public void set_Context(Context value) { }

	[Address(RVA = "0x1198794", Offset = "0x1198794", Length = "0x194")]
	[Token(Token = "0x6001A63")]
	public void StartTrackingLifetime(ILease lease) { }

	[Token(Token = "0x6001A6A")]
	public abstract IMessage SyncObjectProcessMessage(IMessage msg) { }

}

