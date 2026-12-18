namespace Firebase.Platform;

[Token(Token = "0x200001E")]
internal static class PlatformInformation
{
	[CompilerGenerated]
	[Token(Token = "0x200001F")]
	private sealed class <>c
	{
		[Token(Token = "0x400003A")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400003B")]
		public static Func<String> <>9__6_0; //Field offset: 0x8
		[Token(Token = "0x400003C")]
		public static Func<String> <>9__18_0; //Field offset: 0x10

		[Address(RVA = "0xEE5660", Offset = "0xEE5660", Length = "0x5C")]
		[Token(Token = "0x6000063")]
		private static <>c() { }

		[Address(RVA = "0xEE56BC", Offset = "0xEE56BC", Length = "0x8")]
		[Token(Token = "0x6000064")]
		public <>c() { }

		[Address(RVA = "0xEE56C4", Offset = "0xEE56C4", Length = "0x50")]
		[Token(Token = "0x6000065")]
		internal string <get_DefaultConfigLocation>b__6_0() { }

		[Address(RVA = "0xEE5714", Offset = "0xEE5714", Length = "0x50")]
		[Token(Token = "0x6000066")]
		internal string <get_RuntimeVersion>b__18_0() { }

	}

	[Token(Token = "0x4000038")]
	private static string runtimeVersion; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000039")]
	private static float <RealtimeSinceStartupSafe>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x17000016")]
	internal static string DefaultConfigLocation
	{
		[Address(RVA = "0xEE5358", Offset = "0xEE5358", Length = "0x118")]
		[Token(Token = "0x600005E")]
		internal get { } //Length: 280
	}

	[Token(Token = "0x17000014")]
	internal static bool IsAndroid
	{
		[Address(RVA = "0xEE5278", Offset = "0xEE5278", Length = "0x5C")]
		[Token(Token = "0x600005C")]
		internal get { } //Length: 92
	}

	[Token(Token = "0x17000015")]
	internal static bool IsIOS
	{
		[Address(RVA = "0xEE52D4", Offset = "0xEE52D4", Length = "0x84")]
		[Token(Token = "0x600005D")]
		internal get { } //Length: 132
	}

	[Token(Token = "0x17000017")]
	internal static float RealtimeSinceStartup
	{
		[Address(RVA = "0xEE5470", Offset = "0xEE5470", Length = "0x8")]
		[Token(Token = "0x600005F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000018")]
	internal static float RealtimeSinceStartupSafe
	{
		[Address(RVA = "0xEE5478", Offset = "0xEE5478", Length = "0x54")]
		[CompilerGenerated]
		[Token(Token = "0x6000060")]
		internal set { } //Length: 84
	}

	[Token(Token = "0x17000019")]
	internal static string RuntimeName
	{
		[Address(RVA = "0xEE54CC", Offset = "0xEE54CC", Length = "0x40")]
		[Token(Token = "0x6000061")]
		internal get { } //Length: 64
	}

	[Token(Token = "0x1700001A")]
	internal static string RuntimeVersion
	{
		[Address(RVA = "0xEE550C", Offset = "0xEE550C", Length = "0x154")]
		[Token(Token = "0x6000062")]
		internal get { } //Length: 340
	}

	[Address(RVA = "0xEE5358", Offset = "0xEE5358", Length = "0x118")]
	[Token(Token = "0x600005E")]
	internal static string get_DefaultConfigLocation() { }

	[Address(RVA = "0xEE5278", Offset = "0xEE5278", Length = "0x5C")]
	[Token(Token = "0x600005C")]
	internal static bool get_IsAndroid() { }

	[Address(RVA = "0xEE52D4", Offset = "0xEE52D4", Length = "0x84")]
	[Token(Token = "0x600005D")]
	internal static bool get_IsIOS() { }

	[Address(RVA = "0xEE5470", Offset = "0xEE5470", Length = "0x8")]
	[Token(Token = "0x600005F")]
	internal static float get_RealtimeSinceStartup() { }

	[Address(RVA = "0xEE54CC", Offset = "0xEE54CC", Length = "0x40")]
	[Token(Token = "0x6000061")]
	internal static string get_RuntimeName() { }

	[Address(RVA = "0xEE550C", Offset = "0xEE550C", Length = "0x154")]
	[Token(Token = "0x6000062")]
	internal static string get_RuntimeVersion() { }

	[Address(RVA = "0xEE5478", Offset = "0xEE5478", Length = "0x54")]
	[CompilerGenerated]
	[Token(Token = "0x6000060")]
	internal static void set_RealtimeSinceStartupSafe(float value) { }

}

