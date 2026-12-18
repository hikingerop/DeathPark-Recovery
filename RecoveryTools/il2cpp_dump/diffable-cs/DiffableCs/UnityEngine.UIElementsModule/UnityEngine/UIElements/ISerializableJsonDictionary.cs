namespace UnityEngine.UIElements;

[Token(Token = "0x200026E")]
internal interface ISerializableJsonDictionary
{

	[Token(Token = "0x600111D")]
	public bool ContainsKey(string key) { }

	[Token(Token = "0x600111B")]
	public T Get(string key) { }

	[Token(Token = "0x600111C")]
	public void Overwrite(object obj, string key) { }

	[Token(Token = "0x600111A")]
	public void Set(string key, T value) { }

}

