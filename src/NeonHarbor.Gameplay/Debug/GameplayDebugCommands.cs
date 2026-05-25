using System;
using System.Globalization;
using System.Linq;
using System.Text;
using NeonHarbor.Core.Debugging;
using NeonHarbor.Core.Inventory;
using NeonHarbor.Gameplay.Economy;

namespace NeonHarbor.Gameplay.Debug
{
    public static class GameplayDebugCommands
    {
        public static void RegisterRequired(
            DebugCommandRouter router,
            DebugCommandState state,
            QaTelemetryCounters? telemetry = null,
            DebugCommandCallbacks? callbacks = null)
        {
            if (router == null)
            {
                throw new ArgumentNullException("router");
            }

            if (state == null)
            {
                throw new ArgumentNullException("state");
            }

            Register(router, "nh_help", Help(router));
            Register(router, "nh_save", args => Save(args, state, callbacks));
            Register(router, "nh_load", args => Load(args, state, callbacks));
            Register(router, "nh_give_item", args => GiveItem(args, state));
            Register(router, "nh_spawn_product", args => SpawnProduct(args, state));
            Register(router, "nh_apply_effect", args => ApplyEffect(args, state));
            Register(router, "nh_set_rank", args => SetRank(args, state));
            Register(router, "nh_set_cash", args => SetCash(args, state));
            Register(router, "nh_set_account", args => SetAccount(args, state));
            Register(router, "nh_unlock_customer", args => UnlockCustomer(args, state));
            Register(router, "nh_set_relationship", args => SetRelationship(args, state));
            Register(router, "nh_generate_order", args => GenerateOrder(args, state, telemetry));
            Register(router, "nh_set_wanted", args => SetWanted(args, state));
            Register(router, "nh_weather", args => Weather(args, state));
            Register(router, "nh_buy_property", args => BuyProperty(args, state));
            Register(router, "nh_buy_vehicle", args => BuyVehicle(args, state));
            Register(router, "nh_reload_data", args => ReloadData(args, state, callbacks));
        }

        private static void Register(DebugCommandRouter router, string name, DebugCommandHandler handler)
        {
            DebugCommandDescriptor descriptor = KnownDebugCommands.Required.First(command => command.Name == name);
            router.Register(descriptor.Name, descriptor.Usage, descriptor.Summary, handler);
        }

        private static DebugCommandHandler Help(DebugCommandRouter router)
        {
            return delegate(string[] args)
            {
                if (args.Length != 0)
                {
                    return DebugCommandResult.Fail("usage: nh_help");
                }

                var builder = new StringBuilder();
                foreach (DebugCommandDescriptor command in router.Commands)
                {
                    if (builder.Length > 0)
                    {
                        builder.AppendLine();
                    }

                    builder.Append(command.Usage);
                    if (!string.IsNullOrWhiteSpace(command.Summary))
                    {
                        builder.Append(" - ");
                        builder.Append(command.Summary);
                    }
                }

                return DebugCommandResult.Ok(builder.ToString());
            };
        }

        private static DebugCommandResult Save(string[] args, DebugCommandState state, DebugCommandCallbacks? callbacks)
        {
            if (args.Length > 1)
            {
                return DebugCommandResult.Fail("usage: nh_save [slot]");
            }

            string slot = args.Length == 0 ? "autosave" : args[0];
            if (callbacks?.Save != null)
            {
                return callbacks.Save(slot);
            }

            try
            {
                state.SaveSlot(slot);
                return DebugCommandResult.Ok("saved=" + slot);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is ArgumentOutOfRangeException)
            {
                return DebugCommandResult.Fail(ex.Message);
            }
        }

