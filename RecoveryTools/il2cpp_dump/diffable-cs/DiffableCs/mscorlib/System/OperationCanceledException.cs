namespace System;

[Token(Token = "0x20000F6")]
public class OperationCanceledException : SystemException
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000385")]
	private CancellationToken _cancellationToken; //Field offset: 0x90

	[Token(Token = "0x17000096")]
	public private CancellationToken CancellationToken
	{
		[Address(RVA = "0x12A6DEC", Offset = "0x12A6DEC", Length = "0x8")]
		[Token(Token = "0x60008E6")]
		 get { } //Length: 8
		[Address(RVA = "0x12A6DF4", Offset = "0x12A6DF4", Length = "0x8")]
		[Token(Token = "0x60008E7")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x12A6DFC", Offset = "0x12A6DFC", Length = "0x58")]
	[Token(Token = "0x60008E8")]
	public OperationCanceledException() { }

	[Address(RVA = "0x12A6ECC", Offset = "0x12A6ECC", Length = "0x20")]
	[Token(Token = "0x60008E9")]
	public OperationCanceledException(string message) { }

	[Address(RVA = "0x12A6EEC", Offset = "0x12A6EEC", Length = "0x30")]
	[Token(Token = "0x60008EA")]
	public OperationCanceledException(string message, CancellationToken token) { }

	[Address(RVA = "0x12A6F1C", Offset = "0x12A6F1C", Length = "0x4")]
	[Token(Token = "0x60008EB")]
	protected OperationCanceledException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12A6DEC", Offset = "0x12A6DEC", Length = "0x8")]
	[Token(Token = "0x60008E6")]
	public CancellationToken get_CancellationToken() { }

	[Address(RVA = "0x12A6DF4", Offset = "0x12A6DF4", Length = "0x8")]
	[Token(Token = "0x60008E7")]
	private void set_CancellationToken(CancellationToken value) { }

}

