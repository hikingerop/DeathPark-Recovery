namespace UnityEngine.Playables;

[Extension]
[Token(Token = "0x20002B7")]
public static class PlayableOutputExtensions
{

	[Address(RVA = "0xF46414", Offset = "0xF46414", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000E6C")]
	public static void AddNotificationReceiver(U output, INotificationReceiver receiver) { }

	[Address(RVA = "0xF46530", Offset = "0xF46530", Length = "0x10C")]
	[Extension]
	[Token(Token = "0x6000E69")]
	public static int GetSourceOutputPort(U output) { }

	[Address(RVA = "0xF4663C", Offset = "0xF4663C", Length = "0x130")]
	[Extension]
	[Token(Token = "0x6000E67")]
	public static Playable GetSourcePlayable(U output) { }

	[Address(RVA = "0xF4676C", Offset = "0xF4676C", Length = "0x168")]
	[Extension]
	[Token(Token = "0x6000E6B")]
	public static void PushNotification(U output, Playable origin, INotification notification, object context = null) { }

	[Address(RVA = "0xF468D4", Offset = "0xF468D4", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000E65")]
	public static void SetReferenceObject(U output, object value) { }

	[Address(RVA = "0xF469F0", Offset = "0xF469F0", Length = "0x19C")]
	[Extension]
	[Token(Token = "0x6000E68")]
	public static void SetSourcePlayable(U output, V value, int port) { }

	[Address(RVA = "0xF46B8C", Offset = "0xF46B8C", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000E66")]
	public static void SetUserData(U output, object value) { }

	[Address(RVA = "0xF46CA8", Offset = "0xF46CA8", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000E6A")]
	public static void SetWeight(U output, float value) { }

}

