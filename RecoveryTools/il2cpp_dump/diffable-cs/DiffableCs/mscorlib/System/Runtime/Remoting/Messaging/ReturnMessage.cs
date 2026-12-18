namespace System.Runtime.Remoting.Messaging;

[ComVisible(True)]
[Token(Token = "0x20003A1")]
public class ReturnMessage : IMethodReturnMessage, IMethodMessage, IMessage, IInternalMessage
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E69")]
	private Object[] _outArgs; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E6A")]
	private Object[] _args; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E6B")]
	private LogicalCallContext _callCtx; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E6C")]
	private object _returnValue; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E6D")]
	private string _uri; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E6E")]
	private Exception _exception; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000E6F")]
	private MethodBase _methodBase; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000E70")]
	private string _methodName; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000E71")]
	private Type[] _methodSignature; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000E72")]
	private string _typeName; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000E73")]
	private MethodReturnDictionary _properties; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000E74")]
	private Identity _targetIdentity; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000E75")]
	private ArgInfo _inArgInfo; //Field offset: 0x70

	[Token(Token = "0x1700038E")]
	public override int ArgCount
	{
		[Address(RVA = "0x11B62E8", Offset = "0x11B62E8", Length = "0x18")]
		[Token(Token = "0x6001CAB")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700038F")]
	public override Object[] Args
	{
		[Address(RVA = "0x11B6300", Offset = "0x11B6300", Length = "0x8")]
		[Token(Token = "0x6001CAC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000398")]
	public override Exception Exception
	{
		[Address(RVA = "0x11B6600", Offset = "0x11B6600", Length = "0x8")]
		[Token(Token = "0x6001CB8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000390")]
	public override LogicalCallContext LogicalCallContext
	{
		[Address(RVA = "0x11B6308", Offset = "0x11B6308", Length = "0x64")]
		[Token(Token = "0x6001CAD")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000391")]
	public override MethodBase MethodBase
	{
		[Address(RVA = "0x11B636C", Offset = "0x11B636C", Length = "0x8")]
		[Token(Token = "0x6001CAE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000392")]
	public override string MethodName
	{
		[Address(RVA = "0x11B6374", Offset = "0x11B6374", Length = "0x4C")]
		[Token(Token = "0x6001CAF")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000393")]
	public override object MethodSignature
	{
		[Address(RVA = "0x11B63C0", Offset = "0x11B63C0", Length = "0x12C")]
		[Token(Token = "0x6001CB0")]
		 get { } //Length: 300
	}

	[Token(Token = "0x17000399")]
	public override Object[] OutArgs
	{
		[Address(RVA = "0x11B6608", Offset = "0x11B6608", Length = "0x98")]
		[Token(Token = "0x6001CB9")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000394")]
	public override IDictionary Properties
	{
		[Address(RVA = "0x11B64EC", Offset = "0x11B64EC", Length = "0x64")]
		[Token(Token = "0x6001CB1")]
		 get { } //Length: 100
	}

	[Token(Token = "0x1700039A")]
	public override object ReturnValue
	{
		[Address(RVA = "0x11B66A0", Offset = "0x11B66A0", Length = "0x8")]
		[Token(Token = "0x6001CBA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700039B")]
	private override Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity
	{
		[Address(RVA = "0x11B66A8", Offset = "0x11B66A8", Length = "0x8")]
		[Token(Token = "0x6001CBB")]
		private get { } //Length: 8
		[Address(RVA = "0x11B66B0", Offset = "0x11B66B0", Length = "0x8")]
		[Token(Token = "0x6001CBC")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000397")]
	private override string System.Runtime.Remoting.Messaging.IInternalMessage.Uri
	{
		[Address(RVA = "0x11B65C0", Offset = "0x11B65C0", Length = "0x8")]
		[Token(Token = "0x6001CB5")]
		private get { } //Length: 8
		[Address(RVA = "0x11B65C8", Offset = "0x11B65C8", Length = "0x8")]
		[Token(Token = "0x6001CB6")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000395")]
	public override string TypeName
	{
		[Address(RVA = "0x11B6550", Offset = "0x11B6550", Length = "0x60")]
		[Token(Token = "0x6001CB2")]
		 get { } //Length: 96
	}

	[Token(Token = "0x17000396")]
	public override string Uri
	{
		[Address(RVA = "0x11B65B0", Offset = "0x11B65B0", Length = "0x8")]
		[Token(Token = "0x6001CB3")]
		 get { } //Length: 8
		[Address(RVA = "0x11B65B8", Offset = "0x11B65B8", Length = "0x8")]
		[Token(Token = "0x6001CB4")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x11B6038", Offset = "0x11B6038", Length = "0x168")]
	[Token(Token = "0x6001CA9")]
	public ReturnMessage(object ret, Object[] outArgs, int outArgsCount, LogicalCallContext callCtx, IMethodCallMessage mcm) { }

	[Address(RVA = "0x11B61A0", Offset = "0x11B61A0", Length = "0x148")]
	[Token(Token = "0x6001CAA")]
	public ReturnMessage(Exception e, IMethodCallMessage mcm) { }

	[Address(RVA = "0x11B62E8", Offset = "0x11B62E8", Length = "0x18")]
	[Token(Token = "0x6001CAB")]
	public override int get_ArgCount() { }

	[Address(RVA = "0x11B6300", Offset = "0x11B6300", Length = "0x8")]
	[Token(Token = "0x6001CAC")]
	public override Object[] get_Args() { }

	[Address(RVA = "0x11B6600", Offset = "0x11B6600", Length = "0x8")]
	[Token(Token = "0x6001CB8")]
	public override Exception get_Exception() { }

	[Address(RVA = "0x11B6308", Offset = "0x11B6308", Length = "0x64")]
	[Token(Token = "0x6001CAD")]
	public override LogicalCallContext get_LogicalCallContext() { }

	[Address(RVA = "0x11B636C", Offset = "0x11B636C", Length = "0x8")]
	[Token(Token = "0x6001CAE")]
	public override MethodBase get_MethodBase() { }

	[Address(RVA = "0x11B6374", Offset = "0x11B6374", Length = "0x4C")]
	[Token(Token = "0x6001CAF")]
	public override string get_MethodName() { }

	[Address(RVA = "0x11B63C0", Offset = "0x11B63C0", Length = "0x12C")]
	[Token(Token = "0x6001CB0")]
	public override object get_MethodSignature() { }

	[Address(RVA = "0x11B6608", Offset = "0x11B6608", Length = "0x98")]
	[Token(Token = "0x6001CB9")]
	public override Object[] get_OutArgs() { }

	[Address(RVA = "0x11B64EC", Offset = "0x11B64EC", Length = "0x64")]
	[Token(Token = "0x6001CB1")]
	public override IDictionary get_Properties() { }

	[Address(RVA = "0x11B66A0", Offset = "0x11B66A0", Length = "0x8")]
	[Token(Token = "0x6001CBA")]
	public override object get_ReturnValue() { }

	[Address(RVA = "0x11B6550", Offset = "0x11B6550", Length = "0x60")]
	[Token(Token = "0x6001CB2")]
	public override string get_TypeName() { }

	[Address(RVA = "0x11B65B0", Offset = "0x11B65B0", Length = "0x8")]
	[Token(Token = "0x6001CB3")]
	public override string get_Uri() { }

	[Address(RVA = "0x11B65D0", Offset = "0x11B65D0", Length = "0x30")]
	[Token(Token = "0x6001CB7")]
	public override object GetArg(int argNum) { }

	[Address(RVA = "0x11B65B8", Offset = "0x11B65B8", Length = "0x8")]
	[Token(Token = "0x6001CB4")]
	public void set_Uri(string value) { }

	[Address(RVA = "0x11B66A8", Offset = "0x11B66A8", Length = "0x8")]
	[Token(Token = "0x6001CBB")]
	private override Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	[Address(RVA = "0x11B65C0", Offset = "0x11B65C0", Length = "0x8")]
	[Token(Token = "0x6001CB5")]
	private override string System.Runtime.Remoting.Messaging.IInternalMessage.get_Uri() { }

	[Address(RVA = "0x11B66B0", Offset = "0x11B66B0", Length = "0x8")]
	[Token(Token = "0x6001CBC")]
	private override void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }

	[Address(RVA = "0x11B65C8", Offset = "0x11B65C8", Length = "0x8")]
	[Token(Token = "0x6001CB6")]
	private override void System.Runtime.Remoting.Messaging.IInternalMessage.set_Uri(string value) { }

}

