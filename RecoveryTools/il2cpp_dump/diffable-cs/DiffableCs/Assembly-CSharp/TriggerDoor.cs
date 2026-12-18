//Type is in global namespace

[Token(Token = "0x20000B5")]
public class TriggerDoor : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20000B6")]
	private sealed class <>c__DisplayClass1_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000312")]
		public TriggerDoor <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000313")]
		public Enemy enemy; //Field offset: 0x18

		[Address(RVA = "0xE2D864", Offset = "0xE2D864", Length = "0x8")]
		[Token(Token = "0x6000361")]
		public <>c__DisplayClass1_0() { }

		[Address(RVA = "0xE2D9C8", Offset = "0xE2D9C8", Length = "0x28")]
		[Token(Token = "0x6000362")]
		internal void <OnTriggerStay>b__0() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000311")]
	public Door door; //Field offset: 0x20

	[Address(RVA = "0xE2D9C0", Offset = "0xE2D9C0", Length = "0x8")]
	[Token(Token = "0x6000360")]
	public TriggerDoor() { }

	[Address(RVA = "0xE2D88C", Offset = "0xE2D88C", Length = "0x134")]
	[Token(Token = "0x600035F")]
	private void OnTriggerExit(Collider other) { }

	[Address(RVA = "0xE2D488", Offset = "0xE2D488", Length = "0x3DC")]
	[Token(Token = "0x600035D")]
	private void OnTriggerStay(Collider other) { }

	[Address(RVA = "0xE2D86C", Offset = "0xE2D86C", Length = "0x20")]
	[Token(Token = "0x600035E")]
	private void SetActiveEnemy(Enemy enemy, bool isActive) { }

}

