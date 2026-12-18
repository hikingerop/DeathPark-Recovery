namespace Unity.Properties;

[Token(Token = "0x200002A")]
public interface INamedProperties
{

	[Token(Token = "0x600009C")]
	public bool TryGetProperty(ref TContainer container, string name, out IProperty<TContainer>& property) { }

}

