namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets::Method (64), Inherited = False)]
[ComVisible(True)]
[Token(Token = "0x200042C")]
public sealed class DllImportAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400116C")]
	internal string _val; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400116D")]
	public string EntryPoint; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400116E")]
	public CharSet CharSet; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400116F")]
	public bool SetLastError; //Field offset: 0x24
	[FieldOffset(Offset = "0x25")]
	[Token(Token = "0x4001170")]
	public bool ExactSpelling; //Field offset: 0x25
	[FieldOffset(Offset = "0x26")]
	[Token(Token = "0x4001171")]
	public bool PreserveSig; //Field offset: 0x26
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001172")]
	public CallingConvention CallingConvention; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4001173")]
	public bool BestFitMapping; //Field offset: 0x2C
	[FieldOffset(Offset = "0x2D")]
	[Token(Token = "0x4001174")]
	public bool ThrowOnUnmappableChar; //Field offset: 0x2D

	[Token(Token = "0x170003EB")]
	public string Value
	{
		[Address(RVA = "0x11D7D34", Offset = "0x11D7D34", Length = "0x8")]
		[Token(Token = "0x6001F88")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11D7C60", Offset = "0x11D7C60", Length = "0x84")]
	[Token(Token = "0x6001F86")]
	internal DllImportAttribute(string dllName, string entryPoint, CharSet charSet, bool exactSpelling, bool setLastError, bool preserveSig, CallingConvention callingConvention, bool bestFitMapping, bool throwOnUnmappableChar) { }

	[Address(RVA = "0x11D7D0C", Offset = "0x11D7D0C", Length = "0x28")]
	[Token(Token = "0x6001F87")]
	public DllImportAttribute(string dllName) { }

	[Address(RVA = "0x11D7D34", Offset = "0x11D7D34", Length = "0x8")]
	[Token(Token = "0x6001F88")]
	public string get_Value() { }

	[Address(RVA = "0x11D7AB4", Offset = "0x11D7AB4", Length = "0x1AC")]
	[Token(Token = "0x6001F84")]
	internal static Attribute GetCustomAttribute(RuntimeMethodInfo method) { }

	[Address(RVA = "0x11D7CE4", Offset = "0x11D7CE4", Length = "0x28")]
	[Token(Token = "0x6001F85")]
	internal static bool IsDefined(RuntimeMethodInfo method) { }

}

