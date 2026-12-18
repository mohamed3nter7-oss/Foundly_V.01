namespace Foundly_V._01.Helpers
{
    // Offices that usually hold found items. The Add/Edit item form has a
    // "Fill from a saved office" dropdown that copies these details into the form (site.js).
    // The details are still saved on each item, so editing one item doesn't change others.
    public record Office(string Name, string Phone, string Address, string Hours);

    public static class Offices
    {
        public static readonly Office[] All =
        {
            new("Assiut University Security Office", "088 000 0141",
                "Main gate security office, Assiut University, University St, Assiut",
                "Saturday to Thursday, 9:00 am – 5:00 pm"),
            new("Railway Station Information Office", "088 000 0142",
                "Main hall, next to Platform 1, Al-Mahatta Square, Assiut",
                "Every day, 8:00 am – 10:00 pm"),
            new("Assiut University Hospital Reception", "088 000 0135",
                "Main reception, Assiut University Hospital, Assiut",
                "Open 24 hours"),
            new("Al-Walidiya Police Point", "088 000 0133",
                "Al-Walidiya police point, main street, Assiut",
                "Open 24 hours"),
            new("Foundly Downtown Desk", "088 000 0136",
                "Gomhoria St, Downtown Assiut",
                "Saturday to Thursday, 10:00 am – 6:00 pm"),
        };
    }
}
