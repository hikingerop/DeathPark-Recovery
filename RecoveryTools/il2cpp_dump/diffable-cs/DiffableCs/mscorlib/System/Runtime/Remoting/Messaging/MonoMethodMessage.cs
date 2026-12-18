namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x200039B")]
internal class MonoMethodMessage : IMethodCallMessage, IMethodMessage, IMessage, IMethodReturnMessage, IInternalMessage
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E53")]
	private RuntimeMethodInfo method; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E54")]
	private Object[] args; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E55")]
	private String[] names; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E56")]
	private Byte[] arg_types; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E57")]
	public LogicalCallContext ctx; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E58")]
	public object rval; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000E59")]
	public Exception exc; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000E5A")]
	private AsyncResult asyncResult; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000E5B")]
	private CallType call_type; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000E5C")]
	private string uri; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000E5D")]
	private MCMDictionary properties; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000E5E")]
	private Identity identity; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000E5F")]
	private Type[] methodSignature; //Field offset: 0x70

	[Token(Token = "0x1700037F")]
	public override int ArgCount
	{
		[Address(RVA = "0x11B5554", Offset = "0x11B5554", Length = "0x38")]
		[Token(Token = "0x6001C8C")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000380")]
	public override Object[] Args
	{
		[Address(RVA = "0x11B5608", Offset = "0x11B5608", Length = "0x8")]
		[Token(Token = "0x6001C8D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700038C")]
	public AsyncResult AsyncResult
	{
		[Address(RVA = "0x11B59EC", Offset = "0x11B59EC", Length = "0x8")]
		[Token(Token = "0x6001C9D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700038D")]
	internal CallType CallType
	{
		[Address(RVA = "0x11B558C", Offset = "0x11B558C", Length = "0x7C")]
		[Token(Token = "0x6001C9E")]
		internal get { } //Length: 124
	}

	[Token(Token = "0x17000387")]
	public override Exception Exception
	{
		[Address(RVA = "0x11B5840", Offset = "0x11B5840", Length = "0x8")]
		[Token(Token = "0x6001C97")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000381")]
	public override LogicalCallContext LogicalCallContext
	{
		[Address(RVA = "0x11B5610", Offset = "0x11B5610", Length = "0x8")]
		[Token(Token = "0x6001C8E")]
		 get { } //Length: 8
		[Address(RVA = "0x11B5618", Offset = "0x11B5618", Length = "0x8")]
		[Token(Token = "0x6001C8F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000382")]
	public override MethodBase MethodBase
	{
		[Address(RVA = "0x11B5620", Offset = "0x11B5620", Length = "0x8")]
		[Token(Token = "0x6001C90")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000383")]
	public override string MethodName
	{
		[Address(RVA = "0x11B5628", Offset = "0x11B5628", Length = "0x54")]
		[Token(Token = "0x6001C91")]
		 get { } //Length: 84
	}

	[Token(Token = "0x17000384")]
	public override object MethodSignature
	{
		[Address(RVA = "0x11B567C", Offset = "0x11B567C", Length = "0x11C")]
		[Token(Token = "0x6001C92")]
		 get { } //Length: 284
	}

	[Token(Token = "0x17000388")]
	public override int OutArgCount
	{
		[Address(RVA = "0x11B5848", Offset = "0x11B5848", Length = "0x64")]
		[Token(Token = "0x6001C98")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000389")]
	public override Object[] OutArgs
	{
		[Address(RVA = "0x11B58AC", Offset = "0x11B58AC", Length = "0x128")]
		[Token(Token = "0x6001C99")]
		 get { } //Length: 296
	}

	[Token(Token = "0x1700037E")]
	public override IDictionary Properties
	{
		[Address(RVA = "0x11B54F0", Offset = "0x11B54F0", Length = "0x64")]
		[Token(Token = "0x6001C8B")]
		 get { } //Length: 100
	}

	[Token(Token = "0x1700038A")]
	public override object ReturnValue
	{
		[Address(RVA = "0x11B59D4", Offset = "0x11B59D4", Length = "0x8")]
		[Token(Token = "0x6001C9A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700038B")]
	private override Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity
	{
		[Address(RVA = "0x11B59DC", Offset = "0x11B59DC", Length = "0x8")]
		[Token(Token = "0x6001C9B")]
		private get { } //Length: 8
		[Address(RVA = "0x11B59E4", Offset = "0x11B59E4", Length = "0x8")]
		[Token(Token = "0x6001C9C")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000385")]
	public override string TypeName
	{
		[Address(RVA = "0x11B5798", Offset = "0x11B5798", Length = "0x68")]
		[Token(Token = "0x6001C93")]
		 get { } //Length: 104
	}

	[Token(Token = "0x17000386")]
	public override string Uri
	{
		[Address(RVA = "0x11B5800", Offset = "0x11B5800", Length = "0x8")]
		[Token(Token = "0x6001C94")]
		 get { } //Length: 8
		[Address(RVA = "0x11B5808", Offset = "0x11B5808", Length = "0x8")]
		[Token(Token = "0x6001C95")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x11B5210", Offset = "0x11B5210", Length = "0xC8")]
	[Token(Token = "0x6001C87")]
	public MonoMethodMessage(MethodBase method, Object[] out_args) { }

	[Address(RVA = "0x11B52D8", Offset = "0x11B52D8", Length = "0x130")]
	[Token(Token = "0x6001C88")]
	internal MonoMethodMessage(MethodInfo minfo, Object[] in_args, Object[] out_args) { }

	[Address(RVA = "0x11B54B8", Offset = "0x11B54B8", Length = "0x38")]
	[Token(Token = "0x6001C8A")]
	public MonoMethodMessage(Type type, string methodName, Object[] in_args) { }

	[Address(RVA = "0x11B5554", Offset = "0x11B5554", Length = "0x38")]
	[Token(Token = "0x6001C8C")]
	public override int get_ArgCount() { }

	[Address(RVA = "0x11B5608", Offset = "0x11B5608", Length = "0x8")]
	[Token(Token = "0x6001C8D")]
	public override Object[] get_Args() { }

	[Address(RVA = "0x11B59EC", Offset = "0x11B59EC", Length = "0x8")]
	[Token(Token = "0x6001C9D")]
	public AsyncResult get_AsyncResult() { }

	[Address(RVA = "0x11B558C", Offset = "0x11B558C", Length = "0x7C")]
	[Token(Token = "0x6001C9E")]
	internal CallType get_CallType() { }

	[Address(RVA = "0x11B5840", Offset = "0x11B5840", Length = "0x8")]
	[Token(Token = "0x6001C97")]
	public override Exception get_Exception() { }

	[Address(RVA = "0x11B5610", Offset = "0x11B5610", Length = "0x8")]
	[Token(Token = "0x6001C8E")]
	public override LogicalCallContext get_LogicalCallContext() { }

	[Address(RVA = "0x11B5620", Offset = "0x11B5620", Length = "0x8")]
	[Token(Token = "0x6001C90")]
	public override MethodBase get_MethodBase() { }

	[Address(RVA = "0x11B5628", Offset = "0x11B5628", Length = "0x54")]
	[Token(Token = "0x6001C91")]
	public override string get_MethodName() { }

	[Address(RVA = "0x11B567C", Offset = "0x11B567C", Length = "0x11C")]
	[Token(Token = "0x6001C92")]
	public override object get_MethodSignature() { }

	[Address(RVA = "0x11B5848", Offset = "0x11B5848", Length = "0x64")]
	[Token(Token = "0x6001C98")]
	public override int get_OutArgCount() { }

	[Address(RVA = "0x11B58AC", Offset = "0x11B58AC", Length = "0x128")]
	[Token(Token = "0x6001C99")]
	public override Object[] get_OutArgs() { }

	[Address(RVA = "0x11B54F0", Offset = "0x11B54F0", Length = "0x64")]
	[Token(Token = "0x6001C8B")]
	public override IDictionary get_Properties() { }

	[Address(RVA = "0x11B59D4", Offset = "0x11B59D4", Length = "0x8")]
	[Token(Token = "0x6001C9A")]
	public override object get_ReturnValue() { }

	[Address(RVA = "0x11B5798", Offset = "0x11B5798", Length = "0x68")]
	[Token(Token = "0x6001C93")]
	public override string get_TypeName() { }

	[Address(RVA = "0x11B5800", Offset = "0x11B5800", Length = "0x8")]
	[Token(Token = "0x6001C94")]
	public override string get_Uri() { }

	[Address(RVA = "0x11B5810", Offset = "0x11B5810", Length = "0x30")]
	[Token(Token = "0x6001C96")]
	public override object GetArg(int arg_num) { }

	[Address(RVA = "0x11B5408", Offset = "0x11B5408", Length = "0xB0")]
	[Token(Token = "0x6001C89")]
	private static MethodInfo GetMethodInfo(Type type, string methodName) { }

	[Address(RVA = "0x11B4FA8", Offset = "0x11B4FA8", Length = "0x268")]
	[Token(Token = "0x6001C86")]
	internal void InitMessage(RuntimeMethodInfo method, Object[] out_args) { }

	[Address(RVA = "0x11B59F4", Offset = "0x11B59F4", Length = "0x88")]
	[Token(Token = "0x6001C9F")]
	public bool NeedsOutProcessing(out int outCount) { }

	[Address(RVA = "0x11B5618", Offset = "0x11B5618", Length = "0x8")]
	[Token(Token = "0x6001C8F")]
	public void set_LogicalCallContext(LogicalCallContext value) { }

	[Address(RVA = "0x11B5808", Offset = "0x11B5808", Length = "0x8")]
	[Token(Token = "0x6001C95")]
	public override void set_Uri(string value) { }

	[Address(RVA = "0x11B59DC", Offset = "0x11B59DC", Length = "0x8")]
	[Token(Token = "0x6001C9B")]
	private override Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	[Address(RVA = "0x11B59E4", Offset = "0x11B59E4", Length = "0x8")]
	[Token(Token = "0x6001C9C")]
	private override void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }

}

