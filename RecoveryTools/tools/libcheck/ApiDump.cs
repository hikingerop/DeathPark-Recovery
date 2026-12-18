// ApiDump: dumps a canonical JSON model of a .NET assembly (types, fields, methods, properties, events,
// attributes, constants, IL string literals and call targets) using Mono.Cecil (Unity.Cecil.dll).
// Usage: ApiDump <in.dll> <out.json> [--ns prefix,prefix] [--type fullname,fullname] [--dirs dir;dir]
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Mono.Cecil;
using Mono.Cecil.Cil;

static class ApiDump
{
    static string TN(TypeReference t)
    {
        if (t == null) return "null";
        switch (t)
        {
            case RequiredModifierType r: return TN(r.ElementType) + " modreq(" + TN(r.ModifierType) + ")";
            case OptionalModifierType o: return TN(o.ElementType) + " modopt(" + TN(o.ModifierType) + ")";
            case ByReferenceType b: return TN(b.ElementType) + "&";
            case PointerType p: return TN(p.ElementType) + "*";
            case PinnedType pi: return TN(pi.ElementType) + " pinned";
            case ArrayType a: return TN(a.ElementType) + (a.Rank == 1 ? "[]" : "[" + new string(',', a.Rank - 1) + "]");
            case GenericInstanceType g: return TN(g.ElementType) + "<" + string.Join(",", g.GenericArguments.Select(TN)) + ">";
            case GenericParameter gp: return (gp.Type == GenericParameterType.Method ? "!!" : "!") + gp.Name;
        }
        if (t.IsNested) return TN(t.DeclaringType) + "/" + t.Name;
        return string.IsNullOrEmpty(t.Namespace) ? t.Name : t.Namespace + "." + t.Name;
    }
    static string StripMods(string s) => System.Text.RegularExpressions.Regex.Replace(s, @" mod(req|opt)\([^()]*\)", "");

