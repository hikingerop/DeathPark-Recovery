namespace Systems.RoomSystem;

[Token(Token = "0x20002A4")]
public class Room : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20002A5")]
	private sealed class <>c
	{
		[Token(Token = "0x4000AE3")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000AE4")]
		public static Func<RoomTrigger, Boolean> <>9__2_0; //Field offset: 0x8

		[Address(RVA = "0xE9AF5C", Offset = "0xE9AF5C", Length = "0x5C")]
		[Token(Token = "0x6000E88")]
		private static <>c() { }

		[Address(RVA = "0xE9AFB8", Offset = "0xE9AFB8", Length = "0x8")]
		[Token(Token = "0x6000E89")]
		public <>c() { }

		[Address(RVA = "0xE9AFC0", Offset = "0xE9AFC0", Length = "0x14")]
		[Token(Token = "0x6000E8A")]
		internal bool <UpdateRoomState>b__2_0(RoomTrigger x) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AE2")]
	private RoomTrigger[] triggers; //Field offset: 0x20

	[Address(RVA = "0xE9AF54", Offset = "0xE9AF54", Length = "0x8")]
	[Token(Token = "0x6000E87")]
	public Room() { }

	[Address(RVA = "0xE9ACA8", Offset = "0xE9ACA8", Length = "0x2AC")]
	[Token(Token = "0x6000E86")]
	private void SetActiveList(IEnumerable<GameObject> list, bool isActive) { }

	[Address(RVA = "0xE9A850", Offset = "0xE9A850", Length = "0x128")]
	[Token(Token = "0x6000E84")]
	private void Start() { }

	[Address(RVA = "0xE9AA14", Offset = "0xE9AA14", Length = "0x284")]
	[Token(Token = "0x6000E85")]
	private void UpdateRoomState() { }

}

