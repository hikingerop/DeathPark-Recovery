namespace System.ComponentModel;

[ComVisible(True)]
[Token(Token = "0x200015C")]
public class TypeConverter
{
	[Token(Token = "0x200015D")]
	internal abstract class SimplePropertyDescriptor : PropertyDescriptor
	{
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400056B")]
		private Type componentType; //Field offset: 0x88
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x400056C")]
		private Type propertyType; //Field offset: 0x90

		[Token(Token = "0x170001B0")]
		public virtual Type ComponentType
		{
			[Address(RVA = "0x1736CE4", Offset = "0x1736CE4", Length = "0x8")]
			[Token(Token = "0x600088E")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170001B1")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1736CEC", Offset = "0x1736CEC", Length = "0x84")]
			[Token(Token = "0x600088F")]
			 get { } //Length: 132
		}

		[Token(Token = "0x170001B2")]
		public virtual Type PropertyType
		{
			[Address(RVA = "0x1736D70", Offset = "0x1736D70", Length = "0x8")]
			[Token(Token = "0x6000890")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1736C30", Offset = "0x1736C30", Length = "0x80")]
		[Token(Token = "0x600088C")]
		protected SimplePropertyDescriptor(Type componentType, string name, Type propertyType) { }

		[Address(RVA = "0x1736CB0", Offset = "0x1736CB0", Length = "0x34")]
		[Token(Token = "0x600088D")]
		protected SimplePropertyDescriptor(Type componentType, string name, Type propertyType, Attribute[] attributes) { }

		[Address(RVA = "0x1736D78", Offset = "0x1736D78", Length = "0x138")]
		[Token(Token = "0x6000891")]
		public virtual bool CanResetValue(object component) { }

		[Address(RVA = "0x1736CE4", Offset = "0x1736CE4", Length = "0x8")]
		[Token(Token = "0x600088E")]
		public virtual Type get_ComponentType() { }

		[Address(RVA = "0x1736CEC", Offset = "0x1736CEC", Length = "0x84")]
		[Token(Token = "0x600088F")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1736D70", Offset = "0x1736D70", Length = "0x8")]
		[Token(Token = "0x6000890")]
		public virtual Type get_PropertyType() { }

		[Address(RVA = "0x1736EB0", Offset = "0x1736EB0", Length = "0x120")]
		[Token(Token = "0x6000892")]
		public virtual void ResetValue(object component) { }

		[Address(RVA = "0x1736FD0", Offset = "0x1736FD0", Length = "0x8")]
		[Token(Token = "0x6000893")]
		public virtual bool ShouldSerializeValue(object component) { }

	}

	[DefaultMember("Item")]
	[Token(Token = "0x200015E")]
	internal class StandardValuesCollection : ICollection, IEnumerable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400056D")]
		private ICollection values; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400056E")]
		private Array valueArray; //Field offset: 0x18

		[Token(Token = "0x170001B3")]
		public int Count
		{
			[Address(RVA = "0x173707C", Offset = "0x173707C", Length = "0xBC")]
			[Token(Token = "0x6000895")]
			 get { } //Length: 188
		}

		[Token(Token = "0x170001B4")]
		public object Item
		{
			[Address(RVA = "0x1737138", Offset = "0x1737138", Length = "0x1F0")]
			[Token(Token = "0x6000896")]
			 get { } //Length: 496
		}

		[Token(Token = "0x170001B5")]
		private override int System.Collections.ICollection.Count
		{
			[Address(RVA = "0x1737480", Offset = "0x1737480", Length = "0x4")]
			[Token(Token = "0x6000899")]
			private get { } //Length: 4
		}

		[Token(Token = "0x170001B6")]
		private override bool System.Collections.ICollection.IsSynchronized
		{
			[Address(RVA = "0x1737484", Offset = "0x1737484", Length = "0x8")]
			[Token(Token = "0x600089A")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001B7")]
		private override object System.Collections.ICollection.SyncRoot
		{
			[Address(RVA = "0x173748C", Offset = "0x173748C", Length = "0x8")]
			[Token(Token = "0x600089B")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1736FD8", Offset = "0x1736FD8", Length = "0xA4")]
		[Token(Token = "0x6000894")]
		public StandardValuesCollection(ICollection values) { }

		[Address(RVA = "0x1737328", Offset = "0x1737328", Length = "0xB8")]
		[Token(Token = "0x6000897")]
		public void CopyTo(Array array, int index) { }

		[Address(RVA = "0x173707C", Offset = "0x173707C", Length = "0xBC")]
		[Token(Token = "0x6000895")]
		public int get_Count() { }

		[Address(RVA = "0x1737138", Offset = "0x1737138", Length = "0x1F0")]
		[Token(Token = "0x6000896")]
		public object get_Item(int index) { }

		[Address(RVA = "0x17373E0", Offset = "0x17373E0", Length = "0xA0")]
		[Token(Token = "0x6000898")]
		public IEnumerator GetEnumerator() { }

		[Address(RVA = "0x1737494", Offset = "0x1737494", Length = "0x4")]
		[Token(Token = "0x600089C")]
		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		[Address(RVA = "0x1737480", Offset = "0x1737480", Length = "0x4")]
		[Token(Token = "0x6000899")]
		private override int System.Collections.ICollection.get_Count() { }

		[Address(RVA = "0x1737484", Offset = "0x1737484", Length = "0x8")]
		[Token(Token = "0x600089A")]
		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		[Address(RVA = "0x173748C", Offset = "0x173748C", Length = "0x8")]
		[Token(Token = "0x600089B")]
		private override object System.Collections.ICollection.get_SyncRoot() { }

		[Address(RVA = "0x1737498", Offset = "0x1737498", Length = "0x4")]
		[Token(Token = "0x600089D")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[Token(Token = "0x4000569")]
	private const string s_UseCompatibleTypeConverterBehavior = "UseCompatibleTypeConverterBehavior"; //Field offset: 0x0
	[Token(Token = "0x400056A")]
	private static bool useCompatibleTypeConversion; //Field offset: 0x0

	[Token(Token = "0x170001AF")]
	private static bool UseCompatibleTypeConversion
	{
		[Address(RVA = "0x17359EC", Offset = "0x17359EC", Length = "0x50")]
		[Token(Token = "0x6000864")]
		private get { } //Length: 80
	}

	[Address(RVA = "0x1736C28", Offset = "0x1736C28", Length = "0x8")]
	[Token(Token = "0x600088B")]
	public TypeConverter() { }

	[Address(RVA = "0x1735A3C", Offset = "0x1735A3C", Length = "0x14")]
	[Token(Token = "0x6000865")]
	public bool CanConvertFrom(Type sourceType) { }

	[Address(RVA = "0x1735A50", Offset = "0x1735A50", Length = "0x74")]
	[Token(Token = "0x6000866")]
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x1735AC4", Offset = "0x1735AC4", Length = "0x14")]
	[Token(Token = "0x6000867")]
	public bool CanConvertTo(Type destinationType) { }

	[Address(RVA = "0x1735AD8", Offset = "0x1735AD8", Length = "0x4C")]
	[Token(Token = "0x6000868")]
	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x1735B24", Offset = "0x1735B24", Length = "0x7C")]
	[Token(Token = "0x6000869")]
	public object ConvertFrom(object value) { }

	[Address(RVA = "0x1735BA0", Offset = "0x1735BA0", Length = "0x68")]
	[Token(Token = "0x600086A")]
	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x17360AC", Offset = "0x17360AC", Length = "0x7C")]
	[Token(Token = "0x600086B")]
	public object ConvertFromInvariantString(string text) { }

	[Address(RVA = "0x1736134", Offset = "0x1736134", Length = "0x80")]
	[Token(Token = "0x600086C")]
	public object ConvertFromInvariantString(ITypeDescriptorContext context, string text) { }

	[Address(RVA = "0x1736128", Offset = "0x1736128", Length = "0xC")]
	[Token(Token = "0x600086F")]
	public object ConvertFromString(ITypeDescriptorContext context, CultureInfo culture, string text) { }

	[Address(RVA = "0x17361B4", Offset = "0x17361B4", Length = "0x18")]
	[Token(Token = "0x600086D")]
	public object ConvertFromString(string text) { }

	[Address(RVA = "0x17361CC", Offset = "0x17361CC", Length = "0x80")]
	[Token(Token = "0x600086E")]
	public object ConvertFromString(ITypeDescriptorContext context, string text) { }

	[Address(RVA = "0x173624C", Offset = "0x173624C", Length = "0x1C")]
	[Token(Token = "0x6000870")]
	public object ConvertTo(object value, Type destinationType) { }

	[Address(RVA = "0x1736268", Offset = "0x1736268", Length = "0x200")]
	[Token(Token = "0x6000871")]
	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	[Address(RVA = "0x17365D0", Offset = "0x17365D0", Length = "0x74")]
	[Token(Token = "0x6000872")]
	public string ConvertToInvariantString(object value) { }

	[Address(RVA = "0x17366DC", Offset = "0x17366DC", Length = "0x78")]
	[Token(Token = "0x6000873")]
	public string ConvertToInvariantString(ITypeDescriptorContext context, object value) { }

	[Address(RVA = "0x1736644", Offset = "0x1736644", Length = "0x98")]
	[Token(Token = "0x6000876")]
	public string ConvertToString(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x1736754", Offset = "0x1736754", Length = "0xCC")]
	[Token(Token = "0x6000874")]
	public string ConvertToString(object value) { }

	[Address(RVA = "0x1736820", Offset = "0x1736820", Length = "0xD8")]
	[Token(Token = "0x6000875")]
	public string ConvertToString(ITypeDescriptorContext context, object value) { }

	[Address(RVA = "0x173690C", Offset = "0x173690C", Length = "0x8")]
	[Token(Token = "0x6000878")]
	public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues) { }

	[Address(RVA = "0x17368F8", Offset = "0x17368F8", Length = "0x14")]
	[Token(Token = "0x6000877")]
	public object CreateInstance(IDictionary propertyValues) { }

	[Address(RVA = "0x17359EC", Offset = "0x17359EC", Length = "0x50")]
	[Token(Token = "0x6000864")]
	private static bool get_UseCompatibleTypeConversion() { }

	[Address(RVA = "0x1735F88", Offset = "0x1735F88", Length = "0x124")]
	[Token(Token = "0x6000879")]
	protected Exception GetConvertFromException(object value) { }

	[Address(RVA = "0x1736468", Offset = "0x1736468", Length = "0x168")]
	[Token(Token = "0x600087A")]
	protected Exception GetConvertToException(object value, Type destinationType) { }

	[Address(RVA = "0x1736914", Offset = "0x1736914", Length = "0x10")]
	[Token(Token = "0x600087B")]
	public bool GetCreateInstanceSupported() { }

	[Address(RVA = "0x1736924", Offset = "0x1736924", Length = "0x8")]
	[Token(Token = "0x600087C")]
	public override bool GetCreateInstanceSupported(ITypeDescriptorContext context) { }

	[Address(RVA = "0x173692C", Offset = "0x173692C", Length = "0xC")]
	[Token(Token = "0x600087D")]
	public PropertyDescriptorCollection GetProperties(object value) { }

	[Address(RVA = "0x1736938", Offset = "0x1736938", Length = "0xF0")]
	[Token(Token = "0x600087E")]
	public PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value) { }

	[Address(RVA = "0x1736A28", Offset = "0x1736A28", Length = "0x8")]
	[Token(Token = "0x600087F")]
	public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) { }

	[Address(RVA = "0x1736A30", Offset = "0x1736A30", Length = "0x10")]
	[Token(Token = "0x6000880")]
	public bool GetPropertiesSupported() { }

	[Address(RVA = "0x1736A40", Offset = "0x1736A40", Length = "0x8")]
	[Token(Token = "0x6000881")]
	public override bool GetPropertiesSupported(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1736A58", Offset = "0x1736A58", Length = "0x8")]
	[Token(Token = "0x6000883")]
	public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1736A48", Offset = "0x1736A48", Length = "0x10")]
	[Token(Token = "0x6000882")]
	public ICollection GetStandardValues() { }

	[Address(RVA = "0x1736A60", Offset = "0x1736A60", Length = "0x14")]
	[Token(Token = "0x6000884")]
	public bool GetStandardValuesExclusive() { }

	[Address(RVA = "0x1736A74", Offset = "0x1736A74", Length = "0x8")]
	[Token(Token = "0x6000885")]
	public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1736A7C", Offset = "0x1736A7C", Length = "0x14")]
	[Token(Token = "0x6000886")]
	public bool GetStandardValuesSupported() { }

	[Address(RVA = "0x1736A90", Offset = "0x1736A90", Length = "0x8")]
	[Token(Token = "0x6000887")]
	public override bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1736A98", Offset = "0x1736A98", Length = "0x18")]
	[Token(Token = "0x6000888")]
	public bool IsValid(object value) { }

	[Address(RVA = "0x1736AB0", Offset = "0x1736AB0", Length = "0x140")]
	[Token(Token = "0x6000889")]
	public override bool IsValid(ITypeDescriptorContext context, object value) { }

	[Address(RVA = "0x1736BF0", Offset = "0x1736BF0", Length = "0x38")]
	[Token(Token = "0x600088A")]
	protected PropertyDescriptorCollection SortProperties(PropertyDescriptorCollection props, String[] names) { }

}

