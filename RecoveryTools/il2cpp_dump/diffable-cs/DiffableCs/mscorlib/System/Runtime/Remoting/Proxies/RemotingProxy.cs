namespace System.Runtime.Remoting.Proxies;

[Token(Token = "0x2000340")]
internal class RemotingProxy : RealProxy, IRemotingTypeInfo
{
	[Token(Token = "0x4000D95")]
	private static MethodInfo _cache_GetTypeMethod; //Field offset: 0x0
	[Token(Token = "0x4000D96")]
	private static MethodInfo _cache_GetHashCodeMethod; //Field offset: 0x8
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000D97")]
	private IMessageSink _sink; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000D98")]
	private bool _hasEnvoySink; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000D99")]
	private ConstructionCall _ctorCall; //Field offset: 0x60

	[Token(Token = "0x170002E4")]
	public override string TypeName
	{
		[Address(RVA = "0x11A0DF8", Offset = "0x11A0DF8", Length = "0x138")]
		[Token(Token = "0x6001AC8")]
		 get { } //Length: 312
	}

	[Address(RVA = "0x11A124C", Offset = "0x11A124C", Length = "0xD8")]
	[Token(Token = "0x6001ACB")]
	private static RemotingProxy() { }

	[Address(RVA = "0x119A1DC", Offset = "0x119A1DC", Length = "0x54")]
	[Token(Token = "0x6001AC3")]
	internal RemotingProxy(Type type, ClientIdentity identity) { }

	[Address(RVA = "0x1199768", Offset = "0x1199768", Length = "0x4C")]
	[Token(Token = "0x6001AC4")]
	internal RemotingProxy(Type type, string activationUrl, Object[] activationAttributes) { }

	[Address(RVA = "0x119ED58", Offset = "0x119ED58", Length = "0xDC")]
	[Token(Token = "0x6001AC7")]
	internal IMessage ActivateRemoteObject(IMethodMessage request) { }

	[Address(RVA = "0x11A09AC", Offset = "0x11A09AC", Length = "0x228")]
	[Token(Token = "0x6001AC6")]
	internal void AttachIdentity(Identity identity) { }

	[Address(RVA = "0x11A0F30", Offset = "0x11A0F30", Length = "0x20C")]
	[Token(Token = "0x6001AC9")]
	public override bool CanCastTo(Type fromType, object o) { }

	[Address(RVA = "0x11A113C", Offset = "0x11A113C", Length = "0x110")]
	[Token(Token = "0x6001ACA")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x11A0DF8", Offset = "0x11A0DF8", Length = "0x138")]
	[Token(Token = "0x6001AC8")]
	public override string get_TypeName() { }

	[Address(RVA = "0x11A00B8", Offset = "0x11A00B8", Length = "0x5BC")]
	[Token(Token = "0x6001AC5")]
	public virtual IMessage Invoke(IMessage request) { }

}

