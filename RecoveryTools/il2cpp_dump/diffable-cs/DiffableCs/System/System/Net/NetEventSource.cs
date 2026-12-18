namespace System.Net;

[Token(Token = "0x20001C9")]
internal sealed class NetEventSource : EventSource
{
	[Token(Token = "0x20001CA")]
	internal class Keywords
	{
		[Token(Token = "0x400066A")]
		public const EventKeywords Default = 1; //Field offset: 0x0
		[Token(Token = "0x400066B")]
		public const EventKeywords Debug = 2; //Field offset: 0x0
		[Token(Token = "0x400066C")]
		public const EventKeywords EnterExit = 4; //Field offset: 0x0

	}

	[Token(Token = "0x4000669")]
	public static readonly NetEventSource Log; //Field offset: 0x0

	[Token(Token = "0x17000269")]
	public static bool IsEnabled
	{
		[Address(RVA = "0x174C9DC", Offset = "0x174C9DC", Length = "0x64")]
		[Token(Token = "0x6000BD9")]
		 get { } //Length: 100
	}

	[Address(RVA = "0x174DF28", Offset = "0x174DF28", Length = "0x5C")]
	[Token(Token = "0x6000BE0")]
	private static NetEventSource() { }

	[Address(RVA = "0x174DF20", Offset = "0x174DF20", Length = "0x8")]
	[Token(Token = "0x6000BDF")]
	public NetEventSource() { }

	[Address(RVA = "0x174DC68", Offset = "0x174DC68", Length = "0x88")]
	[Event(3, Level = EventLevel::Informational (4), Keywords = 1, Message = "[{2}]<-->[{3}]")]
	[Token(Token = "0x6000BD8")]
	private void Associate(string thisOrContextObject, string memberName, string first, string second) { }

	[Address(RVA = "0x174DB98", Offset = "0x174DB98", Length = "0xD0")]
	[NonEvent]
	[Token(Token = "0x6000BD7")]
	public static void Associate(object first, object second, string memberName = null) { }

	[Address(RVA = "0x174DB1C", Offset = "0x174DB1C", Length = "0x7C")]
	[Event(6, Level = EventLevel::Critical (1), Keywords = 2)]
	[Token(Token = "0x6000BD6")]
	private void CriticalFailure(string thisOrContextObject, string memberName, string message) { }

	[Address(RVA = "0x174C8EC", Offset = "0x174C8EC", Length = "0xF0")]
	[NonEvent]
	[Token(Token = "0x6000BC9")]
	public static void Enter(object thisOrContextObject, FormattableString formattableString = null, string memberName = null) { }

	[Address(RVA = "0x174D36C", Offset = "0x174D36C", Length = "0x11C")]
	[NonEvent]
	[Token(Token = "0x6000BCB")]
	public static void Enter(object thisOrContextObject, object arg0, object arg1, object arg2, string memberName = null) { }

	[Address(RVA = "0x174CEDC", Offset = "0x174CEDC", Length = "0xE8")]
	[NonEvent]
	[Token(Token = "0x6000BCA")]
	public static void Enter(object thisOrContextObject, object arg0, string memberName = null) { }

	[Address(RVA = "0x174CE60", Offset = "0x174CE60", Length = "0x7C")]
	[Event(1, Level = EventLevel::Informational (4), Keywords = 4)]
	[Token(Token = "0x6000BCC")]
	private void Enter(string thisOrContextObject, string memberName, string parameters) { }

	[Address(RVA = "0x174D900", Offset = "0x174D900", Length = "0xD0")]
	[NonEvent]
	[Token(Token = "0x6000BD3")]
	public static void Error(object thisOrContextObject, object message, string memberName = null) { }

	[Address(RVA = "0x174D9D0", Offset = "0x174D9D0", Length = "0x7C")]
	[Event(5, Level = EventLevel::Warning (3), Keywords = 1)]
	[Token(Token = "0x6000BD4")]
	private void ErrorMessage(string thisOrContextObject, string memberName, string message) { }

	[Address(RVA = "0x174D488", Offset = "0x174D488", Length = "0xF0")]
	[NonEvent]
	[Token(Token = "0x6000BCD")]
	public static void Exit(object thisOrContextObject, FormattableString formattableString = null, string memberName = null) { }

	[Address(RVA = "0x174D5F4", Offset = "0x174D5F4", Length = "0xD0")]
	[NonEvent]
	[Token(Token = "0x6000BCE")]
	public static void Exit(object thisOrContextObject, object arg0, string memberName = null) { }

	[Address(RVA = "0x174D578", Offset = "0x174D578", Length = "0x7C")]
	[Event(2, Level = EventLevel::Informational (4), Keywords = 4)]
	[Token(Token = "0x6000BCF")]
	private void Exit(string thisOrContextObject, string memberName, string result) { }

	[Address(RVA = "0x174DA4C", Offset = "0x174DA4C", Length = "0xD0")]
	[NonEvent]
	[Token(Token = "0x6000BD5")]
	public static void Fail(object thisOrContextObject, object message, string memberName = null) { }

	[Address(RVA = "0x174CFC4", Offset = "0x174CFC4", Length = "0x3A8")]
	[NonEvent]
	[Token(Token = "0x6000BDC")]
	public static object Format(object value) { }

	[Address(RVA = "0x174CB2C", Offset = "0x174CB2C", Length = "0x334")]
	[NonEvent]
	[Token(Token = "0x6000BDD")]
	private static string Format(FormattableString s) { }

	[Address(RVA = "0x174C9DC", Offset = "0x174C9DC", Length = "0x64")]
	[Token(Token = "0x6000BD9")]
	public static bool get_IsEnabled() { }

	[Address(RVA = "0x174DF0C", Offset = "0x174DF0C", Length = "0x14")]
	[NonEvent]
	[Token(Token = "0x6000BDB")]
	public static int GetHashCode(object value) { }

	[Address(RVA = "0x174CA40", Offset = "0x174CA40", Length = "0xEC")]
	[NonEvent]
	[Token(Token = "0x6000BDA")]
	public static string IdOf(object value) { }

	[Address(RVA = "0x174D830", Offset = "0x174D830", Length = "0xD0")]
	[NonEvent]
	[Token(Token = "0x6000BD1")]
	public static void Info(object thisOrContextObject, object message, string memberName = null) { }

	[Address(RVA = "0x174D6C4", Offset = "0x174D6C4", Length = "0xF0")]
	[NonEvent]
	[Token(Token = "0x6000BD0")]
	public static void Info(object thisOrContextObject, FormattableString formattableString = null, string memberName = null) { }

	[Address(RVA = "0x174D7B4", Offset = "0x174D7B4", Length = "0x7C")]
	[Event(4, Level = EventLevel::Informational (4), Keywords = 1)]
	[Token(Token = "0x6000BD2")]
	private void Info(string thisOrContextObject, string memberName, string message) { }

	[Address(RVA = "0x174DCF0", Offset = "0x174DCF0", Length = "0x21C")]
	[NonEvent]
	[Token(Token = "0x6000BDE")]
	private void WriteEvent(int eventId, string arg1, string arg2, string arg3, string arg4) { }

}

