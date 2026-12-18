namespace System.Runtime.Remoting.Messaging;

[ComVisible(True)]
[Token(Token = "0x2000378")]
public sealed class LogicalCallContext : ISerializable, ICloneable
{
	[Token(Token = "0x2000379")]
	public struct Reader
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000DF7")]
		private LogicalCallContext m_ctx; //Field offset: 0x0

		[Token(Token = "0x17000328")]
		public bool HasInfo
		{
			[Address(RVA = "0x11AB10C", Offset = "0x11AB10C", Length = "0x10")]
			[Token(Token = "0x6001BAF")]
			 get { } //Length: 16
		}

		[Token(Token = "0x17000327")]
		public bool IsNull
		{
			[Address(RVA = "0x11AB0FC", Offset = "0x11AB0FC", Length = "0x10")]
			[Token(Token = "0x6001BAE")]
			 get { } //Length: 16
		}

		[Address(RVA = "0x11AB0F4", Offset = "0x11AB0F4", Length = "0x8")]
		[Token(Token = "0x6001BAD")]
		public Reader(LogicalCallContext ctx) { }

		[Address(RVA = "0x11AB11C", Offset = "0x11AB11C", Length = "0x68")]
		[Token(Token = "0x6001BB0")]
		public LogicalCallContext Clone() { }

		[Address(RVA = "0x11AB10C", Offset = "0x11AB10C", Length = "0x10")]
		[Token(Token = "0x6001BAF")]
		public bool get_HasInfo() { }

		[Address(RVA = "0x11AB0FC", Offset = "0x11AB0FC", Length = "0x10")]
		[Token(Token = "0x6001BAE")]
		public bool get_IsNull() { }

	}

	[Token(Token = "0x4000DF1")]
	private static Type s_callContextType; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DF2")]
	private Hashtable m_Datastore; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DF3")]
	private CallContextRemotingData m_RemotingData; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000DF4")]
	private CallContextSecurityData m_SecurityData; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000DF5")]
	private object m_HostContext; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000DF6")]
	private bool m_IsCorrelationMgr; //Field offset: 0x30

	[Token(Token = "0x17000326")]
	private Hashtable Datastore
	{
		[Address(RVA = "0x11AA0B8", Offset = "0x11AA0B8", Length = "0x64")]
		[Token(Token = "0x6001BAB")]
		private get { } //Length: 100
	}

	[Token(Token = "0x17000324")]
	public bool HasInfo
	{
		[Address(RVA = "0x11AAFF0", Offset = "0x11AAFF0", Length = "0x60")]
		[Token(Token = "0x6001BA9")]
		 get { } //Length: 96
	}

	[Token(Token = "0x17000325")]
	private bool HasUserData
	{
		[Address(RVA = "0x11AA6A8", Offset = "0x11AA6A8", Length = "0x2C")]
		[Token(Token = "0x6001BAA")]
		private get { } //Length: 44
	}

	[Address(RVA = "0x11AB070", Offset = "0x11AB070", Length = "0x84")]
	[Token(Token = "0x6001BAC")]
	private static LogicalCallContext() { }

	[Address(RVA = "0x11A9C38", Offset = "0x11A9C38", Length = "0x8")]
	[Token(Token = "0x6001BA4")]
	internal LogicalCallContext() { }

	[Address(RVA = "0x11A9C40", Offset = "0x11A9C40", Length = "0x2DC")]
	[Token(Token = "0x6001BA5")]
	internal LogicalCallContext(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11AA6D4", Offset = "0x11AA6D4", Length = "0x628")]
	[Token(Token = "0x6001BA7")]
	public override object Clone() { }

	[Address(RVA = "0x11AA0B8", Offset = "0x11AA0B8", Length = "0x64")]
	[Token(Token = "0x6001BAB")]
	private Hashtable get_Datastore() { }

	[Address(RVA = "0x11AAFF0", Offset = "0x11AAFF0", Length = "0x60")]
	[Token(Token = "0x6001BA9")]
	public bool get_HasInfo() { }

	[Address(RVA = "0x11AA6A8", Offset = "0x11AA6A8", Length = "0x2C")]
	[Token(Token = "0x6001BAA")]
	private bool get_HasUserData() { }

	[Address(RVA = "0x11AA150", Offset = "0x11AA150", Length = "0x330")]
	[Token(Token = "0x6001BA6")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11AADCC", Offset = "0x11AADCC", Length = "0x224")]
	[Token(Token = "0x6001BA8")]
	internal void Merge(LogicalCallContext lc) { }

}

