//Type is in global namespace

[CreateAssetMenu(fileName = "HintInfo", menuName = "HintInfo")]
[Token(Token = "0x2000156")]
public class HintInfo : ScriptableObject
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005B6")]
	public string hintId; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005B7")]
	public string hintLocalisation; //Field offset: 0x20

	[Address(RVA = "0xE468EC", Offset = "0xE468EC", Length = "0x8")]
	[Token(Token = "0x600067D")]
	public HintInfo() { }

}

