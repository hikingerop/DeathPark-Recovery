namespace System;

[AttributeUsage(AttributeTargets::All (32767), Inherited = True, AllowMultiple = False)]
[Token(Token = "0x2000153")]
public abstract class Attribute
{

	[Token(Token = "0x1700011D")]
	public override object TypeId
	{
		[Address(RVA = "0x12C3F34", Offset = "0x12C3F34", Length = "0x8")]
		[Token(Token = "0x6000D20")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12BF880", Offset = "0x12BF880", Length = "0x8")]
	[Token(Token = "0x6000D1C")]
	protected Attribute() { }

	[Address(RVA = "0x12C3C54", Offset = "0x12C3C54", Length = "0x1B4")]
	[Token(Token = "0x6000D1E")]
	private static bool AreFieldValuesEqual(object thisValue, object thatValue) { }

	[Address(RVA = "0x12C3A10", Offset = "0x12C3A10", Length = "0x238")]
	[Token(Token = "0x6000D1D")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12C3F34", Offset = "0x12C3F34", Length = "0x8")]
	[Token(Token = "0x6000D20")]
	public override object get_TypeId() { }

	[Address(RVA = "0x12C3988", Offset = "0x12C3988", Length = "0x88")]
	[Token(Token = "0x6000D1B")]
	public static Attribute GetCustomAttribute(Assembly element, Type attributeType, bool inherit) { }

	[Address(RVA = "0x12C3980", Offset = "0x12C3980", Length = "0x8")]
	[Token(Token = "0x6000D1A")]
	public static Attribute GetCustomAttribute(Assembly element, Type attributeType) { }

	[Address(RVA = "0x12C2DA8", Offset = "0x12C2DA8", Length = "0x8")]
	[Token(Token = "0x6000D10")]
	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType) { }

	[Address(RVA = "0x12C2DB0", Offset = "0x12C2DB0", Length = "0x88")]
	[Token(Token = "0x6000D11")]
	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType, bool inherit) { }

	[Address(RVA = "0x12C3634", Offset = "0x12C3634", Length = "0x220")]
	[Token(Token = "0x6000D17")]
	public static Attribute[] GetCustomAttributes(Assembly element, Type attributeType, bool inherit) { }

	[Address(RVA = "0x12C362C", Offset = "0x12C362C", Length = "0x8")]
	[Token(Token = "0x6000D16")]
	public static Attribute[] GetCustomAttributes(Assembly element, Type attributeType) { }

	[Address(RVA = "0x12C33E8", Offset = "0x12C33E8", Length = "0x244")]
	[Token(Token = "0x6000D15")]
	public static Attribute[] GetCustomAttributes(Module element, Type attributeType, bool inherit) { }

	[Address(RVA = "0x12C3298", Offset = "0x12C3298", Length = "0x150")]
	[Token(Token = "0x6000D14")]
	public static Attribute[] GetCustomAttributes(Module element, bool inherit) { }

	[Address(RVA = "0x12C2E38", Offset = "0x12C2E38", Length = "0x2A8")]
	[Token(Token = "0x6000D12")]
	public static Attribute[] GetCustomAttributes(ParameterInfo element, Type attributeType, bool inherit) { }

	[Address(RVA = "0x12C30E0", Offset = "0x12C30E0", Length = "0x1B8")]
	[Token(Token = "0x6000D13")]
	public static Attribute[] GetCustomAttributes(ParameterInfo element, bool inherit) { }

	[Address(RVA = "0x12C28C8", Offset = "0x12C28C8", Length = "0x210")]
	[Token(Token = "0x6000D0D")]
	public static Attribute[] GetCustomAttributes(MemberInfo element, bool inherit) { }

	[Address(RVA = "0x12C28C0", Offset = "0x12C28C0", Length = "0x8")]
	[Token(Token = "0x6000D0C")]
	public static Attribute[] GetCustomAttributes(MemberInfo element) { }

	[Address(RVA = "0x12C25D8", Offset = "0x12C25D8", Length = "0x2E8")]
	[Token(Token = "0x6000D0B")]
	public static Attribute[] GetCustomAttributes(MemberInfo element, Type type, bool inherit) { }

	[Address(RVA = "0x12C25D0", Offset = "0x12C25D0", Length = "0x8")]
	[Token(Token = "0x6000D0A")]
	public static Attribute[] GetCustomAttributes(MemberInfo element, Type type) { }

	[Address(RVA = "0x12C3854", Offset = "0x12C3854", Length = "0x8")]
	[Token(Token = "0x6000D18")]
	public static Attribute[] GetCustomAttributes(Assembly element) { }

	[Address(RVA = "0x12C385C", Offset = "0x12C385C", Length = "0x124")]
	[Token(Token = "0x6000D19")]
	public static Attribute[] GetCustomAttributes(Assembly element, bool inherit) { }

	[Address(RVA = "0x12C3E08", Offset = "0x12C3E08", Length = "0x12C")]
	[Token(Token = "0x6000D1F")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12C1F18", Offset = "0x12C1F18", Length = "0xAC")]
	[Token(Token = "0x6000D05")]
	private static Attribute[] InternalGetCustomAttributes(PropertyInfo element, Type type, bool inherit) { }

	[Address(RVA = "0x12C1FC4", Offset = "0x12C1FC4", Length = "0xAC")]
	[Token(Token = "0x6000D06")]
	private static Attribute[] InternalGetCustomAttributes(EventInfo element, Type type, bool inherit) { }

	[Address(RVA = "0x12C2560", Offset = "0x12C2560", Length = "0x70")]
	[Token(Token = "0x6000D09")]
	private static bool InternalIsDefined(EventInfo element, Type attributeType, bool inherit) { }

	[Address(RVA = "0x12C24F0", Offset = "0x12C24F0", Length = "0x70")]
	[Token(Token = "0x6000D08")]
	private static bool InternalIsDefined(PropertyInfo element, Type attributeType, bool inherit) { }

	[Address(RVA = "0x12C2070", Offset = "0x12C2070", Length = "0x480")]
	[Token(Token = "0x6000D07")]
	private static Attribute[] InternalParamGetCustomAttributes(ParameterInfo parameter, Type attributeType, bool inherit) { }

	[Address(RVA = "0x12C3F48", Offset = "0x12C3F48", Length = "0x8")]
	[Token(Token = "0x6000D22")]
	public override bool IsDefaultAttribute() { }

	[Address(RVA = "0x12C2AE0", Offset = "0x12C2AE0", Length = "0x2C8")]
	[Token(Token = "0x6000D0F")]
	public static bool IsDefined(MemberInfo element, Type attributeType, bool inherit) { }

	[Address(RVA = "0x12C2AD8", Offset = "0x12C2AD8", Length = "0x8")]
	[Token(Token = "0x6000D0E")]
	public static bool IsDefined(MemberInfo element, Type attributeType) { }

	[Address(RVA = "0x12C3F3C", Offset = "0x12C3F3C", Length = "0xC")]
	[Token(Token = "0x6000D21")]
	public override bool Match(object obj) { }

}

