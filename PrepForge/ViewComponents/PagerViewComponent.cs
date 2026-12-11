using Microsoft.AspNetCore.Mvc;
using PrepForge.Models;

namespace PrepForge.ViewComponents
{
    public class PagerViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int page, int totalPages)
        {
            var keep = Request.Query
                .Where(kv => kv.Key != "page")
                .ToDictionary(kv => kv.Key, kv => kv.Value.ToString());

            return View(new PagerViewModel { Page = page, TotalPages = totalPages, Query = keep });
        }
    }
}
