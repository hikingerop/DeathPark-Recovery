namespace RuStore;

[Token(Token = "0x2000008")]
public class CallbackHandler : MonoBehaviour
{
	[Token(Token = "0x400000E")]
	private static CallbackHandler _instance; //Field offset: 0x0
	[Token(Token = "0x400000F")]
	private static bool _destroyed; //Field offset: 0x8
	[Token(Token = "0x4000010")]
	private static bool _isInstanceCreated; //Field offset: 0x9
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400000C")]
	private object _lockObject; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400000D")]
	private List<Action> _callbacks; //Field offset: 0x28

	[Token(Token = "0x17000002")]
	private static bool HasInstance
	{
		[Address(RVA = "0x139E1B4", Offset = "0x139E1B4", Length = "0x60")]
		[Token(Token = "0x600000B")]
		private get { } //Length: 96
	}

	[Token(Token = "0x17000003")]
	private static CallbackHandler Instance
	{
		[Address(RVA = "0x139E214", Offset = "0x139E214", Length = "0x64")]
		[Token(Token = "0x600000C")]
		private get { } //Length: 100
	}

	[Address(RVA = "0x139E964", Offset = "0x139E964", Length = "0x7C")]
	[Token(Token = "0x6000013")]
	public CallbackHandler() { }

	[Address(RVA = "0x139E944", Offset = "0x139E944", Length = "0x20")]
	[Token(Token = "0x6000012")]
	public static void AddCallback(Action callback) { }

	[Address(RVA = "0x139E844", Offset = "0x139E844", Length = "0x100")]
	[Token(Token = "0x6000010")]
	private void AddCallbackInternal(Action callback) { }

	[Address(RVA = "0x139E424", Offset = "0x139E424", Length = "0xC0")]
	[Token(Token = "0x600000D")]
	private void Awake() { }

	[Address(RVA = "0x139E1B4", Offset = "0x139E1B4", Length = "0x60")]
	[Token(Token = "0x600000B")]
	private static bool get_HasInstance() { }

	[Address(RVA = "0x139E214", Offset = "0x139E214", Length = "0x64")]
	[Token(Token = "0x600000C")]
	private static CallbackHandler get_Instance() { }

	[Address(RVA = "0x139E278", Offset = "0x139E278", Length = "0x1AC")]
	[Token(Token = "0x6000011")]
	public static void InitInstance() { }

	[Address(RVA = "0x139E4E4", Offset = "0x139E4E4", Length = "0x4C")]
	[Token(Token = "0x600000E")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0x139E530", Offset = "0x139E530", Length = "0x314")]
	[Token(Token = "0x600000F")]
	private void Update() { }

}

