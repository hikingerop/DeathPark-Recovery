namespace Unity.Properties;

[Token(Token = "0x2000029")]
public interface IIndexedProperties
{

	[Token(Token = "0x600009B")]
	public bool TryGetProperty(ref TContainer container, int index, out IProperty<TContainer>& property) { }

}

