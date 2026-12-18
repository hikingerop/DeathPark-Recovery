namespace System.Runtime.Remoting;

[Token(Token = "0x2000332")]
internal class SingleCallIdentity : ServerIdentity
{

	[Address(RVA = "0x119AB2C", Offset = "0x119AB2C", Length = "0x40")]
	[Token(Token = "0x6001A77")]
	public SingleCallIdentity(string objectUri, Context context, Type objectType) { }

	[Address(RVA = "0x119CB6C", Offset = "0x119CB6C", Length = "0x1BC")]
	[Token(Token = "0x6001A79")]
	public virtual IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x119C94C", Offset = "0x119C94C", Length = "0x220")]
	[Token(Token = "0x6001A78")]
	public virtual IMessage SyncObjectProcessMessage(IMessage msg) { }

}

