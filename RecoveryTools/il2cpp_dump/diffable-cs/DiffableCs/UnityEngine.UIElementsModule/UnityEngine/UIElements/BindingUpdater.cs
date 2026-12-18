namespace UnityEngine.UIElements;

[Token(Token = "0x2000022")]
internal class BindingUpdater
{
	[Token(Token = "0x2000023")]
	private sealed class CastDataSourceVisitor : ConcreteTypeVisitor
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000049")]
		private DataBinding <Binding>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400004A")]
		private BindingContext <bindingContext>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x150")]
		[Token(Token = "0x400004B")]
		private BindingResult <result>k__BackingField; //Field offset: 0x150

		[Token(Token = "0x17000023")]
		public DataBinding Binding
		{
			[Address(RVA = "0x1B244FC", Offset = "0x1B244FC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60000A2")]
			 get { } //Length: 8
			[Address(RVA = "0x1B24504", Offset = "0x1B24504", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60000A3")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000024")]
		public BindingContext bindingContext
		{
			[Address(RVA = "0x1B2450C", Offset = "0x1B2450C", Length = "0x10")]
			[CompilerGenerated]
			[Token(Token = "0x60000A4")]
			 get { } //Length: 16
			[Address(RVA = "0x1B2451C", Offset = "0x1B2451C", Length = "0xC")]
			[CompilerGenerated]
			[Token(Token = "0x60000A5")]
			 set { } //Length: 12
		}

		[Token(Token = "0x17000025")]
		public BindingResult result
		{
			[Address(RVA = "0x1B24528", Offset = "0x1B24528", Length = "0xC")]
			[CompilerGenerated]
			[Token(Token = "0x60000A6")]
			 get { } //Length: 12
			[Address(RVA = "0x1B24534", Offset = "0x1B24534", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60000A7")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x1B244EC", Offset = "0x1B244EC", Length = "0x8")]
		[Token(Token = "0x60000AA")]
		public CastDataSourceVisitor() { }

		[Address(RVA = "0x1B244FC", Offset = "0x1B244FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000A2")]
		public DataBinding get_Binding() { }

		[Address(RVA = "0x1B2450C", Offset = "0x1B2450C", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x60000A4")]
		public BindingContext get_bindingContext() { }

		[Address(RVA = "0x1B24528", Offset = "0x1B24528", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60000A6")]
		public BindingResult get_result() { }

		[Address(RVA = "0x1B24420", Offset = "0x1B24420", Length = "0x18")]
		[Token(Token = "0x60000A8")]
		public void Reset() { }

		[Address(RVA = "0x1B24504", Offset = "0x1B24504", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000A3")]
		public void set_Binding(DataBinding value) { }

		[Address(RVA = "0x1B2451C", Offset = "0x1B2451C", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60000A5")]
		public void set_bindingContext(BindingContext value) { }

		[Address(RVA = "0x1B24534", Offset = "0x1B24534", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000A7")]
		public void set_result(BindingResult value) { }

		[Address(RVA = "0xF61DF8", Offset = "0xF61DF8", Length = "0x94")]
		[Token(Token = "0x60000A9")]
		protected virtual void VisitContainer(ref TContainer container) { }

	}

	[Token(Token = "0x2000024")]
	private sealed class UIPathVisitor : PathVisitor
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x400004C")]
		private DataBinding <binding>k__BackingField; //Field offset: 0xB8
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x400004D")]
		private BindingUpdateStage <direction>k__BackingField; //Field offset: 0xC0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x400004E")]
		private BindingContext <bindingContext>k__BackingField; //Field offset: 0xC8
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x200")]
		[Token(Token = "0x400004F")]
		private BindingResult <result>k__BackingField; //Field offset: 0x200

		[Token(Token = "0x17000026")]
		public DataBinding binding
		{
			[Address(RVA = "0x1B2453C", Offset = "0x1B2453C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60000AB")]
			 get { } //Length: 8
			[Address(RVA = "0x1B24544", Offset = "0x1B24544", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60000AC")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000028")]
		public BindingContext bindingContext
		{
			[Address(RVA = "0x1B2455C", Offset = "0x1B2455C", Length = "0x10")]
			[CompilerGenerated]
			[Token(Token = "0x60000AF")]
			 get { } //Length: 16
			[Address(RVA = "0x1B2456C", Offset = "0x1B2456C", Length = "0xC")]
			[CompilerGenerated]
			[Token(Token = "0x60000B0")]
			 set { } //Length: 12
		}

		[Token(Token = "0x17000027")]
		public BindingUpdateStage direction
		{
			[Address(RVA = "0x1B2454C", Offset = "0x1B2454C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60000AD")]
			 get { } //Length: 8
			[Address(RVA = "0x1B24554", Offset = "0x1B24554", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60000AE")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000029")]
		public BindingResult result
		{
			[Address(RVA = "0x1B24578", Offset = "0x1B24578", Length = "0x10")]
			[CompilerGenerated]
			[Token(Token = "0x60000B1")]
			 get { } //Length: 16
			[Address(RVA = "0x1B24588", Offset = "0x1B24588", Length = "0xC")]
			[CompilerGenerated]
			[Token(Token = "0x60000B2")]
			 set { } //Length: 12
		}

		[Address(RVA = "0x1B244F4", Offset = "0x1B244F4", Length = "0x8")]
		[Token(Token = "0x60000B5")]
		public UIPathVisitor() { }

		[Address(RVA = "0x1B2453C", Offset = "0x1B2453C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000AB")]
		public DataBinding get_binding() { }

		[Address(RVA = "0x1B2455C", Offset = "0x1B2455C", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x60000AF")]
		public BindingContext get_bindingContext() { }

		[Address(RVA = "0x1B2454C", Offset = "0x1B2454C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000AD")]
		public BindingUpdateStage get_direction() { }

		[Address(RVA = "0x1B24578", Offset = "0x1B24578", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x60000B1")]
		public BindingResult get_result() { }

		[Address(RVA = "0x1B24594", Offset = "0x1B24594", Length = "0x38")]
		[Token(Token = "0x60000B3")]
		public virtual void Reset() { }

		[Address(RVA = "0x1B24544", Offset = "0x1B24544", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000AC")]
		public void set_binding(DataBinding value) { }

		[Address(RVA = "0x1B2456C", Offset = "0x1B2456C", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60000B0")]
		public void set_bindingContext(BindingContext value) { }

		[Address(RVA = "0x1B24554", Offset = "0x1B24554", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000AE")]
		public void set_direction(BindingUpdateStage value) { }

		[Address(RVA = "0x1B24588", Offset = "0x1B24588", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60000B2")]
		public void set_result(BindingResult value) { }

		[Address(RVA = "0xF61E8C", Offset = "0xF61E8C", Length = "0x104")]
		[Token(Token = "0x60000B4")]
		protected virtual void VisitPath(Property<TContainer, TValue> property, ref TContainer container, ref TValue value) { }

	}

	[Token(Token = "0x4000047")]
	private static readonly CastDataSourceVisitor s_VisitDataSourceAsRootVisitor; //Field offset: 0x0
	[Token(Token = "0x4000048")]
	private static readonly UIPathVisitor s_VisitDataSourceAtPathVisitor; //Field offset: 0x8

	[Address(RVA = "0x1B24440", Offset = "0x1B24440", Length = "0xAC")]
	[Token(Token = "0x60000A1")]
	private static BindingUpdater() { }

	[Address(RVA = "0x1B24438", Offset = "0x1B24438", Length = "0x8")]
	[Token(Token = "0x60000A0")]
	public BindingUpdater() { }

	[Address(RVA = "0x1B2414C", Offset = "0x1B2414C", Length = "0x1EC")]
	[Token(Token = "0x600009E")]
	internal static string GetExtractValueErrorString(VisitReturnCode returnCode, object target, in PropertyPath path) { }

	[Address(RVA = "0x1B24338", Offset = "0x1B24338", Length = "0x8C")]
	[Token(Token = "0x600009F")]
	internal static string GetRootDataSourceError(object target) { }

	[Address(RVA = "0x1B23F74", Offset = "0x1B23F74", Length = "0x1D8")]
	[Token(Token = "0x600009D")]
	internal static string GetVisitationErrorString(VisitReturnCode returnCode, in BindingContext context) { }

	[Address(RVA = "0x1B22A20", Offset = "0x1B22A20", Length = "0x1B4")]
	[Token(Token = "0x6000091")]
	public bool ShouldProcessBindingAtStage(Binding bindingObject, BindingUpdateStage stage, bool versionChanged, bool dirty) { }

	[Address(RVA = "0x1B22CBC", Offset = "0x1B22CBC", Length = "0xC8")]
	[Token(Token = "0x6000093")]
	private bool ShouldProcessBindingAtStage(CustomBinding customBinding, BindingUpdateStage stage, bool versionChanged, bool dirty) { }

	[Address(RVA = "0x1B22BD4", Offset = "0x1B22BD4", Length = "0xE8")]
	[Token(Token = "0x6000092")]
	private static bool ShouldProcessBindingAtStage(DataBinding dataBinding, BindingUpdateStage stage, bool versionChanged, bool dirty) { }

	[Address(RVA = "0x1B23620", Offset = "0x1B23620", Length = "0x7E8")]
	[Token(Token = "0x600009A")]
	private static BindingResult TryUpdateUIWithNonContainer(in BindingContext context, DataBinding binding, object value) { }

	[Address(RVA = "0x1B23344", Offset = "0x1B23344", Length = "0x2D0")]
	[Token(Token = "0x6000098")]
	private BindingResult UpdateDataSource(in BindingContext context, DataBinding dataBinding) { }

	[Address(RVA = "0x1B23614", Offset = "0x1B23614", Length = "0xC")]
	[Token(Token = "0x6000099")]
	private BindingResult UpdateDataSource(in BindingContext context, CustomBinding customBinding) { }

	[Address(RVA = "0x1B231D8", Offset = "0x1B231D8", Length = "0x16C")]
	[Token(Token = "0x6000095")]
	public BindingResult UpdateSource(in BindingContext context, Binding bindingObject) { }

	[Address(RVA = "0x1B231B8", Offset = "0x1B231B8", Length = "0x20")]
	[Token(Token = "0x6000097")]
	private BindingResult UpdateUI(in BindingContext context, CustomBinding customBinding) { }

	[Address(RVA = "0x1B22D84", Offset = "0x1B22D84", Length = "0x170")]
	[Token(Token = "0x6000094")]
	public BindingResult UpdateUI(in BindingContext context, Binding bindingObject) { }

	[Address(RVA = "0x1B22EF4", Offset = "0x1B22EF4", Length = "0x2C4")]
	[Token(Token = "0x6000096")]
	private BindingResult UpdateUI(in BindingContext context, DataBinding dataBinding) { }

	[Address(RVA = "0xF03218", Offset = "0xF03218", Length = "0x18C")]
	[Token(Token = "0x600009C")]
	private static ValueTuple<Boolean, VisitReturnCode, VisitReturnCode, BindingResult> VisitAtPath(DataBinding dataBinding, BindingUpdateStage direction, ref TContainer container, in PropertyPath path, in BindingContext context) { }

	[Address(RVA = "0x1B23E08", Offset = "0x1B23E08", Length = "0x16C")]
	[Token(Token = "0x600009B")]
	private static ValueTuple<Boolean, VisitReturnCode, BindingResult> VisitRoot(DataBinding dataBinding, ref object container, in BindingContext context) { }

}

