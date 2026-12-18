namespace Unity.Burst;

[IsReadOnly]
[Token(Token = "0x2000013")]
public struct FunctionPointer
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x400002D")]
	private readonly IntPtr _ptr; //Field offset: 0x0

	[Token(Token = "0x17000007")]
	public T Invoke
	{
		[Address(RVA = "0xFF0E28", Offset = "0xFF0E28", Length = "0x10C")]
		[Token(Token = "0x6000054")]
		 get { } //Length: 268
	}

	[Address(RVA = "0xFF0E20", Offset = "0xFF0E20", Length = "0x8")]
	[Token(Token = "0x6000053")]
	public FunctionPointer`1(IntPtr ptr) { }

	[Address(RVA = "0xFF0E28", Offset = "0xFF0E28", Length = "0x10C")]
	[Token(Token = "0x6000054")]
	public T get_Invoke() { }

}

