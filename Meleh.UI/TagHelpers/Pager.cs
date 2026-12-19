using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Meleh.UI.TagHelpers
{
    public class Pager(LinkGenerator linkGenerator,
        IHttpContextAccessor httpContextAccessor) : TagHelper
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string? Category { get; set; }
        public bool Admin { get; set; } = false;
        public string Action { get; set; } = "Index";
        public string Controller { get; set; } = "Product";

        int Prev => CurrentPage == 1 ? 1 : CurrentPage - 1;
        int Next => CurrentPage == TotalPages ? TotalPages : CurrentPage + 1;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "row");

            var nav = new TagBuilder("nav");
            nav.Attributes.Add("aria-label", "pagination");

            var ul = new TagBuilder("ul");
            ul.AddCssClass("pagination");

            ul.InnerHtml.AppendHtml(CreateListItem(Category, Prev,
                "<span aria-hidden=\"true\">&laquo;</span>", Prev == CurrentPage));

            for (var index = 1; index <= TotalPages; index++)
            {
                ul.InnerHtml.AppendHtml(CreateListItem(Category, index, string.Empty));
            }

            ul.InnerHtml.AppendHtml(CreateListItem(Category, Next,
                "<span aria-hidden=\"true\">&raquo;</span>", Next == CurrentPage));

            nav.InnerHtml.AppendHtml(ul);
            output.Content.SetHtmlContent(nav);
        }

        TagBuilder CreateListItem(string? category, int pageNo,
            string? innerText, bool disabled = false)
        {
            var li = new TagBuilder("li");
            li.AddCssClass("page-item");

            if (pageNo == CurrentPage && string.IsNullOrEmpty(innerText))
                li.AddCssClass("active");
            if (disabled)
                li.AddCssClass("disabled");

            var a = new TagBuilder("a");
            a.AddCssClass("page-link");
            var routeData = new { pageNo, category };

            var url = Admin
                ? linkGenerator.GetPathByPage(httpContextAccessor.HttpContext!,
                    page: "/Index", values: new { area = "Admin", pageNo })
                : linkGenerator.GetPathByAction(Action, Controller, routeData);

            a.Attributes.Add("href", url ?? string.Empty);
            if (disabled)
            {
                a.Attributes.Add("aria-disabled", "true");
                a.Attributes.Add("tabindex", "-1");
            }
            if (pageNo == CurrentPage && string.IsNullOrEmpty(innerText))
                a.Attributes.Add("aria-current", "page");

            if (string.IsNullOrEmpty(innerText))
                a.InnerHtml.Append(pageNo.ToString());
            else
                a.InnerHtml.AppendHtml(innerText);

            li.InnerHtml.AppendHtml(a);
            return li;
        }
    }
}
