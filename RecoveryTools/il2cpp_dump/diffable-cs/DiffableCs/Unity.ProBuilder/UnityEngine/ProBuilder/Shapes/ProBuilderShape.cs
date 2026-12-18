namespace UnityEngine.ProBuilder.Shapes;

[AddComponentMenu(null)]
[DisallowMultipleComponent]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.probuilder@latest")]
[Token(Token = "0x2000090")]
internal sealed class ProBuilderShape : MonoBehaviour
{
	[Token(Token = "0x4000299")]
	private const string k_HelpUrl = "https://docs.unity3d.com/Packages/com.unity.probuilder@latest"; //Field offset: 0x0
	[Token(Token = "0x400029A")]
	private const string k_IconPath = "Packages/com.unity.probuilder/Content/Icons/EditableMesh/EditableMesh.png"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[SerializeReference]
	[Token(Token = "0x400029B")]
	private Shape m_Shape; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x400029C")]
	private Quaternion m_ShapeRotation; //Field offset: 0x28
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400029D")]
	private ProBuilderMesh m_Mesh; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x400029E")]
	internal ushort m_UnmodifiedMeshVersion; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	[Token(Token = "0x400029F")]
	private Vector3 m_Size; //Field offset: 0x44
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002A0")]
	private Bounds m_EditionBounds; //Field offset: 0x50
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x40002A1")]
	private Vector3 m_LocalCenter; //Field offset: 0x68

	[Token(Token = "0x170000C4")]
	public Bounds editionBounds
	{
		[Address(RVA = "0x1841DA0", Offset = "0x1841DA0", Length = "0xB8")]
		[Token(Token = "0x600049A")]
		 get { } //Length: 184
	}

