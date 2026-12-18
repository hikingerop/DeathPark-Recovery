namespace UnityEngine.Timeline;

[Token(Token = "0x2000044")]
public abstract class Marker : ScriptableObject, IMarker
{
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[TimeField(UseEditMode::ApplyEditMode (1))]
	[Token(Token = "0x4000128")]
	[Tooltip("Time for the marker")]
	private double m_Time; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000129")]
	private TrackAsset <parent>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x170000BA")]
	public private override TrackAsset parent
	{
		[Address(RVA = "0x19BE054", Offset = "0x19BE054", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600027A")]
		 get { } //Length: 8
		[Address(RVA = "0x19BE05C", Offset = "0x19BE05C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600027B")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170000BB")]
	public override double time
	{
		[Address(RVA = "0x19BE064", Offset = "0x19BE064", Length = "0x8")]
		[Token(Token = "0x600027C")]
		 get { } //Length: 8
		[Address(RVA = "0x19BE06C", Offset = "0x19BE06C", Length = "0x70")]
		[Token(Token = "0x600027D")]
		 set { } //Length: 112
	}

	[Address(RVA = "0x19BE22C", Offset = "0x19BE22C", Length = "0x8")]
	[Token(Token = "0x6000280")]
	protected Marker() { }

	[Address(RVA = "0x19BE054", Offset = "0x19BE054", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600027A")]
	public override TrackAsset get_parent() { }

	[Address(RVA = "0x19BE064", Offset = "0x19BE064", Length = "0x8")]
	[Token(Token = "0x600027C")]
	public override double get_time() { }

	[Address(RVA = "0x19BE228", Offset = "0x19BE228", Length = "0x4")]
	[Token(Token = "0x600027F")]
	public override void OnInitialize(TrackAsset aPent) { }

	[Address(RVA = "0x19BE05C", Offset = "0x19BE05C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600027B")]
	private void set_parent(TrackAsset value) { }

	[Address(RVA = "0x19BE06C", Offset = "0x19BE06C", Length = "0x70")]
	[Token(Token = "0x600027D")]
	public override void set_time(double value) { }

	[Address(RVA = "0x19BE0DC", Offset = "0x19BE0DC", Length = "0x14C")]
	[Token(Token = "0x600027E")]
	private override void UnityEngine.Timeline.IMarker.Initialize(TrackAsset parentTrack) { }

}

