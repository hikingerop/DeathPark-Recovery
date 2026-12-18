namespace UnityEngine.EventSystems;

[Token(Token = "0x20000C8")]
public struct RaycastResult
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400034F")]
	private GameObject m_GameObject; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000350")]
	public BaseRaycaster module; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000351")]
	public float distance; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000352")]
	public float index; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000353")]
	public int depth; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000354")]
	public int sortingGroupID; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000355")]
	public int sortingGroupOrder; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000356")]
	public int sortingLayer; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000357")]
	public int sortingOrder; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000358")]
	public Vector3 worldPosition; //Field offset: 0x2C
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000359")]
	public Vector3 worldNormal; //Field offset: 0x38
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400035A")]
	public Vector2 screenPosition; //Field offset: 0x44
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400035B")]
	public int displayIndex; //Field offset: 0x4C

	[Token(Token = "0x170001F9")]
	public GameObject gameObject
	{
		[Address(RVA = "0x1D0F61C", Offset = "0x1D0F61C", Length = "0x8")]
		[Token(Token = "0x6000761")]
		 get { } //Length: 8
		[Address(RVA = "0x1D0F624", Offset = "0x1D0F624", Length = "0x8")]
		[Token(Token = "0x6000762")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001FA")]
	public bool isValid
	{
		[Address(RVA = "0x1D0F62C", Offset = "0x1D0F62C", Length = "0x98")]
		[Token(Token = "0x6000763")]
		 get { } //Length: 152
	}

	[Address(RVA = "0x1D0F6C4", Offset = "0x1D0F6C4", Length = "0xA8")]
	[Token(Token = "0x6000764")]
	public void Clear() { }

	[Address(RVA = "0x1D0F61C", Offset = "0x1D0F61C", Length = "0x8")]
	[Token(Token = "0x6000761")]
	public GameObject get_gameObject() { }

	[Address(RVA = "0x1D0F62C", Offset = "0x1D0F62C", Length = "0x98")]
	[Token(Token = "0x6000763")]
	public bool get_isValid() { }

	[Address(RVA = "0x1D0F624", Offset = "0x1D0F624", Length = "0x8")]
	[Token(Token = "0x6000762")]
	public void set_gameObject(GameObject value) { }

	[Address(RVA = "0x1D03D10", Offset = "0x1D03D10", Length = "0x430")]
	[Token(Token = "0x6000765")]
	public virtual string ToString() { }

}

