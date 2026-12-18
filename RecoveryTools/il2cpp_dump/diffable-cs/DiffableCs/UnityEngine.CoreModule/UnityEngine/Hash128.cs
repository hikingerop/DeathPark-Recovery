namespace UnityEngine;

[NativeHeader("Runtime/Utilities/Hash128.h")]
[NativeHeader("Runtime/Export/Hashing/Hash128.bindings.h")]
[Token(Token = "0x2000111")]
[UsedByNativeCode]
public struct Hash128 : IComparable, IComparable<Hash128>, IEquatable<Hash128>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400038A")]
	internal ulong u64_0; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400038B")]
	internal ulong u64_1; //Field offset: 0x8

	[Address(RVA = "0x1A1B8DC", Offset = "0x1A1B8DC", Length = "0x8")]
	[Token(Token = "0x6000731")]
	public Hash128(ulong u64_0, ulong u64_1) { }

	[Address(RVA = "0x1A1BCDC", Offset = "0x1A1BCDC", Length = "0x4")]
	[Token(Token = "0x6000739")]
	public void Append(int val) { }

	[Address(RVA = "0xF277B8", Offset = "0xF277B8", Length = "0x78")]
	[Token(Token = "0x6000738")]
	public void Append(ref T val) { }

	[Address(RVA = "0x1A1B8E4", Offset = "0x1A1B8E4", Length = "0x4C")]
	[Token(Token = "0x6000732")]
	public override int CompareTo(Hash128 rhs) { }

	[Address(RVA = "0x1A1BE20", Offset = "0x1A1BE20", Length = "0xB4")]
	[Token(Token = "0x600073D")]
	public override int CompareTo(object obj) { }

	[Address(RVA = "0x1A1BCB4", Offset = "0x1A1BCB4", Length = "0x28")]
	[Token(Token = "0x6000737")]
	public static Hash128 Compute(int val) { }

	[Address(RVA = "0x1A1BC48", Offset = "0x1A1BC48", Length = "0x6C")]
	[FreeFunction("ComputeHash128FromScriptPointer", IsThreadSafe = True)]
	[Token(Token = "0x6000736")]
	private static void ComputeFromPtr(IntPtr data, int start, int count, int elemSize, ref Hash128 hash) { }

	[Address(RVA = "0x1A1BD4C", Offset = "0x1A1BD4C", Length = "0x7C")]
	[Token(Token = "0x600073A")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A1BDD8", Offset = "0x1A1BDD8", Length = "0x14")]
	[Token(Token = "0x600073B")]
	public override bool Equals(Hash128 obj) { }

	[Address(RVA = "0x1A1BDEC", Offset = "0x1A1BDEC", Length = "0x34")]
	[Token(Token = "0x600073C")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A1B97C", Offset = "0x1A1B97C", Length = "0xD0")]
	[FreeFunction("Hash128ToString", IsThreadSafe = True)]
	[Token(Token = "0x6000735")]
	private static string Hash128ToStringImpl(Hash128 hash) { }

	[Address(RVA = "0x1A1BC04", Offset = "0x1A1BC04", Length = "0x44")]
	[Token(Token = "0x6000746")]
	private static void Hash128ToStringImpl_Injected(in Hash128 hash, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A1BDC8", Offset = "0x1A1BDC8", Length = "0x10")]
	[Token(Token = "0x600073E")]
	public static bool op_Equality(Hash128 hash1, Hash128 hash2) { }

	[Address(RVA = "0x1A1B948", Offset = "0x1A1B948", Length = "0x28")]
	[Token(Token = "0x6000741")]
	public static bool op_GreaterThan(Hash128 x, Hash128 y) { }

	[Address(RVA = "0x1A1BED4", Offset = "0x1A1BED4", Length = "0x10")]
	[Token(Token = "0x600073F")]
	public static bool op_Inequality(Hash128 hash1, Hash128 hash2) { }

	[Address(RVA = "0x1A1B930", Offset = "0x1A1B930", Length = "0x18")]
	[Token(Token = "0x6000740")]
	public static bool op_LessThan(Hash128 x, Hash128 y) { }

	[Address(RVA = "0x1A1BA4C", Offset = "0x1A1BA4C", Length = "0x174")]
	[FreeFunction("StringToHash128", IsThreadSafe = True)]
	[Token(Token = "0x6000734")]
	public static Hash128 Parse(string hashString) { }

	[Address(RVA = "0x1A1BBC0", Offset = "0x1A1BBC0", Length = "0x44")]
	[Token(Token = "0x6000745")]
	private static void Parse_Injected(ref ManagedSpanWrapper hashString, out Hash128 ret) { }

	[Address(RVA = "0x1A1C078", Offset = "0x1A1C078", Length = "0x14")]
	[Token(Token = "0x6000744")]
	private static void Rot64(ref ulong x, int k) { }

	[Address(RVA = "0x1A1BEE4", Offset = "0x1A1BEE4", Length = "0x194")]
	[Token(Token = "0x6000743")]
	private static void ShortEnd(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3) { }

	[Address(RVA = "0x1A1BCE0", Offset = "0x1A1BCE0", Length = "0x6C")]
	[Token(Token = "0x6000742")]
	private void ShortHash4(uint data) { }

	[Address(RVA = "0x1A1B970", Offset = "0x1A1B970", Length = "0xC")]
	[Token(Token = "0x6000733")]
	public virtual string ToString() { }

}

