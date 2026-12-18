namespace UnityEngine.UIElements;

[Token(Token = "0x2000269")]
internal class DefaultGroupManager : IGroupManager
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400097A")]
	private List<IGroupBoxOption> m_GroupOptions; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400097B")]
	private IGroupBoxOption m_SelectedOption; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400097C")]
	private IGroupBox m_GroupBox; //Field offset: 0x20

	[Address(RVA = "0x1C9DA9C", Offset = "0x1C9DA9C", Length = "0x7C")]
	[Token(Token = "0x60010ED")]
	public DefaultGroupManager() { }

	[Address(RVA = "0x1C9DF24", Offset = "0x1C9DF24", Length = "0x8")]
	[Token(Token = "0x60010E9")]
	public override void Init(IGroupBox groupBox) { }

	[Address(RVA = "0x1C9DF2C", Offset = "0x1C9DF2C", Length = "0x24C")]
	[Token(Token = "0x60010EA")]
	public override void OnOptionSelectionChanged(IGroupBoxOption selectedOption) { }

	[Address(RVA = "0x1C9E178", Offset = "0x1C9E178", Length = "0x108")]
	[Token(Token = "0x60010EB")]
	public override void RegisterOption(IGroupBoxOption option) { }

	[Address(RVA = "0x1C9E280", Offset = "0x1C9E280", Length = "0xD4")]
	[Token(Token = "0x60010EC")]
	public override void UnregisterOption(IGroupBoxOption option) { }

}

