namespace UnityEngine.EventSystems;

[AddComponentMenu("Event/Event Trigger")]
[Token(Token = "0x20000B3")]
public class EventTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IScrollHandler, IUpdateSelectedHandler, ISelectHandler, IDeselectHandler, IMoveHandler, ISubmitHandler, ICancelHandler
{
	[Token(Token = "0x20000B5")]
	internal class Entry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002F0")]
		public EventTriggerType eventID; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002F1")]
		public TriggerEvent callback; //Field offset: 0x18

		[Address(RVA = "0x1D062A4", Offset = "0x1D062A4", Length = "0x64")]
		[Token(Token = "0x6000694")]
		public Entry() { }

	}

	[Token(Token = "0x20000B4")]
	internal class TriggerEvent : UnityEvent<BaseEventData>
	{

		[Address(RVA = "0x1D0625C", Offset = "0x1D0625C", Length = "0x48")]
		[Token(Token = "0x6000693")]
		public TriggerEvent() { }

	}

	[FieldOffset(Offset = "0x20")]
	[FormerlySerializedAs("delegates")]
	[SerializeField]
	[Token(Token = "0x40002EF")]
	private List<Entry> m_Delegates; //Field offset: 0x20

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Please use triggers instead (UnityUpgradable) -> triggers", True)]
	[Token(Token = "0x170001C1")]
	public List<Entry> delegates
	{
		[Address(RVA = "0x1D06010", Offset = "0x1D06010", Length = "0x4")]
		[Token(Token = "0x600067C")]
		 get { } //Length: 4
		[Address(RVA = "0x1D0608C", Offset = "0x1D0608C", Length = "0x8")]
		[Token(Token = "0x600067D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001C2")]
	public List<Entry> triggers
	{
		[Address(RVA = "0x1D06014", Offset = "0x1D06014", Length = "0x78")]
		[Token(Token = "0x600067F")]
		 get { } //Length: 120
		[Address(RVA = "0x1D0609C", Offset = "0x1D0609C", Length = "0x8")]
		[Token(Token = "0x6000680")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1D06094", Offset = "0x1D06094", Length = "0x8")]
	[Token(Token = "0x600067E")]
	protected EventTrigger() { }

	[Address(RVA = "0x1D060A4", Offset = "0x1D060A4", Length = "0xEC")]
	[Token(Token = "0x6000681")]
	private void Execute(EventTriggerType id, BaseEventData eventData) { }

	[Address(RVA = "0x1D06010", Offset = "0x1D06010", Length = "0x4")]
	[Token(Token = "0x600067C")]
	public List<Entry> get_delegates() { }

	[Address(RVA = "0x1D06014", Offset = "0x1D06014", Length = "0x78")]
	[Token(Token = "0x600067F")]
	public List<Entry> get_triggers() { }

	[Address(RVA = "0x1D0622C", Offset = "0x1D0622C", Length = "0xC")]
	[Token(Token = "0x600068F")]
	public override void OnBeginDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1D06250", Offset = "0x1D06250", Length = "0xC")]
	[Token(Token = "0x6000692")]
	public override void OnCancel(BaseEventData eventData) { }

	[Address(RVA = "0x1D061F0", Offset = "0x1D061F0", Length = "0xC")]
	[Token(Token = "0x600068A")]
	public override void OnDeselect(BaseEventData eventData) { }

	[Address(RVA = "0x1D061A8", Offset = "0x1D061A8", Length = "0xC")]
	[Token(Token = "0x6000684")]
	public override void OnDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1D061B4", Offset = "0x1D061B4", Length = "0xC")]
	[Token(Token = "0x6000685")]
	public override void OnDrop(PointerEventData eventData) { }

	[Address(RVA = "0x1D06238", Offset = "0x1D06238", Length = "0xC")]
	[Token(Token = "0x6000690")]
	public override void OnEndDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1D06220", Offset = "0x1D06220", Length = "0xC")]
	[Token(Token = "0x600068E")]
	public override void OnInitializePotentialDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1D06208", Offset = "0x1D06208", Length = "0xC")]
	[Token(Token = "0x600068C")]
	public override void OnMove(AxisEventData eventData) { }

	[Address(RVA = "0x1D061D8", Offset = "0x1D061D8", Length = "0xC")]
	[Token(Token = "0x6000688")]
	public override void OnPointerClick(PointerEventData eventData) { }

	[Address(RVA = "0x1D061C0", Offset = "0x1D061C0", Length = "0xC")]
	[Token(Token = "0x6000686")]
	public override void OnPointerDown(PointerEventData eventData) { }

	[Address(RVA = "0x1D06190", Offset = "0x1D06190", Length = "0xC")]
	[Token(Token = "0x6000682")]
	public override void OnPointerEnter(PointerEventData eventData) { }

	[Address(RVA = "0x1D0619C", Offset = "0x1D0619C", Length = "0xC")]
	[Token(Token = "0x6000683")]
	public override void OnPointerExit(PointerEventData eventData) { }

	[Address(RVA = "0x1D061CC", Offset = "0x1D061CC", Length = "0xC")]
	[Token(Token = "0x6000687")]
	public override void OnPointerUp(PointerEventData eventData) { }

	[Address(RVA = "0x1D061FC", Offset = "0x1D061FC", Length = "0xC")]
	[Token(Token = "0x600068B")]
	public override void OnScroll(PointerEventData eventData) { }

	[Address(RVA = "0x1D061E4", Offset = "0x1D061E4", Length = "0xC")]
	[Token(Token = "0x6000689")]
	public override void OnSelect(BaseEventData eventData) { }

	[Address(RVA = "0x1D06244", Offset = "0x1D06244", Length = "0xC")]
	[Token(Token = "0x6000691")]
	public override void OnSubmit(BaseEventData eventData) { }

	[Address(RVA = "0x1D06214", Offset = "0x1D06214", Length = "0xC")]
	[Token(Token = "0x600068D")]
	public override void OnUpdateSelected(BaseEventData eventData) { }

	[Address(RVA = "0x1D0608C", Offset = "0x1D0608C", Length = "0x8")]
	[Token(Token = "0x600067D")]
	public void set_delegates(List<Entry> value) { }

	[Address(RVA = "0x1D0609C", Offset = "0x1D0609C", Length = "0x8")]
	[Token(Token = "0x6000680")]
	public void set_triggers(List<Entry> value) { }

}

