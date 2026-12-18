namespace System.Net.Sockets;

[Token(Token = "0x20002B6")]
public class SocketAsyncEventArgs : EventArgs, IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C6F")]
	private bool disposed; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000C70")]
	internal int in_progress; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C71")]
	private EndPoint remote_ep; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C72")]
	private Socket current_socket; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C73")]
	internal SocketAsyncResult socket_async_result; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C74")]
	private Socket <AcceptSocket>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C75")]
	private int <BytesTransferred>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000C76")]
	private SocketAsyncOperation <LastOperation>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C77")]
	private SocketError <SocketError>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000C78")]
	private SocketFlags <SocketFlags>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000C79")]
	private object <UserToken>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000C7A")]
	private EventHandler<SocketAsyncEventArgs> Completed; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000C7B")]
	private Memory<Byte> _buffer; //Field offset: 0x58
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C7C")]
	private int _offset; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000C7D")]
	private int _count; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C7E")]
	private bool _bufferIsExplicitArray; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C7F")]
	private IList<ArraySegment`1<Byte>> _bufferList; //Field offset: 0x78

	[Token(Token = "0x170003E9")]
	public Socket AcceptSocket
	{
		[Address(RVA = "0x16D4B7C", Offset = "0x16D4B7C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011F5")]
		 get { } //Length: 8
		[Address(RVA = "0x16D4B84", Offset = "0x16D4B84", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011F6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003F4")]
	public IList<ArraySegment`1<Byte>> BufferList
	{
		[Address(RVA = "0x16D4CE0", Offset = "0x16D4CE0", Length = "0x8")]
		[Token(Token = "0x600120D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003EA")]
	public private int BytesTransferred
	{
		[Address(RVA = "0x16D4B8C", Offset = "0x16D4B8C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011F7")]
		 get { } //Length: 8
		[Address(RVA = "0x16D4B94", Offset = "0x16D4B94", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011F8")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170003F3")]
	public int Count
	{
		[Address(RVA = "0x16D4CD8", Offset = "0x16D4CD8", Length = "0x8")]
		[Token(Token = "0x600120C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003F0")]
	internal Socket CurrentSocket
	{
		[Address(RVA = "0x16D4C64", Offset = "0x16D4C64", Length = "0x8")]
		[Token(Token = "0x6001205")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003EB")]
	private SocketAsyncOperation LastOperation
	{
		[Address(RVA = "0x16D4B9C", Offset = "0x16D4B9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011F9")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170003F1")]
	public Memory<Byte> MemoryBuffer
	{
		[Address(RVA = "0x16D4CC4", Offset = "0x16D4CC4", Length = "0xC")]
		[Token(Token = "0x600120A")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170003F2")]
	public int Offset
	{
		[Address(RVA = "0x16D4CD0", Offset = "0x16D4CD0", Length = "0x8")]
		[Token(Token = "0x600120B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003EC")]
	public EndPoint RemoteEndPoint
	{
		[Address(RVA = "0x16D4BA4", Offset = "0x16D4BA4", Length = "0x8")]
		[Token(Token = "0x60011FA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003ED")]
	public SocketError SocketError
	{
		[Address(RVA = "0x16D4BAC", Offset = "0x16D4BAC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011FB")]
		 get { } //Length: 8
		[Address(RVA = "0x16D4BB4", Offset = "0x16D4BB4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011FC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003EE")]
	public SocketFlags SocketFlags
	{
		[Address(RVA = "0x16D4BBC", Offset = "0x16D4BBC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011FD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003EF")]
	public object UserToken
	{
		[Address(RVA = "0x16D4BC4", Offset = "0x16D4BC4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011FE")]
		 get { } //Length: 8
		[Address(RVA = "0x16D4BCC", Offset = "0x16D4BCC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011FF")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x16CEBCC", Offset = "0x16CEBCC", Length = "0x8C")]
	[Token(Token = "0x6001200")]
	internal SocketAsyncEventArgs(bool flowExecutionContext) { }

	[Address(RVA = "0x16D4C74", Offset = "0x16D4C74", Length = "0x28")]
	[Token(Token = "0x6001208")]
	internal void Complete_internal() { }

	[Address(RVA = "0x16D4C00", Offset = "0x16D4C00", Length = "0x64")]
	[Token(Token = "0x6001203")]
	public override void Dispose() { }

	[Address(RVA = "0x16D4BEC", Offset = "0x16D4BEC", Length = "0x14")]
	[Token(Token = "0x6001202")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x16D4BDC", Offset = "0x16D4BDC", Length = "0x10")]
	[Token(Token = "0x6001201")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x16D4B7C", Offset = "0x16D4B7C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011F5")]
	public Socket get_AcceptSocket() { }

	[Address(RVA = "0x16D4CE0", Offset = "0x16D4CE0", Length = "0x8")]
	[Token(Token = "0x600120D")]
	public IList<ArraySegment`1<Byte>> get_BufferList() { }

	[Address(RVA = "0x16D4B8C", Offset = "0x16D4B8C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011F7")]
	public int get_BytesTransferred() { }

	[Address(RVA = "0x16D4CD8", Offset = "0x16D4CD8", Length = "0x8")]
	[Token(Token = "0x600120C")]
	public int get_Count() { }

	[Address(RVA = "0x16D4C64", Offset = "0x16D4C64", Length = "0x8")]
	[Token(Token = "0x6001205")]
	internal Socket get_CurrentSocket() { }

	[Address(RVA = "0x16D4CC4", Offset = "0x16D4CC4", Length = "0xC")]
	[Token(Token = "0x600120A")]
	public Memory<Byte> get_MemoryBuffer() { }

	[Address(RVA = "0x16D4CD0", Offset = "0x16D4CD0", Length = "0x8")]
	[Token(Token = "0x600120B")]
	public int get_Offset() { }

	[Address(RVA = "0x16D4BAC", Offset = "0x16D4BAC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011FB")]
	public SocketError get_SocketError() { }

	[Address(RVA = "0x16D4BC4", Offset = "0x16D4BC4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011FE")]
	public object get_UserToken() { }

	[Address(RVA = "0x16D4C9C", Offset = "0x16D4C9C", Length = "0x28")]
	[Token(Token = "0x6001209")]
	protected override void OnCompleted(SocketAsyncEventArgs e) { }

	[Address(RVA = "0x16D4B84", Offset = "0x16D4B84", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011F6")]
	public void set_AcceptSocket(Socket value) { }

	[Address(RVA = "0x16D4B94", Offset = "0x16D4B94", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011F8")]
	private void set_BytesTransferred(int value) { }

	[Address(RVA = "0x16D4B9C", Offset = "0x16D4B9C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011F9")]
	private void set_LastOperation(SocketAsyncOperation value) { }

	[Address(RVA = "0x16D4BA4", Offset = "0x16D4BA4", Length = "0x8")]
	[Token(Token = "0x60011FA")]
	public void set_RemoteEndPoint(EndPoint value) { }

	[Address(RVA = "0x16D4BB4", Offset = "0x16D4BB4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011FC")]
	public void set_SocketError(SocketError value) { }

	[Address(RVA = "0x16D4BBC", Offset = "0x16D4BBC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011FD")]
	public void set_SocketFlags(SocketFlags value) { }

	[Address(RVA = "0x16D4BCC", Offset = "0x16D4BCC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011FF")]
	public void set_UserToken(object value) { }

	[Address(RVA = "0x16C632C", Offset = "0x16C632C", Length = "0xEC")]
	[Token(Token = "0x600120E")]
	public void SetBuffer(Memory<Byte> buffer) { }

	[Address(RVA = "0x16CE3E0", Offset = "0x16CE3E0", Length = "0x8")]
	[Token(Token = "0x6001204")]
	internal void SetBytesTransferred(int value) { }

	[Address(RVA = "0x16D4C6C", Offset = "0x16D4C6C", Length = "0x8")]
	[Token(Token = "0x6001206")]
	internal void SetCurrentSocket(Socket socket) { }

	[Address(RVA = "0x16CE324", Offset = "0x16CE324", Length = "0xBC")]
	[Token(Token = "0x6001207")]
	internal void SetLastOperation(SocketAsyncOperation op) { }

}

