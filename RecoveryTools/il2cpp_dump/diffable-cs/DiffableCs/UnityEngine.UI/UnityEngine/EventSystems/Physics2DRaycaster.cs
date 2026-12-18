namespace UnityEngine.EventSystems;

[AddComponentMenu("Event/Physics 2D Raycaster")]
[RequireComponent(typeof(Camera))]
[Token(Token = "0x20000C5")]
public class Physics2DRaycaster : PhysicsRaycaster
{
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000347")]
	private RaycastHit2D[] m_Hits; //Field offset: 0x48

	[Address(RVA = "0x1D0E664", Offset = "0x1D0E664", Length = "0x2C")]
	[Token(Token = "0x6000752")]
	protected Physics2DRaycaster() { }

	[Address(RVA = "0x1D0E6BC", Offset = "0x1D0E6BC", Length = "0x5EC")]
	[Token(Token = "0x6000753")]
	public virtual void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }

}

