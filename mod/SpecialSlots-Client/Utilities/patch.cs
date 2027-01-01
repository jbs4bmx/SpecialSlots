using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace SpecialSlots_Client.Utilities
{
    public class SlotItemViewPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(SlotItemView).GetMethod(nameof(SlotItemView.NewSlotItemView));
        }

        [PatchPrefix]
        private static void PatchPrefix(SlotItemView __instance, Item item)
        {
            if (!SlotsPlugin.Instance.Enable.Value)
            {
                return;
            }
            if (!(item is CompoundItem lootItem))
            {
                return;
            }
            if (lootItem.Grids != null && lootItem.Grids.Length <= 0)
            {
                return;
            }
            var behaviour = __instance.gameObject.GetComponent<SlotsBehaviour>();
            if (behaviour == null)
            {
                behaviour = __instance.gameObject.AddComponent<SlotsBehaviour>();
            }

            var framesToWait = Math.Max(0, SlotsPlugin.Instance.FramesToWait.Value);
            behaviour.Schedule(() => HideGeneratedGrids(__instance), framesToWait);
            behaviour.Schedule(() => HideGridViews(__instance), framesToWait);
        }

        private static void HideGeneratedGrids(SlotItemView instance)
        {
            var generatedGridsView = instance.transform.parent.GetComponentInChildren<GeneratedGridsView>();
            if (generatedGridsView?.GameObject != null)
            {
                generatedGridsView.GameObject.SetActive(false);
            }
        }

        private static void HideGridViews(SlotItemView instance)
        {
            var gridViews = instance.transform.parent.GetComponentsInChildren<GridView>();
            foreach (var grid in gridViews)
            {
                if (grid?.GameObject != null)
                {
                    grid.GameObject.SetActive(false);
                }
            }
        }
    }
}
