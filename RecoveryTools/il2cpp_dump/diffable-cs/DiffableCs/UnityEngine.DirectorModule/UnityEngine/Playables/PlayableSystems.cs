namespace UnityEngine.Playables;

[NativeHeader("Modules/Director/ScriptBindings/PlayableSystems.bindings.h")]
[StaticAccessor("PlayableSystemsBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000005")]
internal static class PlayableSystems
{
	[DefaultMember("Item")]
	[Token(Token = "0x2000008")]
	private class DataPlayableOutputList : IReadOnlyList<DataPlayableOutput>, IEnumerable<DataPlayableOutput>, IEnumerable, IReadOnlyCollection<DataPlayableOutput>
	{
		[Token(Token = "0x2000009")]
		private class DataPlayableOutputEnumerator : IEnumerator<DataPlayableOutput>, IEnumerator, IDisposable
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000012")]
			private DataPlayableOutputList m_List; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000013")]
			private int m_Index; //Field offset: 0x18

			[Token(Token = "0x17000008")]
			public override DataPlayableOutput Current
			{
				[Address(RVA = "0x1A72640", Offset = "0x1A72640", Length = "0xDC")]
				[Token(Token = "0x6000036")]
				 get { } //Length: 220
			}

			[Token(Token = "0x17000009")]
			private override object System.Collections.IEnumerator.Current
			{
				[Address(RVA = "0x1A7271C", Offset = "0x1A7271C", Length = "0x64")]
				[Token(Token = "0x6000037")]
				private get { } //Length: 100
			}

			[Address(RVA = "0x1A7260C", Offset = "0x1A7260C", Length = "0x30")]
			[Token(Token = "0x6000035")]
			public DataPlayableOutputEnumerator(DataPlayableOutputList list) { }

			[Address(RVA = "0x1A72780", Offset = "0x1A72780", Length = "0x8")]
			[Token(Token = "0x6000038")]
			public override void Dispose() { }

			[Address(RVA = "0x1A72640", Offset = "0x1A72640", Length = "0xDC")]
			[Token(Token = "0x6000036")]
			public override DataPlayableOutput get_Current() { }

			[Address(RVA = "0x1A72788", Offset = "0x1A72788", Length = "0x2C")]
			[Token(Token = "0x6000039")]
			public override bool MoveNext() { }

			[Address(RVA = "0x1A727B4", Offset = "0x1A727B4", Length = "0xC")]
			[Token(Token = "0x600003A")]
			public override void Reset() { }

			[Address(RVA = "0x1A7271C", Offset = "0x1A7271C", Length = "0x64")]
			[Token(Token = "0x6000037")]
			private override object System.Collections.IEnumerator.get_Current() { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000010")]
		private PlayableOutputHandle* m_Outputs; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000011")]
		private int m_Count; //Field offset: 0x18

		[Token(Token = "0x17000007")]
		public override int Count
		{
			[Address(RVA = "0x1A725A0", Offset = "0x1A725A0", Length = "0x8")]
			[Token(Token = "0x6000032")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000006")]
		public override DataPlayableOutput Item
		{
			[Address(RVA = "0x1A7247C", Offset = "0x1A7247C", Length = "0x124")]
			[Token(Token = "0x6000031")]
			 get { } //Length: 292
		}

		[Address(RVA = "0x1A72228", Offset = "0x1A72228", Length = "0x30")]
		[Token(Token = "0x6000030")]
		public DataPlayableOutputList(PlayableOutputHandle* outputs, int count) { }

		[Address(RVA = "0x1A725A0", Offset = "0x1A725A0", Length = "0x8")]
		[Token(Token = "0x6000032")]
		public override int get_Count() { }

		[Address(RVA = "0x1A7247C", Offset = "0x1A7247C", Length = "0x124")]
		[Token(Token = "0x6000031")]
		public override DataPlayableOutput get_Item(int index) { }

		[Address(RVA = "0x1A725A8", Offset = "0x1A725A8", Length = "0x64")]
		[Token(Token = "0x6000033")]
		public override IEnumerator<DataPlayableOutput> GetEnumerator() { }

		[Address(RVA = "0x1A7263C", Offset = "0x1A7263C", Length = "0x4")]
		[Token(Token = "0x6000034")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[Token(Token = "0x2000006")]
	internal sealed class PlayableSystemDelegate : MulticastDelegate
	{

		[Address(RVA = "0x1A72368", Offset = "0x1A72368", Length = "0x100")]
		[Token(Token = "0x600002E")]
		public PlayableSystemDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x1A72468", Offset = "0x1A72468", Length = "0x14")]
		[Token(Token = "0x600002F")]
		public override void Invoke(IReadOnlyList<DataPlayableOutput> outputs) { }

	}

	[Token(Token = "0x2000007")]
	internal enum PlayableSystemStage
	{
		FixedUpdate = 0,
		FixedUpdatePostPhysics = 1,
		Update = 2,
		AnimationBegin = 3,
		AnimationEnd = 4,
		LateUpdate = 5,
		Render = 6,
	}

	[Token(Token = "0x4000005")]
	private static Dictionary<Int32, Type> s_SystemTypes; //Field offset: 0x0
	[Token(Token = "0x4000006")]
	private static Dictionary<Int32, PlayableSystemDelegate> s_Delegates; //Field offset: 0x8
	[Token(Token = "0x4000007")]
	private static ReaderWriterLockSlim s_RWLock; //Field offset: 0x10

	[Address(RVA = "0x1A72258", Offset = "0x1A72258", Length = "0x110")]
	[Token(Token = "0x600002D")]
	private static PlayableSystems() { }

	[Address(RVA = "0x1A72054", Offset = "0x1A72054", Length = "0xC")]
	[Token(Token = "0x600002B")]
	private static int CombineTypeAndIndex(int typeIndex, PlayableSystemStage stage) { }

	[Address(RVA = "0x1A72060", Offset = "0x1A72060", Length = "0x1C8")]
	[RequiredByNativeCode]
	[Token(Token = "0x600002C")]
	private static bool Internal_CallSystemDelegate(int systemIndex, PlayableSystemStage stage, IntPtr outputsPtr, int numOutputs) { }

}

