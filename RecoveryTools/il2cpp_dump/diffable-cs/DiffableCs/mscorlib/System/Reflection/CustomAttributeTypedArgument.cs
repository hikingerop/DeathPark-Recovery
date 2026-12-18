namespace System.Reflection;

[Token(Token = "0x20004DB")]
public struct CustomAttributeTypedArgument
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400132D")]
	private readonly Type <ArgumentType>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400132E")]
	private readonly object <Value>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x170004A5")]
	public Type ArgumentType
	{
		[Address(RVA = "0x11EB4AC", Offset = "0x11EB4AC", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60022E7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004A6")]
	public object Value
	{
		[Address(RVA = "0x11EB4B4", Offset = "0x11EB4B4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60022E8")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11EB3A0", Offset = "0x11EB3A0", Length = "0x84")]
	[Token(Token = "0x60022E5")]
	public CustomAttributeTypedArgument(object value) { }

	[Address(RVA = "0x11E4CB4", Offset = "0x11E4CB4", Length = "0x26C")]
	[Token(Token = "0x60022E6")]
	public CustomAttributeTypedArgument(Type argumentType, object value) { }

	[Address(RVA = "0x11EB424", Offset = "0x11EB424", Length = "0x88")]
	[Token(Token = "0x60022EF")]
	private static object CanonicalizeValue(object value) { }

	[Address(RVA = "0x11EB4BC", Offset = "0x11EB4BC", Length = "0x70")]
	[Token(Token = "0x60022E9")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x11EB4AC", Offset = "0x11EB4AC", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60022E7")]
	public Type get_ArgumentType() { }

	[Address(RVA = "0x11EB4B4", Offset = "0x11EB4B4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60022E8")]
	public object get_Value() { }

	[Address(RVA = "0x11EB52C", Offset = "0x11EB52C", Length = "0x64")]
	[Token(Token = "0x60022EA")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x11EB590", Offset = "0x11EB590", Length = "0x78")]
	[Token(Token = "0x60022EB")]
	public static bool op_Equality(CustomAttributeTypedArgument left, CustomAttributeTypedArgument right) { }

	[Address(RVA = "0x11EB608", Offset = "0x11EB608", Length = "0x7C")]
	[Token(Token = "0x60022EC")]
	public static bool op_Inequality(CustomAttributeTypedArgument left, CustomAttributeTypedArgument right) { }

	[Address(RVA = "0x11EB684", Offset = "0x11EB684", Length = "0x8")]
	[Token(Token = "0x60022ED")]
	public virtual string ToString() { }

	[Address(RVA = "0x11EAAF4", Offset = "0x11EAAF4", Length = "0x8AC")]
	[Token(Token = "0x60022EE")]
	internal string ToString(bool typed) { }

}

