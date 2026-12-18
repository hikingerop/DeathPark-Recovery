namespace System;

[ComVisible(True)]
[Token(Token = "0x200019A")]
public struct RuntimeTypeHandle : ISerializable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000679")]
	private IntPtr value; //Field offset: 0x0

	[Token(Token = "0x17000160")]
	public IntPtr Value
	{
		[Address(RVA = "0x12E6598", Offset = "0x12E6598", Length = "0x8")]
		[Token(Token = "0x6000F73")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12E63FC", Offset = "0x12E63FC", Length = "0x8")]
	[Token(Token = "0x6000F70")]
	internal RuntimeTypeHandle(IntPtr val) { }

	[Address(RVA = "0x12E6404", Offset = "0x12E6404", Length = "0x18")]
	[Token(Token = "0x6000F71")]
	internal RuntimeTypeHandle(RuntimeType type) { }

	[Address(RVA = "0x12E641C", Offset = "0x12E641C", Length = "0x17C")]
	[Token(Token = "0x6000F72")]
	private RuntimeTypeHandle(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12E69E8", Offset = "0x12E69E8", Length = "0x10")]
	[Token(Token = "0x6000F91")]
	internal static bool CanCastTo(RuntimeType type, RuntimeType target) { }

	[Address(RVA = "0x12E6720", Offset = "0x12E6720", Length = "0xF0")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000F75")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12E6598", Offset = "0x12E6598", Length = "0x8")]
	[Token(Token = "0x6000F73")]
	public IntPtr get_Value() { }

	[Address(RVA = "0x12E69D0", Offset = "0x12E69D0", Length = "0x4")]
	[Token(Token = "0x6000F8B")]
	internal static int GetArrayRank(RuntimeType type) { }

	[Address(RVA = "0x12E69D4", Offset = "0x12E69D4", Length = "0x4")]
	[Token(Token = "0x6000F8C")]
	internal static RuntimeAssembly GetAssembly(RuntimeType type) { }

	[Address(RVA = "0x12E6818", Offset = "0x12E6818", Length = "0x4")]
	[Token(Token = "0x6000F77")]
	internal static TypeAttributes GetAttributes(RuntimeType type) { }

	[Address(RVA = "0x12E69E4", Offset = "0x12E69E4", Length = "0x4")]
	[Token(Token = "0x6000F90")]
	internal static RuntimeType GetBaseType(RuntimeType type) { }

	[Address(RVA = "0x12E6854", Offset = "0x12E6854", Length = "0x4")]
	[Token(Token = "0x6000F82")]
	internal static CorElementType GetCorElementType(RuntimeType type) { }

	[Address(RVA = "0x12E69D8", Offset = "0x12E69D8", Length = "0x4")]
	[Token(Token = "0x6000F8D")]
	internal static RuntimeType GetElementType(RuntimeType type) { }

	[Address(RVA = "0x12E6A00", Offset = "0x12E6A00", Length = "0x4")]
	[Token(Token = "0x6000F94")]
	internal static IntPtr GetGenericParameterInfo(RuntimeType type) { }

	[Address(RVA = "0x12E6828", Offset = "0x12E6828", Length = "0x4")]
	[Token(Token = "0x6000F7B")]
	internal static Type GetGenericTypeDefinition(RuntimeType type) { }

	[Address(RVA = "0x12E6824", Offset = "0x12E6824", Length = "0x4")]
	[Token(Token = "0x6000F7A")]
	private static Type GetGenericTypeDefinition_impl(RuntimeType type) { }

	[Address(RVA = "0x12E6810", Offset = "0x12E6810", Length = "0x8")]
	[Token(Token = "0x6000F76")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12E681C", Offset = "0x12E681C", Length = "0x4")]
	[Token(Token = "0x6000F78")]
	private static int GetMetadataToken(RuntimeType type) { }

	[Address(RVA = "0x12E69DC", Offset = "0x12E69DC", Length = "0x4")]
	[Token(Token = "0x6000F8E")]
	internal static RuntimeModule GetModule(RuntimeType type) { }

	[Address(RVA = "0x12E65A0", Offset = "0x12E65A0", Length = "0x180")]
	[Token(Token = "0x6000F74")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12E6820", Offset = "0x12E6820", Length = "0x4")]
	[Token(Token = "0x6000F79")]
	internal static int GetToken(RuntimeType type) { }

	[Address(RVA = "0x12E6A2C", Offset = "0x12E6A2C", Length = "0x348")]
	[Token(Token = "0x6000F98")]
	internal static RuntimeType GetTypeByName(string typeName, bool throwOnError, bool ignoreCase, bool reflectionOnly, ref StackCrawlMark stackMark, bool loadTypeFromPartialName) { }

	[Address(RVA = "0x12E68CC", Offset = "0x12E68CC", Length = "0x3C")]
	[Token(Token = "0x6000F81")]
	internal static bool HasElementType(RuntimeType type) { }

	[Address(RVA = "0x12E6908", Offset = "0x12E6908", Length = "0x4")]
	[Token(Token = "0x6000F83")]
	internal static bool HasInstantiation(RuntimeType type) { }

	[Address(RVA = "0x12E6914", Offset = "0x12E6914", Length = "0x4")]
	[Token(Token = "0x6000F86")]
	internal static bool HasReferences(RuntimeType type) { }

	[Address(RVA = "0x12E6A28", Offset = "0x12E6A28", Length = "0x4")]
	[Token(Token = "0x6000F97")]
	private static RuntimeType internal_from_name(string name, ref StackCrawlMark stackMark, Assembly callerAssembly, bool throwOnError, bool ignoreCase, bool reflectionOnly) { }

	[Address(RVA = "0x12E6A24", Offset = "0x12E6A24", Length = "0x4")]
	[Token(Token = "0x6000F96")]
	internal static bool is_subclass_of(IntPtr childType, IntPtr baseType) { }

	[Address(RVA = "0x12E6890", Offset = "0x12E6890", Length = "0x20")]
	[Token(Token = "0x6000F7F")]
	internal static bool IsArray(RuntimeType type) { }

	[Address(RVA = "0x12E6858", Offset = "0x12E6858", Length = "0x1C")]
	[Token(Token = "0x6000F7D")]
	internal static bool IsByRef(RuntimeType type) { }

	[Address(RVA = "0x12E690C", Offset = "0x12E690C", Length = "0x4")]
	[Token(Token = "0x6000F84")]
	internal static bool IsComObject(RuntimeType type) { }

	[Address(RVA = "0x12E6918", Offset = "0x12E6918", Length = "0x10")]
	[Token(Token = "0x6000F87")]
	internal static bool IsComObject(RuntimeType type, bool isGenericCOM) { }

	[Address(RVA = "0x12E6928", Offset = "0x12E6928", Length = "0x80")]
	[Token(Token = "0x6000F88")]
	internal static bool IsContextful(RuntimeType type) { }

	[Address(RVA = "0x12E69A8", Offset = "0x12E69A8", Length = "0x8")]
	[Token(Token = "0x6000F89")]
	internal static bool IsEquivalentTo(RuntimeType rtType1, RuntimeType rtType2) { }

	[Address(RVA = "0x12E69FC", Offset = "0x12E69FC", Length = "0x4")]
	[Token(Token = "0x6000F93")]
	internal static bool IsGenericTypeDefinition(RuntimeType type) { }

	[Address(RVA = "0x12E69E0", Offset = "0x12E69E0", Length = "0x4")]
	[Token(Token = "0x6000F8F")]
	internal static bool IsGenericVariable(RuntimeType type) { }

	[Address(RVA = "0x12E6910", Offset = "0x12E6910", Length = "0x4")]
	[Token(Token = "0x6000F85")]
	internal static bool IsInstanceOfType(RuntimeType type, object o) { }

	[Address(RVA = "0x12E69B0", Offset = "0x12E69B0", Length = "0x20")]
	[Token(Token = "0x6000F8A")]
	internal static bool IsInterface(RuntimeType type) { }

	[Address(RVA = "0x12E6874", Offset = "0x12E6874", Length = "0x1C")]
	[Token(Token = "0x6000F7E")]
	internal static bool IsPointer(RuntimeType type) { }

	[Address(RVA = "0x12E682C", Offset = "0x12E682C", Length = "0x28")]
	[Token(Token = "0x6000F7C")]
	internal static bool IsPrimitive(RuntimeType type) { }

	[Address(RVA = "0x12E6A04", Offset = "0x12E6A04", Length = "0x20")]
	[Token(Token = "0x6000F95")]
	internal static bool IsSubclassOf(RuntimeType childType, RuntimeType baseType) { }

	[Address(RVA = "0x12E68B0", Offset = "0x12E68B0", Length = "0x1C")]
	[Token(Token = "0x6000F80")]
	internal static bool IsSzArray(RuntimeType type) { }

	[Address(RVA = "0x12E69F8", Offset = "0x12E69F8", Length = "0x4")]
	[Token(Token = "0x6000F92")]
	private static bool type_is_assignable_from(Type a, Type b) { }

}

