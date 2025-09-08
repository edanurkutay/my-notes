using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Extensions
{
    static public class Extensions
    {
        public static IHtmlContent CustomTextBox(this IHtmlHelper htmlHelper, string name, string value, string placeHolder = null)
        =>
           htmlHelper.TextBox(name, value, new
           {
               style= "background-color:yellow; color:red; font-weight:bold",
               @class = "form-input",
               placeHolder
           });
        

    }
}
