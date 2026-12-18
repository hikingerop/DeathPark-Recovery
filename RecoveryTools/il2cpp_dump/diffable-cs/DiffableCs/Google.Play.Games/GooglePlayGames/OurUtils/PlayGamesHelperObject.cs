namespace GooglePlayGames.OurUtils;

[Token(Token = "0x2000071")]
public class PlayGamesHelperObject : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000072")]
	private sealed class <>c__DisplayClass10_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000117")]
		public IEnumerator action; //Field offset: 0x10

		[Address(RVA = "0x10F0848", Offset = "0x10F0848", Length = "0x8")]
		[Token(Token = "0x600021F")]
		public <>c__DisplayClass10_0() { }

		[Address(RVA = "0x10F15EC", Offset = "0x10F15EC", Length = "0x6C")]
		[Token(Token = "0x6000220")]
		internal void <RunCoroutine>b__0() { }

	}

	[Token(Token = "0x4000110")]
	private static PlayGamesHelperObject instance; //Field offset: 0x0
	[Token(Token = "0x4000111")]
	private static bool sIsDummy; //Field offset: 0x8
	[Token(Token = "0x4000112")]
	private static List<Action> sQueue; //Field offset: 0x10
	[Token(Token = "0x4000114")]
	private static bool sQueueEmpty; //Field offset: 0x18
	[Token(Token = "0x4000115")]
	private static List<Action`1<Boolean>> sPauseCallbackList; //Field offset: 0x20
	[Token(Token = "0x4000116")]
	private static List<Action`1<Boolean>> sFocusCallbackList; //Field offset: 0x28
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000113")]
	private List<Action> localQueue; //Field offset: 0x20

	[Address(RVA = "0x10F14C4", Offset = "0x10F14C4", Length = "0x128")]
	[Token(Token = "0x600021E")]
	private static PlayGamesHelperObject() { }

	[Address(RVA = "0x10F06AC", Offset = "0x10F06AC", Length = "0x7C")]
	[Token(Token = "0x600021D")]
	public PlayGamesHelperObject() { }

	[Address(RVA = "0x10F1224", Offset = "0x10F1224", Length = "0xD0")]
	[Token(Token = "0x6000219")]
	public static void AddFocusCallback(Action<Boolean> callback) { }

	[Address(RVA = "0x10F1374", Offset = "0x10F1374", Length = "0xD0")]
	[Token(Token = "0x600021B")]
	public static void AddPauseCallback(Action<Boolean> callback) { }

	[Address(RVA = "0x10F0728", Offset = "0x10F0728", Length = "0x6C")]
	[Token(Token = "0x6000212")]
	public void Awake() { }

	[Address(RVA = "0x10D32D8", Offset = "0x10D32D8", Length = "0x1AC")]
	[Token(Token = "0x6000211")]
	public static void CreateObject() { }

	[Address(RVA = "0x10F0B34", Offset = "0x10F0B34", Length = "0x378")]
	[Token(Token = "0x6000217")]
	public void OnApplicationFocus(bool focused) { }

	[Address(RVA = "0x10F0EAC", Offset = "0x10F0EAC", Length = "0x378")]
	[Token(Token = "0x6000218")]
	public void OnApplicationPause(bool paused) { }

	[Address(RVA = "0x10F0794", Offset = "0x10F0794", Length = "0xB4")]
	[Token(Token = "0x6000213")]
	public void OnDisable() { }

	[Address(RVA = "0x10F12F4", Offset = "0x10F12F4", Length = "0x80")]
	[Token(Token = "0x600021A")]
	public static bool RemoveFocusCallback(Action<Boolean> callback) { }

	[Address(RVA = "0x10F1444", Offset = "0x10F1444", Length = "0x80")]
	[Token(Token = "0x600021C")]
	public static bool RemovePauseCallback(Action<Boolean> callback) { }

	[Address(RVA = "0x10D29A0", Offset = "0x10D29A0", Length = "0x13C")]
	[Token(Token = "0x6000214")]
	public static void RunCoroutine(IEnumerator action) { }

	[Address(RVA = "0x10D5324", Offset = "0x10D5324", Length = "0x1BC")]
	[Token(Token = "0x6000215")]
	public static void RunOnGameThread(Action action) { }

	[Address(RVA = "0x10F0850", Offset = "0x10F0850", Length = "0x2E4")]
	[Token(Token = "0x6000216")]
	public void Update() { }

}

