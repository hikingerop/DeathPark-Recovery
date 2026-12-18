namespace System.Threading;

[IsReadOnly]
[Token(Token = "0x20001C5")]
public struct AsyncLocalValueChangedArgs
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008DB")]
	private readonly T <PreviousValue>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008DC")]
	private readonly T <CurrentValue>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008DD")]
	private readonly bool <ThreadContextChanged>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000185")]
	public T CurrentValue
	{
		[Address(RVA = "0xF8BEA0", Offset = "0xF8BEA0", Length = "0x8C")]
		[CompilerGenerated]
		[Token(Token = "0x60010D2")]
		 get { } //Length: 140
	}

	[Address(RVA = "0xF8BF2C", Offset = "0xF8BF2C", Length = "0x23C")]
	[Token(Token = "0x60010D3")]
	internal AsyncLocalValueChangedArgs`1(T previousValue, T currentValue, bool contextChanged) { }

	[Address(RVA = "0xF8BEA0", Offset = "0xF8BEA0", Length = "0x8C")]
	[CompilerGenerated]
	[Token(Token = "0x60010D2")]
	public T get_CurrentValue() { }

}

