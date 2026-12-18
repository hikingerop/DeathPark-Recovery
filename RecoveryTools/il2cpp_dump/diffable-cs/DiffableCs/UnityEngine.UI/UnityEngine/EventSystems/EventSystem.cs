namespace UnityEngine.EventSystems;

[AddComponentMenu("Event/Event System")]
[DisallowMultipleComponent]
[Token(Token = "0x20000B0")]
public class EventSystem : UIBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20000B2")]
	private sealed class <>c__DisplayClass56_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002EE")]
		public GameObject go; //Field offset: 0x10

		[Address(RVA = "0x1D056EC", Offset = "0x1D056EC", Length = "0x8")]
		[Token(Token = "0x600067A")]
		public <>c__DisplayClass56_0() { }

		[Address(RVA = "0x1D05FB4", Offset = "0x1D05FB4", Length = "0x5C")]
		[Token(Token = "0x600067B")]
		internal void <CreateUIToolkitPanelGameObject>b__0() { }

	}

	[Token(Token = "0x20000B1")]
	private struct UIToolkitOverrideConfig
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40002EB")]
		public EventSystem activeEventSystem; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002EC")]
		public bool sendEvents; //Field offset: 0x8
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x40002ED")]
		public bool createPanelGameObjectsOnStart; //Field offset: 0x9

	}

	[Token(Token = "0x40002DF")]
	private static List<EventSystem> m_EventSystems; //Field offset: 0x0
	[Token(Token = "0x40002E7")]
	private static readonly Comparison<RaycastResult> s_RaycastComparer; //Field offset: 0x8
	[Token(Token = "0x40002E8")]
	private static UIToolkitOverrideConfig s_UIToolkitOverride; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002DD")]
	private List<BaseInputModule> m_SystemInputModules; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002DE")]
	private BaseInputModule m_CurrentInputModule; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[FormerlySerializedAs("m_Selected")]
	[SerializeField]
	[Token(Token = "0x40002E0")]
	private GameObject m_FirstSelected; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x40002E1")]
	private bool m_sendNavigationEvents; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	[Token(Token = "0x40002E2")]
	private int m_DragThreshold; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002E3")]
	private GameObject m_CurrentSelected; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002E4")]
	private bool m_HasFocus; //Field offset: 0x48
	[FieldOffset(Offset = "0x49")]
	[Token(Token = "0x40002E5")]
	private bool m_SelectionGuard; //Field offset: 0x49
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002E6")]
	private BaseEventData m_DummyData; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40002E9")]
	private bool m_Started; //Field offset: 0x58
	[FieldOffset(Offset = "0x59")]
	[Token(Token = "0x40002EA")]
	private bool m_IsTrackingUIToolkitPanels; //Field offset: 0x59

	[Token(Token = "0x170001BC")]
	public bool alreadySelecting
	{
		[Address(RVA = "0x1D045C8", Offset = "0x1D045C8", Length = "0x8")]
		[Token(Token = "0x6000662")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001BD")]
	private BaseEventData baseEventDataCache
	{
		[Address(RVA = "0x1D045D0", Offset = "0x1D045D0", Length = "0x68")]
		[Token(Token = "0x6000664")]
		private get { } //Length: 104
	}

	[Token(Token = "0x170001C0")]
	private bool createUIToolkitPanelGameObjectsOnStart
	{
		[Address(RVA = "0x1D04F10", Offset = "0x1D04F10", Length = "0x74")]
		[Token(Token = "0x600066C")]
		private get { } //Length: 116
	}

	[Token(Token = "0x170001B4")]
	public static EventSystem current
	{
		[Address(RVA = "0x1D04140", Offset = "0x1D04140", Length = "0xC8")]
		[Token(Token = "0x6000654")]
		 get { } //Length: 200
		[Address(RVA = "0x1D04208", Offset = "0x1D04208", Length = "0x194")]
		[Token(Token = "0x6000655")]
		 set { } //Length: 404
	}

	[Token(Token = "0x170001B7")]
	public BaseInputModule currentInputModule
	{
		[Address(RVA = "0x1D043BC", Offset = "0x1D043BC", Length = "0x8")]
		[Token(Token = "0x600065A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001B9")]
	public GameObject currentSelectedGameObject
	{
		[Address(RVA = "0x1D043D4", Offset = "0x1D043D4", Length = "0x8")]
		[Token(Token = "0x600065D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001B8")]
	public GameObject firstSelectedGameObject
	{
		[Address(RVA = "0x1D043C4", Offset = "0x1D043C4", Length = "0x8")]
		[Token(Token = "0x600065B")]
		 get { } //Length: 8
		[Address(RVA = "0x1D043CC", Offset = "0x1D043CC", Length = "0x8")]
		[Token(Token = "0x600065C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001BB")]
	public bool isFocused
	{
		[Address(RVA = "0x1D043E4", Offset = "0x1D043E4", Length = "0x8")]
		[Token(Token = "0x600065F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001BE")]
	private bool isUIToolkitActiveEventSystem
	{
		[Address(RVA = "0x1D04DAC", Offset = "0x1D04DAC", Length = "0xF0")]
		[Token(Token = "0x600066A")]
		private get { } //Length: 240
	}

	[Obsolete("lastSelectedGameObject is no longer supported")]
	[Token(Token = "0x170001BA")]
	public GameObject lastSelectedGameObject
	{
		[Address(RVA = "0x1D043DC", Offset = "0x1D043DC", Length = "0x8")]
		[Token(Token = "0x600065E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001B6")]
	public int pixelDragThreshold
	{
		[Address(RVA = "0x1D043AC", Offset = "0x1D043AC", Length = "0x8")]
		[Token(Token = "0x6000658")]
		 get { } //Length: 8
		[Address(RVA = "0x1D043B4", Offset = "0x1D043B4", Length = "0x8")]
		[Token(Token = "0x6000659")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001B5")]
	public bool sendNavigationEvents
	{
		[Address(RVA = "0x1D0439C", Offset = "0x1D0439C", Length = "0x8")]
		[Token(Token = "0x6000656")]
		 get { } //Length: 8
		[Address(RVA = "0x1D043A4", Offset = "0x1D043A4", Length = "0x8")]
		[Token(Token = "0x6000657")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001BF")]
	private bool sendUIToolkitEvents
	{
		[Address(RVA = "0x1D04E9C", Offset = "0x1D04E9C", Length = "0x74")]
		[Token(Token = "0x600066B")]
		private get { } //Length: 116
	}

	[Address(RVA = "0x1D05EC0", Offset = "0x1D05EC0", Length = "0xF4")]
	[Token(Token = "0x6000679")]
	private static EventSystem() { }

	[Address(RVA = "0x1D043EC", Offset = "0x1D043EC", Length = "0x90")]
	[Token(Token = "0x6000660")]
	protected EventSystem() { }

	[Address(RVA = "0x1D05C70", Offset = "0x1D05C70", Length = "0xF8")]
	[Token(Token = "0x6000677")]
	private void ChangeEventModule(BaseInputModule module) { }

	[Address(RVA = "0x1D053B4", Offset = "0x1D053B4", Length = "0x28C")]
	[Token(Token = "0x6000670")]
	private void CreateUIToolkitPanelGameObject(BaseRuntimePanel panel) { }

	[Address(RVA = "0x1D045C8", Offset = "0x1D045C8", Length = "0x8")]
	[Token(Token = "0x6000662")]
	public bool get_alreadySelecting() { }

	[Address(RVA = "0x1D045D0", Offset = "0x1D045D0", Length = "0x68")]
	[Token(Token = "0x6000664")]
	private BaseEventData get_baseEventDataCache() { }

	[Address(RVA = "0x1D04F10", Offset = "0x1D04F10", Length = "0x74")]
	[Token(Token = "0x600066C")]
	private bool get_createUIToolkitPanelGameObjectsOnStart() { }

	[Address(RVA = "0x1D04140", Offset = "0x1D04140", Length = "0xC8")]
	[Token(Token = "0x6000654")]
	public static EventSystem get_current() { }

	[Address(RVA = "0x1D043BC", Offset = "0x1D043BC", Length = "0x8")]
	[Token(Token = "0x600065A")]
	public BaseInputModule get_currentInputModule() { }

	[Address(RVA = "0x1D043D4", Offset = "0x1D043D4", Length = "0x8")]
	[Token(Token = "0x600065D")]
	public GameObject get_currentSelectedGameObject() { }

	[Address(RVA = "0x1D043C4", Offset = "0x1D043C4", Length = "0x8")]
	[Token(Token = "0x600065B")]
	public GameObject get_firstSelectedGameObject() { }

	[Address(RVA = "0x1D043E4", Offset = "0x1D043E4", Length = "0x8")]
	[Token(Token = "0x600065F")]
	public bool get_isFocused() { }

	[Address(RVA = "0x1D04DAC", Offset = "0x1D04DAC", Length = "0xF0")]
	[Token(Token = "0x600066A")]
	private bool get_isUIToolkitActiveEventSystem() { }

	[Address(RVA = "0x1D043DC", Offset = "0x1D043DC", Length = "0x8")]
	[Token(Token = "0x600065E")]
	public GameObject get_lastSelectedGameObject() { }

	[Address(RVA = "0x1D043AC", Offset = "0x1D043AC", Length = "0x8")]
	[Token(Token = "0x6000658")]
	public int get_pixelDragThreshold() { }

	[Address(RVA = "0x1D0439C", Offset = "0x1D0439C", Length = "0x8")]
	[Token(Token = "0x6000656")]
	public bool get_sendNavigationEvents() { }

	[Address(RVA = "0x1D04E9C", Offset = "0x1D04E9C", Length = "0x74")]
	[Token(Token = "0x600066B")]
	private bool get_sendUIToolkitEvents() { }

	[Address(RVA = "0x1D04D00", Offset = "0x1D04D00", Length = "0x8")]
	[Token(Token = "0x6000668")]
	public bool IsPointerOverGameObject() { }

	[Address(RVA = "0x1D04D08", Offset = "0x1D04D08", Length = "0xA4")]
	[Token(Token = "0x6000669")]
	public bool IsPointerOverGameObject(int pointerId) { }

	[Address(RVA = "0x1D059FC", Offset = "0x1D059FC", Length = "0x10")]
	[Token(Token = "0x6000675")]
	protected override void OnApplicationFocus(bool hasFocus) { }

	[Address(RVA = "0x1D057E4", Offset = "0x1D057E4", Length = "0x110")]
	[Token(Token = "0x6000673")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1D05704", Offset = "0x1D05704", Length = "0xE0")]
	[Token(Token = "0x6000672")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1D04ADC", Offset = "0x1D04ADC", Length = "0x224")]
	[Token(Token = "0x6000667")]
	public void RaycastAll(PointerEventData eventData, List<RaycastResult> raycastResults) { }

	[Address(RVA = "0x1D04638", Offset = "0x1D04638", Length = "0x3EC")]
	[Token(Token = "0x6000666")]
	private static int RaycastComparer(RaycastResult lhs, RaycastResult rhs) { }

	[Address(RVA = "0x1D04208", Offset = "0x1D04208", Length = "0x194")]
	[Token(Token = "0x6000655")]
	public static void set_current(EventSystem value) { }

	[Address(RVA = "0x1D043CC", Offset = "0x1D043CC", Length = "0x8")]
	[Token(Token = "0x600065C")]
	public void set_firstSelectedGameObject(GameObject value) { }

	[Address(RVA = "0x1D043B4", Offset = "0x1D043B4", Length = "0x8")]
	[Token(Token = "0x6000659")]
	public void set_pixelDragThreshold(int value) { }

	[Address(RVA = "0x1D043A4", Offset = "0x1D043A4", Length = "0x8")]
	[Token(Token = "0x6000657")]
	public void set_sendNavigationEvents(bool value) { }

	[Address(RVA = "0x1D003E0", Offset = "0x1D003E0", Length = "0x2C")]
	[Token(Token = "0x6000665")]
	public void SetSelectedGameObject(GameObject selected) { }

	[Address(RVA = "0x1D02E3C", Offset = "0x1D02E3C", Length = "0x224")]
	[Token(Token = "0x6000663")]
	public void SetSelectedGameObject(GameObject selected, BaseEventData pointer) { }

	[Address(RVA = "0x1D04F84", Offset = "0x1D04F84", Length = "0x18C")]
	[Token(Token = "0x600066D")]
	public static void SetUITookitEventSystemOverride(EventSystem activeEventSystem, bool sendEvents = true, bool createPanelGameObjectsOnStart = true) { }

	[Address(RVA = "0x1D056F4", Offset = "0x1D056F4", Length = "0xC")]
	[Token(Token = "0x6000671")]
	protected virtual void Start() { }

	[Address(RVA = "0x1D05110", Offset = "0x1D05110", Length = "0x2A4")]
	[Token(Token = "0x600066E")]
	private void StartTrackingUIToolkitPanels() { }

	[Address(RVA = "0x1D05640", Offset = "0x1D05640", Length = "0xAC")]
	[Token(Token = "0x600066F")]
	private void StopTrackingUIToolkitPanels() { }

	[Address(RVA = "0x1D058F4", Offset = "0x1D058F4", Length = "0x108")]
	[Token(Token = "0x6000674")]
	private void TickModules() { }

	[Address(RVA = "0x1D05D68", Offset = "0x1D05D68", Length = "0x158")]
	[Token(Token = "0x6000678")]
	public virtual string ToString() { }

	[Address(RVA = "0x1D05A0C", Offset = "0x1D05A0C", Length = "0x264")]
	[Token(Token = "0x6000676")]
	protected override void Update() { }

	[Address(RVA = "0x1D0447C", Offset = "0x1D0447C", Length = "0x14C")]
	[Token(Token = "0x6000661")]
	public void UpdateModules() { }

}

