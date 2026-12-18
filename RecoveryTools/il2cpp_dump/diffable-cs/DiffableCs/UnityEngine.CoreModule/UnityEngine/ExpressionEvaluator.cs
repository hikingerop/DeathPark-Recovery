namespace UnityEngine;

[MovedFrom(True, "UnityEditor", "UnityEditor", null)]
[Token(Token = "0x20000A3")]
public class ExpressionEvaluator
{
	[CompilerGenerated]
	[Token(Token = "0x20000A9")]
	private sealed class <>c
	{
		[Token(Token = "0x4000204")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000205")]
		public static Func<String, Boolean> <>9__14_0; //Field offset: 0x8

		[Address(RVA = "0x19FD350", Offset = "0x19FD350", Length = "0x5C")]
		[Token(Token = "0x60002B4")]
		private static <>c() { }

		[Address(RVA = "0x19FD3AC", Offset = "0x19FD3AC", Length = "0x8")]
		[Token(Token = "0x60002B5")]
		public <>c() { }

		[Address(RVA = "0x19FD3B4", Offset = "0x19FD3B4", Length = "0x80")]
		[Token(Token = "0x60002B6")]
		internal bool <ExpressionToTokens>b__14_0(string f) { }

	}

	[Token(Token = "0x20000A7")]
	private enum Associativity
	{
		Left = 0,
		Right = 1,
	}

	[Token(Token = "0x20000A4")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	public class Expression
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001E8")]
		internal readonly String[] rpnTokens; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001E9")]
		internal readonly bool hasVariables; //Field offset: 0x18

		[Address(RVA = "0x19FD180", Offset = "0x19FD180", Length = "0x84")]
		[Token(Token = "0x60002A9")]
		internal Expression(string expression) { }

		[Address(RVA = "0x19FD204", Offset = "0x19FD204", Length = "0xA4")]
		[Token(Token = "0x60002AB")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0xF621F0", Offset = "0xF621F0", Length = "0x88")]
		[Token(Token = "0x60002AA")]
		public bool Evaluate(ref T value, int index = 0, int count = 1) { }

		[Address(RVA = "0x19FD2A8", Offset = "0x19FD2A8", Length = "0x1C")]
		[Token(Token = "0x60002AC")]
		public virtual int GetHashCode() { }

		[Address(RVA = "0x19FD2C4", Offset = "0x19FD2C4", Length = "0x4C")]
		[Token(Token = "0x60002AD")]
		public virtual string ToString() { }

	}

	[Token(Token = "0x20000A6")]
	private enum Op
	{
		Add = 0,
		Sub = 1,
		Mul = 2,
		Div = 3,
		Mod = 4,
		Neg = 5,
		Pow = 6,
		Sqrt = 7,
		Sin = 8,
		Cos = 9,
		Tan = 10,
		Floor = 11,
		Ceil = 12,
		Round = 13,
		Rand = 14,
		Linear = 15,
	}

	[Token(Token = "0x20000A8")]
	private class Operator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000200")]
		public readonly Op op; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000201")]
		public readonly int precedence; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000202")]
		public readonly Associativity associativity; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000203")]
		public readonly int inputs; //Field offset: 0x1C

		[Address(RVA = "0x19FD140", Offset = "0x19FD140", Length = "0x40")]
		[Token(Token = "0x60002B3")]
		public Operator(Op op, int precedence, int inputs, Associativity associativity) { }

	}

	[Token(Token = "0x20000A5")]
	private struct PcgRandom
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001EA")]
		private readonly ulong increment; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001EB")]
		private ulong state; //Field offset: 0x8

		[Address(RVA = "0x19FD118", Offset = "0x19FD118", Length = "0x28")]
		[Token(Token = "0x60002AE")]
		public PcgRandom(ulong state = 0, ulong sequence = 0) { }

		[Address(RVA = "0x19FCB70", Offset = "0x19FCB70", Length = "0x38")]
		[Token(Token = "0x60002AF")]
		public uint GetUInt() { }

