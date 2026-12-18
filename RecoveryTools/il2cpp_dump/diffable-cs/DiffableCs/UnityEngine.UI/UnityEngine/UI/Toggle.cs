namespace UnityEngine.UI;

[AddComponentMenu("UI/Toggle", 30)]
[RequireComponent(typeof(RectTransform))]
[Token(Token = "0x2000075")]
public class Toggle : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICanvasElement
{
	[Token(Token = "0x2000077")]
	internal class ToggleEvent : UnityEvent<Boolean>
	{

		[Address(RVA = "0x1CFB3C4", Offset = "0x1CFB3C4", Length = "0x48")]
		[Token(Token = "0x60004ED")]
		public ToggleEvent() { }

	}

	[Token(Token = "0x2000076")]
	internal enum ToggleTransition
	{
		None = 0,
		Fade = 1,
	}

	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x400024F")]
	public ToggleTransition toggleTransition; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x4000250")]
	public Graphic graphic; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	[Token(Token = "0x4000251")]
	private ToggleGroup m_Group; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4000252")]
	public ToggleEvent onValueChanged; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	[Token(Token = "0x4000253")]
	[Tooltip("Is the toggle currently on or off?")]
	private bool m_IsOn; //Field offset: 0x120

	[Token(Token = "0x1700014E")]
	public ToggleGroup group
	{
		[Address(RVA = "0x1CFB110", Offset = "0x1CFB110", Length = "0x8")]
		[Token(Token = "0x60004D8")]
		 get { } //Length: 8
		[Address(RVA = "0x1CFB118", Offset = "0x1CFB118", Length = "0x20")]
		[Token(Token = "0x60004D9")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700014F")]
	public bool isOn
	{
		[Address(RVA = "0x1CFBD9C", Offset = "0x1CFBD9C", Length = "0x8")]
		[Token(Token = "0x60004E3")]
		 get { } //Length: 8
		[Address(RVA = "0x1CFBDA4", Offset = "0x1CFBDA4", Length = "0x8")]
		[Token(Token = "0x60004E4")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CFB338", Offset = "0x1CFB338", Length = "0x8C")]
	[Token(Token = "0x60004DA")]
	protected Toggle() { }

	[Address(RVA = "0x1CFB110", Offset = "0x1CFB110", Length = "0x8")]
	[Token(Token = "0x60004D8")]
	public ToggleGroup get_group() { }

	[Address(RVA = "0x1CFBD9C", Offset = "0x1CFBD9C", Length = "0x8")]
	[Token(Token = "0x60004E3")]
	public bool get_isOn() { }

	[Address(RVA = "0x1CFB414", Offset = "0x1CFB414", Length = "0x4")]
	[Token(Token = "0x60004DD")]
	public override void GraphicUpdateComplete() { }

	[Address(RVA = "0x1CFBEFC", Offset = "0x1CFBEFC", Length = "0x54")]
	[Token(Token = "0x60004E9")]
	private void InternalToggle() { }

	[Address(RVA = "0x1CFB410", Offset = "0x1CFB410", Length = "0x4")]
	[Token(Token = "0x60004DC")]
	public override void LayoutComplete() { }

	[Address(RVA = "0x1CFB418", Offset = "0x1CFB418", Length = "0x80")]
	[Token(Token = "0x60004DE")]
	protected virtual void OnDestroy() { }

	[Address(RVA = "0x1CFB8A4", Offset = "0x1CFB8A4", Length = "0x124")]
	[Token(Token = "0x60004E1")]
	protected virtual void OnDidApplyAnimationProperties() { }

	[Address(RVA = "0x1CFB884", Offset = "0x1CFB884", Length = "0x20")]
	[Token(Token = "0x60004E0")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CFB858", Offset = "0x1CFB858", Length = "0x2C")]
	[Token(Token = "0x60004DF")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CFBF50", Offset = "0x1CFBF50", Length = "0x1C")]
	[Token(Token = "0x60004EA")]
	public override void OnPointerClick(PointerEventData eventData) { }

	[Address(RVA = "0x1CFBF6C", Offset = "0x1CFBF6C", Length = "0x4")]
	[Token(Token = "0x60004EB")]
	public override void OnSubmit(BaseEventData eventData) { }

	[Address(RVA = "0x1CFB274", Offset = "0x1CFB274", Length = "0xC4")]
	[Token(Token = "0x60004E7")]
	private void PlayEffect(bool instant) { }

	[Address(RVA = "0x1CFB40C", Offset = "0x1CFB40C", Length = "0x4")]
	[Token(Token = "0x60004DB")]
	public override void Rebuild(CanvasUpdate executing) { }

	[Address(RVA = "0x1CFB9C8", Offset = "0x1CFB9C8", Length = "0x170")]
	[Token(Token = "0x60004E6")]
	private void Set(bool value, bool sendCallback = true) { }

	[Address(RVA = "0x1CFB118", Offset = "0x1CFB118", Length = "0x20")]
	[Token(Token = "0x60004D9")]
	public void set_group(ToggleGroup value) { }

	[Address(RVA = "0x1CFBDA4", Offset = "0x1CFBDA4", Length = "0x8")]
	[Token(Token = "0x60004E4")]
	public void set_isOn(bool value) { }

	[Address(RVA = "0x1CFBDAC", Offset = "0x1CFBDAC", Length = "0x8")]
	[Token(Token = "0x60004E5")]
	public void SetIsOnWithoutNotify(bool value) { }

	[Address(RVA = "0x1CFB138", Offset = "0x1CFB138", Length = "0x13C")]
	[Token(Token = "0x60004E2")]
	private void SetToggleGroup(ToggleGroup newGroup, bool setMemberValue) { }

	[Address(RVA = "0x1CFBEF4", Offset = "0x1CFBEF4", Length = "0x8")]
	[Token(Token = "0x60004E8")]
	protected virtual void Start() { }

	[Address(RVA = "0x1CFBF70", Offset = "0x1CFBF70", Length = "0x8")]
	[Token(Token = "0x60004EC")]
	private override Transform UnityEngine.UI.ICanvasElement.get_transform() { }

}

