namespace System;

[Token(Token = "0x2000157")]
internal class DefaultBinder : Binder
{
	[CompilerGenerated]
	[Token(Token = "0x200015A")]
	private sealed class <>c
	{
		[Token(Token = "0x40004ED")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40004EE")]
		public static Predicate<Type> <>9__2_0; //Field offset: 0x8

		[Address(RVA = "0x12C9B10", Offset = "0x12C9B10", Length = "0x5C")]
		[Token(Token = "0x6000D4E")]
		private static <>c() { }

		[Address(RVA = "0x12C9B6C", Offset = "0x12C9B6C", Length = "0x8")]
		[Token(Token = "0x6000D4F")]
		public <>c() { }

		[Address(RVA = "0x12C9B74", Offset = "0x12C9B74", Length = "0x34")]
		[Token(Token = "0x6000D50")]
		internal bool <SelectProperty>b__2_0(Type t) { }

	}

	[Token(Token = "0x2000158")]
	public class BinderState
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004DA")]
		internal Int32[] m_argsMap; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004DB")]
		internal int m_originalSize; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40004DC")]
		internal bool m_isParamArray; //Field offset: 0x1C

		[Address(RVA = "0x12C68EC", Offset = "0x12C68EC", Length = "0x40")]
		[Token(Token = "0x6000D4D")]
		internal BinderState(Int32[] argsMap, int originalSize, bool isParamArray) { }

	}

	[Flags]
	[Token(Token = "0x2000159")]
	private enum Primitives
	{
		Boolean = 8,
		Char = 16,
		SByte = 32,
		Byte = 64,
		Int16 = 128,
		UInt16 = 256,
		Int32 = 512,
		UInt32 = 1024,
		Int64 = 2048,
		UInt64 = 4096,
		Single = 8192,
		Double = 16384,
		Decimal = 32768,
		DateTime = 65536,
		String = 262144,
	}

	[Token(Token = "0x40004D9")]
	private static Primitives[] _primitiveConversions; //Field offset: 0x0

	[Address(RVA = "0x12C9A7C", Offset = "0x12C9A7C", Length = "0x94")]
	[Token(Token = "0x6000D4C")]
	private static DefaultBinder() { }

	[Address(RVA = "0x12C9A74", Offset = "0x12C9A74", Length = "0x8")]
	[Token(Token = "0x6000D4B")]
	public DefaultBinder() { }

	[Address(RVA = "0x12C6BFC", Offset = "0x12C6BFC", Length = "0x47C")]
	[Token(Token = "0x6000D35")]
	public virtual FieldInfo BindToField(BindingFlags bindingAttr, FieldInfo[] match, object value, CultureInfo cultureInfo) { }

	[Address(RVA = "0x12C469C", Offset = "0x12C469C", Length = "0x1EF8")]
	[Token(Token = "0x6000D34")]
	public virtual MethodBase BindToMethod(BindingFlags bindingAttr, MethodBase[] match, ref Object[] args, ParameterModifier[] modifiers, CultureInfo cultureInfo, String[] names, out object state) { }

	[Address(RVA = "0x12C994C", Offset = "0x12C994C", Length = "0x64")]
	[Token(Token = "0x6000D49")]
	private static bool CanChangePrimitive(Type source, Type target) { }

	[Address(RVA = "0x12C7B4C", Offset = "0x12C7B4C", Length = "0x22C")]
	[Token(Token = "0x6000D45")]
	private static bool CanConvertPrimitive(RuntimeType source, RuntimeType target) { }

	[Address(RVA = "0x12C67E8", Offset = "0x12C67E8", Length = "0x104")]
	[Token(Token = "0x6000D46")]
	private static bool CanConvertPrimitiveObjectToType(object source, RuntimeType type) { }

	[Address(RVA = "0x12C99B0", Offset = "0x12C99B0", Length = "0xC4")]
	[Token(Token = "0x6000D4A")]
	private static bool CanPrimitiveWiden(Type source, Type target) { }

	[Address(RVA = "0x12C85E4", Offset = "0x12C85E4", Length = "0x58")]
	[Token(Token = "0x6000D37")]
	public virtual object ChangeType(object value, Type type, CultureInfo cultureInfo) { }

