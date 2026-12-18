namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200000D")]
public class BallTouchZone : MonoBehaviour, IPointerExitHandler, IEventSystemHandler, IPointerEnterHandler
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400002A")]
	private RenderMode <ParentCanvasRenderMode>k__BackingField; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400002B")]
	public RectTransform BallMover; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400002C")]
	protected bool _holding; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400002D")]
	protected PointerEventData _pointerEventData; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400002E")]
	protected Vector3 _newPosition; //Field offset: 0x40
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400002F")]
	protected Canvas _canvas; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000030")]
	protected float _initialZPosition; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000031")]
	protected Vector2 _workPosition; //Field offset: 0x5C

	[Token(Token = "0x17000005")]
	public RenderMode ParentCanvasRenderMode
	{
		[Address(RVA = "0x111813C", Offset = "0x111813C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600002A")]
		 get { } //Length: 8
		[Address(RVA = "0x1118144", Offset = "0x1118144", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600002B")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1118408", Offset = "0x1118408", Length = "0x8")]
	[Token(Token = "0x6000032")]
	public BallTouchZone() { }

	[Address(RVA = "0x111813C", Offset = "0x111813C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600002A")]
	public RenderMode get_ParentCanvasRenderMode() { }

	[Address(RVA = "0x11182BC", Offset = "0x11182BC", Length = "0x134")]
	[Token(Token = "0x600002F")]
	protected override Vector3 GetWorldPosition(Vector3 testPosition) { }

	[Address(RVA = "0x1118158", Offset = "0x1118158", Length = "0xA4")]
	[Token(Token = "0x600002D")]
	protected override void Initialization() { }

	[Address(RVA = "0x11183F0", Offset = "0x11183F0", Length = "0x10")]
	[Token(Token = "0x6000030")]
	public override void OnPointerEnter(PointerEventData data) { }

	[Address(RVA = "0x1118400", Offset = "0x1118400", Length = "0x8")]
	[Token(Token = "0x6000031")]
	public override void OnPointerExit(PointerEventData data) { }

	[Address(RVA = "0x1118144", Offset = "0x1118144", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600002B")]
	protected void set_ParentCanvasRenderMode(RenderMode value) { }

	[Address(RVA = "0x111814C", Offset = "0x111814C", Length = "0xC")]
	[Token(Token = "0x600002C")]
	protected override void Start() { }

	[Address(RVA = "0x11181FC", Offset = "0x11181FC", Length = "0xC0")]
	[Token(Token = "0x600002E")]
	protected override void Update() { }

}

