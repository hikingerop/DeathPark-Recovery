//Type is in global namespace

[Token(Token = "0x200014F")]
public class RateStar : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005A1")]
	private Image _image; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005A2")]
	private Button _button; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005A3")]
	public Action<Int32> OnStarClick; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005A4")]
	public int rating; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40005A5")]
	public Color activeColor; //Field offset: 0x3C
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40005A6")]
	public Color disableColor; //Field offset: 0x4C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40005A7")]
	public RateStar nextStar; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40005A8")]
	public RateStar prevStar; //Field offset: 0x68

	[Address(RVA = "0xE4515C", Offset = "0xE4515C", Length = "0x8")]
	[Token(Token = "0x6000661")]
	public RateStar() { }

	[Address(RVA = "0xE44D80", Offset = "0xE44D80", Length = "0xF0")]
	[Token(Token = "0x600065C")]
	private void Awake() { }

	[Address(RVA = "0xE44E70", Offset = "0xE44E70", Length = "0xF8")]
	[Token(Token = "0x600065D")]
	private void OnClick() { }

	[Address(RVA = "0xE45098", Offset = "0xE45098", Length = "0xC4")]
	[Token(Token = "0x600065E")]
	public void SetDefault() { }

	[Address(RVA = "0xE45000", Offset = "0xE45000", Length = "0x98")]
	[Token(Token = "0x6000660")]
	public void SetNextStar() { }

	[Address(RVA = "0xE44F68", Offset = "0xE44F68", Length = "0x98")]
	[Token(Token = "0x600065F")]
	public void SetPrevStar() { }

}

