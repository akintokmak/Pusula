using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

public static class VIkon
{
    const string K = "Assets/UI/Ikon/";
    static Texture2D Yukle(string ad)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(K + ad);
        imp.textureType = TextureImporterType.Default; imp.mipmapEnabled = false; imp.npotScale = TextureImporterNPOTScale.None;
        imp.alphaIsTransparency = true; imp.textureCompression = TextureImporterCompression.Uncompressed; imp.maxTextureSize = 1024; imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(K + ad);
    }
    public static string Kur()
    {
        var ikon = Yukle("Pusula_Ikon.png"); var on = Yukle("Pusula_Ikon_On.png"); var arka = Yukle("Pusula_Ikon_Arka.png"); Yukle("Pusula_Logo.png");
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { ikon }, IconKind.Any);   // varsayılan ikon
        var sb = new System.Text.StringBuilder();
        foreach (var tur in new[] { AndroidPlatformIconKind.Legacy, AndroidPlatformIconKind.Round, AndroidPlatformIconKind.Adaptive })
        {
            var ik = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, tur);
            foreach (var i in ik) { if (tur == AndroidPlatformIconKind.Adaptive) i.SetTextures(arka, on); else i.SetTexture(ikon); }
            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, tur, ik);
            sb.Append($"{tur}:{ik.Length} ");
        }
        AssetDatabase.SaveAssets();
        return "ikon kuruldu " + sb + "varsayilan=" + PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Any)[0]?.name;
    }
}
