namespace Unity.Burst;

[IsReadOnly]
[Token(Token = "0x2000014")]
public struct SharedStatic
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400002E")]
	private readonly Void* _buffer; //Field offset: 0x0

	[Token(Token = "0x17000008")]
	public T Data
	{
		[Address(RVA = "0x104D8AC", Offset = "0x104D8AC", Length = "0x2C")]
		[Token(Token = "0x6000056")]
		 get { } //Length: 44
	}

	[Address(RVA = "0x104D8A4", Offset = "0x104D8A4", Length = "0x8")]
	[Token(Token = "0x6000055")]
	private SharedStatic`1(Void* buffer) { }

	[Address(RVA = "0x104D8AC", Offset = "0x104D8AC", Length = "0x2C")]
	[Token(Token = "0x6000056")]
	public T get_Data() { }

	[Address(RVA = "0x104D8D8", Offset = "0x104D8D8", Length = "0xA8")]
	[Token(Token = "0x6000057")]
	public static SharedStatic<T> GetOrCreateUnsafe(uint alignment, long hashCode, long subHashCode) { }

}

