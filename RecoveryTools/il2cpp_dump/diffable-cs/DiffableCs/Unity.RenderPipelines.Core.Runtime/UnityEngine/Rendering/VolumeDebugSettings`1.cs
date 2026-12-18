namespace UnityEngine.Rendering;

[Token(Token = "0x20000DC")]
public abstract class VolumeDebugSettings : IVolumeDebugSettings
{
	[CompilerGenerated]
	[Token(Token = "0x20000DD")]
	private sealed class <>c
	{
		[Token(Token = "0x40002C2")]
		public static readonly <>c<T> <>9; //Field offset: 0x0
		[Token(Token = "0x40002C3")]
		public static Func<Volume, Boolean> <>9__34_0; //Field offset: 0x0
		[Token(Token = "0x40002C4")]
		public static Func<FieldInfo, Boolean> <>9__36_0; //Field offset: 0x0
		[Token(Token = "0x40002C5")]
		public static Func<Type, Boolean> <>9__43_0; //Field offset: 0x0
		[Token(Token = "0x40002C6")]
		public static Func<Type, Boolean> <>9__43_1; //Field offset: 0x0
		[Token(Token = "0x40002C7")]
		public static Func<Type, String> <>9__43_2; //Field offset: 0x0

		[Address(RVA = "0xF66AC8", Offset = "0xF66AC8", Length = "0xD8")]
		[Token(Token = "0x600074F")]
		private static <>c() { }

		[Address(RVA = "0xF66BA0", Offset = "0xF66BA0", Length = "0x8")]
		[Token(Token = "0x6000750")]
		public <>c() { }

		[Address(RVA = "0xF66CC4", Offset = "0xF66CC4", Length = "0x90")]
		[Token(Token = "0x6000753")]
		internal bool <get_componentTypes>b__43_0(Type t) { }

		[Address(RVA = "0xF66D54", Offset = "0xF66D54", Length = "0x90")]
		[Token(Token = "0x6000754")]
		internal bool <get_componentTypes>b__43_1(Type t) { }

		[Address(RVA = "0xF66DE4", Offset = "0xF66DE4", Length = "0x54")]
		[Token(Token = "0x6000755")]
		internal string <get_componentTypes>b__43_2(Type t) { }

		[Address(RVA = "0xF66C20", Offset = "0xF66C20", Length = "0xA4")]
		[Token(Token = "0x6000752")]
		internal bool <GetStates>b__36_0(FieldInfo t) { }

		[Address(RVA = "0xF66BA8", Offset = "0xF66BA8", Length = "0x78")]
		[Token(Token = "0x6000751")]
		internal bool <GetVolumes>b__34_0(Volume v) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000DE")]
	private sealed class <>c__DisplayClass22_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40002C8")]
		public Type value; //Field offset: 0x0

		[Address(RVA = "0xF6D520", Offset = "0xF6D520", Length = "0x8")]
		[Token(Token = "0x6000756")]
		public <>c__DisplayClass22_0() { }

		[Address(RVA = "0xF6D528", Offset = "0xF6D528", Length = "0x44")]
		[Token(Token = "0x6000757")]
		internal bool <set_selectedComponentType>b__0(ValueTuple<String, Type> t) { }

	}

	[Token(Token = "0x40002C0")]
	private static List<Type> s_ComponentTypes; //Field offset: 0x0
	[CompilerGenerated]
	[Token(Token = "0x40002C1")]
	private static List<T> <additionalCameraDatas>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002B8")]
	private int <selectedComponent>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002B9")]
	protected int m_SelectedCameraIndex; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002BA")]
	private Camera[] m_CamerasArray; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002BB")]
	private List<Camera> m_Cameras; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002BC")]
	private readonly Type <targetRenderPipeline>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002BD")]
	private Single[] weights; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002BE")]
	private Volume[] volumes; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002BF")]
	private VolumeParameter[2] savedStates; //Field offset: 0x0

	[Obsolete("Cameras are auto registered/unregistered, use property cameras", False)]
	[Token(Token = "0x170000CB")]
	protected private static List<T> additionalCameraDatas
	{
		[Address(RVA = "0x10C45B0", Offset = "0x10C45B0", Length = "0x7C")]
		[CompilerGenerated]
		[Token(Token = "0x6000749")]
		 get { } //Length: 124
		[Address(RVA = "0x10C462C", Offset = "0x10C462C", Length = "0xC4")]
		[CompilerGenerated]
		[Token(Token = "0x600074A")]
		private set { } //Length: 196
	}

	[Token(Token = "0x170000C3")]
	public override IEnumerable<Camera> cameras
	{
		[Address(RVA = "0x10C2A60", Offset = "0x10C2A60", Length = "0x25C")]
		[Token(Token = "0x6000735")]
		 get { } //Length: 604
	}

	[Obsolete("Please use volumeComponentsPathAndType instead, and get the second element of the tuple", False)]
	[Token(Token = "0x170000CA")]
	public static List<Type> componentTypes
	{
		[Address(RVA = "0x10C3D1C", Offset = "0x10C3D1C", Length = "0x72C")]
		[Token(Token = "0x6000747")]
		 get { } //Length: 1836
	}

	[Token(Token = "0x170000C1")]
	public override Camera selectedCamera
	{
		[Address(RVA = "0x10C27B8", Offset = "0x10C27B8", Length = "0xB0")]
		[Token(Token = "0x6000732")]
		 get { } //Length: 176
	}

	[Token(Token = "0x170000C2")]
	public override int selectedCameraIndex
	{
		[Address(RVA = "0x10C2868", Offset = "0x10C2868", Length = "0xDC")]
		[Token(Token = "0x6000733")]
		 get { } //Length: 220
		[Address(RVA = "0x10C2944", Offset = "0x10C2944", Length = "0x11C")]
		[Token(Token = "0x6000734")]
		 set { } //Length: 284
	}

	[Token(Token = "0x170000C5")]
	public abstract LayerMask selectedCameraLayerMask
	{
		[Token(Token = "0x6000737")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000C6")]
	public abstract Vector3 selectedCameraPosition
	{
		[Token(Token = "0x6000738")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000C4")]
	public abstract VolumeStack selectedCameraVolumeStack
	{
		[Token(Token = "0x6000736")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000C0")]
	public override int selectedComponent
	{
		[Address(RVA = "0x10C27A8", Offset = "0x10C27A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000730")]
		 get { } //Length: 8
		[Address(RVA = "0x10C27B0", Offset = "0x10C27B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000731")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000C7")]
	public override Type selectedComponentType
	{
		[Address(RVA = "0x10C2CBC", Offset = "0x10C2CBC", Length = "0x80")]
		[Token(Token = "0x6000739")]
		 get { } //Length: 128
		[Address(RVA = "0x10C2D3C", Offset = "0x10C2D3C", Length = "0xF8")]
		[Token(Token = "0x600073A")]
		 set { } //Length: 248
	}

	[Obsolete("This property is obsolete and kept only for not breaking user code. VolumeDebugSettings will use current pipeline when it needs to gather volume component types and paths. #from(23.2)", False)]
	[Token(Token = "0x170000C9")]
	public override Type targetRenderPipeline
	{
		[Address(RVA = "0x10C2ED0", Offset = "0x10C2ED0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600073C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C8")]
	public List<ValueTuple`2<String, Type>> volumeComponentsPathAndType
	{
		[Address(RVA = "0x10C2E34", Offset = "0x10C2E34", Length = "0x9C")]
		[Token(Token = "0x600073B")]
		 get { } //Length: 156
	}

	[Address(RVA = "0x10C4B8C", Offset = "0x10C4B8C", Length = "0xE0")]
	[Token(Token = "0x600074E")]
	private static VolumeDebugSettings`1() { }

	[Address(RVA = "0x10C4B08", Offset = "0x10C4B08", Length = "0x84")]
	[Token(Token = "0x600074D")]
	protected VolumeDebugSettings`1() { }

	[Address(RVA = "0x10C3934", Offset = "0x10C3934", Length = "0x148")]
	[Token(Token = "0x6000743")]
	private bool ChangedStates(VolumeParameter[2] newStates) { }

	[Address(RVA = "0x10C4448", Offset = "0x10C4448", Length = "0x168")]
	[Obsolete("Please use componentPathAndType instead, and get the first element of the tuple", False)]
	[Token(Token = "0x6000748")]
	public static string ComponentDisplayName(Type component) { }

	[Address(RVA = "0x10C30E0", Offset = "0x10C30E0", Length = "0x2AC")]
	[Token(Token = "0x6000740")]
	private float ComputeWeight(Volume volume, Vector3 triggerPos) { }

	[Address(RVA = "0x10C45B0", Offset = "0x10C45B0", Length = "0x7C")]
	[CompilerGenerated]
	[Token(Token = "0x6000749")]
	protected static List<T> get_additionalCameraDatas() { }

	[Address(RVA = "0x10C2A60", Offset = "0x10C2A60", Length = "0x25C")]
	[Token(Token = "0x6000735")]
	public override IEnumerable<Camera> get_cameras() { }

	[Address(RVA = "0x10C3D1C", Offset = "0x10C3D1C", Length = "0x72C")]
	[Token(Token = "0x6000747")]
	public static List<Type> get_componentTypes() { }

	[Address(RVA = "0x10C27B8", Offset = "0x10C27B8", Length = "0xB0")]
	[Token(Token = "0x6000732")]
	public override Camera get_selectedCamera() { }

	[Address(RVA = "0x10C2868", Offset = "0x10C2868", Length = "0xDC")]
	[Token(Token = "0x6000733")]
	public override int get_selectedCameraIndex() { }

	[Token(Token = "0x6000737")]
	public abstract LayerMask get_selectedCameraLayerMask() { }

	[Token(Token = "0x6000738")]
	public abstract Vector3 get_selectedCameraPosition() { }

	[Token(Token = "0x6000736")]
	public abstract VolumeStack get_selectedCameraVolumeStack() { }

	[Address(RVA = "0x10C27A8", Offset = "0x10C27A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000730")]
	public override int get_selectedComponent() { }

	[Address(RVA = "0x10C2CBC", Offset = "0x10C2CBC", Length = "0x80")]
	[Token(Token = "0x6000739")]
	public override Type get_selectedComponentType() { }

	[Address(RVA = "0x10C2ED0", Offset = "0x10C2ED0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600073C")]
	public override Type get_targetRenderPipeline() { }

	[Address(RVA = "0x10C2E34", Offset = "0x10C2E34", Length = "0x9C")]
	[Token(Token = "0x600073B")]
	public List<ValueTuple`2<String, Type>> get_volumeComponentsPathAndType() { }

	[Address(RVA = "0x10C2F70", Offset = "0x10C2F70", Length = "0x80")]
	[Token(Token = "0x600073E")]
	internal VolumeParameter GetParameter(FieldInfo field) { }

	[Address(RVA = "0x10C2ED8", Offset = "0x10C2ED8", Length = "0x98")]
	[Token(Token = "0x600073D")]
	internal VolumeParameter GetParameter(VolumeComponent component, FieldInfo field) { }

	[Address(RVA = "0x10C2FF0", Offset = "0x10C2FF0", Length = "0xF0")]
	[Token(Token = "0x600073F")]
	internal VolumeParameter GetParameter(Volume volume, FieldInfo field) { }

	[Address(RVA = "0x10C35A4", Offset = "0x10C35A4", Length = "0x390")]
	[Token(Token = "0x6000742")]
	private VolumeParameter[2] GetStates() { }

	[Address(RVA = "0x10C338C", Offset = "0x10C338C", Length = "0x218")]
	[Token(Token = "0x6000741")]
	public override Volume[] GetVolumes() { }

	[Address(RVA = "0x10C3C80", Offset = "0x10C3C80", Length = "0x48")]
	[Token(Token = "0x6000745")]
	public override float GetVolumeWeight(Volume volume) { }

	[Address(RVA = "0x10C3A7C", Offset = "0x10C3A7C", Length = "0x204")]
	[Token(Token = "0x6000744")]
	public override bool RefreshVolumes(Volume[] newVolumes) { }

	[Address(RVA = "0x10C46F0", Offset = "0x10C46F0", Length = "0x20C")]
	[Obsolete("Cameras are auto registered/unregistered", False)]
	[Token(Token = "0x600074B")]
	public static void RegisterCamera(T additionalCamera) { }

	[Address(RVA = "0x10C462C", Offset = "0x10C462C", Length = "0xC4")]
	[CompilerGenerated]
	[Token(Token = "0x600074A")]
	private static void set_additionalCameraDatas(List<T> value) { }

	[Address(RVA = "0x10C2944", Offset = "0x10C2944", Length = "0x11C")]
	[Token(Token = "0x6000734")]
	public override void set_selectedCameraIndex(int value) { }

	[Address(RVA = "0x10C27B0", Offset = "0x10C27B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000731")]
	public override void set_selectedComponent(int value) { }

	[Address(RVA = "0x10C2D3C", Offset = "0x10C2D3C", Length = "0xF8")]
	[Token(Token = "0x600073A")]
	public override void set_selectedComponentType(Type value) { }

	[Address(RVA = "0x10C48FC", Offset = "0x10C48FC", Length = "0x20C")]
	[Obsolete("Cameras are auto registered/unregistered", False)]
	[Token(Token = "0x600074C")]
	public static void UnRegisterCamera(T additionalCamera) { }

	[Address(RVA = "0x10C3CC8", Offset = "0x10C3CC8", Length = "0x54")]
	[Token(Token = "0x6000746")]
	public override bool VolumeHasInfluence(Volume volume) { }

}

