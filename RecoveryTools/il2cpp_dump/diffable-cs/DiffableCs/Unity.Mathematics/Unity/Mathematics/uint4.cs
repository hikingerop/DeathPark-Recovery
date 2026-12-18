namespace Unity.Mathematics;

[DebuggerTypeProxy(typeof(DebuggerProxy))]
[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[Token(Token = "0x200000A")]
public struct uint4 : IEquatable<uint4>, IFormattable
{
	[Token(Token = "0x200000B")]
	public sealed class DebuggerProxy
	{

	}

	[Token(Token = "0x4000011")]
	public static readonly uint4 zero; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400000D")]
	public uint x; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400000E")]
	public uint y; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400000F")]
	public uint z; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000010")]
	public uint w; //Field offset: 0xC

	[Token(Token = "0x17000001")]
	public int Item
	{
		[Address(RVA = "0x17AB91C", Offset = "0x17AB91C", Length = "0x8")]
		[Token(Token = "0x600002F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17AB8C8", Offset = "0x17AB8C8", Length = "0xC")]
	[Token(Token = "0x600002B")]
	public uint4(uint x, uint y, uint z, uint w) { }

	[Address(RVA = "0x17AB8D4", Offset = "0x17AB8D4", Length = "0xC")]
	[Token(Token = "0x600002C")]
	public uint4(uint v) { }

	[Address(RVA = "0x17AB924", Offset = "0x17AB924", Length = "0x44")]
	[Token(Token = "0x6000030")]
	public override bool Equals(uint4 rhs) { }

	[Address(RVA = "0x17AB968", Offset = "0x17AB968", Length = "0xA8")]
	[Token(Token = "0x6000031")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x17ABA10", Offset = "0x17ABA10", Length = "0x5C")]
	[Token(Token = "0x6000032")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17AB8E0", Offset = "0x17AB8E0", Length = "0x10")]
	[Token(Token = "0x600002D")]
	public static uint4 op_Implicit(uint v) { }

	[Address(RVA = "0x17AB8F0", Offset = "0x17AB8F0", Length = "0x2C")]
	[Token(Token = "0x600002E")]
	public static uint4 op_Multiply(uint4 lhs, uint4 rhs) { }

	[Address(RVA = "0x17AB91C", Offset = "0x17AB91C", Length = "0x8")]
	[Token(Token = "0x600002F")]
	public void set_Item(int index, uint value) { }

	[Address(RVA = "0x17ABA6C", Offset = "0x17ABA6C", Length = "0x1A0")]
	[Token(Token = "0x6000033")]
	public virtual string ToString() { }

	[Address(RVA = "0x17ABC0C", Offset = "0x17ABC0C", Length = "0xA7C")]
	[Token(Token = "0x6000034")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

