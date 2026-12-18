namespace UnityEngine.ProBuilder.Shapes;

[Shape("Stairs")]
[Token(Token = "0x2000096")]
public class Stairs : Shape
{
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x40002AB")]
	private StepGenerationType m_StepGenerationType; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Min(0.01)]
	[SerializeField]
	[Token(Token = "0x40002AC")]
	private float m_StepsHeight; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Range(1, 256)]
	[SerializeField]
	[Token(Token = "0x40002AD")]
	private int m_StepsCount; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	[Token(Token = "0x40002AE")]
	private bool m_HomogeneousSteps; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Range(-360, 360)]
	[SerializeField]
	[Token(Token = "0x40002AF")]
	private float m_Circumference; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Token(Token = "0x40002B0")]
	private bool m_Sides; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Min(0)]
	[SerializeField]
	[Token(Token = "0x40002B1")]
	private float m_InnerRadius; //Field offset: 0x28

	[Token(Token = "0x170000CA")]
	internal float circumference
	{
		[Address(RVA = "0x1843DC8", Offset = "0x1843DC8", Length = "0x8")]
		[Token(Token = "0x60004BB")]
		internal get { } //Length: 8
		[Address(RVA = "0x1843DD0", Offset = "0x1843DD0", Length = "0x8")]
		[Token(Token = "0x60004BC")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170000CC")]
	internal float innerRadius
	{
		[Address(RVA = "0x1843DE8", Offset = "0x1843DE8", Length = "0x8")]
		[Token(Token = "0x60004BF")]
		internal get { } //Length: 8
		[Address(RVA = "0x1843DF0", Offset = "0x1843DF0", Length = "0x8")]
		[Token(Token = "0x60004C0")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170000CB")]
	public bool sides
	{
		[Address(RVA = "0x1843DD8", Offset = "0x1843DD8", Length = "0x8")]
		[Token(Token = "0x60004BD")]
		 get { } //Length: 8
		[Address(RVA = "0x1843DE0", Offset = "0x1843DE0", Length = "0x8")]
		[Token(Token = "0x60004BE")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000C9")]
	internal int stepsCount
	{
		[Address(RVA = "0x1843DB8", Offset = "0x1843DB8", Length = "0x8")]
		[Token(Token = "0x60004B9")]
		internal get { } //Length: 8
		[Address(RVA = "0x1843DC0", Offset = "0x1843DC0", Length = "0x8")]
		[Token(Token = "0x60004BA")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1845FBC", Offset = "0x1845FBC", Length = "0x2C")]
	[Token(Token = "0x60004C7")]
	public Stairs() { }

	[Address(RVA = "0x1843F14", Offset = "0x1843F14", Length = "0x10B4")]
	[Token(Token = "0x60004C6")]
	private Bounds BuildCurvedStairs(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Address(RVA = "0x1844FC8", Offset = "0x1844FC8", Length = "0xEB0")]
	[Token(Token = "0x60004C5")]
	private Bounds BuildStairs(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Address(RVA = "0x1843E1C", Offset = "0x1843E1C", Length = "0xAC")]
	[Token(Token = "0x60004C2")]
	public virtual void CopyShape(Shape shape) { }

	[Address(RVA = "0x1843DC8", Offset = "0x1843DC8", Length = "0x8")]
	[Token(Token = "0x60004BB")]
	internal float get_circumference() { }

	[Address(RVA = "0x1843DE8", Offset = "0x1843DE8", Length = "0x8")]
	[Token(Token = "0x60004BF")]
	internal float get_innerRadius() { }

	[Address(RVA = "0x1843DD8", Offset = "0x1843DD8", Length = "0x8")]
	[Token(Token = "0x60004BD")]
	public bool get_sides() { }

	[Address(RVA = "0x1843DB8", Offset = "0x1843DB8", Length = "0x8")]
	[Token(Token = "0x60004B9")]
	internal int get_stepsCount() { }

	[Address(RVA = "0x1843EC8", Offset = "0x1843EC8", Length = "0x4C")]
	[Token(Token = "0x60004C3")]
	public virtual Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Address(RVA = "0x1843DD0", Offset = "0x1843DD0", Length = "0x8")]
	[Token(Token = "0x60004BC")]
	internal void set_circumference(float value) { }

	[Address(RVA = "0x1843DF0", Offset = "0x1843DF0", Length = "0x8")]
	[Token(Token = "0x60004C0")]
	internal void set_innerRadius(float value) { }

	[Address(RVA = "0x1843DE0", Offset = "0x1843DE0", Length = "0x8")]
	[Token(Token = "0x60004BE")]
	public void set_sides(bool value) { }

	[Address(RVA = "0x1843DC0", Offset = "0x1843DC0", Length = "0x8")]
	[Token(Token = "0x60004BA")]
	internal void set_stepsCount(int value) { }

	[Address(RVA = "0x1843DF8", Offset = "0x1843DF8", Length = "0x24")]
	[Token(Token = "0x60004C1")]
	internal virtual void SetParametersToBuiltInShape() { }

	[Address(RVA = "0x1845E78", Offset = "0x1845E78", Length = "0x144")]
	[Token(Token = "0x60004C4")]
	public virtual Bounds UpdateBounds(ProBuilderMesh mesh, Vector3 size, Quaternion rotation, Bounds bounds) { }

}

