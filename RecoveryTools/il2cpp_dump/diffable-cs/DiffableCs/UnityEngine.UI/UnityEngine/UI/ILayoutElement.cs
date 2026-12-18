namespace UnityEngine.UI;

[Token(Token = "0x2000048")]
public interface ILayoutElement
{

	[Token(Token = "0x170000BB")]
	public float flexibleHeight
	{
		[Token(Token = "0x60002B8")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000B8")]
	public float flexibleWidth
	{
		[Token(Token = "0x60002B5")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000BC")]
	public int layoutPriority
	{
		[Token(Token = "0x60002B9")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000B9")]
	public float minHeight
	{
		[Token(Token = "0x60002B6")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000B6")]
	public float minWidth
	{
		[Token(Token = "0x60002B3")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000BA")]
	public float preferredHeight
	{
		[Token(Token = "0x60002B7")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000B7")]
	public float preferredWidth
	{
		[Token(Token = "0x60002B4")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60002B1")]
	public void CalculateLayoutInputHorizontal() { }

	[Token(Token = "0x60002B2")]
	public void CalculateLayoutInputVertical() { }

	[Token(Token = "0x60002B8")]
	public float get_flexibleHeight() { }

	[Token(Token = "0x60002B5")]
	public float get_flexibleWidth() { }

	[Token(Token = "0x60002B9")]
	public int get_layoutPriority() { }

	[Token(Token = "0x60002B6")]
	public float get_minHeight() { }

	[Token(Token = "0x60002B3")]
	public float get_minWidth() { }

	[Token(Token = "0x60002B7")]
	public float get_preferredHeight() { }

	[Token(Token = "0x60002B4")]
	public float get_preferredWidth() { }

}

