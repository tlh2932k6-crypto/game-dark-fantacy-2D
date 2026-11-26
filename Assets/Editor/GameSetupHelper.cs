using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Tự động thiết lập toàn bộ Model/Sprite, Prefabs, Bản đồ 2D hoàn chỉnh (4 khu vực) và UI.
/// Tự động kích hoạt ngay khi Unity nạp Script hoặc bấm Menu:
/// "Tools -> Tự Động Tạo Game Mẫu (Setup Complete Game)"
/// </summary>
[InitializeOnLoad]
public class GameSetupHelper : EditorWindow
{
    private const string AUTO_SETUP_KEY = "Unity2D_Optimized_V11_Done";

    static GameSetupHelper()
    {
        EditorApplication.delayCall += AutoRunIfNeeded;
    }

    private static void AutoRunIfNeeded()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
            return;

        bool sceneExists = File.Exists("Assets/Scenes/MainGame.unity");
        bool playerPrefabExists = File.Exists("Assets/Prefabs/Player.prefab");
        bool alreadyDoneThisSession = SessionState.GetBool(AUTO_SETUP_KEY, false);

        if (!sceneExists || !playerPrefabExists || !alreadyDoneThisSession)
        {
            if (BuildGameAndMap(false))
            {
                SessionState.SetBool(AUTO_SETUP_KEY, true);
            }
        }
    }

    [MenuItem("Tools/Tự Động Tạo Game Mẫu (Setup Complete Game)")]
    public static void SetupCompleteGame()
    {
        if (BuildGameAndMap(true))
        {
            SessionState.SetBool(AUTO_SETUP_KEY, true);
        }
    }

    private static Sprite LoadSpriteSafe(string path, int ppu = 48)
    {
        if (!File.Exists(path)) return null;
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti != null)
        {
            bool changed = false;
            if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; changed = true; }
            if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; changed = true; }
            if (Mathf.Abs(ti.spritePixelsPerUnit - ppu) > 0.1f) { ti.spritePixelsPerUnit = ppu; changed = true; }
            if (ti.filterMode != FilterMode.Point) { ti.filterMode = FilterMode.Point; changed = true; }
            if (ti.textureCompression != TextureImporterCompression.Compressed) { ti.textureCompression = TextureImporterCompression.Compressed; changed = true; }
            if (!ti.alphaIsTransparency) { ti.alphaIsTransparency = true; changed = true; }
            TextureImporterSettings tis = new TextureImporterSettings();
            ti.ReadTextureSettings(tis);
            if (tis.spriteMeshType != SpriteMeshType.FullRect)
            {
                tis.spriteMeshType = SpriteMeshType.FullRect;
                ti.SetTextureSettings(tis);
                changed = true;
            }
            if (changed)
            {
                ti.SaveAndReimport();
            }
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    public static bool BuildGameAndMap(bool showDialog)
    {
        Debug.Log("<color=cyan>=== BẮT ĐẦU TẠO BẢN ĐỒ 2D VÀ CẬP NHẬT MODEL NHÂN VẬT MỚI ===</color>");

        EnsureTagsAndLayers();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");

        // 1. Load toàn bộ Sprites từ Sheet Hiệp Sĩ Hắc Ám (Dark Knight) - Tái sử dụng Sprite trùng lặp để tối ưu dung lượng
        int knightPpu = 58;
        Sprite sprWhiteBar = EnsureWhitePixelSprite();
        Sprite sprPlayer = LoadSpriteSafe("Assets/Sprites/Characters/Player.png", knightPpu);
        Sprite sprIdleDown = LoadSpriteSafe("Assets/Sprites/Characters/Player_Idle_Down.png", knightPpu);
        Sprite sprIdleRight = sprPlayer;
        Sprite sprIdleUp = LoadSpriteSafe("Assets/Sprites/Characters/Player_Idle_Up.png", knightPpu);
        Sprite sprIdleLeft = LoadSpriteSafe("Assets/Sprites/Characters/Player_Idle_Left.png", knightPpu);
        Sprite sprHurt = LoadSpriteSafe("Assets/Sprites/Characters/Player_Hurt.png", knightPpu);
        Sprite sprDead = LoadSpriteSafe("Assets/Sprites/Characters/Player_Dead.png", knightPpu);

        Sprite[] playerIdleSprites = new Sprite[] { sprPlayer, sprIdleDown };
        Sprite[] playerWalkSprites = new Sprite[] {
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Walk_0.png", knightPpu),
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Walk_1.png", knightPpu),
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Walk_2.png", knightPpu),
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Walk_3.png", knightPpu)
        };
        Sprite[] playerAttackSprites = new Sprite[] {
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Attack_0.png", knightPpu),
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Attack_1.png", knightPpu),
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Attack_2.png", knightPpu),
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Attack_3.png", knightPpu),
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Attack_4.png", knightPpu)
        };
        Sprite[] playerAttackUpSprites = new Sprite[] {
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Attack_Up_0.png", knightPpu),
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Attack_Up_1.png", knightPpu),
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Attack_Up_2.png", knightPpu)
        };
        Sprite[] playerAttackDownSprites = new Sprite[] {
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Attack_Down_0.png", knightPpu),
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Attack_Down_1.png", knightPpu),
            LoadSpriteSafe("Assets/Sprites/Characters/Player_Attack_Down_2.png", knightPpu)
        };
        Sprite sprSlash = LoadSpriteSafe("Assets/Sprites/Characters/SlashEffect.png", 48);
        Sprite sprSlime = LoadSpriteSafe("Assets/Sprites/Enemies/Enemy_Slime.png", 48);
        Sprite sprGoblin = LoadSpriteSafe("Assets/Sprites/Enemies/Enemy_Goblin.png", 48);

        // Load toàn bộ Sprites của Boss Vua Bộ Xương (Skeleton King) - Tái sử dụng Sprite trùng lặp
        int bossPpu = 54;
        Sprite sprBoss = LoadSpriteSafe("Assets/Sprites/Enemies/Boss_Demon.png", bossPpu);
        Sprite sprBossIdleDown = sprBoss;
        Sprite sprBossIdleRight = LoadSpriteSafe("Assets/Sprites/Enemies/Boss_Idle_Right.png", bossPpu);
        Sprite sprBossIdleUp = LoadSpriteSafe("Assets/Sprites/Enemies/Boss_Idle_Up.png", bossPpu);
        Sprite sprBossIdleLeft = LoadSpriteSafe("Assets/Sprites/Enemies/Boss_Idle_Left.png", bossPpu);
        Sprite sprBossHurt = LoadSpriteSafe("Assets/Sprites/Enemies/Boss_Hurt.png", bossPpu);
        Sprite sprBossDead = LoadSpriteSafe("Assets/Sprites/Enemies/Boss_Dead.png", bossPpu);
        Sprite[] bossIdleSprites = new Sprite[] {
            LoadSpriteSafe("Assets/Sprites/Enemies/Boss_Idle_0.png", bossPpu),
            sprBoss
        };
        Sprite[] bossWalkSprites = new Sprite[] {
            LoadSpriteSafe("Assets/Sprites/Enemies/Boss_Walk_0.png", bossPpu),
            LoadSpriteSafe("Assets/Sprites/Enemies/Boss_Walk_1.png", bossPpu),
            LoadSpriteSafe("Assets/Sprites/Enemies/Boss_Walk_2.png", bossPpu)
        };
        Sprite[] bossAttackSprites = new Sprite[] {
            LoadSpriteSafe("Assets/Sprites/Enemies/Boss_Attack_0.png", bossPpu),
            LoadSpriteSafe("Assets/Sprites/Enemies/Boss_Attack_1.png", bossPpu),
            LoadSpriteSafe("Assets/Sprites/Enemies/Boss_Attack_2.png", bossPpu)
        };

        Sprite sprPotion = LoadSpriteSafe("Assets/Sprites/Items/HealthPotion.png", 64);
        Sprite sprTree = LoadSpriteSafe("Assets/Sprites/Environment/Tree.png", 40);
        Sprite sprRock = LoadSpriteSafe("Assets/Sprites/Environment/Rock.png", 48);
        Sprite sprBush = LoadSpriteSafe("Assets/Sprites/Environment/Bush.png", 48);
        Sprite sprChest = LoadSpriteSafe("Assets/Sprites/Items/Chest.png", 48);

        Sprite sprGrass = LoadSpriteSafe("Assets/Sprites/Environment/Tile_Grass.png", 32);
        Sprite sprGrassFlower = LoadSpriteSafe("Assets/Sprites/Environment/Tile_Grass_Flower.png", 32);
        Sprite sprStone = LoadSpriteSafe("Assets/Sprites/Environment/Tile_Stone.png", 32);
        Sprite sprWater = LoadSpriteSafe("Assets/Sprites/Environment/Tile_Water.png", 32);
        Sprite sprBridge = LoadSpriteSafe("Assets/Sprites/Environment/Tile_Bridge.png", 32);
        Sprite sprArena = LoadSpriteSafe("Assets/Sprites/Environment/Tile_Arena.png", 32);
        Sprite sprWall = LoadSpriteSafe("Assets/Sprites/Environment/Tile_Wall.png", 64);

        if (sprPlayer == null || sprGrass == null)
        {
            Debug.LogWarning("Đang chờ Unity import Sprites, sẽ thử lại...");
            return false;
        }

        // 2. Tạo Prefabs với Model Hiệp Sĩ Hắc Ám mới, Thanh máu + Level trên đầu và Hoạt ảnh
        GameObject slashPrefab = CreateSlashEffectPrefab(sprSlash);
        GameObject potionPrefab = CreateHealthPotionPrefab(sprPotion);
        GameObject playerPrefab = CreatePlayerPrefab(
            sprPlayer, null, sprWhiteBar,
            sprIdleDown, sprIdleRight, sprIdleUp, sprIdleLeft,
            playerIdleSprites, playerWalkSprites, playerAttackSprites,
            sprHurt, sprDead,
            playerAttackUpSprites, playerAttackDownSprites
        );
        GameObject slimePrefab = CreateEnemyPrefab("Enemy_Slime", sprSlime, 45, 100, 100, 1, 2.4f, 12, potionPrefab, false, sprWhiteBar);
        GameObject goblinPrefab = CreateEnemyPrefab("Enemy_Goblin", sprGoblin, 65, 150, 140, 2, 2.9f, 18, potionPrefab, false, sprWhiteBar);
        GameObject bossPrefab = CreateBossPrefab(
            sprBoss, potionPrefab, sprWhiteBar,
            sprBossIdleDown, sprBossIdleRight, sprBossIdleUp, sprBossIdleLeft,
            bossIdleSprites, bossWalkSprites, bossAttackSprites,
            sprBossHurt, sprBossDead
        );

        GameObject treePrefab = CreateEnvironmentPrefab("Tree", sprTree, new Vector2(0.55f, 0.35f), new Vector2(0, -0.65f), 3);
        GameObject rockPrefab = CreateEnvironmentPrefab("Rock", sprRock, new Vector2(0.75f, 0.55f), new Vector2(0, -0.15f), 2);
        GameObject bushPrefab = CreateEnvironmentPrefab("Bush", sprBush, new Vector2(0.65f, 0.45f), new Vector2(0, -0.15f), 2);
        GameObject chestPrefab = CreateEnvironmentPrefab("Chest", sprChest, new Vector2(0.75f, 0.55f), new Vector2(0, -0.1f), 2);

        // 3. Tạo Scene Bản đồ 2D Mới
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ==================== XÂY DỰNG BẢN ĐỒ 2D (4 KHU VỰC) ====================
        GameObject mapRoot = new GameObject("2D_World_Map");

        GameObject groundRoot = new GameObject("Ground_Tiles");
        groundRoot.transform.parent = mapRoot.transform;

        int halfW = 18; // X từ -18 đến +18 (rộng 36 đơn vị)
        int minY = -18; // Y từ -18 đến +24 (dài 42 đơn vị)
        int maxY = 24;

        // Sử dụng SpriteDrawMode.Tiled để gộp 418 mảnh đất thành 7 lớp nền siêu nhẹ (giảm 90% dung lượng file Scene!)
        CreateTiledGround(groundRoot.transform, "Base_Grass_Field", new Vector3(0f, 3f, 0f), new Vector2(38f, 44f), sprGrass, -11);
        CreateTiledGround(groundRoot.transform, "Boss_Arena_Floor", new Vector3(0f, 17f, 0f), new Vector2(30f, 16f), sprArena != null ? sprArena : sprStone, -10);
        CreateTiledGround(groundRoot.transform, "River_Water_West", new Vector3(-11f, 7f, 0f), new Vector2(16f, 4f), sprWater != null ? sprWater : sprGrass, -10);
        CreateTiledGround(groundRoot.transform, "River_Water_East", new Vector3(11f, 7f, 0f), new Vector2(16f, 4f), sprWater != null ? sprWater : sprGrass, -10);
        CreateTiledGround(groundRoot.transform, "Wooden_Bridge", new Vector3(0f, 7f, 0f), new Vector2(6f, 4f), sprBridge != null ? sprBridge : sprStone, -9);
        CreateTiledGround(groundRoot.transform, "Main_Stone_Road", new Vector3(0f, -2.5f, 0f), new Vector2(6f, 23f), sprStone, -9);
        CreateTiledGround(groundRoot.transform, "Forest_Cross_Path", new Vector3(0f, -1f, 0f), new Vector2(22f, 4f), sprStone, -9);

        if (sprGrassFlower != null)
        {
            Vector3[] flowerSpots = new Vector3[] {
                new Vector3(-10, -14, 0), new Vector3(10, -14, 0),
                new Vector3(-14, -8, 0), new Vector3(14, -8, 0),
                new Vector3(-8, -6, 0), new Vector3(8, -6, 0),
                new Vector3(-14, 0, 0), new Vector3(14, 0, 0),
                new Vector3(-8, 4, 0), new Vector3(8, 4, 0)
            };
            foreach (Vector3 fp in flowerSpots)
            {
                CreateTiledGround(groundRoot.transform, "Flower_Patch", fp, new Vector2(2f, 2f), sprGrassFlower, -10);
            }
        }

        // Collider chặn nước sông hai bên cầu (để nhân vật phải đi qua cầu gỗ)
        GameObject riverColliders = new GameObject("River_Colliders");
        riverColliders.transform.parent = mapRoot.transform;
        CreateInvisibleBarrier(riverColliders.transform, new Vector3(-11f, 7f, 0), new Vector2(15f, 3.2f));
        CreateInvisibleBarrier(riverColliders.transform, new Vector3(11f, 7f, 0), new Vector2(15f, 3.2f));

        // Tường Đá Bao Quanh Bản Đồ (Perimeter Walls)
        GameObject wallsRoot = new GameObject("Perimeter_Walls");
        wallsRoot.transform.parent = mapRoot.transform;
        float totalW = (halfW * 2) + 4;
        float totalH = (maxY - minY) + 4;
        float centerY = (minY + maxY) / 2f;

        CreateWallLine(wallsRoot.transform, new Vector3(0, maxY + 1.5f, 0), new Vector2(totalW, 1.5f), sprWall);
        CreateWallLine(wallsRoot.transform, new Vector3(0, minY - 1.5f, 0), new Vector2(totalW, 1.5f), sprWall);
        CreateWallLine(wallsRoot.transform, new Vector3(-halfW - 1.5f, centerY, 0), new Vector2(1.5f, totalH), sprWall);
        CreateWallLine(wallsRoot.transform, new Vector3(halfW + 1.5f, centerY, 0), new Vector2(1.5f, totalH), sprWall);

        // Tường Thành Đấu Trường Boss (Boss Fortress Arena ở phía Bắc)
        GameObject arenaWalls = new GameObject("Boss_Arena_Fortress");
        arenaWalls.transform.parent = mapRoot.transform;
        CreateWallLine(arenaWalls.transform, new Vector3(-9f, 9.5f, 0), new Vector2(11f, 1.3f), sprWall);
        CreateWallLine(arenaWalls.transform, new Vector3(9f, 9.5f, 0), new Vector2(11f, 1.3f), sprWall);
        CreateWallLine(arenaWalls.transform, new Vector3(-14.5f, 17f, 0), new Vector2(1.3f, 15f), sprWall);
        CreateWallLine(arenaWalls.transform, new Vector3(14.5f, 17f, 0), new Vector2(1.3f, 15f), sprWall);

        // Đặt Cây cổ thụ, Đá rêu, Bụi quả mọng & Rương báu
        GameObject propsRoot = new GameObject("Environment_Obstacles");
        propsRoot.transform.parent = mapRoot.transform;

        Vector3[] treePositions = new Vector3[] {
            // Thảo nguyên khởi đầu
            new Vector3(-8, -14, 0), new Vector3(8, -14, 0),
            new Vector3(-13, -11, 0), new Vector3(13, -11, 0),
            new Vector3(-6, -8, 0), new Vector3(6, -8, 0),
            // Khu rừng quái vật
            new Vector3(-14, -4, 0), new Vector3(-10, -4, 0), new Vector3(10, -4, 0), new Vector3(14, -4, 0),
            new Vector3(-15, 2, 0), new Vector3(-7, 3, 0), new Vector3(7, 3, 0), new Vector3(15, 2, 0),
            // Rừng thông ngoài thành Boss
            new Vector3(-16, 13, 0), new Vector3(16, 13, 0), new Vector3(-16, 20, 0), new Vector3(16, 20, 0)
        };
        foreach (Vector3 pos in treePositions)
        {
            GameObject t = (GameObject)PrefabUtility.InstantiatePrefab(treePrefab, propsRoot.transform);
            t.transform.position = pos;
        }

        Vector3[] rockPositions = new Vector3[] {
            new Vector3(-5, -12, 0), new Vector3(5, -12, 0),
            new Vector3(-8, -1, 0), new Vector3(8, -1, 0),
            new Vector3(-12, 4, 0), new Vector3(12, 4, 0),
            // Cột đá trong đấu trường Boss
            new Vector3(-9, 14, 0), new Vector3(9, 14, 0),
            new Vector3(-9, 20, 0), new Vector3(9, 20, 0)
        };
        foreach (Vector3 pos in rockPositions)
        {
            GameObject r = (GameObject)PrefabUtility.InstantiatePrefab(rockPrefab, propsRoot.transform);
            r.transform.position = pos;
        }

        Vector3[] bushPositions = new Vector3[] {
            new Vector3(-4, -15, 0), new Vector3(4, -15, 0),
            new Vector3(-4, -6, 0), new Vector3(4, -6, 0),
            new Vector3(-11, 1, 0), new Vector3(11, 1, 0),
            new Vector3(-4, 4, 0), new Vector3(4, 4, 0)
        };
        foreach (Vector3 pos in bushPositions)
        {
            GameObject b = (GameObject)PrefabUtility.InstantiatePrefab(bushPrefab, propsRoot.transform);
            b.transform.position = pos;
        }

        Vector3[] chestPositions = new Vector3[] {
            new Vector3(-11, -15, 0), // Rương khởi đầu
            new Vector3(-13, 0, 0),   // Rương rừng Tây
            new Vector3(13, 0, 0),    // Rương rừng Đông
            new Vector3(-12, 22, 0),  // Rương kho báu Boss Trái
            new Vector3(12, 22, 0)    // Rương kho báu Boss Phải
        };
        foreach (Vector3 pos in chestPositions)
        {
            GameObject c = (GameObject)PrefabUtility.InstantiatePrefab(chestPrefab, propsRoot.transform);
            c.transform.position = pos;
        }

        // ==================== ĐẶT NHÂN VẬT, QUÁI VẬT, BOSS & VẬT PHẨM ====================
        // 4. Đặt Player tại Thảo Nguyên Khởi Đầu
        GameObject playerInstance = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
        playerInstance.transform.position = new Vector3(0, -13, 0);

        // 5. Đặt Quái vật thường & Spawner
        GameObject enemiesRoot = new GameObject("Enemies_And_Boss");
        Vector3[] slimePositions = new Vector3[] {
            new Vector3(-5, -9, 0), new Vector3(5, -9, 0),
            new Vector3(0, -5, 0),
            new Vector3(-9, -2, 0), new Vector3(9, -2, 0),
            new Vector3(-6, 1, 0), new Vector3(6, 1, 0)
        };
        foreach (Vector3 pos in slimePositions)
        {
            GameObject s = (GameObject)PrefabUtility.InstantiatePrefab(slimePrefab, enemiesRoot.transform);
            s.transform.position = pos;
        }

        Vector3[] goblinPositions = new Vector3[] {
            new Vector3(-11, -1, 0), new Vector3(11, -1, 0),
            new Vector3(-2, 4, 0), new Vector3(2, 4, 0), // Canh gác đầu cầu gỗ
            new Vector3(-5, 12, 0), new Vector3(5, 12, 0) // Cận vệ cửa Boss
        };
        foreach (Vector3 pos in goblinPositions)
        {
            GameObject g = (GameObject)PrefabUtility.InstantiatePrefab(goblinPrefab, enemiesRoot.transform);
            g.transform.position = pos;
        }

        // Thêm 2 điểm EnemySpawner ở 2 cánh rừng
        CreateSpawner(enemiesRoot.transform, "Spawner_West_Forest", new Vector3(-12, -2, 0), slimePrefab, 8f, 4);
        CreateSpawner(enemiesRoot.transform, "Spawner_East_Forest", new Vector3(12, -2, 0), goblinPrefab, 10f, 4);

        // 6. Đặt Boss Chúa Tể Ác Quỷ tại trung tâm Đấu Trường phía Bắc
        GameObject bossInstance = (GameObject)PrefabUtility.InstantiatePrefab(bossPrefab, enemiesRoot.transform);
        bossInstance.transform.position = new Vector3(0, 18, 0);

        // 7. Đặt Bình máu cứu trợ dọc đường đi và trong phòng Boss
        GameObject itemsRoot = new GameObject("Health_Potions");
        Vector3[] potionPositions = new Vector3[] {
            new Vector3(-2.5f, -11, 0), new Vector3(2.5f, -11, 0),
            new Vector3(-10, -1, 0), new Vector3(10, -1, 0),
            new Vector3(0, 7, 0), // Giữa cầu gỗ
            new Vector3(-11, 15, 0), new Vector3(11, 15, 0), // Trong phòng Boss
            new Vector3(-11, 21, 0), new Vector3(11, 21, 0)
        };
        foreach (Vector3 pos in potionPositions)
        {
            GameObject p = (GameObject)PrefabUtility.InstantiatePrefab(potionPrefab, itemsRoot.transform);
            p.transform.position = pos;
        }

        // ==================== THIẾT LẬP CAMERA & GIAO DIỆN UI ====================
        GameObject camObj = new GameObject("Main Camera");
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6.5f;
        cam.backgroundColor = new Color(0.05f, 0.03f, 0.09f);
        camObj.tag = "MainCamera";
        camObj.transform.position = new Vector3(0, -13, -10f);
        camObj.AddComponent<AudioListener>();

        CameraFollow camFollow = camObj.AddComponent<CameraFollow>();
        SetField(camFollow, "target", playerInstance.transform);
        SetField(camFollow, "smoothSpeed", 6f);
        SetField(camFollow, "offset", new Vector3(0, 0, -10f));
        SetField(camFollow, "useBounds", true);
        SetField(camFollow, "minBounds", new Vector2(-10f, -13f));
        SetField(camFollow, "maxBounds", new Vector2(10f, 19f));

        // Canvas UI
        GameObject canvasObj = new GameObject("Canvas_UI");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject eventSys = new GameObject("EventSystem");
        eventSys.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSys.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        // Huy hiệu Level nằm ngay cạnh bên trái Thanh máu Player trên HUD
        GameObject lvBadgeObj = new GameObject("PlayerLevelBadge");
        lvBadgeObj.transform.SetParent(canvasObj.transform, false);
        Image lvBadgeImg = lvBadgeObj.AddComponent<Image>();
        lvBadgeImg.color = new Color(0.14f, 0.08f, 0.22f, 0.96f);
        RectTransform lvBadgeRt = lvBadgeObj.GetComponent<RectTransform>();
        lvBadgeRt.anchorMin = new Vector2(0, 1);
        lvBadgeRt.anchorMax = new Vector2(0, 1);
        lvBadgeRt.anchoredPosition = new Vector2(58, -45);
        lvBadgeRt.sizeDelta = new Vector2(82, 38);

        GameObject lvTextObj = CreateTMPText(lvBadgeObj.transform, "PlayerLevelText", "Lv.1", 22, new Color(1f, 0.9f, 0.2f), TextAlignmentOptions.Center);
        lvTextObj.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        TextMeshProUGUI playerLvTmp = lvTextObj.GetComponent<TextMeshProUGUI>();
        playerLvTmp.fontStyle = FontStyles.Bold;

        // Thanh máu Player (đặt ngay cạnh phải của Huy hiệu Level)
        GameObject sliderObj = CreateHealthSlider(canvasObj.transform, "PlayerHealthSlider", new Vector2(258, -45), new Vector2(300, 36), new Color(0.15f, 0.85f, 0.35f));
        Slider playerSlider = sliderObj.GetComponent<Slider>();

        GameObject hpTextObj = CreateTMPText(sliderObj.transform, "HP_Text", "100 / 100", 20, Color.white, TextAlignmentOptions.Center);
        hpTextObj.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        TextMeshProUGUI playerHpTmp = hpTextObj.GetComponent<TextMeshProUGUI>();

        // Điểm số
        GameObject scoreTextObj = CreateTMPText(canvasObj.transform, "ScoreText", "Điểm: 0", 32, new Color(1f, 0.9f, 0.2f), TextAlignmentOptions.Right);
        RectTransform scoreRt = scoreTextObj.GetComponent<RectTransform>();
        scoreRt.anchorMin = new Vector2(1, 1);
        scoreRt.anchorMax = new Vector2(1, 1);
        scoreRt.anchoredPosition = new Vector2(-160, -45);
        TextMeshProUGUI scoreTmp = scoreTextObj.GetComponent<TextMeshProUGUI>();

        // Thanh máu Boss
        GameObject bossGroup = new GameObject("BossHealthGroup");
        bossGroup.transform.SetParent(canvasObj.transform, false);
        RectTransform bossGroupRt = bossGroup.AddComponent<RectTransform>();
        bossGroupRt.anchorMin = new Vector2(0.5f, 1f);
        bossGroupRt.anchorMax = new Vector2(0.5f, 1f);
        bossGroupRt.anchoredPosition = new Vector2(0, -55);
        bossGroupRt.sizeDelta = new Vector2(520, 65);

        GameObject bossNameObj = CreateTMPText(bossGroup.transform, "BossNameText", "CHÚA TỂ HẮC ÁM (BOSS)", 22, new Color(1f, 0.35f, 0.35f), TextAlignmentOptions.Center);
        bossNameObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 22);

        GameObject bossSliderObj = CreateHealthSlider(bossGroup.transform, "BossHealthSlider", new Vector2(260, -35), new Vector2(500, 26), new Color(0.9f, 0.15f, 0.2f));
        Slider bossSlider = bossSliderObj.GetComponent<Slider>();
        bossGroup.SetActive(false);

        // GameManager & UIManager
        GameObject managerObj = new GameObject("GameManager");
        GameManager gm = managerObj.AddComponent<GameManager>();
        UIManager ui = managerObj.AddComponent<UIManager>();

        // Game Over & Victory Panels
        GameObject gameOverPanel = CreateEndGamePanel(canvasObj.transform, "GameOverPanel", "GAME OVER", "Hiệp sĩ đã ngã xuống...", new Color(0.95f, 0.25f, 0.25f), ui);
        gameOverPanel.SetActive(false);

        GameObject victoryPanel = CreateEndGamePanel(canvasObj.transform, "VictoryPanel", "CHIẾN THẮNG!", "Bạn đã tiêu diệt Chúa Tể Hắc Ám!", new Color(1f, 0.85f, 0.15f), ui);
        GameObject victoryScoreObj = CreateTMPText(victoryPanel.transform, "VictoryScoreText", "Tổng Điểm: 0", 28, Color.white, TextAlignmentOptions.Center);
        victoryScoreObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -15);
        TextMeshProUGUI victoryScoreTmp = victoryScoreObj.GetComponent<TextMeshProUGUI>();
        victoryPanel.SetActive(false);

        SetField(ui, "playerHealthSlider", playerSlider);
        SetField(ui, "playerHealthText", playerHpTmp);
        SetField(ui, "playerLevelText", playerLvTmp);
        SetField(ui, "scoreText", scoreTmp);
        SetField(ui, "bossHealthGroup", bossGroup);
        SetField(ui, "bossHealthSlider", bossSlider);
        SetField(ui, "bossNameText", bossNameObj.GetComponent<TextMeshProUGUI>());
        SetField(ui, "gameOverPanel", gameOverPanel);
        SetField(ui, "victoryPanel", victoryPanel);
        SetField(ui, "victoryScoreText", victoryScoreTmp);

        // Lưu Scene & Đưa vào Build Settings
        string scenePath = "Assets/Scenes/MainGame.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[] {
            new EditorBuildSettingsScene(scenePath, true)
        };

        AssetDatabase.SaveAssets();
        Debug.Log("<color=green>=== ĐÃ TẠO XONG BẢN ĐỒ 2D VÀ CẬP NHẬT MODEL NHÂN VẬT THÀNH CÔNG! ===</color>");

        if (showDialog)
        {
            EditorUtility.DisplayDialog(
                "Hoàn Tất Bản Đồ 2D & Model Mới!",
                "Đã tạo xong:\n- Model Hiệp Sĩ, Quái Slime, Goblin, Boss Chúa Quỷ độ nét cao (64x64 & 96x96) kèm hoạt ảnh nhún nhảy.\n- Bản đồ 2D rộng lớn 4 khu vực (Thảo nguyên, Rừng quái vật, Cầu gỗ qua sông, Đấu trường Boss).\n\nBấm nút Play (▶) để chơi ngay!",
                "Chơi Ngay!"
            );
        }

        return true;
    }

    private static void EnsureTagsAndLayers()
    {
        Object[] asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (asset == null || asset.Length == 0) return;

        SerializedObject so = new SerializedObject(asset[0]);
        SerializedProperty tagsProp = so.FindProperty("tags");
        AddTagIfMissing(tagsProp, "Enemy");
        AddTagIfMissing(tagsProp, "Pickup");

        SerializedProperty layersProp = so.FindProperty("layers");
        if (layersProp != null && layersProp.arraySize > 6)
        {
            SerializedProperty layer6 = layersProp.GetArrayElementAtIndex(6);
            if (string.IsNullOrEmpty(layer6.stringValue))
            {
                layer6.stringValue = "Enemy";
            }
        }
        so.ApplyModifiedProperties();
    }

    private static void AddTagIfMissing(SerializedProperty tagsProp, string tagName)
    {
        if (tagsProp == null) return;
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == tagName) return;
        }
        tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
        tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tagName;
    }

    private static GameObject CreateSlashEffectPrefab(Sprite sprite)
    {
        GameObject go = new GameObject("SlashEffect");
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 10;
        go.transform.localScale = new Vector3(1.15f, 1.15f, 1f);

        string path = "Assets/Prefabs/SlashEffect.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        DestroyImmediate(go);
        return prefab;
    }

    private static Sprite EnsureWhitePixelSprite()
    {
        string path = "Assets/Sprites/UI/WhitePixel.png";
        if (!File.Exists(path))
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            Color[] cols = new Color[16];
            for (int i = 0; i < 16; i++) cols[i] = Color.white;
            tex.SetPixels(cols);
            tex.Apply();
            byte[] png = tex.EncodeToPNG();
            DestroyImmediate(tex);
            File.WriteAllBytes(path, png);
        }
        return LoadSpriteSafe(path, 4);
    }

    private static GameObject CreatePlayerPrefab(
        Sprite sprite, GameObject slashPrefab, Sprite whiteBarSprite,
        Sprite idleDown, Sprite idleRight, Sprite idleUp, Sprite idleLeft,
        Sprite[] idleSprites, Sprite[] walkSprites, Sprite[] attackSprites,
        Sprite hurtSprite, Sprite deadSprite,
        Sprite[] attackUpSprites = null, Sprite[] attackDownSprites = null)
    {
        GameObject go = new GameObject("Player");
        go.tag = "Player";

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 6;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.42f;
        col.offset = new Vector2(0, -0.35f);

        PlayerController pc = go.AddComponent<PlayerController>();
        PlayerAttack pa = go.AddComponent<PlayerAttack>();
        PlayerHealth ph = go.AddComponent<PlayerHealth>();
        PlayerLevel pl = go.AddComponent<PlayerLevel>();

        CharacterVisualAnimator anim = go.AddComponent<CharacterVisualAnimator>();
        anim.SetupFullKnightSprites(
            idleDown, idleRight, idleUp, idleLeft,
            idleSprites, walkSprites, attackSprites,
            hurtSprite, deadSprite,
            attackUpSprites, attackDownSprites
        );

        OverheadHealthBar ohb = go.AddComponent<OverheadHealthBar>();
        ohb.SetupBar(true, false, whiteBarSprite, 1);

        GameObject attackPt = new GameObject("AttackPoint");
        attackPt.transform.parent = go.transform;
        attackPt.transform.localPosition = new Vector3(1.05f, -0.15f, 0);

        int enemyMaskInt = LayerMask.GetMask("Enemy", "Default");
        LayerMask enemyMask = enemyMaskInt != 0 ? (LayerMask)enemyMaskInt : (LayerMask)(~0);

        SetField(pa, "attackPoint", attackPt.transform);
        SetField(pa, "attackRange", 1.25f);
        SetField(pa, "attackDamage", 25);
        SetField(pa, "slashEffectPrefab", slashPrefab);
        SetField(pa, "enemyLayers", enemyMask);

        string path = "Assets/Prefabs/Player.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CreateEnemyPrefab(string name, Sprite sprite, int hp, int score, int expReward, int enemyLv, float speed, int damage, GameObject potionPrefab, bool isBoss, Sprite whiteBarSprite)
    {
        GameObject go = new GameObject(name);
        go.tag = "Enemy";
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        if (enemyLayer >= 0) go.layer = enemyLayer;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 5;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.44f;

        EnemyAI ai = go.AddComponent<EnemyAI>();
        SetField(ai, "moveSpeed", speed);
        SetField(ai, "detectionRange", isBoss ? 12f : 6.5f);
        SetField(ai, "stoppingDistance", isBoss ? 1.4f : 0.85f);
        SetField(ai, "attackDamage", damage);
        SetField(ai, "attackCooldown", 1.2f);

        EnemyHealth eh = go.AddComponent<EnemyHealth>();
        SetField(eh, "maxHealth", hp);
        SetField(eh, "isBoss", isBoss);
        SetField(eh, "enemyLevel", enemyLv);
        SetField(eh, "scoreValue", score);
        SetField(eh, "expReward", expReward);
        SetField(eh, "dropChance", 0.55f);
        SetField(eh, "healthPotionPrefab", potionPrefab);

        go.AddComponent<CharacterVisualAnimator>();

        OverheadHealthBar ohb = go.AddComponent<OverheadHealthBar>();
        ohb.SetupBar(false, isBoss, whiteBarSprite, enemyLv);

        string path = "Assets/Prefabs/" + name + ".prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CreateBossPrefab(
        Sprite sprite, GameObject potionPrefab, Sprite whiteBarSprite,
        Sprite idleDown, Sprite idleRight, Sprite idleUp, Sprite idleLeft,
        Sprite[] idleSprites, Sprite[] walkSprites, Sprite[] attackSprites,
        Sprite hurtSprite, Sprite deadSprite)
    {
        GameObject go = new GameObject("Boss_Demon");
        go.tag = "Enemy";
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        if (enemyLayer >= 0) go.layer = enemyLayer;
        go.transform.localScale = new Vector3(1.35f, 1.35f, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 7;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.68f;
        col.offset = new Vector2(0f, -0.35f);

        EnemyAI ai = go.AddComponent<EnemyAI>();
        SetField(ai, "moveSpeed", 2.2f);
        SetField(ai, "detectionRange", 12f);
        SetField(ai, "stoppingDistance", 1.5f);
        SetField(ai, "attackDamage", 25);
        SetField(ai, "attackCooldown", 1.4f);

        EnemyHealth eh = go.AddComponent<EnemyHealth>();
        SetField(eh, "maxHealth", 300);
        SetField(eh, "isBoss", true);
        SetField(eh, "enemyLevel", 10);
        SetField(eh, "scoreValue", 1000);
        SetField(eh, "expReward", 500);
        SetField(eh, "dropChance", 1f);
        SetField(eh, "healthPotionPrefab", potionPrefab);

        CharacterVisualAnimator anim = go.AddComponent<CharacterVisualAnimator>();
        anim.SetupFullKnightSprites(
            idleDown, idleRight, idleUp, idleLeft,
            idleSprites, walkSprites, attackSprites,
            hurtSprite, deadSprite
        );

        OverheadHealthBar ohb = go.AddComponent<OverheadHealthBar>();
        ohb.SetupBar(false, true, whiteBarSprite, 10);

        string path = "Assets/Prefabs/Boss_Demon.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CreateHealthPotionPrefab(Sprite sprite)
    {
        GameObject go = new GameObject("HealthPotion");
        go.tag = "Pickup";

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.42f;

        HealthPickup hp = go.AddComponent<HealthPickup>();
        SetField(hp, "healAmount", 30);

        string path = "Assets/Prefabs/HealthPotion.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CreateEnvironmentPrefab(string name, Sprite sprite, Vector2 colliderSize, Vector2 colliderOffset, int sortingOrder)
    {
        GameObject go = new GameObject(name);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = sortingOrder;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = colliderSize;
        col.offset = colliderOffset;

        string path = "Assets/Prefabs/" + name + ".prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        DestroyImmediate(go);
        return prefab;
    }

    private static void CreateTiledGround(Transform parent, string name, Vector3 pos, Vector2 size, Sprite sprite, int sortingOrder)
    {
        GameObject go = new GameObject(name);
        go.transform.parent = parent;
        go.transform.position = pos;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = size;
        sr.sortingOrder = sortingOrder;
    }

    private static void CreateWallLine(Transform parent, Vector3 pos, Vector2 size, Sprite wallSprite)
    {
        GameObject wall = new GameObject("Fortress_Wall");
        wall.transform.parent = parent;
        wall.transform.position = pos;

        SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
        sr.sprite = wallSprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = size;
        sr.sortingOrder = 2;

        BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
        col.size = size;
    }

    private static void CreateInvisibleBarrier(Transform parent, Vector3 pos, Vector2 size)
    {
        GameObject barrier = new GameObject("Water_Barrier");
        barrier.transform.parent = parent;
        barrier.transform.position = pos;
        BoxCollider2D col = barrier.AddComponent<BoxCollider2D>();
        col.size = size;
    }

    private static void CreateSpawner(Transform parent, string name, Vector3 pos, GameObject enemyPrefab, float interval, int maxAlive)
    {
        GameObject spawnerObj = new GameObject(name);
        spawnerObj.transform.parent = parent;
        spawnerObj.transform.position = pos;
        EnemySpawner spawner = spawnerObj.AddComponent<EnemySpawner>();
        SetField(spawner, "enemyPrefab", enemyPrefab);
        SetField(spawner, "spawnInterval", interval);
        SetField(spawner, "maxEnemiesAlive", maxAlive);
        SetField(spawner, "randomSpawnRadius", 3.5f);
    }

    private static GameObject CreateHealthSlider(Transform parent, string name, Vector2 anchoredPos, Vector2 size, Color fillColor)
    {
        GameObject sliderObj = new GameObject(name);
        sliderObj.transform.SetParent(parent, false);

        RectTransform rt = sliderObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Slider slider = sliderObj.AddComponent<Slider>();
        slider.minValue = 0;
        slider.maxValue = 100;
        slider.value = 100;

        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(sliderObj.transform, false);
        Image bgImg = bgObj.AddComponent<Image>();
        bgImg.color = new Color(0.1f, 0.12f, 0.18f, 0.9f);
        RectTransform bgRt = bgObj.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.sizeDelta = Vector2.zero;

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform fillAreaRt = fillArea.AddComponent<RectTransform>();
        fillAreaRt.anchorMin = Vector2.zero;
        fillAreaRt.anchorMax = Vector2.one;
        fillAreaRt.sizeDelta = new Vector2(-6, -6);

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = fillColor;
        RectTransform fillRt = fill.GetComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.sizeDelta = Vector2.zero;

        slider.fillRect = fillRt;
        slider.targetGraphic = fillImg;

        return sliderObj;
    }

    private static GameObject CreateTMPText(Transform parent, string name, string content, int fontSize, Color color, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = align;
        return go;
    }

    private static GameObject CreateEndGamePanel(Transform parent, string name, string title, string subtitle, Color titleColor, UIManager uiManager)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        Image img = panel.AddComponent<Image>();
        img.color = new Color(0.05f, 0.05f, 0.1f, 0.88f);
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;

        GameObject titleObj = CreateTMPText(panel.transform, "TitleText", title, 56, titleColor, TextAlignmentOptions.Center);
        titleObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 110);

        GameObject subObj = CreateTMPText(panel.transform, "SubtitleText", subtitle, 24, Color.white, TextAlignmentOptions.Center);
        subObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 45);

        GameObject btnObj = new GameObject("RestartButton");
        btnObj.transform.SetParent(panel.transform, false);
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.15f, 0.65f, 0.35f);
        Button btn = btnObj.AddComponent<Button>();
        RectTransform btnRt = btnObj.GetComponent<RectTransform>();
        btnRt.anchoredPosition = new Vector2(0, -90);
        btnRt.sizeDelta = new Vector2(240, 56);

        if (uiManager != null)
        {
            UnityEventTools.AddPersistentListener(btn.onClick, uiManager.OnClickRestart);
        }

        GameObject btnText = CreateTMPText(btnObj.transform, "ButtonText", "Chơi Lại", 26, Color.white, TextAlignmentOptions.Center);
        btnText.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        return panel;
    }

    private static void SetField(object target, string fieldName, object value)
    {
        if (target == null) return;
        var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            if (field.FieldType == typeof(LayerMask) && value is int intMask)
            {
                LayerMask lm = intMask;
                field.SetValue(target, lm);
            }
            else
            {
                field.SetValue(target, value);
            }

            if (target is Object unityObj)
            {
                EditorUtility.SetDirty(unityObj);
            }
        }
    }
}