        private static DebugCommandResult Load(string[] args, DebugCommandState state, DebugCommandCallbacks? callbacks)
        {
            if (args.Length != 1)
            {
                return DebugCommandResult.Fail("usage: nh_load <slot>");
            }

            if (callbacks?.Load != null)
            {
                return callbacks.Load(args[0]);
            }

            try
            {
                bool found = state.LoadSlot(args[0]);
                return found
                    ? DebugCommandResult.Ok("loaded=" + args[0])
                    : DebugCommandResult.Fail("slot_not_found");
            }
            catch (Exception ex) when (ex is ArgumentException || ex is ArgumentOutOfRangeException)
            {
                return DebugCommandResult.Fail(ex.Message);
            }
        }

        private static DebugCommandResult GiveItem(string[] args, DebugCommandState state)
        {
            if (args.Length != 2 || !TryReadPositiveInt(args[1], out int quantity))
            {
                return DebugCommandResult.Fail("usage: nh_give_item <itemId> <quantity>");
            }

            try
            {
                int total = state.AddItem(args[0], quantity);
                return DebugCommandResult.Ok(args[0] + "=" + total);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is ArgumentOutOfRangeException || ex is OverflowException)
            {
                return DebugCommandResult.Fail(ex.Message);
            }
        }

        private static DebugCommandResult SpawnProduct(string[] args, DebugCommandState state)
        {
            if (args.Length != 3 ||
                !Enum.TryParse(args[1], true, out QualityTier quality) ||
                !TryReadPositiveInt(args[2], out int quantity))
            {
                return DebugCommandResult.Fail("usage: nh_spawn_product <productId> <quality> <quantity>");
            }

            try
            {
                DebugProductStack stack = state.SpawnProduct(args[0], quality, quantity);
                return DebugCommandResult.Ok("spawned=" + stack.ProductId + ":" + stack.Quality + ":" + stack.Quantity);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is ArgumentOutOfRangeException)
            {
                return DebugCommandResult.Fail(ex.Message);
            }
        }

        private static DebugCommandResult ApplyEffect(string[] args, DebugCommandState state)
        {
            if (args.Length != 1)
            {
                return DebugCommandResult.Fail("usage: nh_apply_effect <effectId>");
            }

            try
            {
                state.ApplyEffect(args[0]);
                return DebugCommandResult.Ok("effect=" + args[0]);
            }
            catch (ArgumentException ex)
            {
                return DebugCommandResult.Fail(ex.Message);
            }
        }

        private static DebugCommandResult SetRank(string[] args, DebugCommandState state)
        {
            if (args.Length != 1)
            {
                return DebugCommandResult.Fail("usage: nh_set_rank <rankId>");
            }

            try
            {
                state.SetRank(args[0]);
                return DebugCommandResult.Ok("rank=" + state.RankId);
            }
            catch (ArgumentException ex)
            {
                return DebugCommandResult.Fail(ex.Message);
            }
        }

        private static DebugCommandResult SetCash(string[] args, DebugCommandState state)
        {
            if (args.Length != 1 || !TryReadNonNegativeInt(args[0], out int amount))
            {
                return DebugCommandResult.Fail("usage: nh_set_cash <amount>");
            }

            EconomyResult result = state.Wallet.SetCash(amount);
            return result.Success ? DebugCommandResult.Ok("cash=" + state.Wallet.Cash) : DebugCommandResult.Fail(result.Error);
        }

        private static DebugCommandResult SetAccount(string[] args, DebugCommandState state)
        {
            if (args.Length != 1 || !TryReadNonNegativeInt(args[0], out int amount))
            {
                return DebugCommandResult.Fail("usage: nh_set_account <amount>");
            }

            EconomyResult result = state.Wallet.SetAccountBalance(amount);
            return result.Success ? DebugCommandResult.Ok("account=" + state.Wallet.AccountBalance) : DebugCommandResult.Fail(result.Error);
        }

        private static DebugCommandResult UnlockCustomer(string[] args, DebugCommandState state)
        {
            if (args.Length != 1)
            {
                return DebugCommandResult.Fail("usage: nh_unlock_customer <customerId>");
            }

            try
            {
                DebugCustomerState customer = state.UnlockCustomer(args[0]);
                return DebugCommandResult.Ok("customer_unlocked=" + customer.CustomerId);
            }
            catch (ArgumentException ex)
            {
                return DebugCommandResult.Fail(ex.Message);
            }
        }

