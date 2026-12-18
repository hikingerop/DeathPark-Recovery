namespace Tayx.Graphy;

[Token(Token = "0x2000016")]
public class G_GraphShader
{
	[Token(Token = "0x400008F")]
	public const int ArrayMaxSizeFull = 512; //Field offset: 0x0
	[Token(Token = "0x4000090")]
	public const int ArrayMaxSizeLight = 128; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000091")]
	public int ArrayMaxSize; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000092")]
	public Single[] Array; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000093")]
	public Image Image; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000094")]
	private string Name; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000095")]
	private string Name_Length; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000096")]
	public float Average; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000097")]
	private int averagePropertyId; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000098")]
	public float GoodThreshold; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000099")]
	public float CautionThreshold; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400009A")]
	private int goodThresholdPropertyId; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400009B")]
	private int cautionThresholdPropertyId; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400009C")]
	public Color GoodColor; //Field offset: 0x50
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400009D")]
	public Color CautionColor; //Field offset: 0x60
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400009E")]
	public Color CriticalColor; //Field offset: 0x70
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400009F")]
	private int goodColorPropertyId; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40000A0")]
	private int cautionColorPropertyId; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40000A1")]
	private int criticalColorPropertyId; //Field offset: 0x88

	[Address(RVA = "0x17995FC", Offset = "0x17995FC", Length = "0x84")]
	[Token(Token = "0x600007F")]
	public G_GraphShader() { }

	[Address(RVA = "0x17992A8", Offset = "0x17992A8", Length = "0x190")]
	[Token(Token = "0x6000079")]
	public void InitializeShader() { }

	[Address(RVA = "0x1799438", Offset = "0x1799438", Length = "0x44")]
	[Token(Token = "0x600007A")]
	public void UpdateArray() { }

	[Address(RVA = "0x179947C", Offset = "0x179947C", Length = "0x3C")]
	[Token(Token = "0x600007B")]
	public void UpdateAverage() { }

	[Address(RVA = "0x1799520", Offset = "0x1799520", Length = "0xA0")]
	[Token(Token = "0x600007D")]
	public void UpdateColors() { }

	[Address(RVA = "0x17995C0", Offset = "0x17995C0", Length = "0x3C")]
	[Token(Token = "0x600007E")]
	public void UpdatePoints() { }

	[Address(RVA = "0x17994B8", Offset = "0x17994B8", Length = "0x68")]
	[Token(Token = "0x600007C")]
	public void UpdateThresholds() { }

}

