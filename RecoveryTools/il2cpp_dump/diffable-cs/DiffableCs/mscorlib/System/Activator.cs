namespace System;

[ClassInterface(ClassInterfaceType::None (0))]
[ComDefaultInterface(typeof(_Activator))]
[ComVisible(True)]
[Token(Token = "0x2000152")]
public sealed class Activator
{

	[Address(RVA = "0x12C113C", Offset = "0x12C113C", Length = "0x8")]
	[Token(Token = "0x6000CFD")]
	public static object CreateInstance(Type type, BindingFlags bindingAttr, Binder binder, Object[] args, CultureInfo culture) { }

	[Address(RVA = "0x12C1144", Offset = "0x12C1144", Length = "0x1F8")]
	[Token(Token = "0x6000CFE")]
	public static object CreateInstance(Type type, BindingFlags bindingAttr, Binder binder, Object[] args, CultureInfo culture, Object[] activationAttributes) { }

	[Address(RVA = "0x12C1C44", Offset = "0x12C1C44", Length = "0x18")]
	[Token(Token = "0x6000CFF")]
	public static object CreateInstance(Type type, Object[] args) { }

	[Address(RVA = "0x12C1C5C", Offset = "0x12C1C5C", Length = "0x18")]
	[Token(Token = "0x6000D00")]
	public static object CreateInstance(Type type, Object[] args, Object[] activationAttributes) { }

	[Address(RVA = "0x12C1C74", Offset = "0x12C1C74", Length = "0xC")]
	[Token(Token = "0x6000D01")]
	public static object CreateInstance(Type type) { }

	[Address(RVA = "0x12C1C80", Offset = "0x12C1C80", Length = "0x8")]
	[Token(Token = "0x6000D02")]
	public static object CreateInstance(Type type, bool nonPublic) { }

	[Address(RVA = "0x12C1C88", Offset = "0x12C1C88", Length = "0x178")]
	[Token(Token = "0x6000D03")]
	internal static object CreateInstance(Type type, bool nonPublic, bool wrapExceptions) { }

	[Address(RVA = "0xEF0A24", Offset = "0xEF0A24", Length = "0x1E0")]
	[Token(Token = "0x6000D04")]
	public static T CreateInstance() { }

}

