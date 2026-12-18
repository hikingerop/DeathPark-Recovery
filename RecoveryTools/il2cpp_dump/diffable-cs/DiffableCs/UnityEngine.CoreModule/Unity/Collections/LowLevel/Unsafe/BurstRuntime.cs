namespace Unity.Collections.LowLevel.Unsafe;

[Token(Token = "0x200005F")]
internal static class BurstRuntime
{
	[Token(Token = "0x2000060")]
	private struct HashCode64
	{
		[Token(Token = "0x4000109")]
		public static readonly long Value; //Field offset: 0x0

		[Address(RVA = "0xFF40C4", Offset = "0xFF40C4", Length = "0xBC")]
		[Token(Token = "0x6000105")]
		private static HashCode64`1() { }

	}


	[Address(RVA = "0xF03968", Offset = "0xF03968", Length = "0x64")]
	[Token(Token = "0x6000103")]
	public static long GetHashCode64() { }

	[Address(RVA = "0x19F06E8", Offset = "0x19F06E8", Length = "0x8C")]
	[Token(Token = "0x6000104")]
	internal static long HashStringWithFNV1A64(string text) { }

}

