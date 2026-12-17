using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Deobf;

internal static class Program
{
    private static readonly HashSet<string> Keywords = new()
    {
        "abstract","as","base","bool","break","byte","case","catch","char","checked","class","const","continue",
        "decimal","default","delegate","do","double","else","enum","event","explicit","extern","false","finally",
        "fixed","float","for","foreach","goto","if","implicit","in","int","interface","internal","is","lock","long",
        "namespace","new","null","object","operator","out","override","params","private","protected","public",
        "readonly","ref","return","sbyte","sealed","short","sizeof","stackalloc","static","string","struct","switch",
        "this","throw","true","try","typeof","uint","ulong","unchecked","unsafe","ushort","using","virtual","void",
        "volatile","while"
    };

    private static bool IsObf(string t)
    {
        if (t.Length < 18) return false;
        int up = 0;
        foreach (char c in t)
        {
            if (c >= 'I' && c <= 'Z') up++;
            else if (c >= 'a' && c <= 'z') { }
            else if (c != '_') return false;
        }
        return up >= t.Length * 0.8;
    }

    private static string Unquote(string s)
    {
        s = s.Trim();
        if (s.Length >= 2 && s[0] == '"' && s[^1] == '"') return s[1..^1];
        return s;
    }

    private sealed class Project
    {
        public string Dir = "";
        public CSharpCompilation Compilation = null!;
        public List<SyntaxTree> Trees = new();
        public Dictionary<SyntaxTree, string> RelPath = new();
    }

