namespace System.Reflection;

[Token(Token = "0x20004C1")]
public abstract class MethodInfo : MethodBase
{

	[Token(Token = "0x1700043E")]
	internal override int GenericParameterCount
	{
		[Address(RVA = "0x11E6020", Offset = "0x11E6020", Length = "0x28")]
		[Token(Token = "0x60021C1")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x1700043B")]
	public virtual MemberTypes MemberType
	{
		[Address(RVA = "0x11E5E3C", Offset = "0x11E5E3C", Length = "0x8")]
		[Token(Token = "0x60021B4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700043C")]
	public override ParameterInfo ReturnParameter
	{
		[Address(RVA = "0x11E5E44", Offset = "0x11E5E44", Length = "0x28")]
		[Token(Token = "0x60021B5")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700043D")]
	public override Type ReturnType
	{
		[Address(RVA = "0x11E5E6C", Offset = "0x11E5E6C", Length = "0x28")]
		[Token(Token = "0x60021B6")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x11E5E34", Offset = "0x11E5E34", Length = "0x8")]
	[Token(Token = "0x60021B3")]
	protected MethodInfo() { }

	[Address(RVA = "0x11E5F78", Offset = "0x11E5F78", Length = "0x4C")]
	[Token(Token = "0x60021BB")]
	public override Delegate CreateDelegate(Type delegateType) { }

	[Address(RVA = "0x11E5FC4", Offset = "0x11E5FC4", Length = "0x4C")]
	[Token(Token = "0x60021BC")]
	public override Delegate CreateDelegate(Type delegateType, object target) { }

	[Address(RVA = "0x11E6010", Offset = "0x11E6010", Length = "0x8")]
	[Token(Token = "0x60021BD")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x11E6020", Offset = "0x11E6020", Length = "0x28")]
	[Token(Token = "0x60021C1")]
	internal override int get_GenericParameterCount() { }

	[Address(RVA = "0x11E5E3C", Offset = "0x11E5E3C", Length = "0x8")]
	[Token(Token = "0x60021B4")]
	public virtual MemberTypes get_MemberType() { }

	[Address(RVA = "0x11E5E44", Offset = "0x11E5E44", Length = "0x28")]
	[Token(Token = "0x60021B5")]
	public override ParameterInfo get_ReturnParameter() { }

	[Address(RVA = "0x11E5E6C", Offset = "0x11E5E6C", Length = "0x28")]
	[Token(Token = "0x60021B6")]
	public override Type get_ReturnType() { }

	[Token(Token = "0x60021BA")]
	public abstract MethodInfo GetBaseDefinition() { }

	[Address(RVA = "0x11E5E94", Offset = "0x11E5E94", Length = "0x4C")]
	[Token(Token = "0x60021B7")]
	public virtual Type[] GetGenericArguments() { }

	[Address(RVA = "0x11E5EE0", Offset = "0x11E5EE0", Length = "0x4C")]
	[Token(Token = "0x60021B8")]
	public override MethodInfo GetGenericMethodDefinition() { }

	[Address(RVA = "0x11E6018", Offset = "0x11E6018", Length = "0x8")]
	[Token(Token = "0x60021BE")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x11E5F2C", Offset = "0x11E5F2C", Length = "0x4C")]
	[Token(Token = "0x60021B9")]
	public override MethodInfo MakeGenericMethod(Type[] typeArguments) { }

	[Address(RVA = "0x11D9D1C", Offset = "0x11D9D1C", Length = "0x2C")]
	[Token(Token = "0x60021BF")]
	public static bool op_Equality(MethodInfo left, MethodInfo right) { }

	[Address(RVA = "0x11E57D4", Offset = "0x11E57D4", Length = "0x3C")]
	[Token(Token = "0x60021C0")]
	public static bool op_Inequality(MethodInfo left, MethodInfo right) { }

}

