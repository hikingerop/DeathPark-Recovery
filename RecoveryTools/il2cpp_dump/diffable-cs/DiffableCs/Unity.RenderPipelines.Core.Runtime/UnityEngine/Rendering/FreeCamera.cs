namespace UnityEngine.Rendering;

[Token(Token = "0x200001C")]
public class FreeCamera : MonoBehaviour
{
	[Token(Token = "0x4000083")]
	private const float k_MouseSensitivityMultiplier = 0.01; //Field offset: 0x0
	[Token(Token = "0x4000089")]
	private static string kMouseX; //Field offset: 0x0
	[Token(Token = "0x400008A")]
	private static string kMouseY; //Field offset: 0x8
	[Token(Token = "0x400008B")]
	private static string kRightStickX; //Field offset: 0x10
	[Token(Token = "0x400008C")]
	private static string kRightStickY; //Field offset: 0x18
	[Token(Token = "0x400008D")]
	private static string kVertical; //Field offset: 0x20
	[Token(Token = "0x400008E")]
	private static string kHorizontal; //Field offset: 0x28
	[Token(Token = "0x400008F")]
	private static string kYAxis; //Field offset: 0x30
	[Token(Token = "0x4000090")]
	private static string kSpeedAxis; //Field offset: 0x38
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000084")]
	public float m_LookSpeedController; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000085")]
	public float m_LookSpeedMouse; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000086")]
	public float m_MoveSpeed; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000087")]
	public float m_MoveSpeedIncrement; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000088")]
	public float m_Turbo; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000091")]
	private float inputRotateAxisX; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000092")]
	private float inputRotateAxisY; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000093")]
	private float inputChangeSpeed; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000094")]
	private float inputVertical; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000095")]
	private float inputHorizontal; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000096")]
	private float inputYAxis; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000097")]
	private bool leftShiftBoost; //Field offset: 0x4C
	[FieldOffset(Offset = "0x4D")]
	[Token(Token = "0x4000098")]
	private bool leftShift; //Field offset: 0x4D
	[FieldOffset(Offset = "0x4E")]
	[Token(Token = "0x4000099")]
	private bool fire1; //Field offset: 0x4E

	[Address(RVA = "0x18DC94C", Offset = "0x18DC94C", Length = "0x140")]
	[Token(Token = "0x60000BA")]
	private static FreeCamera() { }

	[Address(RVA = "0x18DC930", Offset = "0x18DC930", Length = "0x1C")]
	[Token(Token = "0x60000B9")]
	public FreeCamera() { }

	[Address(RVA = "0x18DC3CC", Offset = "0x18DC3CC", Length = "0x4")]
	[Token(Token = "0x60000B5")]
	private void OnEnable() { }

	[Address(RVA = "0x18DC3D0", Offset = "0x18DC3D0", Length = "0x4")]
	[Token(Token = "0x60000B6")]
	private void RegisterInputs() { }

	[Address(RVA = "0x18DC5A4", Offset = "0x18DC5A4", Length = "0x38C")]
	[Token(Token = "0x60000B8")]
	private void Update() { }

	[Address(RVA = "0x18DC3D4", Offset = "0x18DC3D4", Length = "0x1D0")]
	[Token(Token = "0x60000B7")]
	private void UpdateInputs() { }

}

