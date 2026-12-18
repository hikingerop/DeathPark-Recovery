//Type is in global namespace

[Token(Token = "0x20001EC")]
public class DonateSlider : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007C3")]
	private Slider _slider; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007C4")]
	private bool _isInit; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007C5")]
	public Image pizza; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40007C6")]
	public Sprite onePizza; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40007C7")]
	public Sprite twoPizza; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40007C8")]
	public Sprite threePizza; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40007C9")]
	public Sprite fivePizza; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40007CA")]
	public Sprite sevenPizza; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40007CB")]
	public Sprite ninePizza; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40007CC")]
	public MenuAudio MenuAudio; //Field offset: 0x68
	[CompilerGenerated]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40007CD")]
	private Product <Product>k__BackingField; //Field offset: 0x70

	[Token(Token = "0x170001A0")]
	public private Product Product
	{
		[Address(RVA = "0xE735BC", Offset = "0xE735BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A1B")]
		 get { } //Length: 8
		[Address(RVA = "0xE735C4", Offset = "0xE735C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A1C")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xE738AC", Offset = "0xE738AC", Length = "0x8")]
	[Token(Token = "0x6000A1F")]
	public DonateSlider() { }

	[Address(RVA = "0xE735BC", Offset = "0xE735BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000A1B")]
	public Product get_Product() { }

	[Address(RVA = "0xE736CC", Offset = "0xE736CC", Length = "0x110")]
	[Token(Token = "0x6000A1E")]
	private void OnValueChanged(float value) { }

	[Address(RVA = "0xE735C4", Offset = "0xE735C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000A1C")]
	private void set_Product(Product value) { }

	[Address(RVA = "0xE735CC", Offset = "0xE735CC", Length = "0x100")]
	[Token(Token = "0x6000A1D")]
	private void Start() { }

}

