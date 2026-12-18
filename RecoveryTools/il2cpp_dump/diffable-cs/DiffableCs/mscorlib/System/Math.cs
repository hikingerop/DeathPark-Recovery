namespace System;

[Token(Token = "0x20000E2")]
public static class Math
{
	[Token(Token = "0x4000369")]
	private static double doubleRoundLimit; //Field offset: 0x0
	[Token(Token = "0x400036A")]
	private static Double[] roundPower10Double; //Field offset: 0x8

	[Address(RVA = "0x1299014", Offset = "0x1299014", Length = "0xB0")]
	[Token(Token = "0x600082D")]
	private static Math() { }

	[Address(RVA = "0x1298FC8", Offset = "0x1298FC8", Length = "0x8")]
	[Token(Token = "0x600081D")]
	public static float Abs(float value) { }

	[Address(RVA = "0x1298FC0", Offset = "0x1298FC0", Length = "0x8")]
	[Token(Token = "0x600081C")]
	public static double Abs(double value) { }

	[Address(RVA = "0x1298380", Offset = "0x1298380", Length = "0x64")]
	[Token(Token = "0x60007F4")]
	public static int Abs(int value) { }

	[Address(RVA = "0x1298494", Offset = "0x1298494", Length = "0x84")]
	[Token(Token = "0x60007F6")]
	public static decimal Abs(decimal value) { }

	[Address(RVA = "0x1298430", Offset = "0x1298430", Length = "0x64")]
	[Token(Token = "0x60007F5")]
	public static long Abs(long value) { }

	[Address(RVA = "0x1298FD0", Offset = "0x1298FD0", Length = "0x4")]
	[Token(Token = "0x600081E")]
	public static double Acos(double d) { }

	[Address(RVA = "0x1298FD4", Offset = "0x1298FD4", Length = "0x4")]
	[Token(Token = "0x600081F")]
	public static double Asin(double d) { }

	[Address(RVA = "0x1298FD8", Offset = "0x1298FD8", Length = "0x4")]
	[Token(Token = "0x6000820")]
	public static double Atan(double d) { }

	[Address(RVA = "0x1298FDC", Offset = "0x1298FDC", Length = "0x4")]
	[Token(Token = "0x6000821")]
	public static double Atan2(double y, double x) { }

	[Address(RVA = "0x1298FE0", Offset = "0x1298FE0", Length = "0x8")]
	[Token(Token = "0x6000822")]
	public static double Ceiling(double a) { }

	[Address(RVA = "0x129852C", Offset = "0x129852C", Length = "0xA0")]
	[Token(Token = "0x60007F9")]
	public static int Clamp(int value, int min, int max) { }

	[Address(RVA = "0x12985CC", Offset = "0x12985CC", Length = "0xAC")]
	[Token(Token = "0x60007FA")]
	public static float Clamp(float value, float min, float max) { }

	[Address(RVA = "0x1298FE8", Offset = "0x1298FE8", Length = "0x4")]
	[Token(Token = "0x6000823")]
	public static double Cos(double d) { }

	[Address(RVA = "0x1298518", Offset = "0x1298518", Length = "0x14")]
	[Token(Token = "0x60007F8")]
	public static int DivRem(int a, int b, out int result) { }

	[Address(RVA = "0x1298FEC", Offset = "0x1298FEC", Length = "0x4")]
	[Token(Token = "0x6000824")]
	public static double Exp(double d) { }

	[Address(RVA = "0x1298FF0", Offset = "0x1298FF0", Length = "0x8")]
	[Token(Token = "0x6000825")]
	public static double Floor(double d) { }

	[Address(RVA = "0x1298FF8", Offset = "0x1298FF8", Length = "0x4")]
	[Token(Token = "0x6000826")]
	public static double Log(double d) { }

	[Address(RVA = "0x1298678", Offset = "0x1298678", Length = "0xD4")]
	[Token(Token = "0x60007FB")]
	public static double Log(double a, double newBase) { }

