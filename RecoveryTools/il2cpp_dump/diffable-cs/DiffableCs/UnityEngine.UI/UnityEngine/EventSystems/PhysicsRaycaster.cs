namespace UnityEngine.EventSystems;

[AddComponentMenu("Event/Physics Raycaster")]
[RequireComponent(typeof(Camera))]
[Token(Token = "0x20000C6")]
public class PhysicsRaycaster : BaseRaycaster
{
	[Token(Token = "0x20000C7")]
	private class RaycastHitComparer : IComparer<RaycastHit>
	{
		[Token(Token = "0x400034E")]
		public static RaycastHitComparer instance; //Field offset: 0x0

		[Address(RVA = "0x1D0F5C0", Offset = "0x1D0F5C0", Length = "0x5C")]
		[Token(Token = "0x6000760")]
		private static RaycastHitComparer() { }

		[Address(RVA = "0x1D0F5B8", Offset = "0x1D0F5B8", Length = "0x8")]
		[Token(Token = "0x600075F")]
		public RaycastHitComparer() { }

		[Address(RVA = "0x1D0F574", Offset = "0x1D0F574", Length = "0x44")]
		[Token(Token = "0x600075E")]
		public override int Compare(RaycastHit x, RaycastHit y) { }

	}

	[Token(Token = "0x4000348")]
	protected const int kNoEventMaskSet = -1; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000349")]
	protected Camera m_EventCamera; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x400034A")]
	protected LayerMask m_EventMask; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	[Token(Token = "0x400034B")]
	protected int m_MaxRayIntersections; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400034C")]
	protected int m_LastMaxRayIntersections; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400034D")]
	private RaycastHit[] m_Hits; //Field offset: 0x40

	[Token(Token = "0x170001F5")]
	public override int depth
	{
		[Address(RVA = "0x1D0F138", Offset = "0x1D0F138", Length = "0xC4")]
		[Token(Token = "0x6000756")]
		 get { } //Length: 196
	}

	[Token(Token = "0x170001F4")]
	public virtual Camera eventCamera
	{
		[Address(RVA = "0x1D0F060", Offset = "0x1D0F060", Length = "0xD8")]
		[Token(Token = "0x6000755")]
		 get { } //Length: 216
	}

	[Token(Token = "0x170001F7")]
	public LayerMask eventMask
	{
		[Address(RVA = "0x1D0F1FC", Offset = "0x1D0F1FC", Length = "0x8")]
		[Token(Token = "0x6000758")]
		 get { } //Length: 8
		[Address(RVA = "0x1D0F204", Offset = "0x1D0F204", Length = "0x8")]
		[Token(Token = "0x6000759")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001F6")]
	public int finalEventMask
	{
		[Address(RVA = "0x1D0EF9C", Offset = "0x1D0EF9C", Length = "0xC4")]
		[Token(Token = "0x6000757")]
		 get { } //Length: 196
	}

	[Token(Token = "0x170001F8")]
	public int maxRayIntersections
	{
		[Address(RVA = "0x1D0F20C", Offset = "0x1D0F20C", Length = "0x8")]
		[Token(Token = "0x600075A")]
		 get { } //Length: 8
		[Address(RVA = "0x1D0F214", Offset = "0x1D0F214", Length = "0x8")]
		[Token(Token = "0x600075B")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1D0E690", Offset = "0x1D0E690", Length = "0x2C")]
	[Token(Token = "0x6000754")]
	protected PhysicsRaycaster() { }

	[Address(RVA = "0x1D0ECA8", Offset = "0x1D0ECA8", Length = "0x2F4")]
	[Token(Token = "0x600075C")]
	protected bool ComputeRayAndDistance(PointerEventData eventData, ref Ray ray, ref int eventDisplayIndex, ref float distanceToClipPlane) { }

	[Address(RVA = "0x1D0F138", Offset = "0x1D0F138", Length = "0xC4")]
	[Token(Token = "0x6000756")]
	public override int get_depth() { }

	[Address(RVA = "0x1D0F060", Offset = "0x1D0F060", Length = "0xD8")]
	[Token(Token = "0x6000755")]
	public virtual Camera get_eventCamera() { }

	[Address(RVA = "0x1D0F1FC", Offset = "0x1D0F1FC", Length = "0x8")]
	[Token(Token = "0x6000758")]
	public LayerMask get_eventMask() { }

	[Address(RVA = "0x1D0EF9C", Offset = "0x1D0EF9C", Length = "0xC4")]
	[Token(Token = "0x6000757")]
	public int get_finalEventMask() { }

	[Address(RVA = "0x1D0F20C", Offset = "0x1D0F20C", Length = "0x8")]
	[Token(Token = "0x600075A")]
	public int get_maxRayIntersections() { }

	[Address(RVA = "0x1D0F21C", Offset = "0x1D0F21C", Length = "0x358")]
	[Token(Token = "0x600075D")]
	public virtual void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }

	[Address(RVA = "0x1D0F204", Offset = "0x1D0F204", Length = "0x8")]
	[Token(Token = "0x6000759")]
	public void set_eventMask(LayerMask value) { }

	[Address(RVA = "0x1D0F214", Offset = "0x1D0F214", Length = "0x8")]
	[Token(Token = "0x600075B")]
	public void set_maxRayIntersections(int value) { }

}

