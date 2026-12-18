namespace UnityEngine;

[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemModulesScriptBindings.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
[NativeHeader("ParticleSystemScriptingClasses.h")]
[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemScriptBindings.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystemGeometryJob.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
[NativeHeader("ParticleSystemScriptingClasses.h")]
[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemScriptBindings.h")]
[RequireComponent(typeof(Transform))]
[Token(Token = "0x2000002")]
[UsedByNativeCode]
public sealed class ParticleSystem : Component
{
	[Token(Token = "0x200000A")]
	internal struct EmitParams
	{
		[FieldOffset(Offset = "0x0")]
		[NativeName("particle")]
		[Token(Token = "0x4000025")]
		private Particle m_Particle; //Field offset: 0x0
		[FieldOffset(Offset = "0x84")]
		[NativeName("positionSet")]
		[Token(Token = "0x4000026")]
		private bool m_PositionSet; //Field offset: 0x84
		[FieldOffset(Offset = "0x85")]
		[NativeName("velocitySet")]
		[Token(Token = "0x4000027")]
		private bool m_VelocitySet; //Field offset: 0x85
		[FieldOffset(Offset = "0x86")]
		[NativeName("axisOfRotationSet")]
		[Token(Token = "0x4000028")]
		private bool m_AxisOfRotationSet; //Field offset: 0x86
		[FieldOffset(Offset = "0x87")]
		[NativeName("rotationSet")]
		[Token(Token = "0x4000029")]
		private bool m_RotationSet; //Field offset: 0x87
		[FieldOffset(Offset = "0x88")]
		[NativeName("rotationalSpeedSet")]
		[Token(Token = "0x400002A")]
		private bool m_AngularVelocitySet; //Field offset: 0x88
		[FieldOffset(Offset = "0x89")]
		[NativeName("startSizeSet")]
		[Token(Token = "0x400002B")]
		private bool m_StartSizeSet; //Field offset: 0x89
		[FieldOffset(Offset = "0x8A")]
		[NativeName("startColorSet")]
		[Token(Token = "0x400002C")]
		private bool m_StartColorSet; //Field offset: 0x8A
		[FieldOffset(Offset = "0x8B")]
		[NativeName("randomSeedSet")]
		[Token(Token = "0x400002D")]
		private bool m_RandomSeedSet; //Field offset: 0x8B
		[FieldOffset(Offset = "0x8C")]
		[NativeName("startLifetimeSet")]
		[Token(Token = "0x400002E")]
		private bool m_StartLifetimeSet; //Field offset: 0x8C
		[FieldOffset(Offset = "0x8D")]
		[NativeName("meshIndexSet")]
		[Token(Token = "0x400002F")]
		private bool m_MeshIndexSet; //Field offset: 0x8D
		[FieldOffset(Offset = "0x8E")]
		[NativeName("applyShapeToPosition")]
		[Token(Token = "0x4000030")]
		private bool m_ApplyShapeToPosition; //Field offset: 0x8E

	}

	[Token(Token = "0x2000003")]
	internal struct MainModule
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000001")]
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		[Token(Token = "0x17000007")]
		public float duration
		{
			[Address(RVA = "0x1AA56CC", Offset = "0x1AA56CC", Length = "0x3C")]
			[Token(Token = "0x600001E")]
			 get { } //Length: 60
		}

		[Token(Token = "0x17000008")]
		public bool loop
		{
			[Address(RVA = "0x1AA5708", Offset = "0x1AA5708", Length = "0x3C")]
			[Token(Token = "0x600001F")]
			 get { } //Length: 60
		}

		[Token(Token = "0x1700000B")]
		public int maxParticles
		{
			[Address(RVA = "0x1AA5890", Offset = "0x1AA5890", Length = "0x44")]
			[NativeThrows]
			[Token(Token = "0x6000022")]
			 set { } //Length: 68
		}

		[Token(Token = "0x17000009")]
		public MinMaxGradient startColor
		{
			[Address(RVA = "0x1AA5744", Offset = "0x1AA5744", Length = "0x80")]
			[Token(Token = "0x6000020")]
			 set { } //Length: 128
		}

		[NativeName("StartColor")]
		[Token(Token = "0x1700000A")]
		private MinMaxGradientBlittable startColorBlittable
		{
			[Address(RVA = "0x1AA5808", Offset = "0x1AA5808", Length = "0x44")]
			[NativeThrows]
			[Token(Token = "0x6000021")]
			private set { } //Length: 68
		}

		[Address(RVA = "0x1AA56A4", Offset = "0x1AA56A4", Length = "0x8")]
		[Token(Token = "0x600001D")]
		internal MainModule(ParticleSystem particleSystem) { }

		[Address(RVA = "0x1AA56CC", Offset = "0x1AA56CC", Length = "0x3C")]
		[Token(Token = "0x600001E")]
		public float get_duration() { }

		[Address(RVA = "0x1AA5708", Offset = "0x1AA5708", Length = "0x3C")]
		[Token(Token = "0x600001F")]
		public bool get_loop() { }

		[Address(RVA = "0x1AA5890", Offset = "0x1AA5890", Length = "0x44")]
		[NativeThrows]
		[Token(Token = "0x6000022")]
		public void set_maxParticles(int value) { }

		[Address(RVA = "0x1AA5744", Offset = "0x1AA5744", Length = "0x80")]
		[Token(Token = "0x6000020")]
		public void set_startColor(MinMaxGradient value) { }

		[Address(RVA = "0x1AA5808", Offset = "0x1AA5808", Length = "0x44")]
		[NativeThrows]
		[Token(Token = "0x6000021")]
		private void set_startColorBlittable(MinMaxGradientBlittable value) { }

		[Address(RVA = "0x1AA584C", Offset = "0x1AA584C", Length = "0x44")]
		[Token(Token = "0x6000023")]
		private static void set_startColorBlittable_Injected(ref MainModule _unity_self, in MinMaxGradientBlittable value) { }

	}

	[NativeType(CodegenOptions::Custom (1), "MonoMinMaxCurve", Header = "Runtime/Scripting/ScriptingCommonStructDefinitions.h")]
	[RequiredByNativeCode]
	[Token(Token = "0x2000007")]
	public struct MinMaxCurveBlittable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000015")]
		private ParticleSystemCurveMode m_Mode; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000016")]
		private float m_CurveMultiplier; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000017")]
		private IntPtr m_CurveMin; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000018")]
		private IntPtr m_CurveMax; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000019")]
		internal float m_ConstantMin; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400001A")]
		internal float m_ConstantMax; //Field offset: 0x1C

	}

	[Token(Token = "0x2000008")]
	internal struct MinMaxGradient
	{
		[FieldOffset(Offset = "0x0")]
		[SerializeField]
		[Token(Token = "0x400001B")]
		internal ParticleSystemGradientMode m_Mode; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[SerializeField]
		[Token(Token = "0x400001C")]
		internal Gradient m_GradientMin; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		[Token(Token = "0x400001D")]
		internal Gradient m_GradientMax; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		[Token(Token = "0x400001E")]
		internal Color m_ColorMin; //Field offset: 0x18
		[FieldOffset(Offset = "0x28")]
		[SerializeField]
		[Token(Token = "0x400001F")]
		internal Color m_ColorMax; //Field offset: 0x28

		[Address(RVA = "0x1AA5B50", Offset = "0x1AA5B50", Length = "0x20")]
		[Token(Token = "0x6000037")]
		public MinMaxGradient(Color min, Color max) { }

	}

	[NativeType(CodegenOptions::Custom (1), "MonoMinMaxGradient", Header = "Runtime/Scripting/ScriptingCommonStructDefinitions.h")]
	[RequiredByNativeCode]
	[Token(Token = "0x2000009")]
	public struct MinMaxGradientBlittable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000020")]
		private ParticleSystemGradientMode m_Mode; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000021")]
		private IntPtr m_GradientMin; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000022")]
		private IntPtr m_GradientMax; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000023")]
		private Color m_ColorMin; //Field offset: 0x18
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000024")]
		private Color m_ColorMax; //Field offset: 0x28

		[Address(RVA = "0x1AA5B70", Offset = "0x1AA5B70", Length = "0x44")]
		[Token(Token = "0x6000039")]
		internal static MinMaxGradientBlittable FromMixMaxGradient(in MinMaxGradient minMaxGradient) { }

		[Address(RVA = "0x1AA57C4", Offset = "0x1AA57C4", Length = "0x44")]
		[Token(Token = "0x6000038")]
		public static MinMaxGradientBlittable op_Implicit(MinMaxGradient minMaxGradient) { }

	}

	[RequiredByNativeCode("particleSystemParticle", Optional = True)]
	[Token(Token = "0x2000006")]
	internal struct Particle
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000004")]
		private Vector3 m_Position; //Field offset: 0x0
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000005")]
		private Vector3 m_Velocity; //Field offset: 0xC
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000006")]
		private Vector3 m_AnimatedVelocity; //Field offset: 0x18
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000007")]
		private Vector3 m_InitialVelocity; //Field offset: 0x24
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000008")]
		private Vector3 m_AxisOfRotation; //Field offset: 0x30
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000009")]
		private Vector3 m_Rotation; //Field offset: 0x3C
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400000A")]
		private Vector3 m_AngularVelocity; //Field offset: 0x48
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400000B")]
		private Vector3 m_StartSize; //Field offset: 0x54
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400000C")]
		private Color32 m_StartColor; //Field offset: 0x60
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400000D")]
		private uint m_RandomSeed; //Field offset: 0x64
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400000E")]
		private uint m_ParentRandomSeed; //Field offset: 0x68
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400000F")]
		private float m_Lifetime; //Field offset: 0x6C
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000010")]
		private float m_StartLifetime; //Field offset: 0x70
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000011")]
		private int m_MeshIndex; //Field offset: 0x74
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000012")]
		private float m_EmitAccumulator0; //Field offset: 0x78
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000013")]
		private float m_EmitAccumulator1; //Field offset: 0x7C
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000014")]
		private uint m_Flags; //Field offset: 0x80

		[Token(Token = "0x17000017")]
		public Vector3 angularVelocity3D
		{
			[Address(RVA = "0x1AA4E30", Offset = "0x1AA4E30", Length = "0x38")]
			[Token(Token = "0x6000036")]
			 set { } //Length: 56
		}

		[Obsolete("Please use Particle.remainingLifetime instead. (UnityUpgradable) -> UnityEngine.ParticleSystem/Particle.remainingLifetime", False)]
		[Token(Token = "0x1700000E")]
		public float lifetime
		{
			[Address(RVA = "0x1AA4DDC", Offset = "0x1AA4DDC", Length = "0x8")]
			[Token(Token = "0x600002D")]
			 set { } //Length: 8
		}

		[Token(Token = "0x1700000F")]
		public Vector3 position
		{
			[Address(RVA = "0x1AA4DC4", Offset = "0x1AA4DC4", Length = "0xC")]
			[Token(Token = "0x600002E")]
			 set { } //Length: 12
		}

		[Token(Token = "0x17000014")]
		public uint randomSeed
		{
			[Address(RVA = "0x1AA4E70", Offset = "0x1AA4E70", Length = "0x8")]
			[Token(Token = "0x6000033")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000011")]
		public float remainingLifetime
		{
			[Address(RVA = "0x1AA5B48", Offset = "0x1AA5B48", Length = "0x8")]
			[Token(Token = "0x6000030")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000016")]
		public Vector3 rotation3D
		{
			[Address(RVA = "0x1AA4DF8", Offset = "0x1AA4DF8", Length = "0x38")]
			[Token(Token = "0x6000035")]
			 set { } //Length: 56
		}

		[Token(Token = "0x17000013")]
		public Color32 startColor
		{
			[Address(RVA = "0x1AA4E68", Offset = "0x1AA4E68", Length = "0x8")]
			[Token(Token = "0x6000032")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000012")]
		public float startLifetime
		{
			[Address(RVA = "0x1AA4DE4", Offset = "0x1AA4DE4", Length = "0x8")]
			[Token(Token = "0x6000031")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000015")]
		public float startSize
		{
			[Address(RVA = "0x1AA4DEC", Offset = "0x1AA4DEC", Length = "0xC")]
			[Token(Token = "0x6000034")]
			 set { } //Length: 12
		}

		[Token(Token = "0x17000010")]
		public Vector3 velocity
		{
			[Address(RVA = "0x1AA4DD0", Offset = "0x1AA4DD0", Length = "0xC")]
			[Token(Token = "0x600002F")]
			 set { } //Length: 12
		}

		[Address(RVA = "0x1AA4E30", Offset = "0x1AA4E30", Length = "0x38")]
		[Token(Token = "0x6000036")]
		public void set_angularVelocity3D(Vector3 value) { }

		[Address(RVA = "0x1AA4DDC", Offset = "0x1AA4DDC", Length = "0x8")]
		[Token(Token = "0x600002D")]
		public void set_lifetime(float value) { }

		[Address(RVA = "0x1AA4DC4", Offset = "0x1AA4DC4", Length = "0xC")]
		[Token(Token = "0x600002E")]
		public void set_position(Vector3 value) { }

		[Address(RVA = "0x1AA4E70", Offset = "0x1AA4E70", Length = "0x8")]
		[Token(Token = "0x6000033")]
		public void set_randomSeed(uint value) { }

		[Address(RVA = "0x1AA5B48", Offset = "0x1AA5B48", Length = "0x8")]
		[Token(Token = "0x6000030")]
		public void set_remainingLifetime(float value) { }

		[Address(RVA = "0x1AA4DF8", Offset = "0x1AA4DF8", Length = "0x38")]
		[Token(Token = "0x6000035")]
		public void set_rotation3D(Vector3 value) { }

		[Address(RVA = "0x1AA4E68", Offset = "0x1AA4E68", Length = "0x8")]
		[Token(Token = "0x6000032")]
		public void set_startColor(Color32 value) { }

		[Address(RVA = "0x1AA4DE4", Offset = "0x1AA4DE4", Length = "0x8")]
		[Token(Token = "0x6000031")]
		public void set_startLifetime(float value) { }

		[Address(RVA = "0x1AA4DEC", Offset = "0x1AA4DEC", Length = "0xC")]
		[Token(Token = "0x6000034")]
		public void set_startSize(float value) { }

		[Address(RVA = "0x1AA4DD0", Offset = "0x1AA4DD0", Length = "0xC")]
		[Token(Token = "0x600002F")]
		public void set_velocity(Vector3 value) { }

	}

	[Token(Token = "0x2000004")]
	internal struct ShapeModule
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000002")]
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		[Token(Token = "0x1700000C")]
		public MeshRenderer meshRenderer
		{
			[Address(RVA = "0x1AA58D4", Offset = "0x1AA58D4", Length = "0x6C")]
			[Token(Token = "0x6000025")]
			 get { } //Length: 108
			[Address(RVA = "0x1AA597C", Offset = "0x1AA597C", Length = "0x8C")]
			[NativeThrows]
			[Token(Token = "0x6000026")]
			 set { } //Length: 140
		}

		[Address(RVA = "0x1AA56B0", Offset = "0x1AA56B0", Length = "0x8")]
		[Token(Token = "0x6000024")]
		internal ShapeModule(ParticleSystem particleSystem) { }

		[Address(RVA = "0x1AA58D4", Offset = "0x1AA58D4", Length = "0x6C")]
		[Token(Token = "0x6000025")]
		public MeshRenderer get_meshRenderer() { }

		[Address(RVA = "0x1AA5940", Offset = "0x1AA5940", Length = "0x3C")]
		[Token(Token = "0x6000027")]
		private static IntPtr get_meshRenderer_Injected(ref ShapeModule _unity_self) { }

		[Address(RVA = "0x1AA597C", Offset = "0x1AA597C", Length = "0x8C")]
		[NativeThrows]
		[Token(Token = "0x6000026")]
		public void set_meshRenderer(MeshRenderer value) { }

		[Address(RVA = "0x1AA5A08", Offset = "0x1AA5A08", Length = "0x44")]
		[Token(Token = "0x6000028")]
		private static void set_meshRenderer_Injected(ref ShapeModule _unity_self, IntPtr value) { }

	}

	[Token(Token = "0x2000005")]
	internal struct SubEmittersModule
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000003")]
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		[Token(Token = "0x1700000D")]
		public int subEmittersCount
		{
			[Address(RVA = "0x1AA5A4C", Offset = "0x1AA5A4C", Length = "0x3C")]
			[Token(Token = "0x600002A")]
			 get { } //Length: 60
		}

		[Address(RVA = "0x1AA56BC", Offset = "0x1AA56BC", Length = "0x8")]
		[Token(Token = "0x6000029")]
		internal SubEmittersModule(ParticleSystem particleSystem) { }

		[Address(RVA = "0x1AA5A4C", Offset = "0x1AA5A4C", Length = "0x3C")]
		[Token(Token = "0x600002A")]
		public int get_subEmittersCount() { }

		[Address(RVA = "0x1AA5A88", Offset = "0x1AA5A88", Length = "0x7C")]
		[NativeThrows]
		[Token(Token = "0x600002B")]
		public ParticleSystem GetSubEmitterSystem(int index) { }

		[Address(RVA = "0x1AA5B04", Offset = "0x1AA5B04", Length = "0x44")]
		[Token(Token = "0x600002C")]
		private static IntPtr GetSubEmitterSystem_Injected(ref SubEmittersModule _unity_self, int index) { }

	}


	[Token(Token = "0x17000004")]
	public MainModule main
	{
		[Address(RVA = "0x1AA56A0", Offset = "0x1AA56A0", Length = "0x4")]
		[Token(Token = "0x600000F")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000002")]
	public uint randomSeed
	{
		[Address(RVA = "0x1AA4FB0", Offset = "0x1AA4FB0", Length = "0x80")]
		[NativeName("SyncJobs(false)->SetRandomSeed")]
		[Token(Token = "0x6000004")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000005")]
	public ShapeModule shape
	{
		[Address(RVA = "0x1AA56AC", Offset = "0x1AA56AC", Length = "0x4")]
		[Token(Token = "0x6000010")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000006")]
	public SubEmittersModule subEmitters
	{
		[Address(RVA = "0x1AA56B8", Offset = "0x1AA56B8", Length = "0x4")]
		[Token(Token = "0x6000011")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000001")]
	public float time
	{
		[Address(RVA = "0x1AA4EFC", Offset = "0x1AA4EFC", Length = "0x78")]
		[NativeName("SyncJobs(false)->GetSecPosition")]
		[Token(Token = "0x6000003")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000003")]
	public bool useAutoRandomSeed
	{
		[Address(RVA = "0x1AA5074", Offset = "0x1AA5074", Length = "0x78")]
		[NativeName("GetAutoRandomSeed")]
		[Token(Token = "0x6000005")]
		 get { } //Length: 120
		[Address(RVA = "0x1AA5128", Offset = "0x1AA5128", Length = "0x80")]
		[NativeName("SyncJobs(false)->SetAutoRandomSeed")]
		[Token(Token = "0x6000006")]
		 set { } //Length: 128
	}

	[Address(RVA = "0x1AA56C4", Offset = "0x1AA56C4", Length = "0x8")]
	[Token(Token = "0x6000012")]
	public ParticleSystem() { }

	[Address(RVA = "0x1AA4CB8", Offset = "0x1AA4CB8", Length = "0x10C")]
	[Obsolete("Emit with specific parameters is deprecated. Pass a ParticleSystem.EmitParams parameter instead, which allows you to override some/all of the emission properties", False)]
	[Token(Token = "0x6000001")]
	public void Emit(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color) { }

	[Address(RVA = "0x1AA4EF8", Offset = "0x1AA4EF8", Length = "0x4")]
	[Obsolete("Emit with a single particle structure is deprecated. Pass a ParticleSystem.EmitParams parameter instead, which allows you to override some/all of the emission properties", False)]
	[Token(Token = "0x6000002")]
	public void Emit(Particle particle) { }

	[Address(RVA = "0x1AA5578", Offset = "0x1AA5578", Length = "0x90")]
	[NativeName("SyncJobs()->EmitParticlesExternal")]
	[Token(Token = "0x600000D")]
	public void Emit(EmitParams emitParams, int count) { }

	[Address(RVA = "0x1AA54B0", Offset = "0x1AA54B0", Length = "0x4")]
	[RequiredByNativeCode]
	[Token(Token = "0x600000B")]
	public void Emit(int count) { }

	[Address(RVA = "0x1AA5608", Offset = "0x1AA5608", Length = "0x54")]
	[Token(Token = "0x600001B")]
	private static void Emit_Injected(IntPtr _unity_self, in EmitParams emitParams, int count) { }

	[Address(RVA = "0x1AA54B4", Offset = "0x1AA54B4", Length = "0x80")]
	[NativeName("SyncJobs()->Emit")]
	[Token(Token = "0x600000C")]
	private void Emit_Internal(int count) { }

	[Address(RVA = "0x1AA5534", Offset = "0x1AA5534", Length = "0x44")]
	[Token(Token = "0x600001A")]
	private static void Emit_Internal_Injected(IntPtr _unity_self, int count) { }

	[Address(RVA = "0x1AA4E78", Offset = "0x1AA4E78", Length = "0x80")]
	[NativeName("SyncJobs()->EmitParticleExternal")]
	[Token(Token = "0x600000E")]
	private void EmitOld_Internal(ref Particle particle) { }

	[Address(RVA = "0x1AA565C", Offset = "0x1AA565C", Length = "0x44")]
	[Token(Token = "0x600001C")]
	private static void EmitOld_Internal_Injected(IntPtr _unity_self, ref Particle particle) { }

	[Address(RVA = "0x1AA56A0", Offset = "0x1AA56A0", Length = "0x4")]
	[Token(Token = "0x600000F")]
	public MainModule get_main() { }

	[Address(RVA = "0x1AA56AC", Offset = "0x1AA56AC", Length = "0x4")]
	[Token(Token = "0x6000010")]
	public ShapeModule get_shape() { }

	[Address(RVA = "0x1AA56B8", Offset = "0x1AA56B8", Length = "0x4")]
	[Token(Token = "0x6000011")]
	public SubEmittersModule get_subEmitters() { }

	[Address(RVA = "0x1AA4EFC", Offset = "0x1AA4EFC", Length = "0x78")]
	[NativeName("SyncJobs(false)->GetSecPosition")]
	[Token(Token = "0x6000003")]
	public float get_time() { }

	[Address(RVA = "0x1AA4F74", Offset = "0x1AA4F74", Length = "0x3C")]
	[Token(Token = "0x6000013")]
	private static float get_time_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1AA5074", Offset = "0x1AA5074", Length = "0x78")]
	[NativeName("GetAutoRandomSeed")]
	[Token(Token = "0x6000005")]
	public bool get_useAutoRandomSeed() { }

	[Address(RVA = "0x1AA50EC", Offset = "0x1AA50EC", Length = "0x3C")]
	[Token(Token = "0x6000015")]
	private static bool get_useAutoRandomSeed_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1AA53C4", Offset = "0x1AA53C4", Length = "0x8")]
	[Token(Token = "0x6000009")]
	public void Play() { }

	[Address(RVA = "0x1AA5300", Offset = "0x1AA5300", Length = "0x80")]
	[FreeFunction(Name = "ParticleSystemScriptBindings::Play", HasExplicitThis = True)]
	[Token(Token = "0x6000008")]
	public void Play(bool withChildren) { }

	[Address(RVA = "0x1AA5380", Offset = "0x1AA5380", Length = "0x44")]
	[Token(Token = "0x6000018")]
	private static void Play_Injected(IntPtr _unity_self, bool withChildren) { }

	[Address(RVA = "0x1AA4FB0", Offset = "0x1AA4FB0", Length = "0x80")]
	[NativeName("SyncJobs(false)->SetRandomSeed")]
	[Token(Token = "0x6000004")]
	public void set_randomSeed(uint value) { }

	[Address(RVA = "0x1AA5030", Offset = "0x1AA5030", Length = "0x44")]
	[Token(Token = "0x6000014")]
	private static void set_randomSeed_Injected(IntPtr _unity_self, uint value) { }

	[Address(RVA = "0x1AA5128", Offset = "0x1AA5128", Length = "0x80")]
	[NativeName("SyncJobs(false)->SetAutoRandomSeed")]
	[Token(Token = "0x6000006")]
	public void set_useAutoRandomSeed(bool value) { }

	[Address(RVA = "0x1AA51A8", Offset = "0x1AA51A8", Length = "0x44")]
	[Token(Token = "0x6000016")]
	private static void set_useAutoRandomSeed_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1AA51EC", Offset = "0x1AA51EC", Length = "0xA8")]
	[FreeFunction(Name = "ParticleSystemScriptBindings::Simulate", HasExplicitThis = True)]
	[Token(Token = "0x6000007")]
	public void Simulate(float t, bool withChildren, bool restart, bool fixedTimeStep) { }

	[Address(RVA = "0x1AA5294", Offset = "0x1AA5294", Length = "0x6C")]
	[Token(Token = "0x6000017")]
	private static void Simulate_Injected(IntPtr _unity_self, float t, bool withChildren, bool restart, bool fixedTimeStep) { }

	[Address(RVA = "0x1AA53CC", Offset = "0x1AA53CC", Length = "0x90")]
	[FreeFunction(Name = "ParticleSystemScriptBindings::Stop", HasExplicitThis = True)]
	[Token(Token = "0x600000A")]
	public void Stop(bool withChildren, ParticleSystemStopBehavior stopBehavior) { }

	[Address(RVA = "0x1AA545C", Offset = "0x1AA545C", Length = "0x54")]
	[Token(Token = "0x6000019")]
	private static void Stop_Injected(IntPtr _unity_self, bool withChildren, ParticleSystemStopBehavior stopBehavior) { }

}

