namespace UnityEngine;

[NativeType("Runtime/Graphics/RefreshRate.h")]
[Token(Token = "0x20000BA")]
public struct RefreshRate : IEquatable<RefreshRate>, IComparable<RefreshRate>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000222")]
	public uint numerator; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000223")]
	public uint denominator; //Field offset: 0x4

	[Token(Token = "0x170000A9")]
	public double value
	{
		[Address(RVA = "0x1A015C4", Offset = "0x1A015C4", Length = "0x14")]
		[Token(Token = "0x600036C")]
		 get { } //Length: 20
	}

	[Address(RVA = "0x1A01614", Offset = "0x1A01614", Length = "0x50")]
	[Token(Token = "0x600036E")]
	public override int CompareTo(RefreshRate other) { }

	[Address(RVA = "0x1A015D8", Offset = "0x1A015D8", Length = "0x3C")]
	[Token(Token = "0x600036D")]
	public override bool Equals(RefreshRate other) { }

	[Address(RVA = "0x1A015C4", Offset = "0x1A015C4", Length = "0x14")]
	[Token(Token = "0x600036C")]
	public double get_value() { }

	[Address(RVA = "0x1A01664", Offset = "0x1A01664", Length = "0x9C")]
	[Token(Token = "0x600036F")]
	public virtual string ToString() { }

}

