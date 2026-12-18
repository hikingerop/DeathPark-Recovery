namespace System;

[Token(Token = "0x20001AC")]
internal class TypeSpec
{
	[Flags]
	[Token(Token = "0x20001AD")]
	public enum DisplayNameFormat
	{
		Default = 0,
		WANT_ASSEMBLY = 1,
		NO_MODIFIERS = 2,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000867")]
	private TypeIdentifier name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000868")]
	private string assembly_name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000869")]
	private List<TypeIdentifier> nested; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400086A")]
	private List<TypeSpec> generic_params; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400086B")]
	private List<ModifierSpec> modifier_spec; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400086C")]
	private bool is_byref; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400086D")]
	private string display_fullname; //Field offset: 0x40

	[Token(Token = "0x1700016D")]
	internal string DisplayFullName
	{
		[Address(RVA = "0x12ED890", Offset = "0x12ED890", Length = "0x28")]
		[Token(Token = "0x6000FF7")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x1700016C")]
	internal bool HasModifiers
	{
		[Address(RVA = "0x12ED3A0", Offset = "0x12ED3A0", Length = "0x10")]
		[Token(Token = "0x6000FF4")]
		internal get { } //Length: 16
	}

	[Address(RVA = "0x12EE8A4", Offset = "0x12EE8A4", Length = "0x4")]
	[Token(Token = "0x6001001")]
	public TypeSpec() { }

	[Address(RVA = "0x12EE6F0", Offset = "0x12EE6F0", Length = "0xA0")]
	[Token(Token = "0x6000FFC")]
	private void AddModifier(ModifierSpec md) { }

	[Address(RVA = "0x12EE618", Offset = "0x12EE618", Length = "0xD4")]
	[Token(Token = "0x6000FFB")]
	private void AddName(string type_name) { }

	[Address(RVA = "0x12EE820", Offset = "0x12EE820", Length = "0x84")]
	[Token(Token = "0x6000FFE")]
	private static void BoundCheck(int idx, string s) { }

	[Address(RVA = "0x12ED890", Offset = "0x12ED890", Length = "0x28")]
	[Token(Token = "0x6000FF7")]
	internal string get_DisplayFullName() { }

	[Address(RVA = "0x12ED3A0", Offset = "0x12ED3A0", Length = "0x10")]
	[Token(Token = "0x6000FF4")]
	internal bool get_HasModifiers() { }

	[Address(RVA = "0x12ED3B0", Offset = "0x12ED3B0", Length = "0x4E0")]
	[Token(Token = "0x6000FF5")]
	private string GetDisplayFullName(DisplayNameFormat flags) { }

	[Address(RVA = "0x12ED8B8", Offset = "0x12ED8B8", Length = "0x258")]
	[Token(Token = "0x6000FF6")]
	private StringBuilder GetModifierString(StringBuilder sb) { }

	[Address(RVA = "0x12DCC58", Offset = "0x12DCC58", Length = "0xD0")]
	[Token(Token = "0x6000FF8")]
	internal static TypeSpec Parse(string typeName) { }

	[Address(RVA = "0x12EDB10", Offset = "0x12EDB10", Length = "0xB08")]
	[Token(Token = "0x6001000")]
	private static TypeSpec Parse(string name, ref int p, bool is_recurse, bool allow_aqn) { }

	[Address(RVA = "0x12EE6EC", Offset = "0x12EE6EC", Length = "0x4")]
	[Token(Token = "0x6000FFF")]
	private static TypeIdentifier ParsedTypeIdentifier(string displayName) { }

	[Address(RVA = "0x12DCD28", Offset = "0x12DCD28", Length = "0xA4C")]
	[Token(Token = "0x6000FFA")]
	internal Type Resolve(Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, String, Boolean, Type> typeResolver, bool throwOnError, bool ignoreCase, ref StackCrawlMark stackMark) { }

	[Address(RVA = "0x12EE790", Offset = "0x12EE790", Length = "0x90")]
	[Token(Token = "0x6000FFD")]
	private static void SkipSpace(string name, ref int pos) { }

	[Address(RVA = "0x12ED028", Offset = "0x12ED028", Length = "0xF4")]
	[Token(Token = "0x6000FF9")]
	internal static string UnescapeInternalName(string displayName) { }

}

