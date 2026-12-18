namespace System.Runtime.Remoting.Channels;

[MonoTODO("Handle domain unloading?")]
[Token(Token = "0x200035C")]
internal class CrossAppDomainSink : IMessageSink
{
	[Token(Token = "0x200035D")]
	private struct ProcessMessageRes
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000DD1")]
		public Byte[] arrResponse; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000DD2")]
		public CADMethodReturnMessage cadMrm; //Field offset: 0x8

	}

	[Token(Token = "0x4000DCE")]
	private static Hashtable s_sinks; //Field offset: 0x0
	[Token(Token = "0x4000DCF")]
	private static MethodInfo processMessageMethod; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DD0")]
	private int _domainID; //Field offset: 0x10

	[Token(Token = "0x17000301")]
	internal int TargetDomainId
	{
		[Address(RVA = "0x11A7208", Offset = "0x11A7208", Length = "0x8")]
		[Token(Token = "0x6001B4F")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x11A7AFC", Offset = "0x11A7AFC", Length = "0xEC")]
	[Token(Token = "0x6001B54")]
	private static CrossAppDomainSink() { }

	[Address(RVA = "0x11A71E0", Offset = "0x11A71E0", Length = "0x28")]
	[Token(Token = "0x6001B4D")]
	internal CrossAppDomainSink(int domainID) { }

	[Address(RVA = "0x11A7BE8", Offset = "0x11A7BE8", Length = "0x80")]
	[CompilerGenerated]
	[Token(Token = "0x6001B55")]
	private void <AsyncProcessMessage>b__10_0(object data) { }

	[Address(RVA = "0x11A78FC", Offset = "0x11A78FC", Length = "0xC8")]
	[Token(Token = "0x6001B52")]
	public override IMessageCtrl AsyncProcessMessage(IMessage reqMsg, IMessageSink replySink) { }

	[Address(RVA = "0x11A7208", Offset = "0x11A7208", Length = "0x8")]
	[Token(Token = "0x6001B4F")]
	internal int get_TargetDomainId() { }

	[Address(RVA = "0x11A6EE4", Offset = "0x11A6EE4", Length = "0x28C")]
	[Token(Token = "0x6001B4E")]
	internal static CrossAppDomainSink GetSink(int domainID) { }

	[Address(RVA = "0x11A7210", Offset = "0x11A7210", Length = "0x158")]
	[Token(Token = "0x6001B50")]
	private static ProcessMessageRes ProcessMessageInDomain(Byte[] arrRequest, CADMethodCallMessage cadMsg) { }

	[Address(RVA = "0x11A79F0", Offset = "0x11A79F0", Length = "0x10C")]
	[Token(Token = "0x6001B53")]
	public void SendAsyncMessage(object data) { }

	[Address(RVA = "0x11A7454", Offset = "0x11A7454", Length = "0x470")]
	[Token(Token = "0x6001B51")]
	public override IMessage SyncProcessMessage(IMessage msgRequest) { }

}

