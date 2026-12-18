namespace System.Threading.Tasks;

[Token(Token = "0x2000265")]
internal enum CausalitySynchronousWork
{
	CompletionNotification = 0,
	ProgressNotification = 1,
	Execution = 2,
}