		[Address(RVA = "0x19FD348", Offset = "0x19FD348", Length = "0x8")]
		[Token(Token = "0x60002B0")]
		private static uint RotateRight(uint v, int rot) { }

		[Address(RVA = "0x19FD310", Offset = "0x19FD310", Length = "0x20")]
		[Token(Token = "0x60002B2")]
		private void Step() { }

		[Address(RVA = "0x19FD330", Offset = "0x19FD330", Length = "0x18")]
		[Token(Token = "0x60002B1")]
		private static uint XshRr(ulong s) { }

	}

	[Token(Token = "0x40001E6")]
	private static PcgRandom s_Random; //Field offset: 0x0
	[Token(Token = "0x40001E7")]
	private static Dictionary<String, Operator> s_Operators; //Field offset: 0x10

	[Address(RVA = "0x19FCBA8", Offset = "0x19FCBA8", Length = "0x570")]
	[Token(Token = "0x60002A8")]
	private static ExpressionEvaluator() { }

	[Address(RVA = "0xF23250", Offset = "0xF23250", Length = "0x144")]
	[Token(Token = "0x6000299")]
	internal static bool Evaluate(string expression, out T value, out Expression delayed) { }

	[Address(RVA = "0x19FB580", Offset = "0x19FB580", Length = "0x48C")]
	[Token(Token = "0x600029B")]
	private static bool EvaluateDouble(String[] tokens, ref double value, int index, int count) { }

	[Address(RVA = "0x19FBBD8", Offset = "0x19FBBD8", Length = "0x350")]
	[Token(Token = "0x60002A6")]
	private static double EvaluateOp(Double[] values, Op op, int index, int count) { }

	[Address(RVA = "0xF23394", Offset = "0xF23394", Length = "0x418")]
	[Token(Token = "0x600029A")]
	private static bool EvaluateTokens(String[] tokens, ref T value, int index, int count) { }

	[Address(RVA = "0x19FC524", Offset = "0x19FC524", Length = "0x328")]
	[Token(Token = "0x600029E")]
	private static String[] ExpressionToTokens(string expression, out bool hasVariables) { }

	[Address(RVA = "0x19FCA04", Offset = "0x19FCA04", Length = "0x16C")]
	[Token(Token = "0x60002A5")]
	private static String[] FixUnaryOperators(String[] tokens) { }

	[Address(RVA = "0x19FBF8C", Offset = "0x19FBF8C", Length = "0x438")]
	[Token(Token = "0x600029C")]
	private static String[] InfixToRPN(String[] tokens) { }

	[Address(RVA = "0x19FBB2C", Offset = "0x19FBB2C", Length = "0xAC")]
	[Token(Token = "0x600029F")]
	private static bool IsCommand(string token) { }

	[Address(RVA = "0x19FC3C4", Offset = "0x19FC3C4", Length = "0x6C")]
	[Token(Token = "0x60002A1")]
	private static bool IsDelayedFunction(string token) { }

	[Address(RVA = "0x19FBA0C", Offset = "0x19FBA0C", Length = "0x80")]
	[Token(Token = "0x60002A2")]
	private static bool IsOperator(string token) { }

	[Address(RVA = "0x19FBF28", Offset = "0x19FBF28", Length = "0x64")]
	[Token(Token = "0x60002A0")]
	private static bool IsVariable(string token) { }

	[Address(RVA = "0x19FC430", Offset = "0x19FC430", Length = "0xF4")]
	[Token(Token = "0x600029D")]
	private static bool NeedToPop(Stack<String> operatorStack, Operator newOperator) { }

	[Address(RVA = "0x19FC84C", Offset = "0x19FC84C", Length = "0x1B8")]
	[Token(Token = "0x60002A4")]
	private static string PreFormatExpression(string expression) { }

	[Address(RVA = "0x19FBA8C", Offset = "0x19FBA8C", Length = "0xA0")]
	[Token(Token = "0x60002A3")]
	private static Operator TokenToOperator(string token) { }

	[Address(RVA = "0xF237AC", Offset = "0xF237AC", Length = "0x658")]
	[Token(Token = "0x60002A7")]
	private static bool TryParse(string expression, out T result) { }

}

