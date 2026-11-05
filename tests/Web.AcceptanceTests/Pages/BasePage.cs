namespace CleanArchitecture.Web.AcceptanceTests.Pages;

public abstract class BasePage(IPage page)
{
    protected static string BaseUrl => AspireSetup.App.GetEndpoint(Services.WebFrontend).ToString().TrimEnd('/');

    public abstract string PagePath { get; }

    protected IPage Page { get; } = page;

    // The Vite dev server compiles modules on demand, Tailwind included, so the very first page
    // load of a run can take well over Playwright's 30s default. Later loads are fast.
    private static readonly PageGotoOptions s_gotoOptions = new() { Timeout = 120_000 };

    public Task GotoAsync() => Page.GotoAsync(PagePath, s_gotoOptions);
}
