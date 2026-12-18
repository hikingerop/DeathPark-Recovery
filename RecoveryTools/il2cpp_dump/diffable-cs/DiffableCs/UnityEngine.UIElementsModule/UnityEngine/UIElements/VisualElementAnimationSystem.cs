namespace UnityEngine.UIElements;

[Token(Token = "0x20004F9")]
internal class VisualElementAnimationSystem : BaseVisualTreeUpdater
{
	[Token(Token = "0x400104D")]
	private static readonly string s_Description; //Field offset: 0x0
	[Token(Token = "0x400104E")]
	private static readonly ProfilerMarker s_ProfilerMarker; //Field offset: 0x8
	[Token(Token = "0x400104F")]
	private static readonly string s_StylePropertyAnimationDescription; //Field offset: 0x10
	[Token(Token = "0x4001050")]
	private static readonly ProfilerMarker s_StylePropertyAnimationProfilerMarker; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001049")]
	private HashSet<IValueAnimationUpdate> m_Animations; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400104A")]
	private List<IValueAnimationUpdate> m_IterationList; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400104B")]
	private bool m_HasNewAnimations; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x400104C")]
	private bool m_IterationListDirty; //Field offset: 0x39
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001051")]
	private long lastUpdate; //Field offset: 0x40

	[Token(Token = "0x17000965")]
	public virtual ProfilerMarker profilerMarker
	{
		[Address(RVA = "0x1BBDC14", Offset = "0x1BBDC14", Length = "0x58")]
		[Token(Token = "0x60023D2")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000966")]
	private static ProfilerMarker stylePropertyAnimationProfilerMarker
	{
		[Address(RVA = "0x1BBDC6C", Offset = "0x1BBDC6C", Length = "0x58")]
		[Token(Token = "0x60023D3")]
		private get { } //Length: 88
	}

	[Address(RVA = "0x1BBE638", Offset = "0x1BBE638", Length = "0xD0")]
	[Token(Token = "0x60023DB")]
	private static VisualElementAnimationSystem() { }

	[Address(RVA = "0x1BBE568", Offset = "0x1BBE568", Length = "0xC8")]
	[Token(Token = "0x60023DA")]
	public VisualElementAnimationSystem() { }

	[Address(RVA = "0x1BBDC14", Offset = "0x1BBDC14", Length = "0x58")]
	[Token(Token = "0x60023D2")]
	public virtual ProfilerMarker get_profilerMarker() { }

	[Address(RVA = "0x1BBDC6C", Offset = "0x1BBDC6C", Length = "0x58")]
	[Token(Token = "0x60023D3")]
	private static ProfilerMarker get_stylePropertyAnimationProfilerMarker() { }

	[Address(RVA = "0x1BBE564", Offset = "0x1BBE564", Length = "0x4")]
	[Token(Token = "0x60023D9")]
	public virtual void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	[Address(RVA = "0x1BBDF04", Offset = "0x1BBDF04", Length = "0x64")]
	[Token(Token = "0x60023D6")]
	public void RegisterAnimation(IValueAnimationUpdate anim) { }

	[Address(RVA = "0x1BBDF68", Offset = "0x1BBDF68", Length = "0x1DC")]
	[Token(Token = "0x60023D7")]
	public void RegisterAnimations(List<IValueAnimationUpdate> anims) { }

	[Address(RVA = "0x1BBDCC4", Offset = "0x1BBDCC4", Length = "0x64")]
	[Token(Token = "0x60023D4")]
	public void UnregisterAnimation(IValueAnimationUpdate anim) { }

	[Address(RVA = "0x1BBDD28", Offset = "0x1BBDD28", Length = "0x1DC")]
	[Token(Token = "0x60023D5")]
	public void UnregisterAnimations(List<IValueAnimationUpdate> anims) { }

	[Address(RVA = "0x1BBE144", Offset = "0x1BBE144", Length = "0x418")]
	[Token(Token = "0x60023D8")]
	public virtual void Update() { }

}

