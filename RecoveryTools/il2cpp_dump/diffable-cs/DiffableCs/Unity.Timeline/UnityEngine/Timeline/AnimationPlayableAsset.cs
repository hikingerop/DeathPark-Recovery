namespace UnityEngine.Timeline;

[NotKeyable]
[Token(Token = "0x200000A")]
public class AnimationPlayableAsset : PlayableAsset, ITimelineClipAsset, IPropertyPreview, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[Token(Token = "0x200000E")]
	private sealed class <get_outputs>d__45 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000029")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400002A")]
		private PlayableBinding <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400002B")]
		private int <>l__initialThreadId; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400002C")]
		public AnimationPlayableAsset <>4__this; //Field offset: 0x40

		[Token(Token = "0x17000012")]
		private override PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current
		{
			[Address(RVA = "0x19A6738", Offset = "0x19A6738", Length = "0x10")]
			[DebuggerHidden]
			[Token(Token = "0x6000040")]
			private get { } //Length: 16
		}

		[Token(Token = "0x17000013")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x19A6780", Offset = "0x19A6780", Length = "0x60")]
			[DebuggerHidden]
			[Token(Token = "0x6000042")]
			private get { } //Length: 96
		}

		[Address(RVA = "0x19A5CE0", Offset = "0x19A5CE0", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x600003D")]
		public <get_outputs>d__45(int <>1__state) { }

		[Address(RVA = "0x19A66B4", Offset = "0x19A66B4", Length = "0x84")]
		[Token(Token = "0x600003F")]
		private override bool MoveNext() { }

		[Address(RVA = "0x19A67E0", Offset = "0x19A67E0", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x6000043")]
		private override IEnumerator<PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator() { }

		[Address(RVA = "0x19A6738", Offset = "0x19A6738", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x6000040")]
		private override PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current() { }

		[Address(RVA = "0x19A687C", Offset = "0x19A687C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000044")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x19A6780", Offset = "0x19A6780", Length = "0x60")]
		[DebuggerHidden]
		[Token(Token = "0x6000042")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x19A6748", Offset = "0x19A6748", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000041")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x19A66B0", Offset = "0x19A66B0", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600003E")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x200000D")]
	private static class AnimationPlayableAssetUpgrade
	{

		[Address(RVA = "0x19A6558", Offset = "0x19A6558", Length = "0x4C")]
		[Token(Token = "0x600003C")]
		public static void ConvertRotationToEuler(AnimationPlayableAsset asset) { }

	}

	[Token(Token = "0x200000B")]
	internal enum LoopMode
	{
		UseSourceAsset = 0,
		On = 1,
		Off = 2,
	}

	[Token(Token = "0x200000C")]
	private enum Versions
	{
		Initial = 0,
		RotationAsEuler = 1,
	}

	[Token(Token = "0x400001F")]
	private static readonly int k_LatestVersion; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000016")]
	private AnimationClip m_Clip; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000017")]
	private Vector3 m_Position; //Field offset: 0x20
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	[Token(Token = "0x4000018")]
	private Vector3 m_EulerAngles; //Field offset: 0x2C
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000019")]
	private bool m_UseTrackMatchFields; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	[Token(Token = "0x400001A")]
	private MatchTargetFields m_MatchTargetFields; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x400001B")]
	private bool m_RemoveStartOffset; //Field offset: 0x40
	[FieldOffset(Offset = "0x41")]
	[SerializeField]
	[Token(Token = "0x400001C")]
	private bool m_ApplyFootIK; //Field offset: 0x41
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	[Token(Token = "0x400001D")]
	private LoopMode m_Loop; //Field offset: 0x44
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400001E")]
	private AppliedOffsetMode <appliedOffsetMode>k__BackingField; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000020")]
	private int m_Version; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[HideInInspector]
	[Obsolete("Use m_RotationEuler Instead", False)]
	[SerializeField]
	[Token(Token = "0x4000021")]
	private Quaternion m_Rotation; //Field offset: 0x50

	[Token(Token = "0x1700000D")]
	internal AppliedOffsetMode appliedOffsetMode
	{
		[Address(RVA = "0x19A5B10", Offset = "0x19A5B10", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000029")]
		internal get { } //Length: 8
		[Address(RVA = "0x19A5B18", Offset = "0x19A5B18", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600002A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700000A")]
	public bool applyFootIK
	{
		[Address(RVA = "0x19A5980", Offset = "0x19A5980", Length = "0x8")]
		[Token(Token = "0x6000024")]
		 get { } //Length: 8
		[Address(RVA = "0x19A5988", Offset = "0x19A5988", Length = "0x8")]
		[Token(Token = "0x6000025")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public AnimationClip clip
	{
		[Address(RVA = "0x19A5B20", Offset = "0x19A5B20", Length = "0x8")]
		[Token(Token = "0x600002B")]
		 get { } //Length: 8
		[Address(RVA = "0x19A5B28", Offset = "0x19A5B28", Length = "0xC0")]
		[Token(Token = "0x600002C")]
		 set { } //Length: 192
	}

	[Token(Token = "0x17000011")]
	public override ClipCaps clipCaps
	{
		[Address(RVA = "0x19A6268", Offset = "0x19A6268", Length = "0xE4")]
		[Token(Token = "0x6000033")]
		 get { } //Length: 228
	}

	[Token(Token = "0x1700000F")]
	public virtual double duration
	{
		[Address(RVA = "0x19A5BE8", Offset = "0x19A5BE8", Length = "0x84")]
		[Token(Token = "0x600002D")]
		 get { } //Length: 132
	}

	[Token(Token = "0x17000006")]
	public Vector3 eulerAngles
	{
		[Address(RVA = "0x19A5938", Offset = "0x19A5938", Length = "0xC")]
		[Token(Token = "0x600001C")]
		 get { } //Length: 12
		[Address(RVA = "0x19A5944", Offset = "0x19A5944", Length = "0xC")]
		[Token(Token = "0x600001D")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700000C")]
	internal bool hasRootTransforms
	{
		[Address(RVA = "0x19A59A0", Offset = "0x19A59A0", Length = "0xA4")]
		[Token(Token = "0x6000028")]
		internal get { } //Length: 164
	}

	[Token(Token = "0x1700000B")]
	public LoopMode loop
	{
		[Address(RVA = "0x19A5990", Offset = "0x19A5990", Length = "0x8")]
		[Token(Token = "0x6000026")]
		 get { } //Length: 8
		[Address(RVA = "0x19A5998", Offset = "0x19A5998", Length = "0x8")]
		[Token(Token = "0x6000027")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000008")]
	public MatchTargetFields matchTargetFields
	{
		[Address(RVA = "0x19A5960", Offset = "0x19A5960", Length = "0x8")]
		[Token(Token = "0x6000020")]
		 get { } //Length: 8
		[Address(RVA = "0x19A5968", Offset = "0x19A5968", Length = "0x8")]
		[Token(Token = "0x6000021")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	public virtual IEnumerable<PlayableBinding> outputs
	{
		[Address(RVA = "0x19A5C6C", Offset = "0x19A5C6C", Length = "0x74")]
		[IteratorStateMachine(typeof(<get_outputs>d__45))]
		[Token(Token = "0x600002E")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000004")]
	public Vector3 position
	{
		[Address(RVA = "0x19A58B4", Offset = "0x19A58B4", Length = "0xC")]
		[Token(Token = "0x6000018")]
		 get { } //Length: 12
		[Address(RVA = "0x19A58C0", Offset = "0x19A58C0", Length = "0xC")]
		[Token(Token = "0x6000019")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000009")]
	public bool removeStartOffset
	{
		[Address(RVA = "0x19A5970", Offset = "0x19A5970", Length = "0x8")]
		[Token(Token = "0x6000022")]
		 get { } //Length: 8
		[Address(RVA = "0x19A5978", Offset = "0x19A5978", Length = "0x8")]
		[Token(Token = "0x6000023")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000005")]
	public Quaternion rotation
	{
		[Address(RVA = "0x19A58CC", Offset = "0x19A58CC", Length = "0x30")]
		[Token(Token = "0x600001A")]
		 get { } //Length: 48
		[Address(RVA = "0x19A58FC", Offset = "0x19A58FC", Length = "0x3C")]
		[Token(Token = "0x600001B")]
		 set { } //Length: 60
	}

	[Token(Token = "0x17000007")]
	public bool useTrackMatchFields
	{
		[Address(RVA = "0x19A5950", Offset = "0x19A5950", Length = "0x8")]
		[Token(Token = "0x600001E")]
		 get { } //Length: 8
		[Address(RVA = "0x19A5958", Offset = "0x19A5958", Length = "0x8")]
		[Token(Token = "0x600001F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x19A6664", Offset = "0x19A6664", Length = "0x4C")]
	[Token(Token = "0x600003B")]
	private static AnimationPlayableAsset() { }

	[Address(RVA = "0x19A65A4", Offset = "0x19A65A4", Length = "0xC0")]
	[Token(Token = "0x600003A")]
	public AnimationPlayableAsset() { }

	[Address(RVA = "0x19A5DEC", Offset = "0x19A5DEC", Length = "0x3F0")]
	[Token(Token = "0x6000030")]
	internal static Playable CreatePlayable(PlayableGraph graph, AnimationClip clip, Vector3 positionOffset, Vector3 eulerOffset, bool removeStartOffset, AppliedOffsetMode mode, bool applyFootIK, LoopMode loop) { }

	[Address(RVA = "0x19A5D14", Offset = "0x19A5D14", Length = "0xD8")]
	[Token(Token = "0x600002F")]
	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	[Address(RVA = "0x19A63B8", Offset = "0x19A63B8", Length = "0xAC")]
	[Token(Token = "0x6000035")]
	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	[Address(RVA = "0x19A5B10", Offset = "0x19A5B10", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000029")]
	internal AppliedOffsetMode get_appliedOffsetMode() { }

	[Address(RVA = "0x19A5980", Offset = "0x19A5980", Length = "0x8")]
	[Token(Token = "0x6000024")]
	public bool get_applyFootIK() { }

	[Address(RVA = "0x19A5B20", Offset = "0x19A5B20", Length = "0x8")]
	[Token(Token = "0x600002B")]
	public AnimationClip get_clip() { }

	[Address(RVA = "0x19A6268", Offset = "0x19A6268", Length = "0xE4")]
	[Token(Token = "0x6000033")]
	public override ClipCaps get_clipCaps() { }

	[Address(RVA = "0x19A5BE8", Offset = "0x19A5BE8", Length = "0x84")]
	[Token(Token = "0x600002D")]
	public virtual double get_duration() { }

	[Address(RVA = "0x19A5938", Offset = "0x19A5938", Length = "0xC")]
	[Token(Token = "0x600001C")]
	public Vector3 get_eulerAngles() { }

	[Address(RVA = "0x19A59A0", Offset = "0x19A59A0", Length = "0xA4")]
	[Token(Token = "0x6000028")]
	internal bool get_hasRootTransforms() { }

	[Address(RVA = "0x19A5990", Offset = "0x19A5990", Length = "0x8")]
	[Token(Token = "0x6000026")]
	public LoopMode get_loop() { }

	[Address(RVA = "0x19A5960", Offset = "0x19A5960", Length = "0x8")]
	[Token(Token = "0x6000020")]
	public MatchTargetFields get_matchTargetFields() { }

	[Address(RVA = "0x19A5C6C", Offset = "0x19A5C6C", Length = "0x74")]
	[IteratorStateMachine(typeof(<get_outputs>d__45))]
	[Token(Token = "0x600002E")]
	public virtual IEnumerable<PlayableBinding> get_outputs() { }

	[Address(RVA = "0x19A58B4", Offset = "0x19A58B4", Length = "0xC")]
	[Token(Token = "0x6000018")]
	public Vector3 get_position() { }

	[Address(RVA = "0x19A5970", Offset = "0x19A5970", Length = "0x8")]
	[Token(Token = "0x6000022")]
	public bool get_removeStartOffset() { }

	[Address(RVA = "0x19A58CC", Offset = "0x19A58CC", Length = "0x30")]
	[Token(Token = "0x600001A")]
	public Quaternion get_rotation() { }

	[Address(RVA = "0x19A5950", Offset = "0x19A5950", Length = "0x8")]
	[Token(Token = "0x600001E")]
	public bool get_useTrackMatchFields() { }

	[Address(RVA = "0x19A5A44", Offset = "0x19A5A44", Length = "0xCC")]
	[Token(Token = "0x6000036")]
	internal static bool HasRootTransforms(AnimationClip clip) { }

	[Address(RVA = "0x19A6548", Offset = "0x19A6548", Length = "0x10")]
	[Token(Token = "0x6000039")]
	private void OnUpgradeFromVersion(int oldVersion) { }

	[Address(RVA = "0x19A634C", Offset = "0x19A634C", Length = "0x6C")]
	[Token(Token = "0x6000034")]
	public void ResetOffsets() { }

	[Address(RVA = "0x19A5B18", Offset = "0x19A5B18", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600002A")]
	internal void set_appliedOffsetMode(AppliedOffsetMode value) { }

	[Address(RVA = "0x19A5988", Offset = "0x19A5988", Length = "0x8")]
	[Token(Token = "0x6000025")]
	public void set_applyFootIK(bool value) { }

	[Address(RVA = "0x19A5B28", Offset = "0x19A5B28", Length = "0xC0")]
	[Token(Token = "0x600002C")]
	public void set_clip(AnimationClip value) { }

	[Address(RVA = "0x19A5944", Offset = "0x19A5944", Length = "0xC")]
	[Token(Token = "0x600001D")]
	public void set_eulerAngles(Vector3 value) { }

	[Address(RVA = "0x19A5998", Offset = "0x19A5998", Length = "0x8")]
	[Token(Token = "0x6000027")]
	public void set_loop(LoopMode value) { }

	[Address(RVA = "0x19A5968", Offset = "0x19A5968", Length = "0x8")]
	[Token(Token = "0x6000021")]
	public void set_matchTargetFields(MatchTargetFields value) { }

	[Address(RVA = "0x19A58C0", Offset = "0x19A58C0", Length = "0xC")]
	[Token(Token = "0x6000019")]
	public void set_position(Vector3 value) { }

	[Address(RVA = "0x19A5978", Offset = "0x19A5978", Length = "0x8")]
	[Token(Token = "0x6000023")]
	public void set_removeStartOffset(bool value) { }

	[Address(RVA = "0x19A58FC", Offset = "0x19A58FC", Length = "0x3C")]
	[Token(Token = "0x600001B")]
	public void set_rotation(Quaternion value) { }

	[Address(RVA = "0x19A5958", Offset = "0x19A5958", Length = "0x8")]
	[Token(Token = "0x600001F")]
	public void set_useTrackMatchFields(bool value) { }

	[Address(RVA = "0x19A61F4", Offset = "0x19A61F4", Length = "0x74")]
	[Token(Token = "0x6000031")]
	private static bool ShouldApplyOffset(AppliedOffsetMode mode, AnimationClip clip) { }

	[Address(RVA = "0x19A61DC", Offset = "0x19A61DC", Length = "0x18")]
	[Token(Token = "0x6000032")]
	private static bool ShouldApplyScaleRemove(AppliedOffsetMode mode) { }

	[Address(RVA = "0x19A64C4", Offset = "0x19A64C4", Length = "0x84")]
	[Token(Token = "0x6000038")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	[Address(RVA = "0x19A6464", Offset = "0x19A6464", Length = "0x60")]
	[Token(Token = "0x6000037")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

