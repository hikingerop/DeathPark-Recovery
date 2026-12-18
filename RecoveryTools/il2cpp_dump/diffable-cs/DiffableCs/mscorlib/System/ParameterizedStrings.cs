namespace System;

[Token(Token = "0x200019C")]
internal static class ParameterizedStrings
{
	[Token(Token = "0x200019D")]
	internal struct FormatParam
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40006A7")]
		private readonly int _int32; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006A8")]
		private readonly string _string; //Field offset: 0x8

		[Token(Token = "0x17000164")]
		public int Int32
		{
			[Address(RVA = "0x12ECB28", Offset = "0x12ECB28", Length = "0x8")]
			[Token(Token = "0x6000FC7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000166")]
		public object Object
		{
			[Address(RVA = "0x12EC478", Offset = "0x12EC478", Length = "0x38")]
			[Token(Token = "0x6000FC9")]
			 get { } //Length: 56
		}

		[Token(Token = "0x17000165")]
		public string String
		{
			[Address(RVA = "0x12EC454", Offset = "0x12EC454", Length = "0x24")]
			[Token(Token = "0x6000FC8")]
			 get { } //Length: 36
		}

		[Address(RVA = "0x12ECB10", Offset = "0x12ECB10", Length = "0xC")]
		[Token(Token = "0x6000FC4")]
		public FormatParam(int value) { }

		[Address(RVA = "0x12ECB1C", Offset = "0x12ECB1C", Length = "0xC")]
		[Token(Token = "0x6000FC5")]
		private FormatParam(int intValue, string stringValue) { }

		[Address(RVA = "0x12ECB28", Offset = "0x12ECB28", Length = "0x8")]
		[Token(Token = "0x6000FC7")]
		public int get_Int32() { }

		[Address(RVA = "0x12EC478", Offset = "0x12EC478", Length = "0x38")]
		[Token(Token = "0x6000FC9")]
		public object get_Object() { }

		[Address(RVA = "0x12EC454", Offset = "0x12EC454", Length = "0x24")]
		[Token(Token = "0x6000FC8")]
		public string get_String() { }

		[Address(RVA = "0x12E97B4", Offset = "0x12E97B4", Length = "0xC")]
		[Token(Token = "0x6000FC6")]
		public static FormatParam op_Implicit(int value) { }

	}

	[Token(Token = "0x200019E")]
	private sealed class LowLevelStack
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006A9")]
		private FormatParam[] _arr; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006AA")]
		private int _count; //Field offset: 0x18

		[Address(RVA = "0x12EBB50", Offset = "0x12EBB50", Length = "0x50")]
		[Token(Token = "0x6000FCA")]
		public LowLevelStack() { }

		[Address(RVA = "0x12EBBA0", Offset = "0x12EBBA0", Length = "0x28")]
		[Token(Token = "0x6000FCD")]
		public void Clear() { }

		[Address(RVA = "0x12EC3C8", Offset = "0x12EC3C8", Length = "0x8C")]
		[Token(Token = "0x6000FCB")]
		public FormatParam Pop() { }

		[Address(RVA = "0x12EC6B0", Offset = "0x12EC6B0", Length = "0xD4")]
		[Token(Token = "0x6000FCC")]
		public void Push(FormatParam item) { }

	}

	[ThreadStatic]
	[Token(Token = "0x40006A6")]
	private static LowLevelStack _cachedStack; //Field offset: 0x80000000

	[Address(RVA = "0x12EC88C", Offset = "0x12EC88C", Length = "0xC")]
	[Token(Token = "0x6000FBD")]
	private static bool AsBool(int i) { }

	[Address(RVA = "0x12EC884", Offset = "0x12EC884", Length = "0x8")]
	[Token(Token = "0x6000FBE")]
	private static int AsInt(bool b) { }

	[Address(RVA = "0x12E97C0", Offset = "0x12E97C0", Length = "0x15C")]
	[Token(Token = "0x6000FBB")]
	public static string Evaluate(string format, FormatParam[] args) { }

	[Address(RVA = "0x12EBBC8", Offset = "0x12EBBC8", Length = "0x800")]
	[Token(Token = "0x6000FBC")]
	private static string EvaluateInternal(string format, ref int pos, FormatParam[] args, LowLevelStack stack, ref FormatParam[] dynamicVars, ref FormatParam[] staticVars) { }

	[Address(RVA = "0x12EC4B0", Offset = "0x12EC4B0", Length = "0x200")]
	[Token(Token = "0x6000FC2")]
	private static string FormatPrintF(string format, object arg) { }

	[Address(RVA = "0x12EC784", Offset = "0x12EC784", Length = "0x100")]
	[Token(Token = "0x6000FC3")]
	private static FormatParam[] GetDynamicOrStaticVariables(char c, ref FormatParam[] dynamicVars, ref FormatParam[] staticVars, out int index) { }

	[Address(RVA = "0x12EC98C", Offset = "0x12EC98C", Length = "0xCC")]
	[Token(Token = "0x6000FC0")]
	private static int snprintf(Byte* str, IntPtr size, string format, string arg1) { }

	[Address(RVA = "0x12ECA58", Offset = "0x12ECA58", Length = "0xB8")]
	[Token(Token = "0x6000FC1")]
	private static int snprintf(Byte* str, IntPtr size, string format, int arg1) { }

	[Address(RVA = "0x12EC898", Offset = "0x12EC898", Length = "0xF4")]
	[Token(Token = "0x6000FBF")]
	private static string StringFromAsciiBytes(Byte[] buffer, int offset, int length) { }

}

