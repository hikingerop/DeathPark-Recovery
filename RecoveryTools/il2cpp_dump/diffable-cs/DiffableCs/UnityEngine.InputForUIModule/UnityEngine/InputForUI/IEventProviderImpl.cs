namespace UnityEngine.InputForUI;

[Token(Token = "0x2000022")]
internal interface IEventProviderImpl
{

	[Token(Token = "0x600007E")]
	public void Initialize() { }

	[Token(Token = "0x6000081")]
	public void OnFocusChanged(bool focus) { }

	[Token(Token = "0x600007F")]
	public void Shutdown() { }

	[Token(Token = "0x6000080")]
	public void Update() { }

}

