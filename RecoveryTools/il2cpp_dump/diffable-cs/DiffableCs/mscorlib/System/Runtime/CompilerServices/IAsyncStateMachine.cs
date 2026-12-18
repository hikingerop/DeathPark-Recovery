namespace System.Runtime.CompilerServices;

[Token(Token = "0x2000453")]
public interface IAsyncStateMachine
{

	[Token(Token = "0x6002015")]
	public void MoveNext() { }

	[Token(Token = "0x6002016")]
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

}

