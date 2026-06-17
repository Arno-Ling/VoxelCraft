# VoxelCraft Unity 实施指南

## 1. 创建项目

1. 打开 Unity Hub → 新建项目 → 选择 **Universal 3D (URP)** 模板
2. 项目名: `VoxelCraft`，Unity版本: 2022.3 LTS
3. 创建完成后关闭 Unity

## 2. 复制脚本

将 `Assets/Scripts/` 下所有文件夹复制到 Unity 项目的 `Assets/Scripts/` 中。

## 3. 创建 URP 设置

如果项目没有URP配置：
1. `Assets/Settings/` 下已有URP配置，或在菜单 `Create → Rendering → URP Asset (with Pipeline Asset)` 创建
2. 打开 `Edit → Project Settings → Graphics`，将URP Asset拖入

## 4. 创建 ScriptableObject 实例

### 方块类型 (BlockType)
在 `Assets/Data/ScriptableObjects/BlockTypes/` 中创建:

| 文件名 | blockID | blockName | isSolid | isTransparent | hardness | Top | Bottom | Side |
|--------|---------|-----------|---------|---------------|----------|-----|--------|------|
| Block_Air | 0 | Air | false | true | 0 | 0 | 0 | 0 |
| Block_Grass | 1 | Grass | true | false | 2 | 1 | 3 | 2 |
| Block_Dirt | 2 | Dirt | true | false | 1.5 | 3 | 3 | 3 |
| Block_Stone | 3 | Stone | true | false | 3 | 4 | 4 | 4 |
| Block_Wood | 4 | Wood | true | false | 2.5 | 5 | 5 | 5 |
| Block_Torch | 5 | Torch | false | true | 1 | 6 | 6 | 6 |

### 物品 (ItemData)
在 `Assets/Data/ScriptableObjects/Items/` 中创建:

| 文件名 | id | itemName | isFood | hungerRestore |
|--------|----|----------|--------|---------------|
| Item_Apple | 10 | Apple | true | 4 |
| Item_Bread | 11 | Bread | true | 5 |
| Item_CookedMeat | 12 | Cooked Meat | true | 8 |
| Item_Wheat | 13 | Wheat | false | 0 |
| Item_Plank | 14 | Wooden Plank | false | 0 |
| Item_Stick | 15 | Stick | false | 0 |

### 配方 (RecipeData)
在 `Assets/Data/ScriptableObjects/Recipes/` 中创建:

| 文件名 | gridWidth | gridHeight | inputs[0] | inputs[1] | inputs[2] | inputs[3] | output | count |
|--------|-----------|------------|-----------|-----------|-----------|-----------|--------|-------|
| Recipe_Bread | 2 | 2 | Wheat | Wheat | null | null | Bread | 1 |
| Recipe_Planks | 2 | 2 | Wood | null | null | null | Plank | 4 |

### 游戏配置 (ConfigData)
创建 `Assets/Data/ScriptableObjects/Config/VoxelCraftConfig.asset`:
- configName: "Default"
- walkSpeed: 5, runSpeed: 8, jumpForce: 8, gravity: -20
- maxHealth: 20, maxHunger: 20
- hungerDrainInterval: 60
- viewRadius: 3, chunkWidth: 16, chunkHeight: 64, chunkDepth: 16
- maxMonsters: 20, spawnInterval: 5

### 方块数据库
1. 创建空物体 `BlockDatabase`
2. 挂载 `BlockDatabase.cs`
3. 在 `allBlockTypes` 数组中拖入6个BlockType资产

## 5. 场景搭建

### 光照
1. 删除默认灯光
2. 创建 Directional Light → 重命名为 `Sun`
3. 创建 Directional Light → 重命名为 `Moon` → 设为平行光

### 地面
1. 确保 `Chunk` Prefab: 创建空物体 → 重命名为 `Chunk` → 挂载 `Chunk.cs` → 拖入 `Assets/Prefabs/Chunk.prefab`

### 玩家
1. 创建 Capsule → 重命名为 `Player`
2. Tag 设为 `Player`
3. 挂载 `CharacterController`, `PlayerController.cs`, `PlayerInteraction.cs`, `FoodSystem.cs`
4. 挂载 `PlayerStatus.cs` (Singleton自动管理)
5. 挂载 `InventoryManager.cs` (Singleton自动管理), `RecipeManager.cs`
6. 挂载 `SaveLoadManager.cs`

### 相机
1. 创建空物体 → 重命名为 `CameraRig`
2. 添加 `Camera` 子物体，设为URP摄像机
3. 挂载 `SimpleCameraFollow.cs`
4. 将 `CameraRig` 的 `target` 设为 `Player`

### 网格管理器
1. 创建空物体 `ChunkManager`
2. 挂载 `ChunkManager.cs`
3. 将 `Chunk` Prefab 拖入 `chunkPrefab` 槽

### 昼夜循环
1. 创建空物体 `DayNightCycle`
2. 挂载 `DayNightCycle.cs`
3. 拖入 Sun 和 Moon 到对应引用

### 怪物生成
1. 创建空物体 `MonsterSpawner`
2. 挂载 `MonsterSpawner.cs`
3. 创建 Zombie/Skeleton/Slime Prefab (Capsule + Monster子类脚本)

### UI Canvas
1. 创建 Canvas (Screen Space - Overlay)
2. 为每个UI脚本创建对应UI组件：
   - `CrosshairController` → Image (圆形，20×20)
   - `HealthBarUI` → 10个Image (红色心形)
   - `HungerBarUI` → 10个Image (面包/hamburger图标)
   - `InventoryView` → Panel + Grid Layout Group + slot Prefab
   - `HotbarView` → Panel + Horizontal Layout + slot Prefab
   - `BreakProgressUI` → Image (FillMethod: Radial360)

## 6. 游戏管理器

1. 创建空物体 `GameManager`
2. 挂载 `GameManager.cs`
3. 将 `VoxelCraftConfig.asset` 拖入 `configData` 字段
4. 将 `Player` 物体拖入 `playerTransform` 字段

## 7. 验证

打开 Console (Ctrl+Shift+C)，运行游戏后观察：
- `[BlockDatabase] Registered 6 block types.`
- `[ChunkManager]` 应显示区块生成
- `[GameManager] VoxelCraft initialized.`
- 按 WASD 移动，Space 跳跃
- 鼠标中键旋转相机
- 左键破坏方块，观察进度圆圈
- 按 B 打开背包
- 按 F5 保存，F9 加载
