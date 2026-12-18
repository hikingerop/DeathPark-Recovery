namespace Unity.Mathematics;

[DebuggerTypeProxy(typeof(DebuggerProxy))]
[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[Token(Token = "0x2000008")]
public struct uint3 : IEquatable<uint3>, IFormattable
{
	[Token(Token = "0x2000009")]
	public sealed class DebuggerProxy
	{

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400000A")]
	public uint x; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400000B")]
	public uint y; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400000C")]
	public uint z; //Field offset: 0x8

	[Address(RVA = "0x17AB604", Offset = "0x17AB604", Length = "0xC")]
	[Token(Token = "0x6000023")]
	public uint3(uint x, uint y, uint z) { }

	[Address(RVA = "0x17AB648", Offset = "0x17AB648", Length = "0x34")]
	[Token(Token = "0x6000026")]
	public override bool Equals(uint3 rhs) { }

	[Address(RVA = "0x17AB67C", Offset = "0x17AB67C", Length = "0x98")]
	[Token(Token = "0x6000027")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x17AB714", Offset = "0x17AB714", Length = "0x48")]
	[Token(Token = "0x6000028")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17AB62C", Offset = "0x17AB62C", Length = "0x1C")]
	[Token(Token = "0x6000025")]
	public static uint3 op_Addition(uint3 lhs, uint3 rhs) { }

	[Address(RVA = "0x17AB610", Offset = "0x17AB610", Length = "0x1C")]
	[Token(Token = "0x6000024")]
	public static uint3 op_Multiply(uint3 lhs, uint3 rhs) { }

	[Address(RVA = "0x17AB75C", Offset = "0x17AB75C", Length = "0xB8")]
	[Token(Token = "0x6000029")]
	public virtual string ToString() { }

	[Address(RVA = "0x17AB814", Offset = "0x17AB814", Length = "0xB4")]
	[Token(Token = "0x600002A")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

