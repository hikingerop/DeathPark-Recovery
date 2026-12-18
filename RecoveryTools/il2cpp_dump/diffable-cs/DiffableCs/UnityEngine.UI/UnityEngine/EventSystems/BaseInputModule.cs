namespace UnityEngine.EventSystems;

[RequireComponent(typeof(EventSystem))]
[Token(Token = "0x20000BA")]
public abstract class BaseInputModule : UIBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000317")]
	protected List<RaycastResult> m_RaycastResultCache; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000318")]
	private bool m_SendPointerHoverToParent; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000319")]
	private AxisEventData m_AxisEventData; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400031A")]
	private EventSystem m_EventSystem; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400031B")]
	private BaseEventData m_BaseEventData; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400031C")]
	protected BaseInput m_InputOverride; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400031D")]
	private BaseInput m_DefaultInput; //Field offset: 0x50

	[Token(Token = "0x170001E1")]
	protected EventSystem eventSystem
	{
		[Address(RVA = "0x1D083B0", Offset = "0x1D083B0", Length = "0x8")]
		[Token(Token = "0x60006DD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001DF")]
	public BaseInput input
	{
		[Address(RVA = "0x1D08194", Offset = "0x1D08194", Length = "0x20C")]
		[Token(Token = "0x60006DA")]
		 get { } //Length: 524
	}

	[Token(Token = "0x170001E0")]
	public BaseInput inputOverride
	{
		[Address(RVA = "0x1D083A0", Offset = "0x1D083A0", Length = "0x8")]
		[Token(Token = "0x60006DB")]
		 get { } //Length: 8
		[Address(RVA = "0x1D083A8", Offset = "0x1D083A8", Length = "0x8")]
		[Token(Token = "0x60006DC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001DE")]
	protected private bool sendPointerHoverToParent
	{
		[Address(RVA = "0x1D08184", Offset = "0x1D08184", Length = "0x8")]
		[Token(Token = "0x60006D8")]
		private get { } //Length: 8
		[Address(RVA = "0x1D0818C", Offset = "0x1D0818C", Length = "0x8")]
		[Token(Token = "0x60006D9")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1D09498", Offset = "0x1D09498", Length = "0x84")]
	[Token(Token = "0x60006F0")]
	protected BaseInputModule() { }

	[Address(RVA = "0x1D093B8", Offset = "0x1D093B8", Length = "0x4")]
	[Token(Token = "0x60006EB")]
	public override void ActivateModule() { }

	[Address(RVA = "0x1D09454", Offset = "0x1D09454", Length = "0x44")]
	[Token(Token = "0x60006EF")]
	public override Vector2 ConvertPointerEventScrollDeltaToTicks(Vector2 scrollDelta) { }

	[Address(RVA = "0x1D093C8", Offset = "0x1D093C8", Length = "0x8C")]
	[Token(Token = "0x60006EE")]
	public override int ConvertUIToolkitPointerId(PointerEventData sourcePointerData) { }

	[Address(RVA = "0x1D093B4", Offset = "0x1D093B4", Length = "0x4")]
	[Token(Token = "0x60006EA")]
	public override void DeactivateModule() { }

	[Address(RVA = "0x1D085A0", Offset = "0x1D085A0", Length = "0x50")]
	[Token(Token = "0x60006E3")]
	protected static MoveDirection DetermineMoveDirection(float x, float y, float deadZone) { }

	[Address(RVA = "0x1D0854C", Offset = "0x1D0854C", Length = "0x54")]
	[Token(Token = "0x60006E2")]
	protected static MoveDirection DetermineMoveDirection(float x, float y) { }

	[Address(RVA = "0x1D085F0", Offset = "0x1D085F0", Length = "0x174")]
	[Token(Token = "0x60006E4")]
	protected static GameObject FindCommonRoot(GameObject g1, GameObject g2) { }

	[Address(RVA = "0x1D08438", Offset = "0x1D08438", Length = "0x114")]
	[Token(Token = "0x60006E1")]
	protected static RaycastResult FindFirstRaycast(List<RaycastResult> candidates) { }

	[Address(RVA = "0x1D083B0", Offset = "0x1D083B0", Length = "0x8")]
	[Token(Token = "0x60006DD")]
	protected EventSystem get_eventSystem() { }

	[Address(RVA = "0x1D08194", Offset = "0x1D08194", Length = "0x20C")]
	[Token(Token = "0x60006DA")]
	public BaseInput get_input() { }

	[Address(RVA = "0x1D083A0", Offset = "0x1D083A0", Length = "0x8")]
	[Token(Token = "0x60006DB")]
	public BaseInput get_inputOverride() { }

	[Address(RVA = "0x1D08184", Offset = "0x1D08184", Length = "0x8")]
	[Token(Token = "0x60006D8")]
	protected private bool get_sendPointerHoverToParent() { }

	[Address(RVA = "0x1D091F4", Offset = "0x1D091F4", Length = "0xFC")]
	[Token(Token = "0x60006E6")]
	protected override AxisEventData GetAxisEventData(float x, float y, float moveDeadZone) { }

	[Address(RVA = "0x1D092F0", Offset = "0x1D092F0", Length = "0x7C")]
	[Token(Token = "0x60006E7")]
	protected override BaseEventData GetBaseEventData() { }

	[Address(RVA = "0x1D08764", Offset = "0x1D08764", Length = "0xA90")]
	[Token(Token = "0x60006E5")]
	protected void HandlePointerExitAndEnter(PointerEventData currentPointerData, GameObject newEnterTarget) { }

	[Address(RVA = "0x1D093C0", Offset = "0x1D093C0", Length = "0x8")]
	[Token(Token = "0x60006ED")]
	public override bool IsModuleSupported() { }

	[Address(RVA = "0x1D0936C", Offset = "0x1D0936C", Length = "0x8")]
	[Token(Token = "0x60006E8")]
	public override bool IsPointerOverGameObject(int pointerId) { }

	[Address(RVA = "0x1D08424", Offset = "0x1D08424", Length = "0x14")]
	[Token(Token = "0x60006DF")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1D083B8", Offset = "0x1D083B8", Length = "0x6C")]
	[Token(Token = "0x60006DE")]
	protected virtual void OnEnable() { }

	[Token(Token = "0x60006E0")]
	public abstract void Process() { }

	[Address(RVA = "0x1D083A8", Offset = "0x1D083A8", Length = "0x8")]
	[Token(Token = "0x60006DC")]
	public void set_inputOverride(BaseInput value) { }

	[Address(RVA = "0x1D0818C", Offset = "0x1D0818C", Length = "0x8")]
	[Token(Token = "0x60006D9")]
	protected private void set_sendPointerHoverToParent(bool value) { }

	[Address(RVA = "0x1D09374", Offset = "0x1D09374", Length = "0x40")]
	[Token(Token = "0x60006E9")]
	public override bool ShouldActivateModule() { }

	[Address(RVA = "0x1D093BC", Offset = "0x1D093BC", Length = "0x4")]
	[Token(Token = "0x60006EC")]
	public override void UpdateModule() { }

}

