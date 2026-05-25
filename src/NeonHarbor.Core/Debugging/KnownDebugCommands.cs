namespace NeonHarbor.Core.Debugging;

public static class KnownDebugCommands
{
    public static readonly IReadOnlyList<DebugCommandDescriptor> Required = new[]
    {
        new DebugCommandDescriptor("nh_help", "nh_help", "List available debug commands."),
        new DebugCommandDescriptor("nh_save", "nh_save", "Save the current game."),
        new DebugCommandDescriptor("nh_load", "nh_load <slot>", "Load a saved game slot."),
        new DebugCommandDescriptor("nh_give_item", "nh_give_item <itemId> <quantity>", "Add an item by stable ID."),
        new DebugCommandDescriptor("nh_spawn_product", "nh_spawn_product <productId> <quality> <quantity>", "Spawn a fictional product."),
        new DebugCommandDescriptor("nh_apply_effect", "nh_apply_effect <effectId>", "Apply a fictional gameplay effect."),
        new DebugCommandDescriptor("nh_set_rank", "nh_set_rank <rankId>", "Set player rank."),
        new DebugCommandDescriptor("nh_set_cash", "nh_set_cash <amount>", "Set cash balance."),
        new DebugCommandDescriptor("nh_set_account", "nh_set_account <amount>", "Set account balance."),
        new DebugCommandDescriptor("nh_unlock_customer", "nh_unlock_customer <customerId>", "Unlock a customer."),
        new DebugCommandDescriptor("nh_set_relationship", "nh_set_relationship <customerId> <value>", "Set customer relationship value."),
        new DebugCommandDescriptor("nh_generate_order", "nh_generate_order <customerId>", "Generate a deterministic customer order."),
        new DebugCommandDescriptor("nh_set_wanted", "nh_set_wanted <level>", "Set wanted level."),
        new DebugCommandDescriptor("nh_weather", "nh_weather <weatherId>", "Set weather by stable ID."),
        new DebugCommandDescriptor("nh_buy_property", "nh_buy_property <propertyId>", "Buy a property by stable ID."),
        new DebugCommandDescriptor("nh_buy_vehicle", "nh_buy_vehicle <vehicleId>", "Buy a vehicle by stable ID."),
        new DebugCommandDescriptor("nh_rival_state", "nh_rival_state <state>", "Set Blacklight Syndicate state."),
        new DebugCommandDescriptor("nh_rival_influence", "nh_rival_influence <districtId> <value>", "Set rival influence in a district."),
        new DebugCommandDescriptor("nh_rival_offer", "nh_rival_offer <districtId> <minute> [amount]", "Create a deterministic rival tribute offer."),
        new DebugCommandDescriptor("nh_rival_event", "nh_rival_event <districtId> <minute> [brokerId] [deadDropId]", "Generate hostile rival event records."),
        new DebugCommandDescriptor("nh_reload_data", "nh_reload_data", "Reload registry data.")
    };
}
