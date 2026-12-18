namespace Purchasing.Utilities;

[Token(Token = "0x2000008")]
internal interface IMonoBehaviourUtil
{

	[Token(Token = "0x600000C")]
	public Coroutine StartCoroutine(IEnumerator start) { }

}