    private static Project LoadProject(string projectDir, string rspPath, bool includeNewSources = true)
    {
        var p = new Project { Dir = projectDir };
        var lines = File.ReadAllLines(rspPath);
        var defines = new List<string>();
        var refs = new List<string>();
        var sources = new List<string>();
        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (line.Length == 0) continue;
            if (line.StartsWith("-define:")) defines.Add(line["-define:".Length..].Trim());
            else if (line.StartsWith("-r:")) refs.Add(Unquote(line[3..]));
            else if (line.StartsWith("-") || line.StartsWith("/")) continue;
            else sources.Add(Unquote(line));
        }
        if (includeNewSources && sources.Count > 0)
        {
            var firstSrc = Path.IsPathRooted(sources[0]) ? sources[0] : Path.Combine(projectDir, sources[0]);
            var srcRoot = Path.GetDirectoryName(firstSrc)!;
            // The rsp may point at a subfolder (e.g. -PrivateImplementationDetails--...);
            // after a rename pass glob the whole Assembly-CSharp folder so all renamed files are loaded.
            var marker = "/Assembly-CSharp";
            var idx = srcRoot.Replace('\\', '/').IndexOf(marker, StringComparison.Ordinal);
            if (idx >= 0)
                srcRoot = srcRoot.Replace('\\', '/')[..(idx + marker.Length)];
            if (Directory.Exists(srcRoot))
            {
                var known = new HashSet<string>(sources.Select(s => Path.GetFullPath(Path.IsPathRooted(s) ? s : Path.Combine(projectDir, s))));
                foreach (var f in Directory.EnumerateFiles(srcRoot, "*.cs", SearchOption.AllDirectories))
                {
                    var full = Path.GetFullPath(f);
                    if (!known.Contains(full) && !full.Contains("/obj/") && !full.Contains("/bin/"))
                        sources.Add(Path.GetRelativePath(projectDir, full));
                }
            }
        }
        var parseOpts = new CSharpParseOptions(LanguageVersion.CSharp9, DocumentationMode.None,
            SourceCodeKind.Regular, defines);
        var refsMeta = new List<MetadataReference>();
        foreach (var r in refs)
        {
            var path = Path.IsPathRooted(r) ? r : Path.Combine(projectDir, r);
            if (!File.Exists(path)) { Console.Error.WriteLine("MISSING REF " + path); continue; }
            refsMeta.Add(MetadataReference.CreateFromFile(path));
        }
        foreach (var s in sources)
        {
            var path = Path.IsPathRooted(s) ? s : Path.Combine(projectDir, s);
            if (!File.Exists(path)) { Console.Error.WriteLine("MISSING SRC " + path); continue; }
            var text = File.ReadAllText(path);
            var tree = CSharpSyntaxTree.ParseText(text, parseOpts, path: path);
            p.Trees.Add(tree);
            p.RelPath[tree] = Path.GetRelativePath(projectDir, path).Replace('\\', '/');
        }
        var compOpts = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
            allowUnsafe: true, optimizationLevel: OptimizationLevel.Debug);
        p.Compilation = CSharpCompilation.Create("Assembly-CSharp", p.Trees, refsMeta, compOpts);
        return p;
    }

    private static ISymbol? UnwrapAlias(ISymbol? s) => s is IAliasSymbol a ? a.Target : s;

    private static ISymbol? ResolveToken(SyntaxToken tok, SemanticModel model)
    {
        var node = tok.Parent;
        if (node == null) return null;
        try
        {
            switch (node)
            {
                case VariableDeclaratorSyntax v:
                    return model.GetDeclaredSymbol(v);
                case MethodDeclarationSyntax m:
                    return model.GetDeclaredSymbol(m);
                case ConstructorDeclarationSyntax c:
                {
                    var s = model.GetDeclaredSymbol(c);
                    return s is IMethodSymbol ms ? ms.ContainingType : s;
                }
                case DestructorDeclarationSyntax d:
                {
                    var s = model.GetDeclaredSymbol(d);
                    return s is IMethodSymbol ms ? ms.ContainingType : s;
                }
                case PropertyDeclarationSyntax pr:
                    return model.GetDeclaredSymbol(pr);
                case EventDeclarationSyntax ev:
                    return model.GetDeclaredSymbol(ev);
                case IndexerDeclarationSyntax:
                    return null;
                case BaseTypeDeclarationSyntax td:
                    return model.GetDeclaredSymbol(td);
                case DelegateDeclarationSyntax dd:
                    return model.GetDeclaredSymbol(dd);
                case EnumMemberDeclarationSyntax em:
                    return model.GetDeclaredSymbol(em);
                case ParameterSyntax pa:
                    return model.GetDeclaredSymbol(pa);
                case TypeParameterSyntax tp:
                    return model.GetDeclaredSymbol(tp);
                case LabeledStatementSyntax ls:
                    return model.GetDeclaredSymbol(ls);
                case LocalFunctionStatementSyntax lf:
                    return model.GetDeclaredSymbol(lf);
                case SingleVariableDesignationSyntax sv:
                    return model.GetDeclaredSymbol(sv);
                case ForEachStatementSyntax fe:
                    return model.GetDeclaredSymbol(fe);
                case CatchDeclarationSyntax cd:
                    return model.GetDeclaredSymbol(cd);
                case FromClauseSyntax fq:
                    return model.GetDeclaredSymbol(fq);
                case LetClauseSyntax lc:
                    return model.GetDeclaredSymbol(lc);
                case JoinClauseSyntax jc:
                    return model.GetDeclaredSymbol(jc);
                case JoinIntoClauseSyntax jic:
                    return model.GetDeclaredSymbol(jic);
                case QueryContinuationSyntax qc:
                    return model.GetDeclaredSymbol(qc);
                case IdentifierNameSyntax idn:
                {
                    var si = model.GetSymbolInfo(idn);
                    return UnwrapAlias(si.Symbol ?? si.CandidateSymbols.FirstOrDefault());
                }
                case GenericNameSyntax gn:
                {
                    if (gn.Identifier != tok) return null;
                    var si = model.GetSymbolInfo(gn);
                    return UnwrapAlias(si.Symbol ?? si.CandidateSymbols.FirstOrDefault());
                }
                default:
                    return null;
            }
        }
        catch (Exception e)
        {
            Console.Error.WriteLine("RESOLVE ERR " + e.Message);
            return null;
        }
    }

    private static ISymbol CanonicalSymbol(ISymbol s)
    {
        switch (s)
        {
            case INamedTypeSymbol nt:
                return nt.OriginalDefinition;
            case IMethodSymbol m:
                if (m.ReducedFrom != null) return m.ReducedFrom.OriginalDefinition;
                return m.OriginalDefinition;
            case IPropertySymbol p:
                return p.OriginalDefinition;
            case IEventSymbol e:
                return e.OriginalDefinition;
            case IFieldSymbol f:
                return f.OriginalDefinition;
            case IParameterSymbol ip:
                if (ip.ContainingSymbol is IMethodSymbol am
                    && (am.MethodKind == MethodKind.PropertyGet || am.MethodKind == MethodKind.PropertySet)
                    && am.AssociatedSymbol is IPropertySymbol prop
                    && ip.Ordinal < prop.Parameters.Length)
                    return prop.Parameters[ip.Ordinal];
                return ip;
            default:
                return s;
        }
    }

    private static string KeyOf(ISymbol s)
    {
        s = CanonicalSymbol(s);
        var id = s.GetDocumentationCommentId();
        if (!string.IsNullOrEmpty(id)) return id!;
        var cont = s.ContainingSymbol != null ? CanonicalSymbol(s.ContainingSymbol) : null;
        string container = cont?.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat) ?? "";
        return "K:" + s.Kind + ":" + container + ":" + s.Name;
    }

    private static string Esc(string? s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        return s.Replace("\t", " ").Replace("\r", " ").Replace("\n", " ").Replace("\\", "\\\\");
    }

    private static string TypeName(ITypeSymbol? t) => t == null ? "" : t.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat);

    private static string SymbolFlags(ISymbol s)
    {
        var f = new List<string>();
        if (s.IsStatic) f.Add("static");
        if (s.IsAbstract) f.Add("abstract");
        if (s.IsVirtual) f.Add("virtual");
        if (s.IsOverride) f.Add("override");
        if (s.IsSealed) f.Add("sealed");
        if (s.IsExtern) f.Add("extern");
        if (s.DeclaredAccessibility != Accessibility.NotApplicable) f.Add(s.DeclaredAccessibility.ToString().ToLowerInvariant());
        if (s is IFieldSymbol fs)
        {
            if (fs.IsReadOnly) f.Add("readonly");
            if (fs.IsConst) f.Add("const");
            if (fs.IsVolatile) f.Add("volatile");
        }
        return string.Join(",", f);
    }

    private static bool IsPrimitiveSerializable(ITypeSymbol t)
    {
        switch (t.SpecialType)
        {
            case SpecialType.System_String:
            case SpecialType.System_Boolean:
            case SpecialType.System_Byte:
            case SpecialType.System_SByte:
            case SpecialType.System_Int16:
            case SpecialType.System_UInt16:
            case SpecialType.System_Int32:
            case SpecialType.System_UInt32:
            case SpecialType.System_Int64:
            case SpecialType.System_UInt64:
            case SpecialType.System_Single:
            case SpecialType.System_Double:
            case SpecialType.System_Char:
                return true;
            default:
                return false;
        }
    }

    private static bool IsListLike(ITypeSymbol t, out ITypeSymbol? elem)
    {
        elem = null;
        if (t is IArrayTypeSymbol at) { elem = at.ElementType; return true; }
        if (t is INamedTypeSymbol nt && nt.OriginalDefinition.Name == "List" && nt.Arity == 1
            && nt.OriginalDefinition.ContainingNamespace?.ToDisplayString() == "System.Collections.Generic"
            && nt.TypeArguments.Length == 1)
        {
            elem = nt.TypeArguments[0];
            return true;
        }
        return false;
    }

    private static bool IsSerializedCandidateField(IFieldSymbol f)
    {
        if (f.IsStatic || f.IsConst || f.IsReadOnly || f.IsImplicitlyDeclared) return false;
        var attrs = f.GetAttributes();
        if (attrs.Any(a => a.AttributeClass?.Name == "NonSerialized")) return false;
        bool hasSer = attrs.Any(a => a.AttributeClass?.Name == "SerializeField");
        if (!hasSer && f.DeclaredAccessibility != Accessibility.Public) return false;
        var t = f.Type;
        if (t.TypeKind == TypeKind.Delegate || t.TypeKind == TypeKind.Interface) return false;
        if (t is ITypeSymbol ts && ts.SpecialType == SpecialType.System_Object) return false;
        return true;
    }

    private sealed class SymInfo
    {
        public string Key = "";
        public ISymbol Symbol = null!;
        public int Occurrences;
        public int FirstLine;
        public string? FirstFile;
        public string? DeclFile;
        public int DeclLine;
        public bool IsDeclared;
        public HashSet<string> Tokens = new();
        public string ContainerKey = "";
        public List<string> Rel = new();
    }

    private static Dictionary<string, List<string>> ComputeInterfaceImpls(Project p)
    {
        var res = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var seenTypes = new HashSet<string>(StringComparer.Ordinal);
        void WalkNamespace(INamespaceSymbol ns)
        {
            foreach (var t in ns.GetTypeMembers())
            {
                var tk = KeyOf(t);
                if (seenTypes.Add(tk))
                {
                    foreach (var iface in t.AllInterfaces)
                    {
                        foreach (var member in iface.GetMembers())
                        {
                            if (member is IMethodSymbol { MethodKind: MethodKind.PropertyGet or MethodKind.PropertySet }) continue;
                            var impl = t.FindImplementationForInterfaceMember(member);
                            if (impl == null) continue;
                            if (!impl.Locations.Any(l => l.IsInSource)) continue;
                            var ik = KeyOf(impl);
                            if (!res.TryGetValue(ik, out var l)) { l = new List<string>(); res[ik] = l; }
                            var mk = KeyOf(member);
                            if (!l.Contains(mk)) l.Add(mk);
                        }
                    }
                }
                foreach (var nested in t.GetTypeMembers()) WalkType(nested);
            }
        }
        void WalkType(INamedTypeSymbol t)
        {
            var tk = KeyOf(t);
            if (!seenTypes.Add(tk)) return;
            foreach (var iface in t.AllInterfaces)
            {
                foreach (var member in iface.GetMembers())
                {
                    if (member is IMethodSymbol { MethodKind: MethodKind.PropertyGet or MethodKind.PropertySet }) continue;
                    var impl = t.FindImplementationForInterfaceMember(member);
                    if (impl == null) continue;
                    if (!impl.Locations.Any(l => l.IsInSource)) continue;
                    var ik = KeyOf(impl);
                    if (!res.TryGetValue(ik, out var l)) { l = new List<string>(); res[ik] = l; }
                    var mk = KeyOf(member);
                    if (!l.Contains(mk)) l.Add(mk);
                }
            }
            foreach (var nested in t.GetTypeMembers()) WalkType(nested);
        }
        WalkNamespace(p.Compilation.Assembly.GlobalNamespace);
        foreach (var t in p.Compilation.Assembly.GlobalNamespace.GetNamespaceMembers()) WalkNamespace(t);
        return res;
    }

    private static void Inventory(Project p, string outPath)
    {
        var syms = new Dictionary<string, SymInfo>(StringComparer.Ordinal);
        var unresolved = new List<string>();
        var tokenSeen = new HashSet<string>();
        var ifaceImpls = ComputeInterfaceImpls(p);
        foreach (var tree in p.Trees)
        {
            var model = p.Compilation.GetSemanticModel(tree);
            var root = tree.GetRoot();
            foreach (var tok in root.DescendantTokens())
            {
                if (!tok.IsKind(SyntaxKind.IdentifierToken)) continue;
                var name = tok.ValueText;
                if (!IsObf(name)) continue;
                tokenSeen.Add(name);
                var sym = ResolveToken(tok, model);
                if (sym == null)
                {
                    var ln = tok.GetLocation().GetLineSpan();
                    unresolved.Add($"{p.RelPath[tree]}:{ln.StartLinePosition.Line + 1}: {name} :: {tok.Parent?.Kind()} :: {tok.Parent?.Parent?.Kind()}");
                    continue;
                }
                var key = KeyOf(sym);
                if (!syms.TryGetValue(key, out var info))
                {
                    info = new SymInfo { Key = key, Symbol = sym };
                    syms[key] = info;
                }
                info.Occurrences++;
                var loc = tok.GetLocation().GetLineSpan();
                if (info.FirstFile == null)
                {
                    info.FirstFile = p.RelPath[tree];
                    info.FirstLine = loc.StartLinePosition.Line + 1;
                }
                info.Tokens.Add(tok.ValueText);
                if (sym.Locations.Any(l => l.SourceSpan == tok.Span && l.SourceTree == tree))
                {
                    info.IsDeclared = true;
                    info.DeclFile = p.RelPath[tree];
                    info.DeclLine = loc.StartLinePosition.Line + 1;
                }
            }
        }
        // raw-only scan
        var rawOnly = new Dictionary<string, List<string>>();
        var allTokenNames = new HashSet<string>(syms.Values.SelectMany(s => s.Tokens));
        foreach (var tree in p.Trees)
        {
            var text = tree.GetText().ToString();
            var rx = new Regex(@"[A-Za-z_][A-Za-z0-9_]*");
            foreach (Match m in rx.Matches(text))
            {
                var t = m.Value;
                if (!IsObf(t)) continue;
                if (tokenSeen.Contains(t) || allTokenNames.Contains(t)) continue;
                var lineNo = text.Take(m.Index).Count(ch => ch == '\n') + 1;
                if (!rawOnly.TryGetValue(t, out var l)) { l = new List<string>(); rawOnly[t] = l; }
                if (l.Count < 5) l.Add(p.RelPath[tree] + ":" + lineNo);
            }
        }

        var sb = new StringBuilder();
        sb.AppendLine("key\tkind\tkind2\tname\tcontainer\tcontainerKey\tdeclfile\tdeclline\toccs\tflags\ttype\tsig\tser\tattrs\tbase\trel");
        var list = syms.Values.OrderBy(s => s.Key, StringComparer.Ordinal).ToList();
        foreach (var info in list)
        {
            var s = info.Symbol;
            string kind = s.Kind.ToString();
            string kind2 = s switch
            {
                ITypeSymbol ts => ts.TypeKind.ToString(),
                IMethodSymbol ms => ms.MethodKind.ToString(),
                _ => ""
            };
            string container = "";
            if (s is ITypeSymbol ty) container = ty.ContainingNamespace?.IsGlobalNamespace == false ? ty.ContainingNamespace.ToDisplayString() : "";
            else container = s.ContainingType?.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat) ?? s.ContainingNamespace?.ToDisplayString() ?? "";
            string ckey = "";
            if (s is ITypeSymbol tt) ckey = tt.ContainingType != null ? KeyOf(tt.ContainingType) : "";
            else if (s.ContainingType != null) ckey = KeyOf(s.ContainingType);
            else if (s.ContainingSymbol is IMethodSymbol cm) ckey = KeyOf(cm);
            string type = s switch
            {
                IFieldSymbol fs2 => TypeName(fs2.Type),
                IPropertySymbol ps => TypeName(ps.Type),
                IEventSymbol es => TypeName(es.Type),
                IMethodSymbol ms => "returns " + TypeName(ms.ReturnType),
                IParameterSymbol ps2 => TypeName(ps2.Type),
                ILocalSymbol ls => TypeName(ls.Type),
                ITypeSymbol ts2 => "base " + TypeName(ts2.BaseType) + " ifaces " + string.Join(",", ts2.Interfaces.Select(i => i.ToDisplayString())),
                _ => ""
            };
            string sig = "";
            if (s is IMethodSymbol m2)
            {
                sig = "(" + string.Join(",", m2.Parameters.Select(pp => (pp.RefKind != RefKind.None ? pp.RefKind.ToString().ToLowerInvariant() + " " : "") + TypeName(pp.Type) + " " + pp.Name)) + ")";
                if (m2.TypeParameters.Length > 0) sig += " generic:" + string.Join(",", m2.TypeParameters.Select(tp => tp.Name));
            }
            else if (s is IPropertySymbol p2)
            {
                sig = "get:" + (p2.GetMethod != null) + " set:" + (p2.SetMethod != null);
            }
            string attrs = "";
            if (s is IFieldSymbol f3) attrs = string.Join(";", f3.GetAttributes().Select(a => a.AttributeClass?.Name ?? "?"));
            else if (s is IMethodSymbol m3) attrs = string.Join(";", m3.GetAttributes().Select(a => a.AttributeClass?.Name ?? "?"));
            string ser = s is IFieldSymbol f4 && IsSerializedCandidateField(f4) ? "serialized" : "";
            string baseInfo = "";
            if (s is ITypeSymbol t3)
                baseInfo = "base=" + TypeName(t3.BaseType) + ";ifaces=" + string.Join(",", t3.Interfaces.Select(i => i.ToDisplayString()));
            // relations
            var rel = new List<string>();
            if (s is IMethodSymbol mm)
            {
                if (mm.OverriddenMethod != null) rel.Add("override:" + KeyOf(mm.OverriddenMethod));
                foreach (var im in mm.ExplicitInterfaceImplementations) rel.Add("impl:" + KeyOf(im));
            }
            if (s is IPropertySymbol pp2)
            {
                if (pp2.OverriddenProperty != null) rel.Add("override:" + KeyOf(pp2.OverriddenProperty));
                foreach (var im in pp2.ExplicitInterfaceImplementations) rel.Add("impl:" + KeyOf(im));
            }
            if (s is IEventSymbol ee && ee.OverriddenEvent != null) rel.Add("override:" + KeyOf(ee.OverriddenEvent));
            if (ifaceImpls.TryGetValue(info.Key, out var impls))
                foreach (var im in impls) if (!rel.Contains("impl:" + im)) rel.Add("impl:" + im);

            sb.Append(Esc(info.Key)).Append('\t');
            sb.Append(Esc(kind)).Append('\t');
            sb.Append(Esc(kind2)).Append('\t');
            sb.Append(Esc(s.Name)).Append('\t');
            sb.Append(Esc(container)).Append('\t');
            sb.Append(Esc(ckey)).Append('\t');
            sb.Append(Esc(info.DeclFile ?? info.FirstFile)).Append('\t');
            sb.Append(info.DeclLine > 0 ? info.DeclLine : info.FirstLine).Append('\t');
            sb.Append(info.Occurrences).Append('\t');
            sb.Append(Esc(SymbolFlags(s))).Append('\t');
            sb.Append(Esc(type)).Append('\t');
            sb.Append(Esc(sig)).Append('\t');
            sb.Append(Esc(ser)).Append('\t');
            sb.Append(Esc(attrs)).Append('\t');
            sb.Append(Esc(baseInfo)).Append('\t');
            sb.Append(Esc(string.Join(";", rel)));
            sb.AppendLine();
        }
        File.WriteAllText(outPath, sb.ToString(), new UTF8Encoding(false));
        Console.WriteLine($"symbols={list.Count} occurrences={list.Sum(x => x.Occurrences)} unresolvedOccs={unresolved.Count}");
        File.WriteAllLines(outPath + ".unresolved.txt", unresolved);
        File.WriteAllLines(outPath + ".rawonly.txt", rawOnly.Select(kv => kv.Key + "\t" + kv.Value.Count + "\t" + string.Join(",", kv.Value)));
        Console.WriteLine($"raw-only tokens={rawOnly.Count}");
        foreach (var g in list.GroupBy(x => x.Symbol.Kind).OrderByDescending(g => g.Count()))
            Console.WriteLine($"  {g.Key}: {g.Count()} syms, {g.Sum(x => x.Occurrences)} occs");
        var diags = p.Compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToList();
        Console.WriteLine($"compileErrors={diags.Count}");
        foreach (var d in diags.Take(10)) Console.WriteLine("  ERR " + d);
    }

    private static ISymbol NormalizeRenameTarget(ISymbol s)
    {
        if (s is IMethodSymbol m && m.MethodKind is MethodKind.Constructor or MethodKind.StaticConstructor or MethodKind.Destructor)
            return m.ContainingType;
        return s;
    }

    private static bool IsValidIdentifier(string s)
    {
        if (string.IsNullOrEmpty(s)) return false;
        if (Keywords.Contains(s)) return false;
        if (!char.IsLetter(s[0]) && s[0] != '_') return false;
        foreach (char c in s) if (!char.IsLetterOrDigit(c) && c != '_') return false;
        return true;
    }

    private static void Rename(Project p, string mappingPath, bool write, bool allMode, string? assetsRoot)
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        int ln = 0;
        foreach (var raw in File.ReadAllLines(mappingPath))
        {
            ln++;
            var line = raw.TrimEnd('\r');
            if (line.Length == 0 || line.StartsWith("#")) continue;
            var parts = line.Split('\t');
            if (parts.Length < 2) { Console.Error.WriteLine($"BAD MAPPING LINE {ln}: {line}"); continue; }
            var key = parts[0].Trim();
            var newName = parts[1].Trim();
            if (newName.Length == 0) { Console.Error.WriteLine($"EMPTY NEW NAME LINE {ln}"); continue; }
            if (!IsValidIdentifier(newName)) { Console.Error.WriteLine($"INVALID NEW NAME LINE {ln}: {newName}"); continue; }
            if (map.ContainsKey(key)) { Console.Error.WriteLine($"DUP MAPPING KEY {key}"); continue; }
            map[key] = newName;
        }
        Console.WriteLine($"mapping entries: {map.Count}");

        var unresolved = new List<string>();
        var seenKeys = new Dictionary<string, ISymbol>(StringComparer.Ordinal);
        var tokenObjs = new Dictionary<SyntaxTree, List<(SyntaxToken tok, ISymbol sym)>>();
        foreach (var tree in p.Trees)
        {
            var model = p.Compilation.GetSemanticModel(tree);
            var root = tree.GetRoot();
            var list = new List<(SyntaxToken, ISymbol)>();
            foreach (var tok in root.DescendantTokens())
            {
                if (!tok.IsKind(SyntaxKind.IdentifierToken)) continue;
                if (!allMode && !IsObf(tok.ValueText)) continue;
                var sym = ResolveToken(tok, model);
                if (sym == null)
                {
                    if (!allMode || IsObf(tok.ValueText))
                    {
                        var l = tok.GetLocation().GetLineSpan();
                        unresolved.Add($"{p.RelPath[tree]}:{l.StartLinePosition.Line + 1}: {tok.ValueText} parent={tok.Parent?.Kind()}");
                    }
                    continue;
                }
                var target = NormalizeRenameTarget(sym);
                var key = KeyOf(target);
                if (!seenKeys.ContainsKey(key)) seenKeys[key] = target;
                list.Add((tok, target));
            }
            if (list.Count > 0) tokenObjs[tree] = list;
        }

        var allKeys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var tree in p.Trees)
            if (tokenObjs.TryGetValue(tree, out var tl))
                foreach (var (tok, sym) in tl) allKeys.Add(KeyOf(sym));

        var keyToNew = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var k in allKeys)
            if (map.TryGetValue(k, out var nn)) keyToNew[k] = nn;
        var unmappedKeys = allKeys.Where(k => !map.ContainsKey(k)).ToList();
        if (!allMode && unmappedKeys.Count > 0)
        {
            Console.WriteLine($"UNMAPPED SYMBOLS: {unmappedKeys.Count}");
            foreach (var k in unmappedKeys.Take(15)) Console.WriteLine("  UNMAPPED " + k + " :: " + seenKeys[k].Kind + " " + seenKeys[k].Name);
        }
        int unusedMap = map.Keys.Count(k => !allKeys.Contains(k));
        Console.WriteLine($"used mapping entries: {keyToNew.Count}, unused/stale mapping entries: {unusedMap}");
        if (unresolved.Count > 0)
        {
            Console.WriteLine($"UNRESOLVED TOKEN OCCS: {unresolved.Count}");
            foreach (var u in unresolved.Take(15)) Console.WriteLine("  UNRES " + u);
            File.WriteAllLines(mappingPath + ".unresolved.txt", unresolved);
        }

        // collision checks: members per type, types per namespace
        var collisionErrors = new List<string>();
        var byType = new Dictionary<string, List<ISymbol>>(StringComparer.Ordinal);
        foreach (var kv in seenKeys)
        {
            var ct = kv.Value.ContainingType;
            if (ct == null) continue;
            var tk = KeyOf(ct);
            if (!byType.TryGetValue(tk, out var l)) { l = new List<ISymbol>(); byType[tk] = l; }
            l.Add(kv.Value);
        }
        foreach (var kv in byType)
        {
            var ct = kv.Value[0].ContainingType!;
            var finalNames = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var m in ct.GetMembers())
            {
                if (m is IMethodSymbol mm && mm.MethodKind is MethodKind.Constructor or MethodKind.StaticConstructor or MethodKind.Destructor) continue;
                if (m is INamedTypeSymbol) continue;
                var mk = KeyOf(m);
                string nm = keyToNew.TryGetValue(mk, out var x) ? x : m.Name;
                if (m is IMethodSymbol m2)
                {
                    var mk2 = nm + "`" + m2.TypeParameters.Length + "(" + string.Join(",", m2.Parameters.Select(pp => TypeName(pp.Type))) + ")";
                    if (finalNames.TryGetValue("M:" + mk2, out var prev) && prev != mk) collisionErrors.Add($"method collision in {ct}: {nm}{mk2}");
                    finalNames["M:" + mk2] = mk;
                }
                else if (m is IPropertySymbol || m is IFieldSymbol || m is IEventSymbol)
                {
                    if (finalNames.TryGetValue("N:" + nm, out var prev) && prev != mk && !(m is IFieldSymbol { IsImplicitlyDeclared: true }))
                        collisionErrors.Add($"member name collision in {ct}: {nm}");
                    finalNames["N:" + nm] = mk;
                }
            }
            // also cross-kind: method name vs field/property/event name (C# forbids same name)
            var memberNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (var m in ct.GetMembers())
                if (m is IPropertySymbol || m is IFieldSymbol || m is IEventSymbol)
                    memberNames.Add(keyToNew.TryGetValue(KeyOf(m), out var x2) ? x2 : m.Name);
            foreach (var m in ct.GetMembers())
            {
                if (m is IMethodSymbol mm && mm.MethodKind is MethodKind.Ordinary or MethodKind.ReducedExtension)
                {
                    var mk = KeyOf(m);
                    string nm = keyToNew.TryGetValue(mk, out var x) ? x : m.Name;
                    if (memberNames.Contains(nm)) collisionErrors.Add($"method/field name collision in {ct}: {nm}");
                }
            }
        }
        var typeGroups = new Dictionary<string, List<INamedTypeSymbol>>(StringComparer.Ordinal);
        foreach (var t in seenKeys.Values.OfType<INamedTypeSymbol>())
        {
            var pk = t.ContainingType != null ? "T:" + KeyOf(t.ContainingType) : "N:" + (t.ContainingNamespace?.ToDisplayString() ?? "");
            if (!typeGroups.TryGetValue(pk, out var gl)) { gl = new List<INamedTypeSymbol>(); typeGroups[pk] = gl; }
            gl.Add(t);
        }
        foreach (var g in typeGroups.Values)
        {
            var names = new Dictionary<string, string>(StringComparer.Ordinal);
            var first = g[0];
            ISymbol parent = first.ContainingType != null ? first.ContainingType : first.ContainingNamespace;
            var existing = parent is INamespaceSymbol ns2 ? ns2.GetTypeMembers() : ((INamedTypeSymbol)parent).GetTypeMembers();
            foreach (var t in existing)
            {
                var tk = KeyOf(t);
                string nm = keyToNew.TryGetValue(tk, out var x) ? x : t.Name;
                if (names.TryGetValue(nm, out var prev) && prev != tk) collisionErrors.Add($"type collision in {parent}: {nm}");
                names[nm] = tk;
            }
        }
        foreach (var kv in keyToNew)
        {
            var sym = seenKeys[kv.Key];
            if (sym is IMethodSymbol ms)
            {
                if (ms.OverriddenMethod != null)
                {
                    var ok = KeyOf(ms.OverriddenMethod);
                    if (keyToNew.TryGetValue(ok, out var on) && on != kv.Value) collisionErrors.Add($"override mismatch {kv.Key} -> {kv.Value} vs base {ok} -> {on}");
                    if (!keyToNew.ContainsKey(ok) && !IsObf(ms.OverriddenMethod.Name) && ms.OverriddenMethod.Name != kv.Value)
                        collisionErrors.Add($"override rename of non-obf base {kv.Key} -> {kv.Value} vs base {ms.OverriddenMethod.Name}");
                }
                foreach (var im in ms.ExplicitInterfaceImplementations)
                {
                    var ok2 = KeyOf(im);
                    if (keyToNew.TryGetValue(ok2, out var on2) && on2 != kv.Value) collisionErrors.Add($"iface impl mismatch {kv.Key} -> {kv.Value} vs {ok2} -> {on2}");
                    if (!keyToNew.ContainsKey(ok2) && !IsObf(im.Name) && im.Name != kv.Value) collisionErrors.Add($"iface impl rename of non-obf member {kv.Key} -> {kv.Value} vs {im.Name}");
                }
            }
            if (sym is IPropertySymbol ps)
            {
                if (ps.OverriddenProperty != null)
                {
                    var ok = KeyOf(ps.OverriddenProperty);
                    if (keyToNew.TryGetValue(ok, out var on) && on != kv.Value) collisionErrors.Add($"property override mismatch {kv.Key} -> {kv.Value} vs {ok} -> {on}");
                }
                foreach (var im in ps.ExplicitInterfaceImplementations)
                {
                    var ok2 = KeyOf(im);
                    if (keyToNew.TryGetValue(ok2, out var on2) && on2 != kv.Value) collisionErrors.Add($"property iface mismatch {kv.Key} -> {kv.Value} vs {ok2} -> {on2}");
                }
            }
        }
        if (collisionErrors.Count > 0)
        {
            Console.WriteLine($"COLLISIONS: {collisionErrors.Count}");
            foreach (var c in collisionErrors.Take(30)) Console.WriteLine("  COLL " + c);
        }

        // build edits
        int totalEdits = 0;
        foreach (var tree in p.Trees)
        {
            if (!tokenObjs.TryGetValue(tree, out var tl)) continue;
            var el = new List<(int start, int len, string nn)>();
            foreach (var (tok, sym) in tl)
            {
                var key = KeyOf(sym);
                if (!keyToNew.TryGetValue(key, out var nn)) continue;
                if (nn == tok.ValueText) continue;
                el.Add((tok.Span.Start, tok.Span.Length, nn));
            }
            if (el.Count > 0) totalEdits += el.Count;
            editsByTree[tree] = el;
        }
        Console.WriteLine($"files to edit: {editsByTree.Count}, token edits: {totalEdits}");
        if (!write)
        {
            Console.WriteLine("dry-run only (no --write)");
            return;
        }
        if (collisionErrors.Count > 0)
        {
            Console.WriteLine("ABORT: collision errors present");
            return;
        }
        // write code edits
        foreach (var tree in p.Trees)
        {
            if (!editsByTree.TryGetValue(tree, out var el) || el.Count == 0) continue;
            var path = tree.FilePath;
            var bytes = File.ReadAllBytes(path);
            bool bom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            var text = File.ReadAllText(path);
            var sorted = el.OrderByDescending(x => x.start).ToList();
            int lastStart = int.MaxValue;
            foreach (var (start, len, nn) in sorted)
            {
                if (start + len > lastStart) { Console.Error.WriteLine("OVERLAP EDIT " + path); continue; }
                text = text.Remove(start, len).Insert(start, nn);
                lastStart = start;
            }
            File.WriteAllText(path, text, new UTF8Encoding(bom));
        }
        Console.WriteLine($"written edits: {totalEdits}");

        // YAML updates (before file moves, needs meta paths)
        if (!string.IsNullOrEmpty(assetsRoot) && Directory.Exists(assetsRoot))
            UpdateYaml(p, seenKeys, keyToNew, assetsRoot, write);

        // rename files for renamed source types
        var fileRenames = new List<(string from, string to)>();
        foreach (var tree in p.Trees)
        {
            var model = p.Compilation.GetSemanticModel(tree);
            var root = tree.GetRoot();
            foreach (var td in root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
            {
                var sym = model.GetDeclaredSymbol(td);
                if (sym == null) continue;
                if (sym.ContainingType != null) continue;
                var key = KeyOf(sym);
                if (!keyToNew.TryGetValue(key, out var nn)) continue;
                var path = tree.FilePath;
                if (Path.GetFileNameWithoutExtension(path) == sym.Name)
                {
                    var dir = Path.GetDirectoryName(path)!;
                    var to = Path.Combine(dir, nn + ".cs");
                    fileRenames.Add((path, to));
                    if (File.Exists(path + ".meta")) fileRenames.Add((path + ".meta", to + ".meta"));
                }
            }
        }
        int renamed = 0;
        foreach (var (from, to) in fileRenames)
        {
            if (from == to) continue;
            if (!File.Exists(from)) { Console.Error.WriteLine("RENAME MISSING " + from); continue; }
            if (File.Exists(to)) { Console.Error.WriteLine("RENAME TARGET EXISTS " + to); continue; }
            File.Move(from, to);
            renamed++;
        }
        Console.WriteLine($"renamed files: {renamed}");
        var sumPath = mappingPath + ".applied.tsv";
        var sb = new StringBuilder();
        sb.AppendLine("key\told\tnew\tkind\tfile\tline");
        foreach (var kv in keyToNew.OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            var s = seenKeys[kv.Key];
            var loc = s.Locations.FirstOrDefault();
            string fl = "", ln2 = "";
            if (loc != null && loc.IsInSource)
            {
                var ls = loc.GetLineSpan();
                var tree = loc.SourceTree;
                if (tree != null && p.RelPath.TryGetValue(tree, out var rel)) fl = rel;
                ln2 = (ls.StartLinePosition.Line + 1).ToString();
            }
            sb.Append(Esc(kv.Key)).Append('\t').Append(Esc(s.Name)).Append('\t').Append(Esc(kv.Value)).Append('\t')
                .Append(Esc(s.Kind.ToString())).Append('\t').Append(Esc(fl)).Append('\t').Append(ln2).AppendLine();
        }
        File.WriteAllText(sumPath, sb.ToString(), new UTF8Encoding(false));
        Console.WriteLine("applied summary: " + sumPath);
        editsByTree.Clear();
    }

    private static Dictionary<SyntaxTree, List<(int start, int len, string nn)>> editsByTree = new();

    private static string FullNameOf(INamedTypeSymbol t, string? renameName)
    {
        var parts = new List<string>();
        var cur = t;
        while (cur != null)
        {
            parts.Add(cur == t ? (renameName ?? cur.Name) : cur.Name);
            cur = cur.ContainingType;
        }
        parts.Reverse();
        var name = string.Join(".", parts);
        if (t.ContainingType == null && t.ContainingNamespace != null && !t.ContainingNamespace.IsGlobalNamespace)
            name = t.ContainingNamespace.ToDisplayString() + "." + name;
        return name;
    }

    private static void UpdateYaml(Project p, Dictionary<string, ISymbol> seenKeys, Dictionary<string, string> keyToNew,
        string assetsRoot, bool write)
    {
        // final name helper
        string FinalName(ISymbol s) => keyToNew.TryGetValue(KeyOf(s), out var v) ? v : s.Name;

        // guid -> declared top-level type
        var guidToType = new Dictionary<string, INamedTypeSymbol>(StringComparer.OrdinalIgnoreCase);
        var guidRx = new Regex(@"guid:\s*([0-9a-fA-F]{32})");
        foreach (var tree in p.Trees)
        {
            var metaPath = tree.FilePath + ".meta";
            if (!File.Exists(metaPath)) continue;
            var meta = File.ReadAllText(metaPath);
            var mm = guidRx.Match(meta);
            if (!mm.Success) continue;
            var guid = mm.Groups[1].Value;
            var model = p.Compilation.GetSemanticModel(tree);
            INamedTypeSymbol? chosen = null;
            foreach (var td in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
            {
                if (model.GetDeclaredSymbol(td) is not INamedTypeSymbol nt) continue;
                if (nt.ContainingType != null) continue;
                if (chosen == null || Path.GetFileNameWithoutExtension(tree.FilePath) == nt.Name) chosen = nt;
            }
            if (chosen != null) guidToType[guid] = chosen;
        }
        Console.WriteLine($"yaml: guid->type map {guidToType.Count}");

        // serialized field schema by type
        var schemaCache = new Dictionary<INamedTypeSymbol, Dictionary<string, IFieldSymbol>>(SymbolEqualityComparer.Default);
        Dictionary<string, IFieldSymbol> GetSchema(INamedTypeSymbol t)
        {
            if (schemaCache.TryGetValue(t, out var sc)) return sc;
            sc = new Dictionary<string, IFieldSymbol>(StringComparer.Ordinal);
            var chain = new List<INamedTypeSymbol>();
            for (var cur = t; cur != null && cur.SpecialType != SpecialType.System_Object; cur = cur.BaseType)
                if (cur.Locations.Any(l => l.IsInSource)) chain.Add(cur);
            for (int i = chain.Count - 1; i >= 0; i--)
                foreach (var f in chain[i].GetMembers().OfType<IFieldSymbol>())
                    if (IsSerializedCandidateField(f)) sc[f.Name] = f;
            schemaCache[t] = sc;
            return sc;
        }

        bool IsCustomSerializable(ITypeSymbol t)
        {
            if (t is not INamedTypeSymbol nt) return false;
            if (!nt.Locations.Any(l => l.IsInSource)) return false;
            if (nt.TypeKind is not (TypeKind.Class or TypeKind.Struct)) return false;
            if (nt.IsStatic || nt.IsGenericType) return false;
            var full = nt.ToDisplayString();
            if (full.StartsWith("UnityEngine.") || full.StartsWith("System.")) return false;
            return true;
        }

        var files = Directory.EnumerateFiles(assetsRoot, "*.*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".unity", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".asset", StringComparison.OrdinalIgnoreCase)).ToList();
        Console.WriteLine($"yaml: scanning {files.Count} files");
        var scriptRx = new Regex(@"m_Script:\s*\{[^}]*guid:\s*([0-9a-fA-F]{32})");
        var keyRx = new Regex(@"^(\s*)([A-Za-z_][A-Za-z0-9_]*):(.*)$");
        var eciRx = new Regex(@"^(\s*m_EditorClassIdentifier:\s*Assembly-CSharp::)(\S+)(.*)$");
        var unmatched = new Dictionary<string, int>(StringComparer.Ordinal);
        var unmatchedEx = new List<string>();
        int filesChanged = 0, keysChanged = 0, eciChanged = 0, unmatchedTotal = 0;
        var allTypeOldNew = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var kv in seenKeys)
        {
            if (kv.Value is INamedTypeSymbol nt && keyToNew.TryGetValue(kv.Key, out var nn))
            {
                var oldFull = FullNameOf(nt, nt.Name);
                var newFull = FullNameOf(nt, nn);
                allTypeOldNew[oldFull] = newFull;
            }
        }

        foreach (var file in files)
        {
            byte[] bytes;
            try { bytes = File.ReadAllBytes(file); } catch { continue; }
            bool bom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            string text;
            try { text = File.ReadAllText(file); } catch { continue; }
            // quick skip if no obf token at all
            bool hasObf = false;
            foreach (Match m in Regex.Matches(text, @"[A-Za-z_][A-Za-z0-9_]{17,}"))
                if (IsObf(m.Value)) { hasObf = true; break; }
            if (!hasObf) continue;
            var lines = text.Split('\n');
            bool changed = false;
            INamedTypeSymbol? docType = null;
            var stack = new List<(int keyIndent, INamedTypeSymbol? type, bool isSeq, bool root)>();
            for (int li = 0; li < lines.Length; li++)
            {
                var rawLine = lines[li];
                var line = rawLine.EndsWith('\r') ? rawLine[..^1] : rawLine;
                var cr = rawLine.EndsWith('\r') ? "\r" : "";
                if (line.StartsWith("--- "))
                {
                    docType = null;
                    stack.Clear();
                    continue;
                }
                var sm = scriptRx.Match(line);
                if (sm.Success)
                {
                    if (guidToType.TryGetValue(sm.Groups[1].Value, out var dt))
                    {
                        docType = dt;
                        stack.Clear();
                        stack.Add((0, dt, false, true));
                    }
                    else { docType = null; stack.Clear(); }
                    continue;
                }
                // m_EditorClassIdentifier value
                var em = eciRx.Match(line);
                if (em.Success)
                {
                    var oldVal = em.Groups[2].Value;
                    if (allTypeOldNew.TryGetValue(oldVal, out var nv) && nv != oldVal)
                    {
                        lines[li] = em.Groups[1].Value + nv + em.Groups[3].Value + cr;
                        changed = true; eciChanged++;
                    }
                    continue;
                }
                if (docType == null) continue;
                if (line.Trim().Length == 0) continue;
                int indent = 0;
                while (indent < line.Length && line[indent] == ' ') indent++;
                var content = line[indent..];
                bool isSeqLine = content == "-" || content.StartsWith("- ");
                if (isSeqLine)
                {
                    while (stack.Count > 1)
                    {
                        var top = stack[^1];
                        if (top.isSeq ? indent < top.keyIndent : indent <= top.keyIndent) stack.RemoveAt(stack.Count - 1);
                        else break;
                    }
                    if (stack.Count > 1 && stack[^1].isSeq && indent == stack[^1].keyIndent)
                    {
                        var elemType = stack[^1].type;
                        var rest = content.Length > 1 ? content[1..].TrimStart() : "";
                        if (elemType != null && rest.Length > 0)
                        {
                            int off = line.Length - content.Length + (content.Length - rest.Length);
                            // process inline key in element
                            var km = Regex.Match(rest, @"^([A-Za-z_][A-Za-z0-9_]*):(.*)$");
                            if (km.Success && km.Groups[1].Value != "---")
                            {
                                var keyName = km.Groups[1].Value;
                                var sc = GetSchema(elemType);
                                if (sc.TryGetValue(keyName, out var fld))
                                {
                                    var nn = FinalName(fld);
                                    if (nn != keyName)
                                    {
                                        var start = off;
                                        lines[li] = line[..start] + nn + line[(start + keyName.Length)..] + cr;
                                        line = lines[li][..^cr.Length];
                                        changed = true; keysChanged++;
                                    }
                                    // push child type if inline value empty and next line deeper
                                    if (IsCustomSerializable(fld.Type) && NextNonEmptyIndent(lines, li, out var ni, out var nind) && nind > indent + 2)
                                        stack.Add((indent + 2, (INamedTypeSymbol)fld.Type, false, false));
                                }
                                else if (IsObf(keyName))
                                {
                                    unmatchedTotal++;
                                    unmatched[keyName] = unmatched.TryGetValue(keyName, out var c) ? c + 1 : 1;
                                    if (unmatchedEx.Count < 40) unmatchedEx.Add($"{Path.GetRelativePath(assetsRoot, file)}:{li + 1}: {keyName} in {elemType.Name}");
                                }
                            }
                        }
                    }
                    continue;
                }
                var m2 = keyRx.Match(line);
                if (!m2.Success) continue;
                // pop stacks: sibling/parent key at indent <= entry.keyIndent
                while (stack.Count > 1 && indent <= stack[^1].keyIndent) stack.RemoveAt(stack.Count - 1);
                var curType = stack.Count > 0 ? stack[^1].type : null;
                if (curType == null) continue;
                var keyName2 = m2.Groups[2].Value;
                var sc2 = GetSchema(curType);
                if (sc2.TryGetValue(keyName2, out var fld2))
                {
                    var nn = FinalName(fld2);
                    if (nn != keyName2)
                    {
                        var start = indent;
                        lines[li] = line[..start] + nn + line[(start + keyName2.Length)..] + cr;
                        line = lines[li][..^cr.Length];
                        changed = true; keysChanged++;
                    }
                    // decide child type push
                    var ftype = fld2.Type;
                    if (IsListLike(ftype, out var elem2) && elem2 != null && IsCustomSerializable(elem2))
                    {
                        if (NextNonEmptyIndent(lines, li, out _, out var nind) && nind == indent && NextNonEmptyLineTrim(lines, li).StartsWith("-"))
                            stack.Add((indent, (INamedTypeSymbol)elem2, true, false));
                    }
                    else if (IsCustomSerializable(ftype))
                    {
                        if (NextNonEmptyIndent(lines, li, out _, out var nind) && nind > indent)
                            stack.Add((indent, (INamedTypeSymbol)ftype, false, false));
                    }
                }
                else if (IsObf(keyName2))
                {
                    unmatchedTotal++;
                    unmatched[keyName2] = unmatched.TryGetValue(keyName2, out var c) ? c + 1 : 1;
                    if (unmatchedEx.Count < 40) unmatchedEx.Add($"{Path.GetRelativePath(assetsRoot, file)}:{li + 1}: {keyName2} in {curType.Name}");
                }
            }
            if (changed)
            {
                filesChanged++;
                if (write) File.WriteAllText(file, string.Join("\n", lines), new UTF8Encoding(bom));
            }
        }
        Console.WriteLine($"yaml: filesChanged={filesChanged} keysChanged={keysChanged} eci={eciChanged} unmatchedObfKeys={unmatchedTotal} distinct={unmatched.Count}");
        foreach (var kv in unmatched.OrderByDescending(k => k.Value).Take(15)) Console.WriteLine($"  YAMLUNMATCHED {kv.Key} x{kv.Value}");
        foreach (var e in unmatchedEx.Take(25)) Console.WriteLine("  EX " + e);
        if (unmatched.Count > 0) File.WriteAllLines(Path.Combine(Path.GetDirectoryName(assetsRoot) ?? ".", "yaml-unmatched.txt"), unmatchedEx);
    }

    private static bool NextNonEmptyIndent(string[] lines, int li, out int nextIdx, out int indent)
    {
        for (int j = li + 1; j < lines.Length; j++)
        {
            var l = lines[j].TrimEnd('\r');
            if (l.StartsWith("--- ")) break;
            if (l.Trim().Length == 0) continue;
            int i = 0; while (i < l.Length && l[i] == ' ') i++;
            nextIdx = j; indent = i; return true;
        }
        nextIdx = -1; indent = -1; return false;
    }

    private static string NextNonEmptyLineTrim(string[] lines, int li)
    {
        for (int j = li + 1; j < lines.Length; j++)
        {
            var l = lines[j].TrimEnd('\r');
            if (l.StartsWith("--- ")) return "";
            if (l.Trim().Length == 0) continue;
            return l.TrimStart();
        }
        return "";
    }

    private static string ScopeKeyFor(ISymbol s, SyntaxToken tok, SemanticModel model)
    {
        if (s is ITypeSymbol ts)
        {
            if (ts.ContainingType != null) return KeyOf(ts.ContainingType);
            return "NS:" + (ts.ContainingNamespace?.ToDisplayString() ?? "");
        }
        if (s is IParameterSymbol || s is ILocalSymbol || s is IRangeVariableSymbol || s is ITypeParameterSymbol)
        {
            SyntaxNode? n = tok.Parent;
            while (n != null)
            {
                if (n is MethodDeclarationSyntax m) { var ms = model.GetDeclaredSymbol(m); if (ms != null) return KeyOf(ms); }
                if (n is ConstructorDeclarationSyntax c) { var cs = model.GetDeclaredSymbol(c); if (cs != null) return KeyOf(cs); }
                if (n is AccessorDeclarationSyntax a) { var asy = model.GetDeclaredSymbol(a); if (asy != null) return KeyOf(asy); }
                if (n is PropertyDeclarationSyntax p) { var ps = model.GetDeclaredSymbol(p); if (ps != null) return KeyOf(ps); }
                if (n is DelegateDeclarationSyntax d) { var ds = model.GetDeclaredSymbol(d); if (ds != null) return KeyOf(ds); }
                if (n is FieldDeclarationSyntax f) { return "FIELDINIT:" + (f.SpanStart); }
                n = n.Parent;
            }
            if (s is ITypeParameterSymbol tp && tp.ContainingSymbol != null) return KeyOf(tp.ContainingSymbol);
            return "UNK:" + (s.ContainingSymbol != null ? KeyOf(s.ContainingSymbol) : "");
        }
        if (s.ContainingType != null) return KeyOf(s.ContainingType);
        return "NS:" + (s.ContainingNamespace?.ToDisplayString() ?? "");
    }

    private static void DumpNames(Project p, string outPath)
    {
        var syms = new Dictionary<string, (ISymbol sym, string scope)>(StringComparer.Ordinal);
        foreach (var tree in p.Trees)
        {
            var model = p.Compilation.GetSemanticModel(tree);
            foreach (var tok in tree.GetRoot().DescendantTokens())
            {
                if (!tok.IsKind(SyntaxKind.IdentifierToken)) continue;
                var sym = ResolveToken(tok, model);
                if (sym == null) continue;
                var key = KeyOf(sym);
                if (!syms.ContainsKey(key))
                    syms[key] = (sym, ScopeKeyFor(sym, tok, model));
            }
        }
        var sb = new StringBuilder();
        sb.AppendLine("key\tkind\tname\tscope");
        foreach (var kv in syms.OrderBy(k => k.Key, StringComparer.Ordinal))
        {
            sb.Append(Esc(kv.Key)).Append('\t').Append(Esc(kv.Value.sym.Kind.ToString())).Append('\t')
              .Append(Esc(kv.Value.sym.Name)).Append('\t').Append(Esc(kv.Value.scope)).AppendLine();
        }
        File.WriteAllText(outPath, sb.ToString(), new UTF8Encoding(false));
        Console.WriteLine($"names={syms.Count}");
    }

    private static void Check(Project p)
    {
        var diags = p.Compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToList();
        Console.WriteLine($"compileErrors={diags.Count}");
        foreach (var d in diags.Take(30)) Console.WriteLine("  ERR " + d);
        int obfOccs = 0;
        var obfSyms = new HashSet<string>();
        foreach (var tree in p.Trees)
        {
            var model = p.Compilation.GetSemanticModel(tree);
            foreach (var tok in tree.GetRoot().DescendantTokens())
            {
                if (!tok.IsKind(SyntaxKind.IdentifierToken)) continue;
                if (!IsObf(tok.ValueText)) continue;
                obfOccs++;
                var sym = ResolveToken(tok, model);
                obfSyms.Add(tok.ValueText + " => " + (sym?.Kind.ToString() ?? "UNRESOLVED"));
            }
        }
        Console.WriteLine($"remainingObfTokenOccurrences={obfOccs} resolvedSymbols={obfSyms.Count}");
        foreach (var s in obfSyms.Take(20)) Console.WriteLine("  OBF " + s);
    }

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        if (args.Length < 3)
        {
            Console.WriteLine("usage: deobf <projectDir> <rsp> <inventory|rename|check> [args] [--all] [--write] [--assets <dir>]");
            return 2;
        }
        var projectDir = args[0];
        var rsp = args[1];
        var cmd = args[2];
        var p = LoadProject(projectDir, rsp);
        Console.WriteLine($"loaded trees={p.Trees.Count}");
        switch (cmd)
        {
            case "inventory":
                Inventory(p, args.Length > 3 ? args[3] : Path.Combine(projectDir, "inventory.tsv"));
                return 0;
            case "rename":
            {
                string? assets = null;
                for (int i = 0; i < args.Length - 1; i++) if (args[i] == "--assets") assets = args[i + 1];
                Rename(p, args[3], args.Contains("--write"), args.Contains("--all"), assets);
                return 0;
            }
            case "dumpnames":
                DumpNames(p, args.Length > 3 ? args[3] : Path.Combine(projectDir, "names.tsv"));
                return 0;
            case "check":
                Check(p);
                return 0;
            default:
                Console.Error.WriteLine("unknown cmd " + cmd);
                return 2;
        }
    }
}
