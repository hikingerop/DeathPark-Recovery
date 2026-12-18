namespace System.Runtime.CompilerServices;

[DebuggerStepThrough]
[EditorBrowsable(EditorBrowsableState::Never (1))]
[Token(Token = "0x2000248")]
public static class RuntimeOps
{

	[Address(RVA = "0x14159AC", Offset = "0x14159AC", Length = "0x28")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B1E")]
	public static bool ExpandoCheckVersion(ExpandoObject expando, object version) { }

	[Address(RVA = "0x14159EC", Offset = "0x14159EC", Length = "0x10")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B1F")]
	public static void ExpandoPromoteClass(ExpandoObject expando, object oldClass, object newClass) { }

	[Address(RVA = "0x141561C", Offset = "0x141561C", Length = "0x98")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B1D")]
	public static bool ExpandoTryDeleteValue(ExpandoObject expando, object indexClass, int index, string name, bool ignoreCase) { }

	[Address(RVA = "0x141511C", Offset = "0x141511C", Length = "0x14")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B1B")]
	public static bool ExpandoTryGetValue(ExpandoObject expando, object indexClass, int index, string name, bool ignoreCase, out object value) { }

	[Address(RVA = "0x1415258", Offset = "0x1415258", Length = "0x28")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("do not use this method", True)]
	[Token(Token = "0x6000B1C")]
	public static object ExpandoTrySetValue(ExpandoObject expando, object indexClass, int index, object value, string name, bool ignoreCase) { }

}

