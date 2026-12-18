namespace System.Net.Security;

[Token(Token = "0x20002BB")]
public abstract class AuthenticatedStream : Stream
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000CA7")]
	private Stream _InnerStream; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000CA8")]
	private bool _LeaveStreamOpen; //Field offset: 0x30

	[Token(Token = "0x170003FC")]
	protected Stream InnerStream
	{
		[Address(RVA = "0x16D50C0", Offset = "0x16D50C0", Length = "0x8")]
		[Token(Token = "0x600122A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003FD")]
	public abstract bool IsAuthenticated
	{
		[Token(Token = "0x600122C")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x16D4F30", Offset = "0x16D4F30", Length = "0x190")]
	[Token(Token = "0x6001229")]
	protected AuthenticatedStream(Stream innerStream, bool leaveInnerStreamOpen) { }

	[Address(RVA = "0x16D50C8", Offset = "0x16D50C8", Length = "0xE4")]
	[Token(Token = "0x600122B")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x16D50C0", Offset = "0x16D50C0", Length = "0x8")]
	[Token(Token = "0x600122A")]
	protected Stream get_InnerStream() { }

	[Token(Token = "0x600122C")]
	public abstract bool get_IsAuthenticated() { }

}

