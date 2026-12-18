namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000016")]
public class WobbleDemoManager : DemoManager
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000A4")]
	public Camera ButtonCamera; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000A5")]
	public RectTransform ContentZone; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000A6")]
	public WobbleButton WobbleButtonPrefab; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000A7")]
	public Vector2 PrefabSize; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000A8")]
	public float Margin; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40000A9")]
	public float Padding; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000AA")]
	protected List<WobbleButton> Buttons; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000AB")]
	protected Canvas _canvas; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000AC")]
	protected Vector3 _position; //Field offset: 0x70

	[Address(RVA = "0x111B7DC", Offset = "0x111B7DC", Length = "0x70")]
	[Token(Token = "0x600007E")]
	public WobbleDemoManager() { }

	[Address(RVA = "0x111B0FC", Offset = "0x111B0FC", Length = "0x6E0")]
	[Token(Token = "0x600007D")]
	protected override void Start() { }

}

