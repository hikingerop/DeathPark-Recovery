namespace System.Net;

[Token(Token = "0x200023F")]
internal class ContentDecodeStream : WebReadStream
{
	[Token(Token = "0x2000240")]
	public enum Mode
	{
		GZip = 0,
		Deflate = 1,
	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40008F6")]
	private readonly Stream <OriginalInnerStream>k__BackingField; //Field offset: 0x40

	[Token(Token = "0x1700032A")]
	private Stream OriginalInnerStream
	{
		[Address(RVA = "0x177804C", Offset = "0x177804C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EBA")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x1778024", Offset = "0x1778024", Length = "0x28")]
	[Token(Token = "0x6000EBB")]
	private ContentDecodeStream(WebOperation operation, Stream decodeStream, Stream originalInnerStream) { }

	[Address(RVA = "0x1777F48", Offset = "0x1777F48", Length = "0xDC")]
	[Token(Token = "0x6000EB9")]
	public static ContentDecodeStream Create(WebOperation operation, Stream innerStream, Mode mode) { }

	[Address(RVA = "0x1778074", Offset = "0x1778074", Length = "0xF0")]
	[Token(Token = "0x6000EBD")]
	internal virtual Task FinishReading(CancellationToken cancellationToken) { }

	[Address(RVA = "0x177804C", Offset = "0x177804C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EBA")]
	private Stream get_OriginalInnerStream() { }

	[Address(RVA = "0x1778054", Offset = "0x1778054", Length = "0x20")]
	[Token(Token = "0x6000EBC")]
	protected virtual Task<Int32> ProcessReadAsync(Byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

}

