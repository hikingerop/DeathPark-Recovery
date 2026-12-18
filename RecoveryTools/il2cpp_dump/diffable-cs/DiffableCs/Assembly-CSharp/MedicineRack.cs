//Type is in global namespace

[Token(Token = "0x20000C2")]
public class MedicineRack : MonoBehaviour, IInteractiveItem, IInteractable
{
	[CompilerGenerated]
	[Token(Token = "0x20000C3")]
	private sealed class <MoveFromTo>d__2 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000337")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000338")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000339")]
		public float speed; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400033A")]
		public Vector3 a; //Field offset: 0x24
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400033B")]
		public Vector3 b; //Field offset: 0x30
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400033C")]
		public Transform objectToMove; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400033D")]
		public MedicineRack <>4__this; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400033E")]
		private float <step>5__2; //Field offset: 0x50
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400033F")]
		private float <t>5__3; //Field offset: 0x54

		[Token(Token = "0x1700008F")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE2FD70", Offset = "0xE2FD70", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600039B")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000090")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE2FDB0", Offset = "0xE2FDB0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600039D")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE2FB3C", Offset = "0xE2FB3C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000398")]
		public <MoveFromTo>d__2(int <>1__state) { }

		[Address(RVA = "0xE2FB7C", Offset = "0xE2FB7C", Length = "0x1F4")]
		[Token(Token = "0x600039A")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE2FD70", Offset = "0xE2FD70", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600039B")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE2FDB0", Offset = "0xE2FDB0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600039D")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE2FD78", Offset = "0xE2FD78", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600039C")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE2FB78", Offset = "0xE2FB78", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000399")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000336")]
	private float speed; //Field offset: 0x20

	[Address(RVA = "0xE2FB64", Offset = "0xE2FB64", Length = "0x14")]
	[Token(Token = "0x6000397")]
	public MedicineRack() { }

	[Address(RVA = "0xE2FA84", Offset = "0xE2FA84", Length = "0xB8")]
	[IteratorStateMachine(typeof(<MoveFromTo>d__2))]
	[Token(Token = "0x6000396")]
	private IEnumerator MoveFromTo(Transform objectToMove, Vector3 a, Vector3 b, float speed) { }

	[Address(RVA = "0xE2F8D8", Offset = "0xE2F8D8", Length = "0x1AC")]
	[Token(Token = "0x6000395")]
	public override void Operate() { }

}

