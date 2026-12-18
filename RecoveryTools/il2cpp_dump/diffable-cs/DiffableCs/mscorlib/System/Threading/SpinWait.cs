namespace System.Threading;

[Token(Token = "0x20001D9")]
public struct SpinWait
{
	[Token(Token = "0x40008FD")]
	internal static readonly int SpinCountforSpinBeforeWait; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008FE")]
	private int _count; //Field offset: 0x0

	[Token(Token = "0x1700018D")]
	public int Count
	{
		[Address(RVA = "0x12F9180", Offset = "0x12F9180", Length = "0x8")]
		[Token(Token = "0x600111E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700018E")]
	public bool NextSpinWillYield
	{
		[Address(RVA = "0x12F9188", Offset = "0x12F9188", Length = "0x78")]
		[Token(Token = "0x600111F")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x12F93AC", Offset = "0x12F93AC", Length = "0x84")]
	[Token(Token = "0x6001123")]
	private static SpinWait() { }

	[Address(RVA = "0x12F9180", Offset = "0x12F9180", Length = "0x8")]
	[Token(Token = "0x600111E")]
	public int get_Count() { }

	[Address(RVA = "0x12F9188", Offset = "0x12F9188", Length = "0x78")]
	[Token(Token = "0x600111F")]
	public bool get_NextSpinWillYield() { }

	[Address(RVA = "0x12F9094", Offset = "0x12F9094", Length = "0x58")]
	[Token(Token = "0x6001120")]
	public void SpinOnce() { }

	[Address(RVA = "0x12F8CC4", Offset = "0x12F8CC4", Length = "0xF8")]
	[Token(Token = "0x6001121")]
	public void SpinOnce(int sleep1Threshold) { }

	[Address(RVA = "0x12F9200", Offset = "0x12F9200", Length = "0x1AC")]
	[Token(Token = "0x6001122")]
	private void SpinOnceCore(int sleep1Threshold) { }

}

