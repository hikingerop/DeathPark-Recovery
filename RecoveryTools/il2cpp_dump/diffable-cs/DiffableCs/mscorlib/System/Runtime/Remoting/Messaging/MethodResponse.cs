namespace System.Runtime.Remoting.Messaging;

[CLSCompliant(False)]
[ComVisible(True)]
[Token(Token = "0x2000399")]
public class MethodResponse : IMethodReturnMessage, IMethodMessage, IMessage, ISerializable, IInternalMessage
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E42")]
	private string _methodName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E43")]
	private string _uri; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E44")]
	private string _typeName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E45")]
	private MethodBase _methodBase; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E46")]
	private object _returnValue; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E47")]
	private Exception _exception; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000E48")]
	private Type[] _methodSignature; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000E49")]
	private ArgInfo _inArgInfo; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000E4A")]
	private Object[] _args; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000E4B")]
	private Object[] _outArgs; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000E4C")]
	private IMethodCallMessage _callMsg; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000E4D")]
	private LogicalCallContext _callContext; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000E4E")]
	private Identity _targetIdentity; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000E4F")]
	protected IDictionary ExternalProperties; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000E50")]
	protected IDictionary InternalProperties; //Field offset: 0x80

	[Token(Token = "0x17000370")]
	public override int ArgCount
	{
		[Address(RVA = "0x11B42D8", Offset = "0x11B42D8", Length = "0x18")]
		[Token(Token = "0x6001C71")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000371")]
	public override Object[] Args
	{
		[Address(RVA = "0x11B42F0", Offset = "0x11B42F0", Length = "0x8")]
		[Token(Token = "0x6001C72")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000372")]
	public override Exception Exception
	{
		[Address(RVA = "0x11B42F8", Offset = "0x11B42F8", Length = "0x8")]
		[Token(Token = "0x6001C73")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000373")]
	public override LogicalCallContext LogicalCallContext
	{
		[Address(RVA = "0x11B4300", Offset = "0x11B4300", Length = "0x64")]
		[Token(Token = "0x6001C74")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000374")]
	public override MethodBase MethodBase
	{
		[Address(RVA = "0x11B4364", Offset = "0x11B4364", Length = "0x10C")]
		[Token(Token = "0x6001C75")]
		 get { } //Length: 268
	}

	[Token(Token = "0x17000375")]
	public override string MethodName
	{
		[Address(RVA = "0x11B4470", Offset = "0x11B4470", Length = "0xB8")]
		[Token(Token = "0x6001C76")]
		 get { } //Length: 184
	}

	[Token(Token = "0x17000376")]
	public override object MethodSignature
	{
		[Address(RVA = "0x11B45E0", Offset = "0x11B45E0", Length = "0x11C")]
		[Token(Token = "0x6001C77")]
		 get { } //Length: 284
	}

	[Token(Token = "0x17000377")]
	public override Object[] OutArgs
	{
		[Address(RVA = "0x11B46FC", Offset = "0x11B46FC", Length = "0xA4")]
		[Token(Token = "0x6001C78")]
		 get { } //Length: 164
	}

	[Token(Token = "0x17000378")]
	public override IDictionary Properties
	{
		[Address(RVA = "0x11B0F7C", Offset = "0x11B0F7C", Length = "0x94")]
		[Token(Token = "0x6001C79")]
		 get { } //Length: 148
	}

	[Token(Token = "0x17000379")]
	public override object ReturnValue
	{
		[Address(RVA = "0x11B48A8", Offset = "0x11B48A8", Length = "0x8")]
		[Token(Token = "0x6001C7A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700037D")]
	private override Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity
	{
		[Address(RVA = "0x11B4DFC", Offset = "0x11B4DFC", Length = "0x8")]
		[Token(Token = "0x6001C82")]
		private get { } //Length: 8
		[Address(RVA = "0x11B4E04", Offset = "0x11B4E04", Length = "0x8")]
		[Token(Token = "0x6001C83")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700037C")]
	private override string System.Runtime.Remoting.Messaging.IInternalMessage.Uri
	{
		[Address(RVA = "0x11B4970", Offset = "0x11B4970", Length = "0x4")]
		[Token(Token = "0x6001C7E")]
		private get { } //Length: 4
		[Address(RVA = "0x11B4974", Offset = "0x11B4974", Length = "0x8")]
		[Token(Token = "0x6001C7F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700037A")]
	public override string TypeName
	{
		[Address(RVA = "0x11B4528", Offset = "0x11B4528", Length = "0xB8")]
		[Token(Token = "0x6001C7B")]
		 get { } //Length: 184
	}

	[Token(Token = "0x1700037B")]
	public override string Uri
	{
		[Address(RVA = "0x11B48B0", Offset = "0x11B48B0", Length = "0xB8")]
		[Token(Token = "0x6001C7C")]
		 get { } //Length: 184
		[Address(RVA = "0x11B4968", Offset = "0x11B4968", Length = "0x8")]
		[Token(Token = "0x6001C7D")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x11B0DE8", Offset = "0x11B0DE8", Length = "0x104")]
	[Token(Token = "0x6001C6C")]
	internal MethodResponse(Exception e, IMethodCallMessage msg) { }

	[Address(RVA = "0x11B0D10", Offset = "0x11B0D10", Length = "0xD4")]
	[Token(Token = "0x6001C6D")]
	internal MethodResponse(object returnValue, Object[] outArgs, LogicalCallContext callCtx, IMethodCallMessage msg) { }

	[Address(RVA = "0x11B3BF0", Offset = "0x11B3BF0", Length = "0x240")]
	[Token(Token = "0x6001C6E")]
	internal MethodResponse(IMethodCallMessage msg, CADMethodReturnMessage retmsg) { }

	[Address(RVA = "0x11B0EF0", Offset = "0x11B0EF0", Length = "0x88")]
	[Token(Token = "0x6001C6F")]
	internal MethodResponse(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11B42D8", Offset = "0x11B42D8", Length = "0x18")]
	[Token(Token = "0x6001C71")]
	public override int get_ArgCount() { }

	[Address(RVA = "0x11B42F0", Offset = "0x11B42F0", Length = "0x8")]
	[Token(Token = "0x6001C72")]
	public override Object[] get_Args() { }

	[Address(RVA = "0x11B42F8", Offset = "0x11B42F8", Length = "0x8")]
	[Token(Token = "0x6001C73")]
	public override Exception get_Exception() { }

	[Address(RVA = "0x11B4300", Offset = "0x11B4300", Length = "0x64")]
	[Token(Token = "0x6001C74")]
	public override LogicalCallContext get_LogicalCallContext() { }

	[Address(RVA = "0x11B4364", Offset = "0x11B4364", Length = "0x10C")]
	[Token(Token = "0x6001C75")]
	public override MethodBase get_MethodBase() { }

	[Address(RVA = "0x11B4470", Offset = "0x11B4470", Length = "0xB8")]
	[Token(Token = "0x6001C76")]
	public override string get_MethodName() { }

	[Address(RVA = "0x11B45E0", Offset = "0x11B45E0", Length = "0x11C")]
	[Token(Token = "0x6001C77")]
	public override object get_MethodSignature() { }

	[Address(RVA = "0x11B46FC", Offset = "0x11B46FC", Length = "0xA4")]
	[Token(Token = "0x6001C78")]
	public override Object[] get_OutArgs() { }

	[Address(RVA = "0x11B0F7C", Offset = "0x11B0F7C", Length = "0x94")]
	[Token(Token = "0x6001C79")]
	public override IDictionary get_Properties() { }

	[Address(RVA = "0x11B48A8", Offset = "0x11B48A8", Length = "0x8")]
	[Token(Token = "0x6001C7A")]
	public override object get_ReturnValue() { }

	[Address(RVA = "0x11B4528", Offset = "0x11B4528", Length = "0xB8")]
	[Token(Token = "0x6001C7B")]
	public override string get_TypeName() { }

	[Address(RVA = "0x11B48B0", Offset = "0x11B48B0", Length = "0xB8")]
	[Token(Token = "0x6001C7C")]
	public override string get_Uri() { }

	[Address(RVA = "0x11B497C", Offset = "0x11B497C", Length = "0x30")]
	[Token(Token = "0x6001C80")]
	public override object GetArg(int argNum) { }

	[Address(RVA = "0x11B49AC", Offset = "0x11B49AC", Length = "0x450")]
	[Token(Token = "0x6001C81")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11B3E30", Offset = "0x11B3E30", Length = "0x4A8")]
	[Token(Token = "0x6001C70")]
	internal void InitMethodProperty(string key, object value) { }

	[Address(RVA = "0x11B4968", Offset = "0x11B4968", Length = "0x8")]
	[Token(Token = "0x6001C7D")]
	public void set_Uri(string value) { }

	[Address(RVA = "0x11B4DFC", Offset = "0x11B4DFC", Length = "0x8")]
	[Token(Token = "0x6001C82")]
	private override Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	[Address(RVA = "0x11B4970", Offset = "0x11B4970", Length = "0x4")]
	[Token(Token = "0x6001C7E")]
	private override string System.Runtime.Remoting.Messaging.IInternalMessage.get_Uri() { }

	[Address(RVA = "0x11B4E04", Offset = "0x11B4E04", Length = "0x8")]
	[Token(Token = "0x6001C83")]
	private override void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }

	[Address(RVA = "0x11B4974", Offset = "0x11B4974", Length = "0x8")]
	[Token(Token = "0x6001C7F")]
	private override void System.Runtime.Remoting.Messaging.IInternalMessage.set_Uri(string value) { }

}

