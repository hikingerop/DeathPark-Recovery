namespace UnityEngine.EventSystems;

[Token(Token = "0x20000C4")]
public abstract class BaseRaycaster : UIBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000346")]
	private BaseRaycaster m_RootRaycaster; //Field offset: 0x20

	[Token(Token = "0x170001EF")]
	public abstract Camera eventCamera
	{
		[Token(Token = "0x6000747")]
		 get { } //Length: 0
	}

	[Obsolete("Please use sortOrderPriority and renderOrderPriority", False)]
	[Token(Token = "0x170001F0")]
	public override int priority
	{
		[Address(RVA = "0x1D0E3C0", Offset = "0x1D0E3C0", Length = "0x8")]
		[Token(Token = "0x6000748")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001F2")]
	public override int renderOrderPriority
	{
		[Address(RVA = "0x1D0E3D0", Offset = "0x1D0E3D0", Length = "0x8")]
		[Token(Token = "0x600074A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001F3")]
	public BaseRaycaster rootRaycaster
	{
		[Address(RVA = "0x1D04A24", Offset = "0x1D04A24", Length = "0xB8")]
		[Token(Token = "0x600074B")]
		 get { } //Length: 184
	}

	[Token(Token = "0x170001F1")]
	public override int sortOrderPriority
	{
		[Address(RVA = "0x1D0E3C8", Offset = "0x1D0E3C8", Length = "0x8")]
		[Token(Token = "0x6000749")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1D02D18", Offset = "0x1D02D18", Length = "0x8")]
	[Token(Token = "0x6000751")]
	protected BaseRaycaster() { }

	[Token(Token = "0x6000747")]
	public abstract Camera get_eventCamera() { }

	[Address(RVA = "0x1D0E3C0", Offset = "0x1D0E3C0", Length = "0x8")]
	[Token(Token = "0x6000748")]
	public override int get_priority() { }

	[Address(RVA = "0x1D0E3D0", Offset = "0x1D0E3D0", Length = "0x8")]
	[Token(Token = "0x600074A")]
	public override int get_renderOrderPriority() { }

	[Address(RVA = "0x1D04A24", Offset = "0x1D04A24", Length = "0xB8")]
	[Token(Token = "0x600074B")]
	public BaseRaycaster get_rootRaycaster() { }

	[Address(RVA = "0x1D0E3C8", Offset = "0x1D0E3C8", Length = "0x8")]
	[Token(Token = "0x6000749")]
	public override int get_sortOrderPriority() { }

	[Address(RVA = "0x1D0E64C", Offset = "0x1D0E64C", Length = "0x8")]
	[Token(Token = "0x600074F")]
	protected virtual void OnCanvasHierarchyChanged() { }

	[Address(RVA = "0x1D0E5F8", Offset = "0x1D0E5F8", Length = "0x54")]
	[Token(Token = "0x600074E")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1D0E5A4", Offset = "0x1D0E5A4", Length = "0x54")]
	[Token(Token = "0x600074D")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1D0E658", Offset = "0x1D0E658", Length = "0x8")]
	[Token(Token = "0x6000750")]
	protected virtual void OnTransformParentChanged() { }

	[Token(Token = "0x6000746")]
	public abstract void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }

	[Address(RVA = "0x1D0E3D8", Offset = "0x1D0E3D8", Length = "0x1CC")]
	[Token(Token = "0x600074C")]
	public virtual string ToString() { }

}

