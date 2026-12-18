namespace Newtonsoft.Json;

[NullableContext(1)]
[Token(Token = "0x2000012")]
public interface IArrayPool
{

	[Token(Token = "0x6000010")]
	public T[] Rent(int minimumLength) { }

	[Token(Token = "0x6000011")]
	public void Return(T[] array) { }

}

