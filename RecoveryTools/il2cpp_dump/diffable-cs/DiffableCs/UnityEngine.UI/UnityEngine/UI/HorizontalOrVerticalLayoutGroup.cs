namespace UnityEngine.UI;

[ExecuteAlways]
[Token(Token = "0x2000047")]
public abstract class HorizontalOrVerticalLayoutGroup : LayoutGroup
{
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x400016A")]
	protected float m_Spacing; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[SerializeField]
	[Token(Token = "0x400016B")]
	protected bool m_ChildForceExpandWidth; //Field offset: 0x64
	[FieldOffset(Offset = "0x65")]
	[SerializeField]
	[Token(Token = "0x400016C")]
	protected bool m_ChildForceExpandHeight; //Field offset: 0x65
	[FieldOffset(Offset = "0x66")]
	[SerializeField]
	[Token(Token = "0x400016D")]
	protected bool m_ChildControlWidth; //Field offset: 0x66
	[FieldOffset(Offset = "0x67")]
	[SerializeField]
	[Token(Token = "0x400016E")]
	protected bool m_ChildControlHeight; //Field offset: 0x67
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x400016F")]
	protected bool m_ChildScaleWidth; //Field offset: 0x68
	[FieldOffset(Offset = "0x69")]
	[SerializeField]
	[Token(Token = "0x4000170")]
	protected bool m_ChildScaleHeight; //Field offset: 0x69
	[FieldOffset(Offset = "0x6A")]
	[SerializeField]
	[Token(Token = "0x4000171")]
	protected bool m_ReverseArrangement; //Field offset: 0x6A

