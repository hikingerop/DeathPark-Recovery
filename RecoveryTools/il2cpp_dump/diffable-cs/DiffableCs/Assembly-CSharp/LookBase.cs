//Type is in global namespace

[Token(Token = "0x200017F")]
public abstract class LookBase : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400064E")]
	private float _rotationX; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400064F")]
	private float _rotationY; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000650")]
	private Vector2 _delta; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000651")]
	private bool _isQuitting; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000652")]
	public float minimumVert; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000653")]
	public float maximumVert; //Field offset: 0x38

	[Address(RVA = "0xE5302C", Offset = "0xE5302C", Length = "0x14")]
	[Token(Token = "0x6000750")]
	protected LookBase() { }

	[Token(Token = "0x600074F")]
	protected abstract Vector2 GetDeltaRotation() { }

	[Address(RVA = "0xE52DAC", Offset = "0xE52DAC", Length = "0x280")]
	[Token(Token = "0x600074E")]
	private void Update() { }

}

