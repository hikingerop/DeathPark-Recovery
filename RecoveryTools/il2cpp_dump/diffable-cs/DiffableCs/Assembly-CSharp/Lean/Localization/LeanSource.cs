namespace Lean.Localization;

[Token(Token = "0x200029D")]
public abstract class LeanSource : MonoBehaviour
{
	[Token(Token = "0x4000ACD")]
	public static LinkedList<LeanSource> Instances; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000ACE")]
	private LinkedListNode<LeanSource> node; //Field offset: 0x20

	[Address(RVA = "0xE995F8", Offset = "0xE995F8", Length = "0x8C")]
	[Token(Token = "0x6000E60")]
	private static LeanSource() { }

	[Address(RVA = "0xE98F0C", Offset = "0xE98F0C", Length = "0x8")]
	[Token(Token = "0x6000E5F")]
	protected LeanSource() { }

	[Token(Token = "0x6000E5C")]
	public abstract void Compile(string primaryLanguage, string secondaryLanguage) { }

	[Address(RVA = "0xE99550", Offset = "0xE99550", Length = "0xA8")]
	[Token(Token = "0x6000E5E")]
	protected override void OnDisable() { }

	[Address(RVA = "0xE994A0", Offset = "0xE994A0", Length = "0xB0")]
	[Token(Token = "0x6000E5D")]
	protected override void OnEnable() { }

}

