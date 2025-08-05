using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.OutputCaching;

public class IndexModel : PageModel
{
    private readonly IOutputCacheStore _cacheStore;

    public IndexModel(IOutputCacheStore cacheStore)
    {
        _cacheStore = cacheStore;
    }

    public void OnGet()
    {
    }
}