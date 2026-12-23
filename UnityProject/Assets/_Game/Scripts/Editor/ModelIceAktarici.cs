using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Storky.Editor
{
    // Statik modellerin (arazi, bina, dogal, dekor) standart ice aktarma ayarlarini kurar
    // ve _Carpisma mesh'lerini collider'a cevirir. Karakterler klasoru kapsam disidir.
    public class ModelIceAktarici : AssetPostprocessor
    {
        // Yollar
        const string statikOnek = "Assets/_Game/Models/";
        const string haricOnek = "Assets/_Game/Models/Karakterler/";
        // uzak vekiller: Mesh LOD, collider ve materyal yok (UzakVekilKurucu materyali sahnede atar)
        const string vekilOnek = "Assets/_Game/Models/Vekil/";

        // Adlandirma
        const string carpismaSonEki = "_Carpisma";
        const string nehirOnEki = "Nehir_";
        const string bulutOnEki = "Bulut";
        const string araziOnEki = "Arazi_";
        const string yolOnEki = "Yol_";
        const string kayalikOnEki = "Arazi_Kayalik";

        // Materyal yollari
        const string dunyaMateryalYolu = "Assets/_Game/Materials/Dunya.mat";
        const string suMateryalYolu = "Assets/_Game/Materials/Su.mat";
        const string bulutMateryalYolu = "Assets/_Game/Materials/Bulut.mat";
        const string araziMateryalYolu = "Assets/_Game/Materials/Arazi.mat";
        const string cimMateryalYolu = "Assets/_Game/Materials/Cim.mat";

        // Ayar degerleri
        // MODEL_STANDARDI bolum 11: Unity Bake Axis Conversion acik; Blender tarafinda da bake_space_transform acik (ikisi birlikte dogru sonuc verir, Oturum 11 denemesi).
        const bool eksenDonusumuPisir = true;
        const bool meshLodUret = true;

        // Surum: ayarlar degisince artirilir, modeller yeniden ice aktarilir
        const uint surum = 5;

        // Katmanlar
        const int suKatmani = 4; // Water

        public override uint GetVersion()
        {
            return surum;
        }

        // Kapsam kontrolu
        bool VekilMi() => assetPath.StartsWith(vekilOnek) || assetPath.StartsWith(SadeHal.klasor);

        bool StatikModelMi()
        {
            return assetPath.StartsWith(statikOnek) && !assetPath.StartsWith(haricOnek);
        }

        // Ice aktarma ayarlari
        void OnPreprocessModel()
        {
            if (!StatikModelMi()) return;

            ModelImporter importer = (ModelImporter)assetImporter;

            if (VekilMi())
            {
                importer.meshCompression = ModelImporterMeshCompression.Off;
                importer.isReadable = false;
                // OBJ normalsiz gelir (dosya kuculur); duz golgeli (faset) normal burada hesaplanir
                importer.importNormals = ModelImporterNormals.Calculate;
                importer.normalSmoothingAngle = 0f;
                importer.importTangents = ModelImporterTangents.None;
                importer.importBlendShapes = false;
                importer.importCameras = false;
                importer.importLights = false;
                importer.importVisibility = false;
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                importer.generateSecondaryUV = false;
                importer.animationType = ModelImporterAnimationType.None;
                importer.importAnimation = false;
                importer.bakeAxisConversion = false;   // OBJ zaten Unity yonunde yazilir; acikken 180 derece doner
                importer.generateMeshLods = false;
                return;
            }

            importer.meshCompression = ModelImporterMeshCompression.Off;
            // arazi: çim yerleri oyun sırasında mesh’ten okunur (Oturum 28)
            string dosyaAdi = System.IO.Path.GetFileName(assetPath);
            importer.isReadable = dosyaAdi.StartsWith(araziOnEki) && !dosyaAdi.StartsWith(kayalikOnEki);
            importer.importNormals = ModelImporterNormals.Import;
            importer.importTangents = ModelImporterTangents.None;
            importer.importBlendShapes = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importVisibility = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.generateSecondaryUV = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.importAnimation = false;
            importer.bakeAxisConversion = eksenDonusumuPisir;

            // Unity 6.2+ Mesh LOD uretimi
            // bulutlarda kapalı: üçgen sayısı zaten çok az, uzakta silüet bozulmasın (Oturum 16)
            bool bulut = System.IO.Path.GetFileName(assetPath).StartsWith(bulutOnEki);
            // buğday bloğunda kapalı: sadeleşince başaklar yitip tarla düz levhaya dönüyor; blok zaten 1.300 üçgen (Oturum 37)
            bool bugday = System.IO.Path.GetFileName(assetPath).StartsWith("TarlaBugday");
            importer.generateMeshLods = meshLodUret && !bulut && !bugday;

            // Materyal sonradan olusturulur veya degisirse model yeniden ice aktarilsin
            context.DependsOnSourceAsset(dunyaMateryalYolu);
            context.DependsOnSourceAsset(suMateryalYolu);
            context.DependsOnSourceAsset(bulutMateryalYolu);
            context.DependsOnSourceAsset(araziMateryalYolu);
            context.DependsOnSourceAsset(cimMateryalYolu);
        }

        // Ice aktarma sonrasi duzenleme
        void OnPostprocessModel(GameObject kok)
        {
            if (!StatikModelMi()) return;
            if (VekilMi()) return; // vekil: collider ve materyal ataması yok

            Material dunyaMateryali = AssetDatabase.LoadAssetAtPath<Material>(dunyaMateryalYolu);
            Material suMateryali = AssetDatabase.LoadAssetAtPath<Material>(suMateryalYolu);
            Material bulutMateryali = AssetDatabase.LoadAssetAtPath<Material>(bulutMateryalYolu);
            Material araziMateryali = AssetDatabase.LoadAssetAtPath<Material>(araziMateryalYolu);
            Material cimMateryali = AssetDatabase.LoadAssetAtPath<Material>(cimMateryalYolu);

            Transform[] hepsi = kok.GetComponentsInChildren<Transform>(true);
            foreach (Transform t in hepsi)
            {
                if (t.name.EndsWith(carpismaSonEki))
                {
                    CarpismayaCevir(t.gameObject);
                    continue;
                }

                MeshRenderer renderer = t.GetComponent<MeshRenderer>();
                if (renderer == null) continue;

                // cam yüzeyler: panel içindeki yer uv'ye işlenir (Dunya.shader cam görünüşü)
                MeshFilter camFiltre = t.GetComponent<MeshFilter>();
                if (camFiltre != null) CamUv.Isle(camFiltre.sharedMesh);

                if (t.name.StartsWith(nehirOnEki))
                {
                    if (suMateryali != null)
                    {
                        MateryalAta(renderer, suMateryali);
                        renderer.shadowCastingMode = ShadowCastingMode.Off;
                    }
                    // nehir yüzeyi Water katmanında çarpışır; leylek bunu su sayar
                    t.gameObject.layer = suKatmani;
                    MeshFilter nehirFiltre = t.GetComponent<MeshFilter>();
                    if (nehirFiltre != null && nehirFiltre.sharedMesh != null)
                    {
                        MeshCollider nehirCollider = t.GetComponent<MeshCollider>();
                        if (nehirCollider == null) nehirCollider = t.gameObject.AddComponent<MeshCollider>();
                        nehirCollider.sharedMesh = nehirFiltre.sharedMesh;
                    }
                }
                else if (t.name.StartsWith(bulutOnEki))
                {
                    // bulutlar gölge düşürmez (MODEL_STANDARDI bölüm 9)
                    if (bulutMateryali != null) MateryalAta(renderer, bulutMateryali);
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                    renderer.receiveShadows = false;
                }
                else if ((t.name.StartsWith(araziOnEki) || t.name.StartsWith(yolOnEki)) && araziMateryali != null)
                {
                    // arazi ve yol: zemin dokulu materyal; yolda ayak batmasın diye çarpışma, arazide çim (kayalık hariç)
                    MateryalAta(renderer, araziMateryali);
                    MeshFilter filtre = t.GetComponent<MeshFilter>();
                    if (t.name.StartsWith(yolOnEki) && filtre != null && filtre.sharedMesh != null)
                    {
                        MeshCollider yolCollider = t.GetComponent<MeshCollider>();
                        if (yolCollider == null) yolCollider = t.gameObject.AddComponent<MeshCollider>();
                        yolCollider.sharedMesh = filtre.sharedMesh;
                    }
                    if (t.name.StartsWith(araziOnEki) && !t.name.StartsWith(kayalikOnEki) && cimMateryali != null)
                    {
                        CimCizici cim = t.GetComponent<CimCizici>();
                        if (cim == null) cim = t.gameObject.AddComponent<CimCizici>();
                        cim.materyal = cimMateryali;
                    }
                }
                else if (dunyaMateryali != null)
                {
                    MateryalAta(renderer, dunyaMateryali);
                }
            }
        }

        // Yardimcilar
        static void CarpismayaCevir(GameObject nesne)
        {
            MeshFilter filtre = nesne.GetComponent<MeshFilter>();
            if (filtre == null || filtre.sharedMesh == null) return;

            MeshCollider collider = nesne.GetComponent<MeshCollider>();
            if (collider == null) collider = nesne.AddComponent<MeshCollider>();
            collider.sharedMesh = filtre.sharedMesh;

            MeshRenderer renderer = nesne.GetComponent<MeshRenderer>();
            if (renderer != null) Object.DestroyImmediate(renderer);
            Object.DestroyImmediate(filtre);
        }

        static void MateryalAta(MeshRenderer renderer, Material materyal)
        {
            int slotSayisi = renderer.sharedMaterials.Length;
            if (slotSayisi < 1) slotSayisi = 1;

            Material[] yeni = new Material[slotSayisi];
            for (int i = 0; i < slotSayisi; i++) yeni[i] = materyal;
            renderer.sharedMaterials = yeni;
        }
    }
}
