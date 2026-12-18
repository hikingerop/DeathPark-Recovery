namespace System;

[Token(Token = "0x2000007")]
internal class LocalAppContext
{
	[CompilerGenerated]
	[Token(Token = "0x2000008")]
	private sealed class <>c
	{
		[Token(Token = "0x4000007")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000008")]
		public static Func<Boolean> <>9__6_0; //Field offset: 0x8

		[Address(RVA = "0x14503EC", Offset = "0x14503EC", Length = "0x5C")]
		[Token(Token = "0x600000C")]
		private static <>c() { }

		[Address(RVA = "0x1450448", Offset = "0x1450448", Length = "0x8")]
		[Token(Token = "0x600000D")]
		public <>c() { }

		[Address(RVA = "0x1450450", Offset = "0x1450450", Length = "0x78")]
		[Token(Token = "0x600000E")]
		internal bool <get_DisableCaching>b__6_0() { }

	}

	[Token(Token = "0x4000004")]
	private static bool s_isDisableCachingInitialized; //Field offset: 0x0
	[Token(Token = "0x4000005")]
	private static bool s_disableCaching; //Field offset: 0x1
	[Token(Token = "0x4000006")]
	private static object s_syncObject; //Field offset: 0x8

	[Token(Token = "0x17000002")]
	private static bool DisableCaching
	{
		[Address(RVA = "0x14502C8", Offset = "0x14502C8", Length = "0x124")]
		[Token(Token = "0x600000B")]
		private get { } //Length: 292
	}

	[Address(RVA = "0x14502C8", Offset = "0x14502C8", Length = "0x124")]
	[Token(Token = "0x600000B")]
	private static bool get_DisableCaching() { }

	[Address(RVA = "0x1450214", Offset = "0x1450214", Length = "0x20")]
	[Token(Token = "0x6000009")]
	internal static bool GetCachedSwitchValue(string switchName, ref int switchValue) { }

	[Address(RVA = "0x1450234", Offset = "0x1450234", Length = "0x94")]
	[Token(Token = "0x600000A")]
	private static bool GetCachedSwitchValueInternal(string switchName, ref int switchValue) { }

}

