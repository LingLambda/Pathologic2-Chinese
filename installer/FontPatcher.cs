using AssetsTools.NET;
using AssetsTools.NET.Extra;

namespace P2CN.Installer;

/// <summary>
/// 给 sharedassets0.assets 加入中文字体：
/// 新建两个动态 Font（黑体/宋体），挂到每个原有 Font 的 m_FallbackFonts 上；
/// 唯一的 TMP 字体（NotoSans-Condensed SDF，用于手柄提示）把源字体换成中文黑体并开启多图集。
/// </summary>
internal static class FontPatcher
{
    private const string AssetsName = "sharedassets0.assets";
    private const string BackupSuffix = ".p2cn-backup";
    private const string SansName = "P2CN Noto Sans SC";
    private const string SerifName = "P2CN Noto Serif SC";
    private const string SansFile = "NotoSansSC-Regular.otf";
    private const string SerifFile = "NotoSerifSC-Regular.otf";
    private const string TmpFontName = "NotoSans-Condensed SDF";

    /// <summary>原有字体中衬线体的名称前缀，其余按无衬线处理。</summary>
    private static readonly string[] SerifPrefixes = ["Vollkorn", "Gentium", "LiberationSerif"];

    public static void Install(string game, string fontDir)
    {
        var data = Path.Combine(game, "Pathologic_Data");
        var target = Path.Combine(data, AssetsName);
        var backup = target + BackupSuffix;
        var sans = File.ReadAllBytes(Path.Combine(fontDir, SansFile));
        var serif = File.ReadAllBytes(Path.Combine(fontDir, SerifFile));

        if (IsPatched(target))
        {
            if (!File.Exists(backup))
                throw new InvalidOperationException($"{AssetsName} 已被修补但找不到备份 {backup}，请在 Steam 中验证游戏文件完整性后重试。");
            Console.WriteLine("  检测到已安装，将基于备份重新修补。");
        }
        else
        {
            File.Copy(target, backup, overwrite: true);
            Console.WriteLine($"  已备份原文件：{Path.GetFileName(backup)}");
        }

        var temp = target + ".p2cn-tmp";
        var manager = CreateManager(data);
        try
        {
            var inst = manager.LoadAssetsFile(backup, loadDeps: true);
            manager.LoadClassDatabaseFromPackage(inst.file.Metadata.UnityVersion);
            Patch(manager, inst, sans, serif);
            using (var writer = new AssetsFileWriter(temp))
                inst.file.Write(writer);
        }
        finally
        {
            manager.UnloadAll(true);
        }
        File.Move(temp, target, overwrite: true);
    }

    public static void Uninstall(string game)
    {
        var target = Path.Combine(game, "Pathologic_Data", AssetsName);
        var backup = target + BackupSuffix;
        if (IsPatched(target) && File.Exists(backup))
        {
            File.Move(backup, target, overwrite: true);
            Console.WriteLine($"  已从备份还原 {AssetsName}");
            return;
        }
        if (File.Exists(backup))
            File.Delete(backup); // 游戏已更新/验证过，当前文件即原版，备份作废
        Console.WriteLine($"  {AssetsName} 未被修补，无需还原");
    }

    private static AssetsManager CreateManager(string dataDir)
    {
        var manager = new AssetsManager
        {
            MonoTempGenerator = new MonoCecilTempGenerator(Path.Combine(dataDir, "Managed")),
        };
        using var tpk = typeof(FontPatcher).Assembly.GetManifestResourceStream("classdata.tpk")
            ?? throw new InvalidOperationException("程序内缺少 classdata.tpk");
        manager.LoadClassPackage(tpk);
        return manager;
    }

    private static bool IsPatched(string path)
    {
        var manager = CreateManager(Path.GetDirectoryName(path)!);
        try
        {
            var inst = manager.LoadAssetsFile(path, loadDeps: false);
            manager.LoadClassDatabaseFromPackage(inst.file.Metadata.UnityVersion);
            return inst.file.GetAssetsOfType(AssetClassID.Font)
                .Any(info => manager.GetBaseField(inst, info)["m_Name"].AsString is SansName or SerifName);
        }
        finally
        {
            manager.UnloadAll(true);
        }
    }

