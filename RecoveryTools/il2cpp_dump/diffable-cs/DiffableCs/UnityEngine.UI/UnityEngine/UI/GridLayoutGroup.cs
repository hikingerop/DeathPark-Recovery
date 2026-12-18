namespace UnityEngine.UI;

[AddComponentMenu("Layout/Grid Layout Group", 152)]
[Token(Token = "0x2000042")]
public class GridLayoutGroup : LayoutGroup
{
	[Token(Token = "0x2000044")]
	internal enum Axis
	{
		Horizontal = 0,
		Vertical = 1,
	}

	[Token(Token = "0x2000045")]
	internal enum Constraint
	{
		Flexible = 0,
		FixedColumnCount = 1,
		FixedRowCount = 2,
	}

	[Token(Token = "0x2000043")]
	internal enum Corner
	{
		UpperLeft = 0,
		UpperRight = 1,
		LowerLeft = 2,
		LowerRight = 3,
	}

	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x4000158")]
	protected Corner m_StartCorner; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[SerializeField]
	[Token(Token = "0x4000159")]
	protected Axis m_StartAxis; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x400015A")]
	protected Vector2 m_CellSize; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	[Token(Token = "0x400015B")]
	protected Vector2 m_Spacing; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	[Token(Token = "0x400015C")]
	protected Constraint m_Constraint; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[SerializeField]
	[Token(Token = "0x400015D")]
	protected int m_ConstraintCount; //Field offset: 0x7C

	[Token(Token = "0x170000AA")]
	public Vector2 cellSize
	{
		[Address(RVA = "0x1CE4CCC", Offset = "0x1CE4CCC", Length = "0x8")]
		[Token(Token = "0x600028A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE4CD4", Offset = "0x1CE4CD4", Length = "0x70")]
		[Token(Token = "0x600028B")]
		 set { } //Length: 112
	}

	[Token(Token = "0x170000AC")]
	public Constraint constraint
	{
		[Address(RVA = "0x1CE4DBC", Offset = "0x1CE4DBC", Length = "0x8")]
		[Token(Token = "0x600028E")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE4DC4", Offset = "0x1CE4DC4", Length = "0x64")]
		[Token(Token = "0x600028F")]
		 set { } //Length: 100
	}

	[Token(Token = "0x170000AD")]
	public int constraintCount
	{
		[Address(RVA = "0x1CE4E28", Offset = "0x1CE4E28", Length = "0x8")]
		[Token(Token = "0x6000290")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE4E30", Offset = "0x1CE4E30", Length = "0x6C")]
		[Token(Token = "0x6000291")]
		 set { } //Length: 108
	}

	[Token(Token = "0x170000AB")]
	public Vector2 spacing
	{
		[Address(RVA = "0x1CE4D44", Offset = "0x1CE4D44", Length = "0x8")]
		[Token(Token = "0x600028C")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE4D4C", Offset = "0x1CE4D4C", Length = "0x70")]
		[Token(Token = "0x600028D")]
		 set { } //Length: 112
	}

	[Token(Token = "0x170000A9")]
	public Axis startAxis
	{
		[Address(RVA = "0x1CE4C60", Offset = "0x1CE4C60", Length = "0x8")]
		[Token(Token = "0x6000288")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE4C68", Offset = "0x1CE4C68", Length = "0x64")]
		[Token(Token = "0x6000289")]
		 set { } //Length: 100
	}

	[Token(Token = "0x170000A8")]
	public Corner startCorner
	{
		[Address(RVA = "0x1CE4BF4", Offset = "0x1CE4BF4", Length = "0x8")]
		[Token(Token = "0x6000286")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE4BFC", Offset = "0x1CE4BFC", Length = "0x64")]
		[Token(Token = "0x6000287")]
		 set { } //Length: 100
	}

	[Address(RVA = "0x1CE4E9C", Offset = "0x1CE4E9C", Length = "0x68")]
	[Token(Token = "0x6000292")]
	protected GridLayoutGroup() { }

	[Address(RVA = "0x1CE5028", Offset = "0x1CE5028", Length = "0x1C0")]
	[Token(Token = "0x6000293")]
	public virtual void CalculateLayoutInputHorizontal() { }

	[Address(RVA = "0x1CE5610", Offset = "0x1CE5610", Length = "0x214")]
	[Token(Token = "0x6000294")]
	public virtual void CalculateLayoutInputVertical() { }

	[Address(RVA = "0x1CE4CCC", Offset = "0x1CE4CCC", Length = "0x8")]
	[Token(Token = "0x600028A")]
	public Vector2 get_cellSize() { }

	[Address(RVA = "0x1CE4DBC", Offset = "0x1CE4DBC", Length = "0x8")]
	[Token(Token = "0x600028E")]
	public Constraint get_constraint() { }

	[Address(RVA = "0x1CE4E28", Offset = "0x1CE4E28", Length = "0x8")]
	[Token(Token = "0x6000290")]
	public int get_constraintCount() { }

	[Address(RVA = "0x1CE4D44", Offset = "0x1CE4D44", Length = "0x8")]
	[Token(Token = "0x600028C")]
	public Vector2 get_spacing() { }

	[Address(RVA = "0x1CE4C60", Offset = "0x1CE4C60", Length = "0x8")]
	[Token(Token = "0x6000288")]
	public Axis get_startAxis() { }

	[Address(RVA = "0x1CE4BF4", Offset = "0x1CE4BF4", Length = "0x8")]
	[Token(Token = "0x6000286")]
	public Corner get_startCorner() { }

	[Address(RVA = "0x1CE4CD4", Offset = "0x1CE4CD4", Length = "0x70")]
	[Token(Token = "0x600028B")]
	public void set_cellSize(Vector2 value) { }

	[Address(RVA = "0x1CE4DC4", Offset = "0x1CE4DC4", Length = "0x64")]
	[Token(Token = "0x600028F")]
	public void set_constraint(Constraint value) { }

	[Address(RVA = "0x1CE4E30", Offset = "0x1CE4E30", Length = "0x6C")]
	[Token(Token = "0x6000291")]
	public void set_constraintCount(int value) { }

	[Address(RVA = "0x1CE4D4C", Offset = "0x1CE4D4C", Length = "0x70")]
	[Token(Token = "0x600028D")]
	public void set_spacing(Vector2 value) { }

	[Address(RVA = "0x1CE4C68", Offset = "0x1CE4C68", Length = "0x64")]
	[Token(Token = "0x6000289")]
	public void set_startAxis(Axis value) { }

	[Address(RVA = "0x1CE4BFC", Offset = "0x1CE4BFC", Length = "0x64")]
	[Token(Token = "0x6000287")]
	public void set_startCorner(Corner value) { }

	[Address(RVA = "0x1CE58D0", Offset = "0x1CE58D0", Length = "0x760")]
	[Token(Token = "0x6000297")]
	private void SetCellsAlongAxis(int axis) { }

	[Address(RVA = "0x1CE58C8", Offset = "0x1CE58C8", Length = "0x8")]
	[Token(Token = "0x6000295")]
	public virtual void SetLayoutHorizontal() { }

	[Address(RVA = "0x1CE6030", Offset = "0x1CE6030", Length = "0x8")]
	[Token(Token = "0x6000296")]
	public virtual void SetLayoutVertical() { }

}

