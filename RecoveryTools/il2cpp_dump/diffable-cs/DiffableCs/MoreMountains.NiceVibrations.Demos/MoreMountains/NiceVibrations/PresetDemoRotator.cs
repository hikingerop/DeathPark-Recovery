namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000008")]
public class PresetDemoRotator : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000018")]
	public Vector3 RotationSpeed; //Field offset: 0x20

	[Address(RVA = "0x1117674", Offset = "0x1117674", Length = "0x14")]
	[Token(Token = "0x600001C")]
	public PresetDemoRotator() { }

	[Address(RVA = "0x1117614", Offset = "0x1117614", Length = "0x60")]
	[Token(Token = "0x600001B")]
	protected void Update() { }

}

