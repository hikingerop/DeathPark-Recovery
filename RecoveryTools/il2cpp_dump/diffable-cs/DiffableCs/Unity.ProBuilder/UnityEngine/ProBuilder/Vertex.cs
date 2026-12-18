namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000082")]
public sealed class Vertex : IEquatable<Vertex>
{
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x400026E")]
	private Vector3 m_Position; //Field offset: 0x10
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	[Token(Token = "0x400026F")]
	private Color m_Color; //Field offset: 0x1C
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	[Token(Token = "0x4000270")]
	private Vector3 m_Normal; //Field offset: 0x2C
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000271")]
	private Vector4 m_Tangent; //Field offset: 0x38
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x4000272")]
	private Vector2 m_UV0; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x4000273")]
	private Vector2 m_UV2; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x4000274")]
	private Vector4 m_UV3; //Field offset: 0x58
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x4000275")]
	private Vector4 m_UV4; //Field offset: 0x68
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	[Token(Token = "0x4000276")]
	private MeshArrays m_Attributes; //Field offset: 0x78

	[Token(Token = "0x170000B0")]
	internal MeshArrays attributes
	{
		[Address(RVA = "0x1837144", Offset = "0x1837144", Length = "0x8")]
		[Token(Token = "0x6000413")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000A9")]
	public Color color
	{
		[Address(RVA = "0x1836F78", Offset = "0x1836F78", Length = "0xC")]
		[Token(Token = "0x6000405")]
		 get { } //Length: 12
		[Address(RVA = "0x1836F84", Offset = "0x1836F84", Length = "0x18")]
		[Token(Token = "0x6000406")]
		 set { } //Length: 24
	}

	[Token(Token = "0x170000B2")]
	private bool hasColor
	{
		[Address(RVA = "0x1837168", Offset = "0x1837168", Length = "0xC")]
		[Token(Token = "0x6000417")]
		private get { } //Length: 12
		[Address(RVA = "0x1836F9C", Offset = "0x1836F9C", Length = "0x20")]
		[Token(Token = "0x6000418")]
		private set { } //Length: 32
	}

	[Token(Token = "0x170000B3")]
	private bool hasNormal
	{
		[Address(RVA = "0x1837174", Offset = "0x1837174", Length = "0xC")]
		[Token(Token = "0x6000419")]
		private get { } //Length: 12
		[Address(RVA = "0x1836FE0", Offset = "0x1836FE0", Length = "0x20")]
		[Token(Token = "0x600041A")]
		private set { } //Length: 32
	}

	[Token(Token = "0x170000B1")]
	private bool hasPosition
	{
		[Address(RVA = "0x183715C", Offset = "0x183715C", Length = "0xC")]
		[Token(Token = "0x6000415")]
		private get { } //Length: 12
		[Address(RVA = "0x1836F68", Offset = "0x1836F68", Length = "0x10")]
		[Token(Token = "0x6000416")]
		private set { } //Length: 16
	}

	[Token(Token = "0x170000B4")]
	private bool hasTangent
	{
		[Address(RVA = "0x1837180", Offset = "0x1837180", Length = "0xC")]
		[Token(Token = "0x600041B")]
		private get { } //Length: 12
		[Address(RVA = "0x1837024", Offset = "0x1837024", Length = "0x20")]
		[Token(Token = "0x600041C")]
		private set { } //Length: 32
	}

	[Token(Token = "0x170000B5")]
	private bool hasUV0
	{
		[Address(RVA = "0x183718C", Offset = "0x183718C", Length = "0xC")]
		[Token(Token = "0x600041D")]
		private get { } //Length: 12
		[Address(RVA = "0x1837060", Offset = "0x1837060", Length = "0x20")]
		[Token(Token = "0x600041E")]
		private set { } //Length: 32
	}

	[Token(Token = "0x170000B6")]
	private bool hasUV2
	{
		[Address(RVA = "0x1837198", Offset = "0x1837198", Length = "0xC")]
		[Token(Token = "0x600041F")]
		private get { } //Length: 12
		[Address(RVA = "0x183709C", Offset = "0x183709C", Length = "0x20")]
		[Token(Token = "0x6000420")]
		private set { } //Length: 32
	}

	[Token(Token = "0x170000B7")]
	private bool hasUV3
	{
		[Address(RVA = "0x18371A4", Offset = "0x18371A4", Length = "0xC")]
		[Token(Token = "0x6000421")]
		private get { } //Length: 12
		[Address(RVA = "0x18370E0", Offset = "0x18370E0", Length = "0x20")]
		[Token(Token = "0x6000422")]
		private set { } //Length: 32
	}

	[Token(Token = "0x170000B8")]
	private bool hasUV4
	{
		[Address(RVA = "0x18371B0", Offset = "0x18371B0", Length = "0xC")]
		[Token(Token = "0x6000423")]
		private get { } //Length: 12
		[Address(RVA = "0x1837124", Offset = "0x1837124", Length = "0x20")]
		[Token(Token = "0x6000424")]
		private set { } //Length: 32
	}

	[Token(Token = "0x170000AA")]
	public Vector3 normal
	{
		[Address(RVA = "0x1836FBC", Offset = "0x1836FBC", Length = "0xC")]
		[Token(Token = "0x6000407")]
		 get { } //Length: 12
		[Address(RVA = "0x1836FC8", Offset = "0x1836FC8", Length = "0x18")]
		[Token(Token = "0x6000408")]
		 set { } //Length: 24
	}

	[Token(Token = "0x170000A8")]
	public Vector3 position
	{
		[Address(RVA = "0x1836F44", Offset = "0x1836F44", Length = "0xC")]
		[Token(Token = "0x6000403")]
		 get { } //Length: 12
		[Address(RVA = "0x1836F50", Offset = "0x1836F50", Length = "0x18")]
		[Token(Token = "0x6000404")]
		 set { } //Length: 24
	}

	[Token(Token = "0x170000AB")]
	public Vector4 tangent
	{
		[Address(RVA = "0x1837000", Offset = "0x1837000", Length = "0xC")]
		[Token(Token = "0x6000409")]
		 get { } //Length: 12
		[Address(RVA = "0x183700C", Offset = "0x183700C", Length = "0x18")]
		[Token(Token = "0x600040A")]
		 set { } //Length: 24
	}

	[Token(Token = "0x170000AC")]
	public Vector2 uv0
	{
		[Address(RVA = "0x1837044", Offset = "0x1837044", Length = "0x8")]
		[Token(Token = "0x600040B")]
		 get { } //Length: 8
		[Address(RVA = "0x183704C", Offset = "0x183704C", Length = "0x14")]
		[Token(Token = "0x600040C")]
		 set { } //Length: 20
	}

	[Token(Token = "0x170000AD")]
	public Vector2 uv2
	{
		[Address(RVA = "0x1837080", Offset = "0x1837080", Length = "0x8")]
		[Token(Token = "0x600040D")]
		 get { } //Length: 8
		[Address(RVA = "0x1837088", Offset = "0x1837088", Length = "0x14")]
		[Token(Token = "0x600040E")]
		 set { } //Length: 20
	}

	[Token(Token = "0x170000AE")]
	public Vector4 uv3
	{
		[Address(RVA = "0x18370BC", Offset = "0x18370BC", Length = "0xC")]
		[Token(Token = "0x600040F")]
		 get { } //Length: 12
		[Address(RVA = "0x18370C8", Offset = "0x18370C8", Length = "0x18")]
		[Token(Token = "0x6000410")]
		 set { } //Length: 24
	}

	[Token(Token = "0x170000AF")]
	public Vector4 uv4
	{
		[Address(RVA = "0x1837100", Offset = "0x1837100", Length = "0xC")]
		[Token(Token = "0x6000411")]
		 get { } //Length: 12
		[Address(RVA = "0x183710C", Offset = "0x183710C", Length = "0x18")]
		[Token(Token = "0x6000412")]
		 set { } //Length: 24
	}

	[Address(RVA = "0x183755C", Offset = "0x183755C", Length = "0x140")]
	[Token(Token = "0x600042A")]
	public Vertex(Vertex vertex) { }

	[Address(RVA = "0x18371BC", Offset = "0x18371BC", Length = "0x8")]
	[Token(Token = "0x6000425")]
	public Vertex() { }

	[Address(RVA = "0x1837774", Offset = "0x1837774", Length = "0xF0")]
	[Token(Token = "0x600042F")]
	public void Add(Vertex b) { }

	[Address(RVA = "0x18376FC", Offset = "0x18376FC", Length = "0x78")]
	[Token(Token = "0x600042E")]
	public static Vertex Add(Vertex a, Vertex b) { }

	[Address(RVA = "0x1838FA8", Offset = "0x1838FA8", Length = "0xB80")]
	[Token(Token = "0x600043E")]
	public static Vertex Average(IList<Vertex> vertices, IList<Int32> indexes = null) { }

	[Address(RVA = "0x1837B0C", Offset = "0x1837B0C", Length = "0x44")]
	[Token(Token = "0x6000438")]
	public void Divide(float value) { }

	[Address(RVA = "0x1837A94", Offset = "0x1837A94", Length = "0x78")]
	[Token(Token = "0x6000437")]
	public static Vertex Divide(Vertex a, float value) { }

	[Address(RVA = "0x18371C4", Offset = "0x18371C4", Length = "0x70")]
	[Token(Token = "0x6000426")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x183737C", Offset = "0x183737C", Length = "0x17C")]
	[Token(Token = "0x6000428")]
	public bool Equals(Vertex other, MeshArrays mask) { }

	[Address(RVA = "0x1837234", Offset = "0x1837234", Length = "0x148")]
	[Token(Token = "0x6000427")]
	public override bool Equals(Vertex other) { }

	[Address(RVA = "0x1837144", Offset = "0x1837144", Length = "0x8")]
	[Token(Token = "0x6000413")]
	internal MeshArrays get_attributes() { }

	[Address(RVA = "0x1836F78", Offset = "0x1836F78", Length = "0xC")]
	[Token(Token = "0x6000405")]
	public Color get_color() { }

	[Address(RVA = "0x1837168", Offset = "0x1837168", Length = "0xC")]
	[Token(Token = "0x6000417")]
	private bool get_hasColor() { }

	[Address(RVA = "0x1837174", Offset = "0x1837174", Length = "0xC")]
	[Token(Token = "0x6000419")]
	private bool get_hasNormal() { }

	[Address(RVA = "0x183715C", Offset = "0x183715C", Length = "0xC")]
	[Token(Token = "0x6000415")]
	private bool get_hasPosition() { }

	[Address(RVA = "0x1837180", Offset = "0x1837180", Length = "0xC")]
	[Token(Token = "0x600041B")]
	private bool get_hasTangent() { }

	[Address(RVA = "0x183718C", Offset = "0x183718C", Length = "0xC")]
	[Token(Token = "0x600041D")]
	private bool get_hasUV0() { }

	[Address(RVA = "0x1837198", Offset = "0x1837198", Length = "0xC")]
	[Token(Token = "0x600041F")]
	private bool get_hasUV2() { }

	[Address(RVA = "0x18371A4", Offset = "0x18371A4", Length = "0xC")]
	[Token(Token = "0x6000421")]
	private bool get_hasUV3() { }

	[Address(RVA = "0x18371B0", Offset = "0x18371B0", Length = "0xC")]
	[Token(Token = "0x6000423")]
	private bool get_hasUV4() { }

	[Address(RVA = "0x1836FBC", Offset = "0x1836FBC", Length = "0xC")]
	[Token(Token = "0x6000407")]
	public Vector3 get_normal() { }

	[Address(RVA = "0x1836F44", Offset = "0x1836F44", Length = "0xC")]
	[Token(Token = "0x6000403")]
	public Vector3 get_position() { }

	[Address(RVA = "0x1837000", Offset = "0x1837000", Length = "0xC")]
	[Token(Token = "0x6000409")]
	public Vector4 get_tangent() { }

	[Address(RVA = "0x1837044", Offset = "0x1837044", Length = "0x8")]
	[Token(Token = "0x600040B")]
	public Vector2 get_uv0() { }

	[Address(RVA = "0x1837080", Offset = "0x1837080", Length = "0x8")]
	[Token(Token = "0x600040D")]
	public Vector2 get_uv2() { }

	[Address(RVA = "0x18370BC", Offset = "0x18370BC", Length = "0xC")]
	[Token(Token = "0x600040F")]
	public Vector4 get_uv3() { }

	[Address(RVA = "0x1837100", Offset = "0x1837100", Length = "0xC")]
	[Token(Token = "0x6000411")]
	public Vector4 get_uv4() { }

	[Address(RVA = "0x18383D4", Offset = "0x18383D4", Length = "0x8FC")]
	[Token(Token = "0x600043C")]
	public static void GetArrays(IList<Vertex> vertices, out Vector3[] position, out Color[] color, out Vector2[] uv0, out Vector3[] normal, out Vector4[] tangent, out Vector2[] uv2, out List<Vector4>& uv3, out List<Vector4>& uv4, MeshArrays attributes) { }

	[Address(RVA = "0x18383AC", Offset = "0x18383AC", Length = "0x28")]
	[Token(Token = "0x600043B")]
	public static void GetArrays(IList<Vertex> vertices, out Vector3[] position, out Color[] color, out Vector2[] uv0, out Vector3[] normal, out Vector4[] tangent, out Vector2[] uv2, out List<Vector4>& uv3, out List<Vector4>& uv4) { }

	[Address(RVA = "0x18374F8", Offset = "0x18374F8", Length = "0x64")]
	[Token(Token = "0x6000429")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x183714C", Offset = "0x183714C", Length = "0x10")]
	[Token(Token = "0x6000414")]
	public bool HasArrays(MeshArrays attribute) { }

	[Address(RVA = "0x1839B28", Offset = "0x1839B28", Length = "0x2E4")]
	[Token(Token = "0x600043F")]
	public static Vertex Mix(Vertex x, Vertex y, float weight) { }

	[Address(RVA = "0x1837A4C", Offset = "0x1837A4C", Length = "0x44")]
	[Token(Token = "0x6000435")]
	public void Multiply(float value) { }

	[Address(RVA = "0x18379D4", Offset = "0x18379D4", Length = "0x78")]
	[Token(Token = "0x6000434")]
	public static Vertex Multiply(Vertex a, float value) { }

	[Address(RVA = "0x1837B50", Offset = "0x1837B50", Length = "0x524")]
	[Token(Token = "0x6000439")]
	public void Normalize() { }

	[Address(RVA = "0x18376F8", Offset = "0x18376F8", Length = "0x4")]
	[Token(Token = "0x600042D")]
	public static Vertex op_Addition(Vertex a, Vertex b) { }

	[Address(RVA = "0x1837A90", Offset = "0x1837A90", Length = "0x4")]
	[Token(Token = "0x6000436")]
	public static Vertex op_Division(Vertex a, float value) { }

	[Address(RVA = "0x183769C", Offset = "0x183769C", Length = "0x28")]
	[Token(Token = "0x600042B")]
	public static bool op_Equality(Vertex a, Vertex b) { }

	[Address(RVA = "0x18376C4", Offset = "0x18376C4", Length = "0x34")]
	[Token(Token = "0x600042C")]
	public static bool op_Inequality(Vertex a, Vertex b) { }

	[Address(RVA = "0x18379D0", Offset = "0x18379D0", Length = "0x4")]
	[Token(Token = "0x6000433")]
	public static Vertex op_Multiply(Vertex a, float value) { }

	[Address(RVA = "0x1837864", Offset = "0x1837864", Length = "0x4")]
	[Token(Token = "0x6000430")]
	public static Vertex op_Subtraction(Vertex a, Vertex b) { }

	[Address(RVA = "0x1836F84", Offset = "0x1836F84", Length = "0x18")]
	[Token(Token = "0x6000406")]
	public void set_color(Color value) { }

	[Address(RVA = "0x1836F9C", Offset = "0x1836F9C", Length = "0x20")]
	[Token(Token = "0x6000418")]
	private void set_hasColor(bool value) { }

	[Address(RVA = "0x1836FE0", Offset = "0x1836FE0", Length = "0x20")]
	[Token(Token = "0x600041A")]
	private void set_hasNormal(bool value) { }

	[Address(RVA = "0x1836F68", Offset = "0x1836F68", Length = "0x10")]
	[Token(Token = "0x6000416")]
	private void set_hasPosition(bool value) { }

	[Address(RVA = "0x1837024", Offset = "0x1837024", Length = "0x20")]
	[Token(Token = "0x600041C")]
	private void set_hasTangent(bool value) { }

	[Address(RVA = "0x1837060", Offset = "0x1837060", Length = "0x20")]
	[Token(Token = "0x600041E")]
	private void set_hasUV0(bool value) { }

	[Address(RVA = "0x183709C", Offset = "0x183709C", Length = "0x20")]
	[Token(Token = "0x6000420")]
	private void set_hasUV2(bool value) { }

	[Address(RVA = "0x18370E0", Offset = "0x18370E0", Length = "0x20")]
	[Token(Token = "0x6000422")]
	private void set_hasUV3(bool value) { }

	[Address(RVA = "0x1837124", Offset = "0x1837124", Length = "0x20")]
	[Token(Token = "0x6000424")]
	private void set_hasUV4(bool value) { }

	[Address(RVA = "0x1836FC8", Offset = "0x1836FC8", Length = "0x18")]
	[Token(Token = "0x6000408")]
	public void set_normal(Vector3 value) { }

	[Address(RVA = "0x1836F50", Offset = "0x1836F50", Length = "0x18")]
	[Token(Token = "0x6000404")]
	public void set_position(Vector3 value) { }

	[Address(RVA = "0x183700C", Offset = "0x183700C", Length = "0x18")]
	[Token(Token = "0x600040A")]
	public void set_tangent(Vector4 value) { }

	[Address(RVA = "0x183704C", Offset = "0x183704C", Length = "0x14")]
	[Token(Token = "0x600040C")]
	public void set_uv0(Vector2 value) { }

	[Address(RVA = "0x1837088", Offset = "0x1837088", Length = "0x14")]
	[Token(Token = "0x600040E")]
	public void set_uv2(Vector2 value) { }

	[Address(RVA = "0x18370C8", Offset = "0x18370C8", Length = "0x18")]
	[Token(Token = "0x6000410")]
	public void set_uv3(Vector4 value) { }

	[Address(RVA = "0x183710C", Offset = "0x183710C", Length = "0x18")]
	[Token(Token = "0x6000412")]
	public void set_uv4(Vector4 value) { }

	[Address(RVA = "0x1838CD0", Offset = "0x1838CD0", Length = "0x2D8")]
	[Token(Token = "0x600043D")]
	public static void SetMesh(Mesh mesh, IList<Vertex> vertices) { }

	[Address(RVA = "0x18378E0", Offset = "0x18378E0", Length = "0xF0")]
	[Token(Token = "0x6000432")]
	public void Subtract(Vertex b) { }

	[Address(RVA = "0x1837868", Offset = "0x1837868", Length = "0x78")]
	[Token(Token = "0x6000431")]
	public static Vertex Subtract(Vertex a, Vertex b) { }

	[Address(RVA = "0x1838074", Offset = "0x1838074", Length = "0x338")]
	[Token(Token = "0x600043A")]
	public string ToString(string args = null) { }

}

