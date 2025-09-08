using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Reflection.Metadata;

namespace WebApplication1.TagHelpers
{
    public class EmailTagHelper : TagHelper
    {
        public string Mail { get; set; }
        public string Display { get; set; }
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "a";
            output.Attributes.Add("href", $"mailto:{Mail}");
            output.Content.Append(Display);
        }
    }
}

// Bir sınıfın TagHelper olabilmesi için TagHelper sınıfından türemesi gerekir.
// TagHelper'ın işlevsel olması için Process metodu override edilmelidir.
// process içerisindeki context parametresi ilgili tag helper'ı getirmektedir. Attrbutes, uniqueid
// output ise ilgili attribute'ın çıktısını vermektedir.