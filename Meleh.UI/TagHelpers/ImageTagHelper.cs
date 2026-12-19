using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Meleh.UI.TagHelpers
{
    [HtmlTargetElement("img", Attributes = "img-action,img-controller")]
    public class ImageTagHelper(LinkGenerator linkGenerator) : TagHelper
    {
        public string ImgController { get; set; } = string.Empty;
        public string ImgAction { get; set; } = string.Empty;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.Attributes.SetAttribute("src",
                linkGenerator.GetPathByAction(ImgAction, ImgController));
        }
    }
}