        private static DebugCommandResult SetRelationship(string[] args, DebugCommandState state)
        {
            if (args.Length != 2 || !double.TryParse(args[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            {
                return DebugCommandResult.Fail("usage: nh_set_relationship <customerId> <value>");
            }

            try
            {
                DebugCustomerState customer = state.SetRelationship(args[0], value);
                return DebugCommandResult.Ok("relationship=" + customer.CustomerId + ":" + customer.Relationship.ToString("0.###", CultureInfo.InvariantCulture));
            }
            catch (ArgumentException ex)
            {
                return DebugCommandResult.Fail(ex.Message);
            }
        }

        private static DebugCommandResult GenerateOrder(string[] args, DebugCommandState state, QaTelemetryCounters? telemetry)
        {
            if (args.Length != 1)
            {
                return DebugCommandResult.Fail("usage: nh_generate_order <customerId>");
            }

            try
            {
                DebugGeneratedOrder order = state.GenerateOrder(args[0]);
                telemetry?.RecordOrderGenerated(order.CustomerId);
                return DebugCommandResult.Ok("order=" + order.OrderId);
            }
            catch (ArgumentException ex)
            {
                return DebugCommandResult.Fail(ex.Message);
            }
        }

        private static DebugCommandResult SetWanted(string[] args, DebugCommandState state)
        {
            if (args.Length != 1 || !TryReadNonNegativeInt(args[0], out int level))
            {
                return DebugCommandResult.Fail("usage: nh_set_wanted <level>");
            }

            state.SetWantedLevel(level);
            return DebugCommandResult.Ok("wanted=" + state.WantedLevel);
        }

        private static DebugCommandResult Weather(string[] args, DebugCommandState state)
        {
            if (args.Length != 1)
            {
                return DebugCommandResult.Fail("usage: nh_weather <weatherId>");
            }

            try
            {
                state.SetWeather(args[0]);
                return DebugCommandResult.Ok("weather=" + state.WeatherId);
            }
            catch (ArgumentException ex)
            {
                return DebugCommandResult.Fail(ex.Message);
            }
        }

        private static DebugCommandResult BuyProperty(string[] args, DebugCommandState state)
        {
            if (args.Length != 1)
            {
                return DebugCommandResult.Fail("usage: nh_buy_property <propertyId>");
            }

            try
            {
                bool added = state.BuyProperty(args[0]);
                return DebugCommandResult.Ok(added ? "property_owned=" + args[0] : "property_already_owned=" + args[0]);
            }
            catch (ArgumentException ex)
            {
                return DebugCommandResult.Fail(ex.Message);
            }
        }

        private static DebugCommandResult BuyVehicle(string[] args, DebugCommandState state)
        {
            if (args.Length != 1)
            {
                return DebugCommandResult.Fail("usage: nh_buy_vehicle <vehicleId>");
            }

            try
            {
                bool added = state.BuyVehicle(args[0]);
                return DebugCommandResult.Ok(added ? "vehicle_owned=" + args[0] : "vehicle_already_owned=" + args[0]);
            }
            catch (ArgumentException ex)
            {
                return DebugCommandResult.Fail(ex.Message);
            }
        }

        private static DebugCommandResult ReloadData(string[] args, DebugCommandState state, DebugCommandCallbacks? callbacks)
        {
            if (args.Length != 0)
            {
                return DebugCommandResult.Fail("usage: nh_reload_data");
            }

            if (callbacks?.ReloadData != null)
            {
                return callbacks.ReloadData();
            }

            return DebugCommandResult.Ok("reload_count=" + state.ReloadData());
        }

        private static bool TryReadPositiveInt(string value, out int amount)
        {
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out amount) && amount > 0;
        }

        private static bool TryReadNonNegativeInt(string value, out int amount)
        {
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out amount) && amount >= 0;
        }
    }
}
