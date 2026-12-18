namespace System.Reflection;

[Token(Token = "0x20004B5")]
public abstract class FieldInfo : MemberInfo
{

	[Token(Token = "0x1700041E")]
	public abstract FieldAttributes Attributes
	{
		[Token(Token = "0x6002161")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000426")]
	public abstract RuntimeFieldHandle FieldHandle
	{
		[Token(Token = "0x6002169")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700041F")]
	public abstract Type FieldType
	{
		[Token(Token = "0x6002162")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000420")]
	public override bool IsInitOnly
	{
		[Address(RVA = "0x11E41D8", Offset = "0x11E41D8", Length = "0x20")]
		[Token(Token = "0x6002163")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000421")]
	public override bool IsLiteral
	{
		[Address(RVA = "0x11E41F8", Offset = "0x11E41F8", Length = "0x20")]
		[Token(Token = "0x6002164")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000422")]
	public override bool IsNotSerialized
	{
		[Address(RVA = "0x11E4218", Offset = "0x11E4218", Length = "0x20")]
		[Token(Token = "0x6002165")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000424")]
	public override bool IsPrivate
	{
		[Address(RVA = "0x11E4258", Offset = "0x11E4258", Length = "0x28")]
		[Token(Token = "0x6002167")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000425")]
	public override bool IsPublic
	{
		[Address(RVA = "0x11E4280", Offset = "0x11E4280", Length = "0x28")]
		[Token(Token = "0x6002168")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000423")]
	public override bool IsStatic
	{
		[Address(RVA = "0x11E4238", Offset = "0x11E4238", Length = "0x20")]
		[Token(Token = "0x6002166")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700041D")]
	public virtual MemberTypes MemberType
	{
		[Address(RVA = "0x11E41D0", Offset = "0x11E41D0", Length = "0x8")]
		[Token(Token = "0x6002160")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11E41C8", Offset = "0x11E41C8", Length = "0x8")]
	[Token(Token = "0x600215F")]
	protected FieldInfo() { }

	[Address(RVA = "0x11E42A8", Offset = "0x11E42A8", Length = "0x8")]
	[Token(Token = "0x600216A")]
	public virtual bool Equals(object obj) { }

	[Token(Token = "0x6002161")]
	public abstract FieldAttributes get_Attributes() { }

	[Token(Token = "0x6002169")]
	public abstract RuntimeFieldHandle get_FieldHandle() { }

	[Token(Token = "0x6002162")]
	public abstract Type get_FieldType() { }

	[Address(RVA = "0x11E41D8", Offset = "0x11E41D8", Length = "0x20")]
	[Token(Token = "0x6002163")]
	public override bool get_IsInitOnly() { }

	[Address(RVA = "0x11E41F8", Offset = "0x11E41F8", Length = "0x20")]
	[Token(Token = "0x6002164")]
	public override bool get_IsLiteral() { }

	[Address(RVA = "0x11E4218", Offset = "0x11E4218", Length = "0x20")]
	[Token(Token = "0x6002165")]
	public override bool get_IsNotSerialized() { }

	[Address(RVA = "0x11E4258", Offset = "0x11E4258", Length = "0x28")]
	[Token(Token = "0x6002167")]
	public override bool get_IsPrivate() { }

	[Address(RVA = "0x11E4280", Offset = "0x11E4280", Length = "0x28")]
	[Token(Token = "0x6002168")]
	public override bool get_IsPublic() { }

	[Address(RVA = "0x11E4238", Offset = "0x11E4238", Length = "0x20")]
	[Token(Token = "0x6002166")]
	public override bool get_IsStatic() { }

	[Address(RVA = "0x11E4548", Offset = "0x11E4548", Length = "0x4")]
	[Token(Token = "0x6002177")]
	private MarshalAsAttribute get_marshal_info() { }

	[Address(RVA = "0x11E41D0", Offset = "0x11E41D0", Length = "0x8")]
	[Token(Token = "0x6002160")]
	public virtual MemberTypes get_MemberType() { }

	[Address(RVA = "0x11E447C", Offset = "0x11E447C", Length = "0x80")]
	[ComVisible(False)]
	[Token(Token = "0x6002175")]
	public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle, RuntimeTypeHandle declaringType) { }

	[Address(RVA = "0x11E4424", Offset = "0x11E4424", Length = "0x58")]
	[Token(Token = "0x6002174")]
	public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle) { }

	[Address(RVA = "0x11E44FC", Offset = "0x11E44FC", Length = "0x4C")]
	[Token(Token = "0x6002176")]
	internal override int GetFieldOffset() { }

	[Address(RVA = "0x11E42B0", Offset = "0x11E42B0", Length = "0x8")]
	[Token(Token = "0x600216B")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x11E454C", Offset = "0x11E454C", Length = "0x210")]
	[Token(Token = "0x6002178")]
	internal Object[] GetPseudoCustomAttributes() { }

	[Address(RVA = "0x11E475C", Offset = "0x11E475C", Length = "0x558")]
	[Token(Token = "0x6002179")]
	internal CustomAttributeData[] GetPseudoCustomAttributesData() { }

	[Address(RVA = "0x11E43D4", Offset = "0x11E43D4", Length = "0x4C")]
	[Token(Token = "0x6002172")]
	public override object GetRawConstantValue() { }

	[Token(Token = "0x600216E")]
	public abstract object GetValue(object obj) { }

	[Address(RVA = "0x11E4420", Offset = "0x11E4420", Length = "0x4")]
	[Token(Token = "0x6002173")]
	private static FieldInfo internal_from_handle_type(IntPtr field_handle, IntPtr type_handle) { }

	[Address(RVA = "0x11E42B8", Offset = "0x11E42B8", Length = "0x2C")]
	[Token(Token = "0x600216C")]
	public static bool op_Equality(FieldInfo left, FieldInfo right) { }

	[Address(RVA = "0x11E42E4", Offset = "0x11E42E4", Length = "0x3C")]
	[Token(Token = "0x600216D")]
	public static bool op_Inequality(FieldInfo left, FieldInfo right) { }

	[Token(Token = "0x6002170")]
	public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

	[Address(RVA = "0x11E4320", Offset = "0x11E4320", Length = "0x68")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x600216F")]
	public override void SetValue(object obj, object value) { }

	[Address(RVA = "0x11E4388", Offset = "0x11E4388", Length = "0x4C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002171")]
	public override void SetValueDirect(TypedReference obj, object value) { }

}

