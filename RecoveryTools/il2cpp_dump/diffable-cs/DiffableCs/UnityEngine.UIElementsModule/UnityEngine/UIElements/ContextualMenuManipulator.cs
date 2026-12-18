namespace UnityEngine.UIElements;

[Token(Token = "0x200006F")]
public class ContextualMenuManipulator : PointerManipulator
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000214")]
	private Action<ContextualMenuPopulateEvent> m_MenuBuilder; //Field offset: 0x28

	[Address(RVA = "0x1B4909C", Offset = "0x1B4909C", Length = "0xA8")]
	[Token(Token = "0x60003F4")]
	public ContextualMenuManipulator(Action<ContextualMenuPopulateEvent> menuBuilder) { }

	[Address(RVA = "0x1B49A84", Offset = "0x1B49A84", Length = "0x90")]
	[Token(Token = "0x60003FF")]
	private void DoDisplayMenu(EventBase evt) { }

	[Address(RVA = "0x1B49144", Offset = "0x1B49144", Length = "0x50")]
	[Token(Token = "0x60003F7")]
	protected bool IsOSXContextualMenuPlatform() { }

	[Address(RVA = "0x1B49B78", Offset = "0x1B49B78", Length = "0x1C")]
	[Token(Token = "0x6000400")]
	private void OnContextualMenuEvent(ContextualMenuPopulateEvent evt) { }

	[Address(RVA = "0x1B49B14", Offset = "0x1B49B14", Length = "0x64")]
	[Token(Token = "0x60003FE")]
	private void OnKeyUpEvent(KeyUpEvent evt) { }

	[Address(RVA = "0x1B498F0", Offset = "0x1B498F0", Length = "0x68")]
	[Token(Token = "0x60003F9")]
	private void OnPointerDownEventOSX(IPointerEvent evt) { }

	[Address(RVA = "0x1B499D0", Offset = "0x1B499D0", Length = "0x48")]
	[Token(Token = "0x60003FB")]
	private void OnPointerMoveEvent(PointerMoveEvent evt) { }

	[Address(RVA = "0x1B49A18", Offset = "0x1B49A18", Length = "0x6C")]
	[Token(Token = "0x60003FC")]
	private void OnPointerMoveEventOSX(PointerMoveEvent evt) { }

	[Address(RVA = "0x1B4984C", Offset = "0x1B4984C", Length = "0x4")]
	[Token(Token = "0x60003F8")]
	private void OnPointerUpEvent(IPointerEvent evt) { }

	[Address(RVA = "0x1B49958", Offset = "0x1B49958", Length = "0x78")]
	[Token(Token = "0x60003FA")]
	private void OnPointerUpEventOSX(IPointerEvent evt) { }

	[Address(RVA = "0x1B49850", Offset = "0x1B49850", Length = "0xA0")]
	[Token(Token = "0x60003FD")]
	private void ProcessPointerEvent(IPointerEvent evt) { }

	[Address(RVA = "0x1B49194", Offset = "0x1B49194", Length = "0x35C")]
	[Token(Token = "0x60003F5")]
	protected virtual void RegisterCallbacksOnTarget() { }

	[Address(RVA = "0x1B494F0", Offset = "0x1B494F0", Length = "0x35C")]
	[Token(Token = "0x60003F6")]
	protected virtual void UnregisterCallbacksFromTarget() { }

}

