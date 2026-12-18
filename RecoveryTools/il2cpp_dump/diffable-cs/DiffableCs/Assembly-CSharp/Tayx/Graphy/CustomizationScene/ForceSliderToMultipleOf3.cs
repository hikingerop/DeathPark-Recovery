namespace Tayx.Graphy.CustomizationScene;

[Token(Token = "0x2000283")]
public class ForceSliderToMultipleOf3 : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000A84")]
	private Slider m_slider; //Field offset: 0x20

	[Address(RVA = "0xE94060", Offset = "0xE94060", Length = "0x8")]
	[Token(Token = "0x6000DEC")]
	public ForceSliderToMultipleOf3() { }

	[Address(RVA = "0xE93F4C", Offset = "0xE93F4C", Length = "0xA4")]
	[Token(Token = "0x6000DEA")]
	private void Start() { }

	[Address(RVA = "0xE93FF0", Offset = "0xE93FF0", Length = "0x70")]
	[Token(Token = "0x6000DEB")]
	private void UpdateValue(float value) { }

}

