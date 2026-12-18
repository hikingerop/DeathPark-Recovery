namespace UnityEngine;

[Token(Token = "0x2000025")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEditor.CoreModule"})]
internal class GUILayoutGroup : GUILayoutEntry
{
	[Token(Token = "0x40000F0")]
	private static readonly GUILayoutEntry none; //Field offset: 0x0
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000DC")]
	public List<GUILayoutEntry> entries; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000DD")]
	public bool isVertical; //Field offset: 0x50
	[FieldOffset(Offset = "0x51")]
	[Token(Token = "0x40000DE")]
	public bool resetCoords; //Field offset: 0x51
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40000DF")]
	public float spacing; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000E0")]
	public bool sameSize; //Field offset: 0x58
	[FieldOffset(Offset = "0x59")]
	[Token(Token = "0x40000E1")]
	public bool isWindow; //Field offset: 0x59
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40000E2")]
	public int windowID; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000E3")]
	private int m_Cursor; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40000E4")]
	protected int m_StretchableCountX; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000E5")]
	protected int m_StretchableCountY; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40000E6")]
	protected bool m_UserSpecifiedWidth; //Field offset: 0x6C
	[FieldOffset(Offset = "0x6D")]
	[Token(Token = "0x40000E7")]
	protected bool m_UserSpecifiedHeight; //Field offset: 0x6D
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000E8")]
	protected float m_ChildMinWidth; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40000E9")]
	protected float m_ChildMaxWidth; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000EA")]
	protected float m_ChildMinHeight; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40000EB")]
	protected float m_ChildMaxHeight; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40000EC")]
	protected int m_MarginLeft; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40000ED")]
	protected int m_MarginRight; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40000EE")]
	protected int m_MarginTop; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40000EF")]
	protected int m_MarginBottom; //Field offset: 0x8C

	[Token(Token = "0x1700007C")]
	public virtual int marginBottom
	{
		[Address(RVA = "0x1A8E924", Offset = "0x1A8E924", Length = "0x8")]
		[Token(Token = "0x6000200")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000079")]
	public virtual int marginLeft
	{
		[Address(RVA = "0x1A8E90C", Offset = "0x1A8E90C", Length = "0x8")]
		[Token(Token = "0x60001FD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700007A")]
	public virtual int marginRight
	{
		[Address(RVA = "0x1A8E914", Offset = "0x1A8E914", Length = "0x8")]
		[Token(Token = "0x60001FE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700007B")]
	public virtual int marginTop
	{
		[Address(RVA = "0x1A8E91C", Offset = "0x1A8E91C", Length = "0x8")]
		[Token(Token = "0x60001FF")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A91324", Offset = "0x1A91324", Length = "0xD0")]
	[Token(Token = "0x600020C")]
	private static GUILayoutGroup() { }

	[Address(RVA = "0x1A8E92C", Offset = "0x1A8E92C", Length = "0x114")]
	[Token(Token = "0x6000201")]
	public GUILayoutGroup() { }

	[Address(RVA = "0x1A8EE28", Offset = "0x1A8EE28", Length = "0x58")]
	[Token(Token = "0x6000206")]
	public void Add(GUILayoutEntry e) { }

	[Address(RVA = "0x1A8EA40", Offset = "0x1A8EA40", Length = "0xFC")]
	[Token(Token = "0x6000202")]
	public virtual void ApplyOptions(GUILayoutOption[] options) { }

	[Address(RVA = "0x1A8EB3C", Offset = "0x1A8EB3C", Length = "0x7C")]
	[Token(Token = "0x6000203")]
	protected virtual void ApplyStyleSettings(GUIStyle style) { }

	[Address(RVA = "0x1A8FF18", Offset = "0x1A8FF18", Length = "0x6C4")]
	[Token(Token = "0x6000209")]
	public virtual void CalcHeight() { }

	[Address(RVA = "0x1A8EE80", Offset = "0x1A8EE80", Length = "0x738")]
	[Token(Token = "0x6000207")]
	public virtual void CalcWidth() { }

	[Address(RVA = "0x1A8E924", Offset = "0x1A8E924", Length = "0x8")]
	[Token(Token = "0x6000200")]
	public virtual int get_marginBottom() { }

	[Address(RVA = "0x1A8E90C", Offset = "0x1A8E90C", Length = "0x8")]
	[Token(Token = "0x60001FD")]
	public virtual int get_marginLeft() { }

	[Address(RVA = "0x1A8E914", Offset = "0x1A8E914", Length = "0x8")]
	[Token(Token = "0x60001FE")]
	public virtual int get_marginRight() { }

	[Address(RVA = "0x1A8E91C", Offset = "0x1A8E91C", Length = "0x8")]
	[Token(Token = "0x60001FF")]
	public virtual int get_marginTop() { }

	[Address(RVA = "0x1A8EBC0", Offset = "0x1A8EBC0", Length = "0x268")]
	[Token(Token = "0x6000205")]
	public GUILayoutEntry GetNext() { }

	[Address(RVA = "0x1A8EBB8", Offset = "0x1A8EBB8", Length = "0x8")]
	[Token(Token = "0x6000204")]
	public void ResetCursor() { }

	[Address(RVA = "0x1A8F5B8", Offset = "0x1A8F5B8", Length = "0x960")]
	[Token(Token = "0x6000208")]
	public virtual void SetHorizontal(float x, float width) { }

	[Address(RVA = "0x1A905DC", Offset = "0x1A905DC", Length = "0x970")]
	[Token(Token = "0x600020A")]
	public virtual void SetVertical(float y, float height) { }

	[Address(RVA = "0x1A90F4C", Offset = "0x1A90F4C", Length = "0x3D8")]
	[Token(Token = "0x600020B")]
	public virtual string ToString() { }

}

