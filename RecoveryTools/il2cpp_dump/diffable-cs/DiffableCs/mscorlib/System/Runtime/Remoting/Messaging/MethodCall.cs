namespace System.Runtime.Remoting.Messaging;

[CLSCompliant(False)]
[ComVisible(True)]
[Token(Token = "0x2000395")]
public class MethodCall : IMethodCallMessage, IMethodMessage, IMessage, ISerializable, IInternalMessage
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E2F")]
	private string _uri; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E30")]
	private string _typeName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E31")]
	private string _methodName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E32")]
	private Object[] _args; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E33")]
	private Type[] _methodSignature; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E34")]
	private MethodBase _methodBase; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000E35")]
	private LogicalCallContext _callContext; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000E36")]
	private Identity _targetIdentity; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000E37")]
	private Type[] _genericArguments; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000E38")]
	protected IDictionary ExternalProperties; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000E39")]
	protected IDictionary InternalProperties; //Field offset: 0x60

	[Token(Token = "0x17000357")]
	public override int ArgCount
	{
		[Address(RVA = "0x11B1948", Offset = "0x11B1948", Length = "0x18")]
		[Token(Token = "0x6001C36")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000358")]
	public override Object[] Args
	{
		[Address(RVA = "0x11B1960", Offset = "0x11B1960", Length = "0x8")]
		[Token(Token = "0x6001C37")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000362")]
	private Type[] GenericArguments
	{
		[Address(RVA = "0x11B2370", Offset = "0x11B2370", Length = "0x3C")]
		[Token(Token = "0x6001C4A")]
		private get { } //Length: 60
	}

	[Token(Token = "0x17000359")]
	public override LogicalCallContext LogicalCallContext
	{
		[Address(RVA = "0x11B1968", Offset = "0x11B1968", Length = "0x64")]
		[Token(Token = "0x6001C38")]
		 get { } //Length: 100
	}

	[Token(Token = "0x1700035A")]
	public override MethodBase MethodBase
	{
		[Address(RVA = "0x11B19CC", Offset = "0x11B19CC", Length = "0x30")]
		[Token(Token = "0x6001C39")]
		 get { } //Length: 48
	}

	[Token(Token = "0x1700035B")]
	public override string MethodName
	{
		[Address(RVA = "0x11B1F10", Offset = "0x11B1F10", Length = "0x34")]
		[Token(Token = "0x6001C3A")]
		 get { } //Length: 52
	}

	[Token(Token = "0x1700035C")]
	public override object MethodSignature
	{
		[Address(RVA = "0x11B1F44", Offset = "0x11B1F44", Length = "0x12C")]
		[Token(Token = "0x6001C3B")]
		 get { } //Length: 300
	}

	[Token(Token = "0x1700035D")]
	public override IDictionary Properties
	{
		[Address(RVA = "0x11AFC30", Offset = "0x11AFC30", Length = "0x30")]
		[Token(Token = "0x6001C3C")]
		 get { } //Length: 48
	}

	[Token(Token = "0x17000361")]
	private override Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity
	{
		[Address(RVA = "0x11B2454", Offset = "0x11B2454", Length = "0x8")]
		[Token(Token = "0x6001C48")]
		private get { } //Length: 8
		[Address(RVA = "0x11B245C", Offset = "0x11B245C", Length = "0x8")]
		[Token(Token = "0x6001C49")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000360")]
	private override string System.Runtime.Remoting.Messaging.IInternalMessage.Uri
	{
		[Address(RVA = "0x11B21C8", Offset = "0x11B21C8", Length = "0x8")]
		[Token(Token = "0x6001C41")]
		private get { } //Length: 8
		[Address(RVA = "0x11B21D0", Offset = "0x11B21D0", Length = "0x8")]
		[Token(Token = "0x6001C42")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700035E")]
	public override string TypeName
	{
		[Address(RVA = "0x11B2170", Offset = "0x11B2170", Length = "0x48")]
		[Token(Token = "0x6001C3E")]
		 get { } //Length: 72
	}

	[Token(Token = "0x1700035F")]
	public override string Uri
	{
		[Address(RVA = "0x11B21B8", Offset = "0x11B21B8", Length = "0x8")]
		[Token(Token = "0x6001C3F")]
		 get { } //Length: 8
		[Address(RVA = "0x11B21C0", Offset = "0x11B21C0", Length = "0x8")]
		[Token(Token = "0x6001C40")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x11AEC64", Offset = "0x11AEC64", Length = "0xA8")]
	[Token(Token = "0x6001C30")]
	internal MethodCall(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11B14D8", Offset = "0x11B14D8", Length = "0x110")]
	[Token(Token = "0x6001C31")]
	internal MethodCall(CADMethodCallMessage msg) { }

	[Address(RVA = "0x11AEC58", Offset = "0x11AEC58", Length = "0x8")]
	[Token(Token = "0x6001C32")]
	internal MethodCall() { }

	[Address(RVA = "0x11B220C", Offset = "0x11B220C", Length = "0x164")]
	[Token(Token = "0x6001C46")]
	private Type CastTo(string clientType, Type serverType) { }

	[Address(RVA = "0x11B15E8", Offset = "0x11B15E8", Length = "0x360")]
	[Token(Token = "0x6001C33")]
	internal void CopyFrom(IMethodMessage call) { }

	[Address(RVA = "0x11B1948", Offset = "0x11B1948", Length = "0x18")]
	[Token(Token = "0x6001C36")]
	public override int get_ArgCount() { }

	[Address(RVA = "0x11B1960", Offset = "0x11B1960", Length = "0x8")]
	[Token(Token = "0x6001C37")]
	public override Object[] get_Args() { }

	[Address(RVA = "0x11B2370", Offset = "0x11B2370", Length = "0x3C")]
	[Token(Token = "0x6001C4A")]
	private Type[] get_GenericArguments() { }

	[Address(RVA = "0x11B1968", Offset = "0x11B1968", Length = "0x64")]
	[Token(Token = "0x6001C38")]
	public override LogicalCallContext get_LogicalCallContext() { }

	[Address(RVA = "0x11B19CC", Offset = "0x11B19CC", Length = "0x30")]
	[Token(Token = "0x6001C39")]
	public override MethodBase get_MethodBase() { }

	[Address(RVA = "0x11B1F10", Offset = "0x11B1F10", Length = "0x34")]
	[Token(Token = "0x6001C3A")]
	public override string get_MethodName() { }

	[Address(RVA = "0x11B1F44", Offset = "0x11B1F44", Length = "0x12C")]
	[Token(Token = "0x6001C3B")]
	public override object get_MethodSignature() { }

	[Address(RVA = "0x11AFC30", Offset = "0x11AFC30", Length = "0x30")]
	[Token(Token = "0x6001C3C")]
	public override IDictionary get_Properties() { }

	[Address(RVA = "0x11B2170", Offset = "0x11B2170", Length = "0x48")]
	[Token(Token = "0x6001C3E")]
	public override string get_TypeName() { }

	[Address(RVA = "0x11B21B8", Offset = "0x11B21B8", Length = "0x8")]
	[Token(Token = "0x6001C3F")]
	public override string get_Uri() { }

	[Address(RVA = "0x11B21D8", Offset = "0x11B21D8", Length = "0x30")]
	[Token(Token = "0x6001C43")]
	public override object GetArg(int argNum) { }

	[Address(RVA = "0x11AF7CC", Offset = "0x11AF7CC", Length = "0x434")]
	[Token(Token = "0x6001C35")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11B23AC", Offset = "0x11B23AC", Length = "0xA8")]
	[Token(Token = "0x6001C47")]
	private static string GetTypeNameFromAssemblyQualifiedName(string aqname) { }

	[Address(RVA = "0x11B2208", Offset = "0x11B2208", Length = "0x4")]
	[Token(Token = "0x6001C44")]
	public override void Init() { }

	[Address(RVA = "0x11B2070", Offset = "0x11B2070", Length = "0x84")]
	[Token(Token = "0x6001C3D")]
	internal override void InitDictionary() { }

	[Address(RVA = "0x11AF228", Offset = "0x11AF228", Length = "0x420")]
	[Token(Token = "0x6001C34")]
	internal override void InitMethodProperty(string key, object value) { }

	[Address(RVA = "0x11B19FC", Offset = "0x11B19FC", Length = "0x514")]
	[Token(Token = "0x6001C45")]
	public void ResolveMethod() { }

	[Address(RVA = "0x11B21C0", Offset = "0x11B21C0", Length = "0x8")]
	[Token(Token = "0x6001C40")]
	public void set_Uri(string value) { }

	[Address(RVA = "0x11B2454", Offset = "0x11B2454", Length = "0x8")]
	[Token(Token = "0x6001C48")]
	private override Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	[Address(RVA = "0x11B21C8", Offset = "0x11B21C8", Length = "0x8")]
	[Token(Token = "0x6001C41")]
	private override string System.Runtime.Remoting.Messaging.IInternalMessage.get_Uri() { }

	[Address(RVA = "0x11B245C", Offset = "0x11B245C", Length = "0x8")]
	[Token(Token = "0x6001C49")]
	private override void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }

	[Address(RVA = "0x11B21D0", Offset = "0x11B21D0", Length = "0x8")]
	[Token(Token = "0x6001C42")]
	private override void System.Runtime.Remoting.Messaging.IInternalMessage.set_Uri(string value) { }

}

