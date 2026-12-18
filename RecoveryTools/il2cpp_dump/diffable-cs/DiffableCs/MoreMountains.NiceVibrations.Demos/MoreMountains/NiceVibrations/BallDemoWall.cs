namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200000B")]
public class BallDemoWall : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000025")]
	protected RectTransform _rectTransform; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000026")]
	protected BoxCollider2D _boxCollider2D; //Field offset: 0x28

	[Address(RVA = "0x1117EC4", Offset = "0x1117EC4", Length = "0x8")]
	[Token(Token = "0x6000027")]
	public BallDemoWall() { }

	[Address(RVA = "0x1117DD8", Offset = "0x1117DD8", Length = "0xEC")]
	[Token(Token = "0x6000026")]
	protected override void OnEnable() { }

}

