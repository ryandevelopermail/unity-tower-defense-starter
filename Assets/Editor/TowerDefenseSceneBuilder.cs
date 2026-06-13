#if UNITY_EDITOR
using System.IO;
using TowerDefenseStarter;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class TowerDefenseSceneBuilder
{
    [MenuItem("Tools/Tower Defense Starter/Create Starter Scene")]
    public static void CreateStarterScene()
    {
        EnsureFolder("Assets/Art");
        EnsureFolder("Assets/Prefabs");
        EnsureFolder("Assets/Scenes");

        Sprite towerSprite = CreateSprite("Assets/Art/TowerPlaceholder.png", new Color(0.2f, 0.9f, 1f));
        Sprite enemySprite = CreateSprite("Assets/Art/EnemyPlaceholder.png", new Color(1f, 0.25f, 0.25f));
        Sprite projectileSprite = CreateSprite("Assets/Art/ProjectilePlaceholder.png", new Color(1f, 0.9f, 0.2f));

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.orthographic = true;
        camera.orthographicSize = 11f;
        camera.transform.position = new Vector3(0f, 0f, -10f);
        camera.backgroundColor = new Color(0.02f, 0.025f, 0.035f);

        GameObject director = new GameObject("Game Director");
        director.AddComponent<GameDirector>();

        GameObject projectilePrefab = new GameObject("Projectile");
        projectilePrefab.AddComponent<SpriteRenderer>().sprite = projectileSprite;
        projectilePrefab.transform.localScale = Vector3.one * 0.28f;
        CircleCollider2D projectileCollider = projectilePrefab.AddComponent<CircleCollider2D>();
        projectileCollider.isTrigger = true;
        Rigidbody2D projectileBody = projectilePrefab.AddComponent<Rigidbody2D>();
        projectileBody.gravityScale = 0f;
        projectilePrefab.AddComponent<Projectile2D>();
        GameObject savedProjectilePrefab = PrefabUtility.SaveAsPrefabAsset(projectilePrefab, "Assets/Prefabs/Projectile.prefab");
        Object.DestroyImmediate(projectilePrefab);

        GameObject enemyPrefab = new GameObject("Enemy");
        enemyPrefab.AddComponent<SpriteRenderer>().sprite = enemySprite;
        enemyPrefab.transform.localScale = Vector3.one * 0.6f;
        enemyPrefab.AddComponent<CircleCollider2D>();
        Rigidbody2D enemyBody = enemyPrefab.AddComponent<Rigidbody2D>();
        enemyBody.gravityScale = 0f;
        enemyBody.freezeRotation = true;
        enemyPrefab.AddComponent<EnemyMover>();
        GameObject savedEnemyPrefab = PrefabUtility.SaveAsPrefabAsset(enemyPrefab, "Assets/Prefabs/Enemy.prefab");
        Object.DestroyImmediate(enemyPrefab);

        GameObject tower = new GameObject("Central Tower");
        tower.AddComponent<SpriteRenderer>().sprite = towerSprite;
        tower.transform.localScale = Vector3.one * 1.3f;
        tower.AddComponent<CircleCollider2D>();
        tower.AddComponent<TowerHealth>();
        TowerWeapon towerWeapon = tower.AddComponent<TowerWeapon>();
        SerializedObject weaponObject = new SerializedObject(towerWeapon);
        weaponObject.FindProperty("projectilePrefab").objectReferenceValue = savedProjectilePrefab.GetComponent<Projectile2D>();
        weaponObject.ApplyModifiedPropertiesWithoutUndo();

        GameObject spawner = new GameObject("Wave Spawner");
        WaveSpawner waveSpawner = spawner.AddComponent<WaveSpawner>();
        SerializedObject spawnerObject = new SerializedObject(waveSpawner);
        spawnerObject.FindProperty("enemyPrefab").objectReferenceValue = savedEnemyPrefab.GetComponent<EnemyMover>();
        spawnerObject.FindProperty("target").objectReferenceValue = tower.transform;
        spawnerObject.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), "Assets/Scenes/Main.unity");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Starter scene created at Assets/Scenes/Main.unity. Press Play to test the loop.");
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
        {
            return;
        }

        string parent = Path.GetDirectoryName(path)?.Replace("\\", "/") ?? "Assets";
        string name = Path.GetFileName(path);
        AssetDatabase.CreateFolder(parent, name);
    }

    private static Sprite CreateSprite(string assetPath, Color color)
    {
        const int size = 32;
        Texture2D texture = new Texture2D(size, size);
        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float radius = size * 0.42f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                texture.SetPixel(x, y, distance <= radius ? color : Color.clear);
            }
        }

        texture.Apply();
        File.WriteAllBytes(assetPath, texture.EncodeToPNG());
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = 32f;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }
}
#endif
