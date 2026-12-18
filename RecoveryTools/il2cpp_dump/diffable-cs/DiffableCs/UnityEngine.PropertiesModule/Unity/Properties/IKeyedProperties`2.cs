namespace Unity.Properties;

[Token(Token = "0x200002B")]
public interface IKeyedProperties
{

	[Token(Token = "0x600009D")]
	public bool TryGetProperty(ref TContainer container, TKey key, out IProperty<TContainer>& property) { }

}

