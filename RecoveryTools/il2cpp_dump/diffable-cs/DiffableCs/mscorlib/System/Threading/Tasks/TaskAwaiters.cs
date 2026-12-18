namespace System.Threading.Tasks;

[Extension]
[Token(Token = "0x2000231")]
internal static class TaskAwaiters
{

	[Address(RVA = "0x1308FFC", Offset = "0x1308FFC", Length = "0x4")]
	[Extension]
	[Token(Token = "0x600132E")]
	public static ForceAsyncAwaiter ForceAsync(Task task) { }

}

