namespace UnityEngine.Purchasing;

[Token(Token = "0x2000064")]
public class TimeSpanUnits
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000094")]
	public double days; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000095")]
	public int months; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000096")]
	public int years; //Field offset: 0x1C

	[Address(RVA = "0x187EC50", Offset = "0x187EC50", Length = "0x3C")]
	[Token(Token = "0x600011A")]
	public TimeSpanUnits(double d, int m, int y) { }

}

