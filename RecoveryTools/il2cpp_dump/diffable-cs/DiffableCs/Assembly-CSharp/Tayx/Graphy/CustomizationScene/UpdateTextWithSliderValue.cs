namespace Tayx.Graphy.CustomizationScene;

[RequireComponent(typeof(Text))]
[Token(Token = "0x2000285")]
public class UpdateTextWithSliderValue : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000A88")]
	private Slider m_slider; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A89")]
	private Text m_text; //Field offset: 0x28

	[Address(RVA = "0xE943B4", Offset = "0xE943B4", Length = "0x8")]
	[Token(Token = "0x6000DF2")]
	public UpdateTextWithSliderValue() { }

	[Address(RVA = "0xE94290", Offset = "0xE94290", Length = "0xDC")]
	[Token(Token = "0x6000DF0")]
	private void Start() { }

	[Address(RVA = "0xE9436C", Offset = "0xE9436C", Length = "0x48")]
	[Token(Token = "0x6000DF1")]
	private void UpdateText(float value) { }

}

