namespace System.Reflection;

[Extension]
[Token(Token = "0x20004DD")]
public static class CustomAttributeExtensions
{

	[Address(RVA = "0x11EB694", Offset = "0x11EB694", Length = "0x8")]
	[Extension]
	[Token(Token = "0x60022F1")]
	public static Attribute GetCustomAttribute(Assembly element, Type attributeType) { }

	[Address(RVA = "0x11EB69C", Offset = "0x11EB69C", Length = "0x8")]
	[Extension]
	[Token(Token = "0x60022F2")]
	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType) { }

	[Address(RVA = "0xF0D188", Offset = "0xF0D188", Length = "0xB0")]
	[Extension]
	[Token(Token = "0x60022F3")]
	public static T GetCustomAttribute(Assembly element) { }

	[Address(RVA = "0xF0D238", Offset = "0xF0D238", Length = "0xB0")]
	[Extension]
	[Token(Token = "0x60022F4")]
	public static T GetCustomAttribute(MemberInfo element) { }

	[Address(RVA = "0x11EB6A4", Offset = "0x11EB6A4", Length = "0x8")]
	[Extension]
	[Token(Token = "0x60022F5")]
	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType, bool inherit) { }

	[Address(RVA = "0xF0D2E8", Offset = "0xF0D2E8", Length = "0xC0")]
	[Extension]
	[Token(Token = "0x60022F6")]
	public static T GetCustomAttribute(MemberInfo element, bool inherit) { }

	[Address(RVA = "0x11EB6AC", Offset = "0x11EB6AC", Length = "0x8")]
	[Extension]
	[Token(Token = "0x60022F7")]
	public static IEnumerable<Attribute> GetCustomAttributes(MemberInfo element) { }

	[Address(RVA = "0x11EB6B4", Offset = "0x11EB6B4", Length = "0x8")]
	[Extension]
	[Token(Token = "0x60022F8")]
	public static IEnumerable<Attribute> GetCustomAttributes(MemberInfo element, Type attributeType) { }

	[Address(RVA = "0xF0D3A8", Offset = "0xF0D3A8", Length = "0xB0")]
	[Extension]
	[Token(Token = "0x60022F9")]
	public static IEnumerable<T> GetCustomAttributes(MemberInfo element) { }

	[Address(RVA = "0x11EB6BC", Offset = "0x11EB6BC", Length = "0x8")]
	[Extension]
	[Token(Token = "0x60022FA")]
	public static bool IsDefined(MemberInfo element, Type attributeType) { }

}

