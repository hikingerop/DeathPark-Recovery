namespace UnityEngine.Rendering;

[Token(Token = "0x200001B")]
public class CameraSwitcher : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000079")]
	public Camera[] m_Cameras; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400007A")]
	private int m_CurrentCameraIndex; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400007B")]
	private Camera m_OriginalCamera; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400007C")]
	private Vector3 m_OriginalCameraPosition; //Field offset: 0x38
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400007D")]
	private Quaternion m_OriginalCameraRotation; //Field offset: 0x44
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400007E")]
	private Camera m_CurrentCamera; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400007F")]
	private GUIContent[] m_CameraNames; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000080")]
	private Int32[] m_CameraIndices; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000081")]
	private EnumField m_DebugEntry; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000082")]
	private int m_DebugEntryEnumIndex; //Field offset: 0x78

	[Address(RVA = "0x18DC3A0", Offset = "0x18DC3A0", Length = "0x10")]
	[Token(Token = "0x60000B0")]
	public CameraSwitcher() { }

	[Address(RVA = "0x18DC3B0", Offset = "0x18DC3B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B1")]
	private int <OnEnable>b__10_0() { }

	[Address(RVA = "0x18DC3B8", Offset = "0x18DC3B8", Length = "0x4")]
	[CompilerGenerated]
	[Token(Token = "0x60000B2")]
	private void <OnEnable>b__10_1(int value) { }

	[Address(RVA = "0x18DC3BC", Offset = "0x18DC3BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B3")]
	private int <OnEnable>b__10_2() { }

	[Address(RVA = "0x18DC3C4", Offset = "0x18DC3C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B4")]
	private void <OnEnable>b__10_3(int value) { }

	[Address(RVA = "0x18DC08C", Offset = "0x18DC08C", Length = "0x1C")]
	[Token(Token = "0x60000AD")]
	private int GetCameraCount() { }

	[Address(RVA = "0x18DC138", Offset = "0x18DC138", Length = "0x48")]
	[Token(Token = "0x60000AE")]
	private Camera GetNextCamera() { }

	[Address(RVA = "0x18DC0A8", Offset = "0x18DC0A8", Length = "0x90")]
	[Token(Token = "0x60000AC")]
	private void OnDisable() { }

	[Address(RVA = "0x18DBB74", Offset = "0x18DBB74", Length = "0x518")]
	[Token(Token = "0x60000AB")]
	private void OnEnable() { }

	[Address(RVA = "0x18DC180", Offset = "0x18DC180", Length = "0x220")]
	[Token(Token = "0x60000AF")]
	private void SetCameraIndex(int index) { }

}

