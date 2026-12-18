namespace System.Runtime.Remoting.Proxies;

[ComVisible(True)]
[Token(Token = "0x200033F")]
public abstract class RealProxy
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D8D")]
	private Type class_to_proxy; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D8E")]
	internal Context _targetContext; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D8F")]
	internal MarshalByRefObject _server; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000D90")]
	private int _targetDomainId; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000D91")]
	internal string _targetUri; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000D92")]
	internal Identity _objectIdentity; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000D93")]
	private object _objTP; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000D94")]
	private object _stubData; //Field offset: 0x48

	[Token(Token = "0x170002E3")]
	internal Identity ObjectIdentity
	{
		[Address(RVA = "0x119ED48", Offset = "0x119ED48", Length = "0x8")]
		[Token(Token = "0x6001AB9")]
		internal get { } //Length: 8
		[Address(RVA = "0x119ED50", Offset = "0x119ED50", Length = "0x8")]
		[Token(Token = "0x6001ABA")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x119EBC4", Offset = "0x119EBC4", Length = "0x10")]
	[Token(Token = "0x6001AB2")]
	protected RealProxy() { }

	[Address(RVA = "0x119EBD4", Offset = "0x119EBD4", Length = "0x8")]
	[Token(Token = "0x6001AB3")]
	protected RealProxy(Type classToProxy) { }

	[Address(RVA = "0x119ECB8", Offset = "0x119ECB8", Length = "0x28")]
	[Token(Token = "0x6001AB4")]
	internal RealProxy(Type classToProxy, ClientIdentity identity) { }

	[Address(RVA = "0x119EBDC", Offset = "0x119EBDC", Length = "0xDC")]
	[Token(Token = "0x6001AB5")]
	protected RealProxy(Type classToProxy, IntPtr stub, object stubData) { }

	[Address(RVA = "0x119F678", Offset = "0x119F678", Length = "0x8")]
	[Token(Token = "0x6001ABF")]
	protected void AttachServer(MarshalByRefObject s) { }

	[Address(RVA = "0x119ED48", Offset = "0x119ED48", Length = "0x8")]
	[Token(Token = "0x6001AB9")]
	internal Identity get_ObjectIdentity() { }

	[Address(RVA = "0x119F688", Offset = "0x119F688", Length = "0x11C")]
	[Token(Token = "0x6001AC1")]
	internal object GetAppDomainTarget() { }

	[Address(RVA = "0x119ECE4", Offset = "0x119ECE4", Length = "0x64")]
	[Token(Token = "0x6001AB8")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1198200", Offset = "0x1198200", Length = "0xA0")]
	[Token(Token = "0x6001AB7")]
	public Type GetProxiedType() { }

	[Address(RVA = "0x119F520", Offset = "0x119F520", Length = "0x158")]
	[Token(Token = "0x6001ABE")]
	public override object GetTransparentProxy() { }

	[Address(RVA = "0x119ECE0", Offset = "0x119ECE0", Length = "0x4")]
	[Token(Token = "0x6001AB6")]
	private static Type InternalGetProxyType(object transparentProxy) { }

	[Address(RVA = "0x119F51C", Offset = "0x119F51C", Length = "0x4")]
	[Token(Token = "0x6001ABD")]
	internal override object InternalGetTransparentProxy(string className) { }

	[Token(Token = "0x6001ABB")]
	public abstract IMessage Invoke(IMessage msg) { }

	[Address(RVA = "0x119E040", Offset = "0x119E040", Length = "0x8C4")]
	[Token(Token = "0x6001ABC")]
	internal static object PrivateInvoke(RealProxy rp, IMessage msg, out Exception exc, out Object[] out_args) { }

	[Address(RVA = "0x119EE34", Offset = "0x119EE34", Length = "0x6E8")]
	[Token(Token = "0x6001AC2")]
	private static Object[] ProcessResponse(IMethodReturnMessage mrm, MonoMethodMessage call) { }

	[Address(RVA = "0x119ED50", Offset = "0x119ED50", Length = "0x8")]
	[Token(Token = "0x6001ABA")]
	internal void set_ObjectIdentity(Identity value) { }

	[Address(RVA = "0x119F680", Offset = "0x119F680", Length = "0x8")]
	[Token(Token = "0x6001AC0")]
	internal void SetTargetDomain(int domainId) { }

}

