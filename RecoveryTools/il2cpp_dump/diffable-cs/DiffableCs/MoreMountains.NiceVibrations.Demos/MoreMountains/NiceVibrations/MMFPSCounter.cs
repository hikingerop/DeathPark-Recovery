namespace MoreMountains.NiceVibrations;

[RequireComponent(typeof(Text))]
[Token(Token = "0x200001B")]
public class MMFPSCounter : MonoBehaviour
{
	[Token(Token = "0x40000C8")]
	private static String[] _stringsFrom00To300; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000C2")]
	public float UpdateInterval; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40000C3")]
	protected float _framesAccumulated; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000C4")]
	protected float _framesDrawnInTheInterval; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40000C5")]
	protected float _timeLeft; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000C6")]
	protected Text _text; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000C7")]
	protected int _currentFPS; //Field offset: 0x38

	[Address(RVA = "0x111C174", Offset = "0x111C174", Length = "0x2ACC")]
	[Token(Token = "0x600008E")]
	private static MMFPSCounter() { }

	[Address(RVA = "0x111C160", Offset = "0x111C160", Length = "0x14")]
	[Token(Token = "0x600008D")]
	public MMFPSCounter() { }

	[Address(RVA = "0x111BF20", Offset = "0x111BF20", Length = "0xFC")]
	[Token(Token = "0x600008B")]
	protected override void Start() { }

	[Address(RVA = "0x111C01C", Offset = "0x111C01C", Length = "0x144")]
	[Token(Token = "0x600008C")]
	protected override void Update() { }

}

