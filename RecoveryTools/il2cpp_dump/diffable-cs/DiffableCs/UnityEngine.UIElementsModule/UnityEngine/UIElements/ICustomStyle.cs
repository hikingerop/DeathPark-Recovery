namespace UnityEngine.UIElements;

[Token(Token = "0x20002D1")]
public interface ICustomStyle
{

	[Token(Token = "0x600142A")]
	public bool TryGetValue(CustomStyleProperty<Single> property, out float value) { }

	[Token(Token = "0x600142B")]
	public bool TryGetValue(CustomStyleProperty<Int32> property, out int value) { }

	[Token(Token = "0x600142C")]
	public bool TryGetValue(CustomStyleProperty<Color> property, out Color value) { }

	[Token(Token = "0x600142D")]
	public bool TryGetValue(CustomStyleProperty<Texture2D> property, out Texture2D value) { }

	[Token(Token = "0x600142E")]
	public bool TryGetValue(CustomStyleProperty<Sprite> property, out Sprite value) { }

	[Token(Token = "0x600142F")]
	public bool TryGetValue(CustomStyleProperty<VectorImage> property, out VectorImage value) { }

	[Token(Token = "0x6001430")]
	public bool TryGetValue(CustomStyleProperty<String> property, out string value) { }

}

