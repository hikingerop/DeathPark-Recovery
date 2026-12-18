namespace UnityEngine.Purchasing;

[Token(Token = "0x2000078")]
internal class UIFakeStoreWindow : MonoBehaviour
{
	[Token(Token = "0x4000178")]
	private const float k_MenuScreenRatio = 0.6; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400016C")]
	private string m_QueryText; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400016D")]
	private string m_OkText; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400016E")]
	private string m_CancelText; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400016F")]
	private string m_LastSelectedOptionText; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000170")]
	private Action m_OnOk; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000171")]
	private Action m_OnCancel; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000172")]
	private Action<Int32> m_OnDropdown; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000173")]
	private bool m_CancelEnabled; //Field offset: 0x58
	[FieldOffset(Offset = "0x59")]
	[Token(Token = "0x4000174")]
	private bool m_DropdownEnabled; //Field offset: 0x59
	[FieldOffset(Offset = "0x5A")]
	[Token(Token = "0x4000175")]
	private bool m_DoDropdown; //Field offset: 0x5A
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000176")]
	private readonly UIFakeStoreDropdown m_Dropdown; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000177")]
	private Vector2 scrollPosition; //Field offset: 0x68

	[Address(RVA = "0x18C95D0", Offset = "0x18C95D0", Length = "0x60")]
	[Token(Token = "0x6000218")]
	public UIFakeStoreWindow() { }

	[Address(RVA = "0x18C8750", Offset = "0x18C8750", Length = "0x24")]
	[Token(Token = "0x6000217")]
	internal void AssignCallbacks(Action onOk, Action onCancel, Action<Int32> onDropdown) { }

	[Address(RVA = "0x18C8524", Offset = "0x18C8524", Length = "0xEC")]
	[Token(Token = "0x6000215")]
	internal void ConfigureDropdownOptions(List<String> options) { }

	[Address(RVA = "0x18C8518", Offset = "0x18C8518", Length = "0xC")]
	[Token(Token = "0x6000214")]
	internal void ConfigureMainDialogText(string queryText, string okText, string cancelText) { }

	[Address(RVA = "0x18C9194", Offset = "0x18C9194", Length = "0x74")]
	[Token(Token = "0x600020F")]
	private Rect CreateCenteredWindowRect() { }

	[Address(RVA = "0x18C954C", Offset = "0x18C954C", Length = "0xC")]
	[Token(Token = "0x6000211")]
	private void DoDropDown() { }

	[Address(RVA = "0x18C9208", Offset = "0x18C9208", Length = "0x344")]
	[Token(Token = "0x6000210")]
	private void DoMainGUI(int windowID) { }

	[Address(RVA = "0x18C9574", Offset = "0x18C9574", Length = "0x1C")]
	[Token(Token = "0x6000213")]
	private void OnCancelClicked() { }

	[Address(RVA = "0x18C9590", Offset = "0x18C9590", Length = "0x40")]
	[Token(Token = "0x6000216")]
	private void OnDropdown(int index, string selectionText) { }

	[Address(RVA = "0x18C9018", Offset = "0x18C9018", Length = "0x17C")]
	[Token(Token = "0x600020E")]
	private void OnGUI() { }

	[Address(RVA = "0x18C9558", Offset = "0x18C9558", Length = "0x1C")]
	[Token(Token = "0x6000212")]
	private void OnOkClicked() { }

}

