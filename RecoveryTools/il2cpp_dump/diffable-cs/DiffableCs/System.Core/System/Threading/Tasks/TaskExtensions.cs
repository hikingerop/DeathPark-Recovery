namespace System.Threading.Tasks;

[Extension]
[Token(Token = "0x200028F")]
public static class TaskExtensions
{

	[Address(RVA = "0xF55F3C", Offset = "0xF55F3C", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000D1E")]
	public static Task<TResult> Unwrap(Task<Task`1<TResult>> task) { }

}

