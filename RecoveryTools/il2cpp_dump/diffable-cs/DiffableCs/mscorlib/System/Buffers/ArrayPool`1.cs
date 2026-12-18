namespace System.Buffers;

[Token(Token = "0x20005F9")]
public abstract class ArrayPool
{
	[CompilerGenerated]
	[Token(Token = "0x4001810")]
	private static readonly ArrayPool<T> <Shared>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x1700072E")]
	public static ArrayPool<T> Shared
	{
		[Address(RVA = "0xF86644", Offset = "0xF86644", Length = "0x7C")]
		[CompilerGenerated]
		[Token(Token = "0x6002CE6")]
		 get { } //Length: 124
	}

	[Address(RVA = "0xF866C8", Offset = "0xF866C8", Length = "0xE0")]
	[Token(Token = "0x6002CEA")]
	private static ArrayPool`1() { }

	[Address(RVA = "0xF866C0", Offset = "0xF866C0", Length = "0x8")]
	[Token(Token = "0x6002CE9")]
	protected ArrayPool`1() { }

	[Address(RVA = "0xF86644", Offset = "0xF86644", Length = "0x7C")]
	[CompilerGenerated]
	[Token(Token = "0x6002CE6")]
	public static ArrayPool<T> get_Shared() { }

	[Token(Token = "0x6002CE7")]
	public abstract T[] Rent(int minimumLength) { }

	[Token(Token = "0x6002CE8")]
	public abstract void Return(T[] array, bool clearArray = false) { }

}

