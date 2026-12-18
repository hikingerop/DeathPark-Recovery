namespace Unity.Services.Core.Internal;

[Extension]
[Token(Token = "0x200003D")]
internal static class UnityWebRequestUtils
{
	[CompilerGenerated]
	[Token(Token = "0x200003E")]
	private sealed class <>c__DisplayClass2_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005C")]
		public TaskCompletionSource<String> completionSource; //Field offset: 0x10

		[Address(RVA = "0x19A171C", Offset = "0x19A171C", Length = "0x8")]
		[Token(Token = "0x600009E")]
		public <>c__DisplayClass2_0() { }

		[Address(RVA = "0x19A1724", Offset = "0x19A1724", Length = "0x394")]
		[Token(Token = "0x600009F")]
		internal void <GetTextAsync>g__CompleteFetchTaskOnRequestCompleted|0(AsyncOperation rawOperation) { }

	}


	[Address(RVA = "0x19A15E8", Offset = "0x19A15E8", Length = "0x134")]
	[Token(Token = "0x600009D")]
	public static Task<String> GetTextAsync(string uri) { }

	[Address(RVA = "0x19A15C4", Offset = "0x19A15C4", Length = "0x24")]
	[Extension]
	[Token(Token = "0x600009C")]
	public static bool HasSucceeded(UnityWebRequest self) { }

}

