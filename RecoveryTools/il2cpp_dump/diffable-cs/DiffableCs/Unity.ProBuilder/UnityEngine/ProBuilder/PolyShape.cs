namespace UnityEngine.ProBuilder;

[AddComponentMenu(null)]
[DisallowMultipleComponent]
[ExcludeFromObjectFactory]
[ExcludeFromPreset]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.probuilder@latest")]
[ProGridsConditionalSnap]
[Token(Token = "0x200003D")]
public sealed class PolyShape : MonoBehaviour
{
	[Token(Token = "0x200003E")]
	public enum PolyEditMode
	{
		None = 0,
		Path = 1,
		Height = 2,
		Edit = 3,
	}

	[Token(Token = "0x40000CC")]
	private const string k_HelpUrl = "https://docs.unity3d.com/Packages/com.unity.probuilder@latest"; //Field offset: 0x0
	[Token(Token = "0x40000CD")]
	private const string k_IconPath = "Packages/com.unity.probuilder/Content/Icons/EditableMesh/EditableMesh.png"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000CE")]
	private ProBuilderMesh m_Mesh; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[FormerlySerializedAs("points")]
	[SerializeField]
	[Token(Token = "0x40000CF")]
	internal List<Vector3> m_Points; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[FormerlySerializedAs("extrude")]
	[SerializeField]
	[Token(Token = "0x40000D0")]
	private float m_Extrude; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[FormerlySerializedAs("polyEditMode")]
	[SerializeField]
	[Token(Token = "0x40000D1")]
	private PolyEditMode m_EditMode; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[FormerlySerializedAs("flipNormals")]
	[SerializeField]
	[Token(Token = "0x40000D2")]
	private bool m_FlipNormals; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[SerializeField]
	[Token(Token = "0x40000D3")]
	internal bool isOnGrid; //Field offset: 0x39

	[Token(Token = "0x17000045")]
	public ReadOnlyCollection<Vector3> controlPoints
	{
		[Address(RVA = "0x180D000", Offset = "0x180D000", Length = "0x7C")]
		[Token(Token = "0x60001FC")]
		 get { } //Length: 124
	}

	[Token(Token = "0x17000046")]
	public float extrude
	{
		[Address(RVA = "0x180D0D8", Offset = "0x180D0D8", Length = "0x8")]
		[Token(Token = "0x60001FE")]
		 get { } //Length: 8
		[Address(RVA = "0x180D0E0", Offset = "0x180D0E0", Length = "0x8")]
		[Token(Token = "0x60001FF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000048")]
	public bool flipNormals
	{
		[Address(RVA = "0x180D0F8", Offset = "0x180D0F8", Length = "0x8")]
		[Token(Token = "0x6000202")]
		 get { } //Length: 8
		[Address(RVA = "0x180D100", Offset = "0x180D100", Length = "0x8")]
		[Token(Token = "0x6000203")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000049")]
	internal ProBuilderMesh mesh
	{
		[Address(RVA = "0x180D108", Offset = "0x180D108", Length = "0xA4")]
		[Token(Token = "0x6000204")]
		internal get { } //Length: 164
		[Address(RVA = "0x180D1AC", Offset = "0x180D1AC", Length = "0x8")]
		[Token(Token = "0x6000205")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000047")]
	internal PolyEditMode polyEditMode
	{
		[Address(RVA = "0x180D0E8", Offset = "0x180D0E8", Length = "0x8")]
		[Token(Token = "0x6000200")]
		internal get { } //Length: 8
		[Address(RVA = "0x180D0F0", Offset = "0x180D0F0", Length = "0x8")]
		[Token(Token = "0x6000201")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x180D1BC", Offset = "0x180D1BC", Length = "0x84")]
	[Token(Token = "0x6000207")]
	public PolyShape() { }

	[Address(RVA = "0x180D000", Offset = "0x180D000", Length = "0x7C")]
	[Token(Token = "0x60001FC")]
	public ReadOnlyCollection<Vector3> get_controlPoints() { }

	[Address(RVA = "0x180D0D8", Offset = "0x180D0D8", Length = "0x8")]
	[Token(Token = "0x60001FE")]
	public float get_extrude() { }

	[Address(RVA = "0x180D0F8", Offset = "0x180D0F8", Length = "0x8")]
	[Token(Token = "0x6000202")]
	public bool get_flipNormals() { }

	[Address(RVA = "0x180D108", Offset = "0x180D108", Length = "0xA4")]
	[Token(Token = "0x6000204")]
	internal ProBuilderMesh get_mesh() { }

	[Address(RVA = "0x180D0E8", Offset = "0x180D0E8", Length = "0x8")]
	[Token(Token = "0x6000200")]
	internal PolyEditMode get_polyEditMode() { }

	[Address(RVA = "0x180D1B4", Offset = "0x180D1B4", Length = "0x8")]
	[Token(Token = "0x6000206")]
	private bool IsSnapEnabled() { }

	[Address(RVA = "0x180D0E0", Offset = "0x180D0E0", Length = "0x8")]
	[Token(Token = "0x60001FF")]
	public void set_extrude(float value) { }

	[Address(RVA = "0x180D100", Offset = "0x180D100", Length = "0x8")]
	[Token(Token = "0x6000203")]
	public void set_flipNormals(bool value) { }

	[Address(RVA = "0x180D1AC", Offset = "0x180D1AC", Length = "0x8")]
	[Token(Token = "0x6000205")]
	internal void set_mesh(ProBuilderMesh value) { }

	[Address(RVA = "0x180D0F0", Offset = "0x180D0F0", Length = "0x8")]
	[Token(Token = "0x6000201")]
	internal void set_polyEditMode(PolyEditMode value) { }

	[Address(RVA = "0x180D07C", Offset = "0x180D07C", Length = "0x5C")]
	[Token(Token = "0x60001FD")]
	public void SetControlPoints(IList<Vector3> points) { }

}