    static object ArgVal(CustomAttributeArgument a)
    {
        var v = a.Value;
        if (v is CustomAttributeArgument inner) return ArgVal(inner);
        if (v is CustomAttributeArgument[] arr) return arr.Select(ArgVal).ToArray();
        if (v is TypeReference tr) return "typeof(" + TN(tr) + ")";
        if (v == null) return null;
        if (v is string s) return s;
        if (v is bool bo) return bo;
        if (v is float f) return f.ToString("R", System.Globalization.CultureInfo.InvariantCulture);
        if (v is double d) return d.ToString("R", System.Globalization.CultureInfo.InvariantCulture);
        return Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture);
    }
    static List<object> Attrs(ICustomAttributeProvider p)
    {
        var list = new List<object>();
        if (!p.HasCustomAttributes) return list;
        foreach (var ca in p.CustomAttributes)
        {
            string name = TN(ca.AttributeType);
            var d = new Dictionary<string, object> { ["type"] = name };
            try
            {
                if (ca.HasConstructorArguments) d["args"] = ca.ConstructorArguments.Select(ArgVal).ToArray();
                var named = new Dictionary<string, object>();
                if (ca.HasFields) foreach (var na in ca.Fields) named[na.Name] = ArgVal(na.Argument);
                if (ca.HasProperties) foreach (var na in ca.Properties) named[na.Name] = ArgVal(na.Argument);
                if (named.Count > 0) d["named"] = named;
            }
            catch (Exception e) { d["error"] = e.GetType().Name; }
            list.Add(d);
        }
        return list;
    }
    static object Const(object c)
    {
        if (c == null) return null;
        if (c is string s) return "\"" + s + "\"";
        if (c is float f) return f.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + "f";
        if (c is double d) return d.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + "d";
        if (c is bool b) return b ? "true" : "false";
        if (c is char ch) return "'\\u" + ((int)ch).ToString("x4") + "'";
        return Convert.ToString(c, System.Globalization.CultureInfo.InvariantCulture);
    }
    static string Sig(MethodReference m)
    {
        var sb = new StringBuilder();
        sb.Append(m.Name);
        if (m.HasGenericParameters) sb.Append("`" + m.GenericParameters.Count);
        sb.Append("(");
        sb.Append(string.Join(",", m.Parameters.Select(p => StripMods(TN(p.ParameterType)))));
        sb.Append("):");
        sb.Append(StripMods(TN(m.ReturnType)));
        return sb.ToString();
    }
    static string MRef(MethodReference m)
    {
        string decl = TN(m.DeclaringType);
        string gen = "";
        if (m is GenericInstanceMethod gim) { gen = "<" + string.Join(",", gim.GenericArguments.Select(TN)) + ">"; m = gim.ElementMethod; }
        return decl + "::" + Sig(m) + gen;
    }
    static List<object> GParams(IGenericParameterProvider p)
    {
        var l = new List<object>();
        foreach (var gp in p.GenericParameters)
            l.Add(new Dictionary<string, object>
            {
                ["name"] = gp.Name,
                ["attrs"] = gp.Attributes.ToString(),
                ["constraints"] = gp.Constraints.Select(c => TN(c.ConstraintType)).OrderBy(x => x).ToArray()
            });
        return l;
    }

    static Dictionary<string, object> DumpType(TypeDefinition t)
    {
        var d = new Dictionary<string, object>();
        d["name"] = TN(t);
        d["kind"] = t.IsEnum ? "enum" : t.IsInterface ? "interface" : t.IsValueType ? "struct" :
                    (t.BaseType != null && TN(t.BaseType) == "System.MulticastDelegate") ? "delegate" : "class";
        d["attrs"] = t.Attributes.ToString();
        d["base"] = t.BaseType == null ? null : TN(t.BaseType);
        d["interfaces"] = t.Interfaces.Select(i => TN(i.InterfaceType)).ToArray();
        d["generic_params"] = GParams(t);
        d["custom_attrs"] = Attrs(t);
        d["nested"] = t.NestedTypes.Select(TN).ToArray();
        var fields = new List<object>();
        foreach (var f in t.Fields)
        {
            var fd = new Dictionary<string, object>
            {
                ["name"] = f.Name,
                ["type"] = StripMods(TN(f.FieldType)),
                ["type_raw"] = TN(f.FieldType),
                ["attrs"] = f.Attributes.ToString(),
                ["static"] = f.IsStatic,
                ["custom_attrs"] = Attrs(f),
            };
            if (f.HasConstant) fd["const"] = Const(f.Constant);
            if (f.InitialValue != null && f.InitialValue.Length > 0) fd["rva_data_len"] = f.InitialValue.Length;
            fields.Add(fd);
        }
        d["fields"] = fields;
        var methods = new List<object>();
        foreach (var m in t.Methods)
        {
            var md = new Dictionary<string, object>
            {
                ["sig"] = Sig(m),
                ["name"] = m.Name,
                ["attrs"] = m.Attributes.ToString(),
                ["impl_attrs"] = m.ImplAttributes.ToString(),
                ["generic_params"] = GParams(m),
                ["params"] = m.Parameters.Select(p => (object)new Dictionary<string, object>
                {
                    ["name"] = p.Name,
                    ["type"] = StripMods(TN(p.ParameterType)),
                    ["attrs"] = p.Attributes.ToString(),
                    ["default"] = p.HasConstant ? Const(p.Constant) : null,
                    ["custom_attrs"] = Attrs(p),
                }).ToArray(),
                ["ret_custom_attrs"] = Attrs(m.MethodReturnType),
                ["custom_attrs"] = Attrs(m),
                ["overrides"] = m.Overrides.Select(MRef).ToArray(),
            };
            if (m.HasBody)
            {
                var strs = new List<string>(); var calls = new List<string>(); var tys = new List<string>(); var flds = new List<string>();
                try
                {
                    foreach (var ins in m.Body.Instructions)
                    {
                        if (ins.OpCode.Code == Code.Ldstr) strs.Add((string)ins.Operand);
                        else if (ins.Operand is MethodReference mr) calls.Add(ins.OpCode.Name + " " + MRef(mr));
                        else if (ins.Operand is FieldReference fr) flds.Add(ins.OpCode.Name + " " + TN(fr.DeclaringType) + "::" + fr.Name);
                        else if (ins.Operand is TypeReference tr) tys.Add(ins.OpCode.Name + " " + TN(tr));
                    }
                    md["il_size"] = m.Body.CodeSize;
                    md["il_count"] = m.Body.Instructions.Count;
                    md["il_hash"] = IlHash(m.Body);
                }
                catch (Exception e) { md["il_error"] = e.Message; }
                md["strings"] = strs; md["calls"] = calls; md["types"] = tys; md["fieldrefs"] = flds;
            }
            methods.Add(md);
        }
        d["methods"] = methods;
        d["properties"] = t.Properties.Select(p => (object)new Dictionary<string, object>
        {
            ["name"] = p.Name,
            ["type"] = StripMods(TN(p.PropertyType)),
            ["params"] = p.Parameters.Select(x => StripMods(TN(x.ParameterType))).ToArray(),
            ["get"] = p.GetMethod == null ? null : Sig(p.GetMethod),
            ["set"] = p.SetMethod == null ? null : Sig(p.SetMethod),
            ["attrs"] = p.Attributes.ToString(),
            ["custom_attrs"] = Attrs(p),
        }).ToArray();
        d["events"] = t.Events.Select(e => (object)new Dictionary<string, object>
        {
            ["name"] = e.Name,
            ["type"] = StripMods(TN(e.EventType)),
            ["add"] = e.AddMethod == null ? null : Sig(e.AddMethod),
            ["remove"] = e.RemoveMethod == null ? null : Sig(e.RemoveMethod),
            ["custom_attrs"] = Attrs(e),
        }).ToArray();
        return d;
    }
    // A normalized IL hash: opcodes + operand identities (no metadata tokens/offsets except branch deltas by index).
    static string IlHash(MethodBody b)
    {
        var sb = new StringBuilder();
        var idx = new Dictionary<Instruction, int>();
        int k = 0; foreach (var i in b.Instructions) idx[i] = k++;
        foreach (var i in b.Instructions)
        {
            sb.Append(i.OpCode.Name);
            switch (i.Operand)
            {
                case null: break;
                case Instruction ti: sb.Append(" @" + idx[ti]); break;
                case Instruction[] tis: sb.Append(" @" + string.Join(",", tis.Select(x => idx[x]))); break;
                case MethodReference mr: sb.Append(" " + MRef(mr)); break;
                case FieldReference fr: sb.Append(" " + TN(fr.DeclaringType) + "::" + fr.Name); break;
                case TypeReference tr: sb.Append(" " + TN(tr)); break;
                case VariableDefinition vd: sb.Append(" V" + vd.Index); break;
                case ParameterDefinition pd: sb.Append(" A" + pd.Index); break;
                case float f: sb.Append(" " + f.ToString("R", System.Globalization.CultureInfo.InvariantCulture)); break;
                case double dd: sb.Append(" " + dd.ToString("R", System.Globalization.CultureInfo.InvariantCulture)); break;
                default: sb.Append(" " + Convert.ToString(i.Operand, System.Globalization.CultureInfo.InvariantCulture)); break;
            }
            sb.Append(';');
        }
        sb.Append("|locals:" + string.Join(",", b.Variables.Select(v => TN(v.VariableType))));
        sb.Append("|eh:" + string.Join(",", b.ExceptionHandlers.Select(h => h.HandlerType + ":" + idx.GetValueOrDefault(h.TryStart, -1) + "-" + (h.TryEnd == null ? -1 : idx.GetValueOrDefault(h.TryEnd, -1)) + (h.CatchType != null ? ":" + TN(h.CatchType) : ""))));
        using var sha = System.Security.Cryptography.SHA1.Create();
        return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()))).Substring(0, 16);
    }

    static IEnumerable<TypeDefinition> AllTypes(ModuleDefinition m)
    {
        foreach (var t in m.Types) { yield return t; foreach (var n in Nested(t)) yield return n; }
    }
    static IEnumerable<TypeDefinition> Nested(TypeDefinition t)
    {
        foreach (var n in t.NestedTypes) { yield return n; foreach (var nn in Nested(n)) yield return nn; }
    }
    static TypeDefinition Top(TypeDefinition t) { while (t.DeclaringType != null) t = t.DeclaringType; return t; }

    static int Main(string[] args)
    {
        string inp = args[0], outp = args[1];
        string[] ns = null; HashSet<string> types = null; var dirs = new List<string>();
        for (int i = 2; i < args.Length; i++)
        {
            if (args[i] == "--ns") ns = args[++i].Split(',');
            else if (args[i] == "--type") types = new HashSet<string>(args[++i].Split(','));
            else if (args[i] == "--dirs") dirs.AddRange(args[++i].Split(';'));
        }
        var res = new DefaultAssemblyResolver();
        res.AddSearchDirectory(Path.GetDirectoryName(Path.GetFullPath(inp)));
        foreach (var d in dirs) res.AddSearchDirectory(d);
        var asm = AssemblyDefinition.ReadAssembly(inp, new ReaderParameters { AssemblyResolver = res, ReadSymbols = false });
        var mod = asm.MainModule;
        var outTypes = new List<object>();
        foreach (var t in AllTypes(mod))
        {
            var top = Top(t);
            bool sel = (ns == null && types == null);
            if (ns != null && ns.Any(p => p == "" ? top.Namespace == "" : (top.Namespace == p || top.Namespace.StartsWith(p + ".")))) sel = true;
            if (types != null && types.Contains(TN(top))) sel = true;
            if (!sel) continue;
            outTypes.Add(DumpType(t));
        }
        var rva = new Dictionary<string, string>();
        foreach (var t in mod.Types)
            if (t.Name == "<PrivateImplementationDetails>")
                foreach (var f in t.Fields)
                    if (f.InitialValue != null && f.InitialValue.Length > 0) rva[f.Name] = Convert.ToBase64String(f.InitialValue);
        var root = new Dictionary<string, object>
        {
            ["rva_data"] = rva,
            ["assembly"] = asm.Name.Name,
            ["version"] = asm.Name.Version.ToString(),
            ["references"] = mod.AssemblyReferences.Select(r => r.Name).OrderBy(x => x).ToArray(),
            ["types"] = outTypes
        };
        File.WriteAllText(outp, JsonSerializer.Serialize(root, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"{asm.Name.Name}: {outTypes.Count} types -> {outp}");
        return 0;
    }
}
