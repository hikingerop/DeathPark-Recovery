namespace System.Runtime.Remoting;

[Token(Token = "0x2000331")]
internal class SingletonIdentity : ServerIdentity
{

	[Address(RVA = "0x119AB6C", Offset = "0x119AB6C", Length = "0x40")]
	[Token(Token = "0x6001A73")]
	public SingletonIdentity(string objectUri, Context context, Type objectType) { }

	[Address(RVA = "0x119C868", Offset = "0x119C868", Length = "0xE4")]
	[Token(Token = "0x6001A76")]
	public virtual IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x119C600", Offset = "0x119C600", Length = "0x198")]
	[Token(Token = "0x6001A74")]
	public MarshalByRefObject GetServerObject() { }

	[Address(RVA = "0x119C798", Offset = "0x119C798", Length = "0xD0")]
	[Token(Token = "0x6001A75")]
	public virtual IMessage SyncObjectProcessMessage(IMessage msg) { }

}