	[Address(RVA = "0x1298FFC", Offset = "0x1298FFC", Length = "0x4")]
	[Token(Token = "0x6000827")]
	public static double Log10(double d) { }

	[Address(RVA = "0x1298854", Offset = "0x1298854", Length = "0x1C")]
	[Token(Token = "0x6000803")]
	public static float Max(float val1, float val2) { }

	[Address(RVA = "0x1298870", Offset = "0x1298870", Length = "0x14")]
	[CLSCompliant(False)]
	[NonVersionable]
	[Token(Token = "0x6000804")]
	public static ushort Max(ushort val1, ushort val2) { }

	[Address(RVA = "0x1298834", Offset = "0x1298834", Length = "0xC")]
	[NonVersionable]
	[Token(Token = "0x6000801")]
	public static long Max(long val1, long val2) { }

	[Address(RVA = "0x1298890", Offset = "0x1298890", Length = "0xC")]
	[CLSCompliant(False)]
	[NonVersionable]
	[Token(Token = "0x6000806")]
	public static ulong Max(ulong val1, ulong val2) { }

	[Address(RVA = "0x1298828", Offset = "0x1298828", Length = "0xC")]
	[NonVersionable]
	[Token(Token = "0x6000800")]
	public static int Max(int val1, int val2) { }

	[Address(RVA = "0x1298814", Offset = "0x1298814", Length = "0x14")]
	[NonVersionable]
	[Token(Token = "0x60007FF")]
	public static short Max(short val1, short val2) { }

	[Address(RVA = "0x12987F8", Offset = "0x12987F8", Length = "0x1C")]
	[Token(Token = "0x60007FE")]
	public static double Max(double val1, double val2) { }

	[Address(RVA = "0x1298760", Offset = "0x1298760", Length = "0x98")]
	[Token(Token = "0x60007FD")]
	public static decimal Max(decimal val1, decimal val2) { }

	[Address(RVA = "0x129874C", Offset = "0x129874C", Length = "0x14")]
	[NonVersionable]
	[Token(Token = "0x60007FC")]
	public static byte Max(byte val1, byte val2) { }

	[Address(RVA = "0x1298840", Offset = "0x1298840", Length = "0x14")]
	[CLSCompliant(False)]
	[NonVersionable]
	[Token(Token = "0x6000802")]
	public static sbyte Max(sbyte val1, sbyte val2) { }

	[Address(RVA = "0x1298884", Offset = "0x1298884", Length = "0xC")]
	[CLSCompliant(False)]
	[NonVersionable]
	[Token(Token = "0x6000805")]
	public static uint Max(uint val1, uint val2) { }

	[Address(RVA = "0x12989D4", Offset = "0x12989D4", Length = "0xC")]
	[CLSCompliant(False)]
	[NonVersionable]
	[Token(Token = "0x6000810")]
	public static uint Min(uint val1, uint val2) { }

	[Address(RVA = "0x12989A4", Offset = "0x12989A4", Length = "0x1C")]
	[Token(Token = "0x600080E")]
	public static float Min(float val1, float val2) { }

	[Address(RVA = "0x129889C", Offset = "0x129889C", Length = "0x14")]
	[NonVersionable]
	[Token(Token = "0x6000807")]
	public static byte Min(byte val1, byte val2) { }

	[Address(RVA = "0x12988B0", Offset = "0x12988B0", Length = "0x98")]
	[Token(Token = "0x6000808")]
	public static decimal Min(decimal val1, decimal val2) { }

	[Address(RVA = "0x1298948", Offset = "0x1298948", Length = "0x1C")]
	[Token(Token = "0x6000809")]
	public static double Min(double val1, double val2) { }

	[Address(RVA = "0x1298964", Offset = "0x1298964", Length = "0x14")]
	[NonVersionable]
	[Token(Token = "0x600080A")]
	public static short Min(short val1, short val2) { }

	[Address(RVA = "0x1298978", Offset = "0x1298978", Length = "0xC")]
	[NonVersionable]
	[Token(Token = "0x600080B")]
	public static int Min(int val1, int val2) { }

