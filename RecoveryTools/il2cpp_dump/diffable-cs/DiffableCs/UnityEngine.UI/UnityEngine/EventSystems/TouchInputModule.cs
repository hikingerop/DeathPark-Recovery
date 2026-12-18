namespace UnityEngine.EventSystems;

[AddComponentMenu("Event/Touch Input Module")]
[Obsolete("TouchInputModule is no longer required as Touch input is now handled in StandaloneInputModule.")]
[Token(Token = "0x20000C1")]
public class TouchInputModule : PointerInputModule
{
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400033B")]
	private Vector2 m_LastMousePosition; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400033C")]
	private Vector2 m_MousePosition; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400033D")]
	private PointerEventData m_InputPointerEvent; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[FormerlySerializedAs("m_AllowActivationOnStandalone")]
	[SerializeField]
	[Token(Token = "0x400033E")]
	private bool m_ForceModuleActive; //Field offset: 0x80

	[Obsolete("allowActivationOnStandalone has been deprecated. Use forceModuleActive instead (UnityUpgradable) -> forceModuleActive")]
	[Token(Token = "0x170001ED")]
	public bool allowActivationOnStandalone
	{
		[Address(RVA = "0x1D0D2D8", Offset = "0x1D0D2D8", Length = "0x8")]
		[Token(Token = "0x6000734")]
		 get { } //Length: 8
		[Address(RVA = "0x1D0D2E0", Offset = "0x1D0D2E0", Length = "0x8")]
		[Token(Token = "0x6000735")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001EE")]
	public bool forceModuleActive
	{
		[Address(RVA = "0x1D0D2E8", Offset = "0x1D0D2E8", Length = "0x8")]
		[Token(Token = "0x6000736")]
		 get { } //Length: 8
		[Address(RVA = "0x1D0D2F0", Offset = "0x1D0D2F0", Length = "0x8")]
		[Token(Token = "0x6000737")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1D0D2D4", Offset = "0x1D0D2D4", Length = "0x4")]
	[Token(Token = "0x6000733")]
	protected TouchInputModule() { }

	[Address(RVA = "0x1D0DE84", Offset = "0x1D0DE84", Length = "0x4")]
	[Token(Token = "0x6000740")]
	public virtual void DeactivateModule() { }

	[Address(RVA = "0x1D0D584", Offset = "0x1D0D584", Length = "0x12C")]
	[Token(Token = "0x600073D")]
	private void FakeTouches() { }

	[Address(RVA = "0x1D0D2D8", Offset = "0x1D0D2D8", Length = "0x8")]
	[Token(Token = "0x6000734")]
	public bool get_allowActivationOnStandalone() { }

	[Address(RVA = "0x1D0D2E8", Offset = "0x1D0D2E8", Length = "0x8")]
	[Token(Token = "0x6000736")]
	public bool get_forceModuleActive() { }

	[Address(RVA = "0x1D0D448", Offset = "0x1D0D448", Length = "0x38")]
	[Token(Token = "0x6000739")]
	public virtual bool IsModuleSupported() { }

	[Address(RVA = "0x1D0D55C", Offset = "0x1D0D55C", Length = "0x28")]
	[Token(Token = "0x600073C")]
	public virtual void Process() { }

	[Address(RVA = "0x1D0D6B0", Offset = "0x1D0D6B0", Length = "0x144")]
	[Token(Token = "0x600073E")]
	private void ProcessTouchEvents() { }

	[Address(RVA = "0x1D0D7F4", Offset = "0x1D0D7F4", Length = "0x690")]
	[Token(Token = "0x600073F")]
	protected void ProcessTouchPress(PointerEventData pointerEvent, bool pressed, bool released) { }

	[Address(RVA = "0x1D0D2E0", Offset = "0x1D0D2E0", Length = "0x8")]
	[Token(Token = "0x6000735")]
	public void set_allowActivationOnStandalone(bool value) { }

	[Address(RVA = "0x1D0D2F0", Offset = "0x1D0D2F0", Length = "0x8")]
	[Token(Token = "0x6000737")]
	public void set_forceModuleActive(bool value) { }

	[Address(RVA = "0x1D0D480", Offset = "0x1D0D480", Length = "0xAC")]
	[Token(Token = "0x600073A")]
	public virtual bool ShouldActivateModule() { }

	[Address(RVA = "0x1D0DE88", Offset = "0x1D0DE88", Length = "0x2B4")]
	[Token(Token = "0x6000741")]
	public virtual string ToString() { }

	[Address(RVA = "0x1D0D2F8", Offset = "0x1D0D2F8", Length = "0x150")]
	[Token(Token = "0x6000738")]
	public virtual void UpdateModule() { }

	[Address(RVA = "0x1D0D52C", Offset = "0x1D0D52C", Length = "0x30")]
	[Token(Token = "0x600073B")]
	private bool UseFakeInput() { }

}

