using System.Linq;
using NeonHarbor.Tests;
using NeonHarbor.UI.Apps;
using NeonHarbor.UI.Phone;

namespace NeonHarbor.Tests.Phone;

internal static class PhoneUiTests
{
    public static void AppNavigationPausesOnlySinglePlayer()
    {
        MemoryPhoneTimeControl singlePlayerTime = new();
        PhoneShellViewModel singlePlayerShell = new(
            new PhoneSessionContext(PhoneSessionMode.SinglePlayer),
            singlePlayerTime);

        singlePlayerShell.Open();
        TestAssert.True(singlePlayerShell.IsOpen, "Single-player phone should open.");
        TestAssert.True(singlePlayerShell.IsTimePaused, "Single-player phone should pause time while open.");
        TestAssert.Equal(9, singlePlayerShell.Launcher.Apps.Count, "Launcher should expose the core phone app set.");
        TestAssert.True(singlePlayerShell.Launcher.Apps.Any(app => app.AppId == PhoneAppIds.Settings), "Launcher should include settings.");

        singlePlayerShell.OpenApp(PhoneAppIds.Messages);
        TestAssert.Equal(PhoneAppIds.Messages, singlePlayerShell.Navigation.CurrentApp.AppId, "Messages app should be current.");
        TestAssert.True(object.ReferenceEquals(singlePlayerShell.Messages, singlePlayerShell.CurrentAppViewModel), "Shell should expose the active messages view-model.");
        TestAssert.True(singlePlayerShell.TryGoBack(), "Back should return to launcher.");
        TestAssert.Equal(PhoneAppIds.Launcher, singlePlayerShell.Navigation.CurrentApp.AppId, "Launcher should be current after back.");

        singlePlayerShell.Close();
        TestAssert.False(singlePlayerShell.IsTimePaused, "Closing phone should resume time.");

        MemoryPhoneTimeControl coOpTime = new();
        PhoneShellViewModel coOpShell = new(
            new PhoneSessionContext(PhoneSessionMode.CoOp),
            coOpTime);

        coOpShell.Open();
        TestAssert.False(coOpShell.IsTimePaused, "Co-op phone must not pause shared time.");
    }

    public static void ProductPriceEditingUpdatesListing()
    {
        MockPhoneServices services = new();
        ProductManagerAppViewModel products = new(services.Products);

        bool updated = products.EditAskingPrice("product_seafoam_calm_001", 77);

        TestAssert.True(updated, "Price edit should succeed for known product.");
        ProductListingRow seafoam = products.Products.Single(product => product.ProductInstanceId == "product_seafoam_calm_001");
        TestAssert.Equal(77, seafoam.AskingPrice, "Asking price should refresh after edit.");

        bool rejected = products.EditAskingPrice("product_seafoam_calm_001", -1);

        TestAssert.False(rejected, "Negative asking price should be rejected.");
        TestAssert.Equal("asking_price_cannot_be_negative", products.LastError, "Validation reason should be exposed.");
    }

    public static void BrokerAssignmentCallsService()
    {
        MockPhoneServices services = new();
        BrokerBoardAppViewModel brokers = new(services.Brokers);

        bool assigned = brokers.AssignCustomer("broker_ivy_quinn", "customer_lantern_rae");

        TestAssert.True(assigned, "Broker assignment should succeed.");
        BrokerBoardRow ivy = brokers.Brokers.Single(broker => broker.BrokerId == "broker_ivy_quinn");
        TestAssert.True(ivy.AssignedCustomerIds.Contains("customer_lantern_rae"), "Assigned customer should appear after refresh.");
    }

    public static void MessageListUpdatesWhenServiceChanges()
    {
        MockPhoneServices services = new();
        using MessagesAppViewModel messages = new(services.Messages);
        int initialCount = messages.Messages.Count;

        services.AddMessage(new PhoneMessageSummary(
            "msg_new_order",
            "Milo",
            "Need a pickup",
            "Meet me near the old tram stairs.",
            true,
            2,
            12 * 60));

        TestAssert.Equal(initialCount + 1, messages.Messages.Count, "Message view should update when service changes.");
        TestAssert.Equal("msg_new_order", messages.Messages[0].MessageId, "Newest message should sort first.");
        TestAssert.True(messages.UnreadCount >= 1, "Unread count should include new unread message.");
    }

    public static void BusinessLedgerShowsStatusDisplay()
    {
        MockPhoneServices services = new();
        services.SetBusinesses(new[]
        {
            new BusinessLedgerRow("business_ready", "Night Coin", "rust_quay", BusinessLedgerState.ReadyToCollect, 0, 1200, 2000, 0),
            new BusinessLedgerRow("business_processing", "Pearl Wash", "rust_quay", BusinessLedgerState.Processing, 700, 0, 2000, 45)
        });

        BusinessLedgerAppViewModel ledger = new(services.Businesses);

        BusinessLedgerStatusRow ready = ledger.Businesses.Single(business => business.BusinessId == "business_ready");
        BusinessLedgerStatusRow processing = ledger.Businesses.Single(business => business.BusinessId == "business_processing");

        TestAssert.Equal("Ready to collect 1200", ready.StatusText, "Ready state should show collectible funds.");
        TestAssert.Equal("Processing 700 - 45m remaining", processing.StatusText, "Processing state should show amount and time.");
        TestAssert.Equal(700, ledger.TotalProcessing, "Total processing should sum active funds.");
        TestAssert.Equal(1200, ledger.TotalReady, "Total ready should sum collectible funds.");
    }
}
