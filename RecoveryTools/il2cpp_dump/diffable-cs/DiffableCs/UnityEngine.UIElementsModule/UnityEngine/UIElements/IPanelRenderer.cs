namespace UnityEngine.UIElements;

[Token(Token = "0x20002B3")]
internal interface IPanelRenderer
{

	[Token(Token = "0x17000394")]
	public bool forceGammaRendering
	{
		[Token(Token = "0x60012C8")]
		 get { } //Length: 0
		[Token(Token = "0x60012C9")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000395")]
	public uint vertexBudget
	{
		[Token(Token = "0x60012CA")]
		 get { } //Length: 0
		[Token(Token = "0x60012CB")]
		 set { } //Length: 0
	}

	[Token(Token = "0x60012C8")]
	public bool get_forceGammaRendering() { }

	[Token(Token = "0x60012CA")]
	public uint get_vertexBudget() { }

	[Token(Token = "0x60012CD")]
	public void Render() { }

	[Token(Token = "0x60012CC")]
	public void Reset() { }

	[Token(Token = "0x60012C9")]
	public void set_forceGammaRendering(bool value) { }

	[Token(Token = "0x60012CB")]
	public void set_vertexBudget(uint value) { }

}

