namespace System.Runtime.Serialization;

[ComVisible(True)]
[Token(Token = "0x20003BC")]
public static class FormatterServices
{
	[CompilerGenerated]
	[Token(Token = "0x20003BD")]
	private sealed class <>c__DisplayClass9_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000E9D")]
		public Type type; //Field offset: 0x10

		[Address(RVA = "0x11B9DA0", Offset = "0x11B9DA0", Length = "0x8")]
		[Token(Token = "0x6001D29")]
		public <>c__DisplayClass9_0() { }

		[Address(RVA = "0x11BB198", Offset = "0x11BB198", Length = "0xAC")]
		[Token(Token = "0x6001D2A")]
		internal MemberInfo[] <GetSerializableMembers>b__0(MemberHolder _) { }

	}

	[Token(Token = "0x4000E98")]
	internal static ConcurrentDictionary<MemberHolder, MemberInfo[]> m_MemberInfoTable; //Field offset: 0x0
	[Token(Token = "0x4000E99")]
	private static bool unsafeTypeForwardersIsEnabled; //Field offset: 0x8
	[Token(Token = "0x4000E9A")]
	private static bool unsafeTypeForwardersIsEnabledInitialized; //Field offset: 0x9
	[Token(Token = "0x4000E9B")]
	private static readonly Type[] advancedTypes; //Field offset: 0x10
	[Token(Token = "0x4000E9C")]
	private static Binder s_binder; //Field offset: 0x18

	[Address(RVA = "0x11B8D1C", Offset = "0x11B8D1C", Length = "0x174")]
	[Token(Token = "0x6001D15")]
	private static FormatterServices() { }

	[Address(RVA = "0x11B9024", Offset = "0x11B9024", Length = "0x1C")]
	[Token(Token = "0x6001D17")]
	private static bool CheckSerializable(RuntimeType type) { }

	[Address(RVA = "0x11BAB1C", Offset = "0x11BAB1C", Length = "0x15C")]
	[Token(Token = "0x6001D25")]
	internal static string GetClrAssemblyName(Type type, out bool hasTypeForwardedFrom) { }

	[Address(RVA = "0x11BAC78", Offset = "0x11BAC78", Length = "0x88")]
	[Token(Token = "0x6001D26")]
	internal static string GetClrTypeFullName(Type type) { }

	[Address(RVA = "0x11BAD00", Offset = "0x11BAD00", Length = "0x228")]
	[Token(Token = "0x6001D27")]
	private static string GetClrTypeFullNameForArray(Type type) { }

	[Address(RVA = "0x11BAF28", Offset = "0x11BAF28", Length = "0x270")]
	[Token(Token = "0x6001D28")]
	private static string GetClrTypeFullNameForNonArrayTypes(Type type) { }

	[Address(RVA = "0x11B9F70", Offset = "0x11B9F70", Length = "0x8")]
	[Token(Token = "0x6001D1D")]
	private static bool GetEnableUnsafeTypeForwarders() { }

	[Address(RVA = "0x11BA5C4", Offset = "0x11BA5C4", Length = "0x364")]
	[Token(Token = "0x6001D21")]
	public static Object[] GetObjectData(object obj, MemberInfo[] members) { }

	[Address(RVA = "0x11B96A8", Offset = "0x11B96A8", Length = "0x3D0")]
	[Token(Token = "0x6001D19")]
	private static bool GetParentTypes(RuntimeType parentType, out RuntimeType[] parentTypes, out int parentTypeCount) { }

	[Address(RVA = "0x11B8E90", Offset = "0x11B8E90", Length = "0x194")]
	[Token(Token = "0x6001D16")]
	private static MemberInfo[] GetSerializableMembers(RuntimeType type) { }

	[Address(RVA = "0x11B9B08", Offset = "0x11B9B08", Length = "0x298")]
	[Token(Token = "0x6001D1A")]
	public static MemberInfo[] GetSerializableMembers(Type type, StreamingContext context) { }

	[Address(RVA = "0x11BA9A8", Offset = "0x11BA9A8", Length = "0x98")]
	[Token(Token = "0x6001D22")]
	public static Type GetTypeFromAssembly(Assembly assem, string name) { }

	[Address(RVA = "0x11B9DA8", Offset = "0x11B9DA8", Length = "0x1C0")]
	[Token(Token = "0x6001D1B")]
	public static object GetUninitializedObject(Type type) { }

	[Address(RVA = "0x11B9040", Offset = "0x11B9040", Length = "0x668")]
	[Token(Token = "0x6001D18")]
	private static MemberInfo[] InternalGetSerializableMembers(RuntimeType type) { }

	[Address(RVA = "0x11BAA40", Offset = "0x11BAA40", Length = "0x8")]
	[Token(Token = "0x6001D23")]
	internal static Assembly LoadAssemblyFromString(string assemblyName) { }

	[Address(RVA = "0x11BAA48", Offset = "0x11BAA48", Length = "0xD4")]
	[Token(Token = "0x6001D24")]
	internal static Assembly LoadAssemblyFromStringNoThrow(string assemblyName) { }

	[Address(RVA = "0x11B9F68", Offset = "0x11B9F68", Length = "0x8")]
	[Token(Token = "0x6001D1C")]
	private static object nativeGetUninitializedObject(RuntimeType type) { }

	[Address(RVA = "0x11BA2D0", Offset = "0x11BA2D0", Length = "0x2F4")]
	[Token(Token = "0x6001D20")]
	public static object PopulateObjectMembers(object obj, MemberInfo[] members, Object[] data) { }

	[Address(RVA = "0x11BA020", Offset = "0x11BA020", Length = "0x200")]
	[Token(Token = "0x6001D1F")]
	internal static void SerializationSetValue(MemberInfo fi, object target, object value) { }

	[Address(RVA = "0x11B9F78", Offset = "0x11B9F78", Length = "0xA8")]
	[Token(Token = "0x6001D1E")]
	internal static bool UnsafeTypeForwardersIsEnabled() { }

}

