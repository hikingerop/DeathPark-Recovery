namespace System.Numerics;

[DefaultMember("Item")]
[Intrinsic]
[Token(Token = "0x200050B")]
public struct Vector : IEquatable<Vector`1<T>>, IFormattable
{
	[Token(Token = "0x200050C")]
	private struct VectorSizeHelper
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001444")]
		internal Vector<T> _placeholder; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001445")]
		internal byte _byte; //Field offset: 0x0

	}

	[Token(Token = "0x4001440")]
	private static readonly int s_count; //Field offset: 0x0
	[Token(Token = "0x4001441")]
	private static readonly Vector<T> s_zero; //Field offset: 0x0
	[Token(Token = "0x4001442")]
	private static readonly Vector<T> s_one; //Field offset: 0x0
	[Token(Token = "0x4001443")]
	private static readonly Vector<T> s_allOnes; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400143F")]
	private Register register; //Field offset: 0x0

	[Token(Token = "0x17000528")]
	public static int Count
	{
		[Address(RVA = "0x10B3664", Offset = "0x10B3664", Length = "0x7C")]
		[Intrinsic]
		[Token(Token = "0x60024F7")]
		 get { } //Length: 124
	}

	[Token(Token = "0x1700052A")]
	public T Item
	{
		[Address(RVA = "0x10B74E8", Offset = "0x10B74E8", Length = "0x76C")]
		[Intrinsic]
		[Token(Token = "0x60024FE")]
		 get { } //Length: 1900
	}

	[Token(Token = "0x17000529")]
	public static Vector<T> Zero
	{
		[Address(RVA = "0x10B36E0", Offset = "0x10B36E0", Length = "0x7C")]
		[Intrinsic]
		[Token(Token = "0x60024F8")]
		 get { } //Length: 124
	}

	[Address(RVA = "0x10BF294", Offset = "0x10BF294", Length = "0x288")]
	[Token(Token = "0x600250B")]
	private static Vector`1() { }

	[Address(RVA = "0x10B3BC4", Offset = "0x10B3BC4", Length = "0x2B6C")]
	[Intrinsic]
	[Token(Token = "0x60024FA")]
	public Vector`1(T value) { }

	[Address(RVA = "0x10B6730", Offset = "0x10B6730", Length = "0x88")]
	[Token(Token = "0x60024FB")]
	internal Vector`1(Void* dataPointer) { }

	[Address(RVA = "0x10B67B8", Offset = "0x10B67B8", Length = "0xD24")]
	[Token(Token = "0x60024FC")]
	internal Vector`1(Void* dataPointer, int offset) { }

	[Address(RVA = "0x10B74DC", Offset = "0x10B74DC", Length = "0xC")]
	[Token(Token = "0x60024FD")]
	private Vector`1(ref Register existingRegister) { }

	[Address(RVA = "0x10BB4BC", Offset = "0x10BB4BC", Length = "0x25E8")]
	[Intrinsic]
	[Token(Token = "0x6002507")]
	internal static Vector<T> Equals(Vector<T> left, Vector<T> right) { }

	[Address(RVA = "0x10B7D84", Offset = "0x10B7D84", Length = "0xA44")]
	[Intrinsic]
	[Token(Token = "0x6002500")]
	public override bool Equals(Vector<T> other) { }

	[Address(RVA = "0x10B7C54", Offset = "0x10B7C54", Length = "0x130")]
	[Token(Token = "0x60024FF")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x10B3664", Offset = "0x10B3664", Length = "0x7C")]
	[Intrinsic]
	[Token(Token = "0x60024F7")]
	public static int get_Count() { }

	[Address(RVA = "0x10B74E8", Offset = "0x10B74E8", Length = "0x76C")]
	[Intrinsic]
	[Token(Token = "0x60024FE")]
	public T get_Item(int index) { }

	[Address(RVA = "0x10B36E0", Offset = "0x10B36E0", Length = "0x7C")]
	[Intrinsic]
	[Token(Token = "0x60024F8")]
	public static Vector<T> get_Zero() { }

	[Address(RVA = "0x10BEC78", Offset = "0x10BEC78", Length = "0x61C")]
	[Token(Token = "0x600250A")]
	private static T GetAllBitsSetValue() { }

	[Address(RVA = "0x10B87C8", Offset = "0x10B87C8", Length = "0x243C")]
	[Token(Token = "0x6002501")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x10BE654", Offset = "0x10BE654", Length = "0x624")]
	[Token(Token = "0x6002509")]
	private static T GetOneValue() { }

	[Address(RVA = "0x10B375C", Offset = "0x10B375C", Length = "0x468")]
	[Token(Token = "0x60024F9")]
	private static int InitializeCount() { }

	[Address(RVA = "0x10BB294", Offset = "0x10BB294", Length = "0xBC")]
	[Token(Token = "0x6002504")]
	public static bool op_Equality(Vector<T> left, Vector<T> right) { }

	[Address(RVA = "0x10BB478", Offset = "0x10BB478", Length = "0x44")]
	[CLSCompliant(False)]
	[Intrinsic]
	[Token(Token = "0x6002506")]
	public static Vector<UInt64> op_Explicit(Vector<T> value) { }

	[Address(RVA = "0x10BB350", Offset = "0x10BB350", Length = "0x128")]
	[Token(Token = "0x6002505")]
	public static bool op_Inequality(Vector<T> left, Vector<T> right) { }

	[Address(RVA = "0x10BDAA4", Offset = "0x10BDAA4", Length = "0xBB0")]
	[Token(Token = "0x6002508")]
	private static bool ScalarEquals(T left, T right) { }

	[Address(RVA = "0x10BAC04", Offset = "0x10BAC04", Length = "0xE8")]
	[Token(Token = "0x6002502")]
	public virtual string ToString() { }

	[Address(RVA = "0x10BACEC", Offset = "0x10BACEC", Length = "0x5A8")]
	[Token(Token = "0x6002503")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

