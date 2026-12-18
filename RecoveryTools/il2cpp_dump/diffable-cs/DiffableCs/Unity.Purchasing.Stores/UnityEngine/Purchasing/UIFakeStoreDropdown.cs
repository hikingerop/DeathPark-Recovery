namespace UnityEngine.Purchasing;

[Token(Token = "0x2000077")]
internal class UIFakeStoreDropdown
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000169")]
	private List<String> m_Options; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400016A")]
	private Action<Int32, String> m_OnDropdown; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400016B")]
	private Vector2 scrollPosition; //Field offset: 0x20

	[Address(RVA = "0x18C9010", Offset = "0x18C9010", Length = "0x8")]
	[Token(Token = "0x600020D")]
	public UIFakeStoreDropdown() { }

	[Address(RVA = "0x18C8C38", Offset = "0x18C8C38", Length = "0x2C8")]
	[Token(Token = "0x6000209")]
	public void DoPopup(int windowID) { }

	[Address(RVA = "0x18C8F00", Offset = "0x18C8F00", Length = "0x8C")]
	[Token(Token = "0x600020A")]
	private void OnOptionSelected(int optionIndex) { }

	[Address(RVA = "0x18C8F8C", Offset = "0x18C8F8C", Length = "0x7C")]
	[Token(Token = "0x600020B")]
	internal void SetOptions(List<String> options) { }

	[Address(RVA = "0x18C9008", Offset = "0x18C9008", Length = "0x8")]
	[Token(Token = "0x600020C")]
	internal void SetSelectionAction(Action<Int32, String> onDropdown) { }

}

