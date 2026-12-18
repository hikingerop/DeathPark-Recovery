namespace Firebase.Platform;

[Token(Token = "0x2000019")]
internal class MainThreadProperty
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000028")]
	private Func<T> getPropertyDelegate; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000029")]
	private int lastGetPropertyTickCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400002A")]
	private T cachedValue; //Field offset: 0x0

	[Token(Token = "0x1700000D")]
	public T Value
	{
		[Address(RVA = "0x1019E48", Offset = "0x1019E48", Length = "0x528")]
		[Token(Token = "0x600003F")]
		 get { } //Length: 1320
	}

	[Address(RVA = "0x1019DB8", Offset = "0x1019DB8", Length = "0x90")]
	[Token(Token = "0x600003E")]
	public MainThreadProperty`1(Func<T> getPropertyDelegate) { }

	[Address(RVA = "0x101A370", Offset = "0x101A370", Length = "0x2A0")]
	[CompilerGenerated]
	[Token(Token = "0x6000040")]
	private T <get_Value>b__5_0() { }

	[Address(RVA = "0x1019E48", Offset = "0x1019E48", Length = "0x528")]
	[Token(Token = "0x600003F")]
	public T get_Value() { }

}

