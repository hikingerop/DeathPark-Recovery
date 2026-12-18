namespace UnityEngine;

[DefaultMember("Item")]
[NativeHeader("Modules/Animation/Animation.h")]
[Token(Token = "0x2000005")]
public sealed class Animation : Behaviour, IEnumerable
{
	[Token(Token = "0x2000006")]
	private sealed class Enumerator : IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000005")]
		private Animation m_Outer; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000006")]
		private int m_CurrentIndex; //Field offset: 0x18

		[Token(Token = "0x17000001")]
		public override object Current
		{
			[Address(RVA = "0x19E3870", Offset = "0x19E3870", Length = "0x1C")]
			[Token(Token = "0x6000016")]
			 get { } //Length: 28
		}

		[Address(RVA = "0x19E36C8", Offset = "0x19E36C8", Length = "0x30")]
		[Token(Token = "0x6000015")]
		internal Enumerator(Animation outer) { }

		[Address(RVA = "0x19E3870", Offset = "0x19E3870", Length = "0x1C")]
		[Token(Token = "0x6000016")]
		public override object get_Current() { }

		[Address(RVA = "0x19E388C", Offset = "0x19E388C", Length = "0x34")]
		[Token(Token = "0x6000017")]
		public override bool MoveNext() { }

		[Address(RVA = "0x19E38C0", Offset = "0x19E38C0", Length = "0xC")]
		[Token(Token = "0x6000018")]
		public override void Reset() { }

	}


	[Address(RVA = "0x19E3664", Offset = "0x19E3664", Length = "0x64")]
	[Token(Token = "0x6000010")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x19E36F8", Offset = "0x19E36F8", Length = "0x80")]
	[FreeFunction("AnimationBindings::GetStateAtIndex", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000011")]
	internal AnimationState GetStateAtIndex(int index) { }

	[Address(RVA = "0x19E3778", Offset = "0x19E3778", Length = "0x44")]
	[Token(Token = "0x6000013")]
	private static AnimationState GetStateAtIndex_Injected(IntPtr _unity_self, int index) { }

	[Address(RVA = "0x19E37BC", Offset = "0x19E37BC", Length = "0x78")]
	[NativeName("GetAnimationStateCount")]
	[Token(Token = "0x6000012")]
	internal int GetStateCount() { }

	[Address(RVA = "0x19E3834", Offset = "0x19E3834", Length = "0x3C")]
	[Token(Token = "0x6000014")]
	private static int GetStateCount_Injected(IntPtr _unity_self) { }

}

