namespace UnityEngine.UI;

[Token(Token = "0x200005C")]
public struct Navigation : IEquatable<Navigation>
{
	[Flags]
	[Token(Token = "0x200005D")]
	internal enum Mode
	{
		None = 0,
		Horizontal = 1,
		Vertical = 2,
		Automatic = 3,
		Explicit = 4,
	}

	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x40001A6")]
	private Mode m_Mode; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[SerializeField]
	[Token(Token = "0x40001A7")]
	[Tooltip("Enables navigation to wrap around from last to first or first to last element. Does not work for automatic grid navigation")]
	private bool m_WrapAround; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[SerializeField]
	[Token(Token = "0x40001A8")]
	private Selectable m_SelectOnUp; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x40001A9")]
	private Selectable m_SelectOnDown; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x40001AA")]
	private Selectable m_SelectOnLeft; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40001AB")]
	private Selectable m_SelectOnRight; //Field offset: 0x20

	[Token(Token = "0x170000E2")]
	public static Navigation defaultNavigation
	{
		[Address(RVA = "0x1CED6C4", Offset = "0x1CED6C4", Length = "0x1C")]
		[Token(Token = "0x6000376")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170000DC")]
	public Mode mode
	{
		[Address(RVA = "0x1CED664", Offset = "0x1CED664", Length = "0x8")]
		[Token(Token = "0x600036A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CED66C", Offset = "0x1CED66C", Length = "0x8")]
		[Token(Token = "0x600036B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000DF")]
	public Selectable selectOnDown
	{
		[Address(RVA = "0x1CED694", Offset = "0x1CED694", Length = "0x8")]
		[Token(Token = "0x6000370")]
		 get { } //Length: 8
		[Address(RVA = "0x1CED69C", Offset = "0x1CED69C", Length = "0x8")]
		[Token(Token = "0x6000371")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000E0")]
	public Selectable selectOnLeft
	{
		[Address(RVA = "0x1CED6A4", Offset = "0x1CED6A4", Length = "0x8")]
		[Token(Token = "0x6000372")]
		 get { } //Length: 8
		[Address(RVA = "0x1CED6AC", Offset = "0x1CED6AC", Length = "0x8")]
		[Token(Token = "0x6000373")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000E1")]
	public Selectable selectOnRight
	{
		[Address(RVA = "0x1CED6B4", Offset = "0x1CED6B4", Length = "0x8")]
		[Token(Token = "0x6000374")]
		 get { } //Length: 8
		[Address(RVA = "0x1CED6BC", Offset = "0x1CED6BC", Length = "0x8")]
		[Token(Token = "0x6000375")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000DE")]
	public Selectable selectOnUp
	{
		[Address(RVA = "0x1CED684", Offset = "0x1CED684", Length = "0x8")]
		[Token(Token = "0x600036E")]
		 get { } //Length: 8
		[Address(RVA = "0x1CED68C", Offset = "0x1CED68C", Length = "0x8")]
		[Token(Token = "0x600036F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000DD")]
	public bool wrapAround
	{
		[Address(RVA = "0x1CED674", Offset = "0x1CED674", Length = "0x8")]
		[Token(Token = "0x600036C")]
		 get { } //Length: 8
		[Address(RVA = "0x1CED67C", Offset = "0x1CED67C", Length = "0x8")]
		[Token(Token = "0x600036D")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CED6E0", Offset = "0x1CED6E0", Length = "0x118")]
	[Token(Token = "0x6000377")]
	public override bool Equals(Navigation other) { }

	[Address(RVA = "0x1CED6C4", Offset = "0x1CED6C4", Length = "0x1C")]
	[Token(Token = "0x6000376")]
	public static Navigation get_defaultNavigation() { }

	[Address(RVA = "0x1CED664", Offset = "0x1CED664", Length = "0x8")]
	[Token(Token = "0x600036A")]
	public Mode get_mode() { }

	[Address(RVA = "0x1CED694", Offset = "0x1CED694", Length = "0x8")]
	[Token(Token = "0x6000370")]
	public Selectable get_selectOnDown() { }

	[Address(RVA = "0x1CED6A4", Offset = "0x1CED6A4", Length = "0x8")]
	[Token(Token = "0x6000372")]
	public Selectable get_selectOnLeft() { }

	[Address(RVA = "0x1CED6B4", Offset = "0x1CED6B4", Length = "0x8")]
	[Token(Token = "0x6000374")]
	public Selectable get_selectOnRight() { }

	[Address(RVA = "0x1CED684", Offset = "0x1CED684", Length = "0x8")]
	[Token(Token = "0x600036E")]
	public Selectable get_selectOnUp() { }

	[Address(RVA = "0x1CED674", Offset = "0x1CED674", Length = "0x8")]
	[Token(Token = "0x600036C")]
	public bool get_wrapAround() { }

	[Address(RVA = "0x1CED66C", Offset = "0x1CED66C", Length = "0x8")]
	[Token(Token = "0x600036B")]
	public void set_mode(Mode value) { }

	[Address(RVA = "0x1CED69C", Offset = "0x1CED69C", Length = "0x8")]
	[Token(Token = "0x6000371")]
	public void set_selectOnDown(Selectable value) { }

	[Address(RVA = "0x1CED6AC", Offset = "0x1CED6AC", Length = "0x8")]
	[Token(Token = "0x6000373")]
	public void set_selectOnLeft(Selectable value) { }

	[Address(RVA = "0x1CED6BC", Offset = "0x1CED6BC", Length = "0x8")]
	[Token(Token = "0x6000375")]
	public void set_selectOnRight(Selectable value) { }

	[Address(RVA = "0x1CED68C", Offset = "0x1CED68C", Length = "0x8")]
	[Token(Token = "0x600036F")]
	public void set_selectOnUp(Selectable value) { }

	[Address(RVA = "0x1CED67C", Offset = "0x1CED67C", Length = "0x8")]
	[Token(Token = "0x600036D")]
	public void set_wrapAround(bool value) { }

}

