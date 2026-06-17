using System.Collections;
using UnityEngine;

namespace VoxelCraft
{
    public class PlayerInteraction : MonoBehaviour
    {
        private Camera playerCamera;
        private ConfigData config;
        private ChunkManager chunkManager;
        private InventoryManager inventory;

        private RaycastHit hitInfo;
        private bool isBreaking = false;
        private float breakProgress = 0f;
        private Vector3Int breakBlockPos;
        private BlockType breakingBlock;
        private Coroutine breakCoroutine;

        private Vector3Int? lastHighlightPos;
        private Vector3Int? lastHitNormal;

        public Vector3Int? HighlightedBlockPos { get; private set; }
        public Vector3Int? HitNormal { get; private set; }
        public bool IsInRange { get; private set; }

        void Start()
        {
            playerCamera = Camera.main;
            config = GameManager.Instance.configData;
            chunkManager = ChunkManager.Instance;
            inventory = InventoryManager.Instance;
        }

        void Update()
        {
            UpdateRaycast();

            if (Input.GetMouseButtonDown(0))
                StartBreaking();
            if (Input.GetMouseButtonUp(0))
                StopBreaking();

            if (Input.GetMouseButtonDown(1))
                PlaceBlock();
        }

        private void UpdateRaycast()
        {
            Vector3 playerBlockPos = new Vector3Int(
                Mathf.FloorToInt(transform.position.x),
                Mathf.FloorToInt(transform.position.y),
                Mathf.FloorToInt(transform.position.z)
            );

            Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hitInfo, config.reachRange))
            {
                Vector3Int hitBlockPos = new Vector3Int(
                    Mathf.FloorToInt(hitInfo.point.x - hitInfo.normal * 0.01f),
                    Mathf.FloorToInt(hitInfo.point.y - hitInfo.normal * 0.01f),
                    Mathf.FloorToInt(hitInfo.point.z - hitInfo.normal * 0.01f)
                );

                Vector3Int normal = new Vector3Int(
                    Mathf.RoundToInt(hitInfo.normal.x),
                    Mathf.RoundToInt(hitInfo.normal.y),
                    Mathf.RoundToInt(hitInfo.normal.z)
                );

                float dist = Vector3.Distance(hitBlockPos, playerBlockPos);
                IsInRange = dist <= config.interactRadius;

                if (IsInRange)
                {
                    HighlightedBlockPos = hitBlockPos;
                    HitNormal = normal;
                }
                else
                {
                    HighlightedBlockPos = null;
                    HitNormal = null;
                }
            }
            else
            {
                HighlightedBlockPos = null;
                HitNormal = null;
                IsInRange = false;
            }
        }

        private void StartBreaking()
        {
            if (!HighlightedBlockPos.HasValue || !IsInRange) return;

            BlockType block = chunkManager.GetBlock(HighlightedBlockPos.Value);
            if (block == null || block.blockID == 0) return;

            isBreaking = true;
            breakProgress = 0f;
            breakBlockPos = HighlightedBlockPos.Value;
            breakingBlock = block;
            breakCoroutine = StartCoroutine(BreakRoutine());
        }

        private void StopBreaking()
        {
            isBreaking = false;
            if (breakCoroutine != null)
                StopCoroutine(breakCoroutine);
            breakProgress = 0f;
            EventBus.Publish(GameEvent.OnBreakProgress);
        }

        private IEnumerator BreakRoutine()
        {
            float breakTime = breakingBlock.hardness;
            while (breakProgress < 1f)
            {
                if (!HighlightedBlockPos.HasValue || HighlightedBlockPos.Value != breakBlockPos)
                {
                    StopBreaking();
                    yield break;
                }
                breakProgress += Time.deltaTime / breakTime;
                EventBus.Publish(GameEvent.OnBreakProgress);
                yield return null;
            }

            if (isBreaking)
            {
                BreakBlock(breakBlockPos);
                StopBreaking();
            }
        }

        private void BreakBlock(Vector3Int pos)
        {
            BlockType block = chunkManager.GetBlock(pos);
            if (block == null || block.blockID == 0) return;

            chunkManager.SetBlock(pos, BlockDatabase.Instance.Air);
            SpawnItemDrop(pos, CreateItemFromBlock(block));
            EventBus.Publish(GameEvent.OnBlockBroken);
        }

        private void PlaceBlock()
        {
            if (!HighlightedBlockPos.HasValue || !HitNormal.HasValue || !IsInRange) return;

            ItemData heldItem = inventory.GetSelectedItem();
            if (heldItem == null) return;

            Vector3Int placePos = HighlightedBlockPos.Value + HitNormal.Value;
            Vector3 playerBlockPos = new Vector3Int(
                Mathf.FloorToInt(transform.position.x),
                Mathf.FloorToInt(transform.position.y),
                Mathf.FloorToInt(transform.position.z)
            );

            float dist = Vector3.Distance(placePos, playerBlockPos);
            if (dist > config.interactRadius) return;

            BlockType blockType = ItemToBlockType(heldItem);
            if (blockType == null) return;

            chunkManager.SetBlock(placePos, blockType);
            inventory.RemoveItem(heldItem, 1);
            EventBus.Publish(GameEvent.OnBlockPlaced);
        }

        private ItemData CreateItemFromBlock(BlockType block)
        {
            return ItemData.Create(block.blockID, block.blockName, 1);
        }

        private BlockType ItemToBlockType(ItemData item)
        {
            return BlockDatabase.Instance.GetBlock(item.id);
        }

        private void SpawnItemDrop(Vector3Int pos, ItemData item)
        {
            Vector3 dropPos = new Vector3(pos.x + 0.5f, pos.y + 0.5f, pos.z + 0.5f);
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.position = dropPos;
            go.transform.localScale = Vector3.one * 0.4f;
            var pickup = go.AddComponent<ItemPickup>();
            pickup.Initialize(item);
        }

        public float GetBreakProgress()
        {
            return breakProgress;
        }
    }
}
