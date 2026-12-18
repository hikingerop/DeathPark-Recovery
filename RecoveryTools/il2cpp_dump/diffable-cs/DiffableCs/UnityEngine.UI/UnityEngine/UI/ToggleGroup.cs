namespace UnityEngine.UI;

[AddComponentMenu("UI/Toggle Group", 31)]
[DisallowMultipleComponent]
[Token(Token = "0x2000078")]
public class ToggleGroup : UIBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000079")]
	private sealed class <>c
	{
		[Token(Token = "0x4000259")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400025A")]
		public static Predicate<Toggle> <>9__13_0; //Field offset: 0x8
		[Token(Token = "0x400025B")]
		public static Func<Toggle, Boolean> <>9__14_0; //Field offset: 0x10

		[Address(RVA = "0x1CFC414", Offset = "0x1CFC414", Length = "0x5C")]
		[Token(Token = "0x60004FC")]
		private static <>c() { }

		[Address(RVA = "0x1CFC470", Offset = "0x1CFC470", Length = "0x8")]
		[Token(Token = "0x60004FD")]
		public <>c() { }

		[Address(RVA = "0x1CFC48C", Offset = "0x1CFC48C", Length = "0x14")]
		[Token(Token = "0x60004FF")]
		internal bool <ActiveToggles>b__14_0(Toggle x) { }

		[Address(RVA = "0x1CFC478", Offset = "0x1CFC478", Length = "0x14")]
		[Token(Token = "0x60004FE")]
		internal bool <AnyTogglesOn>b__13_0(Toggle x) { }

	}

	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000257")]
	private bool m_AllowSwitchOff; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000258")]
	protected List<Toggle> m_Toggles; //Field offset: 0x28

	[Token(Token = "0x17000150")]
	public bool allowSwitchOff
	{
		[Address(RVA = "0x1CFBF78", Offset = "0x1CFBF78", Length = "0x8")]
		[Token(Token = "0x60004EE")]
		 get { } //Length: 8
		[Address(RVA = "0x1CFBF80", Offset = "0x1CFBF80", Length = "0x8")]
		[Token(Token = "0x60004EF")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CFBF88", Offset = "0x1CFBF88", Length = "0x7C")]
	[Token(Token = "0x60004F0")]
	protected ToggleGroup() { }

	[Address(RVA = "0x1CFC184", Offset = "0x1CFC184", Length = "0xF4")]
	[Token(Token = "0x60004F9")]
	public IEnumerable<Toggle> ActiveToggles() { }

	[Address(RVA = "0x1CFBDB4", Offset = "0x1CFBDB4", Length = "0x140")]
	[Token(Token = "0x60004F8")]
	public bool AnyTogglesOn() { }

	[Address(RVA = "0x1CFB498", Offset = "0x1CFB498", Length = "0x3C0")]
	[Token(Token = "0x60004F7")]
	public void EnsureValidState() { }

	[Address(RVA = "0x1CFBF78", Offset = "0x1CFBF78", Length = "0x8")]
	[Token(Token = "0x60004EE")]
	public bool get_allowSwitchOff() { }

	[Address(RVA = "0x1CFC278", Offset = "0x1CFC278", Length = "0x94")]
	[Token(Token = "0x60004FA")]
	public Toggle GetFirstActiveToggle() { }

	[Address(RVA = "0x1CFBC58", Offset = "0x1CFBC58", Length = "0x144")]
	[Token(Token = "0x60004F4")]
	public void NotifyToggleOn(Toggle toggle, bool sendCallback = true) { }

	[Address(RVA = "0x1CFC020", Offset = "0x1CFC020", Length = "0x1C")]
	[Token(Token = "0x60004F2")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CFBBC8", Offset = "0x1CFBBC8", Length = "0x90")]
	[Token(Token = "0x60004F6")]
	public void RegisterToggle(Toggle toggle) { }

	[Address(RVA = "0x1CFBF80", Offset = "0x1CFBF80", Length = "0x8")]
	[Token(Token = "0x60004EF")]
	public void set_allowSwitchOff(bool value) { }

	[Address(RVA = "0x1CFC30C", Offset = "0x1CFC30C", Length = "0x108")]
	[Token(Token = "0x60004FB")]
	public void SetAllTogglesOff(bool sendCallback = true) { }

	[Address(RVA = "0x1CFC004", Offset = "0x1CFC004", Length = "0x1C")]
	[Token(Token = "0x60004F1")]
	protected virtual void Start() { }

	[Address(RVA = "0x1CFBB38", Offset = "0x1CFBB38", Length = "0x90")]
	[Token(Token = "0x60004F5")]
	public void UnregisterToggle(Toggle toggle) { }

	[Address(RVA = "0x1CFC03C", Offset = "0x1CFC03C", Length = "0x148")]
	[Token(Token = "0x60004F3")]
	private void ValidateToggleIsInGroup(Toggle toggle) { }

}

