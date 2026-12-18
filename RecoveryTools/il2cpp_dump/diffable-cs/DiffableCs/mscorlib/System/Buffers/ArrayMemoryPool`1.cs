namespace System.Buffers;

[Token(Token = "0x2000605")]
internal sealed class ArrayMemoryPool : MemoryPool<T>
{
	[Token(Token = "0x2000606")]
	private sealed class ArrayMemoryPoolBuffer : IMemoryOwner<T>, IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001827")]
		private T[] _array; //Field offset: 0x0

		[Token(Token = "0x17000732")]
		public override Memory<T> Memory
		{
			[Address(RVA = "0xF86418", Offset = "0xF86418", Length = "0x50")]
			[Token(Token = "0x6002D12")]
			 get { } //Length: 80
		}

		[Address(RVA = "0xF86334", Offset = "0xF86334", Length = "0xE4")]
		[Token(Token = "0x6002D11")]
		public ArrayMemoryPoolBuffer(int size) { }

		[Address(RVA = "0xF86468", Offset = "0xF86468", Length = "0xE8")]
		[Token(Token = "0x6002D13")]
		public override void Dispose() { }

		[Address(RVA = "0xF86418", Offset = "0xF86418", Length = "0x50")]
		[Token(Token = "0x6002D12")]
		public override Memory<T> get_Memory() { }

	}


	[Address(RVA = "0xF865E4", Offset = "0xF865E4", Length = "0x60")]
	[Token(Token = "0x6002D10")]
	public ArrayMemoryPool`1() { }

	[Address(RVA = "0xF865E0", Offset = "0xF865E0", Length = "0x4")]
	[Token(Token = "0x6002D0F")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0xF86550", Offset = "0xF86550", Length = "0x90")]
	[Token(Token = "0x6002D0E")]
	public virtual IMemoryOwner<T> Rent(int minimumBufferSize = -1) { }

}

