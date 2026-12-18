namespace UnityEngine.EventSystems;

[Token(Token = "0x20000B7")]
public static class ExecuteEvents
{
	[Token(Token = "0x20000B8")]
	internal sealed class EventFunction : MulticastDelegate
	{

		[Address(RVA = "0xFE70D4", Offset = "0xFE70D4", Length = "0x108")]
		[Token(Token = "0x60006C2")]
		public EventFunction`1(object object, IntPtr method) { }

		[Address(RVA = "0xFE71F0", Offset = "0xFE71F0", Length = "0x8C")]
		[Token(Token = "0x60006C4")]
		public override IAsyncResult BeginInvoke(T1 handler, BaseEventData eventData, AsyncCallback callback, object object) { }

		[Address(RVA = "0xFE727C", Offset = "0xFE727C", Length = "0xC")]
		[Token(Token = "0x60006C5")]
		public override void EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0xFE71DC", Offset = "0xFE71DC", Length = "0x14")]
		[Token(Token = "0x60006C3")]
		public override void Invoke(T1 handler, BaseEventData eventData) { }

	}

	[Token(Token = "0x4000304")]
	private static readonly EventFunction<IPointerMoveHandler> s_PointerMoveHandler; //Field offset: 0x0
	[Token(Token = "0x4000305")]
	private static readonly EventFunction<IPointerEnterHandler> s_PointerEnterHandler; //Field offset: 0x8
	[Token(Token = "0x4000306")]
	private static readonly EventFunction<IPointerExitHandler> s_PointerExitHandler; //Field offset: 0x10
	[Token(Token = "0x4000307")]
	private static readonly EventFunction<IPointerDownHandler> s_PointerDownHandler; //Field offset: 0x18
	[Token(Token = "0x4000308")]
	private static readonly EventFunction<IPointerUpHandler> s_PointerUpHandler; //Field offset: 0x20
	[Token(Token = "0x4000309")]
	private static readonly EventFunction<IPointerClickHandler> s_PointerClickHandler; //Field offset: 0x28
	[Token(Token = "0x400030A")]
	private static readonly EventFunction<IInitializePotentialDragHandler> s_InitializePotentialDragHandler; //Field offset: 0x30
	[Token(Token = "0x400030B")]
	private static readonly EventFunction<IBeginDragHandler> s_BeginDragHandler; //Field offset: 0x38
	[Token(Token = "0x400030C")]
	private static readonly EventFunction<IDragHandler> s_DragHandler; //Field offset: 0x40
	[Token(Token = "0x400030D")]
	private static readonly EventFunction<IEndDragHandler> s_EndDragHandler; //Field offset: 0x48
	[Token(Token = "0x400030E")]
	private static readonly EventFunction<IDropHandler> s_DropHandler; //Field offset: 0x50
	[Token(Token = "0x400030F")]
	private static readonly EventFunction<IScrollHandler> s_ScrollHandler; //Field offset: 0x58
	[Token(Token = "0x4000310")]
	private static readonly EventFunction<IUpdateSelectedHandler> s_UpdateSelectedHandler; //Field offset: 0x60
	[Token(Token = "0x4000311")]
	private static readonly EventFunction<ISelectHandler> s_SelectHandler; //Field offset: 0x68
	[Token(Token = "0x4000312")]
	private static readonly EventFunction<IDeselectHandler> s_DeselectHandler; //Field offset: 0x70
	[Token(Token = "0x4000313")]
	private static readonly EventFunction<IMoveHandler> s_MoveHandler; //Field offset: 0x78
	[Token(Token = "0x4000314")]
	private static readonly EventFunction<ISubmitHandler> s_SubmitHandler; //Field offset: 0x80
	[Token(Token = "0x4000315")]
	private static readonly EventFunction<ICancelHandler> s_CancelHandler; //Field offset: 0x88
	[Token(Token = "0x4000316")]
	private static readonly List<Transform> s_InternalTransformList; //Field offset: 0x90

	[Token(Token = "0x170001CA")]
	public static EventFunction<IBeginDragHandler> beginDragHandler
	{
		[Address(RVA = "0x1D07508", Offset = "0x1D07508", Length = "0x58")]
		[Token(Token = "0x60006AF")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001D4")]
	public static EventFunction<ICancelHandler> cancelHandler
	{
		[Address(RVA = "0x1D07878", Offset = "0x1D07878", Length = "0x58")]
		[Token(Token = "0x60006B9")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001D1")]
	public static EventFunction<IDeselectHandler> deselectHandler
	{
		[Address(RVA = "0x1D07770", Offset = "0x1D07770", Length = "0x58")]
		[Token(Token = "0x60006B6")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001CB")]
	public static EventFunction<IDragHandler> dragHandler
	{
		[Address(RVA = "0x1D07560", Offset = "0x1D07560", Length = "0x58")]
		[Token(Token = "0x60006B0")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001CD")]
	public static EventFunction<IDropHandler> dropHandler
	{
		[Address(RVA = "0x1D07610", Offset = "0x1D07610", Length = "0x58")]
		[Token(Token = "0x60006B2")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001CC")]
	public static EventFunction<IEndDragHandler> endDragHandler
	{
		[Address(RVA = "0x1D075B8", Offset = "0x1D075B8", Length = "0x58")]
		[Token(Token = "0x60006B1")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001C9")]
	public static EventFunction<IInitializePotentialDragHandler> initializePotentialDrag
	{
		[Address(RVA = "0x1D074B0", Offset = "0x1D074B0", Length = "0x58")]
		[Token(Token = "0x60006AE")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001D2")]
	public static EventFunction<IMoveHandler> moveHandler
	{
		[Address(RVA = "0x1D077C8", Offset = "0x1D077C8", Length = "0x58")]
		[Token(Token = "0x60006B7")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001C8")]
	public static EventFunction<IPointerClickHandler> pointerClickHandler
	{
		[Address(RVA = "0x1D07458", Offset = "0x1D07458", Length = "0x58")]
		[Token(Token = "0x60006AD")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001C6")]
	public static EventFunction<IPointerDownHandler> pointerDownHandler
	{
		[Address(RVA = "0x1D073A8", Offset = "0x1D073A8", Length = "0x58")]
		[Token(Token = "0x60006AB")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001C4")]
	public static EventFunction<IPointerEnterHandler> pointerEnterHandler
	{
		[Address(RVA = "0x1D072F8", Offset = "0x1D072F8", Length = "0x58")]
		[Token(Token = "0x60006A9")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001C5")]
	public static EventFunction<IPointerExitHandler> pointerExitHandler
	{
		[Address(RVA = "0x1D07350", Offset = "0x1D07350", Length = "0x58")]
		[Token(Token = "0x60006AA")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001C3")]
	public static EventFunction<IPointerMoveHandler> pointerMoveHandler
	{
		[Address(RVA = "0x1D072A0", Offset = "0x1D072A0", Length = "0x58")]
		[Token(Token = "0x60006A8")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001C7")]
	public static EventFunction<IPointerUpHandler> pointerUpHandler
	{
		[Address(RVA = "0x1D07400", Offset = "0x1D07400", Length = "0x58")]
		[Token(Token = "0x60006AC")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001CE")]
	public static EventFunction<IScrollHandler> scrollHandler
	{
		[Address(RVA = "0x1D07668", Offset = "0x1D07668", Length = "0x58")]
		[Token(Token = "0x60006B3")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001D0")]
	public static EventFunction<ISelectHandler> selectHandler
	{
		[Address(RVA = "0x1D07718", Offset = "0x1D07718", Length = "0x58")]
		[Token(Token = "0x60006B5")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001D3")]
	public static EventFunction<ISubmitHandler> submitHandler
	{
		[Address(RVA = "0x1D07820", Offset = "0x1D07820", Length = "0x58")]
		[Token(Token = "0x60006B8")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001CF")]
	public static EventFunction<IUpdateSelectedHandler> updateSelectedHandler
	{
		[Address(RVA = "0x1D076C0", Offset = "0x1D076C0", Length = "0x58")]
		[Token(Token = "0x60006B4")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1D07A64", Offset = "0x1D07A64", Length = "0x648")]
	[Token(Token = "0x60006C1")]
	private static ExecuteEvents() { }

	[Address(RVA = "0xF22220", Offset = "0xF22220", Length = "0xF4")]
	[Token(Token = "0x60006BF")]
	public static bool CanHandleEvent(GameObject go) { }

	[Address(RVA = "0xF22314", Offset = "0xF22314", Length = "0x4E8")]
	[Token(Token = "0x60006BB")]
	public static bool Execute(GameObject target, BaseEventData eventData, EventFunction<T> functor) { }

	[Address(RVA = "0x1D071FC", Offset = "0x1D071FC", Length = "0xA4")]
	[Token(Token = "0x60006A7")]
	private static void Execute(ICancelHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D07158", Offset = "0x1D07158", Length = "0xA4")]
	[Token(Token = "0x60006A6")]
	private static void Execute(ISubmitHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D07064", Offset = "0x1D07064", Length = "0xF4")]
	[Token(Token = "0x60006A5")]
	private static void Execute(IMoveHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D06F1C", Offset = "0x1D06F1C", Length = "0xA4")]
	[Token(Token = "0x60006A3")]
	private static void Execute(ISelectHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D06E78", Offset = "0x1D06E78", Length = "0xA4")]
	[Token(Token = "0x60006A2")]
	private static void Execute(IUpdateSelectedHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D06D84", Offset = "0x1D06D84", Length = "0xF4")]
	[Token(Token = "0x60006A1")]
	private static void Execute(IScrollHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D06C90", Offset = "0x1D06C90", Length = "0xF4")]
	[Token(Token = "0x60006A0")]
	private static void Execute(IDropHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D06FC0", Offset = "0x1D06FC0", Length = "0xA4")]
	[Token(Token = "0x60006A4")]
	private static void Execute(IDeselectHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D06AA8", Offset = "0x1D06AA8", Length = "0xF4")]
	[Token(Token = "0x600069E")]
	private static void Execute(IDragHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D069B4", Offset = "0x1D069B4", Length = "0xF4")]
	[Token(Token = "0x600069D")]
	private static void Execute(IBeginDragHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D068C0", Offset = "0x1D068C0", Length = "0xF4")]
	[Token(Token = "0x600069C")]
	private static void Execute(IInitializePotentialDragHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D067CC", Offset = "0x1D067CC", Length = "0xF4")]
	[Token(Token = "0x600069B")]
	private static void Execute(IPointerClickHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D06308", Offset = "0x1D06308", Length = "0xF4")]
	[Token(Token = "0x6000696")]
	private static void Execute(IPointerMoveHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D066D8", Offset = "0x1D066D8", Length = "0xF4")]
	[Token(Token = "0x600069A")]
	private static void Execute(IPointerUpHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D065E4", Offset = "0x1D065E4", Length = "0xF4")]
	[Token(Token = "0x6000699")]
	private static void Execute(IPointerDownHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D064F0", Offset = "0x1D064F0", Length = "0xF4")]
	[Token(Token = "0x6000698")]
	private static void Execute(IPointerExitHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D063FC", Offset = "0x1D063FC", Length = "0xF4")]
	[Token(Token = "0x6000697")]
	private static void Execute(IPointerEnterHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0x1D06B9C", Offset = "0x1D06B9C", Length = "0xF4")]
	[Token(Token = "0x600069F")]
	private static void Execute(IEndDragHandler handler, BaseEventData eventData) { }

	[Address(RVA = "0xF227FC", Offset = "0xF227FC", Length = "0x150")]
	[Token(Token = "0x60006BC")]
	public static GameObject ExecuteHierarchy(GameObject root, BaseEventData eventData, EventFunction<T> callbackFunction) { }

	[Address(RVA = "0x1D07508", Offset = "0x1D07508", Length = "0x58")]
	[Token(Token = "0x60006AF")]
	public static EventFunction<IBeginDragHandler> get_beginDragHandler() { }

	[Address(RVA = "0x1D07878", Offset = "0x1D07878", Length = "0x58")]
	[Token(Token = "0x60006B9")]
	public static EventFunction<ICancelHandler> get_cancelHandler() { }

	[Address(RVA = "0x1D07770", Offset = "0x1D07770", Length = "0x58")]
	[Token(Token = "0x60006B6")]
	public static EventFunction<IDeselectHandler> get_deselectHandler() { }

	[Address(RVA = "0x1D07560", Offset = "0x1D07560", Length = "0x58")]
	[Token(Token = "0x60006B0")]
	public static EventFunction<IDragHandler> get_dragHandler() { }

	[Address(RVA = "0x1D07610", Offset = "0x1D07610", Length = "0x58")]
	[Token(Token = "0x60006B2")]
	public static EventFunction<IDropHandler> get_dropHandler() { }

	[Address(RVA = "0x1D075B8", Offset = "0x1D075B8", Length = "0x58")]
	[Token(Token = "0x60006B1")]
	public static EventFunction<IEndDragHandler> get_endDragHandler() { }

	[Address(RVA = "0x1D074B0", Offset = "0x1D074B0", Length = "0x58")]
	[Token(Token = "0x60006AE")]
	public static EventFunction<IInitializePotentialDragHandler> get_initializePotentialDrag() { }

	[Address(RVA = "0x1D077C8", Offset = "0x1D077C8", Length = "0x58")]
	[Token(Token = "0x60006B7")]
	public static EventFunction<IMoveHandler> get_moveHandler() { }

	[Address(RVA = "0x1D07458", Offset = "0x1D07458", Length = "0x58")]
	[Token(Token = "0x60006AD")]
	public static EventFunction<IPointerClickHandler> get_pointerClickHandler() { }

	[Address(RVA = "0x1D073A8", Offset = "0x1D073A8", Length = "0x58")]
	[Token(Token = "0x60006AB")]
	public static EventFunction<IPointerDownHandler> get_pointerDownHandler() { }

	[Address(RVA = "0x1D072F8", Offset = "0x1D072F8", Length = "0x58")]
	[Token(Token = "0x60006A9")]
	public static EventFunction<IPointerEnterHandler> get_pointerEnterHandler() { }

	[Address(RVA = "0x1D07350", Offset = "0x1D07350", Length = "0x58")]
	[Token(Token = "0x60006AA")]
	public static EventFunction<IPointerExitHandler> get_pointerExitHandler() { }

	[Address(RVA = "0x1D072A0", Offset = "0x1D072A0", Length = "0x58")]
	[Token(Token = "0x60006A8")]
	public static EventFunction<IPointerMoveHandler> get_pointerMoveHandler() { }

	[Address(RVA = "0x1D07400", Offset = "0x1D07400", Length = "0x58")]
	[Token(Token = "0x60006AC")]
	public static EventFunction<IPointerUpHandler> get_pointerUpHandler() { }

	[Address(RVA = "0x1D07668", Offset = "0x1D07668", Length = "0x58")]
	[Token(Token = "0x60006B3")]
	public static EventFunction<IScrollHandler> get_scrollHandler() { }

	[Address(RVA = "0x1D07718", Offset = "0x1D07718", Length = "0x58")]
	[Token(Token = "0x60006B5")]
	public static EventFunction<ISelectHandler> get_selectHandler() { }

	[Address(RVA = "0x1D07820", Offset = "0x1D07820", Length = "0x58")]
	[Token(Token = "0x60006B8")]
	public static EventFunction<ISubmitHandler> get_submitHandler() { }

	[Address(RVA = "0x1D076C0", Offset = "0x1D076C0", Length = "0x58")]
	[Token(Token = "0x60006B4")]
	public static EventFunction<IUpdateSelectedHandler> get_updateSelectedHandler() { }

	[Address(RVA = "0x1D078D0", Offset = "0x1D078D0", Length = "0x194")]
	[Token(Token = "0x60006BA")]
	private static void GetEventChain(GameObject root, IList<Transform> eventChain) { }

	[Address(RVA = "0xF2294C", Offset = "0xF2294C", Length = "0x12C")]
	[Token(Token = "0x60006C0")]
	public static GameObject GetEventHandler(GameObject root) { }

	[Address(RVA = "0xF22A78", Offset = "0xF22A78", Length = "0x2E4")]
	[Token(Token = "0x60006BE")]
	private static void GetEventList(GameObject go, IList<IEventSystemHandler> results) { }

	[Address(RVA = "0xF22D5C", Offset = "0xF22D5C", Length = "0x104")]
	[Token(Token = "0x60006BD")]
	private static bool ShouldSendToComponent(Component component) { }

	[Address(RVA = "0xF22E60", Offset = "0xF22E60", Length = "0x10C")]
	[Token(Token = "0x6000695")]
	public static T ValidateEventData(BaseEventData data) { }

}