	[Address(RVA = "0x12C9120", Offset = "0x12C9120", Length = "0x134")]
	[Token(Token = "0x6000D47")]
	internal static bool CompareMethodSig(MethodBase m1, MethodBase m2) { }

	[Address(RVA = "0x12C8F78", Offset = "0x12C8F78", Length = "0x134")]
	[Token(Token = "0x6000D40")]
	internal static bool CompareMethodSigAndName(MethodBase m1, MethodBase m2) { }

	[Address(RVA = "0x12C6594", Offset = "0x12C6594", Length = "0x254")]
	[Token(Token = "0x6000D44")]
	private static bool CreateParamOrder(Int32[] paramOrder, ParameterInfo[] pars, String[] names) { }

	[Address(RVA = "0x12C891C", Offset = "0x12C891C", Length = "0x268")]
	[Token(Token = "0x6000D39")]
	public static MethodBase ExactBinding(MethodBase[] match, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12C8CD0", Offset = "0x12C8CD0", Length = "0x2A8")]
	[Token(Token = "0x6000D3A")]
	public static PropertyInfo ExactPropertyBinding(PropertyInfo[] match, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12C8B84", Offset = "0x12C8B84", Length = "0x14C")]
	[Token(Token = "0x6000D42")]
	internal static MethodBase FindMostDerivedNewSlotMeth(MethodBase[] match, int cMatches) { }

	[Address(RVA = "0x12C810C", Offset = "0x12C810C", Length = "0x3F0")]
	[Token(Token = "0x6000D3B")]
	private static int FindMostSpecific(ParameterInfo[] p1, Int32[] paramOrder1, Type paramArrayType1, ParameterInfo[] p2, Int32[] paramOrder2, Type paramArrayType2, Type[] types, Object[] args) { }

	[Address(RVA = "0x12C7078", Offset = "0x12C7078", Length = "0xE8")]
	[Token(Token = "0x6000D3E")]
	private static int FindMostSpecificField(FieldInfo cur1, FieldInfo cur2) { }

	[Address(RVA = "0x12C6A80", Offset = "0x12C6A80", Length = "0x17C")]
	[Token(Token = "0x6000D3D")]
	private static int FindMostSpecificMethod(MethodBase m1, Int32[] paramOrder1, Type paramArrayType1, MethodBase m2, Int32[] paramOrder2, Type paramArrayType2, Type[] types, Object[] args) { }

	[Address(RVA = "0x12C84FC", Offset = "0x12C84FC", Length = "0xE8")]
	[Token(Token = "0x6000D3F")]
	private static int FindMostSpecificProperty(PropertyInfo cur1, PropertyInfo cur2) { }

	[Address(RVA = "0x12C7D78", Offset = "0x12C7D78", Length = "0x394")]
	[Token(Token = "0x6000D3C")]
	private static int FindMostSpecificType(Type c1, Type c2, Type t) { }

	[Address(RVA = "0x12C90AC", Offset = "0x12C90AC", Length = "0x74")]
	[Token(Token = "0x6000D41")]
	internal static int GetHierarchyDepth(Type t) { }

	[Address(RVA = "0x12C863C", Offset = "0x12C863C", Length = "0x2E0")]
	[Token(Token = "0x6000D38")]
	public virtual void ReorderArgumentArray(ref Object[] args, object state) { }

	[Address(RVA = "0x12C692C", Offset = "0x12C692C", Length = "0x154")]
	[Token(Token = "0x6000D43")]
	private static void ReorderParams(Int32[] paramOrder, Object[] vars) { }

	[Address(RVA = "0x12C9254", Offset = "0x12C9254", Length = "0x6F8")]
	[Token(Token = "0x6000D48")]
	public virtual MethodBase SelectMethod(BindingFlags bindingAttr, MethodBase[] match, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12C7160", Offset = "0x12C7160", Length = "0x9EC")]
	[Token(Token = "0x6000D36")]
	public virtual PropertyInfo SelectProperty(BindingFlags bindingAttr, PropertyInfo[] match, Type returnType, Type[] indexes, ParameterModifier[] modifiers) { }

}

