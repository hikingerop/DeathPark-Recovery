namespace UnityEngine.SceneManagement;

[Token(Token = "0x20001F4")]
public class SceneManagerAPI
{
	[Token(Token = "0x40006C0")]
	private static SceneManagerAPI s_DefaultAPI; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x40006C1")]
	private static SceneManagerAPI <overrideAPI>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x17000246")]
	internal static SceneManagerAPI ActiveAPI
	{
		[Address(RVA = "0x1A45A88", Offset = "0x1A45A88", Length = "0xA8")]
		[Token(Token = "0x6000D53")]
		internal get { } //Length: 168
	}

	[Token(Token = "0x17000247")]
	public static SceneManagerAPI overrideAPI
	{
		[Address(RVA = "0x1A45B30", Offset = "0x1A45B30", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000D54")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1A45BC4", Offset = "0x1A45BC4", Length = "0x5C")]
	[Token(Token = "0x6000D59")]
	private static SceneManagerAPI() { }

	[Address(RVA = "0x1A45B88", Offset = "0x1A45B88", Length = "0x8")]
	[Token(Token = "0x6000D55")]
	protected private SceneManagerAPI() { }

	[Address(RVA = "0x1A45A88", Offset = "0x1A45A88", Length = "0xA8")]
	[Token(Token = "0x6000D53")]
	internal static SceneManagerAPI get_ActiveAPI() { }

	[Address(RVA = "0x1A45B30", Offset = "0x1A45B30", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000D54")]
	public static SceneManagerAPI get_overrideAPI() { }

	[Address(RVA = "0x1A45BBC", Offset = "0x1A45BBC", Length = "0x8")]
	[Token(Token = "0x6000D58")]
	protected private override AsyncOperation LoadFirstScene(bool mustLoadAsync) { }

	[Address(RVA = "0x1A45B90", Offset = "0x1A45B90", Length = "0x14")]
	[Token(Token = "0x6000D56")]
	protected private override AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

	[Address(RVA = "0x1A45BA4", Offset = "0x1A45BA4", Length = "0x18")]
	[Token(Token = "0x6000D57")]
	protected private override AsyncOperation UnloadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess) { }

}

