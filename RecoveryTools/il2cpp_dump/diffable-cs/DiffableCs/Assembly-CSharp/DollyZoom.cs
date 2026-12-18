//Type is in global namespace

[Token(Token = "0x200001C")]
public class DollyZoom : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400007D")]
	public Transform Player; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400007E")]
	private Camera _camera; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400007F")]
	public bool DollyZoomEnabled; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000080")]
	private float _initHeightAtDist; //Field offset: 0x34

	[Address(RVA = "0xE11680", Offset = "0xE11680", Length = "0x8")]
	[Token(Token = "0x600007C")]
	public DollyZoom() { }

	[Address(RVA = "0xE1147C", Offset = "0xE1147C", Length = "0x2C")]
	[Token(Token = "0x6000079")]
	private float FOVForHeightAndDistance(float height, float distance) { }

	[Address(RVA = "0xE11430", Offset = "0xE11430", Length = "0x4C")]
	[Token(Token = "0x6000078")]
	private float FrustumHeightAtDistance(float distance) { }

	[Address(RVA = "0xE112E8", Offset = "0xE112E8", Length = "0x70")]
	[Token(Token = "0x6000077")]
	private void Start() { }

	[Address(RVA = "0xE11358", Offset = "0xE11358", Length = "0xD8")]
	[Token(Token = "0x600007A")]
	private void StartDZ() { }

	[Address(RVA = "0xE114A8", Offset = "0xE114A8", Length = "0x1D8")]
	[Token(Token = "0x600007B")]
	private void Update() { }

}

