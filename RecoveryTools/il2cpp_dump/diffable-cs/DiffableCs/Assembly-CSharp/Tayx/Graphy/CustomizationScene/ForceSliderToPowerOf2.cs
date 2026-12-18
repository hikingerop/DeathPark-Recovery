namespace Tayx.Graphy.CustomizationScene;

[Token(Token = "0x2000284")]
public class ForceSliderToPowerOf2 : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000A85")]
	private Slider m_slider; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A86")]
	private Int32[] m_powerOf2Values; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A87")]
	private Text m_text; //Field offset: 0x30

	[Address(RVA = "0xE9420C", Offset = "0xE9420C", Length = "0x84")]
	[Token(Token = "0x6000DEF")]
	public ForceSliderToPowerOf2() { }

	[Address(RVA = "0xE94068", Offset = "0xE94068", Length = "0xA4")]
	[Token(Token = "0x6000DED")]
	private void Start() { }

	[Address(RVA = "0xE9410C", Offset = "0xE9410C", Length = "0x100")]
	[Token(Token = "0x6000DEE")]
	private void UpdateValue(float value) { }

}

