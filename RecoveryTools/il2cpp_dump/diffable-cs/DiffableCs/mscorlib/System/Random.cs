namespace System;

[Token(Token = "0x20000FC")]
public class Random
{
	[ThreadStatic]
	[Token(Token = "0x4000390")]
	private static Random t_threadRandom; //Field offset: 0x80000000
	[Token(Token = "0x4000391")]
	private static readonly Random s_globalRandom; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400038D")]
	private int _inext; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400038E")]
	private int _inextp; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400038F")]
	private Int32[] _seedArray; //Field offset: 0x18

	[Address(RVA = "0x12A9020", Offset = "0x12A9020", Length = "0x7C")]
	[Token(Token = "0x6000915")]
	private static Random() { }

	[Address(RVA = "0x12A8958", Offset = "0x12A8958", Length = "0x5C")]
	[Token(Token = "0x600090A")]
	public Random() { }

	[Address(RVA = "0x12A8B78", Offset = "0x12A8B78", Length = "0x19C")]
	[Token(Token = "0x600090B")]
	public Random(int Seed) { }

	[Address(RVA = "0x12A8DC4", Offset = "0x12A8DC4", Length = "0x24")]
	[Token(Token = "0x600090F")]
	private static int GenerateGlobalSeed() { }

	[Address(RVA = "0x12A89B4", Offset = "0x12A89B4", Length = "0x1C4")]
	[Token(Token = "0x600090E")]
	private static int GenerateSeed() { }

	[Address(RVA = "0x12A8DEC", Offset = "0x12A8DEC", Length = "0x4C")]
	[Token(Token = "0x6000911")]
	private double GetSampleForLargeRange() { }

	[Address(RVA = "0x12A8D34", Offset = "0x12A8D34", Length = "0x90")]
	[Token(Token = "0x600090D")]
	private int InternalSample() { }

	[Address(RVA = "0x12A8DE8", Offset = "0x12A8DE8", Length = "0x4")]
	[Token(Token = "0x6000910")]
	public override int Next() { }

	[Address(RVA = "0x12A8E38", Offset = "0x12A8E38", Length = "0x118")]
	[Token(Token = "0x6000912")]
	public override int Next(int minValue, int maxValue) { }

	[Address(RVA = "0x12A8F50", Offset = "0x12A8F50", Length = "0xC4")]
	[Token(Token = "0x6000913")]
	public override int Next(int maxValue) { }

	[Address(RVA = "0x12A9014", Offset = "0x12A9014", Length = "0xC")]
	[Token(Token = "0x6000914")]
	public override double NextDouble() { }

	[Address(RVA = "0x12A8D14", Offset = "0x12A8D14", Length = "0x20")]
	[Token(Token = "0x600090C")]
	protected override double Sample() { }

}

