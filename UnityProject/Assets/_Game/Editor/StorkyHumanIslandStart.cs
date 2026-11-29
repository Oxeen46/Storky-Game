using Storky.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Storky.EditorTools
{
    // HumanIsland sahnesinde leyleği meydandaki çeşmenin yakınındaki zemine oturtur
    public static class StorkyHumanIslandStart
    {
        [MenuItem("Storky/Dalga 03/HumanIsland başlangıç noktasını meydana taşı")]
        public static void Place()
        {
            Scene scene = EditorSceneManager.OpenScene("Assets/_Game/Scenes/HumanIsland.unity", OpenSceneMode.Single);
            var fountain = GameObject.Find("B_Fountain");
            var storky = GameObject.Find("Storky");
            var marker = GameObject.Find("CheckpointMarker - Başlangıç");
            var thermal = Object.FindFirstObjectByType<Thermal>();
            if (fountain == null || storky == null || marker == null || thermal == null)
            {
                Debug.LogWarning("[Storky] HumanIsland: gerekli nesne bulunamadı.");
                return;
            }

            // Zemini bul
            Vector3 c = fountain.GetComponent<Renderer>().bounds.center;
            Physics.SyncTransforms();
            Vector3 start = default; bool ok = false;
            foreach (Vector3 offset in new[] { new Vector3(9, 0, 0), new Vector3(-9, 0, 0), new Vector3(0, 0, 9), new Vector3(0, 0, -9), new Vector3(14, 0, 14) })
            {
                Vector3 p = c + offset;
                if (Physics.Raycast(new Vector3(p.x, c.y + 120f, p.z), Vector3.down, out RaycastHit hit, 300f, ~0, QueryTriggerInteraction.Ignore) && hit.normal.y > 0.9f)
                { start = hit.point + Vector3.up * 0.06f; ok = true; break; }
            }
            if (!ok) { Debug.LogWarning("[Storky] HumanIsland: zemin bulunamadı."); return; }

            Quaternion rot = Quaternion.LookRotation(Vector3.ProjectOnPlane(c - start, Vector3.up));
            storky.transform.SetPositionAndRotation(start, rot);
            marker.transform.SetPositionAndRotation(start, rot);
            Vector3 tp = start + rot * Vector3.forward * 60f;
            if (Physics.Raycast(new Vector3(tp.x, tp.y + 150f, tp.z), Vector3.down, out RaycastHit th, 400f, ~0, QueryTriggerInteraction.Ignore)) tp = th.point;
            thermal.transform.position = tp;
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[Storky] HumanIsland başlangıç {start}, termik {tp}");
        }
    }
}
