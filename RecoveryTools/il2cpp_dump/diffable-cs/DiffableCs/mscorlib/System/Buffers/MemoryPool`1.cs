namespace System.Buffers;

[Token(Token = "0x2000607")]
public abstract class MemoryPool : IDisposable
{
	[Token(Token = "0x4001828")]
	private static readonly MemoryPool<T> s_shared; //Field offset: 0x0

	[Token(Token = "0x17000733")]
	public static MemoryPool<T> Shared
	{
		[Address(RVA = "0x101A9CC", Offset = "0x101A9CC", Length = "0x7C")]
		[Token(Token = "0x6002D14")]
		 get { } //Length: 124
	}

	[Address(RVA = "0x101AABC", Offset = "0x101AABC", Length = "0xE0")]
	[Token(Token = "0x6002D19")]
	private static MemoryPool`1() { }

	[Address(RVA = "0x101AA48", Offset = "0x101AA48", Length = "0x8")]
	[Token(Token = "0x6002D16")]
	protected MemoryPool`1() { }

	[Address(RVA = "0x101AA50", Offset = "0x101AA50", Length = "0x6C")]
	[Token(Token = "0x6002D17")]
	public override void Dispose() { }

	[Token(Token = "0x6002D18")]
	protected abstract void Dispose(bool disposing) { }

	[Address(RVA = "0x101A9CC", Offset = "0x101A9CC", Length = "0x7C")]
	[Token(Token = "0x6002D14")]
	public static MemoryPool<T> get_Shared() { }

	[Token(Token = "0x6002D15")]
	public abstract IMemoryOwner<T> Rent(int minBufferSize = -1) { }

}

