namespace UnityEngine.Pool;

[Token(Token = "0x2000291")]
public interface IObjectPool
{

	[Token(Token = "0x6000D8F")]
	public void Release(T element) { }

}

