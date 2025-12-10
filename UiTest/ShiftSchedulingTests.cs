using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;

namespace UiTest;

[TestClass]
public class ShiftSchedulingTests : PageTest
{
    private const string BaseUrl = "https://eventplanningappwindows-f4cnfkdfghhaa5e7.westeurope-01.azurewebsites.net";

    [TestMethod]
    public async Task NavigateToShiftsPage_ShouldDisplayShiftsPageWithTitle()
    {
        // Navigate to the home page
        await Page.GotoAsync(BaseUrl);

        // Click on Shifts navigation link
        await Page.GetByRole(AriaRole.Link, new() { Name = "Shifts" }).ClickAsync();

        // Assert we're on the shifts page
        await Expect(Page).ToHaveURLAsync($"{BaseUrl}/shifts");
        await Expect(Page).ToHaveTitleAsync(new Regex("Shifts"));
        
        // Verify the page heading
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "All Shifts", Level = 1 })).ToBeVisibleAsync();
        await Expect(Page.Locator("text=Manage event shifts and scheduling")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ShiftsPage_ShouldDisplayRefreshAndCreateButtons()
    {
        // Navigate to shifts page
        await Page.GotoAsync($"{BaseUrl}/shifts");

        // Verify Refresh button is visible
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Refresh" })).ToBeVisibleAsync();

        // Verify Create Event & Shifts link is visible
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "+ Create Event & Shifts" })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ShiftsPage_ShouldDisplaySearchAndFilterControls()
    {
        // Navigate to shifts page
        await Page.GotoAsync($"{BaseUrl}/shifts");

        // Verify search textbox is present
        await Expect(Page.GetByRole(AriaRole.Textbox, new() { Name = "Search shifts..." })).ToBeVisibleAsync();

        // Verify status filter combobox
        var statusCombobox = Page.GetByRole(AriaRole.Combobox).First;
        await Expect(statusCombobox).ToBeVisibleAsync();

        // Verify time period filter combobox
        var timeCombobox = Page.GetByRole(AriaRole.Combobox).Nth(1);
        await Expect(timeCombobox).ToBeVisibleAsync();

        // Verify shift count display
        await Expect(Page.Locator("text=/\\d+ of \\d+ shifts/")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ShiftsPage_ShouldDisplayShiftsByEvent()
    {
        // Navigate to shifts page
        await Page.GotoAsync($"{BaseUrl}/shifts");

        // Verify event headings are displayed (shifts are grouped by events)
        var eventHeadings = Page.GetByRole(AriaRole.Heading, new() { Level = 5 }).Filter(new() { HasText = "Event" });
        await Expect(eventHeadings.First).ToBeVisibleAsync();

        // Verify event heading contains a link to event details
        await Expect(eventHeadings.First.GetByRole(AriaRole.Link)).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ShiftsPage_ShouldDisplayShiftDetailsWithStaffingInfo()
    {
        // Navigate to shifts page
        await Page.GotoAsync($"{BaseUrl}/shifts");

        // Verify shift headings are displayed
        var shiftHeadings = Page.GetByRole(AriaRole.Heading, new() { Level = 6 });
        await Expect(shiftHeadings.First).ToBeVisibleAsync();

        // Verify shift contains link to details
        await Expect(shiftHeadings.First.GetByRole(AriaRole.Link)).ToBeVisibleAsync();

        // Verify shift displays date and time information
        var firstShiftCard = Page.Locator("article").Filter(new() { HasText = "Default Shift" }).First;
        await Expect(firstShiftCard.Locator("text=/\\d{2}:\\d{2} - \\d{2}:\\d{2}/").First).ToBeVisibleAsync();

        // Verify staffing ratio is displayed (e.g., "1 / 1")
        await Expect(firstShiftCard.Locator("text=/\\d+ \\/ \\d+/").First).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ShiftsPage_ShouldDisplayShiftStatus()
    {
        // Navigate to shifts page
        await Page.GotoAsync($"{BaseUrl}/shifts");

        // Verify at least one shift card contains a status badge
        var shiftCards = Page.Locator("article").Filter(new() { HasText = "Default Shift" });
        await Expect(shiftCards.First).ToBeVisibleAsync();

        // Verify status badge is displayed (Open, Full, etc.)
        // The status appears as a span badge in the shift card
        var firstShift = shiftCards.First;
        var statusBadge = firstShift.Locator("span.badge").First;
        await Expect(statusBadge).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ShiftsPage_RefreshButton_ShouldReloadShiftsList()
    {
        // Navigate to shifts page
        await Page.GotoAsync($"{BaseUrl}/shifts");

        // Get initial shift count
        var shiftCountText = await Page.Locator("text=/\\d+ of \\d+ shifts/").TextContentAsync();

        // Click refresh button
        await Page.GetByRole(AriaRole.Button, new() { Name = "Refresh" }).ClickAsync();

        // Wait for page to reload (check that content is still visible)
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "All Shifts", Level = 1 })).ToBeVisibleAsync();

        // Verify shift count is still displayed (page refreshed)
        await Expect(Page.Locator("text=/\\d+ of \\d+ shifts/")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ShiftsPage_ShouldDisplayShiftsSummaryWidget()
    {
        // Navigate to shifts page
        await Page.GotoAsync($"{BaseUrl}/shifts");

        // Verify Shifts Summary section is visible
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Shifts Summary" })).ToBeVisibleAsync();

        // Verify all summary statistics are displayed (using small tags to avoid conflicts)
        var summarySection = Page.Locator("article").Filter(new() { Has = Page.GetByRole(AriaRole.Heading, new() { Name = "Shifts Summary" }) });
        await Expect(summarySection.Locator("small").Filter(new() { HasText = "Total Shifts" })).ToBeVisibleAsync();
        await Expect(summarySection.Locator("small").Filter(new() { HasText = "Upcoming" })).ToBeVisibleAsync();
        await Expect(summarySection.Locator("small").Filter(new() { HasText = "In Progress" })).ToBeVisibleAsync();
        await Expect(summarySection.Locator("small").Filter(new() { HasText = "Staff Required" })).ToBeVisibleAsync();
        await Expect(summarySection.Locator("small").Filter(new() { HasText = "Staff Assigned" })).ToBeVisibleAsync();
        await Expect(summarySection.Locator("small").Filter(new() { HasText = "Completed" })).ToBeVisibleAsync();

        // Verify statistics display numeric values (headings with level 4)
        var statisticValues = Page.GetByRole(AriaRole.Heading, new() { Level = 4 });
        var count = await statisticValues.CountAsync();
        Assert.IsTrue(count >= 6, "Should display at least 6 statistic values in the summary");
    }

    [TestMethod]
    public async Task ShiftsPage_ShouldNavigateToShiftDetailsWhenClickingShiftName()
    {
        // Navigate to shifts page
        await Page.GotoAsync($"{BaseUrl}/shifts");

        // Click on the first shift name link
        await Page.GetByRole(AriaRole.Link, new() { Name = "Default Shift" }).First.ClickAsync();

        // Wait for navigation to shift details page
        await Page.WaitForURLAsync(new Regex("/shifts/details/\\d+"));

        // Verify we're on the shift details page
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Level = 1 }).Filter(new() { HasText = "Shift" })).ToBeVisibleAsync();
        
        // Verify key sections are visible
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Shift Information" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Statistics" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Staff Assignments" })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ShiftDetailsPage_ShouldDisplayShiftInformation()
    {
        // Navigate directly to shift details page
        await Page.GotoAsync($"{BaseUrl}/shifts/details/1");

        // Verify shift information fields are displayed
        await Expect(Page.Locator("label").Filter(new() { HasText = "EVENT" })).ToBeVisibleAsync();
        await Expect(Page.Locator("label").Filter(new() { HasText = "START DATE & TIME" })).ToBeVisibleAsync();
        await Expect(Page.Locator("label").Filter(new() { HasText = "END DATE & TIME" })).ToBeVisibleAsync();
        await Expect(Page.Locator("label").Filter(new() { HasText = "DURATION" })).ToBeVisibleAsync();
        await Expect(Page.Locator("label").Filter(new() { HasText = "REQUIRED STAFF" })).ToBeVisibleAsync();
        await Expect(Page.Locator("label").Filter(new() { HasText = "DESCRIPTION" })).ToBeVisibleAsync();
        await Expect(Page.Locator("label").Filter(new() { HasText = "CREATED" })).ToBeVisibleAsync();

        // Verify event link is present in shift information
        var eventLink = Page.GetByRole(AriaRole.Link, new() { Name = "Event 1" }).First;
        await Expect(eventLink).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ShiftDetailsPage_ShouldDisplayStatistics()
    {
        // Navigate to shift details page
        await Page.GotoAsync($"{BaseUrl}/shifts/details/1");

        // Verify statistics section exists
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Statistics" })).ToBeVisibleAsync();
        
        // Verify statistics display assigned and required staff counts
        var statsSection = Page.Locator("article").Filter(new() { Has = Page.GetByRole(AriaRole.Heading, new() { Name = "Statistics" }) });
        await Expect(statsSection.Locator("small").Filter(new() { HasText = "Assigned" })).ToBeVisibleAsync();
        await Expect(statsSection.Locator("small").Filter(new() { HasText = "Required" })).ToBeVisibleAsync();

        // Verify progress bar is displayed
        await Expect(Page.GetByRole(AriaRole.Progressbar)).ToBeVisibleAsync();

        // Verify staffing percentage is displayed
        await Expect(Page.Locator("text=% staffed")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ShiftDetailsPage_ShouldDisplayStaffAssignments()
    {
        // Navigate to shift details page
        await Page.GotoAsync($"{BaseUrl}/shifts/details/1");

        // Verify Staff Assignments section
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Staff Assignments" })).ToBeVisibleAsync();

        // Verify at least one staff member card is displayed
        var staffHeadings = Page.GetByRole(AriaRole.Heading, new() { Level = 6 }).Filter(new() { HasText = "Johan Smarius" });
        await Expect(staffHeadings.First).ToBeVisibleAsync();

        // Verify staff card contains link to staff details
        await Expect(staffHeadings.First.GetByRole(AriaRole.Link)).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ShiftDetailsPage_ShouldHaveBackAndEditButtons()
    {
        // Navigate to shift details page
        await Page.GotoAsync($"{BaseUrl}/shifts/details/1");

        // Verify Back button exists
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Back" })).ToBeVisibleAsync();

        // Verify Edit Shift link exists
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Edit Shift" })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ShiftDetailsPage_ShouldNavigateBackToShiftsListViaBreadcrumb()
    {
        // Navigate to shift details page
        await Page.GotoAsync($"{BaseUrl}/shifts/details/1");

        // Verify breadcrumb is present
        var breadcrumb = Page.GetByRole(AriaRole.Navigation, new() { Name = "breadcrumb" });
        await Expect(breadcrumb).ToBeVisibleAsync();

        // Click on Shifts breadcrumb link
        await breadcrumb.GetByRole(AriaRole.Link, new() { Name = "Shifts" }).ClickAsync();

        // Verify we're back on shifts list page
        await Expect(Page).ToHaveURLAsync($"{BaseUrl}/shifts");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "All Shifts", Level = 1 })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ShiftDetailsPage_ShouldNavigateToEventDetailsViaEventLink()
    {
        // Navigate to shift details page
        await Page.GotoAsync($"{BaseUrl}/shifts/details/1");

        // Click on Event link in shift information
        await Page.GetByRole(AriaRole.Link, new() { Name = "Event 1" }).First.ClickAsync();

        // Verify we're on event details page
        await Page.WaitForURLAsync(new Regex("/events/details/\\d+"));
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Event Information" })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task ShiftDetailsPage_FullyStaffedShift_ShouldDisplaySuccessMessage()
    {
        // Navigate to shift details page (assuming shift 1 is fully staffed based on exploration)
        await Page.GotoAsync($"{BaseUrl}/shifts/details/1");

        // Verify fully staffed message is displayed
        await Expect(Page.Locator("span.badge").Filter(new() { HasText = "Fully Staffed" })).ToBeVisibleAsync();
        await Expect(Page.Locator("strong").Filter(new() { HasText = "Shift is fully staffed!" })).ToBeVisibleAsync();
        await Expect(Page.Locator("text=All required positions have been filled")).ToBeVisibleAsync();
    }
}
