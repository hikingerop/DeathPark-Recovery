//Type is in global namespace

[Token(Token = "0x20001FF")]
public class LoadingChangeLevel : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000822")]
	public Transform LoadingIcon; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000823")]
	public float iconRotationSpeed; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000824")]
	public Image CurrentImage; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000825")]
	public Text CurrentHint; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000826")]
	public Sprite ParkImage; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000827")]
	public Sprite BuildingImage; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000828")]
	public Sprite LabyrinthImage; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000829")]
	public Sprite TentImage; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400082A")]
	public Text[] LevelNames; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400082B")]
	public List<String> Hints; //Field offset: 0x68

	[Address(RVA = "0xE79FC0", Offset = "0xE79FC0", Length = "0x10")]
	[Token(Token = "0x6000AA0")]
	public LoadingChangeLevel() { }

	[Address(RVA = "0xE7684C", Offset = "0xE7684C", Length = "0x21C")]
	[Token(Token = "0x6000A9F")]
	public void SetBackground(LevelInfo level) { }

	[Address(RVA = "0xE79F78", Offset = "0xE79F78", Length = "0x48")]
	[Token(Token = "0x6000A9E")]
	private void Update() { }

}

