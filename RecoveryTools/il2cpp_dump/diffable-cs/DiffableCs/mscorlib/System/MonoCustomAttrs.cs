namespace System;

[Token(Token = "0x200018F")]
internal static class MonoCustomAttrs
{
	[Token(Token = "0x2000190")]
	private class AttributeInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000668")]
		private AttributeUsageAttribute _usage; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000669")]
		private int _inheritanceLevel; //Field offset: 0x18

		[Token(Token = "0x1700015D")]
		public int InheritanceLevel
		{
			[Address(RVA = "0x12E5060", Offset = "0x12E5060", Length = "0x8")]
			[Token(Token = "0x6000F46")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700015C")]
		public AttributeUsageAttribute Usage
		{
			[Address(RVA = "0x12E5058", Offset = "0x12E5058", Length = "0x8")]
			[Token(Token = "0x6000F45")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x12E2A98", Offset = "0x12E2A98", Length = "0xC")]
		[Token(Token = "0x6000F44")]
		public AttributeInfo(AttributeUsageAttribute usage, int inheritanceLevel) { }

		[Address(RVA = "0x12E5060", Offset = "0x12E5060", Length = "0x8")]
		[Token(Token = "0x6000F46")]
		public int get_InheritanceLevel() { }

		[Address(RVA = "0x12E5058", Offset = "0x12E5058", Length = "0x8")]
		[Token(Token = "0x6000F45")]
		public AttributeUsageAttribute get_Usage() { }

	}

	[ThreadStatic]
	[Token(Token = "0x4000666")]
	private static Dictionary<Type, AttributeUsageAttribute> usage_cache; //Field offset: 0x80000000
	[Token(Token = "0x4000665")]
	private static Assembly corlib; //Field offset: 0x0
	[Token(Token = "0x4000667")]
	private static readonly AttributeUsageAttribute DefaultAttributeUsage; //Field offset: 0x8

	[Address(RVA = "0x12E4FE4", Offset = "0x12E4FE4", Length = "0x74")]
	[Token(Token = "0x6000F43")]
	private static MonoCustomAttrs() { }

	[Address(RVA = "0x12E25BC", Offset = "0x12E25BC", Length = "0x36C")]
	[Token(Token = "0x6000F40")]
	private static ICustomAttributeProvider GetBase(ICustomAttributeProvider obj) { }

	[Address(RVA = "0x12E4B94", Offset = "0x12E4B94", Length = "0x210")]
	[Token(Token = "0x6000F3F")]
	private static EventInfo GetBaseEventDefinition(RuntimeEventInfo evt) { }

	[Address(RVA = "0x12E48AC", Offset = "0x12E48AC", Length = "0x2E8")]
	[Token(Token = "0x6000F3E")]
	private static PropertyInfo GetBasePropertyDefinition(RuntimePropertyInfo property) { }

	[Address(RVA = "0x12E1C84", Offset = "0x12E1C84", Length = "0x938")]
	[Token(Token = "0x6000F34")]
	internal static Object[] GetCustomAttributes(ICustomAttributeProvider obj, Type attributeType, bool inherit) { }

	[Address(RVA = "0x12E2AA4", Offset = "0x12E2AA4", Length = "0x170")]
	[Token(Token = "0x6000F35")]
	internal static Object[] GetCustomAttributes(ICustomAttributeProvider obj, bool inherit) { }

	[Address(RVA = "0x12E1AE0", Offset = "0x12E1AE0", Length = "0x1A4")]
	[Token(Token = "0x6000F33")]
	internal static Object[] GetCustomAttributesBase(ICustomAttributeProvider obj, Type attributeType, bool inheritedOnly) { }

	[Address(RVA = "0x12E2F00", Offset = "0x12E2F00", Length = "0x120C")]
	[Token(Token = "0x6000F38")]
	internal static IList<CustomAttributeData> GetCustomAttributesData(ICustomAttributeProvider obj, Type attributeType, bool inherit) { }

	[Address(RVA = "0x12E2C18", Offset = "0x12E2C18", Length = "0x124")]
	[Token(Token = "0x6000F37")]
	internal static IList<CustomAttributeData> GetCustomAttributesData(ICustomAttributeProvider obj, bool inherit = false) { }

	[Address(RVA = "0x12E2D3C", Offset = "0x12E2D3C", Length = "0x1C4")]
	[Token(Token = "0x6000F39")]
	internal static IList<CustomAttributeData> GetCustomAttributesDataBase(ICustomAttributeProvider obj, Type attributeType, bool inheritedOnly) { }

	[Address(RVA = "0x12E2C14", Offset = "0x12E2C14", Length = "0x4")]
	[Token(Token = "0x6000F36")]
	private static CustomAttributeData[] GetCustomAttributesDataInternal(ICustomAttributeProvider obj) { }

	[Address(RVA = "0x12E168C", Offset = "0x12E168C", Length = "0x4")]
	[Token(Token = "0x6000F30")]
	internal static Attribute[] GetCustomAttributesInternal(ICustomAttributeProvider obj, Type attributeType, bool pseudoAttrs) { }

	[Address(RVA = "0x12E1980", Offset = "0x12E1980", Length = "0x160")]
	[Token(Token = "0x6000F32")]
	private static Object[] GetPseudoCustomAttributes(Type type) { }

	[Address(RVA = "0x12E1690", Offset = "0x12E1690", Length = "0x2F0")]
	[Token(Token = "0x6000F31")]
	internal static Object[] GetPseudoCustomAttributes(ICustomAttributeProvider obj, Type attributeType) { }

	[Address(RVA = "0x12E410C", Offset = "0x12E410C", Length = "0x2F4")]
	[Token(Token = "0x6000F3A")]
	internal static CustomAttributeData[] GetPseudoCustomAttributesData(ICustomAttributeProvider obj, Type attributeType) { }

	[Address(RVA = "0x12E4400", Offset = "0x12E4400", Length = "0x220")]
	[Token(Token = "0x6000F3B")]
	private static CustomAttributeData[] GetPseudoCustomAttributesData(Type type) { }

	[Address(RVA = "0x12E4620", Offset = "0x12E4620", Length = "0x288")]
	[Token(Token = "0x6000F3C")]
	internal static bool IsDefined(ICustomAttributeProvider obj, Type attributeType, bool inherit) { }

	[Address(RVA = "0x12E48A8", Offset = "0x12E48A8", Length = "0x4")]
	[Token(Token = "0x6000F3D")]
	internal static bool IsDefinedInternal(ICustomAttributeProvider obj, Type AttributeType) { }

	[Address(RVA = "0x12E14E0", Offset = "0x12E14E0", Length = "0x1AC")]
	[Token(Token = "0x6000F2F")]
	private static bool IsUserCattrProvider(object obj) { }

	[Address(RVA = "0x12E2928", Offset = "0x12E2928", Length = "0x170")]
	[Token(Token = "0x6000F42")]
	private static AttributeUsageAttribute RetrieveAttributeUsage(Type attributeType) { }

	[Address(RVA = "0x12E4DA4", Offset = "0x12E4DA4", Length = "0x240")]
	[Token(Token = "0x6000F41")]
	private static AttributeUsageAttribute RetrieveAttributeUsageNoCache(Type attributeType) { }

}