    private static void Patch(AssetsManager manager, AssetsFileInstance inst, byte[] sans, byte[] serif)
    {
        var file = inst.file;
        var fonts = file.GetAssetsOfType(AssetClassID.Font)
            .Select(info => (info, field: ReadFont(manager, inst, info)))
            .ToList();
        if (fonts.Count == 0)
            throw new InvalidOperationException($"{AssetsName} 中没有找到字体，游戏版本可能不受支持。");

        var nextId = file.AssetInfos.Max(i => i.PathId) + 1;
        var template = fonts[0];
        var sansId = AddFont(manager, inst, template.info, SansName, "Noto Sans SC", sans, ref nextId);
        var serifId = AddFont(manager, inst, template.info, SerifName, "Noto Serif SC", serif, ref nextId);

        foreach (var (info, field) in fonts)
        {
            var name = field["m_Name"].AsString;
            var isSerif = SerifPrefixes.Any(p => name.StartsWith(p, StringComparison.OrdinalIgnoreCase));
            var fallbacks = field["m_FallbackFonts.Array"];
            var entry = ValueBuilder.DefaultValueFieldFromArrayTemplate(fallbacks);
            entry["m_FileID"].AsInt = 0;
            entry["m_PathID"].AsLong = isSerif ? serifId : sansId;
            fallbacks.Children.Add(entry);
            info.SetNewData(field);
            Console.WriteLine($"  {name} → {(isSerif ? "思源宋体" : "思源黑体")}");
        }

        foreach (var info in file.GetAssetsOfType(AssetClassID.MonoBehaviour))
        {
            var field = manager.GetBaseField(inst, info, AssetReadFlags.SkipMonoBehaviourFields);
            if (field["m_Name"].AsString != TmpFontName)
                continue;
            field = manager.GetBaseField(inst, info);
            field["m_SourceFontFile.m_FileID"].AsInt = 0;
            field["m_SourceFontFile.m_PathID"].AsLong = sansId;
            field["m_IsMultiAtlasTexturesEnabled"].AsBool = true;
            info.SetNewData(field);
            Console.WriteLine($"  {TmpFontName}（TextMeshPro）→ 思源黑体");
        }
    }

    /// <summary>
    /// 读取 Font。m_FontData 是 vector&lt;char&gt;，AssetsTools 默认会把每个字节读成一个子字段（且无法整体替换），
    /// 这里把它的模板改成字节数组。
    /// </summary>
    private static AssetTypeValueField ReadFont(AssetsManager manager, AssetsFileInstance inst, AssetFileInfo info)
    {
        var template = manager.GetTemplateBaseField(inst, info);
        template["m_FontData"]["Array"].ValueType = AssetValueType.ByteArray;
        return template.MakeValue(inst.file.Reader, info.GetAbsoluteByteOffset(inst.file));
    }

    /// <summary>以现有字体为模板，复制出“字体 + 默认材质 + 字体贴图”三件套，并换入新的字体数据。</summary>
    private static long AddFont(AssetsManager manager, AssetsFileInstance inst, AssetFileInfo templateInfo,
        string name, string familyName, byte[] fontData, ref long nextId)
    {
        var font = ReadFont(manager, inst, templateInfo);
        var material = manager.GetExtAsset(inst, font["m_DefaultMaterial"]);
        var texture = manager.GetExtAsset(inst, font["m_Texture"]);
        long fontId = nextId++, materialId = nextId++, textureId = nextId++;

        texture.baseField["m_Name"].AsString = name;
        Add(inst, textureId, texture.info, texture.baseField);

        material.baseField["m_Name"].AsString = name;
        foreach (var env in material.baseField["m_SavedProperties.m_TexEnvs.Array"].Children)
        {
            var tex = env["second.m_Texture"];
            if (tex["m_PathID"].AsLong == texture.info.PathId)
                tex["m_PathID"].AsLong = textureId;
        }
        Add(inst, materialId, material.info, material.baseField);

        font["m_Name"].AsString = name;
        font["m_DefaultMaterial.m_PathID"].AsLong = materialId;
        font["m_Texture.m_PathID"].AsLong = textureId;
        font["m_FontData.Array"].AsByteArray = fontData;
        font["m_KerningValues.Array"].Children.Clear();
        font["m_CharacterRects.Array"].Children.Clear();
        font["m_FallbackFonts.Array"].Children.Clear();
        var names = font["m_FontNames.Array"];
        names.Children.Clear();
        var familyEntry = ValueBuilder.DefaultValueFieldFromArrayTemplate(names);
        familyEntry.AsString = familyName;
        names.Children.Add(familyEntry);
        Add(inst, fontId, templateInfo, font);
        return fontId;
    }

    private static void Add(AssetsFileInstance inst, long pathId, AssetFileInfo like, AssetTypeValueField field)
    {
        var info = AssetFileInfo.Create(inst.file, pathId, like.TypeId, like.GetScriptIndex(inst.file));
        info.SetNewData(field);
        inst.file.Metadata.AddAssetInfo(info);
    }
}
