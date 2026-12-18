namespace System.Net.Sockets;

[Token(Token = "0x20002B7")]
internal sealed class SocketAsyncResult : IOAsyncResult
{
	[CompilerGenerated]
	[Token(Token = "0x20002B8")]
	private sealed class <>c
	{
		[Token(Token = "0x4000C92")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000C93")]
		public static WaitCallback <>9__27_0; //Field offset: 0x8

		[Address(RVA = "0x16D4CEC", Offset = "0x16D4CEC", Length = "0x5C")]
		[Token(Token = "0x600121D")]
		private static <>c() { }

		[Address(RVA = "0x16D4D48", Offset = "0x16D4D48", Length = "0x8")]
		[Token(Token = "0x600121E")]
		public <>c() { }

		[Address(RVA = "0x16D4D50", Offset = "0x16D4D50", Length = "0x78")]
		[Token(Token = "0x600121F")]
		internal void <Complete>b__27_0(object state) { }

	}

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C80")]
	public Socket socket; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C81")]
	public SocketOperation operation; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C82")]
	private Exception DelayedException; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000C83")]
	public EndPoint EndPoint; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000C84")]
	public Memory<Byte> Buffer; //Field offset: 0x50
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C85")]
	public int Offset; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000C86")]
	public int Size; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C87")]
	public SocketFlags SockFlags; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C88")]
	public Socket AcceptSocket; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C89")]
	public IPAddress[] Addresses; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C8A")]
	public int Port; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000C8B")]
	public IList<ArraySegment`1<Byte>> Buffers; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000C8C")]
	public bool ReuseSocket; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000C8D")]
	public int CurrentAddress; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000C8E")]
	public Socket AcceptedSocket; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000C8F")]
	public int Total; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000C90")]
	internal int error; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000C91")]
	public int EndCalled; //Field offset: 0xA8

	[Token(Token = "0x170003F6")]
	public SocketError ErrorCode
	{
		[Address(RVA = "0x16CCE38", Offset = "0x16CCE38", Length = "0x84")]
		[Token(Token = "0x6001213")]
		 get { } //Length: 132
	}

	[Token(Token = "0x170003F5")]
	public IntPtr Handle
	{
		[Address(RVA = "0x16CA7C4", Offset = "0x16CA7C4", Length = "0x28")]
		[Token(Token = "0x600120F")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x16D4BD4", Offset = "0x16D4BD4", Length = "0x8")]
	[Token(Token = "0x6001210")]
	public SocketAsyncResult() { }

	[Address(RVA = "0x16CA78C", Offset = "0x16CA78C", Length = "0x38")]
	[Token(Token = "0x6001212")]
	public SocketAsyncResult(Socket socket, AsyncCallback callback, object state, SocketOperation operation) { }

	[Address(RVA = "0x16CAB74", Offset = "0x16CAB74", Length = "0xA0")]
	[Token(Token = "0x6001214")]
	public void CheckIfThrowDelayedException() { }

	[Address(RVA = "0x16D19C8", Offset = "0x16D19C8", Length = "0x1E0")]
	[Token(Token = "0x6001216")]
	public void Complete() { }

	[Address(RVA = "0x16CC238", Offset = "0x16CC238", Length = "0x8")]
	[Token(Token = "0x6001217")]
	public void Complete(bool synch) { }

	[Address(RVA = "0x16CDC58", Offset = "0x16CDC58", Length = "0x8")]
	[Token(Token = "0x6001218")]
	public void Complete(int total) { }

	[Address(RVA = "0x16CC22C", Offset = "0x16CC22C", Length = "0xC")]
	[Token(Token = "0x6001219")]
	public void Complete(Exception e, bool synch) { }

	[Address(RVA = "0x16CDC50", Offset = "0x16CDC50", Length = "0x8")]
	[Token(Token = "0x600121A")]
	public void Complete(Exception e) { }

	[Address(RVA = "0x16D1264", Offset = "0x16D1264", Length = "0x8")]
	[Token(Token = "0x600121B")]
	public void Complete(Socket s) { }

	[Address(RVA = "0x16D1498", Offset = "0x16D1498", Length = "0xC")]
	[Token(Token = "0x600121C")]
	public void Complete(Socket s, int total) { }

	[Address(RVA = "0x16D4CE8", Offset = "0x16D4CE8", Length = "0x4")]
	[Token(Token = "0x6001215")]
	internal virtual void CompleteDisposed() { }

	[Address(RVA = "0x16CCE38", Offset = "0x16CCE38", Length = "0x84")]
	[Token(Token = "0x6001213")]
	public SocketError get_ErrorCode() { }

	[Address(RVA = "0x16CA7C4", Offset = "0x16CA7C4", Length = "0x28")]
	[Token(Token = "0x600120F")]
	public IntPtr get_Handle() { }

	[Address(RVA = "0x16CE1D4", Offset = "0x16CE1D4", Length = "0xB4")]
	[Token(Token = "0x6001211")]
	public void Init(Socket socket, AsyncCallback callback, object state, SocketOperation operation) { }

}

