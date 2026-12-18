namespace System.IO;

[Token(Token = "0x2000618")]
internal sealed class PinnedBufferMemoryStream : UnmanagedMemoryStream
{
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4001852")]
	private Byte[] _array; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4001853")]
	private GCHandle _pinningHandle; //Field offset: 0x70

	[Address(RVA = "0x125A060", Offset = "0x125A060", Length = "0xB4")]
	[Token(Token = "0x6002D7A")]
	internal PinnedBufferMemoryStream(Byte[] array) { }

	[Address(RVA = "0x125A900", Offset = "0x125A900", Length = "0x28")]
	[Token(Token = "0x6002D7E")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x125A86C", Offset = "0x125A86C", Length = "0x94")]
	[Token(Token = "0x6002D7D")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x125A364", Offset = "0x125A364", Length = "0x4")]
	[Token(Token = "0x6002D7B")]
	public virtual int Read(Span<Byte> buffer) { }

	[Address(RVA = "0x125A588", Offset = "0x125A588", Length = "0x4")]
	[Token(Token = "0x6002D7C")]
	public virtual void Write(ReadOnlySpan<Byte> buffer) { }

}

