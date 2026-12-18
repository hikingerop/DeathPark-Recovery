namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000019")]
public class SoundSwitch : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000B0")]
	public V2DemoManager DemoManager; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000B1")]
	protected MMSwitch _switch; //Field offset: 0x28

	[Address(RVA = "0x111B8FC", Offset = "0x111B8FC", Length = "0x8")]
	[Token(Token = "0x6000084")]
	public SoundSwitch() { }

	[Address(RVA = "0x111B84C", Offset = "0x111B84C", Length = "0x68")]
	[Token(Token = "0x6000082")]
	protected override void Awake() { }

	[Address(RVA = "0x111B8B4", Offset = "0x111B8B4", Length = "0x48")]
	[Token(Token = "0x6000083")]
	protected override void OnEnable() { }

}

