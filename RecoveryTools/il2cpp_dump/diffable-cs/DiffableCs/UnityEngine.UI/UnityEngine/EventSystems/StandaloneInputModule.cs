namespace UnityEngine.EventSystems;

[AddComponentMenu("Event/Standalone Input Module")]
[Token(Token = "0x20000BF")]
public class StandaloneInputModule : PointerInputModule
{
	[Obsolete("Mode is no longer needed on input module as it handles both mouse and keyboard simultaneously.", False)]
	[Token(Token = "0x20000C0")]
	internal enum InputMode
	{
		Mouse = 0,
		Buttons = 1,
	}

	[Token(Token = "0x4000330")]
	private const float doubleClickTime = 0.3; //Field offset: 0x0
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000329")]
	private float m_PrevActionTime; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x400032A")]
	private Vector2 m_LastMoveVector; //Field offset: 0x6C
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x400032B")]
	private int m_ConsecutiveMoveCount; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400032C")]
	private Vector2 m_LastMousePosition; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400032D")]
	private Vector2 m_MousePosition; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400032E")]
	private GameObject m_CurrentFocusedGameObject; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400032F")]
	private readonly Dictionary<Int32, PointerEventData> m_InputPointerEvents; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	[Token(Token = "0x4000331")]
	private string m_HorizontalAxis; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	[Token(Token = "0x4000332")]
	private string m_VerticalAxis; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	[Token(Token = "0x4000333")]
	private string m_SubmitButton; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	[Token(Token = "0x4000334")]
	private string m_CancelButton; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	[Token(Token = "0x4000335")]
	private float m_InputActionsPerSecond; //Field offset: 0xB8
	[FieldOffset(Offset = "0xBC")]
	[SerializeField]
	[Token(Token = "0x4000336")]
	private float m_RepeatDelay; //Field offset: 0xBC
	[FieldOffset(Offset = "0xC0")]
	[FormerlySerializedAs("m_AllowActivationOnMobileDevice")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000337")]
	private bool m_ForceModuleActive; //Field offset: 0xC0

	[Obsolete("allowActivationOnMobileDevice has been deprecated. Use forceModuleActive instead (UnityUpgradable) -> forceModuleActive")]
	[Token(Token = "0x170001E5")]
	public bool allowActivationOnMobileDevice
	{
		[Address(RVA = "0x1D0AFA8", Offset = "0x1D0AFA8", Length = "0x8")]
		[Token(Token = "0x6000710")]
		 get { } //Length: 8
		[Address(RVA = "0x1D0AFB0", Offset = "0x1D0AFB0", Length = "0x8")]
		[Token(Token = "0x6000711")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001EC")]
	public string cancelButton
	{
		[Address(RVA = "0x1D0B018", Offset = "0x1D0B018", Length = "0x8")]
		[Token(Token = "0x600071E")]
		 get { } //Length: 8
		[Address(RVA = "0x1D0B020", Offset = "0x1D0B020", Length = "0x8")]
		[Token(Token = "0x600071F")]
		 set { } //Length: 8
	}

	[Obsolete("forceModuleActive has been deprecated. There is no need to force the module awake as StandaloneInputModule works for all platforms")]
	[Token(Token = "0x170001E6")]
	public bool forceModuleActive
	{
		[Address(RVA = "0x1D0AFB8", Offset = "0x1D0AFB8", Length = "0x8")]
		[Token(Token = "0x6000712")]
		 get { } //Length: 8
		[Address(RVA = "0x1D0AFC0", Offset = "0x1D0AFC0", Length = "0x8")]
		[Token(Token = "0x6000713")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001E9")]
	public string horizontalAxis
	{
		[Address(RVA = "0x1D0AFE8", Offset = "0x1D0AFE8", Length = "0x8")]
		[Token(Token = "0x6000718")]
		 get { } //Length: 8
		[Address(RVA = "0x1D0AFF0", Offset = "0x1D0AFF0", Length = "0x8")]
		[Token(Token = "0x6000719")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001E7")]
	public float inputActionsPerSecond
	{
		[Address(RVA = "0x1D0AFC8", Offset = "0x1D0AFC8", Length = "0x8")]
		[Token(Token = "0x6000714")]
		 get { } //Length: 8
		[Address(RVA = "0x1D0AFD0", Offset = "0x1D0AFD0", Length = "0x8")]
		[Token(Token = "0x6000715")]
		 set { } //Length: 8
	}

	[Obsolete("Mode is no longer needed on input module as it handles both mouse and keyboard simultaneously.", False)]
	[Token(Token = "0x170001E4")]
	public InputMode inputMode
	{
		[Address(RVA = "0x1D0AFA0", Offset = "0x1D0AFA0", Length = "0x8")]
		[Token(Token = "0x600070F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001E8")]
	public float repeatDelay
	{
		[Address(RVA = "0x1D0AFD8", Offset = "0x1D0AFD8", Length = "0x8")]
		[Token(Token = "0x6000716")]
		 get { } //Length: 8
		[Address(RVA = "0x1D0AFE0", Offset = "0x1D0AFE0", Length = "0x8")]
		[Token(Token = "0x6000717")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001EB")]
	public string submitButton
	{
		[Address(RVA = "0x1D0B008", Offset = "0x1D0B008", Length = "0x8")]
		[Token(Token = "0x600071C")]
		 get { } //Length: 8
		[Address(RVA = "0x1D0B010", Offset = "0x1D0B010", Length = "0x8")]
		[Token(Token = "0x600071D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001EA")]
	public string verticalAxis
	{
		[Address(RVA = "0x1D0AFF8", Offset = "0x1D0AFF8", Length = "0x8")]
		[Token(Token = "0x600071A")]
		 get { } //Length: 8
		[Address(RVA = "0x1D0B000", Offset = "0x1D0B000", Length = "0x8")]
		[Token(Token = "0x600071B")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1D0AEA4", Offset = "0x1D0AEA4", Length = "0xFC")]
	[Token(Token = "0x600070E")]
	protected StandaloneInputModule() { }

	[Address(RVA = "0x1D0BBC4", Offset = "0x1D0BBC4", Length = "0x100")]
	[Token(Token = "0x6000725")]
	public virtual void ActivateModule() { }

	[Address(RVA = "0x1D0BCC4", Offset = "0x1D0BCC4", Length = "0x4")]
	[Token(Token = "0x6000726")]
	public virtual void DeactivateModule() { }

	[Address(RVA = "0x1D0CF24", Offset = "0x1D0CF24", Length = "0x8")]
	[Obsolete("This method is no longer checked, overriding it with return true does nothing!")]
	[Token(Token = "0x600072E")]
	protected override bool ForceAutoSelect() { }

	[Address(RVA = "0x1D0AFA8", Offset = "0x1D0AFA8", Length = "0x8")]
	[Token(Token = "0x6000710")]
	public bool get_allowActivationOnMobileDevice() { }

	[Address(RVA = "0x1D0B018", Offset = "0x1D0B018", Length = "0x8")]
	[Token(Token = "0x600071E")]
	public string get_cancelButton() { }

	[Address(RVA = "0x1D0AFB8", Offset = "0x1D0AFB8", Length = "0x8")]
	[Token(Token = "0x6000712")]
	public bool get_forceModuleActive() { }

	[Address(RVA = "0x1D0AFE8", Offset = "0x1D0AFE8", Length = "0x8")]
	[Token(Token = "0x6000718")]
	public string get_horizontalAxis() { }

	[Address(RVA = "0x1D0AFC8", Offset = "0x1D0AFC8", Length = "0x8")]
	[Token(Token = "0x6000714")]
	public float get_inputActionsPerSecond() { }

	[Address(RVA = "0x1D0AFA0", Offset = "0x1D0AFA0", Length = "0x8")]
	[Token(Token = "0x600070F")]
	public InputMode get_inputMode() { }

	[Address(RVA = "0x1D0AFD8", Offset = "0x1D0AFD8", Length = "0x8")]
	[Token(Token = "0x6000716")]
	public float get_repeatDelay() { }

	[Address(RVA = "0x1D0B008", Offset = "0x1D0B008", Length = "0x8")]
	[Token(Token = "0x600071C")]
	public string get_submitButton() { }

	[Address(RVA = "0x1D0AFF8", Offset = "0x1D0AFF8", Length = "0x8")]
	[Token(Token = "0x600071A")]
	public string get_verticalAxis() { }

	[Address(RVA = "0x1D0D2CC", Offset = "0x1D0D2CC", Length = "0x8")]
	[Token(Token = "0x6000732")]
	protected GameObject GetCurrentFocusedGameObject() { }

	[Address(RVA = "0x1D0CB70", Offset = "0x1D0CB70", Length = "0x10C")]
	[Token(Token = "0x600072B")]
	private Vector2 GetRawMoveVector() { }

	[Address(RVA = "0x1D0BCC8", Offset = "0x1D0BCC8", Length = "0xA4")]
	[Token(Token = "0x6000727")]
	public virtual void Process() { }

	[Address(RVA = "0x1D0CC7C", Offset = "0x1D0CC7C", Length = "0x2A8")]
	[Token(Token = "0x600072F")]
	protected void ProcessMouseEvent(int id) { }

	[Address(RVA = "0x1D0C018", Offset = "0x1D0C018", Length = "0x8")]
	[Token(Token = "0x600072D")]
	protected void ProcessMouseEvent() { }

	[Address(RVA = "0x1D0CF2C", Offset = "0x1D0CF2C", Length = "0x3A0")]
	[Token(Token = "0x6000731")]
	protected void ProcessMousePress(MouseButtonEventData data) { }

	[Address(RVA = "0x1D0BEB4", Offset = "0x1D0BEB4", Length = "0x164")]
	[Token(Token = "0x6000728")]
	private bool ProcessTouchEvents() { }

	[Address(RVA = "0x1D0C498", Offset = "0x1D0C498", Length = "0x6D8")]
	[Token(Token = "0x6000729")]
	protected void ProcessTouchPress(PointerEventData pointerEvent, bool pressed, bool released) { }

	[Address(RVA = "0x1D0B5FC", Offset = "0x1D0B5FC", Length = "0x39C")]
	[Token(Token = "0x6000723")]
	private void ReleaseMouse(PointerEventData pointerEvent, GameObject currentOverGo) { }

	[Address(RVA = "0x1D0B088", Offset = "0x1D0B088", Length = "0x574")]
	[Token(Token = "0x6000722")]
	private void ReleasePointerDrags() { }

	[Address(RVA = "0x1D0C020", Offset = "0x1D0C020", Length = "0x264")]
	[Token(Token = "0x600072C")]
	protected bool SendMoveEventToSelectedObject() { }

	[Address(RVA = "0x1D0C284", Offset = "0x1D0C284", Length = "0x214")]
	[Token(Token = "0x600072A")]
	protected bool SendSubmitEventToSelectedObject() { }

	[Address(RVA = "0x1D0BD6C", Offset = "0x1D0BD6C", Length = "0x148")]
	[Token(Token = "0x6000730")]
	protected bool SendUpdateEventToSelectedObject() { }

	[Address(RVA = "0x1D0AFB0", Offset = "0x1D0AFB0", Length = "0x8")]
	[Token(Token = "0x6000711")]
	public void set_allowActivationOnMobileDevice(bool value) { }

	[Address(RVA = "0x1D0B020", Offset = "0x1D0B020", Length = "0x8")]
	[Token(Token = "0x600071F")]
	public void set_cancelButton(string value) { }

	[Address(RVA = "0x1D0AFC0", Offset = "0x1D0AFC0", Length = "0x8")]
	[Token(Token = "0x6000713")]
	public void set_forceModuleActive(bool value) { }

	[Address(RVA = "0x1D0AFF0", Offset = "0x1D0AFF0", Length = "0x8")]
	[Token(Token = "0x6000719")]
	public void set_horizontalAxis(string value) { }

	[Address(RVA = "0x1D0AFD0", Offset = "0x1D0AFD0", Length = "0x8")]
	[Token(Token = "0x6000715")]
	public void set_inputActionsPerSecond(float value) { }

	[Address(RVA = "0x1D0AFE0", Offset = "0x1D0AFE0", Length = "0x8")]
	[Token(Token = "0x6000717")]
	public void set_repeatDelay(float value) { }

	[Address(RVA = "0x1D0B010", Offset = "0x1D0B010", Length = "0x8")]
	[Token(Token = "0x600071D")]
	public void set_submitButton(string value) { }

	[Address(RVA = "0x1D0B000", Offset = "0x1D0B000", Length = "0x8")]
	[Token(Token = "0x600071B")]
	public void set_verticalAxis(string value) { }

	[Address(RVA = "0x1D0B998", Offset = "0x1D0B998", Length = "0x22C")]
	[Token(Token = "0x6000724")]
	public virtual bool ShouldActivateModule() { }

	[Address(RVA = "0x1D0B028", Offset = "0x1D0B028", Length = "0x8")]
	[Token(Token = "0x6000720")]
	private bool ShouldIgnoreEventsOnNoFocus() { }

	[Address(RVA = "0x1D0B030", Offset = "0x1D0B030", Length = "0x58")]
	[Token(Token = "0x6000721")]
	public virtual void UpdateModule() { }

}

