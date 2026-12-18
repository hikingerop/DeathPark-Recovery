namespace System.Reflection;

[Token(Token = "0x20004DA")]
public struct CustomAttributeNamedArgument
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001328")]
	private readonly CustomAttributeTypedArgument <TypedValue>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001329")]
	private readonly bool <IsField>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400132A")]
	private readonly string <MemberName>k__BackingField; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400132B")]
	private readonly Type _attributeType; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400132C")]
	private MemberInfo _lazyMemberInfo; //Field offset: 0x28

	[Token(Token = "0x170004A2")]
	public bool IsField
	{
		[Address(RVA = "0x11EA510", Offset = "0x11EA510", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60022DD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004A4")]
	public MemberInfo MemberInfo
	{
		[Address(RVA = "0x11EA520", Offset = "0x11EA520", Length = "0xE0")]
		[Token(Token = "0x60022DF")]
		 get { } //Length: 224
	}

	[Token(Token = "0x170004A3")]
	public string MemberName
	{
		[Address(RVA = "0x11EA518", Offset = "0x11EA518", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60022DE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004A1")]
	public CustomAttributeTypedArgument TypedValue
	{
		[Address(RVA = "0x11EA504", Offset = "0x11EA504", Length = "0xC")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60022DC")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x11EA16C", Offset = "0x11EA16C", Length = "0x24")]
	[Token(Token = "0x60022D9")]
	internal CustomAttributeNamedArgument(Type attributeType, string memberName, bool isField, CustomAttributeTypedArgument typedValue) { }

	[Address(RVA = "0x11EA190", Offset = "0x11EA190", Length = "0x254")]
	[Token(Token = "0x60022DA")]
	public CustomAttributeNamedArgument(MemberInfo memberInfo, object value) { }

	[Address(RVA = "0x11EA3E4", Offset = "0x11EA3E4", Length = "0x120")]
	[Token(Token = "0x60022DB")]
	public CustomAttributeNamedArgument(MemberInfo memberInfo, CustomAttributeTypedArgument typedArgument) { }

	[Address(RVA = "0x11EA600", Offset = "0x11EA600", Length = "0x78")]
	[Token(Token = "0x60022E0")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x11EA510", Offset = "0x11EA510", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60022DD")]
	public bool get_IsField() { }

	[Address(RVA = "0x11EA520", Offset = "0x11EA520", Length = "0xE0")]
	[Token(Token = "0x60022DF")]
	public MemberInfo get_MemberInfo() { }

	[Address(RVA = "0x11EA518", Offset = "0x11EA518", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60022DE")]
	public string get_MemberName() { }

	[Address(RVA = "0x11EA504", Offset = "0x11EA504", Length = "0xC")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60022DC")]
	public CustomAttributeTypedArgument get_TypedValue() { }

	[Address(RVA = "0x11EA678", Offset = "0x11EA678", Length = "0x6C")]
	[Token(Token = "0x60022E1")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x11EA6E4", Offset = "0x11EA6E4", Length = "0x80")]
	[Token(Token = "0x60022E2")]
	public static bool op_Equality(CustomAttributeNamedArgument left, CustomAttributeNamedArgument right) { }

	[Address(RVA = "0x11EA764", Offset = "0x11EA764", Length = "0x84")]
	[Token(Token = "0x60022E3")]
	public static bool op_Inequality(CustomAttributeNamedArgument left, CustomAttributeNamedArgument right) { }

	[Address(RVA = "0x11EA7E8", Offset = "0x11EA7E8", Length = "0x30C")]
	[Token(Token = "0x60022E4")]
	public virtual string ToString() { }

}

