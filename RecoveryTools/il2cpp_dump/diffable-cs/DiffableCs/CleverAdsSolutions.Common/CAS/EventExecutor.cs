namespace CAS;

[Token(Token = "0x2000022")]
[WikiPage("https://docs.page/cleveradssolutions/docs/Unity/Include-Android#execute-events-on-unity-thread")]
public static class EventExecutor
{
	[Token(Token = "0x2000023")]
	internal sealed class EventExecutorComponent : MonoBehaviour
	{

		[Address(RVA = "0xEBF7C0", Offset = "0xEBF7C0", Length = "0x8")]
		[Token(Token = "0x600007F")]
		public EventExecutorComponent() { }

		[Address(RVA = "0xEBF298", Offset = "0xEBF298", Length = "0x9C")]
		[Token(Token = "0x600007C")]
		private void Awake() { }

		[Address(RVA = "0xEBF70C", Offset = "0xEBF70C", Length = "0xB4")]
		[Token(Token = "0x600007E")]
		private void OnDisable() { }

		[Address(RVA = "0xEBF334", Offset = "0xEBF334", Length = "0x3D8")]
		[Token(Token = "0x600007D")]
		private void Update() { }

	}

	[Token(Token = "0x400007B")]
	private static EventExecutorComponent instance; //Field offset: 0x0
	[Token(Token = "0x400007C")]
	private static List<Action> eventsQueue; //Field offset: 0x8
	[Token(Token = "0x400007D")]
	private static List<Action> stagedEventsQueue; //Field offset: 0x10
	[Token(Token = "0x400007E")]
	private static bool eventsQueueEmpty; //Field offset: 0x18
	[Token(Token = "0x400007F")]
	private static int unityManagedThreadId; //Field offset: 0x1C

	[Address(RVA = "0xEBF1C4", Offset = "0xEBF1C4", Length = "0xD4")]
	[Token(Token = "0x600007B")]
	private static EventExecutor() { }

	[Address(RVA = "0xEBF03C", Offset = "0xEBF03C", Length = "0x188")]
	[Token(Token = "0x600007A")]
	public static void Add(Action action) { }

	[Address(RVA = "0xEBEEF4", Offset = "0xEBEEF4", Length = "0x148")]
	[Token(Token = "0x6000079")]
	public static void Initialize() { }

}

