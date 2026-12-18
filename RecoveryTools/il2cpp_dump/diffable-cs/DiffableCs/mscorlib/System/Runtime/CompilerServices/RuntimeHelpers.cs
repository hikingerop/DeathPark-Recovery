namespace System.Runtime.CompilerServices;

[Token(Token = "0x2000486")]
public static class RuntimeHelpers
{

	[Token(Token = "0x1700040F")]
	public static int OffsetToStringData
	{
		[Address(RVA = "0x11D8E54", Offset = "0x11D8E54", Length = "0x4")]
		[Token(Token = "0x60020AD")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x11DD10C", Offset = "0x11DD10C", Length = "0x48")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60020B1")]
	public static void EnsureSufficientExecutionStack() { }

	[Address(RVA = "0x11D8E54", Offset = "0x11D8E54", Length = "0x4")]
	[Token(Token = "0x60020AD")]
	public static int get_OffsetToStringData() { }

	[Address(RVA = "0x11DD0FC", Offset = "0x11DD0FC", Length = "0x8")]
	[Token(Token = "0x60020AE")]
	public static int GetHashCode(object o) { }

	[Address(RVA = "0x11DD104", Offset = "0x11DD104", Length = "0x4")]
	[Token(Token = "0x60020AF")]
	public static object GetObjectValue(object obj) { }

	[Address(RVA = "0x11DD0B4", Offset = "0x11DD0B4", Length = "0x4")]
	[Token(Token = "0x60020AB")]
	private static void InitializeArray(Array array, IntPtr fldHandle) { }

	[Address(RVA = "0x11DD0B8", Offset = "0x11DD0B8", Length = "0x44")]
	[Token(Token = "0x60020AC")]
	public static void InitializeArray(Array array, RuntimeFieldHandle fldHandle) { }

	[Address(RVA = "0xF4F55C", Offset = "0xF4F55C", Length = "0xF4")]
	[Token(Token = "0x60020B4")]
	public static bool IsReferenceOrContainsReferences() { }

	[Address(RVA = "0x11DD158", Offset = "0x11DD158", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x60020B3")]
	public static void PrepareConstrainedRegions() { }

	[Address(RVA = "0x11DD108", Offset = "0x11DD108", Length = "0x4")]
	[Token(Token = "0x60020B0")]
	private static bool SufficientExecutionStack() { }

	[Address(RVA = "0x11DD154", Offset = "0x11DD154", Length = "0x4")]
	[Token(Token = "0x60020B2")]
	public static bool TryEnsureSufficientExecutionStack() { }

}

