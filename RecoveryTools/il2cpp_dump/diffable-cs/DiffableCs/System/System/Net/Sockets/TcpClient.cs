namespace System.Net.Sockets;

[Token(Token = "0x20002B4")]
public class TcpClient : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C66")]
	private Socket m_ClientSocket; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C67")]
	private bool m_Active; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C68")]
	private NetworkStream m_DataStream; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C69")]
	private AddressFamily m_Family; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000C6A")]
	private bool m_CleanedUp; //Field offset: 0x2C

	[Token(Token = "0x170003E8")]
	public Socket Client
	{
		[Address(RVA = "0x16D34D0", Offset = "0x16D34D0", Length = "0x8")]
		[Token(Token = "0x60011E4")]
		 get { } //Length: 8
		[Address(RVA = "0x16D34D8", Offset = "0x16D34D8", Length = "0x8")]
		[Token(Token = "0x60011E5")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x16D333C", Offset = "0x16D333C", Length = "0x20")]
	[Token(Token = "0x60011E2")]
	public TcpClient() { }

	[Address(RVA = "0x16D335C", Offset = "0x16D335C", Length = "0x10C")]
	[Token(Token = "0x60011E3")]
	public TcpClient(AddressFamily family) { }

	[Address(RVA = "0x16D3CB0", Offset = "0x16D3CB0", Length = "0x68")]
	[Token(Token = "0x60011E8")]
	public IAsyncResult BeginConnect(string host, int port, AsyncCallback requestCallback, object state) { }

	[Address(RVA = "0x16D34E0", Offset = "0x16D34E0", Length = "0x6D4")]
	[Token(Token = "0x60011E6")]
	public void Connect(string hostname, int port) { }

	[Address(RVA = "0x16D3BB4", Offset = "0x16D3BB4", Length = "0xFC")]
	[Token(Token = "0x60011E7")]
	public void Connect(IPEndPoint remoteEP) { }

	[Address(RVA = "0x16D3D5C", Offset = "0x16D3D5C", Length = "0x174")]
	[Token(Token = "0x60011EA")]
	public Task ConnectAsync(string host, int port) { }

	[Address(RVA = "0x16D4008", Offset = "0x16D4008", Length = "0x1CC")]
	[Token(Token = "0x60011EC")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x16D41D4", Offset = "0x16D41D4", Length = "0x10")]
	[Token(Token = "0x60011ED")]
	public override void Dispose() { }

	[Address(RVA = "0x16D3D18", Offset = "0x16D3D18", Length = "0x44")]
	[Token(Token = "0x60011E9")]
	public void EndConnect(IAsyncResult asyncResult) { }

	[Address(RVA = "0x16D41E4", Offset = "0x16D41E4", Length = "0x90")]
	[Token(Token = "0x60011EE")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x16D34D0", Offset = "0x16D34D0", Length = "0x8")]
	[Token(Token = "0x60011E4")]
	public Socket get_Client() { }

	[Address(RVA = "0x16D3ED0", Offset = "0x16D3ED0", Length = "0x138")]
	[Token(Token = "0x60011EB")]
	public NetworkStream GetStream() { }

	[Address(RVA = "0x16D3468", Offset = "0x16D3468", Length = "0x68")]
	[Token(Token = "0x60011EF")]
	private void initialize() { }

	[Address(RVA = "0x16D34D8", Offset = "0x16D34D8", Length = "0x8")]
	[Token(Token = "0x60011E5")]
	public void set_Client(Socket value) { }

}