	[Token(Token = "0x170000C7")]
	public bool isEditable
	{
		[Address(RVA = "0x1841EE0", Offset = "0x1841EE0", Length = "0x28")]
		[Token(Token = "0x600049D")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170000C8")]
	public ProBuilderMesh mesh
	{
		[Address(RVA = "0x1841F08", Offset = "0x1841F08", Length = "0x104")]
		[Token(Token = "0x600049E")]
		 get { } //Length: 260
	}

	[Token(Token = "0x170000C0")]
	public Shape shape
	{
		[Address(RVA = "0x1841C8C", Offset = "0x1841C8C", Length = "0x8")]
		[Token(Token = "0x6000494")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C5")]
	public Bounds shapeLocalBounds
	{
		[Address(RVA = "0x1841E58", Offset = "0x1841E58", Length = "0x38")]
		[Token(Token = "0x600049B")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170000C2")]
	public Quaternion shapeRotation
	{
		[Address(RVA = "0x1841D5C", Offset = "0x1841D5C", Length = "0xC")]
		[Token(Token = "0x6000497")]
		 get { } //Length: 12
		[Address(RVA = "0x1841D68", Offset = "0x1841D68", Length = "0xC")]
		[Token(Token = "0x6000498")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170000C6")]
	public Bounds shapeWorldBounds
	{
		[Address(RVA = "0x1841E90", Offset = "0x1841E90", Length = "0x50")]
		[Token(Token = "0x600049C")]
		 get { } //Length: 80
	}

	[Token(Token = "0x170000C3")]
	public Vector3 shapeWorldCenter
	{
		[Address(RVA = "0x1841D74", Offset = "0x1841D74", Length = "0x2C")]
		[Token(Token = "0x6000499")]
		 get { } //Length: 44
	}

	[Token(Token = "0x170000C1")]
	public Vector3 size
	{
		[Address(RVA = "0x1841C94", Offset = "0x1841C94", Length = "0xC")]
		[Token(Token = "0x6000495")]
		 get { } //Length: 12
		[Address(RVA = "0x1841CA0", Offset = "0x1841CA0", Length = "0xBC")]
		[Token(Token = "0x6000496")]
		 set { } //Length: 188
	}

	[Address(RVA = "0x18428BC", Offset = "0x18428BC", Length = "0xD8")]
	[Token(Token = "0x60004A7")]
	public ProBuilderShape() { }

	[Address(RVA = "0x1841DA0", Offset = "0x1841DA0", Length = "0xB8")]
	[Token(Token = "0x600049A")]
	public Bounds get_editionBounds() { }

	[Address(RVA = "0x1841EE0", Offset = "0x1841EE0", Length = "0x28")]
	[Token(Token = "0x600049D")]
	public bool get_isEditable() { }

	[Address(RVA = "0x1841F08", Offset = "0x1841F08", Length = "0x104")]
	[Token(Token = "0x600049E")]
	public ProBuilderMesh get_mesh() { }

	[Address(RVA = "0x1841C8C", Offset = "0x1841C8C", Length = "0x8")]
	[Token(Token = "0x6000494")]
	public Shape get_shape() { }

	[Address(RVA = "0x1841E58", Offset = "0x1841E58", Length = "0x38")]
	[Token(Token = "0x600049B")]
	public Bounds get_shapeLocalBounds() { }

	[Address(RVA = "0x1841D5C", Offset = "0x1841D5C", Length = "0xC")]
	[Token(Token = "0x6000497")]
	public Quaternion get_shapeRotation() { }

	[Address(RVA = "0x1841E90", Offset = "0x1841E90", Length = "0x50")]
	[Token(Token = "0x600049C")]
	public Bounds get_shapeWorldBounds() { }

	[Address(RVA = "0x1841D74", Offset = "0x1841D74", Length = "0x2C")]
	[Token(Token = "0x6000499")]
	public Vector3 get_shapeWorldCenter() { }

	[Address(RVA = "0x1841C94", Offset = "0x1841C94", Length = "0xC")]
	[Token(Token = "0x6000495")]
	public Vector3 get_size() { }

	[Address(RVA = "0x184200C", Offset = "0x184200C", Length = "0xA4")]
	[Token(Token = "0x600049F")]
	private void OnValidate() { }

	[Address(RVA = "0x1842228", Offset = "0x1842228", Length = "0x11C")]
	[Token(Token = "0x60004A2")]
	internal void Rebuild(Vector3 pivotPosition, Quaternion rotation, Bounds bounds) { }

	[Address(RVA = "0x1842578", Offset = "0x1842578", Length = "0xB4")]
	[Token(Token = "0x60004A3")]
	internal void Rebuild(Bounds bounds, Quaternion rotation) { }

	[Address(RVA = "0x184240C", Offset = "0x184240C", Length = "0x16C")]
	[Token(Token = "0x60004A4")]
	private void Rebuild() { }

	[Address(RVA = "0x184272C", Offset = "0x184272C", Length = "0x190")]
	[Token(Token = "0x60004A6")]
	internal void RotateInsideBounds(Quaternion deltaRotation) { }

	[Address(RVA = "0x1841D68", Offset = "0x1841D68", Length = "0xC")]
	[Token(Token = "0x6000498")]
	public void set_shapeRotation(Quaternion value) { }

	[Address(RVA = "0x1841CA0", Offset = "0x1841CA0", Length = "0xBC")]
	[Token(Token = "0x6000496")]
	public void set_size(Vector3 value) { }

	[Address(RVA = "0x184262C", Offset = "0x184262C", Length = "0x100")]
	[Token(Token = "0x60004A5")]
	internal void SetShape(Shape shape) { }

	[Address(RVA = "0x1842344", Offset = "0x1842344", Length = "0xC8")]
	[Token(Token = "0x60004A1")]
	internal void UpdateBounds(Bounds bounds) { }

	[Address(RVA = "0x18420B0", Offset = "0x18420B0", Length = "0x178")]
	[Token(Token = "0x60004A0")]
	internal void UpdateShape() { }

}

