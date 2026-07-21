using GameLibrary.Models;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text;

namespace GameLibrary.Extensions
{
    public static class HtmlHelpers
    {
        public static IHtmlContent StarRating(this IHtmlHelper html, Game game)
        {
            var rating = game.Rating ?? 0;
            int fullStars = (int)Math.Round(rating / 2);

            var sb = new StringBuilder();
            sb.Append("<span class='star-rating'>");

            for (int i = 0; i < 5; i++)
            {
                sb.Append(i < fullStars ? "★" : "☆");
            }

            sb.Append($" ({rating:0.0}/10)</span>");

            return new HtmlString(sb.ToString());
        }
    }
}
