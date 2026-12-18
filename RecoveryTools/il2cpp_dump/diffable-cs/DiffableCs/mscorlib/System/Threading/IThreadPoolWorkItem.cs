namespace System.Threading;

[Token(Token = "0x2000208")]
internal interface IThreadPoolWorkItem
{

	[Token(Token = "0x600124B")]
	public void ExecuteWorkItem() { }

	[Token(Token = "0x600124C")]
	public void MarkAborted(ThreadAbortException tae) { }

}

