namespace UnityEngine.Rendering.PostProcessing;

[Extension]
[Token(Token = "0x2000085")]
public static class RuntimeUtilities
{
	[CompilerGenerated]
	[Token(Token = "0x2000086")]
	private sealed class <>c
	{
		[Token(Token = "0x4000265")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000266")]
		public static Func<Assembly, IEnumerable`1<Type>> <>9__95_0; //Field offset: 0x8

		[Address(RVA = "0x17D2654", Offset = "0x17D2654", Length = "0x5C")]
		[Token(Token = "0x600023D")]
		private static <>c() { }

		[Address(RVA = "0x17D26B0", Offset = "0x17D26B0", Length = "0x8")]
		[Token(Token = "0x600023E")]
		public <>c() { }

		[Address(RVA = "0x17D26B8", Offset = "0x17D26B8", Length = "0xE4")]
		[Token(Token = "0x600023F")]
		internal IEnumerable<Type> <GetAllAssemblyTypes>b__95_0(Assembly t) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000087")]
	private sealed class <>c__96
	{
		[Token(Token = "0x4000267")]
		public static readonly <>c__96<T> <>9; //Field offset: 0x0
		[Token(Token = "0x4000268")]
		public static Func<Type, Boolean> <>9__96_0; //Field offset: 0x0

		[Address(RVA = "0xF6B844", Offset = "0xF6B844", Length = "0xD8")]
		[Token(Token = "0x6000240")]
		private static <>c__96`1() { }

		[Address(RVA = "0xF6B91C", Offset = "0xF6B91C", Length = "0x8")]
		[Token(Token = "0x6000241")]
		public <>c__96`1() { }

		[Address(RVA = "0xF6B924", Offset = "0xF6B924", Length = "0x64")]
		[Token(Token = "0x6000242")]
		internal bool <GetAllTypesDerivedFrom>b__96_0(Type t) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000088")]
	private sealed class <GetAllSceneObjects>d__88 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000269")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400026A")]
		private T <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400026B")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400026C")]
		private Queue<Transform> <queue>5__2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400026D")]
		private GameObject[] <>7__wrap2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400026E")]
		private int <>7__wrap3; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400026F")]
		private IEnumerator <>7__wrap4; //Field offset: 0x0

		[Token(Token = "0x1700004C")]
		private override T System.Collections.Generic.IEnumerator<T>.Current
		{
			[Address(RVA = "0xF76E80", Offset = "0xF76E80", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000247")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700004D")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF76EBC", Offset = "0xF76EBC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000249")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xF768D8", Offset = "0xF768D8", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000243")]
		public <GetAllSceneObjects>d__88`1(int <>1__state) { }

		[Address(RVA = "0xF76DC4", Offset = "0xF76DC4", Length = "0xBC")]
		[Token(Token = "0x6000246")]
		private void <>m__Finally1() { }

		[Address(RVA = "0xF76928", Offset = "0xF76928", Length = "0x49C")]
		[Token(Token = "0x6000245")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF76EC4", Offset = "0xF76EC4", Length = "0x84")]
		[DebuggerHidden]
		[Token(Token = "0x600024A")]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[Address(RVA = "0xF76E80", Offset = "0xF76E80", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000247")]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[Address(RVA = "0xF76F48", Offset = "0xF76F48", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x600024B")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF76EBC", Offset = "0xF76EBC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000249")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF76E88", Offset = "0xF76E88", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000248")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF7690C", Offset = "0xF7690C", Length = "0x1C")]
		[DebuggerHidden]
		[Token(Token = "0x6000244")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x4000255")]
	private static Texture2D m_WhiteTexture; //Field offset: 0x0
	[Token(Token = "0x4000256")]
	private static Texture3D m_WhiteTexture3D; //Field offset: 0x8
	[Token(Token = "0x4000257")]
	private static Texture2D m_BlackTexture; //Field offset: 0x10
	[Token(Token = "0x4000258")]
	private static Texture3D m_BlackTexture3D; //Field offset: 0x18
	[Token(Token = "0x4000259")]
	private static Texture2D m_TransparentTexture; //Field offset: 0x20
	[Token(Token = "0x400025A")]
	private static Texture3D m_TransparentTexture3D; //Field offset: 0x28
	[Token(Token = "0x400025B")]
	private static Dictionary<Int32, Texture2D> m_LutStrips; //Field offset: 0x30
	[Token(Token = "0x400025C")]
	private static PostProcessResources s_Resources; //Field offset: 0x38
	[Token(Token = "0x400025D")]
	private static Mesh s_FullscreenTriangle; //Field offset: 0x40
	[Token(Token = "0x400025E")]
	private static Material s_CopyStdMaterial; //Field offset: 0x48
	[Token(Token = "0x400025F")]
	private static Material s_CopyStdFromDoubleWideMaterial; //Field offset: 0x50
	[Token(Token = "0x4000260")]
	private static Material s_CopyMaterial; //Field offset: 0x58
	[Token(Token = "0x4000261")]
	private static Material s_CopyFromTexArrayMaterial; //Field offset: 0x60
	[Token(Token = "0x4000262")]
	private static PropertySheet s_CopySheet; //Field offset: 0x68
	[Token(Token = "0x4000263")]
	private static PropertySheet s_CopyFromTexArraySheet; //Field offset: 0x70
	[Token(Token = "0x4000264")]
	private static IEnumerable<Type> m_AssemblyTypes; //Field offset: 0x78

	[Token(Token = "0x17000037")]
	public static Texture2D blackTexture
	{
		[Address(RVA = "0x17D05B4", Offset = "0x17D05B4", Length = "0x16C")]
		[Token(Token = "0x6000201")]
		 get { } //Length: 364
	}

	[Token(Token = "0x17000038")]
	public static Texture3D blackTexture3D
	{
		[Address(RVA = "0x17D0720", Offset = "0x17D0720", Length = "0x198")]
		[Token(Token = "0x6000202")]
		 get { } //Length: 408
	}

	[Token(Token = "0x1700003F")]
	public static Material copyFromTexArrayMaterial
	{
		[Address(RVA = "0x17D0F90", Offset = "0x17D0F90", Length = "0x154")]
		[Token(Token = "0x600020A")]
		 get { } //Length: 340
	}

	[Token(Token = "0x17000041")]
	public static PropertySheet copyFromTexArraySheet
	{
		[Address(RVA = "0x17C8A18", Offset = "0x17C8A18", Length = "0xC0")]
		[Token(Token = "0x600020C")]
		 get { } //Length: 192
	}

	[Token(Token = "0x1700003E")]
	public static Material copyMaterial
	{
		[Address(RVA = "0x17D0E3C", Offset = "0x17D0E3C", Length = "0x154")]
		[Token(Token = "0x6000209")]
		 get { } //Length: 340
	}

	[Token(Token = "0x17000040")]
	public static PropertySheet copySheet
	{
		[Address(RVA = "0x17C8F1C", Offset = "0x17C8F1C", Length = "0xC0")]
		[Token(Token = "0x600020B")]
		 get { } //Length: 192
	}

	[Token(Token = "0x1700003D")]
	public static Material copyStdFromDoubleWideMaterial
	{
		[Address(RVA = "0x17C8CA0", Offset = "0x17C8CA0", Length = "0x154")]
		[Token(Token = "0x6000208")]
		 get { } //Length: 340
	}

	[Token(Token = "0x1700003C")]
	public static Material copyStdMaterial
	{
		[Address(RVA = "0x17C6284", Offset = "0x17C6284", Length = "0x154")]
		[Token(Token = "0x6000207")]
		 get { } //Length: 340
	}

	[Token(Token = "0x1700004A")]
	public static RenderTextureFormat defaultHDRRenderTextureFormat
	{
		[Address(RVA = "0x17C5E28", Offset = "0x17C5E28", Length = "0x8")]
		[Token(Token = "0x6000226")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003B")]
	public static Mesh fullscreenTriangle
	{
		[Address(RVA = "0x17D0BB4", Offset = "0x17D0BB4", Length = "0x288")]
		[Token(Token = "0x6000206")]
		 get { } //Length: 648
	}

	[Token(Token = "0x17000047")]
	public static bool isAndroidOpenGL
	{
		[Address(RVA = "0x17D1C40", Offset = "0x17D1C40", Length = "0x74")]
		[Token(Token = "0x6000223")]
		 get { } //Length: 116
	}

	[Token(Token = "0x1700004B")]
	public static bool isLinearColorSpace
	{
		[Address(RVA = "0x17BDFAC", Offset = "0x17BDFAC", Length = "0x1C")]
		[Token(Token = "0x600022A")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000048")]
	public static bool isOpenGLES
	{
		[Address(RVA = "0x17BE8B8", Offset = "0x17BE8B8", Length = "0x1C")]
		[Token(Token = "0x6000224")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000045")]
	public static bool isSinglePassStereoEnabled
	{
		[Address(RVA = "0x17D1C30", Offset = "0x17D1C30", Length = "0x8")]
		[Token(Token = "0x6000221")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000046")]
	public static bool isVREnabled
	{
		[Address(RVA = "0x17D1C38", Offset = "0x17D1C38", Length = "0x8")]
		[Token(Token = "0x6000222")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000049")]
	public static bool isWebNonWebGPU
	{
		[Address(RVA = "0x17BE8D4", Offset = "0x17BE8D4", Length = "0x74")]
		[Token(Token = "0x6000225")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000042")]
	public static bool scriptableRenderPipelineActive
	{
		[Address(RVA = "0x17C3CE0", Offset = "0x17C3CE0", Length = "0x8C")]
		[Token(Token = "0x600021E")]
		 get { } //Length: 140
	}

	[Token(Token = "0x17000043")]
	public static bool supportsDeferredShading
	{
		[Address(RVA = "0x17D1B08", Offset = "0x17D1B08", Length = "0x94")]
		[Token(Token = "0x600021F")]
		 get { } //Length: 148
	}

	[Token(Token = "0x17000044")]
	public static bool supportsDepthNormals
	{
		[Address(RVA = "0x17D1B9C", Offset = "0x17D1B9C", Length = "0x94")]
		[Token(Token = "0x6000220")]
		 get { } //Length: 148
	}

	[Token(Token = "0x17000039")]
	public static Texture2D transparentTexture
	{
		[Address(RVA = "0x17D08B8", Offset = "0x17D08B8", Length = "0x16C")]
		[Token(Token = "0x6000203")]
		 get { } //Length: 364
	}

	[Token(Token = "0x1700003A")]
	public static Texture3D transparentTexture3D
	{
		[Address(RVA = "0x17D0A24", Offset = "0x17D0A24", Length = "0x190")]
		[Token(Token = "0x6000204")]
		 get { } //Length: 400
	}

	[Token(Token = "0x17000035")]
	public static Texture2D whiteTexture
	{
		[Address(RVA = "0x17CA054", Offset = "0x17CA054", Length = "0x178")]
		[Token(Token = "0x60001FF")]
		 get { } //Length: 376
	}

	[Token(Token = "0x17000036")]
	public static Texture3D whiteTexture3D
	{
		[Address(RVA = "0x17D0420", Offset = "0x17D0420", Length = "0x194")]
		[Token(Token = "0x6000200")]
		 get { } //Length: 404
	}

	[Address(RVA = "0x17D25C8", Offset = "0x17D25C8", Length = "0x8C")]
	[Token(Token = "0x600023C")]
	private static RuntimeUtilities() { }

	[Address(RVA = "0x17D1738", Offset = "0x17D1738", Length = "0x228")]
	[Extension]
	[Token(Token = "0x600021A")]
	public static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier[] destinations, RenderTargetIdentifier depth, PropertySheet propertySheet, int pass, bool clear = false, Nullable<Rect> viewport = null) { }

	[Address(RVA = "0x17D144C", Offset = "0x17D144C", Length = "0x2EC")]
	[Extension]
	[Token(Token = "0x6000219")]
	public static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, RenderTargetIdentifier depth, PropertySheet propertySheet, int pass, bool clear = false, Nullable<Rect> viewport = null) { }

	[Address(RVA = "0x17BE1D4", Offset = "0x17BE1D4", Length = "0x100")]
	[Extension]
	[Token(Token = "0x6000214")]
	public static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, PropertySheet propertySheet, int pass, bool clear = false, Nullable<Rect> viewport = null, bool preserveDepth = false) { }

	[Address(RVA = "0x17D11A0", Offset = "0x17D11A0", Length = "0x2AC")]
	[Extension]
	[Token(Token = "0x6000213")]
	public static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, PropertySheet propertySheet, int pass, RenderBufferLoadAction loadAction, Nullable<Rect> viewport = null, bool preserveDepth = false) { }

	[Address(RVA = "0x17BF7E8", Offset = "0x17BF7E8", Length = "0x2A4")]
	[Extension]
	[Token(Token = "0x6000212")]
	public static void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, bool clear = false, Nullable<Rect> viewport = null, bool preserveDepth = false) { }

	[Address(RVA = "0x17C8DF4", Offset = "0x17C8DF4", Length = "0x128")]
	[Extension]
	[Token(Token = "0x6000215")]
	public static void BlitFullscreenTriangleFromDoubleWide(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, int pass, int eye) { }

	[Address(RVA = "0x17C8AD8", Offset = "0x17C8AD8", Length = "0x1C8")]
	[Extension]
	[Token(Token = "0x6000217")]
	public static void BlitFullscreenTriangleFromTexArray(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, PropertySheet propertySheet, int pass, bool clear = false, int depthSlice = -1) { }

	[Address(RVA = "0x17CA840", Offset = "0x17CA840", Length = "0x160")]
	[Extension]
	[Token(Token = "0x6000216")]
	public static void BlitFullscreenTriangleToDoubleWide(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, PropertySheet propertySheet, int pass, int eye) { }

	[Address(RVA = "0x17CA680", Offset = "0x17CA680", Length = "0x1C0")]
	[Extension]
	[Token(Token = "0x6000218")]
	public static void BlitFullscreenTriangleToTexArray(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, PropertySheet propertySheet, int pass, bool clear = false, int depthSlice = -1) { }

	[Address(RVA = "0x17C63D8", Offset = "0x17C63D8", Length = "0xBC")]
	[Extension]
	[Token(Token = "0x600021C")]
	public static void BuiltinBlit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material mat, int pass = 0) { }

	[Address(RVA = "0x17D1960", Offset = "0x17D1960", Length = "0xA4")]
	[Extension]
	[Token(Token = "0x600021B")]
	public static void BuiltinBlit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination) { }

	[Address(RVA = "0x17D1A04", Offset = "0x17D1A04", Length = "0x104")]
	[Token(Token = "0x600021D")]
	public static void CopyTexture(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination) { }

	[Address(RVA = "0xF4F82C", Offset = "0xF4F82C", Length = "0x4C")]
	[Token(Token = "0x6000232")]
	public static void CreateIfNull(ref T obj) { }

	[Address(RVA = "0x17BE950", Offset = "0x17BE950", Length = "0x88")]
	[Token(Token = "0x6000229")]
	public static void Destroy(object obj) { }

	[Address(RVA = "0x17D1D1C", Offset = "0x17D1D1C", Length = "0x1F4")]
	[Token(Token = "0x600022C")]
	public static void DestroyProfile(PostProcessProfile profile, bool destroyEffects) { }

	[Address(RVA = "0x17D1F10", Offset = "0x17D1F10", Length = "0xE4")]
	[Token(Token = "0x600022D")]
	public static void DestroyVolume(PostProcessVolume volume, bool destroyProfile, bool destroyGameObject = false) { }

	[Address(RVA = "0x17BE7CC", Offset = "0x17BE7CC", Length = "0x10")]
	[Token(Token = "0x6000233")]
	public static float Exp2(float x) { }

	[Address(RVA = "0x17D2344", Offset = "0x17D2344", Length = "0xF8")]
	[Token(Token = "0x6000236")]
	public static Matrix4x4 GenerateJitteredProjectionMatrixFromOriginal(PostProcessRenderContext context, Matrix4x4 origProj, Vector2 jitter) { }

	[Address(RVA = "0x17D05B4", Offset = "0x17D05B4", Length = "0x16C")]
	[Token(Token = "0x6000201")]
	public static Texture2D get_blackTexture() { }

	[Address(RVA = "0x17D0720", Offset = "0x17D0720", Length = "0x198")]
	[Token(Token = "0x6000202")]
	public static Texture3D get_blackTexture3D() { }

	[Address(RVA = "0x17D0F90", Offset = "0x17D0F90", Length = "0x154")]
	[Token(Token = "0x600020A")]
	public static Material get_copyFromTexArrayMaterial() { }

	[Address(RVA = "0x17C8A18", Offset = "0x17C8A18", Length = "0xC0")]
	[Token(Token = "0x600020C")]
	public static PropertySheet get_copyFromTexArraySheet() { }

	[Address(RVA = "0x17D0E3C", Offset = "0x17D0E3C", Length = "0x154")]
	[Token(Token = "0x6000209")]
	public static Material get_copyMaterial() { }

	[Address(RVA = "0x17C8F1C", Offset = "0x17C8F1C", Length = "0xC0")]
	[Token(Token = "0x600020B")]
	public static PropertySheet get_copySheet() { }

	[Address(RVA = "0x17C8CA0", Offset = "0x17C8CA0", Length = "0x154")]
	[Token(Token = "0x6000208")]
	public static Material get_copyStdFromDoubleWideMaterial() { }

	[Address(RVA = "0x17C6284", Offset = "0x17C6284", Length = "0x154")]
	[Token(Token = "0x6000207")]
	public static Material get_copyStdMaterial() { }

	[Address(RVA = "0x17C5E28", Offset = "0x17C5E28", Length = "0x8")]
	[Token(Token = "0x6000226")]
	public static RenderTextureFormat get_defaultHDRRenderTextureFormat() { }

	[Address(RVA = "0x17D0BB4", Offset = "0x17D0BB4", Length = "0x288")]
	[Token(Token = "0x6000206")]
	public static Mesh get_fullscreenTriangle() { }

	[Address(RVA = "0x17D1C40", Offset = "0x17D1C40", Length = "0x74")]
	[Token(Token = "0x6000223")]
	public static bool get_isAndroidOpenGL() { }

	[Address(RVA = "0x17BDFAC", Offset = "0x17BDFAC", Length = "0x1C")]
	[Token(Token = "0x600022A")]
	public static bool get_isLinearColorSpace() { }

	[Address(RVA = "0x17BE8B8", Offset = "0x17BE8B8", Length = "0x1C")]
	[Token(Token = "0x6000224")]
	public static bool get_isOpenGLES() { }

	[Address(RVA = "0x17D1C30", Offset = "0x17D1C30", Length = "0x8")]
	[Token(Token = "0x6000221")]
	public static bool get_isSinglePassStereoEnabled() { }

	[Address(RVA = "0x17D1C38", Offset = "0x17D1C38", Length = "0x8")]
	[Token(Token = "0x6000222")]
	public static bool get_isVREnabled() { }

	[Address(RVA = "0x17BE8D4", Offset = "0x17BE8D4", Length = "0x74")]
	[Token(Token = "0x6000225")]
	public static bool get_isWebNonWebGPU() { }

	[Address(RVA = "0x17C3CE0", Offset = "0x17C3CE0", Length = "0x8C")]
	[Token(Token = "0x600021E")]
	public static bool get_scriptableRenderPipelineActive() { }

	[Address(RVA = "0x17D1B08", Offset = "0x17D1B08", Length = "0x94")]
	[Token(Token = "0x600021F")]
	public static bool get_supportsDeferredShading() { }

	[Address(RVA = "0x17D1B9C", Offset = "0x17D1B9C", Length = "0x94")]
	[Token(Token = "0x6000220")]
	public static bool get_supportsDepthNormals() { }

	[Address(RVA = "0x17D08B8", Offset = "0x17D08B8", Length = "0x16C")]
	[Token(Token = "0x6000203")]
	public static Texture2D get_transparentTexture() { }

	[Address(RVA = "0x17D0A24", Offset = "0x17D0A24", Length = "0x190")]
	[Token(Token = "0x6000204")]
	public static Texture3D get_transparentTexture3D() { }

	[Address(RVA = "0x17CA054", Offset = "0x17CA054", Length = "0x178")]
	[Token(Token = "0x60001FF")]
	public static Texture2D get_whiteTexture() { }

	[Address(RVA = "0x17D0420", Offset = "0x17D0420", Length = "0x194")]
	[Token(Token = "0x6000200")]
	public static Texture3D get_whiteTexture3D() { }

	[Address(RVA = "0x17D243C", Offset = "0x17D243C", Length = "0x18C")]
	[Token(Token = "0x6000237")]
	public static IEnumerable<Type> GetAllAssemblyTypes() { }

	[Address(RVA = "0xF4F878", Offset = "0xF4F878", Length = "0x54")]
	[IteratorStateMachine(typeof(<GetAllSceneObjects>d__88`1))]
	[Token(Token = "0x6000231")]
	public static IEnumerable<T> GetAllSceneObjects() { }

	[Address(RVA = "0xF4F8CC", Offset = "0xF4F8CC", Length = "0x18C")]
	[Token(Token = "0x6000238")]
	public static IEnumerable<Type> GetAllTypesDerivedFrom() { }

	[Address(RVA = "0xF4FA58", Offset = "0xF4FA58", Length = "0xD4")]
	[Extension]
	[Token(Token = "0x6000239")]
	public static T GetAttribute(Type type) { }

	[Address(RVA = "0xF4FB2C", Offset = "0xF4FB2C", Length = "0x244")]
	[Token(Token = "0x600023B")]
	public static string GetFieldPath(Expression<Func`2<TType, TValue>> expr) { }

	[Address(RVA = "0x17D224C", Offset = "0x17D224C", Length = "0xF8")]
	[Token(Token = "0x6000235")]
	public static Matrix4x4 GetJitteredOrthographicProjectionMatrix(Camera camera, Vector2 offset) { }

	[Address(RVA = "0x17D2104", Offset = "0x17D2104", Length = "0x148")]
	[Token(Token = "0x6000234")]
	public static Matrix4x4 GetJitteredPerspectiveProjectionMatrix(Camera camera, Vector2 offset) { }

	[Address(RVA = "0x17C04A0", Offset = "0x17C04A0", Length = "0x300")]
	[Token(Token = "0x6000205")]
	public static Texture2D GetLutStrip(int size) { }

	[Address(RVA = "0xF4FD70", Offset = "0xF4FD70", Length = "0x19C")]
	[Token(Token = "0x600023A")]
	public static Attribute[] GetMemberAttributes(Expression<Func`2<TType, TValue>> expr) { }

	[Address(RVA = "0x17CA1CC", Offset = "0x17CA1CC", Length = "0x64")]
	[Token(Token = "0x6000228")]
	internal static bool hasAlpha(RenderTextureFormat format) { }

	[Address(RVA = "0x17C3FFC", Offset = "0x17C3FFC", Length = "0xBC")]
	[Token(Token = "0x6000230")]
	public static bool IsDynamicResolutionEnabled(Camera camera) { }

	[Address(RVA = "0x17C5E30", Offset = "0x17C5E30", Length = "0x1C")]
	[Token(Token = "0x6000227")]
	public static bool isFloatingPointFormat(RenderTextureFormat format) { }

	[Address(RVA = "0x17D1FF4", Offset = "0x17D1FF4", Length = "0x84")]
	[Token(Token = "0x600022E")]
	public static bool IsPostProcessingActive(PostProcessLayer layer) { }

	[Address(RVA = "0x17D1CB4", Offset = "0x17D1CB4", Length = "0x68")]
	[Token(Token = "0x600022B")]
	public static bool IsResolvedDepthAvailable(Camera camera) { }

	[Address(RVA = "0x17D2078", Offset = "0x17D2078", Length = "0x8C")]
	[Token(Token = "0x600022F")]
	public static bool IsTemporalAntialiasingActive(PostProcessLayer layer) { }

	[Address(RVA = "0x17C7DC0", Offset = "0x17C7DC0", Length = "0x8C")]
	[Token(Token = "0x600020D")]
	internal static bool isValidResources() { }

	[Address(RVA = "0x17D10E4", Offset = "0x17D10E4", Length = "0x38")]
	[Extension]
	[Token(Token = "0x600020F")]
	public static void SetRenderTargetWithLoadStoreAction(CommandBuffer cmd, RenderTargetIdentifier rt, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction) { }

	[Address(RVA = "0x17D1154", Offset = "0x17D1154", Length = "0x4C")]
	[Extension]
	[Token(Token = "0x6000211")]
	public static void SetRenderTargetWithLoadStoreAction(CommandBuffer cmd, RenderTargetIdentifier color, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depth, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	[Address(RVA = "0x17D111C", Offset = "0x17D111C", Length = "0x38")]
	[Extension]
	[Token(Token = "0x6000210")]
	public static void SetRenderTargetWithLoadStoreAction(CommandBuffer cmd, RenderTargetIdentifier rt, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	[Address(RVA = "0x17C7E4C", Offset = "0x17C7E4C", Length = "0xAC")]
	[Token(Token = "0x600020E")]
	internal static void UpdateResources(PostProcessResources resources) { }

}