	[Address(RVA = "0x1298984", Offset = "0x1298984", Length = "0xC")]
	[NonVersionable]
	[Token(Token = "0x600080C")]
	public static long Min(long val1, long val2) { }

	[Address(RVA = "0x1298990", Offset = "0x1298990", Length = "0x14")]
	[CLSCompliant(False)]
	[NonVersionable]
	[Token(Token = "0x600080D")]
	public static sbyte Min(sbyte val1, sbyte val2) { }

	[Address(RVA = "0x12989E0", Offset = "0x12989E0", Length = "0xC")]
	[CLSCompliant(False)]
	[NonVersionable]
	[Token(Token = "0x6000811")]
	public static ulong Min(ulong val1, ulong val2) { }

	[Address(RVA = "0x12989C0", Offset = "0x12989C0", Length = "0x14")]
	[CLSCompliant(False)]
	[NonVersionable]
	[Token(Token = "0x600080F")]
	public static ushort Min(ushort val1, ushort val2) { }

	[Address(RVA = "0x1298E58", Offset = "0x1298E58", Length = "0x4")]
	[Token(Token = "0x600082C")]
	private static double ModF(double x, Double* intptr) { }

	[Address(RVA = "0x1299000", Offset = "0x1299000", Length = "0x4")]
	[Token(Token = "0x6000828")]
	public static double Pow(double x, double y) { }

	[Address(RVA = "0x1298ADC", Offset = "0x1298ADC", Length = "0x68")]
	[Token(Token = "0x6000814")]
	public static double Round(double value, int digits) { }

	[Address(RVA = "0x1298B44", Offset = "0x1298B44", Length = "0x2AC")]
	[Token(Token = "0x6000816")]
	public static double Round(double value, int digits, MidpointRounding mode) { }

	[Address(RVA = "0x1298DF0", Offset = "0x1298DF0", Length = "0x68")]
	[Token(Token = "0x6000815")]
	public static double Round(double value, MidpointRounding mode) { }

	[Address(RVA = "0x1298A58", Offset = "0x1298A58", Length = "0x84")]
	[Token(Token = "0x6000813")]
	public static double Round(double a) { }

	[Address(RVA = "0x12989EC", Offset = "0x12989EC", Length = "0x6C")]
	[Token(Token = "0x6000812")]
	public static decimal Round(decimal d) { }

	[Address(RVA = "0x1298ED4", Offset = "0x1298ED4", Length = "0x14")]
	[Token(Token = "0x6000818")]
	public static int Sign(long value) { }

	[Address(RVA = "0x1298E5C", Offset = "0x1298E5C", Length = "0x78")]
	[Token(Token = "0x6000817")]
	public static int Sign(double value) { }

	[Address(RVA = "0x1299004", Offset = "0x1299004", Length = "0x4")]
	[Token(Token = "0x6000829")]
	public static double Sin(double a) { }

	[Address(RVA = "0x1299008", Offset = "0x1299008", Length = "0x8")]
	[Token(Token = "0x600082A")]
	public static double Sqrt(double d) { }

	[Address(RVA = "0x1299010", Offset = "0x1299010", Length = "0x4")]
	[Token(Token = "0x600082B")]
	public static double Tan(double a) { }

	[Address(RVA = "0x12983E4", Offset = "0x12983E4", Length = "0x4C")]
	[StackTraceHidden]
	[Token(Token = "0x60007F7")]
	private static void ThrowAbsOverflow() { }

	[Address(RVA = "0xF3CF04", Offset = "0xF3CF04", Length = "0x12C")]
	[Token(Token = "0x600081B")]
	private static void ThrowMinMaxException(T min, T max) { }

	[Address(RVA = "0x1298F50", Offset = "0x1298F50", Length = "0x70")]
	[Token(Token = "0x600081A")]
	public static double Truncate(double d) { }

	[Address(RVA = "0x1298EE8", Offset = "0x1298EE8", Length = "0x68")]
	[Token(Token = "0x6000819")]
	public static decimal Truncate(decimal d) { }

}

