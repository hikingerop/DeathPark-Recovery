namespace UnityEngine.UIElements.Internal;

[Token(Token = "0x20005F7")]
internal class AutoCompletePathVisitor : ITypeVisitor, IPropertyVisitor, IPropertyBagVisitor, IListPropertyVisitor
{
	[Token(Token = "0x20005F9")]
	private struct InspectedTypeScope : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40015F7")]
		private VisitContext m_VisitContext; //Field offset: 0x0

		[Address(RVA = "0xFFECF8", Offset = "0xFFECF8", Length = "0xB4")]
		[Token(Token = "0x60029A3")]
		public InspectedTypeScope`1(VisitContext context) { }

		[Address(RVA = "0xFFEDAC", Offset = "0xFFEDAC", Length = "0xA8")]
		[Token(Token = "0x60029A4")]
		public override void Dispose() { }

	}

	[Token(Token = "0x20005F8")]
	private class VisitContext
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40015F3")]
		private List<PropertyPathInfo> <propertyPathInfos>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40015F4")]
		private readonly HashSet<Type> <types>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40015F5")]
		private PropertyPath <current>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x40015F6")]
		private int <currentDepth>k__BackingField; //Field offset: 0xB0

		[Token(Token = "0x17000AC2")]
		public PropertyPath current
		{
			[Address(RVA = "0x1C0E3B4", Offset = "0x1C0E3B4", Length = "0x10")]
			[CompilerGenerated]
			[Token(Token = "0x600299E")]
			 get { } //Length: 16
			[Address(RVA = "0x1C0E3C4", Offset = "0x1C0E3C4", Length = "0xC")]
			[CompilerGenerated]
			[Token(Token = "0x600299F")]
			 set { } //Length: 12
		}

		[Token(Token = "0x17000AC3")]
		public int currentDepth
		{
			[Address(RVA = "0x1C0E3D0", Offset = "0x1C0E3D0", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60029A0")]
			 get { } //Length: 8
			[Address(RVA = "0x1C0E3D8", Offset = "0x1C0E3D8", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60029A1")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000AC0")]
		public List<PropertyPathInfo> propertyPathInfos
		{
			[Address(RVA = "0x1C0E39C", Offset = "0x1C0E39C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600299B")]
			 get { } //Length: 8
			[Address(RVA = "0x1C0E3A4", Offset = "0x1C0E3A4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600299C")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000AC1")]
		public HashSet<Type> types
		{
			[Address(RVA = "0x1C0E3AC", Offset = "0x1C0E3AC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600299D")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1C0E320", Offset = "0x1C0E320", Length = "0x7C")]
		[Token(Token = "0x60029A2")]
		public VisitContext() { }

		[Address(RVA = "0x1C0E3B4", Offset = "0x1C0E3B4", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x600299E")]
		public PropertyPath get_current() { }

		[Address(RVA = "0x1C0E3D0", Offset = "0x1C0E3D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029A0")]
		public int get_currentDepth() { }

		[Address(RVA = "0x1C0E39C", Offset = "0x1C0E39C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600299B")]
		public List<PropertyPathInfo> get_propertyPathInfos() { }

		[Address(RVA = "0x1C0E3AC", Offset = "0x1C0E3AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600299D")]
		public HashSet<Type> get_types() { }

		[Address(RVA = "0x1C0E3C4", Offset = "0x1C0E3C4", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x600299F")]
		public void set_current(PropertyPath value) { }

		[Address(RVA = "0x1C0E3D8", Offset = "0x1C0E3D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029A1")]
		public void set_currentDepth(int value) { }

		[Address(RVA = "0x1C0E3A4", Offset = "0x1C0E3A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600299C")]
		public void set_propertyPathInfos(List<PropertyPathInfo> value) { }

	}

	[Token(Token = "0x20005FA")]
	private struct VisitedPropertyScope : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40015F8")]
		private VisitContext m_VisitContext; //Field offset: 0x0

		[Address(RVA = "0x1C0E3E0", Offset = "0x1C0E3E0", Length = "0x1C0")]
		[Token(Token = "0x60029A5")]
		public VisitedPropertyScope(VisitContext context, IProperty property) { }

		[Address(RVA = "0x1C0E148", Offset = "0x1C0E148", Length = "0x17C")]
		[Token(Token = "0x60029A6")]
		public VisitedPropertyScope(VisitContext context, int index, Type type) { }

		[Address(RVA = "0x1C0E5A0", Offset = "0x1C0E5A0", Length = "0x8C")]
		[Token(Token = "0x60029A7")]
		public override void Dispose() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40015F1")]
	private VisitContext m_VisitContext; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40015F2")]
	private int <maxDepth>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000ABF")]
	public int maxDepth
	{
		[Address(RVA = "0x1C0DC30", Offset = "0x1C0DC30", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002992")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1C0E2C4", Offset = "0x1C0E2C4", Length = "0x5C")]
	[Token(Token = "0x600299A")]
	public AutoCompletePathVisitor() { }

	[Address(RVA = "0x1C0DC30", Offset = "0x1C0DC30", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002992")]
	public int get_maxDepth() { }

	[Address(RVA = "0x1C0DC38", Offset = "0x1C0DC38", Length = "0x80")]
	[Token(Token = "0x6002993")]
	private bool HasReachedEnd(Type containerType) { }

	[Address(RVA = "0x1C0DCB8", Offset = "0x1C0DCB8", Length = "0x84")]
	[Token(Token = "0x6002994")]
	public void Reset() { }

	[Address(RVA = "0xF01DFC", Offset = "0xF01DFC", Length = "0x44")]
	[Token(Token = "0x6002998")]
	private override void Unity.Properties.IListPropertyVisitor.Visit(Property<TContainer, TList> property, ref TContainer container, ref TList list) { }

	[Address(RVA = "0xF01E40", Offset = "0xF01E40", Length = "0x89C")]
	[Token(Token = "0x6002996")]
	private override void Unity.Properties.IPropertyBagVisitor.Visit(IPropertyBag<TContainer> properties, ref TContainer container) { }

	[Address(RVA = "0xF026DC", Offset = "0xF026DC", Length = "0x364")]
	[Token(Token = "0x6002997")]
	private override void Unity.Properties.IPropertyVisitor.Visit(Property<TContainer, TValue> property, ref TContainer container) { }

	[Address(RVA = "0xF02A40", Offset = "0xF02A40", Length = "0x578")]
	[Token(Token = "0x6002995")]
	private override void Unity.Properties.ITypeVisitor.Visit() { }

	[Address(RVA = "0x1C0DD3C", Offset = "0x1C0DD3C", Length = "0x40C")]
	[Token(Token = "0x6002999")]
	private void VisitPropertyType(Type type) { }

}

