namespace UnityEngine.ProBuilder;

[AddComponentMenu(null)]
[DisallowMultipleComponent]
[ExcludeFromObjectFactory]
[ExcludeFromPreset]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.probuilder@latest")]
[RequireComponent(typeof(ProBuilderMesh))]
[Token(Token = "0x2000010")]
internal sealed class BezierShape : MonoBehaviour
{
	[Token(Token = "0x4000036")]
	private const string k_HelpUrl = "https://docs.unity3d.com/Packages/com.unity.probuilder@latest"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000037")]
	public List<BezierPoint> points; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000038")]
	public bool closeLoop; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000039")]
	public float radius; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400003A")]
	public int rows; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400003B")]
	public int columns; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400003C")]
	public bool smooth; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[SerializeField]
	[Token(Token = "0x400003D")]
	private bool m_IsEditing; //Field offset: 0x39
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400003E")]
	private ProBuilderMesh m_Mesh; //Field offset: 0x40

	[Token(Token = "0x17000013")]
	public bool isEditing
	{
		[Address(RVA = "0x17F1B00", Offset = "0x17F1B00", Length = "0x8")]
		[Token(Token = "0x600004F")]
		 get { } //Length: 8
		[Address(RVA = "0x17F1B08", Offset = "0x17F1B08", Length = "0x8")]
		[Token(Token = "0x6000050")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	public ProBuilderMesh mesh
	{
		[Address(RVA = "0x17F1B10", Offset = "0x17F1B10", Length = "0xA4")]
		[Token(Token = "0x6000051")]
		 get { } //Length: 164
		[Address(RVA = "0x17F1BB4", Offset = "0x17F1BB4", Length = "0x8")]
		[Token(Token = "0x6000052")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17F1DE8", Offset = "0x17F1DE8", Length = "0x98")]
	[Token(Token = "0x6000055")]
	public BezierShape() { }

	[Address(RVA = "0x17F1B00", Offset = "0x17F1B00", Length = "0x8")]
	[Token(Token = "0x600004F")]
	public bool get_isEditing() { }

	[Address(RVA = "0x17F1B10", Offset = "0x17F1B10", Length = "0xA4")]
	[Token(Token = "0x6000051")]
	public ProBuilderMesh get_mesh() { }

	[Address(RVA = "0x17F1BBC", Offset = "0x17F1BBC", Length = "0x164")]
	[Token(Token = "0x6000053")]
	public void Init() { }

	[Address(RVA = "0x17F1D20", Offset = "0x17F1D20", Length = "0xC8")]
	[Token(Token = "0x6000054")]
	public void Refresh() { }

	[Address(RVA = "0x17F1B08", Offset = "0x17F1B08", Length = "0x8")]
	[Token(Token = "0x6000050")]
	public void set_isEditing(bool value) { }

	[Address(RVA = "0x17F1BB4", Offset = "0x17F1BB4", Length = "0x8")]
	[Token(Token = "0x6000052")]
	public void set_mesh(ProBuilderMesh value) { }

}

