namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x200038B")]
internal class ErrorMessage : IMethodCallMessage, IMethodMessage, IMessage
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E2E")]
	private string _uri; //Field offset: 0x10

	[Token(Token = "0x17000340")]
	public override int ArgCount
	{
		[Address(RVA = "0x11B1240", Offset = "0x11B1240", Length = "0x8")]
		[Token(Token = "0x6001C11")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000341")]
	public override Object[] Args
	{
		[Address(RVA = "0x11B1248", Offset = "0x11B1248", Length = "0x8")]
		[Token(Token = "0x6001C12")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000348")]
	public override LogicalCallContext LogicalCallContext
	{
		[Address(RVA = "0x11B12F8", Offset = "0x11B12F8", Length = "0x8")]
		[Token(Token = "0x6001C1A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000342")]
	public override MethodBase MethodBase
	{
		[Address(RVA = "0x11B1250", Offset = "0x11B1250", Length = "0x8")]
		[Token(Token = "0x6001C13")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000343")]
	public override string MethodName
	{
		[Address(RVA = "0x11B1258", Offset = "0x11B1258", Length = "0x40")]
		[Token(Token = "0x6001C14")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000344")]
	public override object MethodSignature
	{
		[Address(RVA = "0x11B1298", Offset = "0x11B1298", Length = "0x8")]
		[Token(Token = "0x6001C15")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000345")]
	public override IDictionary Properties
	{
		[Address(RVA = "0x11B12A0", Offset = "0x11B12A0", Length = "0x8")]
		[Token(Token = "0x6001C16")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000346")]
	public override string TypeName
	{
		[Address(RVA = "0x11B12A8", Offset = "0x11B12A8", Length = "0x40")]
		[Token(Token = "0x6001C17")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000347")]
	public override string Uri
	{
		[Address(RVA = "0x11B12E8", Offset = "0x11B12E8", Length = "0x8")]
		[Token(Token = "0x6001C18")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11B11F0", Offset = "0x11B11F0", Length = "0x50")]
	[Token(Token = "0x6001C10")]
	public ErrorMessage() { }

	[Address(RVA = "0x11B1240", Offset = "0x11B1240", Length = "0x8")]
	[Token(Token = "0x6001C11")]
	public override int get_ArgCount() { }

	[Address(RVA = "0x11B1248", Offset = "0x11B1248", Length = "0x8")]
	[Token(Token = "0x6001C12")]
	public override Object[] get_Args() { }

	[Address(RVA = "0x11B12F8", Offset = "0x11B12F8", Length = "0x8")]
	[Token(Token = "0x6001C1A")]
	public override LogicalCallContext get_LogicalCallContext() { }

	[Address(RVA = "0x11B1250", Offset = "0x11B1250", Length = "0x8")]
	[Token(Token = "0x6001C13")]
	public override MethodBase get_MethodBase() { }

	[Address(RVA = "0x11B1258", Offset = "0x11B1258", Length = "0x40")]
	[Token(Token = "0x6001C14")]
	public override string get_MethodName() { }

	[Address(RVA = "0x11B1298", Offset = "0x11B1298", Length = "0x8")]
	[Token(Token = "0x6001C15")]
	public override object get_MethodSignature() { }

	[Address(RVA = "0x11B12A0", Offset = "0x11B12A0", Length = "0x8")]
	[Token(Token = "0x6001C16")]
	public override IDictionary get_Properties() { }

	[Address(RVA = "0x11B12A8", Offset = "0x11B12A8", Length = "0x40")]
	[Token(Token = "0x6001C17")]
	public override string get_TypeName() { }

	[Address(RVA = "0x11B12E8", Offset = "0x11B12E8", Length = "0x8")]
	[Token(Token = "0x6001C18")]
	public override string get_Uri() { }

	[Address(RVA = "0x11B12F0", Offset = "0x11B12F0", Length = "0x8")]
	[Token(Token = "0x6001C19")]
	public override object GetArg(int arg_num) { }

}

