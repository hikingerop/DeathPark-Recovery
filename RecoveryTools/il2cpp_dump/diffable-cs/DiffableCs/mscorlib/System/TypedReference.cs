namespace System;

[CLSCompliant(False)]
[ComVisible(True)]
[IsByRefLike]
[NonVersionable]
[Token(Token = "0x200016C")]
public struct TypedReference
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005B0")]
	private RuntimeTypeHandle type; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40005B1")]
	private IntPtr Value; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005B2")]
	private IntPtr Type; //Field offset: 0x10

	[Token(Token = "0x1700013F")]
	internal bool IsNull
	{
		[Address(RVA = "0x12D9030", Offset = "0x12D9030", Length = "0x20")]
		[Token(Token = "0x6000E60")]
		internal get { } //Length: 32
	}

	[Address(RVA = "0x12D8FE0", Offset = "0x12D8FE0", Length = "0x50")]
	[Token(Token = "0x6000E5F")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x12D9030", Offset = "0x12D9030", Length = "0x20")]
	[Token(Token = "0x6000E60")]
	internal bool get_IsNull() { }

	[Address(RVA = "0x12D8F84", Offset = "0x12D8F84", Length = "0x5C")]
	[Token(Token = "0x6000E5E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12D8F80", Offset = "0x12D8F80", Length = "0x4")]
	[Token(Token = "0x6000E5D")]
	private static void InternalMakeTypedReference(Void* result, object target, IntPtr[] flds, RuntimeType lastFieldType) { }

	[Address(RVA = "0x12D8B54", Offset = "0x12D8B54", Length = "0x428")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000E5C")]
	public static TypedReference MakeTypedReference(object target, FieldInfo[] flds) { }

	[Address(RVA = "0x12D9050", Offset = "0x12D9050", Length = "0x4C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000E61")]
	public static void SetTypedReference(TypedReference target, object value) { }

}

