namespace UnityEngine.UIElements;

[Token(Token = "0x2000268")]
internal interface IGroupManager
{

	[Token(Token = "0x60010E5")]
	public void Init(IGroupBox groupBox) { }

	[Token(Token = "0x60010E6")]
	public void OnOptionSelectionChanged(IGroupBoxOption selectedOption) { }

	[Token(Token = "0x60010E7")]
	public void RegisterOption(IGroupBoxOption option) { }

	[Token(Token = "0x60010E8")]
	public void UnregisterOption(IGroupBoxOption option) { }

}

