namespace UnityEngine.UI;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Obsolete("Not supported anymore.", True)]
[Token(Token = "0x200002C")]
public interface IMask
{

	[Token(Token = "0x17000066")]
	public RectTransform rectTransform
	{
		[Token(Token = "0x600018A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000189")]
	public bool Enabled() { }

	[Token(Token = "0x600018A")]
	public RectTransform get_rectTransform() { }

}