	[Token(Token = "0x170000B2")]
	public bool childControlHeight
	{
		[Address(RVA = "0x1CE6D4C", Offset = "0x1CE6D4C", Length = "0x8")]
		[Token(Token = "0x60002A5")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE6D54", Offset = "0x1CE6D54", Length = "0x68")]
		[Token(Token = "0x60002A6")]
		 set { } //Length: 104
	}

	[Token(Token = "0x170000B1")]
	public bool childControlWidth
	{
		[Address(RVA = "0x1CE6CDC", Offset = "0x1CE6CDC", Length = "0x8")]
		[Token(Token = "0x60002A3")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE6CE4", Offset = "0x1CE6CE4", Length = "0x68")]
		[Token(Token = "0x60002A4")]
		 set { } //Length: 104
	}

	[Token(Token = "0x170000B0")]
	public bool childForceExpandHeight
	{
		[Address(RVA = "0x1CE6C6C", Offset = "0x1CE6C6C", Length = "0x8")]
		[Token(Token = "0x60002A1")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE6C74", Offset = "0x1CE6C74", Length = "0x68")]
		[Token(Token = "0x60002A2")]
		 set { } //Length: 104
	}

	[Token(Token = "0x170000AF")]
	public bool childForceExpandWidth
	{
		[Address(RVA = "0x1CE6BFC", Offset = "0x1CE6BFC", Length = "0x8")]
		[Token(Token = "0x600029F")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE6C04", Offset = "0x1CE6C04", Length = "0x68")]
		[Token(Token = "0x60002A0")]
		 set { } //Length: 104
	}

	[Token(Token = "0x170000B4")]
	public bool childScaleHeight
	{
		[Address(RVA = "0x1CE6E2C", Offset = "0x1CE6E2C", Length = "0x8")]
		[Token(Token = "0x60002A9")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE6E34", Offset = "0x1CE6E34", Length = "0x68")]
		[Token(Token = "0x60002AA")]
		 set { } //Length: 104
	}

	[Token(Token = "0x170000B3")]
	public bool childScaleWidth
	{
		[Address(RVA = "0x1CE6DBC", Offset = "0x1CE6DBC", Length = "0x8")]
		[Token(Token = "0x60002A7")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE6DC4", Offset = "0x1CE6DC4", Length = "0x68")]
		[Token(Token = "0x60002A8")]
		 set { } //Length: 104
	}

	[Token(Token = "0x170000B5")]
	public bool reverseArrangement
	{
		[Address(RVA = "0x1CE6E9C", Offset = "0x1CE6E9C", Length = "0x8")]
		[Token(Token = "0x60002AB")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE6EA4", Offset = "0x1CE6EA4", Length = "0x68")]
		[Token(Token = "0x60002AC")]
		 set { } //Length: 104
	}

	[Token(Token = "0x170000AE")]
	public float spacing
	{
		[Address(RVA = "0x1CE6B90", Offset = "0x1CE6B90", Length = "0x8")]
		[Token(Token = "0x600029D")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE6B98", Offset = "0x1CE6B98", Length = "0x64")]
		[Token(Token = "0x600029E")]
		 set { } //Length: 100
	}

	[Address(RVA = "0x1CE6244", Offset = "0x1CE6244", Length = "0xC")]
	[Token(Token = "0x60002B0")]
	protected HorizontalOrVerticalLayoutGroup() { }

	[Address(RVA = "0x1CE6270", Offset = "0x1CE6270", Length = "0x2A8")]
	[Token(Token = "0x60002AD")]
	protected void CalcAlongAxis(int axis, bool isVertical) { }

	[Address(RVA = "0x1CE6D4C", Offset = "0x1CE6D4C", Length = "0x8")]
	[Token(Token = "0x60002A5")]
	public bool get_childControlHeight() { }

	[Address(RVA = "0x1CE6CDC", Offset = "0x1CE6CDC", Length = "0x8")]
	[Token(Token = "0x60002A3")]
	public bool get_childControlWidth() { }

	[Address(RVA = "0x1CE6C6C", Offset = "0x1CE6C6C", Length = "0x8")]
	[Token(Token = "0x60002A1")]
	public bool get_childForceExpandHeight() { }

	[Address(RVA = "0x1CE6BFC", Offset = "0x1CE6BFC", Length = "0x8")]
	[Token(Token = "0x600029F")]
	public bool get_childForceExpandWidth() { }

	[Address(RVA = "0x1CE6E2C", Offset = "0x1CE6E2C", Length = "0x8")]
	[Token(Token = "0x60002A9")]
	public bool get_childScaleHeight() { }

	[Address(RVA = "0x1CE6DBC", Offset = "0x1CE6DBC", Length = "0x8")]
	[Token(Token = "0x60002A7")]
	public bool get_childScaleWidth() { }

	[Address(RVA = "0x1CE6E9C", Offset = "0x1CE6E9C", Length = "0x8")]
	[Token(Token = "0x60002AB")]
	public bool get_reverseArrangement() { }

	[Address(RVA = "0x1CE6B90", Offset = "0x1CE6B90", Length = "0x8")]
	[Token(Token = "0x600029D")]
	public float get_spacing() { }

	[Address(RVA = "0x1CE6F0C", Offset = "0x1CE6F0C", Length = "0x11C")]
	[Token(Token = "0x60002AF")]
	private void GetChildSizes(RectTransform child, int axis, bool controlSize, bool childForceExpand, out float min, out float preferred, out float flexible) { }

	[Address(RVA = "0x1CE6D54", Offset = "0x1CE6D54", Length = "0x68")]
	[Token(Token = "0x60002A6")]
	public void set_childControlHeight(bool value) { }

	[Address(RVA = "0x1CE6CE4", Offset = "0x1CE6CE4", Length = "0x68")]
	[Token(Token = "0x60002A4")]
	public void set_childControlWidth(bool value) { }

	[Address(RVA = "0x1CE6C74", Offset = "0x1CE6C74", Length = "0x68")]
	[Token(Token = "0x60002A2")]
	public void set_childForceExpandHeight(bool value) { }

	[Address(RVA = "0x1CE6C04", Offset = "0x1CE6C04", Length = "0x68")]
	[Token(Token = "0x60002A0")]
	public void set_childForceExpandWidth(bool value) { }

	[Address(RVA = "0x1CE6E34", Offset = "0x1CE6E34", Length = "0x68")]
	[Token(Token = "0x60002AA")]
	public void set_childScaleHeight(bool value) { }

	[Address(RVA = "0x1CE6DC4", Offset = "0x1CE6DC4", Length = "0x68")]
	[Token(Token = "0x60002A8")]
	public void set_childScaleWidth(bool value) { }

	[Address(RVA = "0x1CE6EA4", Offset = "0x1CE6EA4", Length = "0x68")]
	[Token(Token = "0x60002AC")]
	public void set_reverseArrangement(bool value) { }

	[Address(RVA = "0x1CE6B98", Offset = "0x1CE6B98", Length = "0x64")]
	[Token(Token = "0x600029E")]
	public void set_spacing(float value) { }

	[Address(RVA = "0x1CE6530", Offset = "0x1CE6530", Length = "0x654")]
	[Token(Token = "0x60002AE")]
	protected void SetChildrenAlongAxis(int axis, bool isVertical) { }

}

