namespace System.Runtime.Remoting;

[ComVisible(True)]
[Token(Token = "0x2000326")]
public class ObjRef : IObjectReference, ISerializable
{
	[Token(Token = "0x4000D3F")]
	private static int MarshalledObjectRef; //Field offset: 0x0
	[Token(Token = "0x4000D40")]
	private static int WellKnowObjectRef; //Field offset: 0x4
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D39")]
	private IChannelInfo channel_info; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D3A")]
	private string uri; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D3B")]
	private IRemotingTypeInfo typeInfo; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000D3C")]
	private IEnvoyInfo envoyInfo; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000D3D")]
	private int flags; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000D3E")]
	private Type _serverType; //Field offset: 0x38

	[Token(Token = "0x170002C8")]
	public override IChannelInfo ChannelInfo
	{
		[Address(RVA = "0x118E188", Offset = "0x118E188", Length = "0x8")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		[Token(Token = "0x60019F3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002C9")]
	public override IEnvoyInfo EnvoyInfo
	{
		[Address(RVA = "0x118E190", Offset = "0x118E190", Length = "0x8")]
		[Token(Token = "0x60019F4")]
		 get { } //Length: 8
		[Address(RVA = "0x118E198", Offset = "0x118E198", Length = "0x8")]
		[Token(Token = "0x60019F5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002C7")]
	internal bool IsReferenceToWellKnow
	{
		[Address(RVA = "0x118E120", Offset = "0x118E120", Length = "0x68")]
		[Token(Token = "0x60019F2")]
		internal get { } //Length: 104
	}

	[Token(Token = "0x170002CC")]
	internal Type ServerType
	{
		[Address(RVA = "0x118E488", Offset = "0x118E488", Length = "0x130")]
		[Token(Token = "0x60019FD")]
		internal get { } //Length: 304
	}

	[Token(Token = "0x170002CA")]
	public override IRemotingTypeInfo TypeInfo
	{
		[Address(RVA = "0x118E1A0", Offset = "0x118E1A0", Length = "0x8")]
		[Token(Token = "0x60019F6")]
		 get { } //Length: 8
		[Address(RVA = "0x118E1A8", Offset = "0x118E1A8", Length = "0x8")]
		[Token(Token = "0x60019F7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002CB")]
	public override string URI
	{
		[Address(RVA = "0x118E1B0", Offset = "0x118E1B0", Length = "0x8")]
		[Token(Token = "0x60019F8")]
		 get { } //Length: 8
		[Address(RVA = "0x118E1B8", Offset = "0x118E1B8", Length = "0x8")]
		[Token(Token = "0x60019F9")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x118E5B8", Offset = "0x118E5B8", Length = "0x50")]
	[Token(Token = "0x60019FE")]
	private static ObjRef() { }

	[Address(RVA = "0x118DC14", Offset = "0x118DC14", Length = "0x50C")]
	[Token(Token = "0x60019F1")]
	protected ObjRef(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x118D78C", Offset = "0x118D78C", Length = "0xF0")]
	[Token(Token = "0x60019F0")]
	internal ObjRef(Type type, string url, object remoteChannelData) { }

	[Address(RVA = "0x118D33C", Offset = "0x118D33C", Length = "0x1C")]
	[Token(Token = "0x60019EC")]
	public ObjRef() { }

	[Address(RVA = "0x118D3AC", Offset = "0x118D3AC", Length = "0x2C")]
	[Token(Token = "0x60019ED")]
	internal ObjRef(string uri, IChannelInfo cinfo) { }

	[Address(RVA = "0x118D3D8", Offset = "0x118D3D8", Length = "0x124")]
	[Token(Token = "0x60019EE")]
	internal ObjRef DeserializeInTheCurrentDomain(int domainId, Byte[] tInfo) { }

	[Address(RVA = "0x118E188", Offset = "0x118E188", Length = "0x8")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60019F3")]
	public override IChannelInfo get_ChannelInfo() { }

	[Address(RVA = "0x118E190", Offset = "0x118E190", Length = "0x8")]
	[Token(Token = "0x60019F4")]
	public override IEnvoyInfo get_EnvoyInfo() { }

	[Address(RVA = "0x118E120", Offset = "0x118E120", Length = "0x68")]
	[Token(Token = "0x60019F2")]
	internal bool get_IsReferenceToWellKnow() { }

	[Address(RVA = "0x118E488", Offset = "0x118E488", Length = "0x130")]
	[Token(Token = "0x60019FD")]
	internal Type get_ServerType() { }

	[Address(RVA = "0x118E1A0", Offset = "0x118E1A0", Length = "0x8")]
	[Token(Token = "0x60019F6")]
	public override IRemotingTypeInfo get_TypeInfo() { }

	[Address(RVA = "0x118E1B0", Offset = "0x118E1B0", Length = "0x8")]
	[Token(Token = "0x60019F8")]
	public override string get_URI() { }

	[Address(RVA = "0x118E1C0", Offset = "0x118E1C0", Length = "0x1CC")]
	[Token(Token = "0x60019FA")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x118E38C", Offset = "0x118E38C", Length = "0xA4")]
	[Token(Token = "0x60019FB")]
	public override object GetRealObject(StreamingContext context) { }

	[Address(RVA = "0x118D62C", Offset = "0x118D62C", Length = "0x74")]
	[Token(Token = "0x60019EF")]
	internal Byte[] SerializeType() { }

	[Address(RVA = "0x118E198", Offset = "0x118E198", Length = "0x8")]
	[Token(Token = "0x60019F5")]
	public override void set_EnvoyInfo(IEnvoyInfo value) { }

	[Address(RVA = "0x118E1A8", Offset = "0x118E1A8", Length = "0x8")]
	[Token(Token = "0x60019F7")]
	public override void set_TypeInfo(IRemotingTypeInfo value) { }

	[Address(RVA = "0x118E1B8", Offset = "0x118E1B8", Length = "0x8")]
	[Token(Token = "0x60019F9")]
	public override void set_URI(string value) { }

	[Address(RVA = "0x118D358", Offset = "0x118D358", Length = "0x54")]
	[Token(Token = "0x60019FC")]
	internal void UpdateChannelInfo() { }

}

