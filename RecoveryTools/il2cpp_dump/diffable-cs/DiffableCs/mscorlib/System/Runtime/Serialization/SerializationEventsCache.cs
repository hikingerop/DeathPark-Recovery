namespace System.Runtime.Serialization;

[Token(Token = "0x20003B8")]
internal static class SerializationEventsCache
{
	[CompilerGenerated]
	[Token(Token = "0x20003B9")]
	private sealed class <>c
	{
		[Token(Token = "0x4000E90")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000E91")]
		public static Func<Type, SerializationEvents> <>9__1_0; //Field offset: 0x8

		[Address(RVA = "0x11B88B8", Offset = "0x11B88B8", Length = "0x5C")]
		[Token(Token = "0x6001D0A")]
		private static <>c() { }

		[Address(RVA = "0x11B8914", Offset = "0x11B8914", Length = "0x8")]
		[Token(Token = "0x6001D0B")]
		public <>c() { }

		[Address(RVA = "0x11B891C", Offset = "0x11B891C", Length = "0x58")]
		[Token(Token = "0x6001D0C")]
		internal SerializationEvents <GetSerializationEventsForType>b__1_0(Type type) { }

	}

	[Token(Token = "0x4000E8F")]
	private static readonly ConcurrentDictionary<Type, SerializationEvents> s_cache; //Field offset: 0x0

	[Address(RVA = "0x11B882C", Offset = "0x11B882C", Length = "0x8C")]
	[Token(Token = "0x6001D09")]
	private static SerializationEventsCache() { }

	[Address(RVA = "0x11B86E8", Offset = "0x11B86E8", Length = "0x144")]
	[Token(Token = "0x6001D08")]
	internal static SerializationEvents GetSerializationEventsForType(Type t) { }

}

