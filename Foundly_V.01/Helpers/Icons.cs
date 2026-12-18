using Microsoft.AspNetCore.Html;

namespace Foundly_V._01.Helpers
{
    // The line icons from the Foundly design, so views can write @Icons.Pin()
    // instead of repeating the SVG markup. size "sm" = 16px, otherwise 20px.
    public static class Icons
    {
        private static IHtmlContent Svg(string body, string? size) =>
            new HtmlString($"<svg class=\"fd-icon{(size == "sm" ? " fd-icon--sm" : "")}\" viewBox=\"0 0 24 24\" aria-hidden=\"true\">{body}</svg>");

        public static IHtmlContent Arrow(string? size = "sm") => Svg("<path d=\"M5 12h14M13 6l6 6-6 6\"></path>", size);
        public static IHtmlContent ArrowLeft(string? size = "sm") => Svg("<path d=\"M19 12H5M11 6l-6 6 6 6\"></path>", size);
        public static IHtmlContent Search(string? size = null) => Svg("<circle cx=\"11\" cy=\"11\" r=\"7\"></circle><path d=\"m20 20-3.8-3.8\"></path>", size);
        public static IHtmlContent Menu(string? size = null) => Svg("<path d=\"M4 7h16M4 12h16M4 17h16\"></path>", size);
        public static IHtmlContent Close(string? size = "sm") => Svg("<path d=\"M6 6l12 12M18 6 6 18\"></path>", size);
        public static IHtmlContent Logout(string? size = null) => Svg("<path d=\"M15 4h3.5A1.5 1.5 0 0 1 20 5.5v13a1.5 1.5 0 0 1-1.5 1.5H15M10 16l4-4-4-4M14 12H4\"></path>", size);
        public static IHtmlContent Home(string? size = null) => Svg("<path d=\"M4 10.5 12 4l8 6.5V20h-5.5v-5.5h-5V20H4Z\"></path>", size);
        public static IHtmlContent Grid(string? size = null) => Svg("<rect x=\"4\" y=\"4\" width=\"7\" height=\"7\" rx=\"1.5\"></rect><rect x=\"13\" y=\"4\" width=\"7\" height=\"7\" rx=\"1.5\"></rect><rect x=\"4\" y=\"13\" width=\"7\" height=\"7\" rx=\"1.5\"></rect><rect x=\"13\" y=\"13\" width=\"7\" height=\"7\" rx=\"1.5\"></rect>", size);
        public static IHtmlContent Box(string? size = null) => Svg("<path d=\"M3.5 7.5 12 3l8.5 4.5v9L12 21l-8.5-4.5ZM3.5 7.5 12 12l8.5-4.5M12 12v9\"></path>", size);
        public static IHtmlContent Info(string? size = null) => Svg("<circle cx=\"12\" cy=\"12\" r=\"9\"></circle><path d=\"M12 11v5.5M12 7.5v.01\"></path>", size);
        public static IHtmlContent CheckCircle(string? size = null) => Svg("<circle cx=\"12\" cy=\"12\" r=\"9\"></circle><path d=\"m8 12.3 2.8 2.7L16 9.5\"></path>", size);
        public static IHtmlContent Clock(string? size = null) => Svg("<circle cx=\"12\" cy=\"12\" r=\"9\"></circle><path d=\"M12 7v5l3 2\"></path>", size);
        public static IHtmlContent Pin(string? size = "sm") => Svg("<path d=\"M12 21s-7-6.1-7-11.4a7 7 0 0 1 14 0C19 14.9 12 21 12 21Z\"></path><circle cx=\"12\" cy=\"9.6\" r=\"2.4\"></circle>", size);
        public static IHtmlContent Calendar(string? size = "sm") => Svg("<rect x=\"3.5\" y=\"5\" width=\"17\" height=\"15.5\" rx=\"2.5\"></rect><path d=\"M3.5 10h17M8 3v4M16 3v4\"></path>", size);
        public static IHtmlContent Tag(string? size = null) => Svg("<path d=\"M3.5 12.5V4.5h8l9 9-8 8Z\"></path><circle cx=\"8\" cy=\"9\" r=\"1.5\"></circle>", size);
        public static IHtmlContent Phone(string? size = null) => Svg("<rect x=\"7\" y=\"3\" width=\"10\" height=\"18\" rx=\"2.5\"></rect><path d=\"M11 17.5h2\"></path>", size);
        public static IHtmlContent People(string? size = null) => Svg("<circle cx=\"9\" cy=\"8.5\" r=\"3.5\"></circle><path d=\"M3 20c.8-3.2 3-5 6-5s5.2 1.8 6 5M16 5.5a3 3 0 0 1 0 6M18 15c1.6.6 2.6 2.2 3 5\"></path>", size);
        public static IHtmlContent Building(string? size = null) => Svg("<path d=\"M4 20.5h16M6 20.5V5.5l7-2v17M13 8h5v12.5M9 8.5h1M9 12h1M9 15.5h1M16 11.5h0M16 15h0\"></path>", size);
        public static IHtmlContent Chat(string? size = null) => Svg("<path d=\"M4.5 19.5 6 15.6A7.5 7.5 0 1 1 9 18.6Z\"></path>", size);
        public static IHtmlContent Lock(string? size = null) => Svg("<rect x=\"5\" y=\"10.5\" width=\"14\" height=\"10\" rx=\"2.5\"></rect><path d=\"M8.5 10.5V8a3.5 3.5 0 0 1 7 0v2.5\"></path>", size);
        public static IHtmlContent List(string? size = null) => Svg("<path d=\"M9 6h11M9 12h11M9 18h11M4.5 6h.01M4.5 12h.01M4.5 18h.01\"></path>", size);
        public static IHtmlContent Edit(string? size = "sm") => Svg("<path d=\"M4 20h4L19 9l-4-4L4 16v4ZM13.5 6.5l4 4\"></path>", size);

        // One icon per seeded category (see AppDbContext): phone, glasses, ID card, bag, key, watch, sparkle.
        public static IHtmlContent Category(int categoryId, string? size = null) => categoryId switch
        {
            1 => Phone(size),
            2 => Svg("<circle cx=\"6.5\" cy=\"14\" r=\"3.5\"></circle><circle cx=\"17.5\" cy=\"14\" r=\"3.5\"></circle><path d=\"M10 14c1-1 3-1 4 0M3 13l1.5-6M21 13l-1.5-6\"></path>", size),
            3 => Svg("<rect x=\"3\" y=\"5\" width=\"18\" height=\"14\" rx=\"2.5\"></rect><circle cx=\"8.5\" cy=\"11\" r=\"2\"></circle><path d=\"M5.5 16c.6-1.4 1.6-2 3-2s2.4.6 3 2M14 10h4M14 13.5h3\"></path>", size),
            4 => Svg("<path d=\"M5 8h14l-1 12H6Z\"></path><path d=\"M9 10V7a3 3 0 0 1 6 0v3\"></path>", size),
            5 => Svg("<circle cx=\"7.5\" cy=\"14.5\" r=\"4\"></circle><path d=\"m10.5 11.5 9-9M16 6l2.5 2.5M13.5 8.5 15.5 10.5\"></path>", size),
            6 => Svg("<circle cx=\"12\" cy=\"12\" r=\"5.5\"></circle><path d=\"M12 9.5V12l1.5 1M9 7l.8-4h4.4L15 7M9 17l.8 4h4.4L15 17\"></path>", size),
            _ => Svg("<path d=\"M12 3.5 13.8 10 20.5 12l-6.7 2-1.8 6.5-1.8-6.5L3.5 12l6.7-2Z\"></path>", size)
        };
    }
}
