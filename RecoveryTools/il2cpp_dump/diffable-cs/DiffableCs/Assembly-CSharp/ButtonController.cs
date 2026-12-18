//Type is in global namespace

[Token(Token = "0x200015A")]
public class ButtonController : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005BF")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x40005C0")]
	private bool _visibleApply; //Field offset: 0x21
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005C1")]
	private HandButton _handButton; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005C2")]
	private HideButton _hideButton; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005C3")]
	private ChangeLevelButton _changeLevelButton; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40005C4")]
	private SitDownButton _sitdownButton; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40005C5")]
	private SaveButton _saveButton; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40005C6")]
	private HintButton _hintButton; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40005C7")]
	private AttackButton _attackButton; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40005C8")]
	private CancelAttackButton _cancelAttackButton; //Field offset: 0x60

	[Token(Token = "0x17000125")]
	private bool IsAttack
	{
		[Address(RVA = "0xE46C3C", Offset = "0xE46C3C", Length = "0x94")]
		[Token(Token = "0x6000684")]
		private get { } //Length: 148
	}

	[Address(RVA = "0xE48670", Offset = "0xE48670", Length = "0x8")]
	[Token(Token = "0x6000695")]
	public ButtonController() { }

	[Address(RVA = "0xE46C3C", Offset = "0xE46C3C", Length = "0x94")]
	[Token(Token = "0x6000684")]
	private bool get_IsAttack() { }

	[Address(RVA = "0xE48668", Offset = "0xE48668", Length = "0x8")]
	[Token(Token = "0x6000694")]
	private void OffVisiblePressKeyApply() { }

	[Address(RVA = "0xE46F40", Offset = "0xE46F40", Length = "0xC")]
	[Token(Token = "0x6000686")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE476E4", Offset = "0xE476E4", Length = "0x7B8")]
	[Token(Token = "0x6000688")]
	private void OnDisable() { }

	[Address(RVA = "0xE46F4C", Offset = "0xE46F4C", Length = "0x798")]
	[Token(Token = "0x6000687")]
	private void OnEnable() { }

	[Address(RVA = "0xE48480", Offset = "0xE48480", Length = "0x14")]
	[Token(Token = "0x6000690")]
	private void OnShowHint() { }

	[Address(RVA = "0xE4865C", Offset = "0xE4865C", Length = "0xC")]
	[Token(Token = "0x6000693")]
	private void OnVisiblePressKeyApply(InteractWithInventoryItem item) { }

	[Address(RVA = "0xE482EC", Offset = "0xE482EC", Length = "0xA4")]
	[Token(Token = "0x600068E")]
	private void SetLockAttackButton(bool isLock) { }

	[Address(RVA = "0xE48288", Offset = "0xE48288", Length = "0x64")]
	[Token(Token = "0x600068D")]
	private void SetVisibleAttackButton(bool isActive) { }

	[Address(RVA = "0xE481C0", Offset = "0xE481C0", Length = "0x64")]
	[Token(Token = "0x600068B")]
	private void SetVisibleChangeLevelButton(bool isActive) { }

	[Address(RVA = "0xE47F00", Offset = "0xE47F00", Length = "0x25C")]
	[Token(Token = "0x6000692")]
	private void SetVisibleCircle() { }

	[Address(RVA = "0xE47E9C", Offset = "0xE47E9C", Length = "0x64")]
	[Token(Token = "0x6000689")]
	private void SetVisibleHandButton(bool isActive) { }

	[Address(RVA = "0xE4815C", Offset = "0xE4815C", Length = "0x64")]
	[Token(Token = "0x600068A")]
	private void SetVisibleHideButton(bool isActive) { }

	[Address(RVA = "0xE48224", Offset = "0xE48224", Length = "0x64")]
	[Token(Token = "0x600068C")]
	private void SetVisibleSaveButton(bool isActive) { }

	[Address(RVA = "0xE46CD0", Offset = "0xE46CD0", Length = "0x270")]
	[Token(Token = "0x6000685")]
	private void Start() { }

	[Address(RVA = "0xE48584", Offset = "0xE48584", Length = "0xD8")]
	[Token(Token = "0x6000691")]
	private void UpdateHintButton() { }

	[Address(RVA = "0xE48390", Offset = "0xE48390", Length = "0x14")]
	[Token(Token = "0x600068F")]
	private void UpdateSitdownButton() { }

}

