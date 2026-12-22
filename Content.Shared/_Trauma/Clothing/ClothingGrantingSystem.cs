using Content.Shared.Clothing.Components;
using Content.Shared.Inventory.Events;
using Robust.Shared.Timing;

namespace Content.Shared._Trauma.Clothing;

public sealed partial class ClothingGrantingSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;

    [SubscribeLocalEvent]
    private void OnCompEquipClothingGrantComponent(Entity<ClothingGrantsComponentsComponent> ent, ref GotEquippedEvent args)
        => OnCompEquip(ent.Owner, ent.Comp, args);

    [SubscribeLocalEvent]
    private void OnCompUnequipClothingGrantComponent(Entity<ClothingGrantsComponentsComponent> ent, ref GotUnequippedEvent args)
        => OnCompUnequip(ent.Owner, ent.Comp, args);

    private void OnCompEquip(EntityUid uid, ClothingGrantsComponentsComponent component, GotEquippedEvent args)
    {
        if (_timing.ApplyingState)
            return;

        if (!TryComp<ClothingComponent>(uid, out var clothing)) return;

        if (!clothing.Slots.HasFlag(args.SlotFlags)) return;

        var target = args.EquipTarget;
        component.Active.Clear();
        foreach (var name in component.Components.Keys)
        {
            var type = Factory.GetRegistration(name).Type;
            if (!HasComp(target, type))
                component.Active.Add(name);
        }
        EntityManager.AddComponents(target, component.Components);
    }

    private void OnCompUnequip(EntityUid uid, ClothingGrantsComponentsComponent component, GotUnequippedEvent args)
    {
        if (_timing.ApplyingState)
            return;

        var target = args.EquipTarget;
        foreach (var name in component.Active)
        {
            var type = Factory.GetRegistration(name).Type;
            RemComp(target, type);
        }
        component.Active.Clear();
    }
}
