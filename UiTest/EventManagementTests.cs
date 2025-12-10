using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;

namespace UiTest;

[TestClass]
public class EventManagementTests : PageTest
{
    private const string BaseUrl = "https://eventplanningappwindows-f4cnfkdfghhaa5e7.westeurope-01.azurewebsites.net";

    [TestMethod]
    public async Task NavigateToEventsPage_ShouldDisplayEventsPageWithTitle()
    {
        // Navigate to the home page
        await Page.GotoAsync(BaseUrl);

        // Click on Events navigation link
        await Page.GetByRole(AriaRole.Link, new() { Name = "Events", Exact = true }).ClickAsync();

        // Assert we're on the events page
        await Expect(Page).ToHaveURLAsync($"{BaseUrl}/events");
        await Expect(Page).ToHaveTitleAsync(new Regex("Events"));
        
        // Verify the page heading
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Events", Level = 1 })).ToBeVisibleAsync();
        await Expect(Page.Locator("text=Manage medical first aid events")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task EventsPage_ShouldDisplayCreateEventButton()
    {
        // Navigate to events page
        await Page.GotoAsync($"{BaseUrl}/events");

        // Verify Create Event button is visible
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "+ Create Event" })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task EventsPage_ShouldToggleBetweenCardsAndGridView()
    {
        // Navigate to events page
        await Page.GotoAsync($"{BaseUrl}/events");

        // Get the view toggle buttons
        var cardsButton = Page.GetByRole(AriaRole.Button, new() { Name = "Cards" });
        var gridButton = Page.GetByRole(AriaRole.Button, new() { Name = "Grid" });

        // Click Grid view button
        await gridButton.ClickAsync();

        // Verify grid view is displayed (table should be visible) - with longer timeout for Blazor
        await Expect(Page.GetByRole(AriaRole.Table)).ToBeVisibleAsync(new() { Timeout = 10000 });
        await Expect(Page.GetByRole(AriaRole.Columnheader, new() { Name = "Event Name" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Columnheader, new() { Name = "Date & Time" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Columnheader, new() { Name = "Location" })).ToBeVisibleAsync();

        // Click Cards view button
        await cardsButton.ClickAsync();

        // Verify cards view is displayed (table should not be visible, event cards should be)
        await Expect(Page.GetByRole(AriaRole.Table)).Not.ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task EventsPage_ShouldDisplayEventCardsWithDetails()
    {
        // Navigate to events page
        await Page.GotoAsync($"{BaseUrl}/events");

        // Verify at least one event card is visible
        var eventCards = Page.Locator("[class*='card']").Filter(new() { HasText = "View Details" });
        await Expect(eventCards.First).ToBeVisibleAsync();

        // Verify event card contains expected information
        var firstCard = eventCards.First;
        await Expect(firstCard.GetByRole(AriaRole.Heading, new() { Level = 5 })).ToBeVisibleAsync(); // Event name
        await Expect(firstCard.GetByRole(AriaRole.Button, new() { Name = "View Details" })).ToBeVisibleAsync();
        await Expect(firstCard.GetByRole(AriaRole.Button, new() { Name = "Delete" })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task EventsPage_ShouldNavigateToEventDetailsWhenClickingViewDetails()
    {
        // Navigate to events page
        await Page.GotoAsync($"{BaseUrl}/events");

        // Click on the first "View Details" button and wait for navigation
        var viewDetailsButton = Page.GetByRole(AriaRole.Button, new() { Name = "View Details" }).First;
        
        // Wait for URL to change to details page
        await Task.WhenAll(
            Page.WaitForURLAsync(new Regex("/events/details/\\d+"), new() { Timeout = 15000 }),
            viewDetailsButton.ClickAsync()
        );
        
        // Verify key sections are visible
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Event Information" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Statistics" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Event Shifts" })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task EventDetailsPage_ShouldDisplayEventInformation()
    {
        // Navigate directly to event details page
        await Page.GotoAsync($"{BaseUrl}/events/details/1");

        // Verify event information fields are displayed
        await Expect(Page.Locator("label").Filter(new() { HasText = "LOCATION" })).ToBeVisibleAsync();
        await Expect(Page.Locator("label").Filter(new() { HasText = "START DATE & TIME" })).ToBeVisibleAsync();
        await Expect(Page.Locator("label").Filter(new() { HasText = "END DATE & TIME" })).ToBeVisibleAsync();
        await Expect(Page.Locator("label").Filter(new() { HasText = "DURATION" })).ToBeVisibleAsync();
        await Expect(Page.Locator("label").Filter(new() { HasText = "CONTACT PERSON" })).ToBeVisibleAsync();
        await Expect(Page.Locator("label").Filter(new() { HasText = "DESCRIPTION" })).ToBeVisibleAsync();
        await Expect(Page.Locator("label").Filter(new() { HasText = "CREATED" })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task EventDetailsPage_ShouldDisplayStatistics()
    {
        // Navigate to event details page
        await Page.GotoAsync($"{BaseUrl}/events/details/1");

        // Verify statistics section exists
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Statistics" })).ToBeVisibleAsync();
        
        // Verify statistics display total shifts and required staff
        await Expect(Page.Locator("text=Total Shifts")).ToBeVisibleAsync();
        await Expect(Page.Locator("text=Required Staff")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task EventDetailsPage_ShouldDisplayEventShiftsTable()
    {
        // Navigate to event details page
        await Page.GotoAsync($"{BaseUrl}/events/details/1");

        // Verify Event Shifts section
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Event Shifts" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "+ Add Shift" })).ToBeVisibleAsync();

        // Verify shifts table is displayed with column headers
        await Expect(Page.GetByRole(AriaRole.Columnheader, new() { Name = "Shift Name" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Columnheader, new() { Name = "Date" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Columnheader, new() { Name = "Time" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Columnheader, new() { Name = "Staff" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Columnheader, new() { Name = "Duration" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Columnheader, new() { Name = "Status" })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task EventDetailsPage_ShouldHaveEditEventButton()
    {
        // Navigate to event details page
        await Page.GotoAsync($"{BaseUrl}/events/details/1");

        // Verify Edit Event button exists
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Edit Event" })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task EventDetailsPage_ShouldNavigateBackToEventsListViaBreadcrumb()
    {
        // Navigate to event details page
        await Page.GotoAsync($"{BaseUrl}/events/details/1");

        // Click on Events breadcrumb link
        await Page.GetByRole(AriaRole.Navigation, new() { Name = "breadcrumb" })
            .GetByRole(AriaRole.Link, new() { Name = "Events" })
            .ClickAsync();

        // Verify we're back on events list page
        await Expect(Page).ToHaveURLAsync($"{BaseUrl}/events");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Events", Level = 1 })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task EventsPage_ShouldHaveSearchAndFilterControls()
    {
        // Navigate to events page
        await Page.GotoAsync($"{BaseUrl}/events");

        // Verify search textbox is present
        await Expect(Page.GetByRole(AriaRole.Textbox, new() { Name = "Search events..." })).ToBeVisibleAsync();

        // Verify status filter combobox
        var statusCombobox = Page.GetByRole(AriaRole.Combobox).First;
        await Expect(statusCombobox).ToBeVisibleAsync();

        // Verify sort combobox
        var sortCombobox = Page.GetByRole(AriaRole.Combobox).Nth(1);
        await Expect(sortCombobox).ToBeVisibleAsync();
    }
}
