namespace System.Buffers;

[Token(Token = "0x20005FF")]
public abstract class MemoryManager
{

	[Token(Token = "0x6002CF7")]
	public abstract Span<T> GetSpan() { }

	[Token(Token = "0x6002CF8")]
	public abstract MemoryHandle Pin(int elementIndex = 0) { }

	[Address(RVA = "0x101A9C0", Offset = "0x101A9C0", Length = "0xC")]
	[Token(Token = "0x6002CF9")]
	protected private override bool TryGetArray(out ArraySegment<T>& segment) { }

}

