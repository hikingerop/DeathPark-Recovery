namespace Firebase.Platform;

[Token(Token = "0x2000022")]
internal sealed class FirebaseEditorDispatcher
{

	[Token(Token = "0x1700001C")]
	private static Type EditorApplicationType
	{
		[Address(RVA = "0xEE5DCC", Offset = "0xEE5DCC", Length = "0x88")]
		[Token(Token = "0x6000072")]
		private get { } //Length: 136
	}

	[Token(Token = "0x1700001D")]
	public static bool EditorIsPlaying
	{
		[Address(RVA = "0xEE4170", Offset = "0xEE4170", Length = "0xF8")]
		[Token(Token = "0x6000073")]
		 get { } //Length: 248
	}

	[Token(Token = "0x1700001E")]
	public static bool EditorIsPlayingOrWillChangePlaymode
	{
		[Address(RVA = "0xEE5E54", Offset = "0xEE5E54", Length = "0xF8")]
		[Token(Token = "0x6000074")]
		 get { } //Length: 248
	}

	[Address(RVA = "0xEE5F4C", Offset = "0xEE5F4C", Length = "0x1EC")]
	[Token(Token = "0x600007B")]
	private static void AddRemoveCallbackToField(FieldInfo eventField, Action callback, object target = null, bool add = true, string errorMessage = null) { }

	[Address(RVA = "0xEE5DCC", Offset = "0xEE5DCC", Length = "0x88")]
	[Token(Token = "0x6000072")]
	private static Type get_EditorApplicationType() { }

	[Address(RVA = "0xEE4170", Offset = "0xEE4170", Length = "0xF8")]
	[Token(Token = "0x6000073")]
	public static bool get_EditorIsPlaying() { }

	[Address(RVA = "0xEE5E54", Offset = "0xEE5E54", Length = "0xF8")]
	[Token(Token = "0x6000074")]
	public static bool get_EditorIsPlayingOrWillChangePlaymode() { }

	[Address(RVA = "0xEE4268", Offset = "0xEE4268", Length = "0x2F0")]
	[Token(Token = "0x6000078")]
	public static void ListenToPlayState(bool start = true) { }

	[Address(RVA = "0xEE6288", Offset = "0xEE6288", Length = "0xF0")]
	[Token(Token = "0x6000079")]
	private static void PlayModeStateChanged() { }

	[Address(RVA = "0xF25470", Offset = "0xF25470", Length = "0x8")]
	[Token(Token = "0x600007A")]
	private static void PlayModeStateChangedWithArg(T t) { }

	[Address(RVA = "0xEE46BC", Offset = "0xEE46BC", Length = "0x10C")]
	[Token(Token = "0x6000075")]
	public static void StartEditorUpdate() { }

	[Address(RVA = "0xEE6138", Offset = "0xEE6138", Length = "0xF8")]
	[Token(Token = "0x6000076")]
	public static void StopEditorUpdate() { }

	[Address(RVA = "0xEE6230", Offset = "0xEE6230", Length = "0x58")]
	[Token(Token = "0x6000077")]
	public static void Update() { }

}

