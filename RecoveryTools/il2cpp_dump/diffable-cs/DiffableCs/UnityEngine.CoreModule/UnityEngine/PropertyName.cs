namespace UnityEngine;

[Token(Token = "0x2000144")]
[UsedByNativeCode]
public struct PropertyName : IEquatable<PropertyName>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000576")]
	internal int id; //Field offset: 0x0

	[Address(RVA = "0x1A2A684", Offset = "0x1A2A684", Length = "0x1C")]
	[Token(Token = "0x600095C")]
	public PropertyName(string name) { }

	[Address(RVA = "0x1A2A6A0", Offset = "0x1A2A6A0", Length = "0x8")]
	[Token(Token = "0x600095D")]
	public PropertyName(PropertyName other) { }

	[Address(RVA = "0x1A2A6C8", Offset = "0x1A2A6C8", Length = "0x78")]
	[Token(Token = "0x6000961")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A2A740", Offset = "0x1A2A740", Length = "0x10")]
	[Token(Token = "0x6000962")]
	public override bool Equals(PropertyName other) { }

	[Address(RVA = "0x1A2A6C0", Offset = "0x1A2A6C0", Length = "0x8")]
	[Token(Token = "0x6000960")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A2A6A8", Offset = "0x1A2A6A8", Length = "0xC")]
	[Token(Token = "0x600095E")]
	public static bool IsNullOrEmpty(PropertyName prop) { }

	[Address(RVA = "0x1A2A6B4", Offset = "0x1A2A6B4", Length = "0xC")]
	[Token(Token = "0x600095F")]
	public static bool op_Equality(PropertyName lhs, PropertyName rhs) { }

	[Address(RVA = "0x1A2A750", Offset = "0x1A2A750", Length = "0x4")]
	[Token(Token = "0x6000963")]
	public static PropertyName op_Implicit(string name) { }

	[Address(RVA = "0x1A2A754", Offset = "0x1A2A754", Length = "0x78")]
	[Token(Token = "0x6000964")]
	public virtual string ToString() { }

}

