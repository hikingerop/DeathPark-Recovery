namespace System.Threading.Tasks;

[Token(Token = "0x200024A")]
internal interface ITaskCompletionAction
{

	[Token(Token = "0x170001F2")]
	public bool InvokeMayRunArbitraryCode
	{
		[Token(Token = "0x600140F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600140F")]
	public bool get_InvokeMayRunArbitraryCode() { }

	[Token(Token = "0x600140E")]
	public void Invoke(Task completingTask) { }

}

