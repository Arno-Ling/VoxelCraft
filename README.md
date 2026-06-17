# VoxelCraft

A voxel sandbox game built with Unity 2022.3 LTS (URP).

## Controls

| Key | Action |
|-----|--------|
| WASD | Move |
| Space | Jump |
| Left Shift | Sprint |
| Mouse Left (hold) | Break block |
| Mouse Right (hold 1.6s) | Eat food |
| Mouse Wheel | Switch hotbar slot |
| 1-9 | Select hotbar slot |
| B | Open/close inventory |
| F5 | Save game |
| F9 | Load game |

## Architecture

```
┌─────────────────────────────────────────────────────────┐
│                       EventBus                           │
│  (Singleton, publish/subscribe between all modules)      │
└──┬────┬────┬────┬────┬────┬────┬────┬────┬────┬────┬────┘
   │    │    │    │    │    │    │    │    │    │    │
┌──▼┐ ┌▼──┐ ┌▼──┐ ┌▼──┐ ┌▼──┐ ┌▼──┐ ┌▼──┐ ┌▼──┐ ┌▼──┐ ┌▼──┐
│GM │ │CM │ │IM │ │PS │ │PI │ │DN │ │MS │ │SM │ │RM │ │FS │
│   │ │   │ │   │ │   │ │   │ │   │ │   │ │   │ │   │ │   │
└───┘ └───┘ └───┘ └───┘ └───┘ └───┘ └───┘ └───┘ └───┘ └───┘
```

**GM**=GameManager, **CM**=ChunkManager, **IM**=InventoryManager, **PS**=PlayerStatus, **PI**=PlayerInteraction, **DN**=DayNightCycle, **MS**=MonsterSpawner, **SM**=SaveLoadManager, **RM**=RecipeManager, **FS**=FoodSystem

## Extension Interfaces

| Interface | Purpose |
|-----------|---------|
| `IBlockBehavior` | Block update logic (water, plants) |
| `IMonsterAI` | Monster decision AI (behavior tree) |
| `IFoodEffect` | Special food effects |
| `IHungerModifier` | Hunger rate modifiers |
| `ITerrainGenerator` | Alternative terrain algorithms |
| `IRecipeMatcher` | Custom recipe matching |
| `IWorkstation` | Crafting table (3x3 grid) |
| `IFurnace` | Smelting system |
| `IChunkSaver` | Custom save/load serialization |

## Known Issues

- `WorldGenerator.BuildAllMeshes()` in the original code creates individual cubes per block (not used in VoxelCraft; replaced by Chunk mesh merging)
- Save system uses BinaryFormatter (legacy); upgrade to JSON/Protobuf recommended
- No LOD system; chunks are rendered at full detail regardless of distance
- Monster pathfinding is simple chase AI, no navigation mesh

## Future Optimizations

- Greedy meshing to reduce vertex count
- Compute shader for terrain generation
- Object pooling for all projectiles and particles
- Async chunk loading with threading
- ConfigData injection for all balance parameters
