namespace System.Runtime.Remoting;

[Token(Token = "0x2000330")]
internal class ClientActivatedIdentity : ServerIdentity
{
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000D71")]
	private MarshalByRefObject _targetThis; //Field offset: 0x70

	[Address(RVA = "0x119AA94", Offset = "0x119AA94", Length = "0x34")]
	[Token(Token = "0x6001A6D")]
	public ClientActivatedIdentity(string objectUri, Type objectType) { }

	[Address(RVA = "0x119C510", Offset = "0x119C510", Length = "0xF0")]
	[Token(Token = "0x6001A72")]
	public virtual IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x119C208", Offset = "0x119C208", Length = "0x8")]
	[Token(Token = "0x6001A6E")]
	public MarshalByRefObject GetServerObject() { }

	[Address(RVA = "0x119C218", Offset = "0x119C218", Length = "0x5C")]
	[Token(Token = "0x6001A70")]
	public virtual void OnLifetimeExpired() { }

	[Address(RVA = "0x119C210", Offset = "0x119C210", Length = "0x8")]
	[Token(Token = "0x6001A6F")]
	public void SetClientProxy(MarshalByRefObject obj) { }

	[Address(RVA = "0x119C274", Offset = "0x119C274", Length = "0xDC")]
	[Token(Token = "0x6001A71")]
	public virtual IMessage SyncObjectProcessMessage(IMessage msg) { }

}

