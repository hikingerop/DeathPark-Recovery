namespace UnityEngine.UIElements;

[Token(Token = "0x20004E5")]
internal static class EventInterestReflectionUtils
{
	[Token(Token = "0x20004E6")]
	private struct DefaultEventInterests
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400100E")]
		public int DefaultActionCategories; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400100F")]
		public int DefaultActionAtTargetCategories; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001010")]
		public int HandleEventTrickleDownCategories; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001011")]
		public int HandleEventBubbleUpCategories; //Field offset: 0xC

	}

	[Token(Token = "0x400100C")]
	private static readonly Dictionary<Type, DefaultEventInterests> s_DefaultEventInterests; //Field offset: 0x0
	[Token(Token = "0x400100D")]
	private static readonly Dictionary<Type, EventCategory> s_EventCategories; //Field offset: 0x8

	[Address(RVA = "0x1BBB69C", Offset = "0x1BBB69C", Length = "0xDC")]
	[Token(Token = "0x6002397")]
	private static EventInterestReflectionUtils() { }

	[Address(RVA = "0x1BBB29C", Offset = "0x1BBB29C", Length = "0x1F8")]
	[Token(Token = "0x6002395")]
	private static int ComputeDefaultEventInterests(Type elementType, string methodName) { }

	[Address(RVA = "0x1BBAFAC", Offset = "0x1BBAFAC", Length = "0x2F0")]
	[Token(Token = "0x6002394")]
	internal static void GetDefaultEventInterests(Type elementType, out int defaultActionCategories, out int defaultActionAtTargetCategories, out int handleEventTrickleDownCategories, out int handleEventBubbleUpCategories) { }

	[Address(RVA = "0x1BBB494", Offset = "0x1BBB494", Length = "0x208")]
	[Token(Token = "0x6002396")]
	internal static EventCategory GetEventCategory(Type eventType) { }

}

